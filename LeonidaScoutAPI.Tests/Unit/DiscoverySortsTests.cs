using LeonidaScoutAPI.Models;
using LeonidaScoutAPI.Sorting;
using Xunit;

namespace LeonidaScoutAPI.Tests.Unit;

public class DiscoverySortsTests
{
    [Fact]
    public void Get_KnownOption_ReturnsTheStrategy()
    {
        Assert.IsType<NewestFirstSort>(DiscoverySorts.Get("-createdAt"));
        Assert.IsType<TopRatedSort>(DiscoverySorts.Get("-rating"));
        Assert.IsType<TrendingSort>(DiscoverySorts.Get("trending"));
    }

    [Fact]
    public void Get_UnknownOption_ReturnsNull()
    {
        Assert.Null(DiscoverySorts.Get("random"));
    }

    [Fact]
    public void TitleSort_OrdersAlphabetically()
    {
        var discoveries = new List<Discovery>
        {
            new Discovery { Id = 1, Title = "Bridge" },
            new Discovery { Id = 2, Title = "Alley" },
            new Discovery { Id = 3, Title = "Canal" }
        };

        var ids = new TitleSort().Apply(discoveries.AsQueryable()).Select(d => d.Id).ToList();

        Assert.Equal(new List<int> { 2, 1, 3 }, ids);
    }

    [Fact]
    public void TopRatedSort_HighestAverageFirstAndNoRatingsLast()
    {
        var discoveries = new List<Discovery>
        {
            new Discovery { Id = 1 },
            new Discovery { Id = 2, Ratings = new List<Rating> { new Rating { Stars = 2 } } },
            new Discovery { Id = 3, Ratings = new List<Rating> { new Rating { Stars = 5 }, new Rating { Stars = 4 } } }
        };

        var ids = new TopRatedSort().Apply(discoveries.AsQueryable()).Select(d => d.Id).ToList();

        Assert.Equal(new List<int> { 3, 2, 1 }, ids);
    }

    [Fact]
    public void TrendingSort_OnlyCountsRatingsFromThisWeek()
    {
        var now = DateTime.UtcNow;

        var oldRatings = new List<Rating>
        {
            new Rating { Stars = 5, CreatedAt = now.AddDays(-30) },
            new Rating { Stars = 5, CreatedAt = now.AddDays(-30) },
            new Rating { Stars = 5, CreatedAt = now.AddDays(-30) }
        };

        var newRatings = new List<Rating>
        {
            new Rating { Stars = 3, CreatedAt = now.AddDays(-1) },
            new Rating { Stars = 4, CreatedAt = now.AddDays(-2) }
        };

        var discoveries = new List<Discovery>
        {
            new Discovery { Id = 1, CreatedAt = now, Ratings = oldRatings },
            new Discovery { Id = 2, CreatedAt = now.AddDays(-10), Ratings = newRatings }
        };

        var ids = new TrendingSort().Apply(discoveries.AsQueryable()).Select(d => d.Id).ToList();

        Assert.Equal(new List<int> { 2, 1 }, ids);
    }
}
