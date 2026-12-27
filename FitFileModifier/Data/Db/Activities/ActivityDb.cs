using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;
using Dynastream.Fit;
using FitFileModifierLibrary;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;
using Activity = FitFileModifierLibrary.Data.Activity.Activity;
using DateTime = System.DateTime;

namespace FitFileModifier.Data.Db.Activities;

public class ActivityDb
{
    public string UserName { get; set; }
    public string FileName { get; set; }
    [BsonId] 
    public ObjectId Id { get; set; } 
    public DateTime LocalTime { get; set; }
    public DateTime StartTime { get; set; }
    public float? TotalTimerTime { get; set; }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public Sport? Sport { get; set;  }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public SubSport? SubSport { get; set; }
    public ushort? ManufactureId { get; set; }
    public float? TotalDistance { get; set; }
    public byte? AvgHeartRate { get; set; }
    public float? Calories { get; set; }
    public float? TotalAscent { get; set; }
    public float? AvgSpeed { get; set; }
    public DateTime InsertTime { get; set; } = DateTime.UtcNow;
    public string Name { get; set;  }
    public static ActivityDb Create(Activity activity, string name)
    {
        
        var activityDb = new ActivityDb()
        {
            LocalTime = activity.LocalTime,
            StartTime = activity.StartTime,
            TotalTimerTime = activity.TotalTimerTime,
            Sport = activity.Sport,
            SubSport = activity.SubSport,
            ManufactureId = activity.ManufactureId,
            TotalDistance = activity.TotalDistance,
            AvgHeartRate = activity.AvgHeartRate,
            Calories = activity.Calories,
            TotalAscent = activity.TotalAscent,
            AvgSpeed = activity.AvgSpeed,
            InsertTime = DateTime.UtcNow,
            Name = name
        };

        return activityDb; 
    }
    
    
}

