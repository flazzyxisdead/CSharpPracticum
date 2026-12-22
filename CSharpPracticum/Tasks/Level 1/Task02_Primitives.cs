using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task02_Primitives : ITask
{
    public string Title => "переменные примитивных типов";

    public string Description => "объявить переменные всех основных типов и вывести их значения и имена типов";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "объявить минимум: int, long, double, float, decimal, bool, char, string",
        "вывести значение и GetType().Name",
        "decimal — с суффиксом m, float — с f"
    };

    /// <summary>подсказка</summary>
    public string Hint => "object.GetType().Name, интерполяция строк $\"...\"";

    /// <summary>хапуск</summary>
    public void Run()
    {
        int i = 42;
        long l = 9000000000L;
        double d = 3.14;
        float f = 2.5f;
        decimal m = 199.99m;
        bool b = true;
        char c = 'A';
        string s = "C#";

        Console.WriteLine($"i = {i} ({i.GetType().Name})");
        Console.WriteLine($"l = {l} ({l.GetType().Name})");
        Console.WriteLine($"d = {d} ({d.GetType().Name})");
        Console.WriteLine($"f = {f} ({f.GetType().Name})");
        Console.WriteLine($"m = {m} ({m.GetType().Name})");
        Console.WriteLine($"b = {b} ({b.GetType().Name})");
        Console.WriteLine($"c = {c} ({c.GetType().Name})");
        Console.WriteLine($"s = {s} ({s.GetType().Name})");
    }
}
