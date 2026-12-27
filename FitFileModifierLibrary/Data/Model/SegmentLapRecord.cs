using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class SegmentLapRecord : MessageRecord
{
  public ushort? MessageIndex { get; set; }
  public System.DateTime Timestamp { get; set; }
  public string Event { get; set; }
  public string EventType { get; set; }
  public System.DateTime StartTime { get; set; }
  public int? StartPositionLat { get; set; }
  public int? StartPositionLong { get; set; }
  public int? EndPositionLat { get; set; }
  public int? EndPositionLong { get; set; }
  public float? TotalElapsedTime { get; set; }
  public float? TotalTimerTime { get; set; }
  public float? TotalDistance { get; set; }
  public uint? TotalCycles { get; set; }
  public uint? TotalStrokes { get; set; }
  public ushort? TotalCalories { get; set; }
  public ushort? TotalFatCalories { get; set; }
  public float? AvgSpeed { get; set; }
  public float? MaxSpeed { get; set; }
  public byte? AvgHeartRate { get; set; }
  public byte? MaxHeartRate { get; set; }
  public byte? AvgCadence { get; set; }
  public byte? MaxCadence { get; set; }
  public ushort? AvgPower { get; set; }
  public ushort? MaxPower { get; set; }
  public ushort? TotalAscent { get; set; }
  public ushort? TotalDescent { get; set; }
  public string Sport { get; set; }
  public byte? EventGroup { get; set; }
  public int? NecLat { get; set; }
  public int? NecLong { get; set; }
  public int? SwcLat { get; set; }
  public int? SwcLong { get; set; }
  public string Name { get; set; }
  public ushort? NormalizedPower { get; set; }
  public ushort? LeftRightBalance { get; set; }
  public string SubSport { get; set; }
  public uint? TotalWork { get; set; }
  public float? AvgAltitude { get; set; }
  public float? MaxAltitude { get; set; }
  public byte? GpsAccuracy { get; set; }
  public float? AvgGrade { get; set; }
  public float? AvgPosGrade { get; set; }
  public float? AvgNegGrade { get; set; }
  public float? MaxPosGrade { get; set; }
  public float? MaxNegGrade { get; set; }
  public sbyte? AvgTemperature { get; set; }
  public sbyte? MaxTemperature { get; set; }
  public float? TotalMovingTime { get; set; }
  public float? AvgPosVerticalSpeed { get; set; }
  public float? AvgNegVerticalSpeed { get; set; }
  public float? MaxPosVerticalSpeed { get; set; }
  public float? MaxNegVerticalSpeed { get; set; }
  public int NumTimeInHrZone { get; set; }
  public List<(int index, float value)> TimeInHrZone { get; set; }
  public int NumTimeInSpeedZone { get; set; }
  public List<(int index, float value)> TimeInSpeedZone { get; set; }
  public int NumTimeInCadenceZone { get; set; }
  public List<(int index, float value)> TimeInCadenceZone { get; set; }
  public int NumTimeInPowerZone { get; set; }
  public List<(int index, float value)> TimeInPowerZone { get; set; }
  public ushort? RepetitionNum { get; set; }
  public float? MinAltitude { get; set; }
  public byte? MinHeartRate { get; set; }
  public float? ActiveTime { get; set; }
  public ushort? WktStepIndex { get; set; }
  public string SportEvent { get; set; }
  public float? AvgLeftTorqueEffectiveness { get; set; }
  public float? AvgRightTorqueEffectiveness { get; set; }
  public float? AvgLeftPedalSmoothness { get; set; }
  public float? AvgRightPedalSmoothness { get; set; }
  public float? AvgCombinedPedalSmoothness { get; set; }
  public string Status { get; set; }
  public string Uuid { get; set; }
  public float? AvgFractionalCadence { get; set; }
  public float? MaxFractionalCadence { get; set; }
  public float? TotalFractionalCycles { get; set; }
  public ushort? FrontGearShiftCount { get; set; }
  public ushort? RearGearShiftCount { get; set; }
  public float? TimeStanding { get; set; }
  public ushort? StandCount { get; set; }
  public sbyte? AvgLeftPco { get; set; }
  public sbyte? AvgRightPco { get; set; }
  public int NumAvgLeftPowerPhase { get; set; }
  public List<(int index, float value)> AvgLeftPowerPhase { get; set; }
  public int NumAvgLeftPowerPhasePeak { get; set; }
  public List<(int index, float value)> AvgLeftPowerPhasePeak { get; set; }
  public int NumAvgRightPowerPhase { get; set; }
  public List<(int index, float value)> AvgRightPowerPhase { get; set; }
  public int NumAvgRightPowerPhasePeak { get; set; }
  public List<(int index, float value)> AvgRightPowerPhasePeak { get; set; }
  public int NumAvgPowerPosition { get; set; }
  public List<(int index, ushort value)> AvgPowerPosition { get; set; }
  public int NumMaxPowerPosition { get; set; }
  public List<(int index, ushort value)> MaxPowerPosition { get; set; }
  public int NumAvgCadencePosition { get; set; }
  public List<(int index, byte value)> AvgCadencePosition { get; set; }
  public int NumMaxCadencePosition { get; set; }
  public List<(int index, byte value)> MaxCadencePosition { get; set; }
  public ushort? Manufacturer { get; set; }
  public float? TotalGrit { get; set; }
  public float? TotalFlow { get; set; }
  public float? AvgGrit { get; set; }
  public float? AvgFlow { get; set; }
  public float? TotalFractionalAscent { get; set; }
  public float? TotalFractionalDescent { get; set; }
  public float? EnhancedAvgAltitude { get; set; }
  public float? EnhancedMaxAltitude { get; set; }
  public float? EnhancedMinAltitude { get; set; }

  public static SegmentLapRecord GetFromMessage(SegmentLapMesg m)
  {
    var r = new SegmentLapRecord();
    r.MessageIndex = m.GetMessageIndex();
    r.Event = m.GetEvent()?.ToString();
    r.EventType = m.GetEventType()?.ToString();
    r.ActiveTime = m.GetActiveTime();
    r.AvgAltitude = m.GetAvgAltitude();
    r.AvgCadence = m.GetAvgCadence();
    r.AvgCombinedPedalSmoothness = m.GetAvgCombinedPedalSmoothness();
    r.AvgSpeed = m.GetAvgSpeed();
    r.AvgFlow = m.GetAvgFlow();
    r.AvgGrade = m.GetAvgGrade();
    r.AvgPosGrade = m.GetAvgPosGrade();
    r.AvgNegGrade = m.GetAvgNegGrade();
    r.AvgTemperature = m.GetAvgTemperature();
    r.AvgHeartRate = m.GetAvgHeartRate();
    r.AvgPower = m.GetAvgPower();
    r.AvgLeftPedalSmoothness = m.GetAvgLeftPedalSmoothness();
    r.AvgRightPedalSmoothness = m.GetAvgRightPedalSmoothness();
    r.AvgLeftTorqueEffectiveness = m.GetAvgLeftTorqueEffectiveness();
    r.AvgRightTorqueEffectiveness = m.GetAvgRightTorqueEffectiveness();
    r.AvgFractionalCadence = m.GetAvgFractionalCadence();
    r.AvgPosVerticalSpeed = m.GetAvgPosVerticalSpeed();
    r.AvgNegVerticalSpeed = m.GetAvgNegVerticalSpeed();
    r.AvgLeftPco = m.GetAvgLeftPco();
    r.AvgRightPco = m.GetAvgRightPco();
    r.Timestamp = m.GetTimestamp().GetDateTime();
    r.StartTime = m.GetStartTime().GetDateTime();
    r.StartPositionLat = m.GetStartPositionLat();
    r.StartPositionLong = m.GetStartPositionLong();
    r.EndPositionLat = m.GetEndPositionLat();
    r.EndPositionLong = m.GetEndPositionLong();
    r.TotalElapsedTime = m.GetTotalElapsedTime();
    r.TotalTimerTime = m.GetTotalTimerTime();
    r.TotalDistance = m.GetTotalDistance();
    r.TotalCycles = m.GetTotalCycles();
    r.TotalStrokes = m.GetTotalStrokes();
    r.TotalCalories = m.GetTotalCalories();
    r.TotalFatCalories = m.GetTotalFatCalories();
    r.MaxSpeed = m.GetMaxSpeed();
    r.MaxHeartRate = m.GetMaxHeartRate();
    r.MaxCadence = m.GetMaxCadence();
    r.MaxPower = m.GetMaxPower();
    r.TotalAscent = m.GetTotalAscent();
    r.TotalDescent = m.GetTotalDescent();
    r.Sport = m.GetSport()?.ToString();
    r.EventGroup = m.GetEventGroup();
    r.NecLat = m.GetNecLat();
    r.NecLong = m.GetNecLong();
    r.SwcLat = m.GetSwcLat();
    r.SwcLong = m.GetSwcLong();
    r.Name = m.GetNameAsString();
    r.NormalizedPower = m.GetNormalizedPower();
    r.LeftRightBalance = m.GetLeftRightBalance();
    r.SubSport = m.GetSubSport()?.ToString();
    r.TotalWork = m.GetTotalWork();
    r.MaxAltitude = m.GetMaxAltitude();
    r.MinAltitude = m.GetMinAltitude();
    r.GpsAccuracy = m.GetGpsAccuracy();
    r.MaxPosGrade = m.GetMaxPosGrade();
    r.MaxNegGrade = m.GetMaxNegGrade();
    r.MaxTemperature = m.GetMaxTemperature();
    r.TotalMovingTime = m.GetTotalMovingTime();
    r.MaxPosVerticalSpeed = m.GetMaxPosVerticalSpeed();
    r.MaxNegVerticalSpeed = m.GetMaxNegVerticalSpeed();
    r.TotalFractionalAscent = m.GetTotalFractionalAscent();
    r.TotalFractionalDescent = m.GetTotalFractionalDescent();
    r.AvgFractionalCadence = m.GetAvgFractionalCadence();
    r.MaxFractionalCadence = m.GetMaxFractionalCadence();
    r.TotalFractionalCycles = m.GetTotalFractionalCycles();
    r.AvgLeftPco = m.GetAvgLeftPco();
    r.AvgRightPco = m.GetAvgRightPco();
    r.TimeStanding = m.GetTimeStanding();
    r.StandCount = m.GetStandCount();
    r.AvgGrit = m.GetAvgGrit();
    r.AvgFlow = m.GetAvgFlow();
    r.TotalGrit = m.GetTotalGrit();
    r.TotalFlow = m.GetTotalFlow();
    r.RepetitionNum = m.GetRepetitionNum();
    r.MinHeartRate = m.GetMinHeartRate(); 
    r.WktStepIndex = m.GetWktStepIndex();
    r.SportEvent = m.GetSportEvent()?.ToString();
    r.Status = m.GetStatus()?.ToString();
    r.Uuid = m.GetUuidAsString();
    r.FrontGearShiftCount = m.GetFrontGearShiftCount();
    r.RearGearShiftCount = m.GetRearGearShiftCount();
    r.EnhancedAvgAltitude = m.GetEnhancedAvgAltitude(); 
    r.EnhancedMaxAltitude = m.GetEnhancedMaxAltitude();
    r.EnhancedMinAltitude = m.GetEnhancedMinAltitude();
    
    if (m.GetNumTimeInHrZone() > 0)
    {
      r.NumTimeInHrZone = m.GetNumTimeInHrZone();
      r.TimeInHrZone = new List<(int index, float value)>();
      for (int i = 0; i < r.NumTimeInHrZone; i++)
      {
        var val = m.GetTimeInHrZone(i).Value;
        r.TimeInHrZone.Add(new(i, val));
      }
    }

    if (m.GetNumTimeInSpeedZone() > 0)
    {
      r.NumTimeInSpeedZone = m.GetNumTimeInSpeedZone();
      r.TimeInSpeedZone = new List<(int index, float value)>();
      for (int i = 0; i < r.NumTimeInSpeedZone; i++)
      {
        var val = m.GetTimeInSpeedZone(i).Value;
        r.TimeInSpeedZone.Add(new(i, val));
      }
    }

    if (m.GetNumTimeInCadenceZone() > 0)
    {
      r.NumTimeInCadenceZone = m.GetNumTimeInCadenceZone();
      r.TimeInCadenceZone = new List<(int index, float value)>();
      for (int i = 0; i < r.NumTimeInCadenceZone; i++)
      {
        var val = m.GetTimeInCadenceZone(i).Value;
        r.TimeInCadenceZone.Add(new(i, val));
      }
    }

    if (m.GetNumTimeInPowerZone() > 0)
    {
      r.NumTimeInPowerZone = m.GetNumTimeInPowerZone();
      r.TimeInPowerZone = new List<(int index, float value)>();
      for (int i = 0; i < r.NumTimeInPowerZone; i++)
      {
        var val = m.GetTimeInPowerZone(i).Value;
        r.TimeInPowerZone.Add(new(i, val));
      }
    }

    if (m.GetNumAvgLeftPowerPhase() > 0)
    {
      r.NumAvgLeftPowerPhase = m.GetNumAvgLeftPowerPhase();
      r.AvgLeftPowerPhase = new List<(int index, float value)>();
      for (int i = 0; i < r.NumAvgLeftPowerPhase; i++)
      {
        var val = m.GetAvgLeftPowerPhase(i).Value;
        r.AvgLeftPowerPhase.Add(new(i, val));
      }
    }

    if (m.GetNumAvgLeftPowerPhasePeak() > 0)
    {
      r.NumAvgLeftPowerPhasePeak = m.GetNumAvgLeftPowerPhasePeak();
      r.AvgLeftPowerPhasePeak = new List<(int index, float value)>();
      for (int i = 0; i < r.NumAvgLeftPowerPhasePeak; i++)
      {
        var val = m.GetAvgLeftPowerPhasePeak(i).Value;
        r.AvgLeftPowerPhasePeak.Add(new(i, val));
      }
    }

    if (m.GetNumAvgRightPowerPhase() > 0)
    {
      r.NumAvgRightPowerPhase = m.GetNumAvgRightPowerPhase();
      r.AvgRightPowerPhase = new List<(int index, float value)>();
      for (int i = 0; i < r.NumAvgRightPowerPhase; i++)
      {
        var val = m.GetAvgRightPowerPhase(i).Value;
        r.AvgRightPowerPhase.Add(new(i, val));
      }
    }

    if (m.GetNumAvgRightPowerPhasePeak() > 0)
    {
      r.NumAvgRightPowerPhasePeak = m.GetNumAvgRightPowerPhasePeak();
      r.AvgRightPowerPhasePeak = new List<(int index, float value)>();
      for (int i = 0; i < r.NumAvgRightPowerPhasePeak; i++)
      {
        var val = m.GetAvgRightPowerPhasePeak(i).Value;
        r.AvgRightPowerPhasePeak.Add(new(i, val));
      }
    }

    if (m.GetNumAvgPowerPosition() > 0)
    {
      r.NumAvgPowerPosition = m.GetNumAvgPowerPosition();
      r.AvgPowerPosition = new List<(int index, ushort value)>();
      for (int i = 0; i < r.NumAvgPowerPosition; i++)
      {
        var val = m.GetAvgPowerPosition(i).Value;
        r.AvgPowerPosition.Add(new(i, val));
      }
    }

    if (m.GetNumMaxPowerPosition() > 0)
    {
      r.NumMaxPowerPosition = m.GetNumMaxPowerPosition();
      r.MaxPowerPosition = new List<(int index, ushort value)>();
      for (int i = 0; i < r.NumMaxPowerPosition; i++)
      {
        var val = m.GetMaxPowerPosition(i).Value;
        r.MaxPowerPosition.Add(new(i, val));
      }
    }

    if (m.GetNumAvgCadencePosition() > 0)
    {
      r.NumAvgCadencePosition = m.GetNumAvgCadencePosition();
      r.AvgCadencePosition = new List<(int index, byte value)>();
      for (int i = 0; i < r.NumAvgCadencePosition; i++)
      {
        var val = m.GetAvgCadencePosition(i).Value;
        r.AvgCadencePosition.Add(new(i, val));
      }
    }

    if (m.GetNumMaxCadencePosition() > 0)
    {
      r.NumMaxCadencePosition = m.GetNumMaxCadencePosition();
      r.MaxCadencePosition = new List<(int index, byte value)>();
      for (int i = 0; i < r.NumMaxCadencePosition; i++)
      {
        var val = m.GetMaxCadencePosition(i).Value;
        r.MaxCadencePosition.Add(new(i, val));
      }
    }

    r.AddDeveloperFields(m);
    return r;
  }
}