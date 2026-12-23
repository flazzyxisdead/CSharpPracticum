using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// работа с файлами (чтение, запись, подсчёт)
/// </summary>
public class Task30_FileIo : ITask
{
    public string Title => "работа с файлами (File, StreamReader/Writer)";

    public string Description => "записать 5–10 строк в файл, прочитать их обратно и посчитать строки, слова и символы";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "записать 5–10 строк текста в файл (кодировка UTF-8)",
        "прочитать обратно и посчитать количество строк, слов и символов",
        "проверить существование файла (File.Exists) и удалить временный файл в конце"
    };

    /// <summary>подсказка</summary>
    public string Hint => "StreamWriter, StreamReader, File.Exists, File.Delete, Encoding.UTF8";

    /// <summary>зщапуск</summary>
    public void Run()
    {
        string filePath = Path.Combine(Path.GetTempPath(), "practicum_task30_test.txt");

        string[] sampleLines =
        {
            "первая строка тестового файла",
            "вторая строка для проверки кодировки UTF-8",
            "C# — объектно-ориентированный язык программирования",
            "работа с потоками ввода-вывода через StreamWriter и StreamReader",
            "пятая завершающая строка документа"
        };

        // 1. запись в файл
        using (StreamWriter writer = new StreamWriter(filePath, false, Encoding.UTF8))
        {
            foreach (string line in sampleLines)
            {
                writer.WriteLine(line);
            }
        }
        Console.WriteLine($"файл создан: {filePath}");

        // 2. проверка существования и чтение
        if (!File.Exists(filePath))
        {
            Console.WriteLine("ошибка: файл не найден");
            return;
        }

        int lineCount = 0;
        int wordCount = 0;
        int charCount = 0;

        Console.WriteLine("\nсодержимое файла:");
        using (StreamReader reader = new StreamReader(filePath, Encoding.UTF8))
        {
            string? line;
            while ((line = reader.ReadLine()) != null)
            {
                Console.WriteLine($"  {line}");
                lineCount++;
                charCount += line.Length;
                string[] words = line.Split(new[] { ' ', ',', '.', '—', '-' }, StringSplitOptions.RemoveEmptyEntries);
                wordCount += words.Length;
            }
        }

        Console.WriteLine($"\nстатистика: строк = {lineCount}, слов = {wordCount}, символов = {charCount}");

        // 3. очистка временного файла
        File.Delete(filePath);
        Console.WriteLine($"временный файл удалён. существует сейчас: {File.Exists(filePath)}");
    }
}
