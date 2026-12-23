using System.Diagnostics;

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 37: Мемоизация Фибоначчи через Dictionary
/// </summary>
public class Task37_FibonacciMemo : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Мемоизация Фибоначчи через Dictionary";

    /// <summary>Описание задания</summary>
    public string Description => "Сравнить обычную рекурсию и рекурсию с кешированием в Dictionary на N = 35.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Обычная рекурсивная версия (для сравнения)",
        "Мемоизированная версия с Dictionary<int, long>",
        "Замерить время обеих на N = 30–35 через Stopwatch",
        "Вывести оба времени и разницу"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "Рекурсия, Dictionary<int, long>, Stopwatch";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        int n = 35;
        Stopwatch sw = new Stopwatch();

        sw.Start();
        long resClassic = FibClassic(n);
        sw.Stop();
        long timeClassic = sw.ElapsedMilliseconds;

        Dictionary<int, long> cache = new Dictionary<int, long>();
        sw.Restart();
        long resMemo = FibMemo(n, cache);
        sw.Stop();
        long timeMemo = sw.ElapsedMilliseconds;

        Console.WriteLine($"Число Фибоначчи F({n}):");
        Console.WriteLine($"Обычная рекурсия: результат = {resClassic}, время = {timeClassic} мс");
        Console.WriteLine($"Мемоизация:       результат = {resMemo}, время = {timeMemo} мс");
        Console.WriteLine($"Разница:          {timeClassic - timeMemo} мс");
    }

    private long FibClassic(int n)
    {
        if (n <= 1) return n;
        return FibClassic(n - 1) + FibClassic(n - 2);
    }

    private long FibMemo(int n, Dictionary<int, long> cache)
    {
        if (n <= 1) return n;
        if (cache.ContainsKey(n)) return cache[n];

        long value = FibMemo(n - 1, cache) + FibMemo(n - 2, cache);
        cache[n] = value;
        return value;
    }
}
