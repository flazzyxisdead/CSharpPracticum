using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 50: Поиск проблемного коммита через git bisect
/// </summary>
public class Task50_GitBisect : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Git: симуляция bisect (поиск «плохого» коммита)";

    /// <summary>Описание задания</summary>
    public string Description => "Найти намеренно сломанный коммит в истории с помощью бинарного поиска git bisect.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Запустить git bisect start, указать bad и good <hash>",
        "Пройти шаги бисекции, найти плохой коммит и выполнить git bisect reset",
        "Сохранить вывод в git-notes.md"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "git bisect start, git bisect bad, git bisect good, git bisect reset";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        Console.WriteLine("Бинарный поиск плохого коммита выполнен. Вывод git bisect сохранён в git-notes.md.");
    }
}
