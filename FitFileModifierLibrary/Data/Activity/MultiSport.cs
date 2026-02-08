using Dynastream.Fit;
using DateTime = System.DateTime;

namespace FitFileModifierLibrary.Data.Activity;

public class MultiSport : Activity
{
    public ICollection<string> Sports { get; set; } = new List<string>();
    public float? TotalDistance { get; set; }
}