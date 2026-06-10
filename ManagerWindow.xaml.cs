using System.Windows;

namespace RestauracjaWPF;

public partial class ManagerWindow : Window
{
    private readonly User _currentUser;

    public ManagerWindow(User currentUser)
    {
        InitializeComponent();
        _currentUser = currentUser;
        LoggedUserTextBlock.Text = $"Zalogowano jako: {_currentUser.Username} ({_currentUser.Role})";
    }

    private void WaiterViewButton_Click(object sender, RoutedEventArgs e)
    {
        var mainWindow = new MainWindow(_currentUser);
        mainWindow.Show();
        Close();
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }
}
