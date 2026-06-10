using System.Windows;

namespace RestauracjaWPF;

public partial class ReservationWindow : Window
{
    private readonly RestaurantTable _table;

    public ReservationWindow(RestaurantTable table)
    {
        InitializeComponent();
        _table = table;
        TitleTextBlock.Text = $"Rezerwacja - stolik {_table.Number}";
        DatePicker.SelectedDate = DateTime.Today;
    }

    private void ConfirmButton_Click(object sender, RoutedEventArgs e)
    {
        if (DatePicker.SelectedDate == null || string.IsNullOrWhiteSpace(TimeTextBox.Text) || string.IsNullOrWhiteSpace(LastNameTextBox.Text))
        {
            MessageBox.Show("Uzupełnij datę, godzinę i nazwisko.", "Błąd", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _table.Status = TableStatus.Reserved;
        _table.ReservationInfo = $"{DatePicker.SelectedDate:dd.MM.yyyy}, godz. {TimeTextBox.Text}, nazwisko: {LastNameTextBox.Text}";
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
