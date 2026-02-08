using FitFileModifier.Data.Db.Activities;
using MongoDB.Driver;
using FitFileModifierLibrary.Data.Activity;

namespace FitFileModifier.Services;

public class ActivityService
{
    private readonly IMongoCollection<ActivityDb> _activities; 
    
    public ActivityService(IConfiguration config)
    {
        var client = new MongoClient(config["MongoDb:ConnectionString"]);
        var database = client.GetDatabase(config["MongoDb:Database"]);
        
        _activities = database.GetCollection<ActivityDb>("Activity");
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