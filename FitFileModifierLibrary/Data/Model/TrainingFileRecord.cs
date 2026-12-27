using Dynastream.Fit;
using DateTime = System.DateTime;

namespace FitFileModifierLibrary.Data.Model;

public class TrainingFileRecord : MessageRecord
{
  public System.DateTime Timestamp { get; set; }
  public string Type { get; set; }
  public ushort? Manufacturer { get; set; }
  public ushort? Product { get; set; }
  public ushort? FaveroProduct { get; set; }
  public ushort? GarminProduct { get; set; }
  public uint? SerialNumber { get; set; }
  public DateTime? TimeCreated { get; set; }

  public static TrainingFileRecord GetFromMessage(TrainingFileMesg m)
  {
    var r = new TrainingFileRecord();

    r.Timestamp = m.GetTimestamp().GetDateTime();
    r.Type = m.GetType()?.ToString();
    r.Manufacturer = m.GetManufacturer();
    r.Product = m.GetProduct();
    r.FaveroProduct = m.GetFaveroProduct();
    r.GarminProduct = m.GetGarminProduct(); 
    r.SerialNumber = m.GetSerialNumber();
    r.TimeCreated = m.GetTimeCreated()?.GetDateTime();

    r.AddDeveloperFields(m); 
    
    return r; 
  }
}