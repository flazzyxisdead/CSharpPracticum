using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Модель студента с сортировкой по умолчанию по среднему баллу (убывание)
/// </summary>
public class Student : IComparable<Student>
{
    /// <summary>Имя студента</summary>
    public string Name { get; set; }

    /// <summary>Средний балл</summary>
    public double AverageGrade { get; set; }

    /// <summary>Конструктор студента</summary>
    public Student(string name, double averageGrade)
    {
        Name = name;
        AverageGrade = averageGrade;
    }

    /// <summary>Сортировка по среднему баллу по убыванию</summary>
    public int CompareTo(Student? other)
    {
        if (other == null) return 1;
        return other.AverageGrade.CompareTo(AverageGrade);
    }

    /// <summary>Строковое представление студента</summary>
    public override string ToString() => $"{Name,-15} | Средний балл: {AverageGrade:F2}";
}

/// <summary>
/// Компаратор для сортировки студентов по имени (по алфавиту)
/// </summary>
public class ByNameComparer : IComparer<Student>
{
    /// <summary>Сравнение двух студентов по имени</summary>
    public int Compare(Student? x, Student? y)
    {
        if (x == null || y == null) return 0;
        return string.Compare(x.Name, y.Name, StringComparison.OrdinalIgnoreCase);
    }
}

/// <summary>
/// Задание 27: IComparable / IComparer для Student
/// </summary>
public class Task27_SingletonLogger : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "IComparable / IComparer<T> для Student";

    /// <summary>Описание задания</summary>
    public string Description => "Реализовать сортировку студентов по среднему баллу (IComparable) и по имени (IComparer).";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Класс Student: Name, AverageGrade",
        "IComparable<Student> — сортировка по среднему баллу (по убыванию)",
        "IComparer<Student> ByNameComparer — сортировка по имени",
        "Продемонстрировать обе сортировки на List<Student>"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "IComparable<T>, IComparer<T>, List.Sort()";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        List<Student> students = new List<Student>
        {
            new Student("Смирнов Алексей", 4.2),
            new Student("Абрамова Анна", 4.9),
            new Student("Кузнецов Иван", 3.8),
            new Student("Белова Мария", 4.6)
        };

        students.Sort();
        Console.WriteLine("--- Сортировка по среднему баллу (убывание, IComparable) ---");
        foreach (Student s in students)
        {
            Console.WriteLine(s);
        }

        students.Sort(new ByNameComparer());
        Console.WriteLine("\n--- Сортировка по имени (алфавит, ByNameComparer) ---");
        foreach (Student s in students)
        {
            Console.WriteLine(s);
        }
    }
}
