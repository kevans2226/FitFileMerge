using Dynastream.Fit;
using DateTime = System.DateTime;
namespace FitFileModifierLibrary.Data.Activity;

public class Activity
{
    public DateTime LocalTime { get; set; }
    public DateTime StartTime { get; set; }
    public float? TotalTimerTime { get; set; }
    public Sport? Sport { get; set;  }
    public SubSport? SubSport { get; set; }
    public ushort? ManufactureId { get; set; }
    public float? TotalDistance { get; set; }
    public byte? AvgHeartRate { get; set; }
    public float? Calories { get; set; }
    public float? TotalAscent { get; set; }
    public float? AvgSpeed { get; set; }
    
    public int? PositionLat { get; set; }
    public int? PositionLon { get; set; } 
    public string SportName { get; set; }
}