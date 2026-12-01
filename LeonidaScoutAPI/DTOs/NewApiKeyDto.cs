namespace LeonidaScoutAPI.DTOs;

// only sent once, when the key is created
public class NewApiKeyDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Key { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
