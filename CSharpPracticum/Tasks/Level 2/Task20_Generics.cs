using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public class Task20_Generics : ITask
{
    public string Title => "обобщения: Swap<T>, Max<T> с IComparable<T>";

    public string Description => "написать обобщённые методы Swap<T> и Max<T> и показать работу на 3 типах";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "swap<T>(ref T a, ref T b) — без ограничений",
        "max<T>(T a, T b) where T : IComparable<T> — возвращает большее",
        "продемонстрировать на int, string, double"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "ref параметры, ограничение where T : IComparable<T>, CompareTo";

    /// <summary>зхапуск</summary>
    public void Run()
    {
        int i1 = 5, i2 = 12;
        Console.WriteLine($"int:    до swap ({i1}, {i2}), max = {Max(i1, i2)}");
        Swap(ref i1, ref i2);
        Console.WriteLine($"        после swap ({i1}, {i2})");

        double d1 = 3.14, d2 = 2.71;
        Console.WriteLine($"double: до swap ({d1}, {d2}), max = {Max(d1, d2)}");
        Swap(ref d1, ref d2);
        Console.WriteLine($"        после swap ({d1}, {d2})");

        string s1 = "яблоко", s2 = "банан";
        Console.WriteLine($"string: до swap ({s1}, {s2}), max = {Max(s1, s2)}");
        Swap(ref s1, ref s2);
        Console.WriteLine($"        после swap ({s1}, {s2})");
    }

    private void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }

    private T Max<T>(T a, T b) where T : IComparable<T>
    {
        if (a.CompareTo(b) > 0)
        {
            return a;
        }
        return b;
    }
}
