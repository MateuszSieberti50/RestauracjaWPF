using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace RestauracjaWPF;

public partial class MainWindow : Window
{
    private readonly User _currentUser;
    private readonly List<RestaurantTable> _tables = new();

    public MainWindow(User currentUser)
    {
        InitializeComponent();
        _currentUser = currentUser;
        LoggedUserTextBlock.Text = $"Zalogowano jako: {_currentUser.Username} ({_currentUser.Role})";

        for (int i = 1; i <= 9; i++)
            _tables.Add(new RestaurantTable { Number = i });

        RefreshTables();
    }

    private void RefreshTables()
    {
        TablesGrid.Children.Clear();

        foreach (var table in _tables)
        {
            var button = new Button
            {
                Content = GetTableText(table),
                Tag = table,
                Margin = new Thickness(8),
                Height = 120,
                FontSize = 17,
                FontWeight = FontWeights.Bold,
                Foreground = Brushes.White,
                Background = GetStatusBrush(table.Status),
                BorderThickness = new Thickness(0)
            };

            button.Click += Table_LeftClick;
            button.MouseRightButtonUp += Table_RightClick;
            TablesGrid.Children.Add(button);
        }
    }

    private static string GetTableText(RestaurantTable table)
    {
        string status = table.Status switch
        {
            TableStatus.Free => "Wolny",
            TableStatus.Reserved => "Zarezerwowany",
            TableStatus.Occupied => "Zajęty",
            _ => "Nieznany"
        };
        return $"Stolik {table.Number}\n{status}";
    }

    private static Brush GetStatusBrush(TableStatus status)
    {
        return status switch
        {
            TableStatus.Free => new SolidColorBrush(Color.FromRgb(76, 175, 80)),
            TableStatus.Reserved => new SolidColorBrush(Color.FromRgb(251, 140, 0)),
            TableStatus.Occupied => new SolidColorBrush(Color.FromRgb(229, 57, 53)),
            _ => Brushes.Gray
        };
    }

    private void Table_LeftClick(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button || button.Tag is not RestaurantTable table)
            return;

        if (table.Status == TableStatus.Free)
        {
            var orderWindow = new OrderWindow(table);
            orderWindow.Owner = this;
            bool? result = orderWindow.ShowDialog();
            if (result == true)
                RefreshTables();
        }
        else
        {
            ShowTableDetails(table);
        }
    }

    private void Table_RightClick(object sender, MouseButtonEventArgs e)
    {
        if (sender is not Button button || button.Tag is not RestaurantTable table)
            return;

        if (table.Status != TableStatus.Free)
        {
            MessageBox.Show("Rezerwację można dodać tylko na wolnym stoliku.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var reservationWindow = new ReservationWindow(table);
        reservationWindow.Owner = this;
        bool? result = reservationWindow.ShowDialog();
        if (result == true)
            RefreshTables();
    }

    private void ShowTableDetails(RestaurantTable table)
    {
        string details = table.Status == TableStatus.Occupied
            ? "Zamówienie:\n" + string.Join("\n", table.OrderItems)
            : "Rezerwacja:\n" + table.ReservationInfo;

        var answer = MessageBox.Show($"Stolik {table.Number}\n\n{details}\n\nCzy zwolnić stolik?", "Szczegóły stolika", MessageBoxButton.YesNo, MessageBoxImage.Question);
        if (answer == MessageBoxResult.Yes)
        {
            table.Status = TableStatus.Free;
            table.OrderItems.Clear();
            table.ReservationInfo = string.Empty;
            RefreshTables();
        }
    }

    private void LogoutButton_Click(object sender, RoutedEventArgs e)
    {
        var loginWindow = new LoginWindow();
        loginWindow.Show();
        Close();
    }
}
