using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class ActivityRecord : MessageRecord
{
  public System.DateTime Timestamp { get; set; }
  public float? TotalTimerTime { get; set; }
  
  public ushort? NumSessions { get; set; }
  
  public byte? ActivityTypeId { get; set; }
  public string ActivityTypeName { get; set; }
  
  public byte? EventId { get; set; }
  public string EventName { get; set; }
  
  public byte? EventTypeId { get; set; }
  public string EventTypeName { get; set; }

  public uint? LocalTimestamp { get; set; }
  
  public byte? EventGroup { get; set; }

  public static ActivityRecord FromMessage(ActivityMesg a)
  {
    var activity = new ActivityRecord();
    activity.Timestamp = a.GetTimestamp().GetDateTime(); 
    activity.TotalTimerTime = a.GetTotalTimerTime();
    activity.NumSessions = a.GetNumSessions();
    if (a.GetType() != null)
    {
      activity.ActivityTypeId = (byte)a?.GetType();
      activity.ActivityTypeName = a.GetType()?.ToString();
    }

    if (a.GetEvent() != null)
    {
      activity.EventId = (byte)a.GetEvent();
      activity.EventName = a?.GetEvent().ToString();
    }
    if(a.GetEventType() != null) activity.EventTypeId = (byte)a.GetEventType();
    if(a.GetEventType() != null) activity.EventTypeName = a?.GetEventType()?.ToString();
    activity.LocalTimestamp = a.GetLocalTimestamp();
    if(a.GetEventGroup() != null) activity.EventGroup = (byte)a?.GetEventGroup();
    
    activity.AddDeveloperFields(a);
    
    return activity;
  }
}