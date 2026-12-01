using LeonidaScoutAPI.Models;
using LeonidaScoutAPI.Sorting;

namespace LeonidaScoutAPI.Tests.Unit;

public class DiscoverySortsTests
{
    [Fact]
    public void Get_UnknownSort_ReturnsNull()
    {
        Assert.Null(DiscoverySorts.Get("random"));
    }

    [Fact]
    public void TopRatedSort_PutsTheHighestAverageFirst()
    {
        var discoveries = new List<Discovery>
        {
            new Discovery { Id = 1, Ratings = new List<Rating> { new Rating { Stars = 2 } } },
            new Discovery { Id = 2, Ratings = new List<Rating> { new Rating { Stars = 5 } } }
        };

        var sorted = new TopRatedSort().Apply(discoveries.AsQueryable()).ToList();

        Assert.Equal(2, sorted[0].Id);
    }
}
