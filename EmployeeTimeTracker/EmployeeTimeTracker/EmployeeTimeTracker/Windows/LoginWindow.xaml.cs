using System.Windows;
using EmployeeTimeTracker.Data;
using EmployeeTimeTracker.Models;

namespace EmployeeTimeTracker.Windows;

/// <summary>
/// Окно авторизации пользователя
/// </summary>
public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        try
        {
            DbHelper.EnsureDatabaseCreated();
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                $"Не удалось подключиться к SQL Server.\nПроверьте имя сервера в файле dbconfig.txt.\n\nДетали: {ex.Message}",
                "Ошибка подключения к БД",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        string login = LoginTextBox.Text.Trim();
        string password = PasswordBox.Password.Trim();

        if (string.IsNullOrEmpty(login) || string.IsNullOrEmpty(password))
        {
            MessageBox.Show("Введите логин и пароль.", "Внимание", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        try
        {
            User? user = DbHelper.Authenticate(login, password);
            if (user == null)
            {
                MessageBox.Show("Неверный логин или пароль!", "Ошибка входа", MessageBoxButton.OK, MessageBoxImage.Error);
                return;
            }

            MainWindow mainWindow = new MainWindow(user);
            mainWindow.Show();
            this.Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при входе: {ex.Message}", "Ошибка БД", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
    private void FillAdmin_Click(object sender, RoutedEventArgs e)
    {
        LoginTextBox.Text = "admin";
        PasswordBox.Password = "admin";
    }

    private void FillManager_Click(object sender, RoutedEventArgs e)
    {
        LoginTextBox.Text = "manager";
        PasswordBox.Password = "manager";
    }

}
