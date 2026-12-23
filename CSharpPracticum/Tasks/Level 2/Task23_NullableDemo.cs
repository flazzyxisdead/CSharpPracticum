using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>
/// профиль юзера с необязательными полями
/// </summary>
public class UserProfile
{
    /// <summary>логин юзера</summary>
    public string Username { get; set; } = "";

    /// <summary>отображаемое имя (может быть нуллом)</summary>
    public string? Nickname { get; set; }

    /// <summary>возраст (может быть нуллом)</summary>
    public int? Age { get; set; }

    /// <summary>город (может быть нуллом)</summary>
    public string? City { get; set; }
}

/// <summary>
/// заданка 23 работа с nullable-типами и операторами ?., ??, ??=
/// </summary>
public class Task23_NullableDemo : ITask
{
    public string Title => "Nullable-типы и операторы ?., ??, ??=";

    public string Description => "продемонстрировать работу с nullable-типами и операторами безопасного доступа";

    /// <summary>требования</summary>
    public string[] Requirements => new[]
    {
        "показать использование int?, string?, операторов ?., ??, ??=",
        "смоделировать профиль с незаполненными полями и безопасно вывести данные"
    };

    /// <summary>подсказка</summary>
    public string Hint => "операторы ?., ??, ??=, свойство HasValue";

    /// <summary>запуск</summary>
    public void Run()
    {
        UserProfile user = new UserProfile
        {
            Username = "student_01",
            Nickname = null,
            Age = null,
            City = "волгоград"
        };

        // юезопасный вызов свойства через ?. и подстановка значения по умолчанию через ??
        int? nickLength = user.Nickname?.Length;
        string displayNick = user.Nickname ?? "аноним";
        string displayAge = user.Age.HasValue ? user.Age.Value.ToString() : "возраст не указан";

        Console.WriteLine($"логин: {user.Username}");
        Console.WriteLine($"никнейм: {displayNick} (длина: {nickLength ?? 0})");
        Console.WriteLine($"возраст: {displayAge}");
        Console.WriteLine($"город: {user.City ?? "не указан"}");

        // присваивание только если значение равно нуллу (оператор ??=)
        user.Nickname ??= "новичок";
        user.City ??= "москва"; // ге сработает, так как сити уже заполнен

        Console.WriteLine($"\nпосле ??= -> никнейм: {user.Nickname}, город: {user.City}");
    }
}
