using System.IO;
using System.Text.Json;

namespace RestauracjaWPF;

public static class UserService
{
    private static readonly string FilePath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "users.json");

    public static List<User> LoadUsers()
    {
        try
        {
            if (!File.Exists(FilePath))
            {
                var defaultUsers = new List<User>
                {
                    new User { Username = "kelner", Password = "1234", Role = "Kelner" },
                    new User { Username = "manager", Password = "1234", Role = "Manager" }
                };
                SaveUsers(defaultUsers);
                return defaultUsers;
            }

            string json = File.ReadAllText(FilePath);
            return JsonSerializer.Deserialize<List<User>>(json) ?? new List<User>();
        }
        catch
        {
            return new List<User>();
        }
    }

    public static void SaveUsers(List<User> users)
    {
        var options = new JsonSerializerOptions { WriteIndented = true };
        string json = JsonSerializer.Serialize(users, options);
        File.WriteAllText(FilePath, json);
    }

    public static bool Register(string username, string password, string role, out string message)
    {
        var users = LoadUsers();

        if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
        {
            message = "Wpisz login i hasło.";
            return false;
        }

        if (users.Any(u => u.Username.Equals(username, StringComparison.OrdinalIgnoreCase)))
        {
            message = "Taki użytkownik już istnieje.";
            return false;
        }

        users.Add(new User { Username = username.Trim(), Password = password, Role = role });
        SaveUsers(users);
        message = "Konto zostało utworzone.";
        return true;
    }

    public static User? Login(string username, string password)
    {
        var users = LoadUsers();
        return users.FirstOrDefault(u =>
            u.Username.Equals(username, StringComparison.OrdinalIgnoreCase) &&
            u.Password == password);
    }
}
