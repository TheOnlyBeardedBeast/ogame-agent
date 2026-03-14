using System.Text.Json.Serialization;

namespace DotAgent.gRPC.Domain.Entities;

public class ResourceCost
{
    [JsonPropertyName("resource")]
    public string? Resource { get; set; }
    [JsonPropertyName("amount")]
    public int Amount { get; set; }

    public ResourceCost() { }
}
