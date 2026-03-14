using System.ComponentModel;
using System.Text.Json.Serialization;

namespace DotAgent.gRPC.Domain.Entities;

public class BuildingInfo
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
    [JsonPropertyName("level")]
    public int Level { get; set; }
    [JsonPropertyName("energy")]
    public int Energy { get; set; }
    [JsonPropertyName("available")]
    public bool Available { get; set; }
    [JsonPropertyName("costs")]
    public ResourceCost[] Costs { get; set; } = [];
    [JsonPropertyName("requiredTechnologies")]
    public RequiredTechnology[]? RequiredTechnologies { get; set; }
    [JsonPropertyName("time"), Description("Build time duration in seconds")]
    public int Time { get; set; }

    public BuildingInfo() { }
}
