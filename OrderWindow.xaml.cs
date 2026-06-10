using System.Windows;
using System.Windows.Controls;

namespace RestauracjaWPF;

public partial class OrderWindow : Window
{
    private readonly RestaurantTable _table;
    private readonly Dictionary<string, List<string>> _menu = new()
    {
        { "Przystawki", new List<string> { "Bruschetta - 18 zł", "Zupa pomidorowa - 16 zł", "Sałatka grecka - 22 zł" } },
        { "Dania główne", new List<string> { "Kotlet schabowy - 34 zł", "Makaron carbonara - 32 zł", "Pizza margherita - 30 zł", "Pierś z kurczaka - 36 zł" } },
        { "Napoje", new List<string> { "Woda - 8 zł", "Cola - 10 zł", "Sok pomarańczowy - 12 zł", "Kawa - 11 zł" } },
        { "Desery", new List<string> { "Sernik - 17 zł", "Lody - 15 zł", "Tiramisu - 19 zł" } }
    };

    public OrderWindow(RestaurantTable table)
    {
        InitializeComponent();
        _table = table;
        TitleTextBlock.Text = $"Zamówienie - stolik {_table.Number}";
        LoadMenuCategory("Przystawki");
    }

    private void CategoryComboBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (CategoryComboBox.SelectedItem is ComboBoxItem item)
        {
            string category = item.Content.ToString() ?? "Przystawki";
            LoadMenuCategory(category);
        }
    }

    private void LoadMenuCategory(string category)
    {
        MenuListBox.ItemsSource = _menu.ContainsKey(category) ? _menu[category] : new List<string>();
    }

    private void AddItemButton_Click(object sender, RoutedEventArgs e)
    {
        if (MenuListBox.SelectedItem == null)
        {
            MessageBox.Show("Wybierz pozycję z menu.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        OrderListBox.Items.Add(MenuListBox.SelectedItem.ToString());
    }

    private void RemoveItemButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrderListBox.SelectedItem != null)
            OrderListBox.Items.Remove(OrderListBox.SelectedItem);
    }

    private void ConfirmButton_Click(object sender, RoutedEventArgs e)
    {
        if (OrderListBox.Items.Count == 0)
        {
            MessageBox.Show("Dodaj przynajmniej jedną pozycję do zamówienia.", "Informacja", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        _table.OrderItems.Clear();
        foreach (var item in OrderListBox.Items)
            _table.OrderItems.Add(item?.ToString() ?? string.Empty);

        _table.Status = TableStatus.Occupied;
        DialogResult = true;
        Close();
    }

    private void CancelButton_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
        Close();
    }
}
