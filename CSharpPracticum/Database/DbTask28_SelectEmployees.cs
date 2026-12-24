using Microsoft.Data.SqlClient;

using CSharpPracticum.Common;

namespace CSharpPracticum.Database;

/// <summary>
/// Задание БД 28: Подключение к PracticeDB и SELECT сотрудников
/// </summary>
public class DbTask28_SelectEmployees : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "БД 28: Подключение и SELECT сотрудников";

    /// <summary>Описание задания</summary>
    public string Description => "Асинхронно подключиться к PracticeDB через PRACTICE_DB_CONNECTION и вывести сотрудников.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "NuGet-пакет Microsoft.Data.SqlClient",
        "Строка подключения из переменной окружения PRACTICE_DB_CONNECTION",
        "Асинхронное открытие (OpenAsync), SqlDataReader, обработка SqlException"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "Environment.GetEnvironmentVariable, SqlConnection, OpenAsync, SqlDataReader";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        RunAsync().GetAwaiter().GetResult();
    }

    private async Task RunAsync()
    {
        string? connStr = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
        if (string.IsNullOrWhiteSpace(connStr))
        {
            Console.WriteLine("Ошибка: переменная окружения PRACTICE_DB_CONNECTION не задана!");
            return;
        }

        try
        {
            using SqlConnection connection = new SqlConnection(connStr);
            await connection.OpenAsync();

            string sql = "SELECT EmployeeName, Salary FROM Employees ORDER BY Salary DESC";
            using SqlCommand command = new SqlCommand(sql, connection);
            using SqlDataReader reader = await command.ExecuteReaderAsync();

            Console.WriteLine($"{"Сотрудник",-22} | {"Зарплата",12}");
            Console.WriteLine(new string('-', 37));

            while (await reader.ReadAsync())
            {
                string name = reader.GetString(0);
                decimal salary = reader.GetDecimal(1);
                Console.WriteLine($"{name,-22} | {salary,12:N2}");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Ошибка SQL Server: {ex.Message}");
        }
    }
}
