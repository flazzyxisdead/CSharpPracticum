using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task07_StringReverse : ITask
{
    public string Title => "реверс строки без LINQ";

    public string Description => "перевернуть введённую строку вручную";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "не использовать Array.Reverse и LINQ",
        "реализовать через цикл for от конца к началу",
        "пустая строка и строка из одного символа — обрабатываются корректно"
    };

    /// <summary>подсказка</summary>
    public string Hint => "цикл for, char[]";

    /// <summary>запуск</summary>
    public void Run()
    {
        Console.Write("введите строку: ");
        string input = Console.ReadLine() ?? "";

        string reversed = ReverseString(input);
        Console.WriteLine($"результат: {reversed}");
    }

    private string ReverseString(string str)
    {
        if (str.Length <= 1)
        {
            return str;
        }

        char[] chars = new char[str.Length];
        int index = 0;

        for (int i = str.Length - 1; i >= 0; i--)
        {
            chars[index] = str[i];
            index++;
        }

        return new string(chars);
    }
}
