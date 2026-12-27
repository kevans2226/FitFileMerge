using Dynastream.Fit; 
namespace FitFileModifierLibrary.Data.Model;

public class HrRecord : MessageRecord
{
  public System.DateTime Timestamp { get; set; }
  public float? FractionalTimestamp { get; set; }
  public float? Time256 { get; set; }
  public int NumFilteredBpm { get; set; }
  public List<(int index, byte value)> FilteredBpm { get; set; }
  public int NumEventTimestamp { get; set; }
  public List<(int index, float value)> EventTimestamp { get; set; }
  public int NumEventTimestamp12 { get; set; }
  public List<(int index, byte value)> EventTimestamp12 { get; set; }
  public static HrRecord GetFromMessage(HrMesg m)
  {
    var r = new HrRecord();
    r.Timestamp = m.GetTimestamp().GetDateTime();
    r.FractionalTimestamp = m.GetFractionalTimestamp();
    r.Time256 = m.GetTime256();
    if (m.GetNumFilteredBpm() > 0)
    {
      r.NumFilteredBpm = m.GetNumFilteredBpm(); 
      r.FilteredBpm = new List<(int index, byte value)>();
      for (int i = 0; i < r.NumFilteredBpm; i++)
      {
        byte value = m.GetFilteredBpm(i).Value;
        r.FilteredBpm.Add(new (i, value));
      }
    }

    if (m.GetNumEventTimestamp() > 0)
    {
      r.NumEventTimestamp = m.GetNumEventTimestamp();
      r.EventTimestamp = new List<(int index, float value)>();
      for (int i = 0; i < r.NumEventTimestamp; i++)
      {
        float value = m.GetEventTimestamp(i).Value;
        r.EventTimestamp.Add(new (i, value));
      }
    }

    if (m.GetNumEventTimestamp12() > 0)
    {
      r.NumEventTimestamp12 = m.GetNumEventTimestamp12();
      r.EventTimestamp12 = new List<(int index, byte value)>();
      for (int i = 0; i < r.NumEventTimestamp12; i++)
      {
        var value = m.GetEventTimestamp12(i).Value;
        r.EventTimestamp12.Add(new (i, value));
      }
    }

    return r; 
  }
}