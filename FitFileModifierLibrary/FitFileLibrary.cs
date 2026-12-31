using Dynastream.Fit;
using System.Text;
using FitFileModifierLibrary.Data.Activity;
using FitFileModifierLibrary.Data.Model;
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
        public event EventHandler<ClimbDetectedEventArgs> ClimbDetectedEvent;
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
        /// Merge Garmin activity data with Zwift speed, distance, elevation, and location data.
        /// Garmin's other activity data is retained, and lap/session totals are recalculated.
        /// </summary>
        /// <param name="garminStream">Bike computer FIT file.</param>
        /// <param name="zwiftStreams">Zwift FIT files.</param>
        /// <exception cref="Exception"></exception>
        public async Task<MemoryStream> MergeFile(Stream garminStream, List<Stream> zwiftStreams)
        {
            async Task Log(string message)
            {
                var handler = ConsoleMessageEvent;
                if (handler != null) await handler(this, message);
            }

            #region -- Read Zwift File --
            // Treat each virtual file as a consecutive segment, preserving its distance
            // contribution while making the combined distance continuous.
            List<ExtendedRecordMesg> zwiftRecords = new List<ExtendedRecordMesg>();
            var zwiftSegments = new List<(List<ExtendedRecordMesg> Records, uint StartTimestamp, uint EndTimestamp)>();
            Sport? zwiftSport = null;
            foreach (var zwiftStream in zwiftStreams)
            {
                FitDecoder fitZwift = new FitDecoder(zwiftStream, Dynastream.Fit.File.Activity);
                
                fitZwift.Decode();
                if (fitZwift.Messages.Sessions.Count == 0)
                {
                    throw new Exception("The virtual file does not contain a session");
                }

                if (zwiftSport == null)
                {
                    zwiftSport = fitZwift.Messages.Sessions[0].GetSport(); 
                }
                else if (zwiftSport != fitZwift.Messages.Sessions[0].GetSport())
                {
                    throw new Exception($"The virtual files Session Sports do not match {zwiftSport?.ToString()} != {fitZwift.Messages.Sessions[0].GetSport()?.ToString()}"); 
                }

                if (PercentageDoneEvent != null) await PercentageDoneEvent.Invoke(this, 10);
                
                var records = fitZwift.Messages.Records
                    .Where(record => record.GetFieldValue("Timestamp") != null)
                    .OrderBy(record => (uint)record.GetFieldValue("Timestamp"))
                    .ToList();
                if (records.Count == 0)
                {
                    throw new Exception("The virtual file does not contain timestamped records");
                }

                zwiftSegments.Add((
                    records,
                    (uint)records[0].GetFieldValue("Timestamp"),
                    (uint)records[^1].GetFieldValue("Timestamp")));
            }

            if (zwiftSegments.Count == 0)
            {
                throw new Exception("At least one virtual file is required");
            }

            zwiftSegments = zwiftSegments
                .OrderBy(segment => segment.StartTimestamp)
                .ToList();

            var detectedClimbs = new List<ClimbDetectedEventArgs>();

            float cumulativeVirtualDistance = 0;
            uint previousSegmentEnd = 0;
            for (var segmentIndex = 0; segmentIndex < zwiftSegments.Count; segmentIndex++)
            {
                var segment = zwiftSegments[segmentIndex];
                if (segmentIndex > 0 && segment.StartTimestamp <= previousSegmentEnd)
                {
                    throw new Exception("Virtual files overlap in time; provide consecutive, non-overlapping segments");
                }

                var distanceRecords = segment.Records
                    .Where(record => record.GetDistance() != null)
                    .ToList();
                if (distanceRecords.Count > 0)
                {
                    var segmentStartDistance = distanceRecords[0].GetDistance()!.Value;
                    var segmentEndDistance = distanceRecords[^1].GetDistance()!.Value;
                    if (segmentEndDistance < segmentStartDistance)
                    {
                        throw new Exception("A virtual file's distance decreases over time");
                    }

                    foreach (var record in distanceRecords)
                    {
                        record.SetDistance(
                            record.GetDistance()!.Value - segmentStartDistance + cumulativeVirtualDistance);
                    }

                    var segmentDistance = segmentEndDistance - segmentStartDistance;
                    cumulativeVirtualDistance += segmentDistance;
                    await Log(
                        $"Virtual segment {segmentIndex + 1} distance: {segmentDistance} m; " +
                        $"cumulative distance: {cumulativeVirtualDistance} m");
                }

                zwiftRecords.AddRange(segment.Records);
                previousSegmentEnd = segment.EndTimestamp;
            }

            zwiftRecords = zwiftRecords
                .OrderBy(record => (uint)record.GetFieldValue("Timestamp"))
                .ToList();

            // Check to ensure we have a zwift sport (should be cycling)
            if(zwiftSport == null)
            {
                throw new Exception("Couldn't get a virtual sport");
            }
            #endregion

            #region -- Read Garmin File -- 
            FitDecoder fitGarmin = new FitDecoder(garminStream, Dynastream.Fit.File.Activity);

            fitGarmin.Decode();

            var bikeSession = fitGarmin.Messages.Sessions.Where(o => o.GetSport() == Sport.Cycling).ToList();
            if (bikeSession.Count != 1) throw new Exception("Expected exactly one cycling session");
            if (PercentageDoneEvent != null) await PercentageDoneEvent.Invoke(this, 20);
            #endregion
            
            #region -- Check to ensure sports match -- 
            if (fitGarmin.Messages.Sessions[0].GetSport() != zwiftSport)
            {
                throw new Exception("Session Sports do not match"); 
            }
            #endregion
            
            #region -- Records -- 
            // Keep each Garmin record as the base so its heart rate, power, and other fields survive.
            var garminRecords = fitGarmin.Messages.Records
                .Where(record => record.GetFieldValue("Timestamp") != null)
                .OrderBy(o => o.GetTimestamp().GetTimeStamp())
                .ToList();
            if (garminRecords.Count == 0)
            {
                throw new Exception("The bike computer file does not contain timestamped records");
            }

            var garminStartTimestamp = (uint)garminRecords[0].GetFieldValue("Timestamp");
            var zwiftStartTimestamp = (uint)zwiftRecords[0].GetFieldValue("Timestamp");
            // Align elapsed time from each file's first sample; their clock start times can differ.
            uint ToZwiftTimestamp(uint garminTimestamp) =>
                zwiftStartTimestamp + (garminTimestamp - garminStartTimestamp);

            var newMessage = new List<Mesg>();

            float distance = 0;
            uint? previousTimeStamp = null;
            double? previousSpeed = null;
            var timerPaused = false;
            var zwiftIndex = 0;
            // Limit interpolation to a 5-second bracket or a sample within 2 seconds.
            const uint maxInterpolationGapSeconds = 5;
            const uint maxNearestSampleSeconds = 2;

            double? ReadZwiftAltitude(ExtendedRecordMesg record) =>
                record.GetAltitude() ?? record.GetEnhancedAltitude();
            double? ReadZwiftSpeed(ExtendedRecordMesg record) =>
                record.GetSpeed() ?? record.GetEnhancedSpeed();
            double? ReadZwiftDistance(ExtendedRecordMesg record) => record.GetDistance();
            double? ReadZwiftField(ExtendedRecordMesg record, string name)
            {
                var value = record.GetFieldValue(name);
                return value == null ? null : Convert.ToDouble(value);
            }

            // Find the surrounding Zwift samples. Interpolate only across short gaps, or use a
            // nearby sample; return null for longer gaps rather than copying stale data.
            double? InterpolateZwiftValue(uint timestamp, Func<ExtendedRecordMesg, double?> getValue)
            {
                while (zwiftIndex < zwiftRecords.Count &&
                       (uint)zwiftRecords[zwiftIndex].GetFieldValue("Timestamp") < timestamp)
                {
                    zwiftIndex++;
                }

                var after = zwiftIndex < zwiftRecords.Count ? zwiftRecords[zwiftIndex] : null;
                var before = zwiftIndex > 0 ? zwiftRecords[zwiftIndex - 1] : null;
                if (after != null && (uint)after.GetFieldValue("Timestamp") == timestamp)
                {
                    var exactValue = getValue(after);
                    if (exactValue != null) return exactValue;
                }

                var beforeTimestamp = before == null ? (uint?)null : (uint)before.GetFieldValue("Timestamp");
                var afterTimestamp = after == null ? (uint?)null : (uint)after.GetFieldValue("Timestamp");
                var beforeValue = before == null ? null : getValue(before);
                var afterValue = after == null ? null : getValue(after);

                if (beforeTimestamp != null && afterTimestamp != null &&
                    afterTimestamp > beforeTimestamp &&
                    afterTimestamp - beforeTimestamp <= maxInterpolationGapSeconds &&
                    beforeValue != null && afterValue != null)
                {
                    var proportion = (double)(timestamp - beforeTimestamp.Value) /
                                    (afterTimestamp.Value - beforeTimestamp.Value);
                    return beforeValue + (afterValue - beforeValue) * proportion;
                }

                if (beforeTimestamp != null &&
                    timestamp - beforeTimestamp.Value <= maxNearestSampleSeconds && beforeValue != null)
                    return beforeValue;
                if (afterTimestamp != null &&
                    afterTimestamp.Value - timestamp <= maxNearestSampleSeconds && afterValue != null)
                    return afterValue;

                return null;
            }

            foreach (var garminR in garminRecords)
            {
                uint garminTimeStamp = (uint)garminR.GetFieldValue("Timestamp");
                var zwiftTimestamp = ToZwiftTimestamp(garminTimeStamp);
                var newRec = garminR;

                var zwiftSpeed = InterpolateZwiftValue(zwiftTimestamp, ReadZwiftSpeed);
                var zwiftDistance = InterpolateZwiftValue(zwiftTimestamp, ReadZwiftDistance);
                var speed = zwiftSpeed ?? garminR.GetSpeed() ?? garminR.GetEnhancedSpeed();
                // FIT speed is meters/second and distance is meters. When Zwift distance is
                // missing, integrate the average speed over the elapsed seconds between records.
                if (garminR.EventType == EventType.Stop)
                {
                    timerPaused = true;
                    previousTimeStamp = null;
                    previousSpeed = null;
                }
                else if (garminR.EventType == EventType.Start)
                {
                    timerPaused = false;
                    previousTimeStamp = garminTimeStamp;
                    previousSpeed = 0;
                }

                if (speed != null)
                {
                    if (zwiftDistance == null && !timerPaused &&
                        previousTimeStamp != null && previousSpeed != null &&
                        garminTimeStamp > previousTimeStamp.Value)
                    {
                        var elapsedSeconds = garminTimeStamp - previousTimeStamp.Value;
                        distance += (float)((previousSpeed.Value + speed.Value) * 0.5 * elapsedSeconds);
                    }

                    newRec.SetSpeed((float)speed.Value);
                    previousSpeed = timerPaused ? 0 : speed;
                }

                if (zwiftDistance != null) distance = (float)zwiftDistance.Value;
                newRec.SetDistance(distance);

                // Replace elevation and coordinates only when a corresponding Zwift value exists.
                var altitude = InterpolateZwiftValue(zwiftTimestamp, ReadZwiftAltitude);
                if (altitude != null) newRec.SetAltitude((float)altitude.Value);

                var latitude = InterpolateZwiftValue(zwiftTimestamp, record =>
                    ReadZwiftField(record, "PositionLat"));
                var longitude = InterpolateZwiftValue(zwiftTimestamp, record =>
                    ReadZwiftField(record, "PositionLong"));
                if (latitude != null && longitude != null)
                {
                    newRec.SetFieldValue("PositionLat", (int)Math.Round(latitude.Value));
                    newRec.SetFieldValue("PositionLong", (int)Math.Round(longitude.Value));
                }

#if DEBUG
                if (ConsoleMessageEvent != null)
                    await Log($"Distance: {newRec.GetDistance()}    Speed: {newRec.GetSpeed()}  Altitude: {altitude}");
#endif

                newMessage.Add(newRec);
                if (speed != null) previousTimeStamp = garminTimeStamp;
            }

            var mergedClimbSamples = newMessage
                .OfType<ExtendedRecordMesg>()
                .Where(record =>
                    record.GetFieldValue("Timestamp") != null &&
                    record.GetDistance() != null &&
                    (record.GetAltitude() != null || record.GetEnhancedAltitude() != null))
                .Select(record =>
                {
                    var altitude = record.GetAltitude() ?? record.GetEnhancedAltitude();
                    var lat = record.GetFieldValue("PositionLat");
                    var lon = record.GetFieldValue("PositionLong");
                    return new
                    {
                        Timestamp = (uint)record.GetFieldValue("Timestamp"),
                        Distance = record.GetDistance()!.Value,
                        Altitude = altitude!.Value,
                        PositionLat = lat == null ? (int?)null : Convert.ToInt32(lat),
                        PositionLong = lon == null ? (int?)null : Convert.ToInt32(lon)
                    };
                })
                .GroupBy(sample => sample.Distance)
                .Select(group => group.First())
                .OrderBy(sample => sample.Distance)
                .ToList();

            var uphillWindows = new List<(float StartDistance, float EndDistance,
                uint StartTimestamp, uint EndTimestamp,
                int? StartPositionLat, int? StartPositionLong,
                int? EndPositionLat, int? EndPositionLong)>();

            for (var startIndex = 0; startIndex < mergedClimbSamples.Count; startIndex++)
            {
                var windowStart = mergedClimbSamples[startIndex];
                var endIndex = startIndex + 1;
                while (endIndex < mergedClimbSamples.Count &&
                       mergedClimbSamples[endIndex].Distance - windowStart.Distance < 100)
                {
                    endIndex++;
                }
                if (endIndex >= mergedClimbSamples.Count) continue;

                var windowEnd = mergedClimbSamples[endIndex];
                var horizontalDistance = windowEnd.Distance - windowStart.Distance;
                if (horizontalDistance < 50) continue;

                var grade = (windowEnd.Altitude - windowStart.Altitude) /
                            horizontalDistance * 100;
                if (grade >= 2.5)
                {
                    uphillWindows.Add((
                        windowStart.Distance,
                        windowEnd.Distance,
                        windowStart.Timestamp,
                        windowEnd.Timestamp,
                        windowStart.PositionLat,
                        windowStart.PositionLong,
                        windowEnd.PositionLat,
                        windowEnd.PositionLong));
                }
            }

            var climbRanges = new List<(float StartDistance, float EndDistance,
                uint StartTimestamp, uint EndTimestamp,
                int? StartPositionLat, int? StartPositionLong,
                int? EndPositionLat, int? EndPositionLong)>();
            foreach (var window in uphillWindows)
            {
                if (climbRanges.Count == 0)
                {
                    climbRanges.Add(window);
                    continue;
                }

                var lastIndex = climbRanges.Count - 1;
                var lastRange = climbRanges[lastIndex];
                if (window.StartDistance <= lastRange.EndDistance + 100)
                {
                    climbRanges[lastIndex] = (
                        lastRange.StartDistance,
                        Math.Max(lastRange.EndDistance, window.EndDistance),
                        lastRange.StartTimestamp,
                        window.EndTimestamp,
                        lastRange.StartPositionLat,
                        lastRange.StartPositionLong,
                        window.EndPositionLat,
                        window.EndPositionLong);
                }
                else
                {
                    climbRanges.Add(window);
                }
            }

            foreach (var range in climbRanges)
            {
                var climbSamplesInRange = mergedClimbSamples
                    .Where(sample => sample.Distance >= range.StartDistance &&
                                     sample.Distance <= range.EndDistance)
                    .ToList();
                if (climbSamplesInRange.Count < 2) continue;

                var length = range.EndDistance - range.StartDistance;
                var startAltitude = climbSamplesInRange[0].Altitude;
                var endAltitude = climbSamplesInRange[^1].Altitude;
                var gain = endAltitude - startAltitude;
                var averageGrade = length > 0 ? gain / length * 100 : 0;

                if (length < 250 || gain < 20 || averageGrade < 2.5) continue;

                var maxGrade = 0d;
                for (var index = 1; index < climbSamplesInRange.Count; index++)
                {
                    var previous = climbSamplesInRange[index - 1];
                    var current = climbSamplesInRange[index];
                    var sampleLength = current.Distance - previous.Distance;
                    if (sampleLength <= 0 || sampleLength > 100) continue;

                    var sampleGrade = (current.Altitude - previous.Altitude) /
                                      sampleLength * 100;
                    maxGrade = Math.Max(maxGrade, sampleGrade);
                }

                var climb = new ClimbDetectedEventArgs
                {
                    StartPositionMeters = range.StartDistance,
                    EndPositionMeters = range.EndDistance,
                    AverageGradePercent = averageGrade,
                    MaxGradePercent = Math.Max(0, maxGrade),
                    ElevationGainMeters = gain,
                    LengthMeters = length,
                    StartTimestamp = new Dynastream.Fit.DateTime(range.StartTimestamp).GetDateTime(),
                    EndTimestamp = new Dynastream.Fit.DateTime(range.EndTimestamp).GetDateTime(),
                    StartPositionLat = range.StartPositionLat,
                    StartPositionLong = range.StartPositionLong,
                    EndPositionLat = range.EndPositionLat,
                    EndPositionLong = range.EndPositionLong
                };
                detectedClimbs.Add(climb);

                await Log(
                    $"Climb detected: {range.StartDistance:F0}-{range.EndDistance:F0} m; " +
                    $"avg {averageGrade:F1}%, max {Math.Max(0, maxGrade):F1}%");
                ClimbDetectedEvent?.Invoke(this, climb);
            }

            await Log($"Virtual elevation samples: {mergedClimbSamples.Count}; " +
                      $"climbs detected: {detectedClimbs.Count}");
            if (PercentageDoneEvent != null) await PercentageDoneEvent.Invoke(this, 30);
            #endregion

            #region -- Set Laps -- 
            var laps = fitGarmin.Messages.Laps.ToList();
            var newLaps = new List<LapMesg>();
            // Use one continuous elevation sequence for activity totals and assign each change
            // to the lap containing its later sample, avoiding double-counting lap boundaries.
            var altitudeSamples = newMessage
                .Where(message => message.GetFieldValue("Timestamp") != null &&
                                  message.GetFieldValue("Altitude") != null)
                .OrderBy(message => (uint)message.GetFieldValue("Timestamp"))
                .ToList();
            var lapAscent = new decimal[laps.Count];
            var lapDescent = new decimal[laps.Count];
            decimal activityAscent = 0;
            decimal activityDescent = 0;

            int GetLapIndexForTimestamp(uint timestamp)
            {
                var matchingLapIndex = -1;
                uint matchingLapStart = 0;
                var fallbackLapIndex = -1;
                uint fallbackLapStart = 0;

                for (var index = 0; index < laps.Count; index++)
                {
                    var lapStart = (uint)laps[index].GetFieldValue("StartTime");
                    var lapEnd = laps[index].GetTimestamp().GetTimeStamp();
                    if (lapStart <= timestamp &&
                        (fallbackLapIndex == -1 || lapStart >= fallbackLapStart))
                    {
                        fallbackLapIndex = index;
                        fallbackLapStart = lapStart;
                    }

                    if (timestamp > lapStart && timestamp <= lapEnd &&
                        (matchingLapIndex == -1 || lapStart >= matchingLapStart))
                    {
                        matchingLapIndex = index;
                        matchingLapStart = lapStart;
                    }
                }

                return matchingLapIndex >= 0 ? matchingLapIndex : fallbackLapIndex;
            }

            for (var index = 1; index < altitudeSamples.Count; index++)
            {
                var previousAltitude = Convert.ToDecimal(altitudeSamples[index - 1].GetFieldValue("Altitude"));
                var currentAltitude = Convert.ToDecimal(altitudeSamples[index].GetFieldValue("Altitude"));
                var difference = currentAltitude - previousAltitude;
                var currentTimestamp = (uint)altitudeSamples[index].GetFieldValue("Timestamp");
                var lapIndex = GetLapIndexForTimestamp(currentTimestamp);

                // Ignore jumps of 50 meters or more as likely elevation spikes.
                if (difference < 50 && difference > -50)
                {
                    if (difference > 0)
                    {
                        activityAscent += difference;
                        if (lapIndex >= 0) lapAscent[lapIndex] += difference;
                    }
                    else if (difference < 0)
                    {
                        activityDescent += Math.Abs(difference);
                        if (lapIndex >= 0) lapDescent[lapIndex] += Math.Abs(difference);
                    }
                }
            }

            void ReconcileLapTotal(
                decimal activityTotal,
                decimal[] lapTotals,
                Func<LapMesg, ushort?> getTotal,
                Action<LapMesg, ushort> setTotal)
            {
                // FIT lap ascent/descent fields are whole meters. Distribute rounding remainder
                // so the sum of rounded lap totals equals the rounded activity total.
                var adjustment = (int)Math.Round(activityTotal) -
                                 newLaps.Sum(lap => (int)(getTotal(lap) ?? 0));
                if (adjustment == 0 || newLaps.Count == 0) return;

                var adjustmentDirection = Math.Sign(adjustment);
                var lapOrder = Enumerable.Range(0, newLaps.Count)
                    .OrderByDescending(index => adjustmentDirection > 0
                        ? lapTotals[index] - Math.Floor(lapTotals[index])
                        : Math.Ceiling(lapTotals[index]) - lapTotals[index])
                    .ToList();

                while (adjustment != 0)
                {
                    var changed = false;
                    foreach (var index in lapOrder)
                    {
                        var currentTotal = (int)(getTotal(newLaps[index]) ?? 0);
                        var adjustedTotal = currentTotal + adjustmentDirection;
                        if (adjustedTotal < 0 || adjustedTotal > ushort.MaxValue) continue;

                        setTotal(newLaps[index], (ushort)adjustedTotal);
                        adjustment -= adjustmentDirection;
                        changed = true;
                        if (adjustment == 0) break;
                    }

                    if (!changed) break;
                }
            }

            for (var lapIndex = 0; lapIndex < laps.Count; lapIndex++)
            {
                var l = laps[lapIndex];
                var newLap = l;

                var startTime = (uint)l.GetFieldValue("StartTime");
                var durationTime = (Single)l.GetFieldValue("TotalElapsedTime");
                // The lap timestamp is its actual end; elapsed time can be fractional and rounded.
                var endTime = l.GetTimestamp().GetTimeStamp();

                var lapRecords = newMessage.Where(o => o.GetFieldValue("Timestamp") != null &&
                                                       (uint)o.GetFieldValue("Timestamp") >= startTime &&
                                                       (uint)o.GetFieldValue("Timestamp") <= endTime)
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
                    // Interpolate cumulative distance at the lap boundaries, then subtract.
                    var beforeStart = newMessage.LastOrDefault(o => o.GetFieldValue("Timestamp") != null &&
                                                                    (uint)o.GetFieldValue("Timestamp") <= startTime);
                    var afterStart = newMessage.FirstOrDefault(o => o.GetFieldValue("Timestamp") != null &&
                                                                    (uint)o.GetFieldValue("Timestamp") >= startTime);
                    var beforeEnd = newMessage.LastOrDefault(o => o.GetFieldValue("Timestamp") != null &&
                                                                  (uint)o.GetFieldValue("Timestamp") <= endTime);
                    var afterEnd = newMessage.FirstOrDefault(o => o.GetFieldValue("Timestamp") != null &&
                                                                  (uint)o.GetFieldValue("Timestamp") >= endTime);

                    float DistanceAtBoundary(Mesg? before, Mesg? after, double timestamp)
                    {
                        if (before == null) return after == null ? 0 : Convert.ToSingle(after.GetFieldValue("Distance") ?? 0);
                        var beforeTimestamp = (uint)before.GetFieldValue("Timestamp");
                        var beforeDistance = Convert.ToSingle(before.GetFieldValue("Distance") ?? 0);
                        if (after == null) return beforeDistance;

                        var afterTimestamp = (uint)after.GetFieldValue("Timestamp");
                        var afterDistance = Convert.ToSingle(after.GetFieldValue("Distance") ?? beforeDistance);
                        if (beforeTimestamp == afterTimestamp) return beforeDistance;

                        var fraction = (timestamp - beforeTimestamp) / (afterTimestamp - beforeTimestamp);
                        return beforeDistance + (float)((afterDistance - beforeDistance) * fraction);
                    }

                    var startDistance = DistanceAtBoundary(beforeStart, afterStart, startTime);
                    var endDistance = DistanceAtBoundary(beforeEnd, afterEnd, endTime);
                    dist = Math.Max(0, endDistance - startDistance);
                    newLap.SetTotalDistance(dist);
                }
                
                #endregion

                #region -- Altitude -- 
                {
                    var totalAscent = Math.Min(Math.Round(lapAscent[lapIndex]), ushort.MaxValue);
                    var totalDescent = Math.Min(Math.Round(lapDescent[lapIndex]), ushort.MaxValue);
                    newLap.SetTotalAscent((ushort)totalAscent);
                    newLap.SetTotalDescent((ushort)totalDescent);

                    var altRecords = lapRecords.Where(o => o.GetFieldValue("Altitude") != null).ToList();
                    if (altRecords.Any(o => Convert.ToSingle(o.GetFieldValue("Altitude")) != 0))
                    {
                        var nonZeroAltitudeRecords = altRecords
                            .Where(o => Convert.ToSingle(o.GetFieldValue("Altitude")) != 0)
                            .ToList();
                        newLap.SetAvgAltitude(nonZeroAltitudeRecords.Average(o => Convert.ToSingle(o.GetFieldValue("Altitude"))));
                        newLap.SetMaxAltitude(altRecords.Max(o => Convert.ToSingle(o.GetFieldValue("Altitude"))));
                        newLap.SetMinAltitude(nonZeroAltitudeRecords.Min(o => Convert.ToSingle(o.GetFieldValue("Altitude"))));
                    }
                }
                #endregion

                #region -- Speed -- 
                {
                    var speedRecs = lapRecords.Where(o => o.GetFieldValue("Speed") != null).ToList();
                    if (speedRecs.Any())
                    {
                        var timerTime = newLap.GetTotalTimerTime() ?? durationTime;
                        if (timerTime > 0)
                        {
                            var averageSpeed = dist / timerTime;
                            newLap.SetAvgSpeed(averageSpeed);
                            newLap.SetEnhancedAvgSpeed(averageSpeed);
                        }
                        newLap.SetMaxSpeed(speedRecs.Max(o => (float)o.GetFieldValue("Speed")));
                    }
                    else if (durationTime > 0)
                    {
                        var averageSpeed = dist / durationTime;
                        newLap.SetAvgSpeed(averageSpeed);
                        newLap.SetEnhancedAvgSpeed(averageSpeed);
                    }
                }
                #endregion

                newLaps.Add(newLap);
                
            }

            ReconcileLapTotal(activityAscent, lapAscent, lap => lap.GetTotalAscent(), (lap, total) => lap.SetTotalAscent(total));
            ReconcileLapTotal(activityDescent, lapDescent, lap => lap.GetTotalDescent(), (lap, total) => lap.SetTotalDescent(total));

            if (PercentageDoneEvent != null) await PercentageDoneEvent.Invoke(this, 40);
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

                if (PercentageDoneEvent != null) await PercentageDoneEvent.Invoke(this, 45);
            }
            #endregion

            #region -- Distance / Speed -- 
            {
                // The last merged record holds cumulative distance; compute session average from
                // that total and the Garmin timer duration instead of averaging lap averages.
                var totalDistance = newMessage
                    .OfType<ExtendedRecordMesg>()
                    .LastOrDefault()
                    ?.GetDistance() ?? 0;
                newSession.SetTotalDistance(totalDistance);

                var totalElapsedTime = newSession.GetTotalTimerTime() ?? 0;
                if (totalElapsedTime > 0)
                {
                    var averageSpeed = totalDistance / totalElapsedTime;
                    newSession.SetAvgSpeed(averageSpeed);
                    newSession.SetEnhancedAvgSpeed(averageSpeed);
                }
                float? maxSpeed = 0; 

                newLaps.ForEach(ms => { 
                    if(ms.GetMaxSpeed() != null) { 
                        if(ms.GetMaxSpeed() > maxSpeed) { 
                            maxSpeed = ms.GetMaxSpeed();
                        }

                    } 
                }); 
                
                if(maxSpeed > 0) newSession.SetMaxSpeed(maxSpeed);
                
                if (PercentageDoneEvent != null) await PercentageDoneEvent.Invoke(this, 50);
            }

            #endregion

            #region -- Altitude -- 
            {
                // Reuse the continuous record-to-record elevation changes so lap rounding does
                // not inflate the session ascent or descent.
                decimal? totalAscent = activityAscent;
                decimal? totalDescent = activityDescent;

                var nonZeroSessionAltitudeSamples = altitudeSamples
                    .Where(message => Convert.ToSingle(message.GetFieldValue("Altitude")) != 0)
                    .ToList();
                float? sessionMinAlt = nonZeroSessionAltitudeSamples.Count > 0
                    ? nonZeroSessionAltitudeSamples.Min(message => Convert.ToSingle(message.GetFieldValue("Altitude")))
                    : null;
                float? sessionMaxAlt = nonZeroSessionAltitudeSamples.Count > 0
                    ? nonZeroSessionAltitudeSamples.Max(message => Convert.ToSingle(message.GetFieldValue("Altitude")))
                    : null;

                await Log($"Total Ascent: {totalAscent}");
                Console.WriteLine($"Total Descent: {totalDescent}");
                
                
                if(totalAscent != null) { 
                    if(totalAscent < 0) totalAscent = 0; 
                    else if (totalAscent > ushort.MaxValue) totalAscent = ushort.MaxValue;
                    await Log($"Adjusted Total  Ascent {totalAscent}");
                    newSession.SetTotalAscent((ushort)Math.Round(totalAscent.Value));
                }
                if(totalDescent != null) { 
                    if(totalDescent < 0) totalDescent = 0; 
                    else if (totalDescent > ushort.MaxValue) totalDescent = ushort.MaxValue;
                    await Log($"Adjusted Total Descent {totalDescent}");
                    newSession.SetTotalDescent((ushort)Math.Round(totalDescent.Value));
                }

                if (sessionMinAlt != null) newSession.SetMinAltitude(sessionMinAlt);
                if (sessionMaxAlt != null) newSession.SetMaxAltitude(sessionMaxAlt);

                if (PercentageDoneEvent != null) await PercentageDoneEvent.Invoke(this, 55);
            }
            #endregion
            
            if (PercentageDoneEvent != null) await PercentageDoneEvent.Invoke(this, 57);
            newSession.SetSubSport(SubSport.VirtualActivity);
            #endregion

            await Log($"Session:      Avg Speed {newSession.GetAvgSpeed()} Distance: {newSession.GetTotalDistance()}");
            
            #region -- Add the Messages that are not Record types -- 
            // Keep Garmin's other activity message types; only the record measurements above
            // are replaced with Zwift data.

            newMessage.AddRange(fitGarmin.Messages.Events); 
            await Log($"Added Events {fitGarmin.Messages.Events.Count}");
            ushort climbNumber = 1;
            foreach (var climb in detectedClimbs)
            {
                var recordsAtDistance = newMessage
                    .OfType<ExtendedRecordMesg>()
                    .Where(record =>
                        record.GetDistance() != null &&
                        record.GetFieldValue("Timestamp") != null)
                    .ToList();

                var startRecord = recordsAtDistance
                    .OrderBy(record =>
                        Math.Abs(record.GetDistance()!.Value - climb.StartPositionMeters))
                    .FirstOrDefault();
                var endRecord = recordsAtDistance
                    .OrderBy(record =>
                        Math.Abs(record.GetDistance()!.Value - climb.EndPositionMeters))
                    .FirstOrDefault();
                if (startRecord == null || endRecord == null) continue;

                var startTimestamp = startRecord.GetTimestamp();
                var endTimestamp = endRecord.GetTimestamp();
                if (startTimestamp == null || endTimestamp == null) continue;

                byte climbCategory;
                if (climb.AverageGradePercent >= 8) climbCategory = 4;
                else if (climb.AverageGradePercent >= 6) climbCategory = 3;
                else if (climb.AverageGradePercent >= 4) climbCategory = 2;
                else if (climb.AverageGradePercent >= 2.5) climbCategory = 1;
                else climbCategory = 0;

                var approachDistance = Math.Max(0, climb.StartPositionMeters - 100);
                var approachRecord = recordsAtDistance
                    .OrderBy(record =>
                        Math.Abs(record.GetDistance()!.Value - approachDistance))
                    .FirstOrDefault();
                if (approachRecord?.GetTimestamp() != null)
                {
                    var approachClimb = new ClimbProMesg();
                    approachClimb.SetTimestamp(approachRecord.GetTimestamp());
                    approachClimb.SetClimbNumber(climbNumber);
                    approachClimb.SetClimbProEvent(ClimbProEvent.Approach);
                    approachClimb.SetClimbCategory(climbCategory);
                    approachClimb.SetCurrentDist(approachRecord.GetDistance());
                    approachClimb.SetPositionLat(approachRecord.GetFieldValue("PositionLat") == null
                        ? null
                        : Convert.ToInt32(approachRecord.GetFieldValue("PositionLat")));
                    approachClimb.SetPositionLong(approachRecord.GetFieldValue("PositionLong") == null
                        ? null
                        : Convert.ToInt32(approachRecord.GetFieldValue("PositionLong")));
                    newMessage.Add(approachClimb);
                }

                var startClimb = new ClimbProMesg
                {
                };
                startClimb.SetTimestamp(startTimestamp);
                startClimb.SetClimbNumber(climbNumber);
                startClimb.SetClimbProEvent(ClimbProEvent.Start);
                startClimb.SetClimbCategory(climbCategory);
                startClimb.SetCurrentDist(0);
                startClimb.SetPositionLat(startRecord.GetFieldValue("PositionLat") == null
                    ? null
                    : Convert.ToInt32(startRecord.GetFieldValue("PositionLat")));
                startClimb.SetPositionLong(startRecord.GetFieldValue("PositionLong") == null
                    ? null
                    : Convert.ToInt32(startRecord.GetFieldValue("PositionLong")));

                var completeClimb = new ClimbProMesg
                {
                };
                completeClimb.SetTimestamp(endTimestamp);
                completeClimb.SetClimbNumber(climbNumber);
                completeClimb.SetClimbProEvent(ClimbProEvent.Complete);
                completeClimb.SetClimbCategory(climbCategory);
                completeClimb.SetCurrentDist(climb.LengthMeters);
                completeClimb.SetPositionLat(endRecord.GetFieldValue("PositionLat") == null
                    ? null
                    : Convert.ToInt32(endRecord.GetFieldValue("PositionLat")));
                completeClimb.SetPositionLong(endRecord.GetFieldValue("PositionLong") == null
                    ? null
                    : Convert.ToInt32(endRecord.GetFieldValue("PositionLong")));

                newMessage.Add(startClimb);
                newMessage.Add(completeClimb);
                climbNumber++;

                await Log(
                    $"Created ClimbPro messages {climbNumber - 1}: " +
                    $"{climb.StartPositionMeters:F0}-{climb.EndPositionMeters:F0} m");
            }
            newMessage.AddRange(fitGarmin.Messages.HeartRateVariabilites);
            await Log($"Added Heart Rate Variabilities {fitGarmin.Messages.HeartRateVariabilites.Count}");
            newMessage.AddRange(fitGarmin.Messages.HeartRates);
            await Log($"Added Heart Rates {fitGarmin.Messages.HeartRates.Count}");
            newMessage.AddRange(fitGarmin.Messages.SegmentLaps);
            await Log($"Added Segment Laps {fitGarmin.Messages.SegmentLaps.Count}");
            newMessage.AddRange(fitGarmin.Messages.Lengths);
            newMessage.AddRange(fitGarmin.Messages.CoursePoints);
            newMessage.AddRange(fitGarmin.Messages.GyroscopeData);
            newMessage.AddRange(fitGarmin.Messages.PowerZones);
            newMessage.AddRange(fitGarmin.Messages.OtherMessages);
            if (fitGarmin.Messages.Course != null) newMessage.Add(fitGarmin.Messages.Course);
            if (fitGarmin.Messages.Software != null) newMessage.Add(fitGarmin.Messages.Software);
            if (fitGarmin.Messages.FileCreator != null) newMessage.Add(fitGarmin.Messages.FileCreator);
            if (PercentageDoneEvent != null) await PercentageDoneEvent.Invoke(this, 60);
            #endregion
            
            var messageInNewFile = newMessage.OrderBy(m => m.GetFieldValue("Timestamp")).ToList();
            await Log($"Sorted Messages {messageInNewFile.Count}");
            
            var skipWorkout = false;
            
            startOver:
             
            // Create the output stream, this can be any type of stream, including a file or memory stream. Must have read/write access
            MemoryStream memoryStream = new MemoryStream(); 

            // Create a FIT Encode object
            Encode encoder = new Encode(ProtocolVersion.V20);

            // Write the FIT header to the output stream
            await Log("Opening Stream");
            encoder.Open(memoryStream);

            // Write the messages to the file, in the proper sequence
            // FIT requires the file identity and device/profile metadata before timed activity messages.
            encoder.Write(fitGarmin.Messages.FileId);
            // encoder.Write(fileIdMessage);
            await Log("Writing File Id");
            
            foreach (var di in fitGarmin.Messages.DeviceInfos)
            {
                encoder.Write(di);
            }
            await Log($"Added Device Infos {fitGarmin.Messages.DeviceInfos.Count}");
            if (fitGarmin.Messages.DeviceSettings != null)
            {
                encoder.Write(fitGarmin.Messages.DeviceSettings);
                await Log("Writing Device Settings");
            } 
            
            encoder.Write(fitGarmin.Messages.UserProfile);
            await Log("Writing User Profile");

            if (fitGarmin.Messages.Sport != null)
            {
                encoder.Write(fitGarmin.Messages.Sport); 
                await Log("Writing Sport");
            }

            encoder.Write(fitGarmin.Messages.ZonesTarget);
            await Log("Writing Zone Targets");

            #region -- Workout Section --

            if (!skipWorkout)
            {
                if (fitGarmin.Messages.TrainingFile != null)
                {
                    encoder.Write(fitGarmin.Messages.TrainingFile);
                    await Log("Writing Training File");
                }

                if (fitGarmin.Messages.Workout != null)
                {
                    encoder.Write(fitGarmin.Messages.Workout);
                    await Log("Wrote Workout");
                }

                if (fitGarmin.Messages.WorkoutSteps != null)
                {
                    try
                    {
                        await Log($"Starting to write Workout steps {fitGarmin.Messages.WorkoutSteps.Count}");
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

            await Log("Starting to write Messages");
            decimal countMessage = 0;
            foreach (Mesg message in messageInNewFile)
            {
                encoder.Write(message);
                var f = (++countMessage / messageInNewFile.Count) * 30;
                if (PercentageDoneEvent != null) await PercentageDoneEvent.Invoke(this, f + 60);
            }   
            await Log("Finished Writing Messages");
            foreach (var l in newLaps)
            {
                encoder.Write(l);
            }
            await Log($"Writing Laps  {newLaps.Count}");
            encoder.Write(newSession);
            await Log("Wrote Session");
            encoder.Write(fitGarmin.Messages.Activity);
            await Log("Wrote Activity");
            encoder.Close();
            await Log("Closed Stream");
            // Close the output stream

            EventArgs arg = new EventArgs(); 
            FinsihedEvent?.Invoke(this, arg);
            if (PercentageDoneEvent != null) await PercentageDoneEvent.Invoke(this, 100);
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