using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task08_FizzBuzz : ITask
{
    public string Title => "FizzBuzz 1–100";
    public string Description => "вывести числа от 1 до 100 с заменами";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "кратно 3 -> Fizz, кратно 5 -> Buzz, кратно 15 -> FizzBuzz",
        "порядок проверок: сначала 15, потом 3 и 5"
    };

    /// <summary>подсказка</summary>
    public string Hint => "цикл for, остаток от деления %";

    /// <summary>запуск</summary>
    public void Run()
    {
        for (int i = 1; i <= 100; i++)
        {
            if (i % 15 == 0)
            {
                Console.Write("FizzBuzz ");
            }
            else if (i % 3 == 0)
            {
                Console.Write("Fizz ");
            }
            else if (i % 5 == 0)
            {
                Console.Write("Buzz ");
            }
            else
            {
                Console.Write(i + " ");
            }

            if (i % 10 == 0)
            {
                Console.WriteLine();
            }
        }
    }
}
