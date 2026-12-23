using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 46: Git stash и stash pop
/// </summary>
public class Task46_GitStash : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Git: git stash / stash pop";

    /// <summary>Описание задания</summary>
    public string Description => "Спрятать незакоммиченные изменения через git stash, переключить ветку и восстановить через stash pop.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Внести изменения -> git stash -> проверить git stash list",
        "Переключиться на другую ветку, вернуться -> git stash pop",
        "Сохранить вывод git stash list до и после в git-notes.md"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "git stash, git stash list, git stash pop";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        Console.WriteLine("Практическое задание выполнено в Git. Выводы git stash list сохранены в git-notes.md.");
    }
}
