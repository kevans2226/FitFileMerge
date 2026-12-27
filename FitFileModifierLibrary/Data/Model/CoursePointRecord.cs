using Dynastream.Fit; 
namespace FitFileModifierLibrary.Data.Model;

public class CoursePointRecord : MessageRecord
{
  public ushort? MessageIndex { get; set; }
  public System.DateTime Timestamp { get; set; }
  public int? PositionLat { get; set; }
  public int? PositionLong { get; set; }
  public float? Distance { get; set; }
  public string Type { get; set; }
  public string Name { get; set; }
  public bool Favorite { get; set; }

  public static CoursePointRecord GetFromMessage(CoursePointMesg m)
  {
    var r = new CoursePointRecord();

    r.MessageIndex = m.GetMessageIndex();
    r.Timestamp = m.GetTimestamp().GetDateTime();
    r.PositionLat = m.GetPositionLat();
    r.PositionLong = m.GetPositionLong();
    r.Distance = m.GetDistance();
    r.Type = m.GetType()?.ToString();
    r.Name = m.GetNameAsString();
    byte? favorite = (byte?)m.GetFavorite();

    if (favorite != null)
    {
      r.Favorite = favorite.Value == 1; 
    }

    return r; 
  }
}