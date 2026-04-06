namespace Task2;

public class Stack<T>
{
    private List<T> _list = new List<T>();

    public void Push(T item)
    {
        _list.Add(item);
    }

    public T? Pop()
    {
        if (_list.Count == 0)
        {
            Console.WriteLine("Owibka-Spisok pustoy!");
            return default (T);
        }

        else
        {
            T lastElement = _list[_list.Count - 1];
            _list.RemoveAt(_list.Count - 1);
            return lastElement;
        }
    }

    public T? Peek()
    {
        if (_list.Count == 0)
        {
            Console.WriteLine("Owibka-Spisok pustoy!");
            return default (T);
        }

        T lastElement = _list[_list.Count - 1];
        return lastElement;
    }
}
