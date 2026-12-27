namespace EmployeeTimeTracker.Models;

/// <summary>
/// Проект компании
/// </summary>
public class Project
{
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = "";
    public DateTime StartDate { get; set; }
}

/// <summary>
/// Назначение сотрудника на проект и распределённые часы
/// </summary>
public class ProjectAssignment
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = "";
    public string DepartmentName { get; set; } = "";
    public int ProjectId { get; set; }
    public string ProjectName { get; set; } = "";
    public int Hours { get; set; }
}
