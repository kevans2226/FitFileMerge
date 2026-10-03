using Dynastream.Fit;
using DateTime = System.DateTime;

namespace FitFileModifierLibrary.Data.Model;

public class LapRecord : MessageRecord
{

  public ushort? MessageIndex { get; set; }
  public DateTime Timestamp { get; set; }
  public string Event { get; set; }
  public string EventType { get; set; }
  public DateTime StartTime { get; set; }
  public decimal? StartPositionLat { get; set; }
  public decimal? StartPositionLong { get; set; }
  public decimal? EndPositionLat { get; set; }
  public decimal? EndPositionLong { get; set; }
  public float? TotalElapsedTime { get; set; }
  public float? TotalTimerTime { get; set; }
  public float? TotalDistance { get; set; }
  public uint? TotalCycles { get; set; }
  public uint? TotalStrides { get; set; }
  public uint? TotalStrokes { get; set; }
  public ushort? TotalCalories { get; set; }
  public ushort? TotalFatCalories { get; set; }
  public float? AvgSpeed { get; set; }
  public float? MaxSpeed { get; set; }
  public byte? AvgHeartRate { get; set; }
  public byte? MaxHeartRate { get; set; }
  public byte? AvgCadence { get; set; }
  public byte? AvgRunningCadence { get; set; }
  public byte? MaxCadence { get; set; }
  public byte? MaxRunningCadence { get; set; }
  public ushort? AvgPower { get; set; }
  public ushort? MaxPower { get; set; }
  public ushort? TotalAscent { get; set; }
  public ushort? TotalDescent { get; set; }
  public string Intensity { get; set; }
  public string LapTrigger { get; set; }
  public string Sport { get; set; }
  public byte? EventGroup { get; set; }
  public ushort? NumLengths { get; set; }
  public ushort? NormalizedPower { get; set; }
  public ushort? LeftRightBalance { get; set; }
  public ushort? FirstLengthIndex { get; set; }
  public float? AvgStrokeDistance { get; set; }
  public string SwimStroke { get; set; }
  public string SubSport { get; set; }
  public ushort? NumActiveLength { get; set; }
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
  public int? NumTimeInHrZone { get; set; }  
  public List<(int index, float value)> TimeInHrZone { get; set; }
  public int? NumTimeInSpeedZone { get; set; }
  public List<(int index, float value)> TimeInSpeedZone { get; set; }
  public int? NumTimeInCadenceZone { get; set; }
  public List<(int index, float value)> TimeInCadenceZone { get; set; }
  public int? NumTimeInPowerZone { get; set; }
  public List<(int index, float value)> TimeInPowerZone { get; set; }
  public ushort? RepetitionNum { get; set; }
  public float? MinAltitude { get; set; }
  public byte? MinHeartRate { get; set; }
  public float? ActiveTime { get; set; }
  public ushort? WktStepIndex { get; set; }
  public ushort? OpponentScore { get; set; }
  public int NumStrokeCount { get; set; }
  public List<(int index, ushort value)> StrokesCount { get; set; }
  public int NumZoneCount { get; set; }
  public List<(int index, ushort value)> ZoneCount { get; set; }
  public float? AvgVerticalOscillation { get; set; }
  public float? AvgStanceTimePercent { get; set; }
  public float? AvgStanceTime { get; set; }
  public float? AvgFractionalCadence { get; set; }
  public float? MaxFractionalCadence { get; set; }
  public float? TotalFractionalCycles { get; set; }
  public ushort? PlayerScore { get; set; }
  public int NumAvgTotalHemoglobinConc { get; set; }
  public List<(int index, float value)> AvgTotalHemoglobinConc { get; set; }
  public int NumMinTotalHemoglobinConc { get; set; }
  public List<(int index, float value)> MinTotalHemoglobinConc { get; set; }
  public int NumMaxTotalHemoglobinConc { get; set; }
  public List<(int index, float value)> MaxTotalHemoglobinConc { get; set; }
  public int NumAvgSaturatedHemoglobinPercent { get; set; }
  public List<(int index, float value)> AvgSaturatedHemoglobinPercent { get; set; }
  public int? NumMinSaturatedHemoglobinPercent { get; set; }
  public List<(int index, float value)> MinSaturatedHemoglobinPercent { get; set; }
  public int? NumMaxSaturatedHemoglobinPercent { get; set; }
  public List<(int index, float value)> MaxSaturatedHemoglobinPercent { get; set; }
  public float? AvgLeftTorqueEffectiveness { get; set; }
  public float? AvgRightTorqueEffectiveness { get; set; }
  public float? AvgLeftPedalSmoothness { get; set; }
  public float? AvgRightPedalSmoothness { get; set; }
  public float? AvgCombinedPedalSmoothness { get; set; }
  public float? TimeStanding { get; set; }
  public ushort? StandCount { get; set; }
  public sbyte? AvgLeftPco { get; set; }
  public sbyte? AvgRightPco { get; set; }
  public int? NumAvgLeftPowerPhase { get; set; }
  public List<(int index, float value)> AvgLeftPowerPhase { get; set; }
  public int? NumAvgLeftPowerPhasePeak { get; set;  }
  public List<(int index, float value)> AvgLeftPowerPhasePeak { get; set; }
  public int? NumAvgRightPowerPhase { get; set;  }
  public List<(int index, float value)> AvgRightPowerPhase { get; set;  }
  public int? NumAvgRightPowerPhasePeak { get; set;  }
  public List<(int index, float value)> AvgRightPowerPhasePeak { get; set;  }
  public int? NumAvgPowerPosition { get; set; }
  public List<(int index, float value)> AvgPowerPosition { get; set;  }
  public int? NumMaxPowerPosition { get; set;  }
  public List<(int index, ushort value)> MaxPowerPosition { get; set; } 
  public int? NumAvgCadencePosition { get; set; }
  public List<(int index, byte value)> AvgCadencePosition { get; set; }
  public int? NumMaxCadencePosition { get; set; }
  public List<(int index, byte value)> MaxCadencePosition { get; set; }
  public float? EnhancedAvgSpeed { get; set; }
  public float? EnhancedMaxSpeed { get; set; }
  public float? EnhancedAvgAltitude { get; set; }
  public float? EnhancedMinAltitude { get; set; }
  public float? EnhancedMaxAltitude { get; set; }
  public ushort? AvgLevMotorPower { get; set; }
  public ushort? MaxLevMotorPower { get; set; }
  public float? LevBatteryConsumption { get; set; }
  public float? AvgVerticalRatio { get; set; }
  public float? AvgStanceTimeBalance { get; set; }
  public float? AvgStepLength { get; set; }
  public float? AvgVam { get; set; }
  public float? AvgDepth { get; set; }
  public float? MaxDepth { get; set; }
  public sbyte? MinTemperature { get; set; }
  public float? EnhancedAvgRespirationRate { get; set; }
  public float? EnhancedMaxRespirationRate { get; set; }
  public byte? AvgRespirationRate { get; set; }
  public byte? MaxRespirationRate { get; set; }
  public float? TotalGrit { get; set; }
  public float? TotalFlow { get; set; }
  public ushort? JumpCount { get; set; }
  public float? AvgGrit { get; set; }
  public float?AvgFlow { get; set; }
  public float? TotalFractionalAscent { get; set; }
  public float? TotalFractionalDescent { get; set; }
  public float? AvgCoreTemperature { get; set; }
  public float? MinCoreTemperature { get; set; }
  public float? MaxCoreTemperature { get; set; }

