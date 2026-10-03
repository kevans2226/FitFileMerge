using System.Text.Json.Serialization;
using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(ActivityRecord), "activity")]
[JsonDerivedType(typeof(SessionRecord), "session")]
[JsonDerivedType(typeof(FileIdRecord), "fileId")]
[JsonDerivedType(typeof(LapRecord), "lap")]
[JsonDerivedType(typeof(RecordRecord), "record")]
[JsonDerivedType(typeof(LengthRecord), "length")]
[JsonDerivedType(typeof(DeviceInfoRecord), "deviceInfo")]
[JsonDerivedType(typeof(EventRecord), "event")]
[JsonDerivedType(typeof(TrainingFileRecord), "trainingFile")]
[JsonDerivedType(typeof(ClimbProRecord), "climbPro")]
[JsonDerivedType(typeof(PowerZoneRecord), "powerZone")]
[JsonDerivedType(typeof(CourseRecord), "course")]
[JsonDerivedType(typeof(HrRecord), "hr")]
[JsonDerivedType(typeof(HrvRecord), "hrv")]
[JsonDerivedType(typeof(SportRecord), "sport")]
[JsonDerivedType(typeof(CoursePointRecord), "coursePoint")]
[JsonDerivedType(typeof(SegmentLapRecord), "segmentLap")]
[JsonDerivedType(typeof(UserProfileRecord), "userProfile")]
[JsonDerivedType(typeof(FileCreatorRecord), "fileCreator")]
[JsonDerivedType(typeof(GyroscopeDataRecord), "gyroscopeData")]
[JsonDerivedType(typeof(WorkoutRecord), "workout")]
[JsonDerivedType(typeof(WorkoutStepRecord), "workoutStep")]
public class MessageRecord
{ 
    
    public List<DeveloperField> DeveloperFields { get; set; }
    public void AddDeveloperFields(Mesg m)
    {
        if (m.DeveloperFields != null)
        {
            DeveloperFields = new List<DeveloperField>(); 
            foreach (var df in m.DeveloperFields)
            {
                DeveloperFields.Add(new DeveloperField()
                {
                    Name = df.Name, 
                    Value = df.GetValue(),
                    NumValue = df.GetNumValues()
                });
            }
        }
    }
    
}

public struct DeveloperField
{
    public string Name { get; set; }
    public object Value { get; set; }
    public int NumValue { get; set; }
}