namespace LeonidaScoutClient.Models;

public class PlaceModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public double X { get; set; }
    public double Y { get; set; }
    public string RegionSlug { get; set; } = string.Empty;
}
