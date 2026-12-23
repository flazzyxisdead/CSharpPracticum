using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

public class Task01_HelloWorld : ITask
{
    public string Title => "hello, world + текущая дата";

    public string Description => "вывести приветствие и текущую дату в формате dd.MM.yyyy.";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "использовать Console.WriteLine",
        "дату получить через DateTime.Now, отформатировать как dd.MM.yyyy",
        "вывести две строки: приветствие и дату"
    };

    /// <summary>подсказка</summary>
    public string Hint => "System.Console, System.DateTime.ToString(\"dd.MM.yyyy\")";

    /// <summary>запуск</summary>
    public void Run()
    {
        Console.WriteLine("hello, world!");
        Console.WriteLine(DateTime.Now.ToString("dd.MM.yyyy"));
    }
}
