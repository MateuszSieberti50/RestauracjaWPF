using System.Windows;
using System.Windows.Controls;

namespace RestauracjaWPF;

public partial class RegisterWindow : Window
{
    public RegisterWindow()
    {
        InitializeComponent();
    }

    private void CreateAccountButton_Click(object sender, RoutedEventArgs e)
    {
        string role = ((ComboBoxItem)RoleComboBox.SelectedItem).Content.ToString() ?? "Kelner";
        bool success = UserService.Register(UsernameTextBox.Text, PasswordBox.Password, role, out string message);
        MessageBox.Show(message, success ? "Sukces" : "Błąd", MessageBoxButton.OK, success ? MessageBoxImage.Information : MessageBoxImage.Warning);

        if (success)
            Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        Close();
    }
}
