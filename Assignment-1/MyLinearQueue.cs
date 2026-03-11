namespace Assignment_1;
//Alternative to MyQueue
public class MyLinearQueue
{
    private const int Capacity = 100;
    private string[] _array = new string[Capacity];
    private int _count = 0; 

    public void Add(string element)
    {
        _array[_count] = element;
        _count++;
        if (_count == Capacity)
        {
            var extendedArray = new string[_array.Length * 2];
            for (var i = 0; i < _array.Length; i++)
            {
                extendedArray[i] = _array[i];
            }

            _array = extendedArray;
        }
        
    }

    public string? Remove()
    {
        if (_count == 0) return null;
        string firstElement = _array[0];
        for (int i = 0; i < _count - 1; i++)
        {
            _array[i] = _array[i + 1];
        }

        _count--;
        return firstElement;
    }

    public bool IsEmpty() => _count == 0;
}