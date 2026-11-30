namespace LeonidaScoutClient.Models;

// same shape as the ErrorDto in the API
public class ApiError
{
    public int Status { get; set; }
    public string Message { get; set; } = string.Empty;
    public List<ApiErrorDetail> Details { get; set; } = new List<ApiErrorDetail>();
}
