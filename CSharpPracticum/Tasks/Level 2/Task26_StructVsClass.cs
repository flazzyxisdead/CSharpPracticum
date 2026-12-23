using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// структура точки (значимый тип — value type)
/// </summary>
public struct PointStruct
{
    /// <summary>координата X</summary>
    public int X { get; set; }

    /// <summary>координата Y</summary>
    public int Y { get; set; }

    /// <summary>конструктор структуры</summary>
    public PointStruct(int x, int y)
    {
        X = x;
        Y = y;
    }
}

/// <summary>
/// класс точки (ссылочный тип — reference type)
/// </summary>
public class PointClass
{
    /// <summary>координата X</summary>
    public int X { get; set; }

    /// <summary>координата Y</summary>
    public int Y { get; set; }

    /// <summary>конструктор класса</summary>
    public PointClass(int x, int y)
    {
        X = x;
        Y = y;
    }
}

/// <summary>
/// 26 заданка разница между struct и class
/// </summary>
public class Task26_StructVsClass : ITask
{
    public string Title => "Struct vs Class (value vs reference type)";

    public string Description => "наглядно показать разницу при копировании и передаче в метод структуры и класса";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "создать struct PointStruct и class PointClass с координатами X, Y",
        "показать копирование (p2 = p1) и изменение p2",
        "показать передачу в метод без ref и с ref"
    };

    /// <summary>подсказка</summary>
    public string Hint => "struct (value type), class (reference type), модификатор ref";

    /// <summary>Запуск</summary>
    public void Run()
    {
        Console.WriteLine("--- 1. кеопирование (p2 = p1) ---");
        PointStruct s1 = new PointStruct(10, 20);
        PointStruct s2 = s1; // копируется значение
        s2.X = 99;
        Console.WriteLine($"struct: s1.X = {s1.X}, s2.X = {s2.X} (оригинал не изменился)");

        PointClass c1 = new PointClass(10, 20);
        PointClass c2 = c1; // копируется ссылка на тот же объект в памяти
        c2.X = 99;
        Console.WriteLine($"class:  c1.X = {c1.X}, c2.X = {c2.X} (изменились оба)");

        Console.WriteLine("\n--- 2. передача в метод без ref ---");
        ChangeStruct(s1);
        ChangeClass(c1);
        Console.WriteLine($"после метода без ref: s1.X = {s1.X} (не изменился), c1.X = {c1.X} (изменился)");

        Console.WriteLine("\n--- 3. передача структуры в метод с ref ---");
        ChangeStructByRef(ref s1);
        Console.WriteLine($"после метода с ref:   s1.X = {s1.X} (изменился)");
    }

    private void ChangeStruct(PointStruct p) => p.X = 500;
    private void ChangeClass(PointClass p) => p.X = 500;
    private void ChangeStructByRef(ref PointStruct p) => p.X = 500;
}
