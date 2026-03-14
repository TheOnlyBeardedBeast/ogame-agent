using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace DotAgent.gRPC.Infrastructure.Game;

public partial class OgameXTools
{
    [KernelFunction, Description("Build a resource building.")]
    public async Task<string> BuildBuilding(
        [Description("""
        Exact DOM id of the resource building to construct.
        Use one value exactly as written (case-sensitive, include the detail- prefix, no extra text):
        detail-METAL_MINE
        detail-CRYSTAL_MINE
        detail-DEUTERIUM_REFINERY
        detail-SOLAR_POWER_PLANT
        detail-FUSION_REACTOR
        detail-METAL_STORAGE
        detail-CRYSTAL_STORAGE
        detail-DEUTERIUM_TANK
        """)]
        string buildingName
    )
    {
        await _queryLock.WaitAsync();
        try
        {
            channel.Writer.TryWrite($"\n\n[TOOL] Building {buildingName}...\n\n");

            if (string.IsNullOrWhiteSpace(buildingName) || !ValidBuildingIds.Contains(buildingName))
            {
                return $"Invalid building id '{buildingName}'. Use one of: {string.Join(", ", ValidBuildingIds)}";
            }

            if (_page is null)
            {
                return "Cant build anthing.";
            }

            await _page.GotoAsync($"{Endpoint}building/resource");

            await _page.EvaluateAsync("(buildingId) => document.getElementById(buildingId).querySelector(`.upgrade-btn`).click();", buildingName);
            await Task.Delay(1000);
            return $"Building {buildingName}...";
        }
        finally
        {
            _queryLock.Release();
        }
    }

    [KernelFunction, Description("Build a facility.")]
    public async Task<string> BuildFacility(
        [Description("""
        Exact DOM id of the facility to construct.
        Use one value exactly as written (case-sensitive, include the detail- prefix, no extra text):
        detail-ROBOT_FACTORY
        detail-NANITE_FACTORY
        detail-SHIPYARD
        detail-RESEARCH_LAB
        detail-UNIVERSITY
        detail-TERRAFORMER
        detail-MISSILE_SILO
        """)]
        string buildingName
    )
    {
        await _queryLock.WaitAsync();
        try
        {
            channel.Writer.TryWrite($"\n\n[TOOL] Building {buildingName}...\n\n");

            if (string.IsNullOrWhiteSpace(buildingName) || !ValidFacilityIds.Contains(buildingName))
            {
                return $"Invalid facility id '{buildingName}'. Use one of: {string.Join(", ", ValidFacilityIds)}";
            }

            if (_page is null)
            {
                return "Cant build anthing.";
            }

            await _page.GotoAsync($"{Endpoint}building/facility");

            await _page.EvaluateAsync("(buildingId) => document.getElementById(buildingId).querySelector(`.upgrade-btn`).click();", buildingName);
            await Task.Delay(1000);
            return $"Building {buildingName}...";
        }
        finally
        {
            _queryLock.Release();
        }
    }

    [KernelFunction, Description("Based on current energy level and the energy cost of a building determine if the build is possible.")]
    public bool IsEnoughfEnergyForBuilding(
        [Description("The current energy level.")] int currentEnergy,
        [Description("The energy cost of the building.")] int buildingEnergyCost
    )
    {

        channel.Writer.TryWrite("\n\n[TOOL] Checking energy for building...\n\n");
        return currentEnergy + buildingEnergyCost >= 0;

    }
}
