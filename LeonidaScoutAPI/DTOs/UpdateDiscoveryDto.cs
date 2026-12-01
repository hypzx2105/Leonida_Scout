using System.ComponentModel.DataAnnotations;
using LeonidaScoutAPI.Models;
using LeonidaScoutAPI.Validation;

namespace LeonidaScoutAPI.DTOs;

public class UpdateDiscoveryDto
{
    [Required]
    [StringLength(80, MinimumLength = 3)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string Description { get; set; } = string.Empty;

    // nullable so a missing type gives a 400 instead of Secret
    [Required]
    public DiscoveryType? Type { get; set; }

    // roughly the edges of the GTADB map
    [Required]
    [Range(-12000, 5000)]
    public double? X { get; set; }

    [Required]
    [Range(-10000, 10000)]
    public double? Y { get; set; }

    [VideoUrl]
    public string? VideoUrl { get; set; }
}
