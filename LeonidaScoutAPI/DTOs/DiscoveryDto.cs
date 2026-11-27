using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.DTOs;

public class DiscoveryDto
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DiscoveryType Type { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public string RegionSlug { get; set; } = string.Empty;
    public string RegionName { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public string? VideoUrl { get; set; }
    public string Author { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public double AverageStars { get; set; }
    public int RatingCount { get; set; }
    public bool Verified { get; set; }

    // how many players marked it as done
    public int DoneCount { get; set; }
}
