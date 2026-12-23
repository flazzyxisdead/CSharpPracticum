using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// bнтерфейс геометрической фигуры
/// </summary>
public interface IShape : IComparable<IShape>
{
    /// <summary>название фигуры</summary>
    string Name { get; }

    /// <summary>вычисление площади</summary>
    double GetArea();

    /// <summary>вычисление периметра</summary>
    double GetPerimeter();
}

/// <summary>круг</summary>
public class Circle : IShape
{
    /// <summary>радиус</summary>
    public double Radius { get; }

    /// <summary>название</summary>
    public string Name => $"Круг (R={Radius})";

    /// <summary>конструктор круга</summary>
    public Circle(double radius) => Radius = radius;

    /// <summary>площадь круга</summary>
    public double GetArea() => Math.PI * Radius * Radius;

    /// <summary>периметр круга</summary>
    public double GetPerimeter() => 2 * Math.PI * Radius;

    /// <summary>сравнение по площади</summary>
    public int CompareTo(IShape? other)
    {
        if (other == null) return 1;
        return GetArea().CompareTo(other.GetArea());
    }
}

/// <summary>прямоугольник</summary>
public class Rectangle : IShape
{
    /// <summary>ширина</summary>
    public double Width { get; }

    /// <summary>высота</summary>
    public double Height { get; }

    /// <summary>название</summary>
    public string Name => $"Прямоугольник ({Width}x{Height})";

    /// <summary>конструктор прямоугольника</summary>
    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    /// <summary>площадь прямоугольника</summary>
    public double GetArea() => Width * Height;

    /// <summary>периметр прямоугольника</summary>
    public double GetPerimeter() => 2 * (Width + Height);

    /// <summary>сравнение по площади</summary>
    public int CompareTo(IShape? other)
    {
        if (other == null) return 1;
        return GetArea().CompareTo(other.GetArea());
    }
}

/// <summary>треугольник (по трём сторонам)</summary>
public class Triangle : IShape
{
    /// <summary>сторона A</summary>
    public double A { get; }

    /// <summary>сторона B</summary>
    public double B { get; }

    /// <summary>сторона C</summary>
    public double C { get; }

    /// <summary>название</summary>
    public string Name => $"Треугольник ({A}, {B}, {C})";

    /// <summary>кронструктор треугольника</summary>
    public Triangle(double a, double b, double c)
    {
        A = a;
        B = b;
        C = c;
    }

    /// <summary>площадь по формуле героина</summary>
    public double GetArea()
    {
        double p = GetPerimeter() / 2;
        return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
    }

    /// <summary>периметр треугольника</summary>
    public double GetPerimeter() => A + B + C;

    /// <summary>сравнение по площади</summary>
    public int CompareTo(IShape? other)
    {
        if (other == null) return 1;
        return GetArea().CompareTo(other.GetArea());
    }
}

/// <summary>
/// заданка 25 интерфейсы IShape и IComparable
/// </summary>
public class Task25_ShapesSorting : ITask
{
    public string Title => "интерфейсы: IShape и сортировка фигур";

    public string Description => "реализовать фигуры Circle, Rectangle, Triangle с IShape и отсортировать их по площади";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "интерфейс IShape (Area, Perimeter) и реализация IComparable<IShape>",
        "классы Circle, Rectangle, Triangle",
        "отсортировать список фигур по возрастанию площади через List.Sort()"
    };

    /// <summary>продсказка</summary>
    public string Hint => "interface IShape, IComparable<IShape>, List<IShape>.Sort()";

    /// <summary>запуск</summary>
    public void Run()
    {
        List<IShape> shapes = new List<IShape>
        {
            new Rectangle(5, 4),      // площадь 20
            new Circle(2),            // площадь ~12.57
            new Triangle(3, 4, 5),    // площадь 6
            new Rectangle(3, 3)       // площадь 9
        };

        shapes.Sort();

        Console.WriteLine("фигуры, отсортированные по возрастанию площади:");
        foreach (IShape shape in shapes)
        {
            Console.WriteLine($"{shape.Name,-28} | площадь: {shape.GetArea():F2} | периметр: {shape.GetPerimeter():F2}");
        }
    }
}
