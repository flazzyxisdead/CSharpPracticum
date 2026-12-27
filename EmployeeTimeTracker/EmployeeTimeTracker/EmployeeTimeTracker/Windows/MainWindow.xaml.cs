using System.IO;
using System.Text;
using System.Text.Json;
using System.Windows;
using Microsoft.Win32;
using EmployeeTimeTracker.Data;
using EmployeeTimeTracker.Models;
using EmployeeTimeTracker.Windows;

namespace EmployeeTimeTracker.Windows;

/// <summary>
/// Модель строки сводного отчёта по отделам
/// </summary>
public class DepartmentReportRow
{
    public string DepartmentName { get; set; } = "";
    public int EmployeesCount { get; set; }
    public decimal TotalSalary { get; set; }
    public decimal AverageSalary { get; set; }
    public int TotalHours { get; set; }
}

/// <summary>
/// Главное окно приложения
/// </summary>
public partial class MainWindow : Window
{
    private readonly User _currentUser;
    private List<Employee> _allEmployees = new List<Employee>();
    private List<DepartmentReportRow> _reportRows = new List<DepartmentReportRow>();

    public MainWindow(User user)
    {
        InitializeComponent();
        _currentUser = user;

        CurrentUserText.Text = _currentUser.FullName;
        RoleBadgeText.Text = _currentUser.IsAdmin ? "Роль: Администратор" : "Роль: Менеджер";

        // Разграничение прав: менеджер не может добавлять/удалять сотрудников и создавать проекты
        if (!_currentUser.IsAdmin)
        {
            AdminEmployeeButtonsPanel.Visibility = Visibility.Collapsed;
            AdminManageTab.Visibility = Visibility.Collapsed;
            AdminNewProjectPanel.Visibility = Visibility.Collapsed;
        }

        LoadAllData();
        DepartmentsGrid.ItemsSource = DbHelper.GetDepartments();
        UsersGrid.ItemsSource = DbHelper.GetUsers();
    }

