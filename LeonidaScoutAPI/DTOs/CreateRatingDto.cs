using System.ComponentModel.DataAnnotations;

namespace LeonidaScoutAPI.DTOs;

public class CreateRatingDto
{
    // nullable so a missing value gives a 400 instead of 0
    [Required]
    [Range(1, 5)]
    public int? Stars { get; set; }
}
