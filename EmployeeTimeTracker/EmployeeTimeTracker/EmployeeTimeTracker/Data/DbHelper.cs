using System.IO;
using Microsoft.Data.SqlClient;
using EmployeeTimeTracker.Models;

namespace EmployeeTimeTracker.Data;

/// <summary>
/// Класс для работы с базой данных PracticeDB (с автосозданием БД на любом ПК)
/// </summary>
public static class DbHelper
{
    private static readonly string ConfigFilePath = Path.Combine(AppContext.BaseDirectory, "dbconfig.txt");
    private static readonly string DefaultServer = @".\SQLEXPRESS";

    /// <summary>Получение актуальной строки подключения к PracticeDB</summary>
    public static string ConnectionString
    {
        get
        {
            string server = DefaultServer;
            if (File.Exists(ConfigFilePath))
            {
                string saved = File.ReadAllText(ConfigFilePath).Trim();
                if (!string.IsNullOrWhiteSpace(saved))
                    server = saved;
            }
            else
            {
                File.WriteAllText(ConfigFilePath, DefaultServer);
            }

            return $@"Server={server};Database=PracticeDB;Trusted_Connection=True;TrustServerCertificate=True;";
        }
    }

    /// <summary>Автосоздание БД PracticeDB и таблиц при первом запуске на новом ПК</summary>
    public static void EnsureDatabaseCreated()
    {
        string server = File.Exists(ConfigFilePath) ? File.ReadAllText(ConfigFilePath).Trim() : DefaultServer;
        string masterConnStr = $@"Server={server};Database=master;Trusted_Connection=True;TrustServerCertificate=True;";

        using (SqlConnection masterConn = new SqlConnection(masterConnStr))
        {
            masterConn.Open();
            using SqlCommand checkCmd = new SqlCommand("SELECT DB_ID('PracticeDB')", masterConn);
            object? dbId = checkCmd.ExecuteScalar();

            if (dbId == DBNull.Value || dbId == null)
            {
                using SqlCommand createDbCmd = new SqlCommand("CREATE DATABASE PracticeDB;", masterConn);
                createDbCmd.ExecuteNonQuery();
            }
        }

        using (SqlConnection conn = new SqlConnection(ConnectionString))
        {
            conn.Open();
            string createTablesSql = @"
                IF OBJECT_ID('Departments', 'U') IS NULL
                BEGIN
                    CREATE TABLE Departments (
                        DepartmentId INT PRIMARY KEY IDENTITY(1,1),
                        DepartmentName NVARCHAR(100) NOT NULL
                    );
                    INSERT INTO Departments (DepartmentName) VALUES
                        (N'Разработка'), (N'Аналитика'), (N'Тестирование'), (N'Менеджмент');
                END

                IF OBJECT_ID('Employees', 'U') IS NULL
                BEGIN
                    CREATE TABLE Employees (
                        EmployeeId INT PRIMARY KEY IDENTITY(1,1),
                        EmployeeName NVARCHAR(100) NOT NULL,
                        Salary DECIMAL(10,2) NOT NULL,
                        HireDate DATE NOT NULL,
                        DepartmentId INT NOT NULL,
                        ManagerId INT NULL,
                        CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentId) REFERENCES Departments(DepartmentId),
                        CONSTRAINT FK_Employees_Manager FOREIGN KEY (ManagerId) REFERENCES Employees(EmployeeId)
                    );
                    INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId, ManagerId) VALUES
                        (N'Анна Иванова', 65000, '2020-03-15', 1, NULL),
                        (N'Пётр Сидоров', 72000, '2019-07-01', 1, NULL),
                        (N'Мария Кузнецова', 55000, '2021-11-20', 1, NULL),
                        (N'Иван Петров', 48000, '2023-02-10', 1, NULL),
                        (N'Ольга Смирнова', 61000, '2020-09-05', 2, NULL),
                        (N'Дмитрий Орлов', 58000, '2022-04-18', 2, NULL),
                        (N'Елена Волкова', 52000, '2023-06-01', 2, NULL),
                        (N'Сергей Морозов', 45000, '2021-12-12', 3, NULL),
                        (N'Наталья Соколова', 43000, '2024-01-15', 3, NULL),
                        (N'Алексей Лебедев', 90000, '2018-05-25', 4, NULL);

