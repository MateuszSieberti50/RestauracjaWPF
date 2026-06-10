using System.Windows;

namespace RestauracjaWPF;

public partial class LoginWindow : Window
{
    public LoginWindow()
    {
        InitializeComponent();
        UserService.LoadUsers();
    }

    private void LoginButton_Click(object sender, RoutedEventArgs e)
    {
        var user = UserService.Login(UsernameTextBox.Text, PasswordBox.Password);
        if (user == null)
        {
            MessageBox.Show("Nieprawidłowy login lub hasło.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        if (user.Role == "Manager")
        {
            var managerWindow = new ManagerWindow(user);
            managerWindow.Show();
        }
        else
        {
            var mainWindow = new MainWindow(user);
            mainWindow.Show();
        }

        Close();
    }

    private void RegisterButton_Click(object sender, RoutedEventArgs e)
    {
        var registerWindow = new RegisterWindow();
        registerWindow.Owner = this;
        registerWindow.ShowDialog();
    }
}
