using LeonidaScoutAPI.DTOs;
using Xunit;

namespace LeonidaScoutAPI.Tests.Unit;

public class RegionProgressDtoTests
{
    [Theory]
    [InlineData(0, 0, 0)]
    [InlineData(1, 2, 50)]
    [InlineData(1, 3, 33)]
    [InlineData(2, 3, 67)]
    [InlineData(4, 4, 100)]
    public void Percent_IsDoneOverTotal(int done, int total, int expectedPercent)
    {
        var progress = new RegionProgressDto { Done = done, Total = total };

        Assert.Equal(expectedPercent, progress.Percent);
    }
}