                    UPDATE Employees SET ManagerId = 1 WHERE EmployeeId = 4;
                    UPDATE Employees SET ManagerId = 2 WHERE EmployeeId = 3;
                    UPDATE Employees SET ManagerId = 5 WHERE EmployeeId = 6;
                    UPDATE Employees SET ManagerId = 10 WHERE EmployeeId = 9;
                END

                IF OBJECT_ID('Projects', 'U') IS NULL
                BEGIN
                    CREATE TABLE Projects (
                        ProjectId INT PRIMARY KEY IDENTITY(1,1),
                        ProjectName NVARCHAR(100) NOT NULL,
                        StartDate DATE NOT NULL
                    );
                    INSERT INTO Projects (ProjectName, StartDate) VALUES
                        (N'CRM System', '2023-01-10'), (N'Mobile App', '2023-05-01'),
                        (N'Data Warehouse', '2022-11-20'), (N'AI Assistant', '2024-02-01'),
                        (N'Legacy Refactor', '2021-06-15');
                END

                IF OBJECT_ID('EmployeeProjects', 'U') IS NULL
                BEGIN
                    CREATE TABLE EmployeeProjects (
                        EmployeeId INT NOT NULL,
                        ProjectId INT NOT NULL,
                        Hours INT NOT NULL DEFAULT 0,
                        CONSTRAINT PK_EmployeeProjects PRIMARY KEY (EmployeeId, ProjectId),
                        CONSTRAINT FK_EP_Employees FOREIGN KEY (EmployeeId) REFERENCES Employees(EmployeeId),
                        CONSTRAINT FK_EP_Projects FOREIGN KEY (ProjectId) REFERENCES Projects(ProjectId)
                    );
                    INSERT INTO EmployeeProjects (EmployeeId, ProjectId, Hours) VALUES
                        (1, 1, 120), (1, 3, 80), (2, 1, 150), (2, 4, 60),
                        (3, 2, 100), (4, 2, 90), (4, 5, 40), (5, 3, 110),
                        (6, 3, 70), (6, 4, 50), (7, 2, 95), (8, 5, 130),
                        (10, 4, 200), (10, 1, 30);
                END

                IF OBJECT_ID('Users', 'U') IS NULL
                BEGIN
                    CREATE TABLE Users (
                        UserId INT PRIMARY KEY IDENTITY(1,1),
                        Login NVARCHAR(50) NOT NULL UNIQUE,
                        Password NVARCHAR(50) NOT NULL,
                        FullName NVARCHAR(100) NOT NULL,
                        Role NVARCHAR(20) NOT NULL
                    );
                    INSERT INTO Users (Login, Password, FullName, Role) VALUES
                        (N'admin', N'admin', N'Лебедев Алексей (Администратор)', N'Admin'),
                        (N'manager', N'manager', N'Иванова Анна (Менеджер)', N'Manager');
                END";

