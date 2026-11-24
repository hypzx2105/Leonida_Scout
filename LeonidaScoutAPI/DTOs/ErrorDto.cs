using Microsoft.AspNetCore.WebUtilities;

namespace LeonidaScoutAPI.DTOs;

// error format from the REST best practices slides
public class ErrorDto
{
    public int Status { get; set; }
    public string Error { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public List<ErrorDetailDto> Details { get; set; } = new List<ErrorDetailDto>();

    public static ErrorDto Create(int status, string message)
    {
        return new ErrorDto
        {
            Status = status,
            Error = ReasonPhrases.GetReasonPhrase(status), // e.g. 404 -> "Not Found"
            Message = message
        };
    }
}
