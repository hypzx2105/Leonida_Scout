using System.ComponentModel.DataAnnotations;
using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.DTOs;

// filters for GET /places
public class PlaceQueryDto
{
    // region slug like vice-city
    public string? Region { get; set; }

    public PlaceCategory? Category { get; set; }

    // search by name
    public string? Search { get; set; }

    [Range(1, 500)]
    public int Limit { get; set; } = 50;

    [Range(0, int.MaxValue)]
    public int Offset { get; set; } = 0;
}
