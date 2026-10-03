using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class RecordRecord : MessageRecord
{
  public System.DateTime Timestamp { get; set; }
  public int? PositionLat { get; set; }
  public int? PositionLong { get; set; }
  public float? Altitude { get; set; }
  public byte? HeartRate { get; set; }
  public byte? Cadence { get; set; }
  public float? Distance { get; set; }
  public float? Speed { get; set; }
  public ushort? Power { get; set; }
  public int NumCompressedSpeedDistance { get; set; }
  public List<(int index, byte value)> CompressedSpeedDistance { get; set; }
  public float? Grade { get; set; }
  public byte? Resistance { get; set; }
  public float? TimeFromCourse { get; set; }
  public float? CycleLength { get; set; }
  public sbyte? Temperature { get; set; }
  public int NumSpeed1s { get; set; }
  public List<(int index, float value)> Speed1s { get; set; }
  public byte? Cycles { get; set; }
  public uint? TotalCycles { get; set; }
  public ushort? CompressedAccumulatedPower { get; set; }
  public uint? AccumulatedPower { get; set; }
  public byte? LeftRightBalance { get; set; }
  public byte? GpsAccuracy { get; set; }
  public float? VerticalSpeed { get; set; }
  public ushort? Calories { get; set; }
  public float? VerticalOscillation { get; set; }
  public float? StanceTimePercent { get; set; }
  public float? StanceTime { get; set; }
  public string ActivityType { get; set; }
  public float? LeftTorqueEffectiveness { get; set; }
  public float? RightTorqueEffectiveness { get; set; }
  public float? LeftPedalSmoothness { get; set; }
  public float? RightPedalSmoothness { get; set; }
  public float? CombinedPedalSmoothness { get; set; }
  public float? Time128 { get; set; }
  public string StrokeType { get; set; }
  public byte? Zone { get; set; }
  public float? BallSpeed { get; set; }
  public float? Cadence256 { get; set; }
  public float? FractionalCadence { get; set; }
  public float? TotalHemoglobinConc { get; set; }
  public float? TotalHemoglobinConcMin { get; set; }
  public float? TotalHemoglobinConcMax { get; set; }
  public float? SaturatedHemoglobinPercent { get; set; }
  public float? SaturatedHemoglobinPercentMin { get; set; }
  public float? SaturatedHemoglobinPercentMax { get; set; }
  public byte? DeviceIndex { get; set; }
  public sbyte? LeftPco {  get; set; }
  public sbyte? RightPco { get; set; }
  public int NumLeftPowerPhase { get; set; }
  public List<(int index, float value)> LeftPowerPhases { get; set; }
  public int NumLeftPowerPhasePeak { get; set; }
  public List<(int index, float value)> LeftPowerPhasePeak { get; set; }
  public int NumRightPowerPhase { get; set;  }
  public List<(int index, float value)> RightPowerPhase { get; set; }
  public int NumRightPowerPhasePeak { get; set; }
  public List<(int index, float value)> RightPowerPhasePeak { get; set; }
  public float? EnhancedSpeed { get; set; }
  public float? EnhancedAltitude { get; set; }
  public float? BatterySoc { get; set; }
  public ushort? MotorPower { get; set; }
  public float? VerticalRatio { get; set; }
  public float? StanceTimeBalance { get; set; }
  public float? StepLength { get; set; }
  public float? CycleLength16 { get; set; }
  public uint? AbsolutePressure { get; set; }
  public float? Depth { get; set; }
  public float? NextStopDepth { get; set; }
  public uint? NextStopTime { get; set; }
  public uint? TimeToSurface { get; set; }
  public uint? NdlTime { get; set; }
  public byte? CnsLoad { get; set; }
  public ushort? N2Load { get; set; }
  public byte? RespirationRate { get; set; }
  public float? EnhancedRespirationRate { get; set; }
  public float? Grit { get; set; }
  public float? Flow { get; set; }
  public float? CurrentStress { get; set; }
  public ushort? EbikeTravelRange { get; set; }
  public byte? EbikeBatteryLevel { get; set; }
  public byte? EbikeAssistMode { get; set; }
  public byte? EbikeAssistLevelPercent { get; set; }
  public uint? AirTimeRemaining { get; set; }
  public float? PressureSac { get; set; }
  public float? VolumeSac { get; set; }
  public float? Rmv { get; set; }
  public float? AscentRate { get; set; }
  public float? Po2 { get; set; }
  public float? CoreTemperature { get; set; }

  public List<DeveloperField> DeveloperFields { get; set; } 
  public static RecordRecord GetFromMessage(RecordMesg m)
  {
    var r = new RecordRecord();

    r.Timestamp = m.GetTimestamp().GetDateTime(); 
    
    r.AbsolutePressure = m.GetAbsolutePressure(); 
    r.AccumulatedPower = m.GetAccumulatedPower();
    r.ActivityType = m.GetActivityType()?.ToString();
    r.AirTimeRemaining = m.GetAirTimeRemaining();
    r.Altitude = m.GetAltitude();
    r.AscentRate = m.GetAscentRate();
    r.BallSpeed = m.GetBallSpeed();
    r.BatterySoc = m.GetBatterySoc();
    r.Cadence = m.GetCadence();
    r.Cadence256 = m.GetCadence256();
    r.Calories = m.GetCalories();
    r.CnsLoad = m.GetCnsLoad();
    r.CombinedPedalSmoothness = m.GetCombinedPedalSmoothness();
    r.CompressedAccumulatedPower = m.GetCompressedAccumulatedPower();

    if(m.GetNumCompressedSpeedDistance() > 0)
    {
      r.NumCompressedSpeedDistance = m.GetNumCompressedSpeedDistance();
      r.CompressedSpeedDistance = new List<(int index, byte value)>();
      for(int i = 0; i < r.NumCompressedSpeedDistance; i++)
      {
        r.CompressedSpeedDistance.Add((i, m.GetCompressedSpeedDistance(i).Value));
      }
    }
    r.CoreTemperature = m.GetCoreTemperature();
    r.CurrentStress = m.GetCurrentStress(); 
    r.CycleLength = m.GetCycleLength();
    r.CycleLength16 = m.GetCycleLength16();
    r.Cycles = m.GetCycles();
    r.DeviceIndex = m.GetDeviceIndex();
    r.Depth = m.GetDepth();
    r.Distance = m.GetDistance(); 
    r.EbikeAssistLevelPercent = m.GetEbikeAssistLevelPercent();
    r.EbikeAssistMode = m.GetEbikeAssistMode();
    r.EbikeTravelRange = m.GetEbikeTravelRange();
    r.EbikeBatteryLevel = m.GetEbikeBatteryLevel();
    r.EnhancedAltitude = m.GetEnhancedAltitude();
    r.EnhancedRespirationRate = m.GetEnhancedRespirationRate();
    r.EnhancedSpeed = m.GetEnhancedSpeed();
    r.Flow = m.GetFlow();
    r.FractionalCadence = m.GetFractionalCadence();
    r.GpsAccuracy = m.GetGpsAccuracy();
    r.Grade = m.GetGrade();
    r.Grit = m.GetGrit();
    r.HeartRate = m.GetHeartRate();
    r.LeftPco = m.GetLeftPco();
    r.LeftPedalSmoothness = m.GetLeftPedalSmoothness();
    if(m.GetNumLeftPowerPhase() > 0)
    {
      r.NumLeftPowerPhase = m.GetNumLeftPowerPhase();
      r.LeftPowerPhases = new List<(int index, float value)>();
      for(int i = 0; i < r.NumLeftPowerPhase; i++)
      {
        r.LeftPowerPhases.Add((i, m.GetLeftPowerPhase(i).Value));
      }
    }
    if(m.GetNumLeftPowerPhasePeak() > 0)
    {
      r.NumLeftPowerPhasePeak = m.GetNumLeftPowerPhasePeak();
      r.LeftPowerPhasePeak = new List<(int index, float value)>();
      for(int i = 0; i < r.NumLeftPowerPhasePeak; i++)
      {
        r.LeftPowerPhasePeak.Add((i, m.GetLeftPowerPhasePeak(i).Value));
      }
    }
    r.LeftRightBalance = m.GetLeftRightBalance();
    r.LeftTorqueEffectiveness = m.GetLeftTorqueEffectiveness();
    r.MotorPower = m.GetMotorPower();
    r.N2Load = m.GetN2Load();
    r.NdlTime = m.GetNdlTime();
    r.NextStopDepth = m.GetNextStopDepth();
    r.NextStopTime = m.GetNextStopTime();
    
    if(m.GetNumRightPowerPhase() > 0)
    {
      r.NumRightPowerPhase = m.GetNumRightPowerPhase();
      r.RightPowerPhase = new List<(int index, float value)>();
      for(int i = 0; i < r.NumRightPowerPhase; i++)
      {
        r.RightPowerPhase.Add((i, m.GetRightPowerPhase(i).Value));
      }
    }
    if(m.GetNumRightPowerPhasePeak() > 0)
    {
      r.NumRightPowerPhasePeak = m.GetNumRightPowerPhasePeak();
      r.RightPowerPhasePeak = new List<(int index, float value)>();
      for(int i = 0; i < r.NumRightPowerPhasePeak; i++)
      {
        r.RightPowerPhasePeak.Add((i, m.GetRightPowerPhasePeak(i).Value));
      }
    }
    if(m.GetNumSpeed1s() > 0)
    {
      r.NumSpeed1s = m.GetNumSpeed1s();
      r.Speed1s = new List<(int index, float value)>();
      for(int i = 0; i < r.NumSpeed1s; i++)
      {
        r.Speed1s.Add((i, m.GetSpeed1s(i).Value));
      }
    }
    r.Po2 = m.GetPo2();
    r.PressureSac = m.GetPressureSac();
    r.Rmv = m.GetRmv();
    r.Resistance = m.GetResistance();
    r.RightPco = m.GetRightPco();
    r.RightPedalSmoothness = m.GetRightPedalSmoothness();
    r.RightTorqueEffectiveness = m.GetRightTorqueEffectiveness();
    r.Speed = m.GetSpeed();
    r.StanceTime = m.GetStanceTime();
    r.StanceTimeBalance = m.GetStanceTimeBalance();
    r.StanceTimePercent = m.GetStanceTimePercent();
    r.StepLength = m.GetStepLength();
    r.StrokeType = m.GetStrokeType()?.ToString();
    r.Temperature = m.GetTemperature();
    r.Time128 = m.GetTime128();
    r.TimeFromCourse = m.GetTimeFromCourse();
    r.TimeToSurface = m.GetTimeToSurface();
    r.TotalCycles = m.GetTotalCycles();
    r.TotalHemoglobinConc = m.GetTotalHemoglobinConc();
    r.TotalHemoglobinConcMax = m.GetTotalHemoglobinConcMax();
    r.TotalHemoglobinConcMin = m.GetTotalHemoglobinConcMin();
    r.VerticalOscillation = m.GetVerticalOscillation();
    r.VerticalRatio = m.GetVerticalRatio();
    r.VerticalSpeed = m.GetVerticalSpeed();
    r.VolumeSac = m.GetVolumeSac();
    r.Zone = m.GetZone();

    r.AddDeveloperFields(m); 

    return r; 
  }
}