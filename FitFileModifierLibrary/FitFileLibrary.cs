using Dynastream.Fit;
using System.Text;
using FitFileModifierLibrary.Data.Activity;
using Activity = FitFileModifierLibrary.Data.Activity.Activity;

namespace FitFileModifierLibrary
{
    public class FitFileLibrary
    {
        public FitFileLibrary() { } 
        
        public delegate Task ConsoleMessageHandler(object sender, string message);
        public delegate Task PercentageDone(object sender, decimal percentage);
        public event ConsoleMessageHandler ConsoleMessageEvent;
        public event PercentageDone PercentageDoneEvent;
        public event EventHandler FinsihedEvent;
        struct ZwiftMessages
        {
            public int FileNumber { get; set; }
            public uint Start { get; set; }
            public uint End { get; set; }
        }

        /// <summary>
        /// Will add the FirstLapIndex to a multi sport that may not have it.
        /// </summary>
        /// <param name="wahooFile">File Name of the FIT file</param>
        /// <param name="destinationFile">Output FIT File</param>
        public async Task<MemoryStream> FixWahooMultiSport(Stream wahoo)
        {
            MemoryStream fitDest = new MemoryStream(); 
            FitDecoder fitWahooMultiSport = new FitDecoder(wahoo, Dynastream.Fit.File.Activity);

            fitWahooMultiSport.Decode();

            var sessions = fitWahooMultiSport.Messages.Sessions.ToList();

            if (sessions.Count > 1)
            {
                ushort intIndex = 0;
                
                await ConsoleMessageEvent?.Invoke(this, $"Session Count {sessions.Count}");
                
                foreach (var s in sessions)
                {
                    s.SetFirstLapIndex(intIndex);
                    var lastIndex = s.GetNumLaps();
                    intIndex += lastIndex.Value;
                }

                #region -- Write The New File -- 
                var newMessage = new List<Mesg>();

                #region -- Add the Messages that are not Record types -- 
                newMessage.AddRange(fitWahooMultiSport.Messages.Laps);
                newMessage.AddRange(fitWahooMultiSport.Messages.Records);
                newMessage.AddRange(fitWahooMultiSport.Messages.Events);
                newMessage.AddRange(fitWahooMultiSport.Messages.ClimbPros);
                newMessage.AddRange(fitWahooMultiSport.Messages.HeartRateVariabilites);
                newMessage.AddRange(fitWahooMultiSport.Messages.HeartRates);
                newMessage.AddRange(fitWahooMultiSport.Messages.SegmentLaps);
                newMessage.AddRange(fitWahooMultiSport.Messages.DeviceInfos);
                newMessage.AddRange(fitWahooMultiSport.Messages.Sessions);
                #endregion
                
                var messageInNewFile = newMessage.OrderBy(m => m.GetFieldValue("Timestamp")).ToList();

                // Create a FIT Encode object
                Encode encoder = new Encode(ProtocolVersion.V20);

                // Write the FIT header to the output stream
                encoder.Open(fitDest);

                // Write the messages to the file, in the proper sequence
                encoder.Write(fitWahooMultiSport.Messages.FileId);

                foreach (Mesg message in messageInNewFile)
                {
                    encoder.Write(message);
                }

                encoder.Write(fitWahooMultiSport.Messages.Activity);

                encoder.Close();

                // Close the output stream
                return fitDest; 
                #endregion
            }
            else
            {
                throw new Exception("Not a multi-sport file");
            }
        }
        /// <summary>
        /// Merge a FIT File from a bike computer with a zwiftFile.
        /// This will give an indoor ride from a garmin edge or wahoo element bike computer with the
        /// added speed, gps, and elevation.
        /// </summary>
        /// <param name="garminFitFile">Bike Computer File</param>
        /// <param name="zwiftFitFile">Zwift File</param>
        /// <exception cref="Exception"></exception>
        public async Task<MemoryStream> MergeFile(Stream garminStream, List<Stream> zwiftStreams)
        {
            #region -- Read Zwift File --
            List<ExtendedRecordMesg> zwiftRecords = new List<ExtendedRecordMesg>();
            Sport? zwiftSport = null;
            List<ZwiftMessages> zwiftMesages = new List<ZwiftMessages>();
            var count = 0;
            ushort? manufacture = null;
            byte[] productName = null;
            Sport? sessionSport = null;
            FileIdMesg? fileIdMessage = null;
            float? startAltitude = null; 
            foreach (var zwiftStream in zwiftStreams)
            {
                FitDecoder fitZwift = new FitDecoder(zwiftStream, Dynastream.Fit.File.Activity);
                
                fitZwift.Decode();
                if (zwiftSport == null)
                {
                    zwiftSport = fitZwift.Messages.Sessions[0].GetSport(); 
                }
                else if (zwiftSport != fitZwift.Messages.Sessions[0].GetSport())
                {
                    throw new Exception($"The virtual files Session Sports do not match {zwiftSport?.ToString()} != {fitZwift.Messages.Sessions[0].GetSport()?.ToString()}"); 
                }

                if(PercentageDoneEvent != null) await PercentageDoneEvent?.Invoke(this, 10); 
                
                if (fileIdMessage == null) fileIdMessage = fitZwift.Messages.FileId;
                else if (fileIdMessage.GetTimeCreated().GetDateTime() > fitZwift.Messages.FileId.GetTimeCreated().GetDateTime())
                {
                    fileIdMessage = fitZwift.Messages.FileId; 
                }
                if(fitZwift.Messages.FileId.GetManufacturer() != null) manufacture = fitZwift.Messages.FileId.GetManufacturer(); 
                if(fitZwift.Messages.FileId.GetProductName() != null) productName = fitZwift.Messages.FileId.GetProductName(); 
                if(fitZwift.Messages.Sessions[0].GetSport() != null) sessionSport = fitZwift.Messages.Sessions[0].GetSport();
                
                var records = fitZwift.Messages.Records.ToList();
                fitZwift.Messages.FileId.GetProductName(); 
                var msg = new ZwiftMessages()
                {
                    FileNumber = count++,
                    Start = records.Min(o => (uint)o.GetFieldValue("Timestamp")),
                    End = records.Max(o => (uint)o.GetFieldValue("Timestamp"))
                };
                zwiftMesages.Add(msg); 
                zwiftRecords.AddRange(records); 
            }

            startAltitude = zwiftRecords.FirstOrDefault(zr => zr.GetAltitude() != null)?.GetAltitude(); 

            // Check to ensure we have a zwift sport (should be cycling)
            if(zwiftSport == null)
            {
                throw new Exception("Coudln't get a virtual sprot"); 
            }
            #endregion

            #region -- Read Garmin File -- 
            FitDecoder fitGarmin = new FitDecoder(garminStream, Dynastream.Fit.File.Activity);

            fitGarmin.Decode();

            var bikeSession = fitGarmin.Messages.Sessions.Where(o => o.GetSport() == Sport.Cycling).ToList();
            if (bikeSession.Count() != 1) throw new Exception("More than one bike session");
            if(PercentageDoneEvent != null) await PercentageDoneEvent?.Invoke(this, 20); 
            #endregion
            
            #region -- Check to ensure sports match -- 
            if (fitGarmin.Messages.Sessions[0].GetSport() != zwiftSport)
            {
                throw new Exception("Session Sports do not match"); 
            }
            #endregion
            
            #region -- Records -- 
            var garminRecords = fitGarmin.Messages.Records.OrderBy(o => o.GetTimestamp().GetTimeStamp()).ToList();
            var newMessage = new List<Mesg>();

            float distance = 0;
            uint previousTimeStamp = ((uint?)fitGarmin.Messages.Records[0].GetFieldValue("Timestamp")).Value; 
            foreach (var garminR in garminRecords)
            {
                uint garminTimeStamp = (uint)garminR.GetFieldValue("Timestamp");
                var zwiftR = zwiftRecords.FirstOrDefault(rec => rec.GetFieldValue("Timestamp").Equals(garminTimeStamp));

                var newRec = garminR;

                if (zwiftR == null)
                {
                    if (garminR.Fields.Any(f => f.Name == "Distance"))
                    {
                        var speed = garminR.GetSpeed() ?? 0;
                        distance += speed; 
                        newRec.SetSpeed(speed);
                        newRec.SetDistance(distance); 
                    }
                }
                else
                {
                    var speed = zwiftR.GetSpeed() ?? 0; 
                    var altitude = zwiftR.GetAltitude() ?? zwiftR.GetEnhancedAltitude() ?? 0; 
                    distance += speed;

                    newRec.SetDistance(distance);
                    newRec.SetSpeed(speed);
                    newRec.SetAltitude(altitude); 
                    
                    var lat = (int)(zwiftR.GetFieldValue("PositionLat") ?? 0);
                    var lng = (int)(zwiftR.GetFieldValue("PositionLong") ?? 0);

                    if (lat != 0 && lng != 0)
                    {
                        newRec.SetFieldValue("PositionLat", lat);
                        newRec.SetFieldValue("PositionLong", lng);
                    }
                    
#if DEBUG
                    if(ConsoleMessageEvent != null) await ConsoleMessageEvent?.Invoke(this, $"Distance: {newRec.GetDistance()}    Speed: {newRec.GetSpeed()}  Altitude: {altitude}");
#endif
                }

                newMessage.Add(newRec);


            }
            if(PercentageDoneEvent != null) await PercentageDoneEvent?.Invoke(this, 30);
            #endregion

            #region -- Set Laps -- 
            var laps = fitGarmin.Messages.Laps.ToList();
            var newLaps = new List<LapMesg>();
            foreach (var l in laps)
            {
                var newLap = l;

                var startTime = (uint)l.GetFieldValue("StartTime");
                var durationTime = (Single)l.GetFieldValue("TotalElapsedTime");
                var endTime = startTime + (uint)durationTime;

                var lapRecords = newMessage.Where(o => (uint)o.GetFieldValue("Timestamp") >= startTime && (uint)o.GetFieldValue("Timestamp") < endTime)
                                        .OrderBy(o => (uint)o.GetFieldValue("Timestamp"))
                                        .ToList();



                #region -- Start Positions -- 
                {
                    var firstRec = lapRecords.FirstOrDefault(o => o.GetFieldValue("PositionLat") != null && o.GetFieldValue("PositionLong") != null);
                    if (firstRec != null)
                    {
                        newLap.SetStartPositionLat((int)firstRec.GetFieldValue("PositionLat"));
                        newLap.SetStartPositionLong((int)firstRec.GetFieldValue("PositionLong"));
                    }
                }
                #endregion

                #region -- End Position -- 
                {
                    var lastRec = lapRecords.LastOrDefault(o => o.GetFieldValue("PositionLat") != null && o.GetFieldValue("PositionLong") != null);
                    if (lastRec != null)
                    {
                        newLap.SetEndPositionLat((int)lastRec.GetFieldValue("PositionLat"));
                        newLap.SetEndPositionLong((int)lastRec.GetFieldValue("PositionLong"));
                    }
                }
                #endregion

                #region -- Distance --
                float dist = 0;
                {
                    var firstRec = lapRecords.FirstOrDefault(o => o.GetFieldValue("Distance") != null);
                    var lastRec = lapRecords.LastOrDefault(o => o.GetFieldValue("Distance") != null);

                    if (firstRec != null && lastRec != null)
                    {
                        var firstDistance = (Single)firstRec.GetFieldValue("Distance");
                        var lastDistance = (Single)lastRec.GetFieldValue("Distance");

                        dist = lastDistance - firstDistance;

                        newLap.SetTotalDistance(float.Parse(dist.ToString()));
                    }
                    else
                    {
                        newLap.SetTotalDistance(0f); 
                    }
                }
                
                #endregion

                #region -- Altitude -- 
                {
                    var altRecords = lapRecords.Where(o => o.GetFieldValue("Altitude") != null).ToList();
                    if (altRecords.Count > 1)
                    {
                        var previousRec = decimal.Parse(altRecords[0].GetFieldValue("Altitude").ToString());
                        decimal totalAscent = 0;
                        decimal totalDescent = 0;
                        for (var a = 1; a < altRecords.Count; a++)
                        {
                            var currentRec = decimal.Parse(altRecords[a].GetFieldValue("Altitude").ToString());
                            var dif = currentRec - previousRec;

                            if (dif < 50 && dif > -50)
                            {
                                if (dif > 0) totalAscent += dif;
                                else if (dif < 0) totalDescent += Math.Abs(dif);
                            }

                            previousRec = currentRec;
                        }
                        
                        totalAscent = Math.Abs(totalAscent); 
                        await ConsoleMessageEvent?.Invoke(this, $"Altitude: {totalAscent}    Distance: {totalDescent}");
                         
                        if(totalAscent > ushort.MaxValue) totalAscent = ushort.MaxValue; 
                        if(totalAscent > 0) newLap.SetTotalAscent((ushort)totalAscent);

                        totalDescent = Math.Abs(totalDescent);
                        await ConsoleMessageEvent?.Invoke(this, $"Total Descent: {totalDescent}");
                        
                        if(totalDescent > ushort.MaxValue) totalDescent = ushort.MaxValue; 
                        if(totalDescent > 0) newLap.SetTotalDescent((ushort)totalDescent);
                        
                        #region -- Min Max and Avg Alt --

                        if (altRecords.Any(o => (float)o.GetFieldValue("Altitude") != 0))
                        {
                            var avgAlt = altRecords.Where(o => (float)o.GetFieldValue("Altitude") != 0)
                                .Average(o => (float)o.GetFieldValue("Altitude"));
                            var maxAlt = altRecords.Max(o => (float)o.GetFieldValue("Altitude"));
                            var minAlt = altRecords.Where(o => (float)o.GetFieldValue("Altitude") != 0)
                                .Min(o => (float)o.GetFieldValue("Altitude"));

                            newLap.SetAvgAltitude(avgAlt);
                            newLap.SetMaxAltitude(maxAlt);
                            newLap.SetMinAltitude(minAlt);
                        }

                        #endregion 
                    }
                }
                #endregion

                #region -- Speed -- 
                {
                    var speedRecs = lapRecords.Where(o => o.GetFieldValue("Speed") != null).ToList();
                    if (speedRecs.Any())
                    {
                        var avgEnhancedSpeed = dist / durationTime;  //speedRecs.Average(o => (float)o.GetFieldValue("Speed"));
                        var maxSpeed = speedRecs.Max(o => (float)o.GetFieldValue("Speed"));
                        var avgSpeed = speedRecs.Average(o => (float)o.GetFieldValue("Speed"));

                        newLap.SetAvgSpeed(avgSpeed);
                        newLap.SetMaxSpeed(maxSpeed);
                        newLap.SetEnhancedAvgSpeed(avgEnhancedSpeed);
                    }
                }
                #endregion

                newLaps.Add(newLap);
                
            }

            if(PercentageDoneEvent != null) await PercentageDoneEvent?.Invoke(this, 40);
            #endregion

            #region -- Sessions -- 

            var newSession = bikeSession[0];

            #region -- Start Position -- 
            {
                var firstRec = newLaps.FirstOrDefault(o => o.GetStartPositionLat() != null && o.GetStartPositionLong() != null);

                if (firstRec != null)
                {
                    var latPosition = firstRec.GetStartPositionLat();
                    var longPosition = firstRec.GetStartPositionLong();

                    newSession.SetStartPositionLat(latPosition);
                    newSession.SetStartPositionLong(longPosition);
                }
                else
                {
                    throw new Exception("No Start Position found in the file"); 
                }

                if(PercentageDoneEvent != null) await PercentageDoneEvent?.Invoke(this, 45);
            }
            #endregion

            #region -- Distance / Speed -- 
            {
                var totalDistance = newLaps.Sum(o => (Single)o.GetFieldValue("TotalDistance"));
                //var maxTotalDistance = newLaps.Max(o => (Single)o.GetFieldValue("TotalDistance"));
                
                var avgSpeed = newLaps.Where(o => o.GetAvgSpeed() != null).Average(o => o.GetAvgSpeed()); 
                newSession.SetTotalDistance(totalDistance);

                var totalElaspeTime = (float)newSession.GetTotalTimerTime();
                var avgEnhanceSpeed = totalDistance / totalElaspeTime;

                newSession.SetAvgSpeed(avgSpeed);
                newSession.SetEnhancedAvgSpeed(avgEnhanceSpeed); 
                float? maxSpeed = 0; 

                newLaps.ForEach(ms => { 
                    if(ms.GetMaxSpeed() != null) { 
                        if(ms.GetMaxSpeed() > maxSpeed) { 
                            maxSpeed = ms.GetMaxSpeed();
                        }

                    } 
                }); 
                
                if(maxSpeed > 0) newSession.SetMaxSpeed(maxSpeed);
                
                if(PercentageDoneEvent != null) await PercentageDoneEvent?.Invoke(this, 50);
            }

            #endregion

            #region -- Altitude -- 
            {
                decimal? totalAscent = 0; 
                decimal? totalDescent = 0; 

                // Doing the For loop since we got InvalidOperationException when we trited to do sum.
                float? sessionMinAlt = null;
                float? sessionMaxAlt = null; 
                    
                newLaps.ForEach(nl => { 
                    if(nl.GetTotalAscent() != null) totalAscent += (decimal)nl.GetTotalAscent(); 
                    if(nl.GetTotalDescent() != null) totalDescent += (decimal)nl.GetTotalDescent(); 
                    
                    var minAltitude = nl.GetMinAltitude();
                    var maxAltitude = nl.GetMaxAltitude();
                    
                    if(sessionMinAlt == null) sessionMinAlt = minAltitude;
                    if(sessionMaxAlt == null) sessionMaxAlt = maxAltitude;
                    
                    if (sessionMinAlt > minAltitude) sessionMinAlt = minAltitude.Value;
                    if (sessionMaxAlt < maxAltitude) sessionMaxAlt = maxAltitude.Value;
                });

                await ConsoleMessageEvent?.Invoke(this, $"Total Ascent: {totalAscent}");
                Console.WriteLine($"Total Descent: {totalDescent}");
                
                
                if(totalAscent != null) { 
                    if(totalAscent < 0) totalAscent = 0; 
                    else if (totalAscent > ushort.MaxValue) totalAscent = ushort.MaxValue;
                    await ConsoleMessageEvent?.Invoke(this, $"Adjusted Total  Ascent {totalAscent}"); 
                    newSession.SetTotalAscent((ushort)totalAscent);
                }
                if(totalDescent != null) { 
                    if(totalDescent < 0) totalDescent = 0; 
                    else if (totalDescent > ushort.MaxValue) totalDescent = ushort.MaxValue;
                    await ConsoleMessageEvent?.Invoke(this, $"Adjusted Total Descent {totalDescent}");
                    newSession.SetTotalDescent((ushort)totalDescent);
                }

                if (sessionMinAlt != null) newSession.SetMinAltitude(sessionMinAlt);
                if (sessionMaxAlt != null) newSession.SetMaxAltitude(sessionMaxAlt);

                if(PercentageDoneEvent != null) await PercentageDoneEvent?.Invoke(this, 55); 
            }
            #endregion
            
            #region -- Find Min --

            if (startAltitude != null)
            {
                newMessage.Where(nm => nm.GetFieldValue("Altitude") == null).ToList().ForEach(m =>
                {
                    m.SetFieldValue("Altitude", startAltitude);
                });
            }
            if(PercentageDoneEvent != null) await PercentageDoneEvent?.Invoke(this, 57);
            #endregion 

            newSession.SetSubSport(SubSport.VirtualActivity);
            #endregion

            if(PercentageDoneEvent != null) await ConsoleMessageEvent?.Invoke(this, $"Session:      Avg Speed {newSession.GetAvgSpeed()} Distance: {newSession.GetTotalDistance()}");
            
            #region -- Add the Messages that are not Record types -- 

            newMessage.AddRange(fitGarmin.Messages.Events); 
            await ConsoleMessageEvent?.Invoke(this, $"Added Events {fitGarmin.Messages.Events.Count}");
            newMessage.AddRange(fitGarmin.Messages.ClimbPros);
            await ConsoleMessageEvent?.Invoke(this, $"Addded Climb Pros {fitGarmin.Messages.ClimbPros.Count}"); 
            newMessage.AddRange(fitGarmin.Messages.HeartRateVariabilites);
            await ConsoleMessageEvent?.Invoke(this, $"Added Heart Rate Variabilities {fitGarmin.Messages.HeartRateVariabilites.Count}");
            newMessage.AddRange(fitGarmin.Messages.HeartRates);
            await ConsoleMessageEvent?.Invoke(this, $"Added Heart Rates {fitGarmin.Messages.HeartRates.Count}");
            newMessage.AddRange(fitGarmin.Messages.SegmentLaps);
            await ConsoleMessageEvent?.Invoke(this, $"Added Segment Laps {fitGarmin.Messages.SegmentLaps.Count}");
            if(PercentageDoneEvent != null) await PercentageDoneEvent?.Invoke(this, 60);
            #endregion
            
            var messageInNewFile = newMessage.OrderBy(m => m.GetFieldValue("Timestamp")).ToList();
            await ConsoleMessageEvent?.Invoke(this, $"Sorted Messages {messageInNewFile.Count}");
            
            var skipWorkout = false;
            
            startOver:
             
            // Create the output stream, this can be any type of stream, including a file or memory stream. Must have read/write access
            MemoryStream memoryStream = new MemoryStream(); 

            // Create a FIT Encode object
            Encode encoder = new Encode(ProtocolVersion.V20);

            // Write the FIT header to the output stream
            await ConsoleMessageEvent?.Invoke(this, "Opening Stream"); 
            encoder.Open(memoryStream);

            // Write the messages to the file, in the proper sequence
            encoder.Write(fitGarmin.Messages.FileId);
            // encoder.Write(fileIdMessage);
            await ConsoleMessageEvent?.Invoke(this, "Writing File Id");
            
            foreach (var di in fitGarmin.Messages.DeviceInfos)
            {
                encoder.Write(di);
            }
            await ConsoleMessageEvent?.Invoke(this, $"Added Device Infos {fitGarmin.Messages.DeviceInfos.Count}");
            if (fitGarmin.Messages.DeviceSettings != null)
            {
                encoder.Write(fitGarmin.Messages.DeviceSettings);
                await ConsoleMessageEvent?.Invoke(this, "Writing Device Settings"); 
            } 
            
            encoder.Write(fitGarmin.Messages.UserProfile);
            await ConsoleMessageEvent?.Invoke(this, "Writing User Profile");

            if (fitGarmin.Messages.Sport != null)
            {
                encoder.Write(fitGarmin.Messages.Sport); 
                await ConsoleMessageEvent?.Invoke(this, "Writing Sport");
            }

            encoder.Write(fitGarmin.Messages.ZonesTarget);
            await ConsoleMessageEvent?.Invoke(this, "Writing Zone Targets"); 

            #region -- Workout Section --

            if (!skipWorkout)
            {
                if (fitGarmin.Messages.TrainingFile != null)
                {
                    encoder.Write(fitGarmin.Messages.TrainingFile);
                    await ConsoleMessageEvent?.Invoke(this, "Writing Training File");
                }

                if (fitGarmin.Messages.Workout != null)
                {
                    encoder.Write(fitGarmin.Messages.Workout);
                    await ConsoleMessageEvent?.Invoke(this, "Wrote Workout");
                }

                if (fitGarmin.Messages.WorkoutSteps != null)
                {
                    try
                    {
                        await ConsoleMessageEvent?.Invoke(this,$"Starting to write Workout steps {fitGarmin.Messages.WorkoutSteps.Count}");
                        int intCount = 0;

                        using var cts = new CancellationTokenSource();
                        cts.CancelAfter(TimeSpan.FromSeconds(20));

                        var task = Task.Run(() =>
                        {
                            foreach (var ws in fitGarmin.Messages.WorkoutSteps)
                            {
                                encoder.Write(ws);
                            }
                        }, cts.Token);

                        var completed = await Task.WhenAny(task, Task.Delay(Timeout.Infinite, cts.Token));
                        if (completed != task)
                        {
                            skipWorkout = true;
                            goto startOver;
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine(ex.Message);
                        Console.WriteLine(ex.StackTrace);
                        throw new Exception("Error writing workout steps", ex);
                    }
                }
            }

            #endregion 

            await ConsoleMessageEvent?.Invoke(this, "Starting to write Messages");
            decimal countMessage = 0;
            foreach (Mesg message in messageInNewFile)
            {
                encoder.Write(message);
                var f = (++countMessage / messageInNewFile.Count) * 30;
                if(PercentageDoneEvent != null) await PercentageDoneEvent?.Invoke(this, f + 60);
            }   
            await ConsoleMessageEvent?.Invoke(this, "Finished Writing Messages");
            foreach (var l in newLaps)
            {
                encoder.Write(l);
            }
            await ConsoleMessageEvent?.Invoke(this, $"Writing Laps  {newLaps.Count}");
            encoder.Write(newSession);
            await ConsoleMessageEvent?.Invoke(this, "Wrote Session"); 
            encoder.Write(fitGarmin.Messages.Activity);
            await ConsoleMessageEvent?.Invoke(this, "Wrote Activity"); 
            encoder.Close();
            await ConsoleMessageEvent?.Invoke(this, "Closed Stream"); 
            // Close the output stream

            EventArgs arg = new EventArgs(); 
            FinsihedEvent?.Invoke(this, arg);
            if(PercentageDoneEvent != null) await PercentageDoneEvent?.Invoke(this, 100); 
            return memoryStream; 

        }

      
        /// <summary>
        /// Add Lap
        /// </summary>
        /// <param name="fitStream"></param>
        /// <param name="def"></param>
        /// <returns></returns>
        public static MemoryStream AddLaps(Stream fitStream, LapDef def)
        {
            FitDecoder fit = new FitDecoder(fitStream, Dynastream.Fit.File.Activity);
            fit.Decode();

            var msg = fit.Messages.Records.ToList();

            #region -- Get Field Names -- 
            var oldLaps = fit.Messages.Laps.ToList();

            List<string> fieldNames = new List<string>();
            foreach(var l in oldLaps)
            {
                var fields = oldLaps[0].Fields.Select(f => f.Name).ToList();

                fieldNames.AddRange(fields); 
            }
            fieldNames = fieldNames.Distinct().ToList();
            #region -- Removed the Fields -- 
            fieldNames.Remove("TotalDistance");
            fieldNames.Remove("Timestamp");
            fieldNames.Remove("TotalCycle");
            fieldNames.Remove("MessageIndex");
            fieldNames.Remove("Sport");
            fieldNames.Remove("Event");
            fieldNames.Remove("EventGroup");
            fieldNames.Remove("EventType");
            fieldNames.Remove("StartTime");
            fieldNames.Remove("TotalElapsedTime");
            fieldNames.Remove("TotalAscent");
            fieldNames.Remove("TotalDescent");
            fieldNames.Remove("TotalTimerTime");
            fieldNames.Remove("TotalMovingTime");
            fieldNames.Remove("Intensity");
            fieldNames.Remove("LapTrigger");
            fieldNames.Remove("EnhancedAvgSpeed");
            fieldNames.Remove("EnhancedMaxSpeed");
#if DEBUG
            fieldNames.ForEach(fn => Console.WriteLine(fn));
#endif
            #endregion 
            #endregion

            List<LapMesg> laps = new List<LapMesg>();

            var firstRecord = msg.First(o => o.GetFieldValue("Timestamp") != null);
            ushort index = 0; 
            if(def.LapType == LapType.Distance)
            {
                var currentDistance = def.Length;

                var lapRecords = msg.Where(o => o.GetDistance() <= currentDistance).ToList();
                var totalAscent = 0;
                var totalDescent = 0; 
                while(lapRecords.Any())
                {
                    float startTime = (UInt32)lapRecords.First(o => o.GetFieldValue("Timestamp") != null)?.GetFieldValue("Timestamp");
                    float endTime = (UInt32)lapRecords.Last(o => o.GetFieldValue("Timestamp") != null)?.GetFieldValue("Timestamp");

                    var firstLapRecord = lapRecords.Where(o => o.GetFieldValue("Timestamp") != null).First();

                    #region -- Altitude -- 
                    decimal ascent = 0;
                    decimal descent = 0;

                    var altitudeRecords = lapRecords.Where(o => o.GetAltitude() != null).ToList();
                    var previousAltitude = decimal.Parse(altitudeRecords[0].GetAltitude().ToString());
                    for(var a = 1; a < altitudeRecords.Count; a++)
                    {
                        var currentAltitude = decimal.Parse(altitudeRecords[a].GetAltitude().ToString());
                        var dif = currentAltitude - previousAltitude;

                        if (dif > 0) ascent += dif;
                        else if (dif < 0) descent += (-1 * dif);

                        previousAltitude = currentAltitude;
                    }

                    var maxAltitude = altitudeRecords.Average(o => o.GetEnhancedAltitude());
                    #endregion


#if DEBUG
                    firstLapRecord.Fields.ToList().ForEach(f =>
                    {
                        Console.WriteLine($" {f.Name}  {firstLapRecord.GetFieldValue(f.Name)}");
                    });
#endif
                    var lastRecord = lapRecords.Where(o => o.GetFieldValue("Timestamp") != null).Last();
                    var timeStamp = lastRecord.GetFieldValue("Timestamp");

                    LapMesg l = new LapMesg();
                    l.SetFieldValue("Timestamp", timeStamp);
                    l.SetFieldValue("StartTime", firstLapRecord.GetFieldValue("Timestamp"));
                    l.SetSport(oldLaps[0].GetSport());
                    l.SetEvent(oldLaps[0].GetEvent());
                    l.SetEventGroup(oldLaps[0].GetEventGroup());
                    l.SetEventType(oldLaps[0].GetEventType());
                    l.SetMessageIndex(index++);
                    l.SetTotalAscent((ushort)ascent);
                    l.SetTotalDescent((ushort)descent);
                    l.SetEnhancedMaxAltitude(maxAltitude);
                    l.SetLapTrigger(LapTrigger.Distance);


                    #region -- Elapse, Timer (Not Tested), Moving Time --
                    l.SetTotalElapsedTime((float)endTime - startTime);

                    var events = fit.Messages.Events.Where(o => (UInt32)o.GetFieldValue("Timestamp") > startTime && (UInt32)o.GetFieldValue("Timestamp") < endTime).ToList();
                    float totalTime = 0;
                    if (events.Any())
                    {
#if DEBUG
                        var timestart = startTime;
                        
                        foreach (var e in events)
                        {
                            if (e.GetEventType() == EventType.Stop)
                            {
                                UInt32 v = (UInt32)e.GetFieldValue("Timestamp");
                                UInt32 eventTimeStamp = (UInt32)(v - timestart);
                                totalTime += eventTimeStamp; 
                            }
                            else if (e.GetEventType() == EventType.Start)
                            {
                                timestart = (UInt32)e.GetFieldValue("Timestamp");
                            }
                        }
                        totalTime += (UInt32)(endTime - timestart);
                        l.SetTotalTimerTime(totalTime); 
#else
                    l.SetTotalTimerTime((float)endTime - startTime);
#endif
                    }
                    else
                    {
                        totalTime = (float)endTime - (float)startTime;
                        l.SetTotalTimerTime((float)endTime - (float)startTime);
                    }

                    var totalMovingTime = lapRecords.Where(o => o.GetSpeed() != null).Where(o => o.GetSpeed() > 0).Count();
                    l.SetTotalMovingTime(totalMovingTime);
                    #endregion


                    #region -- Enhanced Speed --
                    var distance = lastRecord.GetDistance() - firstRecord.GetDistance();
                    l.SetTotalDistance(distance);
                    l.SetEnhancedAvgSpeed((distance / totalTime));

                    var maxEnhancedSpeed = lapRecords.Where(o => o.GetEnhancedSpeed() != null).Max(o => o.GetEnhancedSpeed());
                    l.SetEnhancedMaxSpeed(maxEnhancedSpeed);
                    #endregion 

                    foreach (var n in fieldNames)
                    {
                        var adjustedName = n.Replace("Avg", "")
                                            .Replace("Total", "")
                                            .Replace("Start", "")
                                            .Replace("End", "")
                                            .Replace("Max", "");

                        if(n.StartsWith("Average") || n.StartsWith("Avg"))
                        {
                            var avg = lapRecords.Where(o => o.GetFieldValue(adjustedName) != null)
                                                .Average(o => Double.Parse(o.GetFieldValue(adjustedName).ToString()));

                            l.SetFieldValue(n, avg); 
                        }
                        else if (n.StartsWith("Total"))
                        {
                            var total = lapRecords.Where(o => o.GetFieldValue(adjustedName) != null)
                                                  .Sum(o => double.Parse(o.GetFieldValue(adjustedName).ToString()));

                            l.SetFieldValue(n, total); 
                        }
                        else if(n.StartsWith("Start"))
                        {
                            var start = lapRecords.Where(o => o.GetFieldValue(adjustedName) != null)
                                                  .First();

                            l.SetFieldValue(n, start.GetFieldValue(adjustedName)); 
                        }
                        else if(n.StartsWith("End"))
                        {
                            var end = lapRecords.Where(o => o.GetFieldValue(adjustedName) != null)
                                                .Last();

                            l.SetFieldValue(n, end.GetFieldValue(adjustedName)); 
                        }
                        else if(n.StartsWith("Max"))
                        {
                            var max = lapRecords.Where(o => o.GetFieldValue(adjustedName) != null)
                                                  .Max(o => o.GetFieldValue(adjustedName));

                            l.SetFieldValue(n, max); 
                                                    
                        }
                        else
                        { 
                            Console.WriteLine($"Unhandled {n}");
                        }
                    }

                    var lastDistance = lastRecord.GetDistance().Value; 
                    currentDistance = lastDistance + def.Length;
                    lapRecords = msg.Where(o => o.GetDistance() != null).Where(o => o.GetDistance().Value > lastDistance && o.GetDistance().Value < currentDistance).ToList();
                }
            }

#region -- Write The New File -- 
            var newMessage = new List<Mesg>();

#region -- Add the Messages that are not Record types -- 
            newMessage.AddRange(laps);
            newMessage.AddRange(fit.Messages.Records);
            newMessage.AddRange(fit.Messages.Events);
            newMessage.AddRange(fit.Messages.ClimbPros);
            newMessage.AddRange(fit.Messages.HeartRateVariabilites);
            newMessage.AddRange(fit.Messages.HeartRates);
            newMessage.AddRange(fit.Messages.SegmentLaps);

            newMessage.AddRange(fit.Messages.DeviceInfos);
            newMessage.AddRange(fit.Messages.Sessions);
#endregion


            var messageInNewFile = newMessage.OrderBy(m => m.GetFieldValue("Timestamp")).ToList();

            MemoryStream fitDest = new MemoryStream();
            // Create a FIT Encode object
            Encode encoder = new Encode(ProtocolVersion.V20);

            // Write the FIT header to the output stream
            encoder.Open(fitDest);

            // Write the messages to the file, in the proper sequence
            encoder.Write(fit.Messages.FileId);

            foreach (Mesg message in messageInNewFile)
            {
                encoder.Write(message);
            }

            encoder.Write(fit.Messages.Activity);

            encoder.Close();
#endregion

            return fitDest; 
        }

        /// <summary>
        /// Get The Sport from the fit file
        /// </summary>
        /// <param name="fitStream"></param>
        /// <returns></returns>
        public static Dynastream.Fit.Sport GetActivity(Stream fitStream)
        {
            FitDecoder fitFile = new FitDecoder(fitStream, Dynastream.Fit.File.Activity);
            fitFile.Decode();

            if(fitFile.Messages.Sessions.Count > 1)
            {
                return Dynastream.Fit.Sport.Multisport;
            }
            else
            {
                return fitFile.Messages.Sessions[0].GetSport().Value;
            }
        }

        /// <summary>
        /// Get Sport and SubSport of fit file
        /// </summary>
        /// <param name="fitStream"></param>
        /// <returns></returns>
        public static (Dynastream.Fit.Sport sport, Dynastream.Fit.SubSport subSport) GetSportAndSubSport(Stream fitStream)
        {
            FitDecoder fitFile = new FitDecoder(fitStream, Dynastream.Fit.File.Activity);
            fitFile.Decode();

            if(fitFile.Messages.Sessions.Count > 1)
            {
                return (Sport.Multisport, SubSport.Generic); 
            }
            else
            {
                var sport = fitFile.Messages.Sessions[0].GetSport().Value; 
                var subSport = fitFile.Messages.Sessions[0].GetSubSport().Value;
                fitFile = null; 
                
                return (sport, subSport); 
            }
        }

        public static Activity GetActivityInformation(Stream fitStream)
        {
            FitDecoder fitFile = new FitDecoder(fitStream, Dynastream.Fit.File.Activity);
            fitFile.Decode();

            if (fitFile.Messages.Activity == null) return null;
            
            var localTime = fitFile.Messages.Activity.GetLocalTimestamp(); 
            var localTimeX = new Dynastream.Fit.DateTime(localTime.Value);
            
            var startTime = fitFile.Messages.Activity.GetTimestamp().GetDateTime();
            var totalTime = fitFile.Messages.Activity.GetTotalTimerTime();
            var manufactureId = fitFile.Messages.FileId.GetManufacturer();  
                      
            Sport sport = Sport.Generic;
            SubSport subSport = SubSport.Generic;

            Activity activity = null; 
            var positionLat = fitFile.Messages.Sessions[0].GetStartPositionLat();
            var positionLon = fitFile.Messages.Sessions[0].GetStartPositionLong();

            if (positionLat != null && positionLon != null)
            {
                if (positionLat.Value == 0 && positionLon.Value == 0)
                {
                    positionLat = fitFile.Messages.Records[1].GetPositionLat();
                    positionLon = fitFile.Messages.Records[1].GetPositionLong();
                }
            }
            
            string sportName = ""; 
            if (fitFile.Messages.Sport != null)
            {
                try
                {
                    var bytesX = fitFile.Messages.Sport?.GetName();
                    sportName = Encoding.UTF8.GetString(bytesX);
                }
                catch (NullReferenceException)
                {
                    sportName = ""; 
                }
            }
            
            

            if(fitFile.Messages.Sessions.Count > 1)
            {
                sport = Sport.Multisport;

                var sports = fitFile.Messages.Sessions.Select(s => s.GetSport().Value.ToString());
                var totalDistance = fitFile.Messages.Sessions.Sum(s => s.GetTotalDistance());
                var totalCalories = fitFile.Messages.Sessions.Sum(s => s.GetTotalCalories());
                var avgSpeed = fitFile.Messages.Sessions.Average(s => s.GetEnhancedAvgSpeed());
                var avgHeartRate = (byte?)fitFile.Messages.Sessions.Average(s => s.GetAvgHeartRate());
                var totalAscent = fitFile.Messages.Sessions.Sum(s => s.GetTotalAscent());

                
                activity = new MultiSport()
                {
                    LocalTime = localTimeX.GetDateTime(),
                    StartTime = startTime,
                    TotalTimerTime = totalTime,
                    Sport = Sport.Multisport,
                    SubSport = SubSport.Generic,
                    Sports = sports.ToList(),
                    TotalDistance = totalDistance,
                    ManufactureId = manufactureId,
                    Calories = totalCalories,
                    AvgHeartRate = avgHeartRate,
                    AvgSpeed = avgSpeed,
                    TotalAscent = totalAscent,
                    PositionLat = positionLat,
                    PositionLon = positionLon,
                    SportName = sportName
                };

                return activity; 
            }
            else
            {
                sport = fitFile.Messages.Sessions[0].GetSport().Value; 
                subSport = fitFile.Messages.Sessions[0].GetSubSport().Value;

                activity = new Activity()
                {
                    LocalTime = localTimeX.GetDateTime(),
                    StartTime = startTime,
                    TotalTimerTime = totalTime,
                    Sport = sport,
                    SubSport = subSport,
                    ManufactureId = manufactureId,
                    TotalDistance = fitFile.Messages.Sessions[0].GetTotalDistance(),
                    AvgHeartRate = fitFile.Messages.Sessions[0].GetAvgHeartRate(),
                    Calories = fitFile.Messages.Sessions[0].GetTotalCalories(),
                    AvgSpeed = fitFile.Messages.Sessions[0].GetAvgSpeed() ?? 
                               fitFile.Messages.Sessions[0].GetEnhancedAvgSpeed(),
                    TotalAscent = fitFile.Messages.Sessions[0].GetTotalAscent(),
                    PositionLat = positionLat,
                    PositionLon = positionLon,
                    SportName = sportName
                };

                return activity; 
            }
        }

        /// <summary>
        /// Add Sub Sport
        /// </summary>
        /// <param name="fitStream"></param>
        /// <param name="subSport"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static MemoryStream AddSubSport(Stream fitStream, string subSport)
        {
            var sport = GetActivity(fitStream);
            string[] validSubSports = new string[] { "" }; 
            switch(sport)
            {
                case Sport.Running:
                    validSubSports = new string[]
                    {
                        "indoor running", "obstacle running", "street running", "track running", "treadmill running", "ultra run", "virtual run"
                    };
                    break;
                case Sport.Cycling:
                    validSubSports = new string[]
                    {
                        "bmx", "cycloscross", "downhill biking", "ebiking", "emountain biking", "gravel/unpaved cycling", "indoor cycling",
                        "mountain biking", "recumbent cycling", "road cycling", "track cycling", "virtual ride"
                    };
                    break;
                case Sport.Walking:
                    validSubSports = new string[]
                    {
                        "casual walking", "speed walking"
                    };
                    break; 
            }

            if(!validSubSports.Contains(subSport.ToLower()))
            {
                throw new Exception("Invalid Sub Sport"); 
            }

            SubSport? subSportType = null;
            switch(subSport.ToLower())
            {
                case "indoor running":
                    subSportType = SubSport.IndoorRunning;
                    break;
                case "obstacle running":
                    subSportType = SubSport.Obstacle;
                    break;
                case "street running":
                    subSportType = SubSport.Street;
                    break;
                case "track running":
                    subSportType = SubSport.Track;
                    break;
                case "treadmill running":
                    subSportType = SubSport.Treadmill;
                    break;
                case "ultra run":
                    subSportType = SubSport.Ultra;
                    break;
                case "virtual run":
                    subSportType = SubSport.VirtualActivity;
                    break;
                case "bmx":
                    subSportType = SubSport.Bmx;
                    break;
                case "cycloscross":
                    subSportType = SubSport.Cyclocross;
                    break;
                case "downhill biking":
                    subSportType = SubSport.Downhill;
                    break;
                case "ebiking":
                    subSportType = SubSport.EBikeFitness;
                    break;
                case "emountain biking":
                    subSportType = SubSport.EBikeMountain;
                    break;
                case "gravel/unpaved cycling":
                    subSportType = SubSport.GravelCycling;
                    break;
                case "indoor cycling":
                    subSportType = SubSport.IndoorCycling;
                    break;
                case "mountain biking":
                    subSportType = SubSport.Mountain;
                    break;
                case "recumbent cycling":
                    subSportType = SubSport.Recumbent;
                    break;
                case "road cycling":
                    subSportType = SubSport.Road;
                    break;
                case "track cycling":
                    subSportType = SubSport.TrackCycling;
                    break;
                case "virtual ride":
                    subSportType = SubSport.VirtualActivity;
                    break; 
            }


            return AddSubSport(fitStream, subSportType.Value); 
        }

        /// <summary>
        /// Add a subsport to the FIT File
        /// </summary>
        /// <param name="fitStream"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static MemoryStream AddSubSport(Stream fitStream, SubSport s)
        {
            MemoryStream fitDest = new MemoryStream(); 
            FitDecoder fit = new FitDecoder(fitStream, Dynastream.Fit.File.Activity);
            fit.Decode();

            if (fit.Messages.Sessions.Count > 1)
            {
                throw new Exception("This is a multi sport"); 
            }

            var session = fit.Messages.Sessions[0];
            session.SetSubSport(s);

#region -- Write The New File -- 
            var newMessage = new List<Mesg>();

#region -- Add the Messages that are not Record types -- 
            newMessage.AddRange(fit.Messages.Laps);
            newMessage.AddRange(fit.Messages.Records);
            newMessage.AddRange(fit.Messages.Events);
            newMessage.AddRange(fit.Messages.ClimbPros);
            newMessage.AddRange(fit.Messages.HeartRateVariabilites);
            newMessage.AddRange(fit.Messages.HeartRates);
            newMessage.AddRange(fit.Messages.SegmentLaps);
            newMessage.AddRange(fit.Messages.DeviceInfos);
            newMessage.AddRange(fit.Messages.Sessions);
#endregion


            var messageInNewFile = newMessage.OrderBy(m => m.GetFieldValue("Timestamp")).ToList();

            // Create a FIT Encode object
            Encode encoder = new Encode(ProtocolVersion.V20);

            // Write the FIT header to the output stream
            encoder.Open(fitDest);

            // Write the messages to the file, in the proper sequence
            encoder.Write(fit.Messages.FileId);

            foreach (Mesg message in messageInNewFile)
            {
                encoder.Write(message);
            }

            encoder.Write(fit.Messages.Activity);

            encoder.Close();
#endregion
            // Close the output stream
            return fitDest;
        }

        /// <summary>
        /// Change the sport
        /// </summary>
        /// <param name="fitStream"></param>
        /// <param name="s"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static MemoryStream ChangeSport(Stream fitStream, Sport s)
        {
            MemoryStream fitDest = new MemoryStream();
            FitDecoder fit = new FitDecoder(fitStream, Dynastream.Fit.File.Activity);
            fit.Decode();

            if (fit.Messages.Sessions.Count > 1)
            {
                throw new Exception("This is a multi sport");
            }


            var session = fit.Messages.Sessions[0];
            session.SetSport(s); 

#region -- Write The New File -- 
            var newMessage = new List<Mesg>();

#region -- Add the Messages that are not Record types -- 
            newMessage.AddRange(fit.Messages.Laps);
            newMessage.AddRange(fit.Messages.Records);
            newMessage.AddRange(fit.Messages.Events);
            newMessage.AddRange(fit.Messages.ClimbPros);
            newMessage.AddRange(fit.Messages.HeartRateVariabilites);
            newMessage.AddRange(fit.Messages.HeartRates);
            newMessage.AddRange(fit.Messages.SegmentLaps);

            newMessage.AddRange(fit.Messages.DeviceInfos);
            newMessage.AddRange(fit.Messages.Sessions);
#endregion


            var messageInNewFile = newMessage.OrderBy(m => m.GetFieldValue("Timestamp")).ToList();

            // Create a FIT Encode object
            Encode encoder = new Encode(ProtocolVersion.V20);

            // Write the FIT header to the output stream
            encoder.Open(fitDest);

            // Write the messages to the file, in the proper sequence
            encoder.Write(fit.Messages.FileId);

            foreach (Mesg message in messageInNewFile)
            {
                encoder.Write(message);
            }

            encoder.Write(fit.Messages.Activity);

            encoder.Close();
#endregion
            // Close the output stream
            return fitDest;
        }

        public bool CheckFitFile(Stream fitStream)
        {
            FitDecoder fitFile = new FitDecoder(fitStream, Dynastream.Fit.File.Activity);
            fitFile.Decode();

            var sessionCount = fitFile.Messages.Sessions.Count;
            var totalDistance = fitFile.Messages.Sessions[0].GetTotalDistance();
            Console.WriteLine($"Session Count {sessionCount}  Total Distance[0]: {totalDistance}");
            return (sessionCount > 0);
        }
        
    }
}