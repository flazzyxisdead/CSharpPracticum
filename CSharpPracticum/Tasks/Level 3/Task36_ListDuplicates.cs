using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 36: Поиск дубликатов в List двумя способами
/// </summary>
public class Task36_ListDuplicates : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Дубликаты в List (HashSet + GroupBy)";

    /// <summary>Описание задания</summary>
    public string Description => "Найти дубликаты в списке чисел через HashSet и через LINQ GroupBy.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Способ 1: через HashSet<int> — при добавлении проверять Contains",
        "Способ 2: через LINQ GroupBy(x => x).Where(g => g.Count() > 1)",
        "Оба способа оформить отдельными методами",
        "Продемонстрировать на списке с повторяющимися значениями"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "HashSet<int>, Contains, GroupBy, Where";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        List<int> numbers = new List<int> { 5, 2, 8, 2, 9, 5, 1, 8, 8, 3 };
        Console.WriteLine("Исходный список: " + string.Join(", ", numbers));

        List<int> dup1 = FindDuplicatesWithHashSet(numbers);
        List<int> dup2 = FindDuplicatesWithLinq(numbers);

        Console.WriteLine("Дубликаты (HashSet): " + string.Join(", ", dup1));
        Console.WriteLine("Дубликаты (LINQ):    " + string.Join(", ", dup2));
    }

    private List<int> FindDuplicatesWithHashSet(List<int> list)
    {
        HashSet<int> seen = new HashSet<int>();
        HashSet<int> duplicates = new HashSet<int>();

        foreach (int item in list)
        {
            if (seen.Contains(item))
            {
                duplicates.Add(item);
            }
            else
            {
                seen.Add(item);
            }
        }

        return duplicates.ToList();
    }

    private List<int> FindDuplicatesWithLinq(List<int> list)
    {
        return list
            .GroupBy(x => x)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();
    }
}
