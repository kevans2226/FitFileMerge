using Dynastream.Fit;

namespace FitFileModifierLibrary.Data.Model;

public class DeviceInfoRecord : MessageRecord
{
  public System.DateTime Timestamp { get; set; }
  public byte? DeviceIndex { get; set; }
  public byte? DeviceType { get; set; }
  public byte? BleDeviceType { get; set; }
  public byte? AntplusDeviceType { get; set; }
  public byte? AntDeviceType { get; set; }
  public byte? LocalDeviceType { get; set; }
  public ushort? Manufacturer { get; set; }
  public uint? SerialNumber { get; set; }
  public ushort? Product { get; set; }
  public ushort? FaveroProduct { get; set; }
  public ushort? GarminProduct { get; set; }
  public float? SoftwareVersion { get; set; }
  public byte? HardwareVersion { get; set; }
  public uint? CumOperatingTime { get; set; }
  public float? BatteryVoltage { get; set; }
  public byte? BatteryStatus { get; set; }
  public string SensorPosition { get; set; }
  public string Descriptor { get; set; }
  public byte? AntTransmissionType { get; set; }
  public ushort? AntDeviceNumber { get; set; }
  public string AntNetwork { get; set; }
  public string SourceType { get; set; }
  public string ProductName { get; set; }
  public byte? BatteryLevel { get; set; }

  public static DeviceInfoRecord FromMessage(DeviceInfoMesg m)
  {
    if (m.GetTimestamp() == null) return null; 
    var r = new DeviceInfoRecord();

    r.Timestamp = m.GetTimestamp().GetDateTime();
    r.AntDeviceNumber = m.GetAntDeviceNumber();
    r.AntDeviceType = m.GetAntDeviceType();
    r.AntNetwork = m.GetAntNetwork()?.ToString();
    r.AntplusDeviceType = m.GetAntplusDeviceType();
    r.AntTransmissionType = m.GetAntTransmissionType();
    r.BatteryLevel = m.GetBatteryLevel(); 
    r.BatteryStatus = m.GetBatteryStatus();
    r.BatteryVoltage = m.GetBatteryVoltage();
    r.BleDeviceType = m.GetBleDeviceType();
    r.CumOperatingTime = m.GetCumOperatingTime(); 
    r.Descriptor = m.GetDescriptorAsString();
    r.DeviceIndex = m.GetDeviceIndex();
    r.DeviceType = m.GetDeviceType();
    r.FaveroProduct = m.GetFaveroProduct();
    r.GarminProduct = m.GetGarminProduct();
    r.HardwareVersion = m.GetHardwareVersion();
    r.LocalDeviceType = m.GetLocalDeviceType();
    r.Manufacturer = m.GetManufacturer();
    r.Product = m.GetProduct(); 
    r.ProductName = m.GetProductNameAsString();
    r.SerialNumber = m.GetSerialNumber();
    r.SensorPosition = m.GetSensorPosition()?.ToString();
    r.SoftwareVersion = m.GetSoftwareVersion();
    r.SourceType = m.GetSourceType()?.ToString();

    return r; 
  }
}