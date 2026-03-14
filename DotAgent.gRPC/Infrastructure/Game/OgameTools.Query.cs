using System.ComponentModel;
using System.Text.Json;
using DotAgent.gRPC.Domain.Entities;
using Microsoft.SemanticKernel;

namespace DotAgent.gRPC.Infrastructure.Game;

public partial class OgameXTools
{
    [KernelFunction, Description("Get the planet resources.")]
    public async Task<GameResources> GetResources()
    {
        await _queryLock.WaitAsync();
        try
        {
            var script = File.ReadAllText("Infrastructure/Game/Scripts/ResourceInfo.js");

            if (_page is null)
            {
                return new GameResources(0, 0, 0, 0);
            }

            await _page.GotoAsync(Endpoint);

            channel.Writer.TryWrite("\n\n[TOOL] Getting resources...\n\n");

            return await _page.EvaluateAsync<GameResources>(script);
        }
        finally
        {
            _queryLock.Release();
        }
    }

    [KernelFunction, Description("Get the lists of buildings and facilities with details, which tells us which buildings are available to build.")]
    public async Task<BuildingsAndFacilities> GetAvailableBuildings()
    {
        await _queryLock.WaitAsync();
        try
        {
            if (_page is null)
            {
                return new BuildingsAndFacilities();
            }

            channel.Writer.TryWrite("\n\n[TOOL] Requesting available buildings and facilities...\n\n");

            await _page.GotoAsync($"{Endpoint}building/resource");

            var script = File.ReadAllText("Infrastructure/Game/Scripts/BuildingInfo.js");

            var resourceBuildingsJson = await _page.EvaluateAsync<string>(script);
            var resourceBuildings = JsonSerializer.Deserialize<List<BuildingInfo>>(resourceBuildingsJson ?? "[]");

            await _page.GotoAsync($"{Endpoint}building/facility");

            var facilitiesJson = await _page.EvaluateAsync<string>(script);
            var facilities = JsonSerializer.Deserialize<List<BuildingInfo>>(facilitiesJson ?? "[]");

            resourceBuildings = resourceBuildings ?? [];
            facilities = facilities ?? [];

            return new BuildingsAndFacilities
            {
                Buildings = resourceBuildings,
                Facilities = facilities
            };
        }
        finally
        {
            _queryLock.Release();
        }
    }

    [KernelFunction, Description("Get the list of technologies with details, including which are currently available to research.")]
    public async Task<List<BuildingInfo>> GetAvailableResearch()
    {
        await _queryLock.WaitAsync();
        try
        {
            if (_page is null)
            {
                return [];
            }

            await _page.GotoAsync($"{Endpoint}research");

            var script = File.ReadAllText("Infrastructure/Game/Scripts/ResearchInfo.js");

            channel.Writer.TryWrite("\n\n[TOOL] Requesting available research...\n\n");

            var researchJson = await _page.EvaluateAsync<string>(script);
            var research = JsonSerializer.Deserialize<List<BuildingInfo>>(researchJson ?? "[]");

            return research ?? [];
        }
        finally
        {
            _queryLock.Release();
        }
    }

    public async Task<bool> IsSomethingInProgress()
    {
        await _queryLock.WaitAsync();
        try
        {
            if (_page is null)
            {
                return false;
            }

            await _page.GotoAsync(Endpoint);

            var script = File.ReadAllText("Infrastructure/Game/Scripts/IsSomethingInProgress.js");

            channel.Writer.TryWrite("\n\n[TOOL] Checking if something is in progress...\n\n");

            return await _page.EvaluateAsync<bool>(script);
        }
        finally
        {
            _queryLock.Release();
        }
    }

    public async Task<int> GetNextSchedulingTimeInSeconds()
    {
        await _queryLock.WaitAsync();
        try
        {
            channel.Writer.TryWrite("\n\n[TOOL] Calculating next cycle time\n\n");

            if (_page is null)
            {
                channel.Writer.TryWrite("\n\n[TOOL] Next scheduling time in seconds: 60\n\n");
                return 60;
            }

            await _page.GotoAsync(Endpoint);

            var scriptAvailable = File.ReadAllText("Infrastructure/Game/Scripts/IsSomethingInProgress.js");

            var isSomethingInProgress = await _page.EvaluateAsync<bool>(scriptAvailable);

            if (!isSomethingInProgress)
            {
                channel.Writer.TryWrite("\n\n[TOOL] Next scheduling time in seconds: 60\n\n");
                return 60;
            }

            var script = File.ReadAllText("Infrastructure/Game/Scripts/GetProgressTime.js");

            var seconds = await _page.EvaluateAsync<int>(script);

            channel.Writer.TryWrite($"\n\n[TOOL] Next scheduling time in seconds: {seconds}\n\n");

            return Math.Max(seconds, 60);
        }
        finally
        {
            _queryLock.Release();
        }
    }
}
