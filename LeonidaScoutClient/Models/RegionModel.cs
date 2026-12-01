namespace LeonidaScoutClient.Models;

public class RegionModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Colour { get; set; } = string.Empty;
    public double CentreX { get; set; }
    public double CentreY { get; set; }
    public int PlaceCount { get; set; }
}
