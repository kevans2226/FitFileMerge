using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class PowerZoneRecord : MessageRecord
{
    public ushort? MessageIndex { get; set; }
    public ushort? HighValue { get; set; }
    public string Name { get; set; }

    public static PowerZoneRecord GetFromMessage(PowerZoneMesg m)
    {
        var r = new PowerZoneRecord();

        r.MessageIndex = m.GetMessageIndex();
        r.HighValue = m.GetHighValue();
        r.Name = m.GetNameAsString();

        r.AddDeveloperFields(m);
        return r; 
    }
}