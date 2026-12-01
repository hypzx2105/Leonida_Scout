using System.ComponentModel.DataAnnotations;

namespace LeonidaScoutAPI.DTOs;

public class CreateApiKeyDto
{
    [Required]
    [StringLength(50, MinimumLength = 1)]
    public string Name { get; set; } = string.Empty;
}
