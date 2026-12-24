using Microsoft.Data.SqlClient;

using CSharpPracticum.Common;

namespace CSharpPracticum.Database;

/// <summary>
/// Задание БД 30: Мини-отчёт по отделам
/// </summary>
public class DbTask30_DepartmentReport : ITask
{
    /// <summary>Название задания</summary>
    public string Title => "БД 30: Мини-отчёт по отделам";

    /// <summary>Описание задания</summary>
    public string Description => "Вывести сводный отчёт по отделам (количество сотрудников и средняя зарплата) ровной таблицей.";

    /// <summary>Требования</summary>
    public string[] Requirements => new[]
    {
        "LEFT JOIN Departments и Employees с GROUP BY DepartmentName",
        "Вывести ровной таблицей, для NULL подставить 0 или N/A",
        "Обработать пустой результат и SqlException"
    };

    /// <summary>Подсказка</summary>
    public string Hint => "ExecuteReader, reader.IsDBNull, форматирование вывода";

    /// <summary>Запуск задания</summary>
    public void Run()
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
            connection.Open();

            string sql = @"SELECT d.DepartmentName, COUNT(e.EmployeeId) AS EmpCount, AVG(e.Salary) AS AvgSalary
                           FROM Departments d
                           LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId
                           GROUP BY d.DepartmentName";

            using SqlCommand command = new SqlCommand(sql, connection);
            using SqlDataReader reader = command.ExecuteReader();

            if (!reader.HasRows)
            {
                Console.WriteLine("Отделы не найдены (пустой результат).");
                return;
            }

            Console.WriteLine($"{"Отдел",-18} | {"Сотрудников",12} | {"Средняя ЗП",14}");
            Console.WriteLine(new string('-', 50));

            while (reader.Read())
            {
                string deptName = reader.GetString(0);
                int count = reader.GetInt32(1);
                string avgSalary = reader.IsDBNull(2) ? "N/A" : $"{reader.GetDecimal(2):N2}";

                Console.WriteLine($"{deptName,-18} | {count,12} | {avgSalary,14}");
            }
        }
        catch (SqlException ex)
        {
            Console.WriteLine($"Ошибка SQL Server: {ex.Message}");
        }
    }
}