  public static LapRecord FromMessage(LapMesg lap)
  {
    var l = new LapRecord();
    l.ActiveTime = lap.GetActiveTime(); 
    l.AvgAltitude = lap.GetAvgAltitude();
    l.AvgCadence = lap.GetAvgCadence();

    if(lap.GetNumAvgCadencePosition() > 0)
    {
      l.NumAvgCadencePosition = lap.GetNumAvgCadencePosition();
      l.AvgCadencePosition = new List<(int index, byte value)>(); 
      for(int i = 0; i < l.NumAvgCadencePosition; i++)
      {
        byte value = lap.GetAvgCadencePosition(i).Value; 
        l.AvgCadencePosition.Add((i, value)); 
      }
    }
    l.AvgCombinedPedalSmoothness = lap.GetAvgCombinedPedalSmoothness(); 
    l.AvgCoreTemperature = lap.GetAvgCoreTemperature();
    l.AvgDepth = lap.GetAvgDepth(); 
    l.AvgFlow = lap.GetAvgFlow(); 
    l.AvgFractionalCadence = lap.GetAvgFractionalCadence(); 
    l.AvgGrade = lap.GetAvgGrade();
    l.AvgGrit = lap.GetAvgGrade(); 
    l.AvgHeartRate = lap.GetAvgHeartRate(); 
    l.AvgLeftPco = lap.GetAvgLeftPco(); 
    l.AvgLeftPedalSmoothness = lap.GetAvgLeftPedalSmoothness(); 
    
    if(lap.GetNumAvgLeftPowerPhase() > 0) {  
      l.NumAvgLeftPowerPhase = lap.GetNumAvgLeftPowerPhase(); 
      l.AvgLeftPowerPhase = new List<(int index, float value)>(); 
      for(int i = 0; i < l.NumAvgLeftPowerPhase; i++) {  
        float value = lap.GetAvgLeftPowerPhase(i).Value; 
        l.AvgLeftPowerPhase.Add( new (i, value) ); 
      }
    }

    if(lap.GetNumAvgLeftPowerPhasePeak() > 0)
    {
      l.NumAvgLeftPowerPhasePeak = lap.GetNumAvgLeftPowerPhasePeak(); 
      l.AvgLeftPowerPhasePeak = new List<(int index, float value)>(); 
      for(int i = 0; i < l.NumAvgLeftPowerPhasePeak; i++)
      {
        float value = lap.GetAvgLeftPowerPhasePeak(i).Value; 
        l.AvgLeftPowerPhasePeak.Add( new (i, value)) ;
      }
    }

    l.AvgLeftTorqueEffectiveness = lap.GetAvgLeftTorqueEffectiveness();
    l.AvgLevMotorPower = lap.GetAvgLevMotorPower(); 
    l.AvgNegGrade = lap.GetAvgNegGrade();
    l.AvgNegVerticalSpeed = lap.GetAvgNegVerticalSpeed(); 
    l.AvgPosGrade = lap.GetAvgPosGrade(); 
    l.AvgPosVerticalSpeed = lap.GetAvgPosVerticalSpeed(); 
    l.AvgPower = lap.GetAvgPower(); 

    if(lap.GetNumAvgPowerPosition() > 0)
    {
      l.NumAvgPowerPosition = lap.GetNumAvgPowerPosition(); 
      l.AvgPowerPosition = new List<(int index, float value)>(); 
      for(int i = 0; i < l.NumAvgPowerPosition; i++)
      {
        float value = lap.GetAvgPowerPosition(i).Value; 
        l.AvgPowerPosition.Add(new (i, value)); 
      }
    }

    l.AvgRespirationRate = lap.GetMaxRespirationRate();
    l.AvgRightPco = lap.GetAvgRightPco(); 
    l.AvgRightPedalSmoothness = lap.GetAvgRightPedalSmoothness();
    if(lap.GetNumAvgRightPowerPhase() > 0) {  
      l.NumAvgRightPowerPhase = lap.GetNumAvgRightPowerPhase(); 
      l.AvgRightPowerPhase = new List<(int index, float value)>(); 
      for(int i = 0; i < l.NumAvgRightPowerPhase; i++)
      {
        float value = lap.GetAvgRightPowerPhase(i).Value; 
        l.AvgRightPowerPhase.Add(new (i, value));
      }
    }

    if(lap.GetNumAvgRightPowerPhasePeak() > 0)
    {
      l.NumAvgRightPowerPhasePeak = lap.GetNumAvgRightPowerPhasePeak(); 
      l.AvgRightPowerPhasePeak = new List<(int index, float value)>();
      for(int i = 0; i < l.NumAvgRightPowerPhasePeak; i++)
      {
        float value = lap.GetAvgRightPowerPhasePeak(i).Value; 
        l.AvgRightPowerPhasePeak.Add(new (i, value));
      }
    }
    l.AvgRightTorqueEffectiveness = lap.GetAvgRightTorqueEffectiveness();
    l.AvgRunningCadence = lap.GetAvgRunningCadence(); 
    if(lap.GetNumAvgSaturatedHemoglobinPercent() > 0) {  
      l.NumAvgSaturatedHemoglobinPercent = lap.GetNumAvgSaturatedHemoglobinPercent(); 
      l.AvgSaturatedHemoglobinPercent = new List<(int index, float value)>();
      for(int i = 0; i < l.NumAvgSaturatedHemoglobinPercent; i++)
      {
        float value = lap.GetAvgSaturatedHemoglobinPercent(i).Value; 
        l.AvgSaturatedHemoglobinPercent.Add(new (i, value)); 
      }
    }

    l.AvgSpeed = lap.GetAvgSpeed(); 
    l.AvgStanceTime = lap.GetAvgStanceTime(); 
    l.AvgStanceTimeBalance = lap.GetAvgStanceTimeBalance(); 
    l.AvgStanceTimePercent = lap.GetAvgStanceTimePercent(); 
    l.AvgStepLength = lap.GetAvgStepLength(); 
    l.AvgStrokeDistance = lap.GetAvgStrokeDistance();
    l.AvgTemperature = lap.GetAvgTemperature(); 
    if(lap.GetNumAvgTotalHemoglobinConc() > 0) {  
      l.NumAvgTotalHemoglobinConc = lap.GetNumAvgTotalHemoglobinConc(); 
      l.AvgTotalHemoglobinConc = new List<(int index, float value)>(); 
      for(int i = 0; i < l.NumAvgTotalHemoglobinConc; i++)
      {
        float value = lap.GetAvgTotalHemoglobinConc(i).Value; 
        l.AvgTotalHemoglobinConc.Add(new (i, value));
      }
    }
    l.AvgVam = lap.GetAvgVam(); 
    l.AvgVerticalOscillation = lap.GetAvgVerticalOscillation(); 
    l.AvgVerticalRatio = lap.GetAvgVerticalRatio();
    l.EndPositionLat = lap.GetEndPositionLat();
    l.EndPositionLong = lap.GetEndPositionLong();
    l.EnhancedAvgAltitude = lap.GetEnhancedAvgAltitude();
    l.EnhancedAvgRespirationRate = lap.GetEnhancedAvgRespirationRate(); 
    l.EnhancedAvgSpeed = lap.GetEnhancedAvgSpeed(); 
    l.EnhancedMaxAltitude = lap.GetEnhancedMaxAltitude(); 
    l.EnhancedMaxRespirationRate = lap.GetEnhancedMaxRespirationRate(); 
    l.EnhancedMaxSpeed = lap.GetEnhancedMaxSpeed(); 
    l.EnhancedMinAltitude = lap.GetEnhancedMinAltitude(); 
    l.Event = lap.GetEvent()?.ToString(); 
    l.EventGroup = lap.GetEventGroup();
    l.EventType =  lap.GetEventType()?.ToString(); 
    l.FirstLengthIndex = lap.GetFirstLengthIndex();
    l.GpsAccuracy = lap.GetGpsAccuracy();
    l.Intensity = lap.GetIntensity()?.ToString();
    l.JumpCount = lap.GetJumpCount(); 
    l.LapTrigger = lap.GetLapTrigger()?.ToString(); 
    l.LeftRightBalance = lap.GetLeftRightBalance(); 
    l.LevBatteryConsumption = lap.GetLevBatteryConsumption(); 
    l.MaxAltitude = lap.GetMaxAltitude();
    l.MaxCadence = lap.GetMaxCadence(); 
    if(lap.GetNumMaxCadencePosition() > 0) {  
      l.NumMaxCadencePosition = lap.GetNumMaxCadencePosition(); 
      l.MaxCadencePosition = new List<(int index, byte value)>(); 
      for(int i = 0; i < l.NumMaxCadencePosition; i++)
      {
        byte value = lap.GetMaxCadencePosition(i).Value; 
        l.MaxCadencePosition.Add(new (i, value)); 
      }
    }
    l.MaxCoreTemperature = lap.GetMaxCoreTemperature();
    l.MaxDepth = lap.GetMaxDepth(); 
    l.MaxFractionalCadence = lap.GetMaxFractionalCadence(); 
    l.MaxHeartRate = lap.GetMaxHeartRate(); 
    l.MaxLevMotorPower = lap.GetMaxLevMotorPower(); 
    l.MaxNegGrade = lap.GetMaxNegGrade();
    l.MaxNegVerticalSpeed = lap.GetMaxNegVerticalSpeed();
    l.MaxPosGrade = lap.GetMaxPosGrade();
    l.MaxPosVerticalSpeed = lap.GetMaxPosVerticalSpeed();
    l.MaxPower = lap.GetMaxPower();
    if(lap.GetNumMaxPowerPosition() > 0) {  
      l.NumMaxPowerPosition = lap.GetNumMaxPowerPosition(); 
      l.MaxPowerPosition = new List<(int, ushort)>(); 
      for(int i = 0; i < l.NumMaxPowerPosition; i++)
      {
        ushort value = lap.GetMaxPowerPosition(i).Value ; 
        l.MaxPowerPosition.Add(new (i, value)); 
      }
    }
    l.MaxRespirationRate = lap.GetMaxRespirationRate();
    l.MaxRunningCadence = lap.GetMaxRunningCadence();

    if(lap.GetNumMaxSaturatedHemoglobinPercent() > 0) {  
      l.NumMaxSaturatedHemoglobinPercent = lap.GetNumMaxSaturatedHemoglobinPercent(); 
      l.MaxSaturatedHemoglobinPercent = new List<(int index, float value)>(); 
      for(int i = 0; i < l.NumMaxSaturatedHemoglobinPercent; i++)
      {
        float value = lap.GetMaxSaturatedHemoglobinPercent(i).Value ;
        l.MaxSaturatedHemoglobinPercent.Add(new (i, value)); 
      }
    }

    l.MaxSpeed = lap.GetMaxSpeed(); 
    l.MaxTemperature = lap.GetMaxTemperature(); 

    if(lap.GetNumMaxTotalHemoglobinConc() > 0) {  
      l.NumMaxTotalHemoglobinConc = lap.GetNumMaxTotalHemoglobinConc(); 
      l.MaxTotalHemoglobinConc = new List<(int index, float value)>(); 
      for(int i = 0; i < l.NumMaxTotalHemoglobinConc; i++)
      {
        float value = lap.GetMaxTotalHemoglobinConc(i).Value; 
        l.MaxTotalHemoglobinConc.Add(new (i, value)); 
      }
    }

    l.MessageIndex = lap.GetMessageIndex(); 
    l.MinAltitude = lap.GetMinAltitude(); 
    l.MinCoreTemperature = lap.GetMinCoreTemperature(); 
    l.MinHeartRate = lap.GetMinHeartRate(); 
    if(lap.GetNumMinSaturatedHemoglobinPercent() > 0) {  
      l.NumMinSaturatedHemoglobinPercent = lap.GetNumMinSaturatedHemoglobinPercent(); 
      l.MinSaturatedHemoglobinPercent = new List<(int index, float value)>(); 
      for(int i = 0; i < l.NumMinSaturatedHemoglobinPercent; i++)
      {
        float value = lap.GetMinSaturatedHemoglobinPercent(i).Value;
        l.MinSaturatedHemoglobinPercent.Add(new (i, value));  
      }
    }
    l.MinTemperature = lap.GetMinTemperature(); 
    if(lap.GetNumMinTotalHemoglobinConc() > 0) {  
      l.NumMinTotalHemoglobinConc = lap.GetNumMinTotalHemoglobinConc(); 
      l.MinTotalHemoglobinConc = new List<(int index, float value)>(); 
      for(int i = 0; i < l.NumMinTotalHemoglobinConc; i++)
      {
        float value = lap.GetMinTotalHemoglobinConc(i).Value; 
        l.MinTotalHemoglobinConc.Add(new (i, value)); 
      }
    }

    l.NormalizedPower = lap.GetNormalizedPower(); 
    l.NumActiveLength = lap.GetNumActiveLengths(); 
    
    if(lap.GetNumStrokeCount() > 0) {  
      l.NumStrokeCount = lap.GetNumStrokeCount(); 
      l.StrokesCount = new List<(int index, ushort value)>(); 
      for(int i = 0; i < l.NumStrokeCount; i++)
      {
        ushort value = lap.GetStrokeCount(i).Value; 
        l.StrokesCount.Add(new (i, value)); 
      }
    }

    if(lap.GetNumTimeInCadenceZone() > 0)
    {
      l.NumTimeInCadenceZone = lap.GetNumTimeInCadenceZone(); 
      l.TimeInCadenceZone = new List<(int index, float value)>(); 
      for(int i = 0; i < l.NumTimeInCadenceZone; i++)
      {
        float value = lap.GetTimeInCadenceZone(i).Value; 
        l.TimeInCadenceZone.Add(new (i, value)); 
      }
    }

    if(lap.GetNumTimeInHrZone() > 0)
    {
      l.NumTimeInHrZone = lap.GetNumTimeInHrZone(); 
      l.TimeInHrZone = new List<(int index, float value)>(); 
      for(int i = 0; i < l.NumTimeInHrZone; i++)
      {
        float value = lap.GetTimeInHrZone(i).Value; 
        l.TimeInHrZone.Add(new (i, value)); 
      }
    }

    if(lap.GetNumTimeInPowerZone() > 0)
    {
      l.NumTimeInPowerZone = lap.GetNumTimeInPowerZone(); 
      l.TimeInPowerZone = new List<(int index, float value)>(); 
      for(int i = 0; i < l.NumTimeInPowerZone; i++)
      {
        float value = lap.GetTimeInPowerZone(i).Value; 
        l.TimeInPowerZone.Add(new (i, value)); 
      }
    }

    if(lap.GetNumTimeInSpeedZone() > 0)
    {
      l.NumTimeInSpeedZone = lap.GetNumTimeInSpeedZone(); 
      l.TimeInSpeedZone = new List<(int index, float value)>(); 
      for(int i = 0; i < l.NumTimeInSpeedZone; i++)
      {
        float value = lap.GetTimeInSpeedZone(i).Value; 
        l.TimeInSpeedZone.Add(new (i, value)); 
      }
    }

    if(lap.GetNumZoneCount() > 0) {  
      l.NumZoneCount = lap.GetNumZoneCount(); 
      l.ZoneCount = new List<(int index, ushort value)>(); 
      for(int i = 0; i < l.NumZoneCount; i++)
      {
        ushort value = lap.GetZoneCount(i).Value; 
        l.ZoneCount.Add(new (i, value)); 
      }
    }
    l.OpponentScore = lap.GetOpponentScore(); 
    l.PlayerScore = lap.GetPlayerScore(); 
    l.RepetitionNum = lap.GetRepetitionNum(); 
    l.Sport = lap.GetSport()?.ToString(); 
    l.StandCount = lap.GetStandCount(); 
    l.StartPositionLat = lap.GetStartPositionLat(); 
    l.StartPositionLong = lap.GetStartPositionLong(); 
    l.StartTime = lap.GetStartTime().GetDateTime(); 
    l.SubSport = lap.GetSubSport()?.ToString(); 
    l.SwimStroke = lap.GetSwimStroke().ToString(); 
    l.Timestamp = lap.GetTimestamp().GetDateTime(); 
    l.TotalAscent = lap.GetTotalAscent(); 
    l.TotalCalories = lap.GetTotalCalories(); 
    l.TotalCycles = lap.GetTotalCycles(); 
    l.TotalDescent = lap.GetTotalDescent(); 
    l.TotalElapsedTime = lap.GetTotalElapsedTime(); 
    l.TotalFatCalories = lap.GetTotalFatCalories(); 
    l.TotalFlow = lap.GetTotalFlow(); 
    l.TotalFractionalAscent = lap.GetTotalFractionalAscent(); 
    l.TotalFractionalDescent = lap.GetTotalFractionalDescent(); 
    l.TotalGrit = lap.GetTotalGrit(); 
    l.TotalMovingTime = lap.GetTotalMovingTime(); 
    l.TotalStrides = lap.GetTotalStrides(); 
    l.TotalStrokes = lap.GetTotalStrokes(); 
    l.TotalTimerTime = lap.GetTotalTimerTime(); 
    l.TotalWork = lap.GetTotalWork(); 
    l.WktStepIndex = lap.GetWktStepIndex();

    l.AddDeveloperFields(lap); 
    
    return l; 
  }
}