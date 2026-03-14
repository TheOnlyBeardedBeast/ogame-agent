using System.Text.Json.Serialization;

namespace DotAgent.gRPC.Domain.Entities;

public class GameResources
{
    [JsonPropertyName("metal")]
    public int Metal { get; set; }

    [JsonPropertyName("crystal")]
    public int Crystal { get; set; }

    [JsonPropertyName("deuterium")]
    public int Deuterium { get; set; }

    [JsonPropertyName("energy")]
    public int Energy { get; set; }

    [JsonPropertyName("overflowResources")]
    public string[] OverflowResources { get; set; } = [];

    public GameResources() { }

    public GameResources(int metal, int crystal, int deuterium, int energy)
    {
        Metal = metal;
        Crystal = crystal;
        Deuterium = deuterium;
        Energy = energy;
    }
}