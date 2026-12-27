using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class WorkoutRecord :MessageRecord
{ 
  public ushort? MessageIndex { get; set; }
  public string Sport { get; set; }
  public uint? Capabilities { get; set; }
  public ushort? NumValidSteps { get; set; }
  public string WktName { get; set; }
  public string SubSport { get; set; }
  public float? GetPoolLength { get; set; }
  private string GetPoolLengthUnit { get; set; }
  public string WktDescription { get; set; }

  public static WorkoutRecord GetFromMessage(WorkoutMesg m)
  {
    var r = new WorkoutRecord();
    r.MessageIndex = m.GetMessageIndex();
    r.Sport = m.GetSport()?.ToString();
    r.Capabilities = m.GetCapabilities();
    r.NumValidSteps = m.GetNumValidSteps();
    r.WktName = m.GetWktNameAsString();
    r.SubSport = m.GetSubSport()?.ToString();
    r.GetPoolLength = m.GetPoolLength();
    r.GetPoolLengthUnit = m.GetPoolLengthUnit()?.ToString();
    r.WktDescription = m.GetWktDescriptionAsString();

    r.AddDeveloperFields(m); 
    return r;
  }
}