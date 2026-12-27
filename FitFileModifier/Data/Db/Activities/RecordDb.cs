using Dynastream.Fit;
using FitFileModifierLibrary.Data;
using FitFileModifierLibrary.Data.Model;
using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace FitFileModifier.Data.Db.Activities;

public class RecordDb
{
    [BsonId] public ObjectId? Id { get; set; } 
    public string UserName { get; set; }
    public string FileName { get; set; }
    public double UtcCreateDate { get; set; }
 
    public float? TotalTimerTime { get; set; }
    public string Sports { get; set; }
    public float? TotalDistance { get; set; }
    public double? AverageHeartRate { get; set; }
    public double? AverageSpeed { get; set; }
    public double? AveragePower { get; set; }
    public List<MessageRecord> Messages { get; set; }
    public static RecordDb Create(FileRecordCollection db, string userName, ActivityMesg activity, List<SessionMesg> sessions, FileIdMesg f)
    {
        var x = new RecordDb();
        x.Messages = db.Records;
        x.UtcCreateDate = f.GetTimeCreated().GetDateTime().ToOADate();
        
        x.FileName = db.FileName;
        x.UserName = userName;
        x.Id = ObjectId.GenerateNewId();
        x.TotalTimerTime = activity.GetTotalTimerTime();
        x.Sports = sessions.Count > 1 ? "MultiSport" : sessions.First().GetSport().ToString();
        x.TotalDistance = sessions.Sum(x => x.GetTotalDistance());
        x.AverageHeartRate = sessions.Average(x => x.GetAvgHeartRate());
        x.AverageSpeed = sessions.Average(x => x.GetAvgSpeed());
        x.AveragePower = sessions.Average(x => x.GetAvgPower()); 
        return x; 
    }
    
}