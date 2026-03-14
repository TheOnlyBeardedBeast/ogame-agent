using System.Text.Json.Serialization;

namespace DotAgent.gRPC.Domain.Entities;

public class RequiredTechnology
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }
    [JsonPropertyName("current")]
    public int Current { get; set; }
    [JsonPropertyName("required")]
    public int Required { get; set; }

    public RequiredTechnology() { }
}
