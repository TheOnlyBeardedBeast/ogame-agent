using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace DotAgent.gRPC.Infrastructure.Game;

public partial class OgameXTools
{
    [KernelFunction, Description("Starts the research for a technology")]
    public async Task<string> StartResearch(
        [Description("""
        Exact DOM id of the technology to research.
        Use one value exactly as written (case-sensitive, include the detail- prefix, no extra text):
        detail-SPY_TECHNOLOGY
        detail-COMPUTER_TECHNOLOGY
        detail-ENERGY_TECHNOLOGY
        detail-LASER_TECHNOLOGY
        detail-ION_TECHNOLOGY
        detail-PLASMA_TECHNOLOGY
        detail-GRAVITON_RESEARCH
        detail-WEAPONS_TECHNOLOGY
        detail-SHIELD_TECHNOLOGY
        detail-ARMOUR_TECHNOLOGY
        detail-HYPERSPACE_TECHNOLOGY
        detail-COMBUSTION_ENGINE
        detail-IMPULSE_ENGINE
        detail-HYPERSPACE_ENGINE
        detail-CARGO_TECHNOLOGY
        detail-ASTROPHYSICS
        detail-INTERGALACTIC_RESEARCH
        detail-MINERAL_TECHNOLOGY
        detail-CRYSTALLIZATION_TECNOLOGY
        detail-FUEL_TECHNOLOGY
        """)] string technologyName
    )
    {
        await _queryLock.WaitAsync();
        try
        {
            if (string.IsNullOrWhiteSpace(technologyName) || !ValidResearchIds.Contains(technologyName))
            {
                return $"Invalid research id '{technologyName}'. Use one of: {string.Join(", ", ValidResearchIds)}";
            }

            if (_page is null)
            {
                return "Cant research anything.";
            }

            channel.Writer.TryWrite($"\n\n[TOOL] Starting research for {technologyName}...\n\n");
            await _page.GotoAsync($"{Endpoint}research");

            await _page.EvaluateAsync("(technologyId) => document.getElementById(technologyId).querySelector(`.upgrade-btn`).click();", technologyName);
            return $"Starting research for {technologyName}...";

        }
        finally
        {
            _queryLock.Release();
        }
    }
}
