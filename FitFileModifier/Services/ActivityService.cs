using FitFileModifier.Data.Db.Activities;
using FitFileModifierLibrary;
using MongoDB.Driver;
using FitFileModifierLibrary.Data.Activity;
using FitFileModifierLibrary.Data; 

namespace FitFileModifier.Services;

public class ActivityService
{
    private readonly IMongoCollection<ActivityDb> _activities; 
    private readonly IMongoCollection<RecordDb> _fileRecordCollections;
    public ActivityService(IConfiguration config)
    {
        var client = new MongoClient(config["MongoDb:ConnectionString"]);
        var database = client.GetDatabase(config["MongoDb:Database"]);
        
        _activities = database.GetCollection<ActivityDb>("Activity");
        _fileRecordCollections = database.GetCollection<RecordDb>("FileRecord");
    }

    public async Task<ActivityDb> AddActivity(ActivityDb activity, CancellationToken cancellationToken = default)
    {
        var check = await _activities.Find(a => a.FileName == activity.FileName).FirstOrDefaultAsync(cancellationToken);
        if (check == null)
        {
            await _activities.InsertOneAsync(activity, cancellationToken);
            return activity;
        }

        return check; 
    }

    public async Task<RecordDb> AddRecordCollection(FitDecoder f, string userName, CancellationToken token = default)
    {
        var check = await _fileRecordCollections.Find(r => r.FileName == f.DatabaseData.FileName && 
                                                                               r.UtcCreateDate == f.Messages.FileId.GetTimeCreated().GetDateTime().ToOADate()).FirstOrDefaultAsync(token);
        if (check == null)
        {
            var dbRecord = RecordDb.Create(f.DatabaseData, userName, f.Messages.Activity, f.Messages.Sessions,
                f.Messages.FileId);
            var i = new InsertOneOptions()
            {
                BypassDocumentValidation = false
            };

            await _fileRecordCollections.InsertOneAsync(dbRecord, i, token);
            return dbRecord;
        }

        return check; 
    }

    public async Task<List<ActivityDb>> GetActivities(string userName, CancellationToken cancellationToken = default)
    {
        var activities = await _activities.Find(activity => activity.UserName == userName).ToListAsync(cancellationToken);
        activities = activities.OrderByDescending(a => a.StartTime).ToList();
        
        return activities;
    }

    public async Task<ActivityDb> GetActivityById(string userName, string id, CancellationToken cancellationToken = default)
    {
        var activity = await _activities.Find(a => a.Id.ToString() == id && a.UserName == userName).FirstOrDefaultAsync(cancellationToken);
        
        return activity;
    }
}