using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.DTOs;

// public profile, no email
public class ProfileDto
{
    public string Username { get; set; } = string.Empty;
    public UserRole Role { get; set; }
    public DateTime JoinedAt { get; set; }
    public int PostCount { get; set; }
    public int StarsReceived { get; set; }
    public int WantedLevel { get; set; }
    public string Badge { get; set; } = string.Empty;
}
