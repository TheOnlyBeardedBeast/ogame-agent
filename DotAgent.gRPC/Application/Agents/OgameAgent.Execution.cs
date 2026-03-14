using System.Text;
using Microsoft.SemanticKernel.ChatCompletion;
using Microsoft.SemanticKernel.Connectors.OpenAI;
using TickerQ.Utilities.Entities;

namespace DotAgent.gRPC.Application.Agents;

public partial class OgameAgent
{
    private static readonly TimeSpan PhaseChunkTimeout = TimeSpan.FromSeconds(60);

    private async Task StreamPhaseToOutputAsync(
        string phaseHeader,
        IAsyncEnumerable<string> phaseStream,
        StringBuilder cycleTranscript)
    {
        await Output.Writer.WriteAsync(phaseHeader);
        var wroteVisibleChunk = false;

        await using var enumerator = phaseStream.GetAsyncEnumerator();
        while (true)
        {
            bool hasNext;
            try
            {
                hasNext = await enumerator.MoveNextAsync().AsTask().WaitAsync(PhaseChunkTimeout);
            }
            catch (TimeoutException)
            {
                await Output.Writer.WriteAsync($"\n[ERROR] Phase timed out waiting for next chunk after {PhaseChunkTimeout.TotalSeconds:0} seconds.\n");
                break;
            }
            catch (Exception ex)
            {
                await Output.Writer.WriteAsync($"\n[ERROR] Phase failed: {ex.Message}\n");
                break;
            }

            if (!hasNext)
            {
                break;
            }

            var chunk = enumerator.Current ?? string.Empty;
            if (string.IsNullOrWhiteSpace(chunk))
            {
                continue;
            }

            wroteVisibleChunk = true;
            cycleTranscript.Append(chunk);
            await Output.Writer.WriteAsync(chunk);
        }

        if (!wroteVisibleChunk)
        {
            await Output.Writer.WriteAsync("\n[WARN] Phase returned no visible text chunks.\n");
        }
    }

    public async Task RunCommanderCycle()
    {
        agentHistory.Clear();
        agentHistory.AddSystemMessage("You are a planet commander. Manage resources, buildings, and research. Use tools for current state. Keep responses concise and action-oriented.");

        if (await PlanetManager.IsSomethingInProgress())
        {
            await Output.Writer.WriteAsync("\n\n[INFO] Reasearch or building is in progress.\n\n");
            await ScheduleNextRunAsync();

            return;
        }


        if (!string.IsNullOrWhiteSpace(NextRunSuggestion))
        {
            agentHistory.AddSystemMessage($"Previous cycle suggestion: {NextRunSuggestion}");
        }

        if (!string.IsNullOrWhiteSpace(MainGoal))
        {
            agentHistory.AddSystemMessage($"Main goal for this cycle: {MainGoal}");
        }

        var cycleTranscript = new StringBuilder();

        await StreamPhaseToOutputAsync("\n[1/5] Resource status\n", GetResourceStatus(), cycleTranscript);
        await StreamPhaseToOutputAsync("\n\n[2/5] Building and facility status\n", GetBuildingStatus(), cycleTranscript);
        await StreamPhaseToOutputAsync("\n\n[3/5] Research status\n", GetResearchStatus(), cycleTranscript);
        await StreamPhaseToOutputAsync("\n\n[4/5] Building action\n", ChooseBuildingStrategy(), cycleTranscript);
        await StreamPhaseToOutputAsync("\n\n[5/5] Research action\n", ChooseResearchStrategy(), cycleTranscript);

        var transcript = cycleTranscript.ToString();
        LastActionSummary = await BuildCycleSummaryAsync(transcript);

        await Output.Writer.WriteAsync("\n\n[INFO] Generating next run suggestion based on this cycle's transcript...\n\n");

        NextRunSuggestion = await GenerateNextRunSuggestionAsync(transcript);

        await Output.Writer.WriteAsync(NextRunSuggestion);

        if (!string.IsNullOrWhiteSpace(FutureGoal))
        {
            MainGoal = FutureGoal;
            FutureGoal = null;
            await SaveMainGoalAsync();
        }

        await Output.Writer.WriteAsync("\n\n[INFO] Cycle complete.\n\n");

        await ScheduleNextRunAsync();
    }

    private async Task ScheduleNextRunAsync()
    {
        var scheduleInSeconds = await PlanetManager.GetNextSchedulingTimeInSeconds();

        var scheduleStatus = await _timeTickerManager.AddAsync(new TimeTickerEntity
        {
            Function = "Cycle",
            ExecutionTime = DateTime.UtcNow.AddSeconds(scheduleInSeconds),

        });

        if (scheduleStatus.IsSucceeded)
        {
            await Output.Writer.WriteAsync("\n\n[INFO] Next cycle scheduled successfully.\n\n");
        }
        else
        {
            await Output.Writer.WriteAsync("\n\n[ERROR] Failed to schedule next cycle.\n\n");

        }
    }

    public async IAsyncEnumerable<string> Command(string command)
    {
        var chat = kernel.GetRequiredService<IChatCompletionService>("moonshot");
        agentHistory.AddUserMessage(command);
        TrimChatHistory(MaxHistoryMessages);

        var settings = new OpenAIPromptExecutionSettings
        {
            ServiceId = "moonshot",
            ToolCallBehavior = ToolCallBehavior.AutoInvokeKernelFunctions
        };

        var response = chat.GetStreamingChatMessageContentsAsync(agentHistory, settings, kernel);

        await foreach (var chunk in response)
        {
            yield return chunk.Content ?? "";
        }
    }
}
