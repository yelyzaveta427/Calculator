namespace Assignment_1;

public class MyStack
{
    private const int Capaсity = 100;
    private string[] _array = new string[Capaсity];
    private int _pointer;

    public void Push(string element)
    {
        if (_pointer == _array.Length)
        {
            throw new Exception("Stack is full");
        }

        _array[_pointer] = element;
        _pointer++;
    }

    public bool IsEmpty()
    {
        return _pointer == 0;
    }
    
    public string? Pull()
    {
        if (IsEmpty())
        {
            return null;
        }

        _pointer--;
        var value = _array[_pointer];
        return value;
    }

    public string? Peek()
    {
        if (IsEmpty())
        {
            return null;
        }
        return _array[_pointer - 1];
    }

    
}