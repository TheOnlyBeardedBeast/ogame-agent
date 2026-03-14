using System.ComponentModel;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace DotAgent.gRPC.Application.Agents;

public partial class OgameAgent
{
    public async IAsyncEnumerable<string> GetResourceStatus()
    {
        var chat = kernel.GetRequiredService<IChatCompletionService>(MoonshotServiceId);

        var prompt = $"Report current resources and net production using PlanetManager tools. Evaluate in context of main goal: {MainGoal}";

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

    public async IAsyncEnumerable<string> GetBuildingStatus()
    {
        var chat = kernel.GetRequiredService<IChatCompletionService>(MoonshotServiceId);

        var prompt = $"List only currently buildable buildings/facilities with level, energy +/- effect, and whether construction is active. Highlight which options best support main goal: {MainGoal}. Use latest tool data (GetAvailableBuildings).";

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

    public async IAsyncEnumerable<string> GetResearchStatus()
    {
        var chat = kernel.GetRequiredService<IChatCompletionService>(MoonshotServiceId);

        var prompt = $"Call GetAvailableResearch and list only entries where available=true with id, name, costs, and missing requirements. Prioritize entries by impact toward main goal: {MainGoal}.";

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
