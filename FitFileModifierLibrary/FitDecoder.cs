////////////////////////////////////////////////////////////////////////////////
// The following FIT Protocol software provided may be used with FIT protocol
// devices only and remains the copyrighted property of Garmin Canada Inc.
// The software is being provided on an "as-is" basis and as an accommodation,
// and therefore all warranties, representations, or guarantees of any kind
// (whether express, implied or statutory) including, without limitation,
// warranties of merchantability, non-infringement, or fitness for a particular
// purpose, are specifically disclaimed.
//
// Copyright 2020 Garmin International, Inc.
////////////////////////////////////////////////////////////////////////////////

using System.Diagnostics;
using System.IO;
using Dynastream.Fit;
using FitFileModifierLibrary.Data;
using FitFileModifierLibrary.Data.Model;

namespace FitFileModifierLibrary
{
    public class FitDecoder
    {
        public FitMessages Messages { get;  set; }

        private FileRecordCollection _jsonRecords; 
        
        private Stream inputStream;
        private Dynastream.Fit.File fileType;

        private string _message = "";
        private int _messageType = 0;
        public bool DisplayRecordTypes { get; set; } = false;
        public FileRecordCollection DatabaseData { get { return _jsonRecords; } }

        public FitDecoder(string fileName, Dynastream.Fit.File fileType)
        {
            inputStream = new FileStream(fileName, FileMode.Open, FileAccess.Read);
            this.fileType = fileType; 
            Messages = new FitMessages();
            _jsonRecords = new FileRecordCollection();
            _jsonRecords.FileName = fileName; 
        }
        public FitDecoder(Stream stream, Dynastream.Fit.File fileType)
        {
            inputStream = stream;
            this.fileType = fileType;

            Messages = new FitMessages();
            _jsonRecords = new FileRecordCollection(); 
        }



        private void DisplayRecordType(string messageType)
        {
            if (DisplayRecordTypes)
            {
                if (messageType != _message)
                {
                    _messageType++;
                    _message = messageType;

                    Console.WriteLine($"{_messageType}: {_message}");
                }
            }
        }

        public bool Decode()
        {
            // Create the Decode Object
            Decode decoder = new Decode();

            // Check that this is a FIT file
            if (!decoder.IsFIT(inputStream))
            {
                throw new FileTypeException($"Expected FIT File Type: {fileType}, received a non FIT file.");
            }

            // Create the Message Broadcaster Object
            MesgBroadcaster mesgBroadcaster = new MesgBroadcaster();

            // Connect the the Decode and Message Broadcaster Objects
            decoder.MesgEvent += mesgBroadcaster.OnMesg;
            decoder.MesgEvent += MessageEvent; 
            decoder.MesgDefinitionEvent += mesgBroadcaster.OnMesgDefinition;
            decoder.DeveloperFieldDescriptionEvent += OnDeveloperFieldDescriptionEvent;

            // Connect the Message Broadcaster Events to the Message Listener Delegates
            mesgBroadcaster.ActivityMesgEvent += OnActivityMesg; 
            mesgBroadcaster.ClimbProMesgEvent += OnClimbProMesg;
            mesgBroadcaster.CourseMesgEvent += OnCourseMesg;
            mesgBroadcaster.CoursePointMesgEvent += OnCoursePointMesg;
            mesgBroadcaster.DeviceInfoMesgEvent += OnDeviceInfoMesg;
            mesgBroadcaster.EventMesgEvent += OnEventMesg;
            mesgBroadcaster.FileIdMesgEvent += OnFileIdMesg;
            mesgBroadcaster.HrMesgEvent += OnHrMesg;
            mesgBroadcaster.HrvMesgEvent += OnHrvMesg;
            mesgBroadcaster.LapMesgEvent += OnLapMesg;
            mesgBroadcaster.LengthMesgEvent += OnLengthMesg;
            mesgBroadcaster.RecordMesgEvent += OnRecordMesg;
            mesgBroadcaster.SegmentLapMesgEvent += OnSegmentLapMesg;
            mesgBroadcaster.SessionMesgEvent += OnSessionMesg;
            mesgBroadcaster.UserProfileMesgEvent += OnUserProfileMesg;
            mesgBroadcaster.WorkoutMesgEvent += OnWorkoutMesg;
            mesgBroadcaster.WorkoutStepMesgEvent += OnWorkoutStepMesg;
            mesgBroadcaster.ZonesTargetMesgEvent += OnZonesTargetMesg;
            mesgBroadcaster.SportMesgEvent += OnSportMesg;
            mesgBroadcaster.TrainingFileMesgEvent += OnTrainingFileMesgEvent;
            mesgBroadcaster.SoftwareMesgEvent += OnSoftwareMesgEvent;
            mesgBroadcaster.DeviceSettingsMesgEvent += OnDeviceSettingsMesgEvent;
            mesgBroadcaster.PowerZoneMesgEvent += OnPowerZoneMesg;
            mesgBroadcaster.FileCreatorMesgEvent += OnFileCreatorMesg;
            mesgBroadcaster.ExdDataFieldConfigurationMesgEvent += OnExdDataFieldConfigurationMesg;
            mesgBroadcaster.GyroscopeDataMesgEvent += OnGyroscopeDataMesg; 
            // Decode the FIT File
            try
            {
                bool readOK = decoder.Read(inputStream);

                // If there are HR messages, merge the heart-rate data with the Record messages.
                if (readOK && Messages.HeartRates.Count > 0)
                {
                    HrToRecordMesgWithoutPlugin.MergeHeartRates(Messages);
                }

                _jsonRecords.StartTime = Messages.Activity.GetTimestamp().GetDateTime(); 
                _jsonRecords.Sport = Messages.Sessions.Count == 1
                    ? Messages.Sessions[0].GetSport().ToString()
                    : "MultiSport"; 
                
                return readOK;
            }
            catch (FileTypeException ex)
            {
                throw new FileTypeException("Error in HrToRecordMesgWithoutPlugin", ex);
            }
            catch (FitException ex)
            {
                var targetSite = ex.TargetSite?.ToString();
                Console.WriteLine("========================= FIT EXCEPTION =========================");  
                Console.WriteLine(ex.Message);
                Console.WriteLine(ex.Message.Contains("Missing message definition for local message number"));
                Console.WriteLine(ex.StackTrace);
                Console.WriteLine("=================================================================");
                
                throw new FitException("Error in HrToRecordMesgWithoutPlugin", ex);
            }
            catch (System.Exception ex)
            {
                System.Diagnostics.Debug.WriteLine(ex.Message); 
                System.Diagnostics.Debug.WriteLine(ex.StackTrace); 
                throw new Exception("Error", ex); 
            }
            finally
            {
            }
        }
        private void MessageEvent(object sender, MesgEventArgs e)
        {
            switch(e.mesg.Num)
            {
                case MesgNum.FileId:
                case MesgNum.Activity:
                case MesgNum.Session:
                case MesgNum.Lap:
                case MesgNum.Record:
                case MesgNum.TrainingFile:
                case MesgNum.Sport:
                case MesgNum.ClimbPro:
                case MesgNum.Course:
                case MesgNum.CoursePoint:
                case MesgNum.Length:
                case MesgNum.SegmentLap:
                case MesgNum.UserProfile:
                case MesgNum.Software:
                case MesgNum.DeviceSettings:
                case MesgNum.Event:
                case MesgNum.Hr:
                case MesgNum.Hrv:
                case MesgNum.DeviceInfo:
                case MesgNum.Workout:
                case MesgNum.WorkoutStep:
                case MesgNum.ZonesTarget:
                case MesgNum.FileCreator:
                case MesgNum.GyroscopeData:
                case MesgNum.PowerZone:
                    break; 
                default:
                    Messages.OtherMessages.Add(e.mesg);
                    Debug.WriteLine(e.mesg.Num);
                    break; 
            }
        }

