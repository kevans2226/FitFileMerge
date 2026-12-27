using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class FileCreatorRecord : MessageRecord
{
    public ushort? SoftwareVersion { get; set; }
    public byte? HardwareVersion { get; set; }

    public static FileCreatorRecord GetFromMessage(FileCreatorMesg m)
    {
        var r = new FileCreatorRecord();

        r.SoftwareVersion = m.GetSoftwareVersion(); 
        r.HardwareVersion = m.GetHardwareVersion();

        return r; 
    }
}