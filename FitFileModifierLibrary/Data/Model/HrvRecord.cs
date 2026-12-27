using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class HrvRecord : MessageRecord
{
    public int NumTime { get; set; }

    public List<(int index, float value)> Time { get; set; }

    public static HrvRecord GetFromMessage(HrvMesg m)
    {
        var r = new HrvRecord();

        if (m.GetNumTime() > 0)
        {
            r.NumTime = m.GetNumTime();
            r.Time = new List<(int index, float value)>();
            for (int i = 0; i < r.NumTime; i++)
            {
                float value = m.GetTime(i).Value; 
                r.Time.Add((i, value));
            }
        }

        return r;
    }
}