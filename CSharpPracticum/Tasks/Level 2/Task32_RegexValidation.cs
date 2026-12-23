using System.Text.RegularExpressions;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 32: Регулярные выражения (валидация email и телефона + поиск дат)
/// </summary>
public class Task32_RegexValidation : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Регулярные выражения (валидация + поиск)";

    /// <summary>Описание задания</summary>
    public string Description => "Проверить валидность email и номера телефона через Regex, а также извлечь даты из текста.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Проверить валидность email и телефона формата +7 (XXX) XXX-XX-XX",
        "Извлечь все даты формата dd.MM.yyyy из произвольного текста",
        "Продемонстрировать на 3 валидных и 3 невалидных примерах"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "System.Text.RegularExpressions.Regex, IsMatch, Matches";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        Regex emailRegex = new Regex(@"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}$");
        Regex phoneRegex = new Regex(@"^\+7 \(\d{3}\) \d{3}-\d{2}-\d{2}$");

        string[] emails = { "ivan@mail.ru", "student.2026@gmail.com", "user@sub.domain.org", "bad-email@", "@no-name.ru", "spaces in@mail.ru" };
        Console.WriteLine("--- Проверка Email ---");
        foreach (string email in emails)
        {
            Console.WriteLine($"  {email,-25} -> {(emailRegex.IsMatch(email) ? "Валидный" : "Невалидный")}");
        }

        string[] phones = { "+7 (999) 123-45-67", "+7 (495) 000-11-22", "+7 (844) 555-35-35", "89991234567", "+7 999 123 45 67", "+7 (99) 123-45-67" };
        Console.WriteLine("\n--- Проверка телефонов ---");
        foreach (string phone in phones)
        {
            Console.WriteLine($"  {phone,-25} -> {(phoneRegex.IsMatch(phone) ? "Валидный" : "Невалидный")}");
        }

        string text = "Сдача уровня 1 прошла 15.10.2026, уровень 2 запланирован на 23.12.2026, а финал — 29.10.2026.";
        Console.WriteLine($"\n--- Поиск дат в тексте ---\nТекст: {text}");
        MatchCollection matches = Regex.Matches(text, @"\b\d{2}\.\d{2}\.\d{4}\b");
        Console.Write("Найденные даты: ");
        foreach (Match m in matches)
        {
            Console.Write(m.Value + "  ");
        }
        Console.WriteLine();
    }
}
