using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Точка на плоскости с переопределённым сравнением по значению координат
/// </summary>
public class Point : IEquatable<Point>
{
    /// <summary>Координата X</summary>
    public int X { get; }

    /// <summary>Координата Y</summary>
    public int Y { get; }

    /// <summary>Конструктор точки</summary>
    public Point(int x, int y)
    {
        X = x;
        Y = y;
    }

    /// <summary>Сравнение с другой точкой</summary>
    public bool Equals(Point? other)
    {
        if (other == null) return false;
        return X == other.X && Y == other.Y;
    }

    /// <summary>Переопределение базового Equals</summary>
    public override bool Equals(object? obj)
    {
        return Equals(obj as Point);
    }

    /// <summary>Генерация хеш-кода на основе координат</summary>
    public override int GetHashCode()
    {
        return HashCode.Combine(X, Y);
    }

    /// <summary>Строковое представление точки</summary>
    public override string ToString() => $"({X}, {Y})";
}

/// <summary>
/// Задание 28: Equals / GetHashCode для Point
/// </summary>
public class Task28_LinqQueries : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Equals / GetHashCode для Point";

    /// <summary>Описание задания</summary>
    public string Description => "Переопределить Equals и GetHashCode для Point(x, y), реализовать IEquatable<Point> и проверить в HashSet.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Переопределить Equals(object) и GetHashCode()",
        "Реализовать IEquatable<Point>",
        "Проверить: две точки с одинаковыми координатами равны",
        "Проверить в HashSet<Point>: добавление дубликата не увеличивает Count"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "IEquatable<Point>, Equals, GetHashCode, HashCode.Combine, HashSet<Point>";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        Point p1 = new Point(10, 20);
        Point p2 = new Point(10, 20);
        Point p3 = new Point(5, 7);

        Console.WriteLine($"p1 = {p1}, p2 = {p2}, p3 = {p3}");
        Console.WriteLine($"p1.Equals(p2) -> {p1.Equals(p2)}");
        Console.WriteLine($"p1.Equals(p3) -> {p1.Equals(p3)}");

        HashSet<Point> set = new HashSet<Point>();
        set.Add(p1);
        Console.WriteLine($"\nДобавили p1 в HashSet. Count = {set.Count}");

        bool addedDuplicate = set.Add(p2);
        Console.WriteLine($"Попытка добавить дубликат p2: добавлен = {addedDuplicate}, Count = {set.Count}");

        set.Add(p3);
        Console.WriteLine($"Добавили уникальную p3. Count = {set.Count}");
    }
}
