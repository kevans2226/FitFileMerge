using Dynastream.Fit;
using DateTime = System.DateTime;

namespace FitFileModifierLibrary.Data.Model;

public class LengthRecord : MessageRecord
{
    public System.DateTime Timestamp { get; set; }
    public ushort? MessageIndex { get; set; }
    public string Event { get; set; }
    public string EventType { get; set; }
    public DateTime StartTime { get; set; }
    public float? TotalElapsedTime { get; set; }
    public float? TotalTimerTime { get; set; }
    public ushort? TotalStrokes { get; set; }
    public float? AvgSpeed { get; set; }
    public string SwimStroke { get; set; }
    public byte? AvgSwimmingCadence { get; set;  }
    public byte? EventGroup { get; set; }
    public ushort? TotalCalories { get; set; }
    public string LengthType { get; set; }
    public ushort? PlayerScore { get; set; }
    public ushort? OpponentScore { get; set; }
    public int NumStrokeCount { get; set; }
    public List<(int index,  ushort? value)> StrokeCount { get; set; }
    public int NumZoneCount { get; set; }
    public List<(int index, ushort? value)> ZoneCount { get; set; }
    public float? EnhancedAvgRespirationRate { get; set; }
    public float? EnhancedMaxRespirationRate { get; set; }
    public byte? AvgRespirationRate { get; set; }
    public byte? MaxRespirationRate { get; set; }

    public static LengthRecord GetFromMessage(LengthMesg m)
    {
        var l = new LengthRecord();
        l.Timestamp = m.GetTimestamp().GetDateTime();
        l.AvgRespirationRate = m.GetAvgRespirationRate();
        l.AvgSpeed = m.GetAvgSpeed();
        l.AvgSwimmingCadence = m.GetAvgSwimmingCadence();
        l.EventType = m.GetEventType()?.ToString();
        l.EventGroup = m.GetEventGroup();
        l.EnhancedAvgRespirationRate = m.GetAvgRespirationRate();
        l.EnhancedMaxRespirationRate = m.GetMaxRespirationRate();
        l.Event = m.GetEvent()?.ToString(); 
        l.LengthType = m.GetLengthType()?.ToString();
        l.MaxRespirationRate = m.GetMaxRespirationRate();

        if (m.GetNumStrokeCount() > 0)
        {
            l.NumStrokeCount = m.GetNumStrokeCount();
            l.StrokeCount = new List<(int index, ushort? value)>();
            for (int i = 0; i < l.NumStrokeCount; i++)
            {
                ushort value = m.GetStrokeCount(i).Value;
                l.StrokeCount.Add(new (i, value));
            }
        }

        if (m.GetNumZoneCount() > 0)
        {
            l.NumZoneCount = m.GetNumZoneCount();
            l.ZoneCount = new List<(int index, ushort? value)>();
            for (int i = 0; i < l.NumZoneCount; i++)
            {
                ushort value = m.GetZoneCount(i).Value;
                l.ZoneCount.Add(new (i, value));
            }
        }
        
        l.MessageIndex = m.GetMessageIndex();
        l.OpponentScore = m.GetOpponentScore();
        l.PlayerScore = m.GetPlayerScore();
        l.StartTime = m.GetStartTime().GetDateTime();
        l.SwimStroke = m.GetSwimStroke()?.ToString();
        l.TotalTimerTime = m.GetTotalTimerTime(); 
        l.TotalElapsedTime = m.GetTotalElapsedTime();
        l.TotalStrokes = m.GetTotalStrokes();
        l.TotalCalories = m.GetTotalCalories();

        return l; 
    }
}