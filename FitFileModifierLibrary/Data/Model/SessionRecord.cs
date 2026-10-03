using Dynastream.Fit;
using DateTime = System.DateTime;

namespace FitFileModifierLibrary.Data.Model;

public class SessionRecord : MessageRecord
{
  public ushort? MessageIndex { get; set; }
  public DateTime Timestamp { get; set; }
  public byte? Event { get; set; }
  public byte? EventType { get; set; }
  public DateTime? StartTime { get; set; }
  public int? StartPositionLatitude { get; set; }
  public int? StartPositionLongitude { get; set; }
  public byte? Sport { get; set; }
  public byte? SubSport { get; set; }
  public float? TotalElapsedTime { get; set; }
  public float? TotalTimerTime { get; set; }
  public float? TotalDistance { get; set; }
  public uint? TotalCycles { get; set; }
  public uint? TotalReps { get; set; }
  public uint? TotalStrides { get; set; }
  public uint? TotalStrokes { get; set; }
  public uint? TotalPushes { get; set; }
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
  public float? TotalTrainingEffect { get; set; }
  public ushort? FirtLapIndex { get; set; }
  public ushort? NumLaps { get; set; }
  public byte? GetEventGroup { get; set; }
  public byte? SessionTrigger { get; set; }
  public int? NetLac { get; set; }
  public int? NetLong { get; set; }
  public int? SwcLat { get; set; }
  public int? SwcLong { get; set; }
  public ushort? NumLengths { get; set; }
  public ushort? NormalizedPower { get; set; }
  public float? TrainingStressScore { get; set; }
  public float? IntensityFactor { get; set; }
  public ushort? LeftRightBalance { get; set; }
  public int? EndPositionLat { get; set; }
  public int? EndPositionLong { get; set; }
  public float? AvgStrokeCount { get; set; }
  public float? AvgStrokeDistance { get; set; }
  public byte? SwimStroke { get; set; }
  public float? PoolLength { get; set; }
  public ushort? ThresholdPower { get; set; }
  public byte? PoolLengthUnit { get; set; }
  public ushort? NumActiveLengths { get; set; }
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
  public byte? MinHeartRate { get; set; }
  public float? AvgLapTime { get; set; }
  public ushort? BestLapIndex { get; set; }
  public float? MinAltitude { get; set; }
  public float? ActiveTime { get; set; }
  public ushort? PlayerScore { get; set; }
  public ushort? OpponentScore { get; set; }
  public byte[] OpponentName { get; set; }
  public string OpponentNameAsString { get; set; }
  public float? MaxBallSpeed { get; set; }
  public float? AvgBallSpeed { get; set; }
  public float? AvgVerticalOscillation { get; set; }
  public float? AvgStanceTimePercent { get; set; }
  public float? AvgStanceTime { get; set; }
  public float? AvgFractionalCadence { get; set; }
  public float? MaxFractionalCadence { get; set; }
  public float? TotalFractionalCycles { get; set; }
  public int NumMinTotalHemoglobinConc { get; set; }
  public int NumAvgSaturatedHemoglobinPercent { get; set; }
  public int NumMinSaturatedHemoglobinPercent { get; set; }
  public int NumMaxSaturatedHemoglobinPercent { get; set; }
  public float? AvgLeftTorqueEffectiveness { get; set; }
  public float? AvgRightTorqueEffectiveness { get; set; }
  public float? AvgLeftPedalSmoothness { get; set; }
  public float? AvgRightPedalSmoothness { get; set; }
  public float? AvgCombinedPedalSmoothness { get; set; }
  public byte[] SportProfileName { get; set; }
  public string SportProfileNameAsString { get; set; }
  public byte? SportIndex { get; set; }
  public float? TimeStanding { get; set; }
  public ushort? StandCount { get; set; }
  public sbyte? AvgLeftPco { get; set; }
  public sbyte? AvgRightPco { get; set; }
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
  public float? TotalAnaerobicTrainingEffect { get; set; }
  public float? AvgVam { get; set; }
  public float? AvgDepth { get; set; }
  public float? MaxDepth { get; set; }
  public uint? SurfaceInterval { get; set; }
  public byte? StartCns { get; set; }
  public byte? EndCns { get; set; }
  public ushort? StartN2 { get; set; }
  public ushort? EndN2 { get; set; }
  public byte? AvgRespirationRate { get; set; }
  public byte? MaxRespirationRate { get; set; }
  public byte? MinRespirationRate { get; set; }
  public sbyte? MinTemperature { get; set; }
  public ushort? O2Toxicity { get; set; }
  public uint? DiveNumber { get; set; }
  public float? TrainingLoadPeak { get; set; }
  public float? EnhancedAvgRespirationRate { get; set; }
  public float? EnhancedMaxRespirationRate { get; set; }
  public float? EnhancedMinRespirationRate { get; set; }
  public float? TotalGrit { get; set; }
  public float? TotalFlow { get; set; }
  public ushort? JumpCount { get; set; }
  public float? AvgGrit { get; set; }
  public float? AvgFlow { get; set; }
  public byte? WorkoutFeel { get; set; }
  public byte? WorkoutRpe { get; set; }
  public byte? AvgSpo2 { get; set; }
  public byte? AvgStress { get; set; }
  public ushort? MetabolicCalories { get; set; }
  public byte? SdrrHrv { get; set; }
  public byte? RmssdHrv { get; set; }
  public float? TotalFractionalAscent { get; set; }
  public float? TotalFractionalDescent { get; set; }
  public float? AvgCoreTemperature { get; set; }
  public float? MinCoreTemperature { get; set; }
  public float? MaxCoreTemperature { get; set; }

