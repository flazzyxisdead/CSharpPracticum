using System.Diagnostics;

using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 41: Task.WhenAll — параллельное выполнение 10 задач
/// </summary>
public class Task41_TaskWhenAll : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Task.WhenAll — параллельно 10 задач";

    /// <summary>Описание задания</summary>
    public string Description => "Запустить 10 задач параллельно через Task.WhenAll и сравнить с последовательным запуском.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Метод Task<int> WorkAsync(int id) — Task.Delay(500), возвращает id",
        "Последовательный запуск 10 задач в цикле с await",
        "Параллельный запуск через Task.WhenAll",
        "Замерить время обоих вариантов через Stopwatch, вывести и объяснить разницу"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "Task.WhenAll, Task.Delay, Stopwatch";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private async Task RunAsync()
    {
        Stopwatch sw = new Stopwatch();

        // 1. Последовательный запуск (одна задача ждёт завершения предыдущей: 10 * 500 мс ≈ 5000 мс)
        Console.WriteLine("Запуск 10 задач последовательно...");
        sw.Start();
        List<int> seqResults = new List<int>();
        for (int i = 1; i <= 10; i++)
        {
            int res = await WorkAsync(i);
            seqResults.Add(res);
        }
        sw.Stop();
        long seqTime = sw.ElapsedMilliseconds;

        // 2. Параллельный запуск (все 10 задач стартуют одновременно и работают параллельно ≈ 500 мс)
        Console.WriteLine("Запуск 10 задач параллельно через Task.WhenAll...");
        sw.Restart();
        List<Task<int>> tasks = new List<Task<int>>();
        for (int i = 1; i <= 10; i++)
        {
            tasks.Add(WorkAsync(i));
        }
        int[] parResults = await Task.WhenAll(tasks);
        sw.Stop();
        long parTime = sw.ElapsedMilliseconds;

        Console.WriteLine($"\nРезультаты последовательно: {string.Join(", ", seqResults)}");
        Console.WriteLine($"Результаты параллельно:    {string.Join(", ", parResults)}");
        Console.WriteLine($"\nВремя последовательно: {seqTime} мс");
        Console.WriteLine($"Время параллельно:    {parTime} мс");
        Console.WriteLine("Вывод: Task.WhenAll запускает все 10 задержек одновременно, поэтому общее время равно самой долгой задаче (~500 мс вместо ~5000 мс).");
    }

    private async Task<int> WorkAsync(int id)
    {
        await Task.Delay(500);
        return id;
    }
}
