namespace LeonidaScoutAPI.Models;

public class Region
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Colour { get; set; } = string.Empty;

    // centre point in GTADB coords
    public double CentreX { get; set; }
    public double CentreY { get; set; }

    public List<Place> Places { get; set; } = new List<Place>();
    public List<Discovery> Discoveries { get; set; } = new List<Discovery>();
}
