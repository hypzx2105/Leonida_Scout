using System.ComponentModel.DataAnnotations;
using LeonidaScoutAPI.Validation;
using Xunit;

namespace LeonidaScoutAPI.Tests.Unit;

public class VideoUrlAttributeTests
{
    // null means the value passed
    private static ValidationResult? Validate(string? url)
    {
        var attribute = new VideoUrlAttribute();
        return attribute.GetValidationResult(url, new ValidationContext(new object()));
    }

    [Theory]
    [InlineData("https://youtu.be/abc123")]
    [InlineData("https://www.youtube.com/watch?v=abc123")]
    [InlineData("https://streamable.com/abc123")]
    [InlineData("")]
    [InlineData(null)]
    public void Validate_AllowedOrEmptyLink_Passes(string? url)
    {
        Assert.Null(Validate(url));
    }

    [Theory]
    [InlineData("http://youtu.be/abc123")]
    [InlineData("https://vimeo.com/123")]
    [InlineData("not a link")]
    public void Validate_OtherLink_Fails(string url)
    {
        Assert.NotNull(Validate(url));
    }
}
