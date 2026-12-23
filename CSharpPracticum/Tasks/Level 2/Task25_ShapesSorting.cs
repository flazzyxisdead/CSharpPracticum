using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Интерфейс геометрической фигуры
/// </summary>
public interface IShape
{
    /// <summary>Вычисление площади</summary>
    double Area();

    /// <summary>Вычисление периметра</summary>
    double Perimeter();
}

/// <summary>Круг</summary>
public class Circle : IShape
{
    /// <summary>Радиус</summary>
    public double Radius { get; }

    /// <summary>Конструктор круга</summary>
    public Circle(double radius) => Radius = radius;

    /// <summary>Площадь круга</summary>
    public double Area() => Math.PI * Radius * Radius;

    /// <summary>Периметр круга</summary>
    public double Perimeter() => 2 * Math.PI * Radius;

    /// <summary>Описание фигуры</summary>
    public override string ToString() => $"Круг (R={Radius})";
}

/// <summary>Прямоугольник</summary>
public class Rectangle : IShape
{
    /// <summary>Ширина</summary>
    public double Width { get; }

    /// <summary>Высота</summary>
    public double Height { get; }

    /// <summary>Конструктор прямоугольника</summary>
    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    /// <summary>Площадь прямоугольника</summary>
    public double Area() => Width * Height;

    /// <summary>Периметр прямоугольника</summary>
    public double Perimeter() => 2 * (Width + Height);

    /// <summary>Описание фигуры</summary>
    public override string ToString() => $"Прямоугольник ({Width}x{Height})";
}

/// <summary>Треугольник</summary>
public class Triangle : IShape
{
    /// <summary>Сторона A</summary>
    public double A { get; }

    /// <summary>Сторона B</summary>
    public double B { get; }

    /// <summary>Сторона C</summary>
    public double C { get; }

    /// <summary>Конструктор треугольника</summary>
    public Triangle(double a, double b, double c)
    {
        A = a;
        B = b;
        C = c;
    }

    /// <summary>Площадь по формуле Герона</summary>
    public double Area()
    {
        double p = Perimeter() / 2;
        return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
    }

    /// <summary>Периметр треугольника</summary>
    public double Perimeter() => A + B + C;

    /// <summary>Описание фигуры</summary>
    public override string ToString() => $"Треугольник ({A},{B},{C})";
}

/// <summary>
/// Задание 25: Интерфейс IShape + сортировка фигур
/// </summary>
public class Task25_ShapesSorting : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Интерфейс IShape + сортировка фигур";

    /// <summary>Описание задания</summary>
    public string Description => "Реализовать IShape (Area, Perimeter) для Circle, Rectangle, Triangle и отсортировать 5+ фигур.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "IShape с методами Area() и Perimeter()",
        "Классы Circle, Rectangle, Triangle — реализуют IShape",
        "Создать List<IShape> из 5+ фигур и отсортировать по площади (List.Sort или OrderBy)",
        "Вывести фигуры с площадями до и после сортировки"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "interface IShape, List<IShape>.Sort((a, b) => ...)";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        List<IShape> shapes = new List<IShape>
        {
            new Rectangle(6, 5),      // 30
            new Circle(2),            // ~12.57
            new Triangle(3, 4, 5),    // 6
            new Rectangle(4, 4),      // 16
            new Circle(1)             // ~3.14
        };

        Console.WriteLine("--- До сортировки ---");
        foreach (IShape s in shapes)
        {
            Console.WriteLine($"{s,-24} | Площадь: {s.Area():F2} | Периметр: {s.Perimeter():F2}");
        }

        shapes.Sort((a, b) => a.Area().CompareTo(b.Area()));

        Console.WriteLine("\n--- После сортировки по возрастанию площади ---");
        foreach (IShape s in shapes)
        {
            Console.WriteLine($"{s,-24} | Площадь: {s.Area():F2} | Периметр: {s.Perimeter():F2}");
        }
    }
}
