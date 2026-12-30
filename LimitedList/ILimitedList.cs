namespace LimitedList;

public interface ILimitedList<T>
{
    int Count { get; }
    bool IsFull { get; }

    IEnumerator<T> GetEnumerator();

    bool Add(T item);

}