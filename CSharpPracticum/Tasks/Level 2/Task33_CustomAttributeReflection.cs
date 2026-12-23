using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Модель сотрудника для LINQ-запросов
/// </summary>
public class Employee
{
    /// <summary>Имя сотрудника</summary>
    public string Name { get; set; } = "";

    /// <summary>Возраст</summary>
    public int Age { get; set; }

    /// <summary>Зарплата</summary>
    public decimal Salary { get; set; }

    /// <summary>Отдел</summary>
    public string Department { get; set; } = "";
}

/// <summary>
/// Задание 33: LINQ: сотрудники (top-3, avg по отделу, фильтр)
/// </summary>
public class Task33_CustomAttributeReflection : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "LINQ: сотрудники (top-3, avg по отделу, фильтр)";

    /// <summary>Описание задания</summary>
    public string Description => "Выполнить LINQ-запросы по списку из 10+ сотрудников.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Класс Employee: Name, Age, Salary, Department (список из 10+ человек)",
        "Топ-3 по зарплате (по убыванию)",
        "Средняя зарплата по каждому отделу (GroupBy + Average)",
        "Сотрудники старше 30 лет (Where)"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "OrderByDescending, Take, GroupBy, Average, Where";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        List<Employee> employees = new List<Employee>
        {
            new Employee { Name = "Иван Петров", Age = 34, Salary = 120000m, Department = "Разработка" },
            new Employee { Name = "Анна Сидорова", Age = 27, Salary = 95000m, Department = "Разработка" },
            new Employee { Name = "Дмитрий Волков", Age = 41, Salary = 150000m, Department = "Разработка" },
            new Employee { Name = "Елена Морозова", Age = 29, Salary = 75000m, Department = "Дизайн" },
            new Employee { Name = "Максим Новиков", Age = 36, Salary = 88000m, Department = "Дизайн" },
            new Employee { Name = "Ольга Козлова", Age = 24, Salary = 60000m, Department = "Маркетинг" },
            new Employee { Name = "Сергей Лебедев", Age = 38, Salary = 82000m, Department = "Маркетинг" },
            new Employee { Name = "Наталья Соколова", Age = 31, Salary = 70000m, Department = "Маркетинг" },
            new Employee { Name = "Артём Попов", Age = 26, Salary = 80000m, Department = "Тестирование" },
            new Employee { Name = "Мария Фёдорова", Age = 33, Salary = 92000m, Department = "Тестирование" }
        };

        Console.WriteLine("1. Топ-3 сотрудника по зарплате:");
        var top3 = employees.OrderByDescending(e => e.Salary).Take(3);
        foreach (var e in top3)
        {
            Console.WriteLine($"   {e.Name} ({e.Department}) — {e.Salary} руб.");
        }

        Console.WriteLine("\n2. Средняя зарплата по отделам:");
        var avgByDept = employees.GroupBy(e => e.Department);
        foreach (var group in avgByDept)
        {
            Console.WriteLine($"   {group.Key}: {group.Average(e => e.Salary):F2} руб.");
        }

        Console.WriteLine("\n3. Сотрудники старше 30 лет:");
        var over30 = employees.Where(e => e.Age > 30);
        foreach (var e in over30)
        {
            Console.WriteLine($"   {e.Name}, {e.Age} лет ({e.Department})");
        }
    }
}
