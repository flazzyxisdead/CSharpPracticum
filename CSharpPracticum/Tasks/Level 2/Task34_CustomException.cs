using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 34: LINQ: группировка слов по первой букве
/// </summary>
public class Task34_CustomException : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "LINQ: группировка слов по первой букве";

    /// <summary>Описание задания</summary>
    public string Description => "Сгруппировать список слов по первой букве, отсортировать группы и слова внутри них.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Список слов (10+)",
        "Сгруппировать через LINQ GroupBy(w => w[0])",
        "Отсортировать группы по первой букве и слова внутри группы по алфавиту",
        "Вывести «Буква: слово1, слово2, ...»"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "GroupBy, OrderBy";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        List<string> words = new List<string>
        {
            "Банан", "Арбуз", "Вишня", "Апельсин", "Груша",
            "Брусника", "Виноград", "Абрикос", "Гранат", "Дыня", "Ежевика"
        };

        var groups = words
            .GroupBy(w => char.ToUpper(w[0]))
            .OrderBy(g => g.Key);

        foreach (var group in groups)
        {
            var sortedWords = group.OrderBy(w => w);
            Console.WriteLine($"{group.Key}: {string.Join(", ", sortedWords)}");
        }
    }
}
