using System.Text.Json.Serialization;

namespace LeonidaScoutAPI.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum DiscoveryType
{
    Secret,
    EasterEgg,
    Collectible,
    Viewpoint,
    Stunt,
    Other
}
