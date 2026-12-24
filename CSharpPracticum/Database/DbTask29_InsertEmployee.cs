using Microsoft.Data.SqlClient;

using CSharpPracticum.Common;

namespace CSharpPracticum.Database;

/// <summary>
/// Задание БД 29: Параметризованный INSERT сотрудника
/// </summary>
public class DbTask29_InsertEmployee : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "БД 29: Параметризованный INSERT";

    /// <summary>Описание задания</summary>
    public string Description => "Добавить нового сотрудника в PracticeDB через параметризованный запрос и проверить SELECT.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "Метод AddEmployee(string name, decimal salary, int departmentId)",
        "Параметризованный запрос (@name, @salary, @deptId) без конкатенации",
        "После вставки — SELECT для подтверждения, обработка SqlException (FK violation)"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "SqlCommand.Parameters.AddWithValue, ExecuteNonQuery, SqlException";

    /// <summary>Запуск задания</summary>
    public void Run()
    {
        string? connStr = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
        if (string.IsNullOrWhiteSpace(connStr))
        {
            Console.WriteLine("Ошибка: переменная окружения PRACTICE_DB_CONNECTION не задана!");
            return;
        }

        Console.Write("Введите имя нового сотрудника: ");
        string name = Console.ReadLine()?.Trim() ?? "";
        if (string.IsNullOrWhiteSpace(name))
        {
            Console.WriteLine("Имя не может быть пустым.");
            return;
        }

        decimal salary = (decimal)ConsoleHelper.ReadDouble("Введите зарплату: ");
        int deptId = ConsoleHelper.ReadInt("Введите ID отдела (1–4): ");

        AddEmployee(connStr, name, salary, deptId);
    }

    private void AddEmployee(string connStr, string name, decimal salary, int departmentId)
    {
        try
        {
            using SqlConnection connection = new SqlConnection(connStr);
            connection.Open();

            string insertSql = @"INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId, ManagerId)
                                 VALUES (@name, @salary, GETDATE(), @deptId, NULL)";

            using (SqlCommand cmd = new SqlCommand(insertSql, connection))
            {
                cmd.Parameters.AddWithValue("@name", name);
                cmd.Parameters.AddWithValue("@salary", salary);
                cmd.Parameters.AddWithValue("@deptId", departmentId);

                int rows = cmd.ExecuteNonQuery();
                Console.WriteLine($"\nУспешно добавлено строк: {rows}");
            }

            // Проверка вставки через SELECT
            string selectSql = "SELECT TOP 1 EmployeeId, EmployeeName, Salary, DepartmentId FROM Employees ORDER BY EmployeeId DESC";
            using (SqlCommand selectCmd = new SqlCommand(selectSql, connection))
            using (SqlDataReader reader = selectCmd.ExecuteReader())
            {
                if (reader.Read())
                {
                    Console.WriteLine($"Подтверждение из БД -> ID: {reader.GetInt32(0)}, Имя: {reader.GetString(1)}, Зарплата: {reader.GetDecimal(2):N2}, Отдел: {reader.GetInt32(3)}");
                }
            }
        }
        catch (SqlException ex)
        {
            if (ex.Number == 547)
                Console.WriteLine("Ошибка внешнего ключа (FK violation): отдела с таким ID не существует!");
            else
                Console.WriteLine($"Ошибка SQL Server: {ex.Message}");
        }
    }
}
