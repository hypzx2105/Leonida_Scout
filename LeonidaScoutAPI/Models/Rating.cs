using SQLitePCL;

namespace LeonidaScoutAPI.Models;

public class Rating
{
    public int Id { get; set; }
    public int Stars { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int DiscoverId { get; set; }
    public Discovery? Discovery { get; set; }
    public int UserId { get; set; }
    public User? User { get; set; }
}