using LeonidaScoutAPI.Validation;

namespace LeonidaScoutAPI.Tests.Unit;

public class VideoUrlAttributeTests
{
    [Fact]
    public void YouTubeLink_IsValid()
    {
        var attribute = new VideoUrlAttribute();

        Assert.True(attribute.IsValid("https://youtu.be/abc123"));
    }

    [Fact]
    public void OtherSite_IsNotValid()
    {
        var attribute = new VideoUrlAttribute();

        Assert.False(attribute.IsValid("https://vimeo.com/123"));
    }
}
