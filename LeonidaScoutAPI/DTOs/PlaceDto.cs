using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.DTOs;

public class PlaceDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Area { get; set; }
    public PlaceCategory Category { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public string RegionSlug { get; set; } = string.Empty;
    public string RegionName { get; set; } = string.Empty;
}
