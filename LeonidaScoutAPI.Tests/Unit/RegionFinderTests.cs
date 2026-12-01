using LeonidaScoutAPI.Models;
using LeonidaScoutAPI.Services;

namespace LeonidaScoutAPI.Tests.Unit;

public class RegionFinderTests
{
    [Fact]
    public void FindClosest_ReturnsTheNearestRegion()
    {
        var regions = new List<Region>
        {
            new Region { Slug = "west", CentreX = -5000, CentreY = 0 },
            new Region { Slug = "east", CentreX = 5000, CentreY = 0 }
        };

        var region = RegionFinder.FindClosest(regions, 4000, 300);

        Assert.Equal("east", region.Slug);
    }
}
