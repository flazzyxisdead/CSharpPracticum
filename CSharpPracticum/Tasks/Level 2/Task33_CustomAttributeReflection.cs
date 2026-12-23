using System.Reflection;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Пользовательский атрибут описания класса или свойства
/// </summary>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]
public class InfoAttribute : Attribute
{
    /// <summary>Текст описания</summary>
    public string Description { get; }

    /// <summary>Конструктор атрибута</summary>
    public InfoAttribute(string description)
    {
        Description = description;
    }
}

/// <summary>
/// Пример класса с применением собственного атрибута
/// </summary>
[Info("Модель сотрудника компании")]
public class EmployeeModel
{
    /// <summary>Имя сотрудника</summary>
    [Info("Полное имя сотрудника (ФИО)")]
    public string FullName { get; set; } = "Иван Иванов";

    /// <summary>Зарплата</summary>
    [Info("Ежемесячный оклад в рублях")]
    public decimal Salary { get; set; } = 65000m;

    /// <summary>Свойство без атрибута</summary>
    public int InternalCode { get; set; } = 101;
}

public class Task33_CustomAttributeReflection : ITask
{
    public string Title => "Свой атрибут + Reflection";

    public string Description => "Создать атрибут [Info(\"...\")], применить к классу и свойствам, прочитать через Reflection.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Создать атрибут InfoAttribute с [AttributeUsage(AttributeTargets.Class | AttributeTargets.Property)]",
        "Применить к классу и свойствам",
        "Через Type.GetProperties() и GetCustomAttribute<InfoAttribute>() вывести описания"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "Attribute, AttributeUsage, typeof(...), GetCustomAttribute<T>";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        Type type = typeof(EmployeeModel);

        InfoAttribute? classAttr = type.GetCustomAttribute<InfoAttribute>();
        Console.WriteLine($"Класс: {type.Name} -> Описание: {classAttr?.Description ?? "Нет описания"}\n");

        Console.WriteLine("Свойства класса:");
        foreach (PropertyInfo prop in type.GetProperties())
        {
            InfoAttribute? propAttr = prop.GetCustomAttribute<InfoAttribute>();
            string desc = propAttr != null ? propAttr.Description : "Атрибут [Info] не задан";
            Console.WriteLine($"  - {prop.Name} ({prop.PropertyType.Name}): {desc}");
        }
    }
}
 