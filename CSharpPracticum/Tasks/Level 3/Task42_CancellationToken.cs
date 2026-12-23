using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 42: CancellationToken — отмена операции через 2 секунды
/// </summary>
public class Task42_CancellationToken : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "CancellationToken — отмена через 2 сек";

    /// <summary>Описание задания</summary>
    public string Description => "Реализовать долгую операцию из 10 шагов с поддержкой отмены через CancellationToken.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "async Task LongOperationAsync(CancellationToken token) — цикл с Task.Delay(500, token) 10 раз",
        "Создать CancellationTokenSource, запустить операцию и отменить через 2 секунды",
        "Обработать OperationCanceledException и вывести «операция отменена»"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "CancellationTokenSource, CancelAfter(2000), OperationCanceledException";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private async Task RunAsync()
    {
        using CancellationTokenSource cts = new CancellationTokenSource();
        cts.CancelAfter(2000); // Автоматическая отмена через 2 секунды

        try
        {
            Console.WriteLine("Запуск долгой операции (10 шагов по 0.5 сек, отмена через 2 сек)...");
            await LongOperationAsync(cts.Token);
            Console.WriteLine("Операция успешно завершена.");
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("операция отменена");
        }
    }

    private async Task LongOperationAsync(CancellationToken token)
    {
        for (int i = 1; i <= 10; i++)
        {
            await Task.Delay(500, token);
            Console.WriteLine($"  Шаг {i} из 10 выполнен...");
        }
    }
}
