using LeonidaScoutAPI.Services;
using Xunit;

namespace LeonidaScoutAPI.Tests.Unit;

public class ReputationTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1, 1)]
    [InlineData(9, 1)]
    [InlineData(10, 2)]
    [InlineData(25, 3)]
    [InlineData(50, 4)]
    [InlineData(100, 5)]
    [InlineData(1000, 5)]
    public void GetWantedLevel_ReturnsTheLevelForTheStars(int stars, int expectedLevel)
    {
        Assert.Equal(expectedLevel, Reputation.GetWantedLevel(stars));
    }

    [Theory]
    [InlineData(0, "Tourist")]
    [InlineData(1, "Rookie")]
    [InlineData(4, "Rookie")]
    [InlineData(5, "Scout")]
    [InlineData(15, "Explorer")]
    [InlineData(30, "Legend")]
    public void GetBadge_ReturnsTheBadgeForThePosts(int posts, string expectedBadge)
    {
        Assert.Equal(expectedBadge, Reputation.GetBadge(posts));
    }
}
