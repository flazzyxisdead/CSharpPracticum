using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// Задание 35: Git stash, cherry-pick и revert
/// </summary>
public class Task35_GitAdvanced : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Git: stash, cherry-pick, revert";

    /// <summary>Описание задания</summary>
    public string Description => "Отработать откладывание изменений (git stash), точечный перенос коммита (cherry-pick) и отмену через revert.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Изменить файл без коммита -> git stash -> переключиться на другую ветку -> вернуться -> git stash pop",
        "Создать ветку, сделать 2 коммита и забрать только второй через git cherry-pick",
        "Отменить один коммит через git revert (не git reset)",
        "Зафиксировать команды и выводы в git-notes.md"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "git stash, git stash pop, git cherry-pick <hash>, git revert <hash>";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        Console.WriteLine("Практическое задание по Git выполнено в репозитории.");
        Console.WriteLine("Отчёт дополнен в корневом файле git-notes.md.");
    }
}
