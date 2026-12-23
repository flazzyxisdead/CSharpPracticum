using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// реализация стэка на массиве
/// </summary>
public class MyStack<T>
{
    private T[] _items = new T[4];
    private int _count = 0;

    /// <summary>Кол-вво элементов</summary>
    public int Count => _count;

    /// <summary>стэк пуст?:</summary>
    public bool IsEmpty => _count == 0;

    /// <summary>добавляет элемент на вышку стэка</summary>
    public void Push(T item)
    {
        if (_count == _items.Length)
        {
            T[] newArray = new T[_items.Length * 2];
            Array.Copy(_items, newArray, _items.Length);
            _items = newArray;
        }
        _items[_count] = item;
        _count++;
    }

    /// <summary>извлекает и возвращает верхний элемент</summary>
    public T Pop()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек пуст!");
        _count--;
        T item = _items[_count];
        _items[_count] = default!;
        return item;
    }

    /// <summary>бекает верхний элемент без удаления</summary>
    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Стек пуст!");
        return _items[_count - 1];
    }
}

/// <summary>
/// реализация очереди на массиве
/// </summary>
public class MyQueue<T>
{
    private T[] _items = new T[4];
    private int _count = 0;

    /// <summary>Кол-=во элементов</summary>
    public int Count => _count;

    /// <summary>очередь пуста?</summary>
    public bool IsEmpty => _count == 0;

    /// <summary>+ элемент в конец очереди</summary>
    public void Enqueue(T item)
    {
        if (_count == _items.Length)
        {
            T[] newArray = new T[_items.Length * 2];
            Array.Copy(_items, newArray, _items.Length);
            _items = newArray;
        }
        _items[_count] = item;
        _count++;
    }

    /// <summary>извлекает и возвращает первый элемент очереди</summary>
    public T Dequeue()
    {
        if (IsEmpty) throw new InvalidOperationException("Очередь пуста!");
        T first = _items[0];
        for (int i = 0; i < _count - 1; i++)
        {
            _items[i] = _items[i + 1];
        }
        _count--;
        _items[_count] = default!;
        return first;
    }

    /// <summary>возвращает первый элемент без удаления</summary>
    public T Peek()
    {
        if (IsEmpty) throw new InvalidOperationException("Очередь пуста!");
        return _items[0];
    }
}

/// <summary>
/// 19 заданка - свой стек и очередь на массиве
/// </summary>
public class Task19_CustomStackQueue : ITask
{
    public string Title => "свой стек/очередь на массиве";

    public string Description => "реализовать MyStack<T> и MyQueue<T> на массиве с расширением и проверкой пустоты";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "стек: Push, Pop, Peek, Count, IsEmpty",
        "очередь: Enqueue, Dequeue, Peek, Count, IsEmpty",
        "при переполнении — удваивать массив, при пустоте — бросать InvalidOperationException"
    };

    /// <summary>подсказка</summary>
    public string Hint => "лбобщённые классы MyStack<T>, MyQueue<T>, Array.Copy";

    /// <summary>запуск</summary>
    public void Run()
    {
        Console.WriteLine("--- проверка MyStack<int> ---");
        MyStack<int> stack = new MyStack<int>();
        for (int i = 1; i <= 5; i++) stack.Push(i * 10);
        Console.WriteLine($"count: {stack.Count}, peek: {stack.Peek()}");
        while (!stack.IsEmpty) Console.Write(stack.Pop() + " ");
        Console.WriteLine();

        try { stack.Pop(); }
        catch (InvalidOperationException ex) { Console.WriteLine($"поймано исключение: {ex.Message}"); }

        Console.WriteLine("\n--- проверка MyQueue<string> ---");
        MyQueue<string> queue = new MyQueue<string>();
        queue.Enqueue("первый");
        queue.Enqueue("второй");
        queue.Enqueue("третий");
        queue.Enqueue("четвёртый");
        queue.Enqueue("пятый");
        Console.WriteLine($"count: {queue.Count}, peek: {queue.Peek()}");
        while (!queue.IsEmpty) Console.Write(queue.Dequeue() + " ");
        Console.WriteLine();

        try { queue.Dequeue(); }
        catch (InvalidOperationException ex) { Console.WriteLine($"поймано исключение: {ex.Message}"); }
    }
}
