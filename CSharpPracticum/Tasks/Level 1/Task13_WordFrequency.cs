using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task13_WordFrequency : ITask
{
    public string Title => "счётчик вхождений слов в тексте (Dictionary)";

    public string Description => "посчитать количество вхождений каждого слова в тексте и вывести по убыванию";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "использовать Dictionary<string, int>",
        "разбить текст на слова по пробелам и знакам пунктуации",
        "привести слова к нижнему регистру и отсортировать по убыванию количества"
    };

    /// <summary>подсказка</summary>
    public string Hint => "string.Split, Dictionary<string, int>, OrderByDescending";

    /// <summary>запуск</summary>
    public void Run()
    {
        Console.Write("введи текст: ");
        string text = Console.ReadLine() ?? "";

        if (string.IsNullOrWhiteSpace(text))
        {
            Console.WriteLine("текст пустой");
            return;
        }

        char[] separators = { ' ', ',', '.', '!', '?', ':', ';', '-', '(', ')', '"', '\n', '\r', '\t' };
        string[] words = text.Split(separators, StringSplitOptions.RemoveEmptyEntries);

        Dictionary<string, int> stats = new Dictionary<string, int>();

        foreach (string w in words)
        {
            string word = w.ToLower();
            if (stats.ContainsKey(word))
            {
                stats[word]++;
            }
            else
            {
                stats[word] = 1;
            }
        }

        foreach (var item in stats.OrderByDescending(x => x.Value))
        {
            Console.WriteLine($"{item.Key} → {item.Value}");
        }
    }
}
