using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task04_EvenCheck : ITask
{
    public string Title => "чётность числа (два способа)";

    public string Description => "определить, чётное ли введённое число";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "способ 1: через % 2 == 0",
        "способ 2: через тернарный оператор ? :",
        "лоба способа реализовать отдельными методами",
        "вывести результат обоих способов"
    };

    /// <summary>подсказка</summary>
    public string Hint => "оператор %, тернарный оператор ? :";

    /// <summary>запуск</summary>
    public void Run()
    {
        int number = ConsoleHelper.ReadInt("введите целое число: ");

        bool res1 = IsEvenStandard(number);
        string res2 = IsEvenTernary(number);

        Console.WriteLine($"способ 1 (обычный): {(res1 ? "чётное" : "нечётное")}");
        Console.WriteLine($"способ 2 (тернарный): {res2}");
    }

    private bool IsEvenStandard(int n)
    {
        if (n % 2 == 0)
        {
            return true;
        }
        return false;
    }

    private string IsEvenTernary(int n)
    {
        return n % 2 == 0 ? "чётное" : "нечётное";
    }
}
