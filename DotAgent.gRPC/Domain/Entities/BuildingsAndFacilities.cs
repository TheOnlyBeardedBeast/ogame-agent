using System.Text.Json.Serialization;

namespace DotAgent.gRPC.Domain.Entities;

public class BuildingsAndFacilities
{
    [JsonPropertyName("buildings")]
    public List<BuildingInfo> Buildings { get; set; } = [];

    [JsonPropertyName("facilities")]
    public List<BuildingInfo> Facilities { get; set; } = [];
}
