using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class ZonesTargetRecord : MessageRecord
{
    public byte? MaxHeartRate { get; set; }
    public byte? ThresholdHeartRate { get; set; }
    public ushort? FunctionalThresholdPower { get; set; }
    public string HrCalcType { get; set; }
    public string PwrCalcType { get; set; }

    public static ZonesTargetRecord GetFromMessage(ZonesTargetMesg m)
    {
        var r = new ZonesTargetRecord();

        r.MaxHeartRate = m.GetMaxHeartRate();
        r.ThresholdHeartRate = m.GetThresholdHeartRate();
        r.FunctionalThresholdPower = m.GetFunctionalThresholdPower();
        r.HrCalcType = m.GetHrCalcType()?.ToString(); 
        r.PwrCalcType = m.GetPwrCalcType()?.ToString();

        r.AddDeveloperFields(m); 
        
        return r;
    }
}