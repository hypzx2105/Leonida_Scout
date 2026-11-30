namespace LeonidaScoutClient.Models;

public class DiscoveryModel
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public double X { get; set; }
    public double Y { get; set; }
    public string RegionSlug { get; set; } = string.Empty;
    public string RegionName { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public string? VideoUrl { get; set; }
    public string Author { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public double AverageStars { get; set; }
    public int RatingCount { get; set; }
    public bool Verified { get; set; }
    public int DoneCount { get; set; }

    // the enum comes as EasterEgg so this one is for showing it
    public string TypeName
    {
        get
        {
            if (Type == "EasterEgg")
            {
                return "Easter egg";
            }

            return Type;
        }
    }
}
