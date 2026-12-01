namespace LeonidaScoutClient.Models;

public class RegionProgressModel
{
    public string RegionSlug { get; set; } = string.Empty;
    public string RegionName { get; set; } = string.Empty;
    public int Done { get; set; }
    public int Total { get; set; }
    public int Percent { get; set; }
}
