namespace Assignment_1;

public class MyQueue
{
    private const int Capaсity = 100;
    private string?[] _array = new string?[Capaсity];
    private int _head;
    private int _tail;
    private int _currentCount;

    public void Add(string? element)
    {
        if (_currentCount == _array.Length)
        {
            throw new Exception("Queue is full");
        }

        _array[_tail] = element;
        _tail = (_tail + 1) % _array.Length;
        _currentCount++;
    }
    public string? Remove()
    {
        if (IsEmpty())
        {
            return null;
        }

        string element = _array[_head];
        _head = (_head + 1) % _array.Length;
        _currentCount--;
        return element;
    }

    public bool IsEmpty()
    {
        return _currentCount == 0;
    }
    
}