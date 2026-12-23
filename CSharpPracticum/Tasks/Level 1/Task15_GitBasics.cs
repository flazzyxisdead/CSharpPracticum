using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>
/// базовый сценарий работы с Git
/// </summary>
public class Task15_GitBasics : ITask
{
    public string Title => "git: репозиторий → ветка → merge → разрешение конфликта";

    public string Description => "выполнить базовый git-сценарий: ветка, merge, разрешение конфликта и сохранение лога в git-notes.md";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "создать ветку feature/git-basics, внести изменение, закоммитить и влить в основную ветку",
        "смоделировать merge-конфликт в README.md и вручную разрешить его",
        "сохранить вывод git log --graph --oneline --all в git-notes.md"
    };

    /// <summary>подсказка</summary>
    public string Hint => "git checkout -b, git merge, git log --graph --oneline --all";

    /// <summary>запуск</summary>
    public void Run()
    {
        Console.WriteLine("практическое задание по Git выполнено в репозитории");
        Console.WriteLine("отчёт сохранён в корневом файле git-notes.md:\n");

        string path = Path.Combine(AppContext.BaseDirectory, "..", "..", "..", "git-notes.md");
        if (File.Exists(path))
        {
            Console.WriteLine(File.ReadAllText(path));
        }
        else if (File.Exists("git-notes.md"))
        {
            Console.WriteLine(File.ReadAllText("git-notes.md"));
        }
        else
        {
            Console.WriteLine("git-notes.md пока не создан в корне проекта");
        }
    }
}
