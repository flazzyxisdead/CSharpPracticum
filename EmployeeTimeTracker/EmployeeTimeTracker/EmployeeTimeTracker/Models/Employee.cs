namespace EmployeeTimeTracker.Models;

/// <summary>
/// Сотрудник компании
/// </summary>
public class Employee
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public decimal Salary { get; set; }
    public DateTime HireDate { get; set; }
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = "";
    public int? ManagerId { get; set; }
    public string ManagerName { get; set; } = "—";
    public int ProjectsCount { get; set; }
    public int TotalHours { get; set; }

    public bool HasNoProjects => ProjectsCount == 0;
}
