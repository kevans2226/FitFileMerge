using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class UserProfileRecord : MessageRecord
{
  public ushort? MessageIndex { get; set; }
  public string FriendlyName { get; set; }
  public string Gender { get; set; }
  public byte? Age { get; set; }
  public float? Height { get; set; }
  public float? Weight { get; set; }
  public string Language { get; set; }
  public string ElevSetting { get; set; }
  public string WeightSetting { get; set; }
  public byte? RestingHeartRate { get; set; }
  public byte? DefaultMaxRunningHeartRate { get; set; }
  public byte? DefaultMaxBikingHeartRate { get; set; }
  public byte? DefaultMaxHeartRate { get; set; }
  public string HrSetting { get; set; }
  public string SpeedSetting { get; set; }
  public string DistSetting { get; set; }
  public string PowerSetting { get; set; }
  public string ActivityClass { get; set; }
  public string PositionSetting { get; set; }
  public string TemperatureSetting { get; set; }
  public ushort? LocalId { get; set; }
  public int NumGlobalId { get; set; }
  public List<(int index, byte value)> GlobalIds { get; set; }
  public uint? WakeTime { get; set; }
  public uint? SleepTime { get; set; }
  public string HeightSetting { get; set; }
  public float? UserRunningStepLength { get; set; }
  public float? UserWalkingStepLength { get; set; }
  public string DepthSetting { get; set; }
  public uint? DiveCount { get; set; }

  public static UserProfileRecord GetFromMessage(UserProfileMesg m)
  {
    var r = new UserProfileRecord();

    r.MessageIndex = m.GetMessageIndex();
    r.FriendlyName = m.GetFriendlyNameAsString();
    r.Gender = m.GetGender()?.ToString();
    r.Age = m.GetAge();
    r.Height = m.GetHeight();
    r.Weight = m.GetWeight();
    r.Language = m.GetLanguage()?.ToString();
    r.ElevSetting = m.GetElevSetting()?.ToString();
    r.WeightSetting = m.GetWeightSetting()?.ToString();
    r.RestingHeartRate = m.GetRestingHeartRate();
    r.DefaultMaxRunningHeartRate = m.GetDefaultMaxRunningHeartRate();
    r.DefaultMaxBikingHeartRate = m.GetDefaultMaxBikingHeartRate();
    r.DefaultMaxHeartRate = m.GetDefaultMaxHeartRate();
    r.HrSetting = m.GetHrSetting()?.ToString();
    r.SpeedSetting = m.GetSpeedSetting()?.ToString();
    r.DistSetting = m.GetDistSetting()?.ToString();
    r.PowerSetting = m.GetPowerSetting()?.ToString();
    r.ActivityClass = m.GetActivityClass()?.ToString();
    r.PositionSetting = m.GetPositionSetting()?.ToString();
    r.TemperatureSetting = m.GetTemperatureSetting()?.ToString();
    r.LocalId = m.GetLocalId();
    if (r.NumGlobalId > 0)
    {
      r.NumGlobalId = m.GetNumGlobalId();
      r.GlobalIds = new List<(int index, byte value)>();
      for (int i = 0; i < r.NumGlobalId; i++)
      {
        var val = m.GetGlobalId(i).Value;
        r.GlobalIds.Add((i, val));
      }
    }

    r.WakeTime = m.GetWakeTime();
    r.SleepTime = m.GetSleepTime();
    r.HeightSetting = m.GetHeightSetting()?.ToString();
    r.UserRunningStepLength = m.GetUserRunningStepLength();
    r.UserWalkingStepLength = m.GetUserWalkingStepLength();
    r.DepthSetting = m.GetDepthSetting()?.ToString(); 
    r.DiveCount = m.GetDiveCount();
    
    r.AddDeveloperFields(m);
    return r;

  }
}