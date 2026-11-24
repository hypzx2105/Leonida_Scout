using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.DTOs;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public DateTime ExpiresAt { get; set; }
    public string Username { get; set; } = string.Empty;
    public UserRole Role { get; set; }
}
