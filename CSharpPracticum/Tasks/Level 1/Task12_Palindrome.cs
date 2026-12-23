using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task12_Palindrome : ITask
{
    public string Title => "палиндром (без учёта регистра/пробелов)";

    public string Description => "проверить, является ли введённая строка палиндромом";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "игнорировать регистр, пробелы и знаки пунктуации",
        "не использовать LINQ Reverse",
        "пустая строка и строка из одного символа — палиндром"
    };

    /// <summary>подсказка</summary>
    public string Hint => "char.IsLetterOrDigit, char.ToLower";

    /// <summary>запуск</summary>
    public void Run()
    {
        Console.Write("введи строку: ");
        string input = Console.ReadLine() ?? "";

        bool result = IsPalindrome(input);
        Console.WriteLine($"палиндром: {result}");
    }

    private bool IsPalindrome(string text)
    {
        string clean = "";
        foreach (char c in text)
        {
            if (char.IsLetterOrDigit(c))
            {
                clean += char.ToLower(c);
            }
        }

        if (clean.Length <= 1)
        {
            return true;
        }

        for (int i = 0; i < clean.Length / 2; i++)
        {
            if (clean[i] != clean[clean.Length - 1 - i])
            {
                return false;
            }
        }

        return true;
    }
}
