namespace LeonidaScoutAPI.Models;

public class ApiKey
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // SHA256 of the key, the real key is only shown once
    public string KeyHash { get; set; } = string.Empty;

    // first few characters so you can tell the keys apart
    public string Prefix { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? LastUsedAt { get; set; }
    public DateTime? RevokedAt { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }
}
