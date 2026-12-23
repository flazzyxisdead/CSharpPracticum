namespace CSharpPracticum.Common;

/// <summary>
/// интер для всех заданий практикума
/// </summary>
public interface ITask
{
    /// <summary>название</summary>
    string Title { get; }

    /// <summary>описалка</summary>
    string Description { get; }

    /// <summary>надобности требования и т.д</summary>
    string[] Requirements { get; }

    /// <summary>подсказки</summary>
    string Hint { get; }
     
    /// <summary>запуск заданки</summary>
    void Run();
}
