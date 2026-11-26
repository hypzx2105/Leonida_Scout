namespace LeonidaScoutAPI.Models;

public class Completion
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int DiscoveryId { get; set; }
    public Discovery? Discovery { get; set; }

    public int UserId { get; set; }
    public User? User { get; set; }
}