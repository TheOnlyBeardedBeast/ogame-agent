using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace DotAgent.gRPC.Application.Agents;

public partial class OgameAgent
{
    public async IAsyncEnumerable<string> ChooseBuildingStrategy()
    {
        var chat = kernel.GetRequiredService<IChatCompletionService>(MoonshotServiceId);
        var prompt = $"""
        Choose exactly 1 next construction target.
        Main goal to optimize for: {MainGoal}

        Priority rules:
        1) If any resource is overflowing/capped, build the matching storage first (detail-METAL_STORAGE / detail-CRYSTAL_STORAGE / detail-DEUTERIUM_TANK).
        2) Compare energy against the selected build's energy impact, not against total resources.
        3) Build energy production only when energy <= 0, or when energy is not enough for the intended non-energy build.
        4) If current energy is comfortably positive (for current stage treat >= 300 as sufficient), do NOT force SOLAR_POWER_PLANT/FUSION_REACTOR.
        5) If energy is sufficient, prioritize mines/facilities for economy and progression.
        6) Keep building levels reasonably balanced.
        7) Do not choose energy production when energy is already sufficient.
        8) If we have millions of a resource, it's likely better to spend it on a facility upgrade and research.

        Execute only one action by calling BuildBuilding or BuildFacility with the chosen detail-* id.
        """;

        agentHistory.AddUserMessage(prompt);

        var settings = new OpenAIPromptExecutionSettings
        {
            ServiceId = MoonshotServiceId,
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
        };

        var response = chat.GetStreamingChatMessageContentsAsync(agentHistory, settings, kernel);

        await foreach (var chunk in response)
        {
            yield return chunk.Content ?? "";
        }
    }

    public async IAsyncEnumerable<string> ChooseResearchStrategy()
    {
        var chat = kernel.GetRequiredService<IChatCompletionService>(MoonshotServiceId);

        var prompt = $"Call GetAvailableResearch, choose exactly 1 entry with available=true that best advances main goal ({MainGoal}) while prioritizing unlocks/long-term growth, then call StartResearch using that entry's id value exactly.";

        agentHistory.AddUserMessage(prompt);

        var settings = new OpenAIPromptExecutionSettings
        {
            ServiceId = MoonshotServiceId,
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
        };

        var response = chat.GetStreamingChatMessageContentsAsync(agentHistory, settings, kernel);

        await foreach (var chunk in response)
        {
            yield return chunk.Content ?? "";
        }
    }
}
