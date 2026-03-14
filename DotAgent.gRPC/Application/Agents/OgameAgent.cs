using System.Threading.Channels;
using DotAgent.gRPC.Infrastructure.Game;
using Microsoft.SemanticKernel;
using Microsoft.SemanticKernel.ChatCompletion;
using DotAgent.gRPC.Application.Plugins;
using DotAgent.gRPC.Utilities;
using TickerQ.Utilities.Interfaces.Managers;
using TickerQ.Utilities.Entities;

namespace DotAgent.gRPC.Application.Agents;

public partial class OgameAgent
{
    private readonly Kernel kernel;
    private readonly ChatHistory agentHistory = new();
    private readonly ChatHistory chatHistory = new();
    private const int MaxHistoryMessages = 18;
    private const string MoonshotServiceId = "moonshot";
    private const string LlamaServiceId = "llama";

    public string MainGoal { get; set; } = "Unlock all facilities and technologies.";
    public string? FutureGoal { get; private set; }
    public string LastActionSummary { get; private set; } = string.Empty;
    public string NextRunSuggestion { get; private set; } = string.Empty;
    public Channel<string> Output { get; } = Channel.CreateUnbounded<string>();
    public OgameXTools PlanetManager { get; set; }
    private readonly ITimeTickerManager<TimeTickerEntity> _timeTickerManager;

    public OgameAgent(ITimeTickerManager<TimeTickerEntity> timeTickerManager)
    {
        _timeTickerManager = timeTickerManager;
        var builder = Kernel.CreateBuilder();

        var rateHandler = new RateLimitHandler(1, TimeSpan.FromSeconds(15))
        {
            InnerHandler = new HttpClientHandler()
        };

        var chatRateHandler = new RateLimitHandler(1, TimeSpan.FromSeconds(15))
        {
            InnerHandler = new HttpClientHandler()
        };

        var LLM_ENDPOINT = DotNetEnv.Env.GetString("LLM_ENDPOINT") ?? "https://api.groq.com/openai/v1";

        var httpClient = new HttpClient(rateHandler)
        {
            BaseAddress = new Uri(LLM_ENDPOINT),
        };

        var chatHttpClient = new HttpClient(chatRateHandler)
        {
            BaseAddress = new Uri(LLM_ENDPOINT),
        };

        PlanetManager = new OgameXTools(Output);

        var API_KEY = DotNetEnv.Env.GetString("API_KEY") ?? throw new InvalidOperationException("API_KEY not set in environment variables");

        builder.AddOpenAIChatCompletion(
            modelId: DotNetEnv.Env.GetString("GAME_MODEL") ?? throw new InvalidOperationException("GAME_MODEL not set in environment variables"),
            apiKey: API_KEY,
            httpClient: httpClient,
            serviceId: MoonshotServiceId
        );

        builder.AddOpenAIChatCompletion(
            modelId: DotNetEnv.Env.GetString("CHAT_MODEL") ?? throw new InvalidOperationException("CHAT_MODEL not set in environment variables"),
            apiKey: API_KEY,
            httpClient: chatHttpClient,
            serviceId: LlamaServiceId
        );

        agentHistory.AddSystemMessage("You are a planet commander. Manage resources, buildings, and research. Use tools for current state. Keep responses concise and action-oriented.");
        builder.Plugins.AddFromObject(PlanetManager, "PlanetManager");
        builder.Services.AddLogging(c => c.AddConsole().SetMinimumLevel(LogLevel.Warning));
        builder.Plugins.AddFromType<TimePlugin>();
        kernel = builder.Build();
    }

    public async Task InitAsync()
    {
        var dataDir = Path.Combine(AppContext.BaseDirectory, "data");
        var goalFilePath = Path.Combine(dataDir, "main_goal.txt");
        var suggestionFilePath = Path.Combine(dataDir, "next_suggestion.txt");

        if (File.Exists(goalFilePath))
        {
            var goal = await File.ReadAllTextAsync(goalFilePath);
            if (!string.IsNullOrWhiteSpace(goal))
            {
                MainGoal = goal;
            }
        }

        if (File.Exists(suggestionFilePath))
        {
            var suggestion = await File.ReadAllTextAsync(suggestionFilePath);
            if (!string.IsNullOrWhiteSpace(suggestion))
            {
                NextRunSuggestion = suggestion;
            }
        }
    }

    public void SetGoal(string goal)
    {
        FutureGoal = goal;
    }
}
