using LeonidaScoutAPI.Services;

namespace LeonidaScoutAPI.Tests.Unit;

public class ReputationTests
{
    [Fact]
    public void WantedLevel_NoStars_IsZero()
    {
        Assert.Equal(0, Reputation.GetWantedLevel(0));
    }

    [Fact]
    public void WantedLevel_TenStars_IsTwo()
    {
        Assert.Equal(2, Reputation.GetWantedLevel(10));
    }

    [Fact]
    public void Badge_FivePosts_IsScout()
    {
        Assert.Equal("Scout", Reputation.GetBadge(5));
    }
}
