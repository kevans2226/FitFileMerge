using Dynastream.Fit;
using FitFileModifierLibrary.Data.Activity;
using Activity = FitFileModifierLibrary.Data.Activity.Activity;
using DateTime = System.DateTime; 
namespace MoveActivity.Data.Model;


public class Record : Activity
{
    public string FileName { get; set; }

    public static Record Create(Activity activity)
    {
        var rec = new Record();
        rec.LocalTime = activity.LocalTime; 
        rec.StartTime = activity.StartTime;
        rec.TotalTimerTime = activity.TotalTimerTime;
        rec.Sport = activity.Sport; 
        rec.SubSport = activity.SubSport;
        rec.ManufactureId = activity.ManufactureId;
        rec.TotalAscent = activity.TotalAscent;
        rec.TotalDistance = activity.TotalDistance;
        rec.AvgHeartRate = activity.AvgHeartRate;
        rec.Calories = activity.Calories;
        rec.AvgSpeed = activity.AvgSpeed;
        rec.PositionLat = activity.PositionLat;
        rec.PositionLon = activity.PositionLon;
        rec.SportName = activity.SportName;

        return rec; 
    }
}