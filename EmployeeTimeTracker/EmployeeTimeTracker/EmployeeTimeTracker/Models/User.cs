namespace EmployeeTimeTracker.Models;

/// <summary>
/// Пользователь системы (для авторизации и ролей)
/// </summary>
public class User
{
    public int UserId { get; set; }
    public string Login { get; set; } = "";
    public string Password { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Role { get; set; } = "Manager";

    public bool IsAdmin => Role == "Admin";
}
