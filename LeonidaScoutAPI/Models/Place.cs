namespace LeonidaScoutAPI.Models;

public class Place
{
    public int Id { get; set; }

    // id of the landmark in the GTADB file, e.g. "L1"
    public string SourceId { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;
    public string? Area { get; set; }
    public PlaceCategory Category { get; set; }

    // position on the GTADB map
    public double X { get; set; }
    public double Y { get; set; }

    public int RegionId { get; set; }
    public Region? Region { get; set; }
}
