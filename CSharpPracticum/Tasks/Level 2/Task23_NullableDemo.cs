using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Вспомогательный класс для демонстрации оператора ?.
/// </summary>
public class ConfigItem
{
    /// <summary>Название настройки</summary>
    public string Title { get; set; } = "";
}

/// <summary>
/// Задание 23: Nullable-типы, ??, ?.
/// </summary>
public class Task23_NullableDemo : ITask
{
    private readonly Dictionary<string, int> _storage = new Dictionary<string, int>
    {
        { "max_users", 100 },
        { "timeout", 30 }
    };

    /// <summary>Название задания</summary>
    public string Title => "Nullable-типы, ??, ?.";

    /// <summary>Описание задания</summary>
    public string Description => "Продемонстрировать работу с nullable-типами через FindValue, ??, ?. и HasValue/Value.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Метод int? FindValue(string key) — возвращает null, если ключа нет",
        "Использовать ?? для значения по умолчанию",
        "Использовать ?. для безопасного доступа к свойству объекта, который может быть null",
        "Использовать HasValue / Value с проверкой",
        "Продемонстрировать на примере с найденным и ненайденным ключом"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "int?, ??, ?., HasValue, Value";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        string[] keysToTest = { "max_users", "unknown_key" };

        foreach (string key in keysToTest)
        {
            int? found = FindValue(key);

            // 1. Проверка через HasValue / Value
            if (found.HasValue)
            {
                Console.WriteLine($"Ключ '{key}' найден (HasValue=true): Value = {found.Value}");
            }
            else
            {
                Console.WriteLine($"Ключ '{key}' не найден (HasValue=false)");
            }

            // 2. Оператор ?? для значения по умолчанию
            int finalValue = found ?? -1;
            Console.WriteLine($"  Итоговое значение с оператором ??: {finalValue}");
        }

        // 3. Оператор ?. для безопасного доступа к свойству объекта, который может быть null
        ConfigItem? item1 = new ConfigItem { Title = "Основной конфиг" };
        ConfigItem? item2 = null;

        Console.WriteLine($"\nБезопасный доступ ?.: item1?.Title = {item1?.Title ?? "null"}");
        Console.WriteLine($"Безопасный доступ ?.: item2?.Title = {item2?.Title ?? "null (объект отсутствует)"}");
    }

    private int? FindValue(string key)
    {
        if (_storage.ContainsKey(key))
        {
            return _storage[key];
        }
        return null;
    }
}
