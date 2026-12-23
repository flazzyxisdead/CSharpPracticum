using System.Text.Json;
using System.Xml.Serialization;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// модель книги для сериализации в JSON и XML
/// </summary>
public class BookItem
{
    /// <summary>название книги</summary>
    public string Title { get; set; } = "";

    /// <summary>автор</summary>
    public string Author { get; set; } = "";

    /// <summary>год издания</summary>
    public int Year { get; set; }
}

/// <summary>
/// 31 заданка сериализация в JSON и XML
/// </summary>
public class Task31_JsonXmlSerialization : ITask
{
    public string Title => "сериализация: JSON + XML";

    public string Description => "сериализовать список объектов BookItem в JSON и XML, вывести оба формата и десериализовать обратно";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "класс BookItem с 3+ свойствами и параметром-конструктором по умолчанию",
        "сериализовать список из 3 объектов в JSON (System.Text.Json) и XML (XmlSerializer)",
        "вывести оба формата в консоль и восстановить объекты обратно"
    };

    /// <summary>подсказка</summary>
    public string Hint => "JsonSerializer, XmlSerializer, StringWriter, StringReader";

    /// <summary>запуск</summary>
    public void Run()
    {
        List<BookItem> books = new List<BookItem>
        {
            new BookItem { Title = "CLR via C#", Author = "Джеффри Рихтер", Year = 2012 },
            new BookItem { Title = "Чистый код", Author = "Роберт Мартин", Year = 2008 },
            new BookItem { Title = "Паттерны проектирования", Author = "Эрих Гамма", Year = 1994 }
        };

        // 1. JSON
        JsonSerializerOptions options = new JsonSerializerOptions
        {
            WriteIndented = true,
            Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
        };
        string json = JsonSerializer.Serialize(books, options);
        Console.WriteLine("=== JSON ===");
        Console.WriteLine(json);

        List<BookItem>? fromJson = JsonSerializer.Deserialize<List<BookItem>>(json);
        Console.WriteLine($"Восстановлено из JSON: {fromJson?.Count ?? 0} книг (первая: {fromJson?[0].Title})\n");

        // 2. XML
        XmlSerializer xmlSerializer = new XmlSerializer(typeof(List<BookItem>));
        string xml;
        using (StringWriter sw = new StringWriter())
        {
            xmlSerializer.Serialize(sw, books);
            xml = sw.ToString();
        }
        Console.WriteLine("=== XML ===");
        Console.WriteLine(xml);

        using (StringReader sr = new StringReader(xml))
        {
            List<BookItem>? fromXml = (List<BookItem>?)xmlSerializer.Deserialize(sr);
            Console.WriteLine($"Восстановлено из XML: {fromXml?.Count ?? 0} книг (первая: {fromXml?[0].Title})");
        }
    }
}
