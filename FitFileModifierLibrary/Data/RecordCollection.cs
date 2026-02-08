using Dynastream.Fit;

namespace FitFileModifierLibrary.Data
{
    internal class RecordCollection
    {
        private List<ExtendedRecordMesg> _records;
        private List<float> _altitude;

        private decimal _totalAscent = 0;
        private decimal _totalDescent = 0;
        private decimal _distance = 0;

        public decimal TotalAscent { get { return _totalAscent; } }
        public decimal TotalDescent { get { return _totalDescent; } }
        public decimal Distance { get { return _distance; } }

        public RecordCollection(List<ExtendedRecordMesg> records)
        {
            _records = records.OrderBy(o => (uint)o.GetFieldValue("Timestamp")).ToList();
            _altitude = _records.Select(o => o.GetAltitude() ?? 0).Where(o => o > 0).ToList();

            for (var a = 1; a < _altitude.Count; a++)
            {
                var dif = (decimal)_altitude[a] - (decimal)_altitude[a - 1];

                if (dif > 0) _totalAscent += dif;
                else if (dif < 0) _totalDescent += Math.Abs(dif);
            }

            _distance = GetDistance();

        }


        private decimal GetDistance()
        {
            var first = _records.FirstOrDefault(o => o.GetFieldValue("Distance") != null);
            var last = _records.LastOrDefault(o => o.GetFieldValue("Distance") != null);

            if (first != null && last != null)
            {
                var firstDistance = decimal.Parse(first.GetFieldValue("Distance")?.ToString());
                var lastDistance = decimal.Parse(last.GetFieldValue("Distance").ToString());

                return lastDistance - firstDistance;
            }

            return 0;
        }
    }
}