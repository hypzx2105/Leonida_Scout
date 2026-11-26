namespace LeonidaScoutAPI.DTOs;

// one field that failed and why
public class ErrorDetailDto
{
    public string Field { get; set; } = string.Empty;
    public string Issue { get; set; } = string.Empty;
}
