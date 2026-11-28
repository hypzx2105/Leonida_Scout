using LeonidaScoutAPI.Models;
using LeonidaScoutAPI.Services;
using Xunit;

namespace LeonidaScoutAPI.Tests.Unit;

public class RegionFinderTests
{
    private static List<Region> GetRegions()
    {
        return new List<Region>
        {
            new Region { Id = 1, Slug = "west", CentreX = -5000, CentreY = 0 },
            new Region { Id = 2, Slug = "middle", CentreX = 0, CentreY = 0 },
            new Region { Id = 3, Slug = "east", CentreX = 5000, CentreY = 0 }
        };
    }

    [Fact]
    public void FindClosest_PointNearACentre_ReturnsThatRegion()
    {
        var region = RegionFinder.FindClosest(GetRegions(), 4000, 300);

        Assert.Equal("east", region.Slug);
    }

    [Fact]
    public void FindClosest_PointOnACentre_ReturnsThatRegion()
    {
        var region = RegionFinder.FindClosest(GetRegions(), 0, 0);

        Assert.Equal("middle", region.Slug);
    }
}
