using Dynastream.Fit;
using DateTime = System.DateTime;

namespace FitFileModifierLibrary.Data.Model;

public class GyroscopeDataRecord : MessageRecord
{
  public System.DateTime Timestamp { get; set;  }
  public ushort? TimestampMs { get; set; }
  public int NumSampleTimeOffset { get; set; }
  public List<(int index, ushort value)> SampleTimeOffsets { get; set; }
  public int NumGyroX { get; set; }
  public List<(int index, ushort value)> GyroXs { get; set; }
  public int NumGyroY { get; set; }
  public List<(int index, ushort value)> GyroYs { get; set; }
  public int NumGyroZ { get; set; }
  public List<(int index, ushort value)> GyroZs { get; set; }
  public int NumCalibratedGyroX { get; set; }
  public List<(int index, float value)> CalibratedGyroX { get; set; }
  public int NumCalibratedGyroY { get; set; }
  public List<(int index, float value)> CalibratedGyroY { get; set; }
  public int NumCalibratedGyroZ { get; set; }
  public List<(int index, float value)> CalibratedGyroZ { get; set; }

  public static GyroscopeDataRecord GetFromMessage(GyroscopeDataMesg m)
  {
    var r = new GyroscopeDataRecord();
    r.Timestamp = m.GetTimestamp().GetDateTime();
    r.TimestampMs = m.GetTimestampMs();

    if (m.GetNumSampleTimeOffset() > 0)
    {
      r.NumSampleTimeOffset = m.GetNumSampleTimeOffset();
      r.SampleTimeOffsets = new List<(int index, ushort value)>();
      for (int i = 0; i < r.NumSampleTimeOffset; i++)
      {
        var v = m.GetSampleTimeOffset(i).Value;
        r.SampleTimeOffsets.Add((i, v));
      }
    }

    if (m.GetNumGyroX() > 0)
    {
      r.NumGyroX = m.GetNumGyroX();
      r.GyroXs = new List<(int index, ushort value)>();
      for (int i = 0; i < r.NumGyroX; i++)
      {
        var v = m.GetGyroX(i).Value;
        r.GyroXs.Add((i, v));
      }
    }

    if (m.GetNumGyroY() > 0)
    {
      r.NumGyroY = m.GetNumGyroY();
      r.GyroYs = new List<(int index, ushort value)>();
      for (int i = 0; i < r.NumGyroY; i++)
      {
        var v = m.GetGyroY(i).Value;
        r.GyroYs.Add((i, v));
      }
    }

    if (m.GetNumGyroZ() > 0)
    {
      r.NumGyroZ = m.GetNumGyroZ();
      r.GyroZs = new List<(int index, ushort value)>();
      for (int i = 0; i < r.NumGyroZ; i++)
      {
        var v = m.GetGyroZ(i).Value;
        r.GyroZs.Add((i, v));
      }
    }

    if (m.GetNumCalibratedGyroX() > 0)
    {
      r.NumCalibratedGyroX = m.GetNumCalibratedGyroX();
      r.CalibratedGyroX = new List<(int index, float value)>();
      for (int i = 0; i < r.NumCalibratedGyroX; i++)
      {
        var v = m.GetCalibratedGyroX(i).Value;
        r.CalibratedGyroX.Add((i, v));
      }
    }

    if (m.GetNumCalibratedGyroY() > 0)
    {
      r.NumCalibratedGyroY = m.GetNumCalibratedGyroY();
      r.CalibratedGyroY = new List<(int index, float value)>();
      for (int i = 0; i < r.NumCalibratedGyroY; i++)
      {
        var v = m.GetCalibratedGyroY(i).Value;
        r.CalibratedGyroY.Add((i, v));
      }
    }

    if (m.GetNumCalibratedGyroZ() > 0)
    {
      r.NumCalibratedGyroZ = m.GetNumCalibratedGyroZ();
      r.CalibratedGyroZ = new List<(int index, float value)>();
      for (int i = 0; i < r.NumCalibratedGyroZ; i++)
      {
        var v = m.GetCalibratedGyroZ(i).Value;
        r.CalibratedGyroZ.Add((i, v));
      }
    }

    r.AddDeveloperFields(m);
    return r;
  }
}