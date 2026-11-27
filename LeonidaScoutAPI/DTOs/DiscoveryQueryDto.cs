using System.ComponentModel.DataAnnotations;
using LeonidaScoutAPI.Models;

namespace LeonidaScoutAPI.DTOs;

// filters for the feed
public class DiscoveryQueryDto
{
    // region slug like vice-city
    public string? Region { get; set; }

    public DiscoveryType? Type { get; set; }

    // username
    public string? Author { get; set; }

    // search by title
    public string? Search { get; set; }

    // newest first by default, the other options are in DiscoverySorts
    public string Sort { get; set; } = "-createdAt";

    [Range(1, 50)]
    public int Limit { get; set; } = 20;

    [Range(0, int.MaxValue)]
    public int Offset { get; set; } = 0;
}
