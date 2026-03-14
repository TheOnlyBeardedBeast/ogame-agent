using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;

namespace DotAgent.gRPC.Application.Agents;

public partial class OgameAgent
{
    private void TrimChatHistory(int maxMessages)
    {
        if (agentHistory.Count <= maxMessages + 1)
        {
            return;
        }

        var systemMessage = agentHistory[0];
        var recent = agentHistory.Skip(Math.Max(1, agentHistory.Count - maxMessages)).ToList();

        agentHistory.Clear();
        agentHistory.Add(systemMessage);
        foreach (var message in recent)
        {
            agentHistory.Add(message);
        }
    }

    private async Task<string> BuildCycleSummaryAsync(string transcript)
    {
        var chat = kernel.GetRequiredService<IChatCompletionService>(MoonshotServiceId);
        var summaryHistory = new ChatHistory();
        summaryHistory.AddSystemMessage("You summirize the actions from the transcript.");
        summaryHistory.AddUserMessage($"""
        Transcript:
        {transcript}
        """);

        var settings = new OpenAIPromptExecutionSettings
        {
            ServiceId = MoonshotServiceId
        };

        var result = await chat.GetChatMessageContentAsync(summaryHistory, settings, kernel: kernel);
        var summary = (result.Content ?? string.Empty).Trim().Replace("\n", " ");

        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        var logEntry = $"[{timestamp}] - {summary}";

        var dataDir = Path.Combine(AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(dataDir);
        var logFilePath = Path.Combine(dataDir, "cycle_summaries.log");

        await File.AppendAllTextAsync(logFilePath, logEntry + Environment.NewLine);

        return summary;
    }

    private async Task<string> GenerateNextRunSuggestionAsync(string transcript)
    {
        var chat = kernel.GetRequiredService<IChatCompletionService>(MoonshotServiceId);
        var suggestionHistory = new ChatHistory();
        suggestionHistory.AddSystemMessage("You generate exactly one concise next-run suggestion for an OGame commander.");
        suggestionHistory.AddUserMessage($"""
        Main goal: {MainGoal}

        Based only on the transcript below, provide one actionable suggestion for the next run regarding building and research actions.
        The suggestion must be grounded in:
        - actions that were taken
        - current resources/energy situation
        - available or blocked buildings/research

        Keep it to one sentence, no bullets, no extra commentary.

        Transcript:
        {transcript}
        """);

        var settings = new OpenAIPromptExecutionSettings
        {
            ServiceId = MoonshotServiceId
        };

        var result = await chat.GetChatMessageContentAsync(suggestionHistory, settings, kernel: kernel);
        var suggestion = (result.Content ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(suggestion))
        {
            suggestion = "Review current resources and blockers, then execute the highest-impact available build or research aligned with the main goal.";
        }

        var dataDir = Path.Combine(AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(dataDir);
        var suggestionFilePath = Path.Combine(dataDir, "next_suggestion.txt");

        await File.WriteAllTextAsync(suggestionFilePath, suggestion);

        return suggestion;
    }

    private async Task SaveMainGoalAsync()
    {
        var dataDir = Path.Combine(AppContext.BaseDirectory, "data");
        Directory.CreateDirectory(dataDir);
        var goalFilePath = Path.Combine(dataDir, "main_goal.txt");

        await File.WriteAllTextAsync(goalFilePath, MainGoal);
    }
}
