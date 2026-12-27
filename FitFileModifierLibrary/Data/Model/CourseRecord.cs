using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class CourseRecord : MessageRecord
{
    public string Sport { get; set; }
    public string Name { get; set; }
    public uint? Capabilities { get; set; }
    public string SubSport { get; set; }

    public static CourseRecord GetFromMessage(CourseMesg m)
    {
        var r = new CourseRecord(); 
        
        r.Sport = m.GetSport()?.ToString();
        r.Name = m.GetNameAsString();
        r.Capabilities = m.GetCapabilities(); 
        r.SubSport = m.GetSubSport()?.ToString();

        r.AddDeveloperFields(m); 
        
        return r; 
    }
}