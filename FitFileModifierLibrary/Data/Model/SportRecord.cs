using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class SportRecord : MessageRecord
{
    public string Sport { get; set; }
    public string SubSport { get; set; }
    public string Name { get; set; }

    public static SportRecord GetFromMessage(SportMesg m)
    {
        var r = new SportRecord();

        r.Sport = m.GetSport()?.ToString();
        r.SubSport = m.GetSubSport()?.ToString();
        r.Name = m.GetNameAsString();

        return r;
    }
}