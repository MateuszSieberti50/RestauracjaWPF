namespace RestauracjaWPF;

public class User
{
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Role { get; set; } = "Kelner";
}

public enum TableStatus
{
    Free,
    Reserved,
    Occupied
}

public class RestaurantTable
{
    public int Number { get; set; }
    public TableStatus Status { get; set; } = TableStatus.Free;
    public string ReservationInfo { get; set; } = string.Empty;
    public List<string> OrderItems { get; set; } = new();
}
