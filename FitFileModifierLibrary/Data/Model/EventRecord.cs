using System.Diagnostics;
using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class EventRecord : MessageRecord 
{
  public System.DateTime Timestamp { get; set; }
  public string Event { get; set; }
  public string EventType { get; set; }
  public ushort? Data16 { get; set; }
  public uint? Data { get; set; }
  public string TimerTrigger { get; set; }
  public ushort? CoursePointIndex { get; set; }
  public float? BatteryLevel { get; set; }
  public float? VirtualPartnerSpeed { get; set; }
  public byte? HrHighAlert { get; set; }
  public byte? HrLowAlert { get; set; }
  public float? SpeedHighAlert { get; set; }
  public float? SpeedLowAlert { get; set; }
  public ushort? CadHighAlert { get; set; }
  public ushort? CadLowAlert { get; set; }
  public ushort? PowerHighAlert { get; set; }
  public ushort? PowerLowAlert { get; set; }
  public float? TimeDurationAlert { get; set; }
  public float? DistanceDurationAlert { get; set; }
  public uint? CalorieDurationAlert { get; set; }
  public string FitnessEquipmentState { get; set; }
  public uint? SportPoint { get; set; }
  public uint? GearChangeData { get; set; }
  public string RiderPosition { get; set; }
  public byte? RiderPositionId { get; set; }
  public ushort? CommTimeout { get; set; }
  public string DiveAlert { get; set; }
  public ushort? AutoActivityDetectDuration { get; set; }
  public uint? RadarThreatAlert { get; set; }
  public byte? EventGroup { get; set; }
  public ushort? Score { get; set; }
  public ushort? OpponentScore { get; set; }
  public byte? FrontGearNum { get; set; }
  public byte? FrontGear { get; set; }
  public byte? RearGearNum { get; set; }
  public byte? RearGear { get; set; }
  public byte? DeviceIndex { get; set; }
  public string ActivityType { get; set; }
  public System.DateTime StartTimestamp { get; set; }
  public System.DateTime AutoActivityDetectStartTimestamp { get; set; }
  public string RadarThreatLevelMax { get; set; }
  public byte? RadarThreatCount { get; set; }
  public float? RadarThreatAvgApproachSpeed { get; set; }
  public float? RadarThreatMaxApproachSpeed { get; set; }

  public static EventRecord FromMessage(EventMesg e)
  {
    var er = new EventRecord();
    er.Timestamp = e.GetTimestamp().GetDateTime(); 
    er.ActivityType = e.GetActivityType().ToString();
    er.AutoActivityDetectDuration = e.GetAutoActivityDetectDuration();
    if(e.GetAutoActivityDetectStartTimestamp() != null) er.AutoActivityDetectStartTimestamp = e.GetAutoActivityDetectStartTimestamp().GetDateTime();
    er.BatteryLevel = e.GetBatteryLevel();
    er.CadHighAlert = e.GetCadHighAlert();
    er.CadLowAlert = e.GetCadLowAlert();
    er.CalorieDurationAlert = e.GetCalorieDurationAlert();
    er.CommTimeout = e.GetCommTimeout();
    er.CoursePointIndex = e.GetCoursePointIndex();
    er.Data16 = e.GetData16();
    er.DeviceIndex = e.GetDeviceIndex();
    er.DistanceDurationAlert = e.GetDistanceDurationAlert();
    er.Event = e.GetEvent().ToString();
    er.EventGroup = e.GetEventGroup();
    er.EventType = e.GetEventType().ToString();
    er.FitnessEquipmentState = e.GetFitnessEquipmentState().ToString();
    er.FrontGear = e.GetFrontGear();
    er.FrontGearNum = e.GetFrontGearNum();
    er.GearChangeData = e.GetGearChangeData();
    er.HrHighAlert = e.GetHrHighAlert();
    er.HrLowAlert = e.GetHrLowAlert();
    er.OpponentScore = e.GetOpponentScore();
    er.PowerHighAlert = e.GetPowerHighAlert();
    er.PowerLowAlert = e.GetPowerLowAlert();
    er.RadarThreatAlert = e.GetRadarThreatAlert();
    er.RadarThreatAvgApproachSpeed = e.GetRadarThreatAvgApproachSpeed();
    er.RadarThreatCount = e.GetRadarThreatCount();
    er.RadarThreatLevelMax = e.GetRadarThreatLevelMax().ToString();
    er.RadarThreatMaxApproachSpeed = e.GetRadarThreatMaxApproachSpeed();
    er.SportPoint = e.GetSportPoint();
    try
    {
      if (e.GetRiderPosition() != null) er.RiderPositionId = (byte?)e.GetRiderPosition();
      if (e.GetRiderPosition() != null) er.RiderPosition = e.GetRiderPosition()?.ToString();
    }
    catch (InvalidCastException ex)
    {
      Debug.WriteLine($"Invalid Rider Position {ex.Message}");
    }

    er.Score = e.GetScore();
    er.SpeedHighAlert = e.GetSpeedHighAlert();
    er.SpeedLowAlert = e.GetSpeedLowAlert();
    if(e.GetStartTimestamp() != null) er.StartTimestamp = e.GetStartTimestamp().GetDateTime();
    er.TimeDurationAlert = e.GetTimeDurationAlert();
    if(e.GetStartTimestamp() != null) er.TimerTrigger = e.GetTimerTrigger().ToString();
    er.VirtualPartnerSpeed = e.GetVirtualPartnerSpeed();
    er.RearGearNum = e.GetRearGearNum();
    er.RearGear = e.GetRearGear();
    if(e.GetDiveAlert() != null) er.DiveAlert = e.GetDiveAlert()?.ToString(); 
    if(e.GetData() != null) er.Data = e.GetData();
    
    
    er.AddDeveloperFields(e);

    return er; 
  }
}