namespace LeonidaScoutClient.Models;

public class ProfileModel
{
    public string Username { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime JoinedAt { get; set; }
    public int PostCount { get; set; }
    public int StarsReceived { get; set; }
    public int WantedLevel { get; set; }
    public string Badge { get; set; } = string.Empty;
}