  public static SessionRecord GetFromMessage(SessionMesg? m)
  {
    if (m == null) return null;

    var s = new SessionRecord();
    if (m.GetMessageIndex() != null) s.MessageIndex = m.GetMessageIndex();
    if (m.GetTimestamp() != null) s.Timestamp = m.GetTimestamp().GetDateTime();
    if (m.GetEvent() != null) s.Event = (byte?)m.GetEvent();
    if (m.GetEventType() != null) s.EventType = (byte?)m.GetEventType();
    if (m.GetStartTime() != null) s.StartTime = m.GetStartTime().GetDateTime();
    if (m.GetStartPositionLat() != null) s.StartPositionLatitude = m.GetStartPositionLat();
    if(m.GetStartPositionLong() != null) s.StartPositionLongitude = m.GetStartPositionLong();
    if(m.GetSport() != null) s.Sport = (byte?)m.GetSport();
    if(m.GetSubSport() != null) s.SubSport = (byte?)m.GetSubSport();
    if(m.GetTotalElapsedTime() != null) s.TotalElapsedTime = m.GetTotalElapsedTime();
    if(m.GetTotalTimerTime() != null) s.TotalTimerTime = m.GetTotalTimerTime();
    if(m.GetTotalDistance() != null) s.TotalDistance = m.GetTotalDistance();
    if(m.GetTotalCycles() != null) s.TotalCycles = m.GetTotalCycles();
    if(m.GetTotalReps() != null) s.TotalReps = m.GetTotalReps();
    if(m.GetTotalStrides() != null) s.TotalStrides = m.GetTotalStrides();
    if(m.GetTotalStrokes() != null) s.TotalStrokes = m.GetTotalStrokes();
    s.TotalPushes = m.GetTotalPushes();
    s.TotalCalories = m.GetTotalCalories();
    s.TotalFatCalories = m.GetTotalFatCalories();
    s.AvgSpeed = m.GetAvgSpeed();
    s.MaxSpeed = m.GetMaxSpeed();
    s.AvgHeartRate = m.GetAvgHeartRate();
    s.MaxHeartRate = m.GetMaxHeartRate();
    s.AvgCadence = m.GetAvgCadence();
    s.AvgRunningCadence = m.GetAvgRunningCadence();
    s.MaxCadence = m.GetMaxCadence();
    s.MaxRunningCadence = m.GetMaxRunningCadence();
    s.AvgPower = m.GetAvgPower();
    s.MaxPower = m.GetMaxPower();
    s.TotalAscent = m.GetTotalAscent();
    s.TotalDescent = m.GetTotalDescent();
    s.TotalTrainingEffect = m.GetTotalTrainingEffect();
    s.FirtLapIndex = m.GetFirstLapIndex();
    s.NumLaps = m.GetNumLaps();
    s.GetEventGroup = m.GetEventGroup();
    s.NetLac = m.GetNecLat();
    s.NetLong = m.GetNecLong();
    s.SwcLat = m.GetSwcLat();
    s.SwcLong = m.GetSwcLong();
    s.NumLengths = m.GetNumLengths();
    s.NormalizedPower = m.GetNormalizedPower();
    s.TrainingStressScore = m.GetTrainingStressScore();
    s.IntensityFactor = m.GetIntensityFactor();
    s.LeftRightBalance = m.GetLeftRightBalance();
    s.EndPositionLat = m.GetEndPositionLat();
    s.EndPositionLong = m.GetEndPositionLong();
    s.AvgStrokeCount = m.GetAvgStrokeCount();
    s.AvgStrokeDistance = m.GetAvgStrokeDistance();
    s.SwimStroke = (byte?)m.GetSwimStroke();
    s.PoolLength = m.GetPoolLength();
    s.ThresholdPower = m.GetThresholdPower();
    s.PoolLengthUnit = (byte?)m.GetPoolLengthUnit();
    s.NumActiveLengths = m.GetNumActiveLengths();
    s.TotalWork = m.GetTotalWork();
    s.AvgAltitude = m.GetAvgAltitude();
    s.MaxAltitude = m.GetMaxAltitude();
    s.GpsAccuracy = m.GetGpsAccuracy();
    s.AvgGrade = m.GetAvgGrade();
    s.AvgPosGrade = m.GetAvgPosGrade();
    s.AvgNegGrade = m.GetAvgNegGrade();
    s.MaxPosGrade = m.GetMaxPosGrade();
    s.MaxNegGrade = m.GetMaxNegGrade();
    s.AvgTemperature = m.GetAvgTemperature();
    s.MaxTemperature = m.GetMaxTemperature();
    s.TotalMovingTime = m.GetTotalMovingTime();
    s.AvgPosVerticalSpeed = m.GetAvgPosVerticalSpeed();
    s.AvgNegVerticalSpeed = m.GetAvgNegVerticalSpeed();
    s.MaxPosVerticalSpeed = m.GetMaxPosVerticalSpeed();
    s.MaxNegVerticalSpeed = m.GetMaxNegVerticalSpeed();
    s.MinHeartRate = m.GetMinHeartRate();
    s.AvgLapTime = m.GetAvgLapTime();
    s.BestLapIndex = m.GetBestLapIndex();
    s.MinAltitude = m.GetMinAltitude();
    s.ActiveTime = m.GetActiveTime();
    s.PlayerScore = m.GetPlayerScore();
    s.OpponentScore = m.GetOpponentScore();
    try
    {
      s.OpponentName = m.GetOpponentName();
    }
    catch (NullReferenceException)
    {
    }

    s.MaxBallSpeed = m.GetMaxBallSpeed();
    s.AvgBallSpeed = m.GetAvgBallSpeed();
    s.AvgVerticalOscillation = m.GetAvgVerticalOscillation();
    s.AvgStanceTimePercent = m.GetAvgStanceTimePercent();
    s.AvgStanceTime = m.GetAvgStanceTime();
    s.AvgFractionalCadence = m.GetAvgFractionalCadence();
    s.MaxFractionalCadence = m.GetMaxFractionalCadence();
    s.TotalFractionalCycles = m.GetTotalFractionalCycles();
    s.AvgLeftTorqueEffectiveness = m.GetAvgLeftTorqueEffectiveness();
    s.AvgRightTorqueEffectiveness = m.GetAvgRightTorqueEffectiveness();
    s.AvgLeftPedalSmoothness = m.GetAvgLeftPedalSmoothness();
    s.AvgRightPedalSmoothness = m.GetAvgRightPedalSmoothness();
    s.AvgCombinedPedalSmoothness = m.GetAvgCombinedPedalSmoothness();
    try
    {
      s.SportProfileName = m.GetSportProfileName();
    }
    catch(NullReferenceException) {}

    s.SportIndex = m.GetSportIndex();
    s.TimeStanding = m.GetTimeStanding();
    s.StandCount = m.GetStandCount();
    s.AvgLeftPco = m.GetAvgLeftPco();
    s.AvgRightPco = m.GetAvgRightPco();
    s.EnhancedAvgSpeed = m.GetEnhancedAvgSpeed();
    s.EnhancedMaxSpeed = m.GetEnhancedMaxSpeed();
    s.EnhancedAvgAltitude = m.GetEnhancedAvgAltitude();
    s.EnhancedMinAltitude = m.GetEnhancedMinAltitude();
    s.EnhancedMaxAltitude = m.GetEnhancedMaxAltitude();
    s.AvgLevMotorPower = m.GetAvgLevMotorPower();
    s.MaxLevMotorPower = m.GetMaxLevMotorPower();
    s.LevBatteryConsumption = m.GetLevBatteryConsumption();
    s.AvgVerticalRatio = m.GetAvgVerticalRatio();
    s.AvgStanceTimeBalance = m.GetAvgStanceTimeBalance();
    s.AvgStepLength = m.GetAvgStepLength();
    s.TotalAnaerobicTrainingEffect = m.GetTotalAnaerobicTrainingEffect();
    s.AvgVam = m.GetAvgVam();
    s.AvgDepth = m.GetAvgDepth();
    s.MaxDepth = m.GetMaxDepth();
    s.SurfaceInterval = m.GetSurfaceInterval();
    s.StartCns = m.GetStartCns();
    s.EndCns = m.GetEndCns();
    s.StartN2 = m.GetStartN2();
    s.EndN2 = m.GetEndN2();
    s.AvgRespirationRate = m.GetAvgRespirationRate();
    s.MaxRespirationRate = m.GetMaxRespirationRate();
    s.MinRespirationRate = m.GetMinRespirationRate();
    s.MinTemperature = m.GetMinTemperature();
    s.O2Toxicity = m.GetO2Toxicity();
    s.DiveNumber = m.GetDiveNumber();
    s.TrainingLoadPeak = m.GetTrainingLoadPeak();
    s.EnhancedAvgRespirationRate = m.GetEnhancedAvgRespirationRate();
    s.EnhancedMaxRespirationRate = m.GetEnhancedMaxRespirationRate();
    s.EnhancedMinRespirationRate = m.GetEnhancedMinRespirationRate();
    s.TotalGrit = m.GetTotalGrit();
    s.TotalFlow = m.GetTotalFlow();
    s.JumpCount = m.GetJumpCount();
    s.AvgGrit = m.GetAvgGrit();
    s.AvgFlow = m.GetAvgFlow();
    s.WorkoutFeel = (byte?)m.GetWorkoutFeel();
    s.WorkoutRpe = (byte?)m.GetWorkoutRpe();
    s.AvgSpo2 = m.GetAvgSpo2();
    s.AvgStress = m.GetAvgStress();
    s.MetabolicCalories = m.GetMetabolicCalories();
    s.SdrrHrv = m.GetSdrrHrv();
    s.RmssdHrv = m.GetRmssdHrv();
    s.TotalFractionalAscent = m.GetTotalFractionalAscent();
    s.TotalFractionalDescent = m.GetTotalFractionalDescent();
    s.AvgCoreTemperature = m.GetAvgCoreTemperature();
    s.MinCoreTemperature = m.GetMinCoreTemperature();
    s.MaxCoreTemperature = m.GetMaxCoreTemperature();
    
    s.AddDeveloperFields(m);
    
    return s;
  }
}