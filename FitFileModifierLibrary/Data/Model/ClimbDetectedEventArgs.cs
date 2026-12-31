using System;

namespace FitFileModifierLibrary.Data.Model;

public class ClimbDetectedEventArgs : EventArgs
{
    public float StartPositionMeters { get; init; }
    public float EndPositionMeters { get; init; }
    public double AverageGradePercent { get; init; }
    public double MaxGradePercent { get; init; }
    public float ElevationGainMeters { get; init; }
    public float LengthMeters { get; init; }
    public DateTime? StartTimestamp { get; init; }
    public DateTime? EndTimestamp { get; init; }
    public int? StartPositionLat { get; init; }
    public int? StartPositionLong { get; init; }
    public int? EndPositionLat { get; init; }
    public int? EndPositionLong { get; init; }
}
