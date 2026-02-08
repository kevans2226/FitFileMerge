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
using System.IO;
using Dynastream.Fit;

namespace FitFileModifierLibrary
{
    public class FitDecoder
    {
        public FitMessages Messages { get;  set; }
        private Stream inputStream;
        private Dynastream.Fit.File fileType;

        private string _message = "";
        private int _messageType = 0;
        public bool DisplayRecordTypes { get; set; } = false;
        public FitDecoder(Stream stream, Dynastream.Fit.File fileType)
        {
            inputStream = stream;
            this.fileType = fileType;

            Messages = new FitMessages();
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
            // Decode the FIT File
            try
            {
                bool readOK = decoder.Read(inputStream);

                // If there are HR messages, merge the heart-rate data with the Record messages.
                if (readOK && Messages.HeartRates.Count > 0)
                {
                    HrToRecordMesgWithoutPlugin.MergeHeartRates(Messages);
                }

                return readOK;
            }
            catch (FileTypeException ex)
            {
                throw new FileTypeException("Error in HrToRecordMesgWithoutPlugin", ex);
            }
            catch (FitException ex)
            {
                throw new FitException("Error in HrToRecordMesgWithoutPlugin", ex); 
            }
            catch (System.Exception ex)
            {
                throw new Exception("Error in HrToRecordMesgWithoutPlugin", ex); 
            }
            finally
            {
            }
        }

        private void OnTrainingFileMesgEvent(object sender, MesgEventArgs e)
        {
            DisplayRecordType("TrainingFile");
            Messages.TrainingFile = (TrainingFileMesg)e.mesg; 
        }

        private void OnSportMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Sport");
            Messages.Sport = (SportMesg)e.mesg; 
        }

        public void OnActivityMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Activity");
            Messages.Activity = (ActivityMesg)e.mesg;
        }

        public void OnClimbProMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("ClimbPro");
            Messages.ClimbPros.Add(e.mesg as ClimbProMesg);
        }

        public void OnCourseMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Course");
            Messages.Course = (CourseMesg)e.mesg;
        }

        public void OnCoursePointMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("CoursePoint");
            Messages.CoursePoints.Add(e.mesg as CoursePointMesg);
        }

        public void OnDeviceInfoMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("DeviceInfo");
            Messages.DeviceInfos.Add(e.mesg as DeviceInfoMesg);
        }

        public void OnEventMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Event");
            var eventMesg = e.mesg as EventMesg;
            Messages.Events.Add(eventMesg);

            if (eventMesg?.GetEvent() == Event.Timer && eventMesg?.GetTimestamp() != null)
            {
                Messages.Records.Add(new ExtendedRecordMesg(eventMesg));
            }
        }

        public void OnFileIdMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("FileId");
            Messages.FileId = (FileIdMesg)e.mesg;
            if ((e.mesg as FileIdMesg).GetType() != fileType)
            {
                throw new FileTypeException($"Expected FIT File Type: {fileType}, recieved File Type: {(e.mesg as FileIdMesg).GetType()}");
            }
        }

        public void OnHrMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Hr");
            Messages.HeartRates.Add(e.mesg as HrMesg);
        }

        public void OnHrvMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Hrv");
            Messages.HeartRateVariabilites.Add(e.mesg as HrvMesg);
        }

        public void OnLapMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Lap");
            Messages.Laps.Add(e.mesg as LapMesg);
        }

        public void OnLengthMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Length");
            Messages.Lengths.Add(e.mesg as LengthMesg);
        }

        public void OnRecordMesg(object sender, MesgEventArgs e)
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

            foreach (DeveloperField devField in e.mesg.DeveloperFields)
            {
                Messages.RecordDeveloperFieldNames.Add(devField.Name);
            }
        }

        public void OnSegmentLapMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("SegmentLap");
            Messages.SegmentLaps.Add(e.mesg as SegmentLapMesg);
        }

        public void OnSessionMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Session");
            Messages.Sessions.Add(e.mesg as SessionMesg);
        }

        public void OnUserProfileMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("UseProfile");
            Messages.UserProfile = (UserProfileMesg)e.mesg;
        }

        public void OnWorkoutMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("Workout");
            Messages.Workout = (WorkoutMesg)e.mesg;
        }

        public void OnWorkoutStepMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("WorkoutStep");
            Messages.WorkoutSteps.Add(e.mesg as WorkoutStepMesg);
        }

        public void OnZonesTargetMesg(object sender, MesgEventArgs e)
        {
            DisplayRecordType("ZonesTarget");
            Messages.ZonesTarget = (ZonesTargetMesg)e.mesg;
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
        }

        private void OnDeviceSettingsMesgEvent(object sender, MesgEventArgs e)
        {
            DisplayRecordType("DeviceSettings");
            Messages.DeviceSettings = (DeviceSettingsMesg)e.mesg;
        }
    }

}