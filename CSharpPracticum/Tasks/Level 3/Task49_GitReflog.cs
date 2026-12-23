using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 49: Восстановление удалённого коммита через reflog
/// </summary>
public class Task49_GitReflog : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Git: восстановление через reflog";

    /// <summary>Описание задания</summary>
    public string Description => "Удалить коммит через git reset --hard HEAD~1, найти его хеш в reflog и восстановить.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Сделать коммит -> git reset --hard HEAD~1",
        "Найти хеш через git reflog и восстановить через git reset --hard <hash>",
        "Сохранить вывод git reflog и git log --oneline в git-notes.md"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "git reset --hard HEAD~1, git reflog, git reset --hard <hash>";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        Console.WriteLine("Практическое задание выполнено в Git. Выводы reflog и log сохранены в git-notes.md.");
    }
}
