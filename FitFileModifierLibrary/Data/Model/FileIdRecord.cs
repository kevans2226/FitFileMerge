using Dynastream.Fit;
using DateTime = System.DateTime;

namespace FitFileModifierLibrary.Data.Model;

public class FileIdRecord : MessageRecord 
{
  public byte? Type { get; set; }
  public ushort? Manufacturer { get; set; }
  public string Product { get; set; }
  public ushort? FaveroProduct { get; set; }
  public ushort? GarminProduct { get; set; }
  public uint? SerialNumber { get; set; }
  public DateTime TimeCreated { get; set; }
  public ushort? Number { get; set; }

  public static FileIdRecord FromMessage(FileIdMesg f)
  {
    var fr = new FileIdRecord();
    
    fr.Type = (byte)f.GetType();
    fr.Manufacturer = f.GetManufacturer();
    fr.Product = f.GetProductNameAsString();
    fr.FaveroProduct = f.GetFaveroProduct();
    fr.GarminProduct = f.GetGarminProduct();
    fr.SerialNumber = f.GetSerialNumber();
    fr.TimeCreated = f.GetTimeCreated().GetDateTime();
    fr.Number = f.GetNumber();

    fr.AddDeveloperFields(f);
    
    return fr; 
  }
}