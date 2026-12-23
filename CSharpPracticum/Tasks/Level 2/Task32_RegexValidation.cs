using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Класс температуры с проверкой абсолютного нуля
/// </summary>
public class Temperature
{
    private double _celsius;

    /// <summary>Температура в градусах Цельсия (не ниже -273.15)</summary>
    public double Celsius
    {
        get => _celsius;
        set
        {
            if (value < -273.15)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Температура не может быть ниже абсолютного нуля (-273.15 °C)!");
            }
            _celsius = value;
        }
    }

    /// <summary>Вычисляемая температура по Фаренгейту</summary>
    public double Fahrenheit => _celsius * 9.0 / 5.0 + 32.0;
}

/// <summary>
/// Задание 32: Свойства с валидацией (Temperature)
/// </summary>
public class Task32_RegexValidation : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Свойства с валидацией (Temperature)";

    /// <summary>Описание задания</summary>
    public string Description => "Класс Temperature с проверкой Celsius >= -273.15 и вычисляемым свойством Fahrenheit.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Свойство Celsius с проверкой в set: не ниже -273.15 (иначе ArgumentOutOfRangeException)",
        "Вычисляемое свойство Fahrenheit (только get)",
        "Продемонстрировать корректное и некорректное присваивание"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "свойства get/set, ArgumentOutOfRangeException";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        Temperature temp = new Temperature();

        temp.Celsius = 25.0;
        Console.WriteLine($"Корректное значение: {temp.Celsius} °C = {temp.Fahrenheit:F2} °F");

        temp.Celsius = -40.0;
        Console.WriteLine($"Корректное значение: {temp.Celsius} °C = {temp.Fahrenheit:F2} °F");

        try
        {
            Console.WriteLine("\nПопытка присвоить -300 °C:");
            temp.Celsius = -300.0;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"[Поймано исключение]: {ex.Message}");
        }
    }
}
