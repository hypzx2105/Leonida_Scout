namespace LeonidaScoutAPI.Models;

public class Discovery
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public DiscoveryType Type { get; set; }

    // GTADB map coords, same as the places
    public double X { get; set; }
    public double Y { get; set; }

    // path of the uploaded photo
    public string? PhotoUrl { get; set; }
    public string? VideoUrl { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public int AuthorId { get; set; }
    public User? Author { get; set; }

    // worked out from X and Y when it's saved
    public int RegionId { get; set; }
    public Region? Region { get; set; }

    public List<Rating> Ratings { get; set; } = new List<Rating>();
    public List<Completion> Completions { get; set; } = new List<Completion>();
}
