namespace LeonidaScoutAPI.DTOs;

// one bad field, e.g. { "field": "email", "issue": "..." }
public class ErrorDetailDto
{
    public string Field { get; set; } = string.Empty;
    public string Issue { get; set; } = string.Empty;
}
