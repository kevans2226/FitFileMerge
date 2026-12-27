using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class WorkoutStepRecord : MessageRecord
{
  public ushort? MessageIndex { get; set; }
  public string WktStepName { get; set; }
  public string DurationType { get; set; }
  public uint? DurationValue { get; set; }
  public float? DurationTime { get; set; }
  public float? DurationDistance { get; set; }
  public uint? DurationHr { get; set; }
  public uint? DurationCalories { get; set; }
  public uint? DurationStep { get; set; }
  public uint? DurationPower { get; set; }
  public uint? DurationReps { get; set; }
  public string TargetType { get; set; }
  public uint? TargetValue { get; set; }
  public uint? TargetSpeedZone { get; set; }
  public uint? TargetHrZone { get; set; }
  public uint? TargetCadenceZone { get; set; }
  public uint? TargetPowerZone { get; set; }
  public uint? RepeatSteps { get; set; }
  public float? RepeatTime { get; set; }
  public float? RepeatDistance { get; set; }
  public uint? RepeatCalories { get; set; }
  public uint? RepeatHr { get; set; }
  public uint? RepeatPower { get; set; }
  public string TargetStrokeType { get; set; }
  public uint? CustomTargetValueLow { get; set; }
  public float? CustomTargetSpeedLow { get; set; }
  public uint? CustomTargetHeartRateLow { get; set; }
  public uint? CustomTargetCadenceLow { get; set; }
  public uint? CustomTargetPowerLow { get; set; }
  public uint? CustomTargetValueHigh { get; set; }
  public float? CustomTargetSpeedHigh { get; set; }
  public uint? CustomTargetHeartRateHigh { get; set; }
  public uint? CustomTargetCadenceHigh { get; set; }
  public uint? CustomTargetPowerHigh { get; set; }
  public string Intensity { get; set; }
  public string Notes { get; set; }
  public string Equipment { get; set; }
  public ushort? ExerciseCategory { get; set; }
  public ushort? ExerciseName { get; set; }
  public float? ExerciseWeight { get; set; }
  public ushort? WeightDisplayUnit { get; set; }
  public string SecondaryTargetType { get; set; }
  public uint? SecondaryTargetValue { get; set; }
  public uint? SecondaryTargetSpeedZone { get; set; }
  public uint? SecondaryTargetHrZone { get; set; }
  public uint? SecondaryTargetCadenceZone { get; set; }
  public uint? SecondaryTargetPowerZone { get; set; }
  public string SecondaryTargetStrokeType { get; set; }
  public uint? SecondaryCustomTargetValueLow { get; set; }
  public float? SecondaryCustomTargetSpeedLow { get; set; }
  public uint? SecondaryCustomTargetHeartRateLow { get; set; }
  public uint? SecondaryCustomTargetCadenceLow { get; set; }
  public uint? SecondaryCustomTargetPowerLow { get; set; }
  public uint? SecondaryCustomTargetValueHigh { get; set; }
  public float? SecondaryCustomTargetSpeedHigh { get; set; }
  public uint? SecondaryCustomTargetHeartRateHigh { get; set; }
  public uint? SecondaryCustomTargetCadenceHigh { get; set; }
  public uint? SecondaryCustomTargetPowerHigh { get; set; }

  public static WorkoutStepRecord GetFromMessage(WorkoutStepMesg m)
  {
    var r = new WorkoutStepRecord();

    r.MessageIndex = m.GetMessageIndex();
    r.WktStepName = m.GetWktStepNameAsString();
    r.DurationType = m.GetDurationType()?.ToString();
    r.DurationValue = m.GetDurationValue();
    r.DurationTime = m.GetDurationTime();
    r.DurationDistance = m.GetDurationDistance();
    r.DurationHr = m.GetDurationHr();
    r.DurationCalories = m.GetDurationCalories();
    r.DurationStep = m.GetDurationStep();
    r.DurationPower = m.GetDurationPower();
    r.DurationReps = m.GetDurationReps();
    r.TargetType = m.GetTargetType()?.ToString();
    r.TargetValue = m.GetTargetValue();
    r.TargetSpeedZone = m.GetTargetSpeedZone();
    r.TargetHrZone = m.GetTargetHrZone();
    r.TargetCadenceZone = m.GetTargetCadenceZone();
    r.TargetPowerZone = m.GetTargetPowerZone();
    r.RepeatSteps = m.GetRepeatSteps();
    r.RepeatTime = m.GetRepeatTime();
    r.RepeatDistance = m.GetRepeatDistance();
    r.RepeatCalories = m.GetRepeatCalories();
    r.RepeatHr = m.GetRepeatHr();
    r.RepeatPower = m.GetRepeatPower();
    r.TargetStrokeType = m.GetTargetStrokeType()?.ToString();
    r.CustomTargetValueLow = m.GetCustomTargetValueLow();
    r.CustomTargetSpeedLow = m.GetCustomTargetSpeedLow();
    r.CustomTargetHeartRateLow = m.GetCustomTargetHeartRateLow();
    r.CustomTargetCadenceLow = m.GetCustomTargetCadenceLow();
    r.CustomTargetPowerLow = m.GetCustomTargetPowerLow();
    r.CustomTargetValueHigh = m.GetCustomTargetValueHigh();
    r.CustomTargetSpeedHigh = m.GetCustomTargetSpeedHigh();
    r.CustomTargetHeartRateHigh = m.GetCustomTargetHeartRateHigh();
    r.CustomTargetCadenceHigh = m.GetCustomTargetCadenceHigh();
    r.CustomTargetPowerHigh = m.GetCustomTargetPowerHigh();
    r.Intensity = m.GetIntensity()?.ToString();
    r.Notes = m.GetNotesAsString();
    r.Equipment = m.GetEquipment()?.ToString();
    r.ExerciseCategory = m.GetExerciseCategory();
    r.ExerciseName = m.GetExerciseName();
    r.ExerciseWeight = m.GetExerciseWeight();
    r.WeightDisplayUnit = m.GetWeightDisplayUnit();
    r.SecondaryTargetType = m.GetSecondaryTargetType()?.ToString();
    r.SecondaryTargetValue = m.GetSecondaryTargetValue();
    r.SecondaryTargetSpeedZone = m.GetSecondaryTargetSpeedZone();
    r.SecondaryTargetHrZone = m.GetSecondaryTargetHrZone();
    r.SecondaryTargetCadenceZone = m.GetSecondaryTargetCadenceZone();
    r.SecondaryTargetPowerZone = m.GetSecondaryTargetPowerZone();
    r.SecondaryTargetStrokeType = m.GetSecondaryTargetStrokeType()?.ToString();
    r.SecondaryCustomTargetValueLow = m.GetSecondaryCustomTargetValueLow();
    r.SecondaryCustomTargetSpeedLow = m.GetSecondaryCustomTargetSpeedLow();
    r.SecondaryCustomTargetHeartRateLow = m.GetSecondaryCustomTargetHeartRateLow();
    r.SecondaryCustomTargetCadenceLow = m.GetSecondaryCustomTargetCadenceLow();
    r.SecondaryCustomTargetPowerLow = m.GetSecondaryCustomTargetPowerLow();
    r.SecondaryCustomTargetValueHigh = m.GetSecondaryCustomTargetValueHigh();
    r.SecondaryCustomTargetSpeedHigh = m.GetSecondaryCustomTargetSpeedHigh();
    r.SecondaryCustomTargetHeartRateHigh = m.GetSecondaryCustomTargetHeartRateHigh();
    r.SecondaryCustomTargetCadenceHigh = m.GetSecondaryCustomTargetCadenceHigh();
    r.SecondaryCustomTargetPowerHigh = m.GetSecondaryCustomTargetPowerHigh();

    r.AddDeveloperFields(m);
    return r;
  }
}