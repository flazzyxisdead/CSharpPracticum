using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 39: Генератор чётных чисел через yield return
/// </summary>
public class Task39_YieldEvenGenerator : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "yield return — генератор чётных чисел";

    /// <summary>Описание задания</summary>
    public string Description => "Реализовать ленивый генератор чётных чисел через yield return без промежуточного списка.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Метод IEnumerable<int> GetEvenNumbers(int max) через yield return, без List",
        "Продемонстрировать работу в foreach",
        "Показать ленивость — печатать сообщение внутри генератора на каждом шаге"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "IEnumerable<int>, yield return, ленивые вычисления";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        Console.WriteLine("Создаём итератор GetEvenNumbers(10) — код генератора ещё НЕ выполняется!");
        IEnumerable<int> evens = GetEvenNumbers(10);

        Console.WriteLine("Запускаем цикл foreach (элементы вычисляются по одному по мере запроса):\n");
        foreach (int num in evens)
        {
            Console.WriteLine($"  [Цикл foreach] Получено число: {num}");
        }
    }

    private IEnumerable<int> GetEvenNumbers(int max)
    {
        for (int i = 0; i <= max; i += 2)
        {
            Console.WriteLine($"[Генератор yield] Вычисляю следующее число: {i}");
            yield return i;
        }
    }
}
