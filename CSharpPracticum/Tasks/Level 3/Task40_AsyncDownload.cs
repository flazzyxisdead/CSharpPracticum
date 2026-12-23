using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 40: async/await + обработка исключений
/// </summary>
public class Task40_AsyncDownload : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "async/await + обработка исключений";

    /// <summary>Описание задания</summary>
    public string Description => "Реализовать асинхронный метод DownloadAsync с задержкой Task.Delay и проверкой исключения.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "async Task<string> DownloadAsync(string url) — внутри Task.Delay(1000)",
        "Если url пустой — бросить ArgumentException",
        "Вызвать через await внутри try/catch (успешный и ошибочный вызов)"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "async, await, Task<string>, Task.Delay, ArgumentException";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private async Task RunAsync()
    {
        // 1. Успешный вызов
        try
        {
            Console.WriteLine("Запрос 1 (корректный URL)...");
            string content = await DownloadAsync("https://example.com");
            Console.WriteLine($"Успех: {content}\n");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}\n");
        }

        // 2. Ошибочный вызов (пустой url)
        try
        {
            Console.WriteLine("Запрос 2 (пустой URL)...");
            string content = await DownloadAsync("");
            Console.WriteLine($"Успех: {content}");
        }
        catch (ArgumentException ex)
        {
            Console.WriteLine($"Поймано исключение в try/catch: {ex.Message}");
        }
    }

    private async Task<string> DownloadAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("URL не может быть пустым!", nameof(url));
        }

        await Task.Delay(1000);
        return $"Данные успешно загружены с {url}";
    }
}
