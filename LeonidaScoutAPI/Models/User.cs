namespace LeonidaScoutAPI.Models;

public class User
{
    public int Id { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;

    // hashed, never the real password
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Player;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public List<ApiKey> ApiKeys { get; set; } = new List<ApiKey>();
    public List<Discovery> Discoveries { get; set; } = new List<Discovery>();
}
