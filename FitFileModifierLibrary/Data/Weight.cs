using System;
using System.Collections;

namespace FitFileModifierLibrary.Data
{
	public class WeightObject
	{
		public int Age { get; set; }
		public decimal Weight { get; set; }
		public decimal BodyFat { get; set; }
		public decimal BodyWater { get; set; }
		public decimal Muscle { get; set; }
		public string TimeZone { get; set; } = ""; 
		public int TimeStamp { get; set; }
	}

    public class WeightCollection : ICollection<WeightObject>
    {
        private List<WeightObject> weightList = new List<WeightObject>();

        public WeightCollection()
        {
            weightList = new List<WeightObject>(); 
        }

        public int Count => weightList.Count; 

        public bool IsReadOnly => false;

        public void Add(WeightObject item)
        {
            weightList.Add(item); 
        }

        public void Clear()
        {
            weightList.Clear(); 
        }

        public bool Contains(WeightObject item)
        {
            return weightList.Contains(item); 
        }

        public void CopyTo(WeightObject[] array, int arrayIndex)
        {
            weightList.CopyTo(array, arrayIndex); 
        }

        public IEnumerator<WeightObject> GetEnumerator()
        {
            return weightList.GetEnumerator();
        }

        public bool Remove(WeightObject item)
        {
            return weightList.Remove(item);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
           return weightList.GetEnumerator();
        }
    }
}