            using SqlCommand cmd = new SqlCommand(createTablesSql, conn);
            cmd.ExecuteNonQuery();
        }
    }
    /// <summary>Проверка логина и пароля пользователя</summary>
    public static User? Authenticate(string login, string password)
    {
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        string sql = "SELECT UserId, Login, Password, FullName, Role FROM Users WHERE Login = @login AND Password = @pass";
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@login", login);
        cmd.Parameters.AddWithValue("@pass", password);

        using SqlDataReader reader = cmd.ExecuteReader();
        if (reader.Read())
        {
            return new User
            {
                UserId = reader.GetInt32(0),
                Login = reader.GetString(1),
                Password = reader.GetString(2),
                FullName = reader.GetString(3),
                Role = reader.GetString(4)
            };
        }
        return null;
    }

    /// <summary>Получить список всех отделов</summary>
    public static List<Department> GetDepartments()
    {
        List<Department> list = new List<Department>();
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        string sql = "SELECT DepartmentId, DepartmentName FROM Departments ORDER BY DepartmentId";
        using SqlCommand cmd = new SqlCommand(sql, conn);
        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new Department
            {
                DepartmentId = reader.GetInt32(0),
                DepartmentName = reader.GetString(1)
            });
        }
        return list;
    }

    /// <summary>Получить всех сотрудников с отделом, руководителем и сводкой по проектам</summary>
    public static List<Employee> GetEmployees()
    {
        List<Employee> list = new List<Employee>();
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        string sql = @"
            SELECT e.EmployeeId, e.EmployeeName, e.Salary, e.HireDate, e.DepartmentId, d.DepartmentName,
                   e.ManagerId, ISNULL(m.EmployeeName, N'—') AS ManagerName,
                   COUNT(ep.ProjectId) AS ProjectsCount, ISNULL(SUM(ep.Hours), 0) AS TotalHours
            FROM Employees e
            INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
            LEFT JOIN Employees m ON e.ManagerId = m.EmployeeId
            LEFT JOIN EmployeeProjects ep ON e.EmployeeId = ep.EmployeeId
            GROUP BY e.EmployeeId, e.EmployeeName, e.Salary, e.HireDate, e.DepartmentId, d.DepartmentName, e.ManagerId, m.EmployeeName
            ORDER BY e.EmployeeId";

        using SqlCommand cmd = new SqlCommand(sql, conn);
        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new Employee
            {
                EmployeeId = reader.GetInt32(0),
                EmployeeName = reader.GetString(1),
                Salary = reader.GetDecimal(2),
                HireDate = reader.GetDateTime(3),
                DepartmentId = reader.GetInt32(4),
                DepartmentName = reader.GetString(5),
                ManagerId = reader.IsDBNull(6) ? null : reader.GetInt32(6),
                ManagerName = reader.GetString(7),
                ProjectsCount = reader.GetInt32(8),
                TotalHours = reader.GetInt32(9)
            });
        }
        return list;
    }

    /// <summary>Добавить нового сотрудника</summary>
    public static void AddEmployee(string name, decimal salary, DateTime hireDate, int departmentId, int? managerId)
    {
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        string sql = @"INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId, ManagerId)
                       VALUES (@name, @salary, @hireDate, @deptId, @managerId)";
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@salary", salary);
        cmd.Parameters.AddWithValue("@hireDate", hireDate.Date);
        cmd.Parameters.AddWithValue("@deptId", departmentId);
        cmd.Parameters.AddWithValue("@managerId", (object?)managerId ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }
    /// <summary>Обновить данные сотрудника</summary>
    public static void UpdateEmployee(int id, string name, decimal salary, DateTime hireDate, int departmentId, int? managerId)
    {
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        string sql = @"UPDATE Employees 
                       SET EmployeeName = @name, Salary = @salary, HireDate = @hireDate, DepartmentId = @deptId, ManagerId = @managerId
                       WHERE EmployeeId = @id";
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@id", id);
        cmd.Parameters.AddWithValue("@name", name);
        cmd.Parameters.AddWithValue("@salary", salary);
        cmd.Parameters.AddWithValue("@hireDate", hireDate.Date);
        cmd.Parameters.AddWithValue("@deptId", departmentId);
        cmd.Parameters.AddWithValue("@managerId", (object?)managerId ?? DBNull.Value);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Удалить сотрудника</summary>
    public static void DeleteEmployee(int id)
    {
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        using SqlCommand cmd1 = new SqlCommand("DELETE FROM EmployeeProjects WHERE EmployeeId = @id", conn);
        cmd1.Parameters.AddWithValue("@id", id);
        cmd1.ExecuteNonQuery();

        using SqlCommand cmd2 = new SqlCommand("UPDATE Employees SET ManagerId = NULL WHERE ManagerId = @id", conn);
        cmd2.Parameters.AddWithValue("@id", id);
        cmd2.ExecuteNonQuery();

        using SqlCommand cmd3 = new SqlCommand("DELETE FROM Employees WHERE EmployeeId = @id", conn);
        cmd3.Parameters.AddWithValue("@id", id);
        cmd3.ExecuteNonQuery();
    }

    /// <summary>Получить все проекты</summary>
    public static List<Project> GetProjects()
    {
        List<Project> list = new List<Project>();
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        string sql = "SELECT ProjectId, ProjectName, StartDate FROM Projects ORDER BY ProjectId";
        using SqlCommand cmd = new SqlCommand(sql, conn);
        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new Project
            {
                ProjectId = reader.GetInt32(0),
                ProjectName = reader.GetString(1),
                StartDate = reader.GetDateTime(2)
            });
        }
        return list;
    }

    /// <summary>Добавить новый проект</summary>
    public static void AddProject(string projectName, DateTime startDate)
    {
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        string sql = "INSERT INTO Projects (ProjectName, StartDate) VALUES (@name, @date)";
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@name", projectName);
        cmd.Parameters.AddWithValue("@date", startDate.Date);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Получить все назначения часов на проекты</summary>
    public static List<ProjectAssignment> GetAssignments()
    {
        List<ProjectAssignment> list = new List<ProjectAssignment>();
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        string sql = @"
            SELECT ep.EmployeeId, e.EmployeeName, d.DepartmentName, ep.ProjectId, p.ProjectName, ep.Hours
            FROM EmployeeProjects ep
            INNER JOIN Employees e ON ep.EmployeeId = e.EmployeeId
            INNER JOIN Departments d ON e.DepartmentId = d.DepartmentId
            INNER JOIN Projects p ON ep.ProjectId = p.ProjectId
            ORDER BY p.ProjectName, e.EmployeeName";

        using SqlCommand cmd = new SqlCommand(sql, conn);
        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new ProjectAssignment
            {
                EmployeeId = reader.GetInt32(0),
                EmployeeName = reader.GetString(1),
                DepartmentName = reader.GetString(2),
                ProjectId = reader.GetInt32(3),
                ProjectName = reader.GetString(4),
                Hours = reader.GetInt32(5)
            });
        }
        return list;
    }

    /// <summary>Назначить или обновить часы сотрудника на проекте</summary>
    public static void SaveAssignment(int employeeId, int projectId, int hours)
    {
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        string checkSql = "SELECT COUNT(*) FROM EmployeeProjects WHERE EmployeeId = @empId AND ProjectId = @projId";
        using SqlCommand checkCmd = new SqlCommand(checkSql, conn);
        checkCmd.Parameters.AddWithValue("@empId", employeeId);
        checkCmd.Parameters.AddWithValue("@projId", projectId);
        int exists = (int)checkCmd.ExecuteScalar();

        string sql = exists > 0
            ? "UPDATE EmployeeProjects SET Hours = @hours WHERE EmployeeId = @empId AND ProjectId = @projId"
            : "INSERT INTO EmployeeProjects (EmployeeId, ProjectId, Hours) VALUES (@empId, @projId, @hours)";

        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@empId", employeeId);
        cmd.Parameters.AddWithValue("@projId", projectId);
        cmd.Parameters.AddWithValue("@hours", hours);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Удалить назначение с проекта</summary>
    public static void DeleteAssignment(int employeeId, int projectId)
    {
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        string sql = "DELETE FROM EmployeeProjects WHERE EmployeeId = @empId AND ProjectId = @projId";
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@empId", employeeId);
        cmd.Parameters.AddWithValue("@projId", projectId);
        cmd.ExecuteNonQuery();
    }
    /// <summary>Добавить новый отдел</summary>
    public static void AddDepartment(string departmentName)
    {
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        using SqlCommand cmd = new SqlCommand("INSERT INTO Departments (DepartmentName) VALUES (@name)", conn);
        cmd.Parameters.AddWithValue("@name", departmentName);
        cmd.ExecuteNonQuery();
    }

    /// <summary>Получить всех пользователей системы</summary>
    public static List<User> GetUsers()
    {
        List<User> list = new List<User>();
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        using SqlCommand cmd = new SqlCommand("SELECT UserId, Login, Password, FullName, Role FROM Users ORDER BY UserId", conn);
        using SqlDataReader reader = cmd.ExecuteReader();

        while (reader.Read())
        {
            list.Add(new User
            {
                UserId = reader.GetInt32(0),
                Login = reader.GetString(1),
                Password = reader.GetString(2),
                FullName = reader.GetString(3),
                Role = reader.GetString(4)
            });
        }
        return list;
    }

    /// <summary>Добавить нового пользователя системы</summary>
    public static void AddUser(string login, string password, string fullName, string role)
    {
        using SqlConnection conn = new SqlConnection(ConnectionString);
        conn.Open();

        string sql = "INSERT INTO Users (Login, Password, FullName, Role) VALUES (@login, @pass, @name, @role)";
        using SqlCommand cmd = new SqlCommand(sql, conn);
        cmd.Parameters.AddWithValue("@login", login);
        cmd.Parameters.AddWithValue("@pass", password);
        cmd.Parameters.AddWithValue("@name", fullName);
        cmd.Parameters.AddWithValue("@role", role);
        cmd.ExecuteNonQuery();
    }
}
