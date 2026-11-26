using System.ComponentModel.DataAnnotations;

namespace LeonidaScoutAPI.Validation;

// only https YouTube or Streamable links, empty is fine because the video is optional
public class VideoUrlAttribute : ValidationAttribute
{
    private static readonly List<string> AllowedHosts = new List<string> { "youtube.com", "www.youtube.com", "youtu.be", "streamable.com" };

    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var url = value as string;

        if (string.IsNullOrWhiteSpace(url))
        {
            return ValidationResult.Success;
        }

        if (Uri.TryCreate(url, UriKind.Absolute, out var uri) &&
            uri.Scheme == Uri.UriSchemeHttps &&
            AllowedHosts.Contains(uri.Host.ToLower()))
        {
            return ValidationResult.Success;
        }

        return new ValidationResult("Only https YouTube or Streamable links are allowed.");
    }
}
