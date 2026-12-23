using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// методы расширения для строк
/// </summary>
public static class StringExtensions
{
    /// <summary>переворачивает строку</summary>
    public static string ReverseString(this string str)
    {
        if (string.IsNullOrEmpty(str)) return str;

        char[] chars = new char[str.Length];
        for (int i = 0; i < str.Length; i++)
        {
            chars[i] = str[str.Length - 1 - i];
        }
        return new string(chars);
    }

    /// <summary>проверяет, является ли строка палиндромом</summary>
    public static bool IsPalindrome(this string str)
    {
        if (string.IsNullOrEmpty(str)) return true;

        string clean = "";
        foreach (char c in str)
        {
            if (char.IsLetterOrDigit(c))
            {
                clean += char.ToLower(c);
            }
        }

        return clean == clean.ReverseString();
    }

    /// <summary>считает количество слов в строке</summary>
    public static int WordCount(this string str)
    {
        if (string.IsNullOrWhiteSpace(str)) return 0;

        char[] separators = { ' ', ',', '.', '!', '?', ':', ';', '-', '\n', '\r', '\t' };
        string[] words = str.Split(separators, StringSplitOptions.RemoveEmptyEntries);
        return words.Length;
    }
}

/// <summary>
/// 16 заданка методы расширения для string
/// </summary>
public class Task16_StringExtensions : ITask
{
    public string Title => "методы расширения для string";

    public string Description => "написать extension-методы IsPalindrome(), WordCount(), ReverseString() и продемонстрировать их";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "реализовать в статическом классе StringExtensions",
        "методы: IsPalindrome(), WordCount(), ReverseString() с параметром this string",
        "продемонстрировать вызов на 2–3 строках"
    };

    /// <summary>подсказка</summary>
    public string Hint => "public static class StringExtensions, модификатор this";

    /// <summary>щзапуск</summary>
    public void Run()
    {
        string s1 = "abc";
        string s2 = "А роза упала на лапу Азора";
        string s3 = "Привет, мир! Это тест.";

        Console.WriteLine($"строка: \"{s1}\" -> reverse: \"{s1.ReverseString()}\", palindrome: {s1.IsPalindrome()}, words: {s1.WordCount()}");
        Console.WriteLine($"строка: \"{s2}\" -> reverse: \"{s2.ReverseString()}\", palindrome: {s2.IsPalindrome()}, words: {s2.WordCount()}");
        Console.WriteLine($"строка: \"{s3}\" -> reverse: \"{s3.ReverseString()}\", palindrome: {s3.IsPalindrome()}, words: {s3.WordCount()}");
    }
}
