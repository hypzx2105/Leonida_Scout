using System.Text.Json.Serialization;

namespace LeonidaScoutAPI.Models;

// show the category as text in the JSON ("Business") instead of a number
[JsonConverter(typeof(JsonStringEnumConverter))]
public enum PlaceCategory
{
    Landmark,
    Business,
    Transport,
    Nature
}
