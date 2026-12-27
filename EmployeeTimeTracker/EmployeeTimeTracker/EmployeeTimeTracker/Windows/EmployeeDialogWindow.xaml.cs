using System.Windows;
using EmployeeTimeTracker.Data;
using EmployeeTimeTracker.Models;

namespace EmployeeTimeTracker.Windows;

/// <summary>
/// Окно добавления или редактирования сотрудника
/// </summary>
public partial class EmployeeDialogWindow : Window
{
    private readonly Employee? _editingEmployee;

    public EmployeeDialogWindow(Employee? employee)
    {
        InitializeComponent();
        _editingEmployee = employee;

        var departments = DbHelper.GetDepartments();
        DepartmentComboBox.ItemsSource = departments;

        var managers = DbHelper.GetEmployees();
        managers.Insert(0, new Employee { EmployeeId = 0, EmployeeName = "— Без руководителя —" });
        ManagerComboBox.ItemsSource = managers;

        if (_editingEmployee != null)
        {
            HeaderTitleText.Text = "Редактирование сотрудника";
            NameTextBox.Text = _editingEmployee.EmployeeName;
            SalaryTextBox.Text = _editingEmployee.Salary.ToString("F0");
            HireDatePicker.SelectedDate = _editingEmployee.HireDate;
            DepartmentComboBox.SelectedValue = _editingEmployee.DepartmentId;
            ManagerComboBox.SelectedValue = _editingEmployee.ManagerId ?? 0;
        }
        else
        {
            HireDatePicker.SelectedDate = DateTime.Today;
            if (departments.Count > 0) DepartmentComboBox.SelectedIndex = 0;
            ManagerComboBox.SelectedIndex = 0;
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        string name = NameTextBox.Text.Trim();
        if (string.IsNullOrWhiteSpace(name))
        {
            MessageBox.Show("Введите ФИО сотрудника.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (!decimal.TryParse(SalaryTextBox.Text.Trim(), out decimal salary) || salary <= 0)
        {
            MessageBox.Show("Введите корректный оклад (число больше 0).", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (HireDatePicker.SelectedDate == null || DepartmentComboBox.SelectedValue is not int deptId)
        {
            MessageBox.Show("Выберите дату найма и отдел.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        int rawManagerId = ManagerComboBox.SelectedValue is int mId ? mId : 0;
        int? managerId = rawManagerId == 0 ? null : rawManagerId;

        if (_editingEmployee != null && managerId == _editingEmployee.EmployeeId)
        {
            MessageBox.Show("Сотрудник не может быть руководителем сам себе.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (_editingEmployee == null)
            DbHelper.AddEmployee(name, salary, HireDatePicker.SelectedDate.Value, deptId, managerId);
        else
            DbHelper.UpdateEmployee(_editingEmployee.EmployeeId, name, salary, HireDatePicker.SelectedDate.Value, deptId, managerId);

        DialogResult = true;
        Close();
    }

    private void Cancel_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
