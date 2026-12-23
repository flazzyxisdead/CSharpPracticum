using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// потокобезопасный одиночка (singleton) для логирования
/// </summary>
public sealed class Logger
{
    private static readonly Lazy<Logger> _instance = new Lazy<Logger>(() => new Logger());
    private readonly List<string> _logs = new List<string>();

    /// <summary>единственный экземпляр логгера</summary>
    public static Logger Instance => _instance.Value;

    private Logger() { }

    /// <summary>записать сообщение в лог</summary>
    public void Log(string message)
    {
        string entry = $"[{DateTime.Now:HH:mm:ss}] {message}";
        _logs.Add(entry);
        Console.WriteLine(entry);
    }

    /// <summary>получить все записи</summary>
    public List<string> GetAllLogs() => _logs;
}

/// <summary>
/// 27 заданка паттерн singleton
/// </summary>
public class Task27_SingletonLogger : ITask
{
    public string Title => "паттерн singleton (Logger)";

    public string Description => "реализовать потокобезопасный класс Logger по паттерну Singleton и проверить единственность экземпляра";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "приватный конструктор и статическое свойство Instance (через Lazy<T>)",
        "метод Log(string message)",
        "проверить ReferenceEquals(Logger.Instance, Logger.Instance) == true"
    };

    /// <summary>подсказка</summary>
    public string Hint => "Lazy<T>, private constructor, object.ReferenceEquals";

    /// <summary>запуск</summary>
    public void Run()
    {
        Logger log1 = Logger.Instance;
        Logger log2 = Logger.Instance;

        Console.WriteLine($"оба объекта ссылаются на один экземпляр: {ReferenceEquals(log1, log2)}\n");

        log1.Log("запуск модуля авторизации");
        log2.Log("пользователь вошёл в систему");
        log1.Log("загрузка настроек завершена");

        Console.WriteLine($"\nвсего записей в общем логе: {Logger.Instance.GetAllLogs().Count}");
    }
}
