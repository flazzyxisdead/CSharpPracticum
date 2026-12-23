using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// аргументы события изменения температуры
/// </summary>
public class TemperatureEventArgs : EventArgs
{
    /// <summary>старая температура</summary>
    public double OldTemp { get; }

    /// <summary>новая температура</summary>
    public double NewTemp { get; }

    /// <summary>конструктор аргументов</summary>
    public TemperatureEventArgs(double oldTemp, double newTemp)
    {
        OldTemp = oldTemp;
        NewTemp = newTemp;
    }
}

/// <summary>
/// датчик температуры с событием
/// </summary>
public class TemperatureSensor
{
    private double _temperature = 20.0;

    /// <summary>событие изменения температуры</summary>
    public event EventHandler<TemperatureEventArgs>? TemperatureChanged;

    /// <summary>текущая температура</summary>
    public double Temperature
    {
        get => _temperature;
        set
        {
            if (_temperature != value)
            {
                double old = _temperature;
                _temperature = value;
                TemperatureChanged?.Invoke(this, new TemperatureEventArgs(old, _temperature));
            }
        }
    }
}

/// <summary>
/// 29 заданка делегаты и события
/// </summary>
public class Task29_DelegatesEvents : ITask
{
    public string Title => "Делегаты и события (датчик температуры)";

    public string Description => "реализовать TemperatureSensor с событием TemperatureChanged и двумя подписчиками";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "класс TemperatureSensor с событием EventHandler<TemperatureEventArgs>",
        "два подписчика: экранный вывод и тревога при температуре > 30°C",
        "продемонстрировать подписку (+=) и отписку (-=)"
    };

    /// <summary>подсказка</summary>
    public string Hint => "event EventHandler<T>, EventArgs, += и -=";

    /// <summary>Запуск</summary>
    public void Run()
    {
        TemperatureSensor sensor = new TemperatureSensor();

        // подписчик 1: обычный вывод
        void DisplayHandler(object? sender, TemperatureEventArgs e)
        {
            Console.WriteLine($"[дисплей] температура изменилась: {e.OldTemp}°C -> {e.NewTemp}°C");
        }

        // подписчик 2: тревога при перегреве
        void AlarmHandler(object? sender, TemperatureEventArgs e)
        {
            if (e.NewTemp > 30.0)
            {
                Console.WriteLine($"[ТРЕВОГА!] критический перегрев: {e.NewTemp}°C!");
            }
        }

        sensor.TemperatureChanged += DisplayHandler;
        sensor.TemperatureChanged += AlarmHandler;

        Console.WriteLine("устанавливаем 25°C:");
        sensor.Temperature = 25.0;

        Console.WriteLine("\nустанавливаем 35°C:");
        sensor.Temperature = 35.0;

        Console.WriteLine("\nотписываем тревогу (-=) и ставим 38°C:");
        sensor.TemperatureChanged -= AlarmHandler;
        sensor.Temperature = 38.0;
    }
}
