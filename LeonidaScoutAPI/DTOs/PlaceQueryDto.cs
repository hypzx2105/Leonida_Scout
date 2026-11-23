using System.ComponentModel.DataAnnotations;
using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.DTOs;

// query string options for GET /api/v1/places
public class PlaceQueryDto
{
    // region slug, e.g. vice-city
    public string? Region { get; set; }

    public PlaceCategory? Category { get; set; }

    // part of the place name
    public string? Search { get; set; }

    [Range(1, 500)]
    public int Limit { get; set; } = 50;

    [Range(0, int.MaxValue)]
    public int Offset { get; set; } = 0;
}
