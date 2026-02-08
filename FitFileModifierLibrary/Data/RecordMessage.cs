using Dynastream.Fit;

namespace FitFileModifierLibrary.Data
{
    internal class RecordMesgDetail
    {
        private RecordMesg Record;

        public RecordMesgDetail(RecordMesg r) { Record = r; }

        public long TimeStampLong { get { return (long)Record.GetFieldValue("Timestamp"); } }
    }
}