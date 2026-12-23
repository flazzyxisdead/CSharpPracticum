using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

public class Task18_TryParseVsTryCatch : ITask
{
    public string Title => "TryParse vs try/catch";

    public string Description => "сравнить два способа обработки некорректного ввода числа";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "способ 1: int.TryParse — вернуть bool + значение через out",
        "способ 2: int.Parse внутри try/catch — ловить FormatException",
        "оба оформить отдельными методами и продемонстрировать на '123' и 'abc'"
    };

    /// <summary>подсказка</summary>
    public string Hint => "int.TryParse, try / catch (FormatException)";

    /// <summary>зщапуск</summary>
    public void Run()
    {
        string[] tests = { "123", "abc" };

        foreach (string input in tests)
        {
            Console.WriteLine($"\nпроверка строки: \"{input}\"");

            bool ok1 = ParseWithTryParse(input, out int res1);
            Console.WriteLine($"  TryParse:  успех = {ok1}, число = {res1}");

            bool ok2 = ParseWithTryCatch(input, out int res2);
            Console.WriteLine($"  try/catch: успех = {ok2}, число = {res2}");
        }
    }

    private bool ParseWithTryParse(string input, out int result)
    {
        return int.TryParse(input, out result);
    }

    private bool ParseWithTryCatch(string input, out int result)
    {
        try
        {
            result = int.Parse(input);
            return true;
        }
        catch (FormatException)
        {
            result = 0;
            return false;
        }
    }
}
