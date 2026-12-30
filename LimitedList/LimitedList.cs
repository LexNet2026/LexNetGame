using System.Collections;

namespace LimitedList;

public class LimitedList<T> : IEnumerable<T>, ILimitedList<T>
{
    private readonly List<T> _list;
    private readonly int _capacity;

    public int Count => _list.Count;
    public bool IsFull => _capacity <= Count;

    public LimitedList(int capacity)
    {
        _capacity = Math.Max(capacity, 3);
        _list = new List<T>(_capacity);
    }

    public bool Add(T item)
    {
        if (IsFull) return false;
        _list.Add(item); return true;
    }

    public IEnumerator<T> GetEnumerator()
    {
        foreach (T item in _list)
        {
            //..
            //..
            //..
            yield return item;
        }
    }

    IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

}
