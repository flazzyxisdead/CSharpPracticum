using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task06_DigitSum : ITask
{
    public string Title => "сумма цифр числа (строка + арифметика)";

    public string Description => "найти сумму цифр введённого числа двумя способами";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "способ 1 (строка): ToString() -> проход по символам -> int.Parse",
        "способ 2 (арифметика): цикл while с % 10 и /= 10",
        "оба способа оформить отдельными методами",
        "отрицательные числа — брать модуль"
    };

    /// <summary>подсказка</summary>
    public string Hint => "Math.Abs, ToString(), foreach";

    /// <summary>запуск</summary>
    public void Run()
    {
        int n = ConsoleHelper.ReadInt("введите целое число: ");

        Console.WriteLine($"через строку:  {SumByString(n)}");
        Console.WriteLine($"арифметически: {SumByMath(n)}");
    }

    private int SumByString(int number)
    {
        string text = Math.Abs((long)number).ToString();
        int sum = 0;

        foreach (char c in text)
        {
            sum += int.Parse(c.ToString());
        }

        return sum;
    }

    private int SumByMath(int number)
    {
        long n = Math.Abs((long)number);
        int sum = 0;

        while (n > 0)
        {
            sum += (int)(n % 10);
            n /= 10;
        }

        return sum;
    }
}
