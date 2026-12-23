using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Перечисление дней недели
/// </summary>
public enum DayOfWeekCustom
{
    /// <summary>Понедельник</summary>
    Monday,
    /// <summary>Вторник</summary>
    Tuesday,
    /// <summary>Среда</summary>
    Wednesday,
    /// <summary>Четверг</summary>
    Thursday,
    /// <summary>Пятница</summary>
    Friday,
    /// <summary>Суббота</summary>
    Saturday,
    /// <summary>Воскресенье</summary>
    Sunday
}

/// <summary>
/// Задание 21: enum дни недели
/// </summary>
public class Task21_EnumSwitch : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "enum дни недели";

    /// <summary>Описание задания</summary>
    public string Description => "Описать дни недели через enum и определить тип дня (будний/выходной) и русское название.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "enum DayOfWeekCustom { Monday, ..., Sunday }",
        "Метод IsWeekend(DayOfWeekCustom day) — true для субботы и воскресенья",
        "Метод GetRussianName(DayOfWeekCustom day) — возвращает название на русском",
        "Продемонстрировать на всех 7 днях"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "enum, Enum.GetValues, switch";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        foreach (DayOfWeekCustom day in Enum.GetValues(typeof(DayOfWeekCustom)))
        {
            string rusName = GetRussianName(day);
            string type = IsWeekend(day) ? "Выходной" : "Будний день";
            Console.WriteLine($"{day,-10} -> {rusName,-12} ({type})");
        }
    }

    private bool IsWeekend(DayOfWeekCustom day)
    {
        return day == DayOfWeekCustom.Saturday || day == DayOfWeekCustom.Sunday;
    }

    private string GetRussianName(DayOfWeekCustom day)
    {
        switch (day)
        {
            case DayOfWeekCustom.Monday: return "Понедельник";
            case DayOfWeekCustom.Tuesday: return "Вторник";
            case DayOfWeekCustom.Wednesday: return "Среда";
            case DayOfWeekCustom.Thursday: return "Четверг";
            case DayOfWeekCustom.Friday: return "Пятница";
            case DayOfWeekCustom.Saturday: return "Суббота";
            case DayOfWeekCustom.Sunday: return "Воскресенье";
            default: return "Неизвестно";
        }
    }
}
