namespace LeonidaScoutClient.Models;

// what gets sent to POST discoveries, the type goes as text like EasterEgg
public class NewDiscoveryModel
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Type { get; set; } = "Secret";
    public double X { get; set; }
    public double Y { get; set; }
    public string? VideoUrl { get; set; }
}
