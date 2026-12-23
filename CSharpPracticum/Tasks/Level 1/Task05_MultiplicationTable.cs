using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task05_MultiplicationTable : ITask
{
    public string Title => "таблица умножения 10×10";

    public string Description => "вывести таблицу умножения 10×10.";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "использовать вложенные циклы for",
        "выровнять столбцы",
        "заголовки строк/столбцов — приветствуются"
    };

    /// <summary>подсказка</summary>
    public string Hint => "вложенные циклы for, форматирование $\"{val,4}\"";

    /// <summary>запуск</summary>
    public void Run()
    {
        Console.Write("    |");
        for (int j = 1; j <= 10; j++)
        {
            Console.Write($"{j,4}");
        }
        Console.WriteLine("\n---------------------------------------------");

        for (int i = 1; i <= 10; i++)
        {
            Console.Write($"{i,3} |");
            for (int j = 1; j <= 10; j++)
            {
                Console.Write($"{i * j,4}");
            }
            Console.WriteLine();
        }
    }
}
