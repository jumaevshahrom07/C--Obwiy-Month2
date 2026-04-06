namespace Task3;

public class User
{
    public int Id { get; set; }
    public string? FullName { get; set; }
    public void AddUser(User user)
    {
        string path = @"C:\Users\shahr\OneDrive\Desktop\Oxiron-darsi 2moh\user.txt";
        string text = $"{user.Id}, {user.FullName}\n";
        File.AppendAllText(path, text);
    }
}
