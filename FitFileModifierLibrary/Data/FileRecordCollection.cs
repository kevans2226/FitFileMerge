using System.Collections;
using System.Text.Json;
using FitFileModifierLibrary.Data.Model;

namespace FitFileModifierLibrary.Data;

public class FileRecordCollection : ICollection<MessageRecord>
{
    public string FileName { get; set; }
    public DateTime StartTime { get; set; }
    public string Sport { get; set; }
    private List<MessageRecord> _records = new List<MessageRecord>();

    public List<MessageRecord> Records
    {
        get { return _records; }
        set { _records = value; }
    }

    public IEnumerator<MessageRecord> GetEnumerator()
    {
        return _records.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    public void Add(MessageRecord item)
    {
        _records.Add(item);
    }

    public void Clear()
    {
        _records.Clear();
    }

    public bool Contains(MessageRecord item)
    {
        return _records.Contains(item);
    }

    public void CopyTo(MessageRecord[] array, int arrayIndex)
    {
        _records.CopyTo(array, arrayIndex);
    }

    public bool Remove(MessageRecord item)
    {
        return _records.Remove(item);
    }

    public int Count => _records.Count;
    public bool IsReadOnly => false;

    public string GetJsonString()
    {
        var json = JsonSerializer.Serialize(this);
        return json;
    }
}