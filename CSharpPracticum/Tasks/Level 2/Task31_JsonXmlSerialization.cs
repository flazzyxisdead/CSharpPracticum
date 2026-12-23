using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Обёртка над StreamWriter с реализацией IDisposable
/// </summary>
public class FileWriter : IDisposable
{
    private readonly StreamWriter _writer;
    private bool _disposed = false;

    /// <summary>Открывает файл для записи</summary>
    public FileWriter(string path, bool append = false)
    {
        _writer = new StreamWriter(path, append, Encoding.UTF8);
    }

    /// <summary>Записывает строку в файл</summary>
    public void WriteLine(string text)
    {
        _writer.WriteLine(text);
    }

    /// <summary>Освобождает ресурсы и закрывает поток файла</summary>
    public void Dispose()
    {
        if (!_disposed)
        {
            _writer.Dispose();
            _disposed = true;
            Console.WriteLine("  [Dispose] Файл успешно закрыт.");
        }
    }
}

/// <summary>
/// Задание 31: IDisposable + using
/// </summary>
public class Task31_JsonXmlSerialization : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "IDisposable + using";

    /// <summary>Описание задания</summary>
    public string Description => "Реализовать IDisposable для класса FileWriter и показать работу блока using и using-декларации.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Класс FileWriter с полем StreamWriter и методом Dispose()",
        "Продемонстрировать использование через классический блок using (...)",
        "Дополнительно: продемонстрировать using-декларацию (C# 8+, using var)"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "IDisposable, Dispose(), using (...), using var";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        string filePath = Path.Combine(Path.GetTempPath(), "task31_disposable.txt");

        Console.WriteLine("1. Запись через классический блок using:");
        using (FileWriter fw = new FileWriter(filePath, false))
        {
            fw.WriteLine("Первая запись через блок using.");
        }

        Console.WriteLine("\n2. Повторная запись через using var (декларация C# 8+):");
        WriteWithUsingVar(filePath);

        Console.WriteLine("\nСодержимое файла после закрытия:");
        Console.WriteLine(File.ReadAllText(filePath));

        File.Delete(filePath);
    }

    private void WriteWithUsingVar(string path)
    {
        using var fw = new FileWriter(path, true);
        fw.WriteLine("Вторая запись через using var.");
    }
}
