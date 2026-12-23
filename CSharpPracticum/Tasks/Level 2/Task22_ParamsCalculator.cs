using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 22: params-метод и его перегрузка
/// </summary>
public class Task22_ParamsCalculator : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "params-метод + перегрузка";

    /// <summary>Описание задания</summary>
    public string Description => "Написать метод суммы с params и его перегрузку для обычного массива.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Sum(params int[] numbers) — сумма произвольного числа чисел",
        "Перегрузка Sum(int[] numbers) — та же логика для массива",
        "Продемонстрировать: Sum(1, 2, 3), Sum(new[] {1, 2, 3}), Sum()",
        "Пустой вызов — вернуть 0"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "params int[], перегрузка методов";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        int res1 = Sum(1, 2, 3);
        int res2 = Sum(new[] { 1, 2, 3 });
        int res3 = Sum();

        Console.WriteLine($"Sum(1, 2, 3)         = {res1}");
        Console.WriteLine($"Sum(new[] {{1, 2, 3}}) = {res2}");
        Console.WriteLine($"Sum()                = {res3}");
    }

    private int Sum(params int[] numbers)
    {
        if (numbers == null || numbers.Length == 0) return 0;

        int total = 0;
        foreach (int n in numbers)
        {
            total += n;
        }
        return total;
    }
}