        private void OnActivityMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Activity");
            Messages.Activity = (ActivityMesg)e.mesg;
            
            _jsonRecords.Add(ActivityRecord.FromMessage(Messages.Activity));
        }
        private void OnSessionMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Session");
            var session = (SessionMesg)e.mesg; 
            Messages.Sessions.Add(session);
            
            _jsonRecords.Add(SessionRecord.GetFromMessage(session));
        }
        private void OnFileIdMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("FileId");
            Messages.FileId = (FileIdMesg)e.mesg;
            
            if ((e.mesg as FileIdMesg).GetType() != fileType)
            {
                throw new FileTypeException($"Expected FIT File Type: {fileType}, recieved File Type: {(e.mesg as FileIdMesg).GetType()}");
            }
            _jsonRecords.Add(FileIdRecord.FromMessage(Messages.FileId));
            
        }
        private void OnLapMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Lap");
            Messages.Laps.Add(e.mesg as LapMesg);
            
            _jsonRecords.Add(LapRecord.FromMessage(e.mesg as LapMesg));
        }
        private void OnRecordMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Record");
            Messages.Records.Add(new ExtendedRecordMesg(e.mesg as RecordMesg));

            foreach (Field field in e.mesg.Fields)
            {
                if (field.Name.ToLower() != "unknown")
                {
                    Messages.RecordFieldNames.Add(field.Name);
                }
            }

            _jsonRecords.Add(RecordRecord.GetFromMessage(e.mesg as RecordMesg));

            foreach (var devField in e.mesg.DeveloperFields)
            {
                Messages.RecordDeveloperFieldNames.Add(devField.Name);
            }
        }
        private void OnLengthMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Length");
            Messages.Lengths.Add(e.mesg as LengthMesg);
            
            _jsonRecords.Add(LengthRecord.GetFromMessage(e.mesg as LengthMesg));
        }
        private void OnDeviceInfoMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("DeviceInfo");
            Messages.DeviceInfos.Add(e.mesg as DeviceInfoMesg);

            var record = DeviceInfoRecord.FromMessage((DeviceInfoMesg)e.mesg);
            if (record != null)
            {
                _jsonRecords.Add(record);
            }
        }
        private void OnEventMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Event");
            var eventMesg = e.mesg as EventMesg;
            Messages.Events.Add(eventMesg);

            if (eventMesg?.GetEvent() == Event.Timer && eventMesg?.GetTimestamp() != null)
            {
                Messages.Records.Add(new ExtendedRecordMesg(eventMesg));
            }
            
            _jsonRecords.Add(EventRecord.FromMessage(eventMesg));
        }
        private void OnTrainingFileMesgEvent(object sender, MesgEventArgs e)
        {
            DisplayRecordType("TrainingFile");
            Messages.TrainingFile = (TrainingFileMesg)e.mesg; 
            
            _jsonRecords.Add(TrainingFileRecord.GetFromMessage((TrainingFileMesg)e.mesg));
        }
        private void OnClimbProMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("ClimbPro");
            Messages.ClimbPros.Add(e.mesg as ClimbProMesg);
            
            _jsonRecords.Add(ClimbProRecord.GetFromMessage(e.mesg as ClimbProMesg));
        }
        private void OnPowerZoneMesg(object sender, MesgEventArgs e)
        {
            var powerMessage = (PowerZoneMesg)e.mesg;
            DisplayRecordType("PowerZone");
            Messages.PowerZones.Add(powerMessage); 
            
            _jsonRecords.Add(PowerZoneRecord.GetFromMessage(powerMessage)); 
        }
        public void OnCourseMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Course");
            Messages.Course = (CourseMesg)e.mesg;
            
            _jsonRecords.Add(CourseRecord.GetFromMessage(Messages.Course));
        }
        public void OnHrMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Hr");
            Messages.HeartRates.Add(e.mesg as HrMesg);
            
            _jsonRecords.Add(HrRecord.GetFromMessage((HrMesg)e.mesg));
        }
        public void OnHrvMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Hrv");
            Messages.HeartRateVariabilites.Add(e.mesg as HrvMesg);
            
            _jsonRecords.Add(HrvRecord.GetFromMessage((HrvMesg)e.mesg));
        }
        private void OnSportMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Sport");
            Messages.Sport = (SportMesg)e.mesg; 
            
            _jsonRecords.Add(SportRecord.GetFromMessage((SportMesg)e.mesg));
        }
        public void OnCoursePointMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("CoursePoint");
            Messages.CoursePoints.Add(e.mesg as CoursePointMesg);
            
            _jsonRecords.Add(CoursePointRecord.GetFromMessage(e.mesg as CoursePointMesg));
        }
        public void OnSegmentLapMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("SegmentLap");
            Messages.SegmentLaps.Add(e.mesg as SegmentLapMesg);
            
            _jsonRecords.Add(SegmentLapRecord.GetFromMessage(e.mesg as SegmentLapMesg));
        }
        public void OnUserProfileMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("UseProfile");
            Messages.UserProfile = (UserProfileMesg)e.mesg;
            
            _jsonRecords.Add(UserProfileRecord.GetFromMessage(e.mesg as UserProfileMesg));
        }
        private void OnFileCreatorMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("FileCreator");
            var fileCreateMessage =  (FileCreatorMesg)e.mesg;
            Messages.FileCreator = fileCreateMessage;
            
            _jsonRecords.Add(FileCreatorRecord.GetFromMessage(fileCreateMessage));
        }
        private void OnExdDataFieldConfigurationMesg(object sender, MesgEventArgs e)
        {
            var mesg = e.mesg;
        }
        private void OnGyroscopeDataMesg(object sender, MesgEventArgs e)
        {
            var g = (GyroscopeDataMesg)e.mesg;
            Messages.GyroscopeData.Add(g);
            _jsonRecords.Add(GyroscopeDataRecord.GetFromMessage(g));
        }
        public void OnWorkoutMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Workout");
            Messages.Workout = (WorkoutMesg)e.mesg;
            
            _jsonRecords.Add(WorkoutRecord.GetFromMessage(e.mesg as WorkoutMesg));
        }

        public void OnWorkoutStepMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("WorkoutStep");
            Messages.WorkoutSteps.Add(e.mesg as WorkoutStepMesg);
            
            _jsonRecords.Add(WorkoutStepRecord.GetFromMessage(e.mesg as WorkoutStepMesg));
        }

        public void OnZonesTargetMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("ZonesTarget");
            Messages.ZonesTarget = (ZonesTargetMesg)e.mesg;
            
            _jsonRecords.Add(ZonesTargetRecord.GetFromMessage(e.mesg as ZonesTargetMesg));
        }

        private void OnDeveloperFieldDescriptionEvent(object sender, DeveloperFieldDescriptionEventArgs e)
        {
            DisplayRecordType("DeveloperFieldDescription");
            Messages.DeveloperFieldDescriptions.Add(e.Description as DeveloperFieldDescription);
        }

        private void OnSoftwareMesgEvent(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Software");
            Messages.Software =  (SoftwareMesg)e.mesg;
            
            _jsonRecords.Add(SoftwareRecord.GetFromMessage(e.mesg as SoftwareMesg));
        }

        private void OnDeviceSettingsMesgEvent(object sender, MesgEventArgs e)
        {
            DisplayRecordType("DeviceSettings");
            Messages.DeviceSettings = (DeviceSettingsMesg)e.mesg;
        }
    }

}