using Dynastream.Fit;
using DateTime = System.DateTime;

namespace FitFileModifierLibrary.Data.Model;

public class ClimbProRecord : MessageRecord
{
  public DateTime Timestamp { get; set; }
  public int? PositionLat { get; set; }
  public int? PositionLong { get; set; }
  public string ClimbProEvent { get; set; }
  public ushort? ClimbNumber { get; set; }
  public byte? ClimbCategory { get; set; }
  public float? CurrentDist { get; set; }

  public static ClimbProRecord GetFromMessage(ClimbProMesg m)
  {
    var r = new ClimbProRecord();
    r.Timestamp = m.GetTimestamp().GetDateTime();
    r.PositionLat = m.GetPositionLat();
    r.PositionLong = m.GetPositionLong();
    r.ClimbProEvent = m.GetClimbProEvent()?.ToString();
    r.ClimbNumber = m.GetClimbNumber(); 
    r.ClimbCategory = m.GetClimbCategory(); 
    r.CurrentDist = m.GetCurrentDist();

    r.AddDeveloperFields(m);
    
    return r; 
  }
}