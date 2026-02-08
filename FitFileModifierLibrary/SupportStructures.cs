using System;
namespace FitFileModifierLibrary
{
	public enum LapType {
        Distance = 1,
        Time = 2
    }

    public struct LapDef
    {
        public double Length { get; set; }
        public LapType LapType { get; set;  }
    }
}

