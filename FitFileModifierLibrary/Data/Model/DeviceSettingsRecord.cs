using Dynastream.Fit;
using DateTime = System.DateTime;

namespace FitFileModifierLibrary.Data.Model;

public class DeviceSettingsRecord : MessageRecord
{
  public byte? ActiveTimeZone { get; set; }
  public uint? UtcOffset { get; set; }
  public int NumTimeOffset { get; set; }
  public List<(int index, uint val)>TimeOffsets { get; set; }
  public int NumTimeMode { get; set; }
  public List<(int index, string val)> TimeModes { get; set; }
  public int NumTimeZoneOffset { get; set; }
  public List<(int index, float)> TimeZoneOffset { get; set; }
  public string BacklightMode { get; set; }
  public bool? ActivityTrackerEnabled { get; set; }
  public DateTime ClockTime { get; set; }
  public int NumPagesEnabled { get; set; }
  public List<(int index, ushort val)> PagesEnabled { get; set; }
  public bool? MoveAlertEnabled { get; set; }
  public string DateMode { get; set; }
  public string DisplayOrientation { get; set; }
  public string MountingSide { get; set; }
  public int NumDefaultPage { get; set; }
  public List<(int index, ushort val)> DefaultPage { get; set; }
  public ushort? AutosyncMinSteps { get; set; }
  public ushort? AutosyncMinTime { get; set; }
  public bool? LactateThresholdAutodetectEnabled { get; set; }
  public bool? BleAutoUploadEnabled { get; set; }
  public string AutoSyncFrequency { get; set; }
  public uint? AutoActivityDetect { get; set; }
  public byte? NumberOfScreens { get; set; }
  public string SmartNotificationDisplayOrientation { get; set; }
  public string TapInterface { get; set; }
  public string TapSensitivity { get; set; }

  public static DeviceSettingsRecord FromMessageRecord(DeviceSettingsMesg m)
  {
    var r = new DeviceSettingsRecord();

    r.ActiveTimeZone = m.GetActiveTimeZone();
    r.UtcOffset = m.GetUtcOffset();

    if (m.GetNumTimeOffset() > 0)
    {
      r.NumTimeOffset = m.GetNumTimeOffset();
      r.TimeOffsets = new List<(int index, uint val)>();
      for (int i = 0; i < r.NumTimeOffset; i++)
      {
        var v = m.GetTimeOffset(i).Value;
        r.TimeOffsets.Add((i, v));
      }
    }

    if (m.GetNumTimeMode() > 0)
    {
      r.NumTimeMode = m.GetNumTimeMode();
      r.TimeModes = new List<(int index, string val)>();
      for (int i = 0; i < r.NumTimeMode; i++)
      {
        var v = m.GetTimeMode(i)?.ToString();
        r.TimeModes.Add((i, v ?? string.Empty));
      }
    }

    if (m.GetNumTimeZoneOffset() > 0)
    {
      r.NumTimeZoneOffset = m.GetNumTimeZoneOffset();
      r.TimeZoneOffset = new List<(int index, float)>();
      for (int i = 0; i < r.NumTimeZoneOffset; i++)
      {
        var v = m.GetTimeZoneOffset(i).Value;
        r.TimeZoneOffset.Add((i, v));
      }
    }

    r.BacklightMode = m.GetBacklightMode()?.ToString();
    if(m.GetActivityTrackerEnabled() != null) { 
      var v = (byte?)m.GetActivityTrackerEnabled();
      r.ActivityTrackerEnabled = v == 0 ? false : v==1?true:null;
    }
    
    r.ClockTime = m.GetClockTime().GetDateTime();

    if (m.GetNumPagesEnabled() > 0)
    {
      r.NumPagesEnabled = m.GetNumPagesEnabled();
      r.PagesEnabled = new List<(int index, ushort val)>();
      for (int i = 0; i < r.NumPagesEnabled; i++)
      {
        var v = m.GetPagesEnabled(i).Value;
        r.PagesEnabled.Add((i, v));
      }
    }

    if(m.GetMoveAlertEnabled() != null) { 
      var v = (byte)m.GetMoveAlertEnabled() ; 
      r.MoveAlertEnabled = v == 0 ? false : v == 1 ? true : null;
    }
    r.DateMode = m.GetDateMode()?.ToString();
    r.DisplayOrientation = m.GetDisplayOrientation()?.ToString();
    r.MountingSide = m.GetMountingSide()?.ToString();

    if (m.GetNumDefaultPage() > 0)
    {
      r.NumDefaultPage = m.GetNumDefaultPage();
      r.DefaultPage = new List<(int index, ushort val)>();
      for (int i = 0; i < r.NumDefaultPage; i++)
      {
        var v = m.GetDefaultPage(i).Value;
        r.DefaultPage.Add((i, v));
      }
    }

    r.AutosyncMinSteps = m.GetAutosyncMinSteps();
    r.AutosyncMinTime = m.GetAutosyncMinTime();
    if(m.GetLactateThresholdAutodetectEnabled() != null) { 
      var v = (byte?)m.GetLactateThresholdAutodetectEnabled() ;
      r.LactateThresholdAutodetectEnabled = v == 0 ? false : v== 1?true :null; 
    }

    if(m.GetBleAutoUploadEnabled() != null) {  
      var v = (byte?)m.GetBleAutoUploadEnabled();
      r.BleAutoUploadEnabled = v == 0 ? false : v==1?true :null;
    }
    r.AutoSyncFrequency = m.GetAutoSyncFrequency()?.ToString();
    r.AutoActivityDetect = m.GetAutoActivityDetect();
    r.NumberOfScreens = m.GetNumberOfScreens();
    r.SmartNotificationDisplayOrientation = m.GetSmartNotificationDisplayOrientation()?.ToString();
    r.TapInterface = m.GetTapInterface()?.ToString();
    r.TapSensitivity = m.GetTapSensitivity()?.ToString();

    r.AddDeveloperFields(m);
    return r;
  }
}