using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 47: Git rebase -i (сквош коммитов)
/// </summary>
public class Task47_GitRebaseSquash : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Git: rebase -i (сквош коммитов)";

    /// <summary>Описание задания</summary>
    public string Description => "Создать ветку feature/squash-demo, сделать 4 маленьких коммита и объединить их в один.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Создать ветку feature/squash-demo и сделать 4 коммита",
        "Выполнить git rebase -i HEAD~4 и объединить через squash",
        "Сохранить git log --oneline до и после в git-notes.md"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "git rebase -i HEAD~4, squash, git log --oneline";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        Console.WriteLine("Практическое задание выполнено в Git. Логи до и после rebase сохранены в git-notes.md.");
    }
}
