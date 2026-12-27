using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class SoftwareRecord :MessageRecord
{
    public ushort? MessageIndex { get; set; }
    public float? Version { get; set; }
    public string PartNumber { get; set; }

    public static SoftwareRecord GetFromMessage(SoftwareMesg m)
    {
        var r = new SoftwareRecord();
        r.MessageIndex = m.GetMessageIndex();
        r.Version = m.GetVersion();
        r.PartNumber = m.GetPartNumberAsString();

        r.AddDeveloperFields(m); 
        
        return r; 
    }
}