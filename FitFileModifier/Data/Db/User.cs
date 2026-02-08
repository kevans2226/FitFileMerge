namespace FitFileModifier.Data.Db;

public class User
{
    public string Id { get; set; }
    public string Username { get; set; } = null!;
    public string PasswordHash { get; set; } = null!;
}