    private void LoadAllData()
    {
        try
        {
            // 1. Отделы для фильтра
            List<Department> departments = DbHelper.GetDepartments();
            departments.Insert(0, new Department { DepartmentId = 0, DepartmentName = "Все отделы" });
            DepartmentFilterComboBox.ItemsSource = departments;
            DepartmentFilterComboBox.SelectedIndex = 0;

            // 2. Сотрудники
            _allEmployees = DbHelper.GetEmployees();
            ApplyEmployeeFilters();

            // 3. Списки для назначения на проекты
            AssignEmployeeComboBox.ItemsSource = _allEmployees;
            if (_allEmployees.Count > 0) AssignEmployeeComboBox.SelectedIndex = 0;

            List<Project> projects = DbHelper.GetProjects();
            AssignProjectComboBox.ItemsSource = projects;
            if (projects.Count > 0) AssignProjectComboBox.SelectedIndex = 0;

            // 4. Таблица назначений
            List<ProjectAssignment> assignments = DbHelper.GetAssignments();
            AssignmentsGrid.ItemsSource = assignments;

            // 5. Сводный отчёт по отделам через LINQ
            _reportRows = _allEmployees
                .GroupBy(e => e.DepartmentName)
                .Select(g => new DepartmentReportRow
                {
                    DepartmentName = g.Key,
                    EmployeesCount = g.Count(),
                    TotalSalary = g.Sum(x => x.Salary),
                    AverageSalary = g.Average(x => x.Salary),
                    TotalHours = g.Sum(x => x.TotalHours)
                })
                .OrderByDescending(r => r.TotalHours)
                .ToList();
            ReportGrid.ItemsSource = _reportRows;
            DepartmentsGrid.ItemsSource = DbHelper.GetDepartments();
            UsersGrid.ItemsSource = DbHelper.GetUsers();

            // 6. Статус-бар
            int totalHours = _allEmployees.Sum(e => e.TotalHours);
            int freeEmployees = _allEmployees.Count(e => e.HasNoProjects);
            StatusBarText.Text = $"Всего сотрудников: {_allEmployees.Count} | Без проектов (выделены красным): {freeEmployees} | Суммарно часов на проектах: {totalHours}";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка загрузки данных: {ex.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void ApplyEmployeeFilters()
    {
        if (_allEmployees == null || EmployeesGrid == null) return;

        string search = SearchTextBox?.Text.Trim().ToLower() ?? "";
        int selectedDeptId = DepartmentFilterComboBox?.SelectedValue is int id ? id : 0;
        bool onlyWithoutProjects = WithoutProjectsCheckBox?.IsChecked == true;

        var filtered = _allEmployees.Where(e =>
            (string.IsNullOrEmpty(search) || e.EmployeeName.ToLower().Contains(search)) &&
            (selectedDeptId == 0 || e.DepartmentId == selectedDeptId) &&
            (!onlyWithoutProjects || e.HasNoProjects)
        ).ToList();

        EmployeesGrid.ItemsSource = filtered;
    }

    private void FilterChanged(object sender, EventArgs e) => ApplyEmployeeFilters();
    private void AddEmployee_Click(object sender, RoutedEventArgs e)
    {
        EmployeeDialogWindow dialog = new EmployeeDialogWindow(null);
        if (dialog.ShowDialog() == true) LoadAllData();
    }

    private void EditEmployee_Click(object sender, RoutedEventArgs e)
    {
        if (EmployeesGrid.SelectedItem is not Employee selected)
        {
            MessageBox.Show("Выберите сотрудника в таблице для редактирования.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        EmployeeDialogWindow dialog = new EmployeeDialogWindow(selected);
        if (dialog.ShowDialog() == true) LoadAllData();
    }

    private void DeleteEmployee_Click(object sender, RoutedEventArgs e)
    {
        if (EmployeesGrid.SelectedItem is not Employee selected)
        {
            MessageBox.Show("Выберите сотрудника в таблице для удаления.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var confirm = MessageBox.Show($"Удалить сотрудника «{selected.EmployeeName}»?", "Подтверждение", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (confirm == MessageBoxResult.Yes)
        {
            DbHelper.DeleteEmployee(selected.EmployeeId);
            LoadAllData();
        }
    }

    private void SaveAssignment_Click(object sender, RoutedEventArgs e)
    {
        if (AssignEmployeeComboBox.SelectedValue is not int empId || AssignProjectComboBox.SelectedValue is not int projId)
        {
            MessageBox.Show("Выберите сотрудника и проект.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!int.TryParse(AssignHoursTextBox.Text.Trim(), out int hours) || hours <= 0)
        {
            MessageBox.Show("Введите корректное количество часов (больше 0).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DbHelper.SaveAssignment(empId, projId, hours);
        LoadAllData();
        MessageBox.Show("Назначение часов успешно сохранено!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void DeleteAssignment_Click(object sender, RoutedEventArgs e)
    {
        if (AssignmentsGrid.SelectedItem is not ProjectAssignment selected)
        {
            MessageBox.Show("Выберите строку в таблице назначений справа.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        DbHelper.DeleteAssignment(selected.EmployeeId, selected.ProjectId);
        LoadAllData();
    }

    private void AddProject_Click(object sender, RoutedEventArgs e)
    {
        string name = NewProjectNameTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Введите название нового проекта.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DbHelper.AddProject(name, DateTime.Today);
        NewProjectNameTextBox.Clear();
        LoadAllData();
        MessageBox.Show($"Проект «{name}» добавлен!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void ExportCsv_Click(object sender, RoutedEventArgs e)
    {
        SaveFileDialog sfd = new SaveFileDialog { Filter = "CSV файл (*.csv)|*.csv", FileName = "DepartmentReport.csv" };
        if (sfd.ShowDialog() == true)
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine("Отдел;Сотрудников;Фонд оплаты;Средний оклад;Часов на проектах");
            foreach (var r in _reportRows)
            {
                sb.AppendLine($"{r.DepartmentName};{r.EmployeesCount};{r.TotalSalary:F2};{r.AverageSalary:F2};{r.TotalHours}");
            }
            File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
            MessageBox.Show("Отчёт успешно сохранён в CSV!", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void ExportJson_Click(object sender, RoutedEventArgs e)
    {
        SaveFileDialog sfd = new SaveFileDialog { Filter = "JSON файл (*.json)|*.json", FileName = "DepartmentReport.json" };
        if (sfd.ShowDialog() == true)
        {
            var options = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping
            };
            File.WriteAllText(sfd.FileName, JsonSerializer.Serialize(_reportRows, options), Encoding.UTF8);
            MessageBox.Show("Отчёт успешно сохранён в JSON!", "Экспорт", MessageBoxButton.OK, MessageBoxImage.Information);
        }
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        LoginWindow loginWindow = new LoginWindow();
        loginWindow.Show();
        this.Close();
    }
    private void AddDepartment_Click(object sender, RoutedEventArgs e)
    {
        string name = NewDeptNameTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Введите название нового отдела.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        DbHelper.AddDepartment(name);
        NewDeptNameTextBox.Clear();
        DepartmentsGrid.ItemsSource = null;
        LoadAllData();
        MessageBox.Show($"Отдел «{name}» успешно добавлен!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
    }

    private void AddUser_Click(object sender, RoutedEventArgs e)
    {
        string fullName = NewUserFullNameTextBox.Text.Trim();
        string login = NewUserLoginTextBox.Text.Trim();
        string pass = NewUserPassTextBox.Text.Trim();
        string role = (NewUserRoleComboBox.SelectedItem as System.Windows.Controls.ComboBoxItem)?.Content?.ToString() ?? "Manager";

        if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(pass))
        {
            MessageBox.Show("Заполните ФИО, логин и пароль нового пользователя.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        try
        {
            DbHelper.AddUser(login, pass, fullName, role);
            NewUserFullNameTextBox.Clear();
            NewUserLoginTextBox.Clear();
            NewUserPassTextBox.Clear();
            UsersGrid.ItemsSource = null;
            LoadAllData();
            MessageBox.Show($"Пользователь «{login}» ({role}) создан!", "Готово", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Не удалось создать пользователя:\n{ex.Message}", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
