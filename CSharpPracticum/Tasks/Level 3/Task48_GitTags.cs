using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>
/// Задание 48: Git теги (v1.0.0)
/// </summary>
public class Task48_GitTags : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "Git: теги (v1.0.0)";

    /// <summary>Описание задания</summary>
    public string Description => "Поставить аннотированный тег v1.0.0 на стабильный коммит в main и запушить на GitHub.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "git tag -a v1.0.0 -m \"Release v1.0.0\" и git push origin v1.0.0",
        "Сохранить вывод git tag и git show v1.0.0 в git-notes.md"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "git tag -a, git push origin v1.0.0, git show v1.0.0";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        Console.WriteLine("Релизный тег v1.0.0 создан на ветке main. Вывод git show сохранён в git-notes.md.");
    }
}
