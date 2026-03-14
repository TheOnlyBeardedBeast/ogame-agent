using System.Threading.Channels;
using Microsoft.Playwright;

namespace DotAgent.gRPC.Infrastructure.Game;

public partial class OgameXTools
{
    protected readonly string Endpoint;
    protected readonly Channel<string> channel;
    protected static readonly HashSet<string> ValidBuildingIds = new(StringComparer.Ordinal)
    {
        "detail-METAL_MINE",
        "detail-CRYSTAL_MINE",
        "detail-DEUTERIUM_REFINERY",
        "detail-SOLAR_POWER_PLANT",
        "detail-FUSION_REACTOR",
        "detail-METAL_STORAGE",
        "detail-CRYSTAL_STORAGE",
        "detail-DEUTERIUM_TANK"
    };

    protected static readonly HashSet<string> ValidFacilityIds = new(StringComparer.Ordinal)
    {
        "detail-ROBOT_FACTORY",
        "detail-NANITE_FACTORY",
        "detail-SHIPYARD",
        "detail-RESEARCH_LAB",
        "detail-UNIVERSITY",
        "detail-TERRAFORMER",
        "detail-MISSILE_SILO"
    };

    protected static readonly HashSet<string> ValidResearchIds = new(StringComparer.Ordinal)
    {
        "detail-SPY_TECHNOLOGY",
        "detail-COMPUTER_TECHNOLOGY",
        "detail-ENERGY_TECHNOLOGY",
        "detail-LASER_TECHNOLOGY",
        "detail-ION_TECHNOLOGY",
        "detail-PLASMA_TECHNOLOGY",
        "detail-GRAVITON_RESEARCH",
        "detail-WEAPONS_TECHNOLOGY",
        "detail-SHIELD_TECHNOLOGY",
        "detail-ARMOUR_TECHNOLOGY",
        "detail-HYPERSPACE_TECHNOLOGY",
        "detail-COMBUSTION_ENGINE",
        "detail-IMPULSE_ENGINE",
        "detail-HYPERSPACE_ENGINE",
        "detail-CARGO_TECHNOLOGY",
        "detail-ASTROPHYSICS",
        "detail-INTERGALACTIC_RESEARCH",
        "detail-MINERAL_TECHNOLOGY",
        "detail-CRYSTALLIZATION_TECNOLOGY",
        "detail-FUEL_TECHNOLOGY"
    };

    public OgameXTools(Channel<string> channel)
    {
        this.channel = channel;
        Endpoint = DotNetEnv.Env.GetString("GAME_ENDPOINT") ?? throw new InvalidOperationException("GAME_ENDPOINT not set in environment variables");
    }

    protected IBrowserContext? _browser;
    protected IPlaywright? _playwright;
    private readonly SemaphoreSlim _initLock = new(1, 1);
    private readonly SemaphoreSlim _queryLock = new(1, 1);
    protected IPage? _page;

    internal async Task<IBrowserContext> GetBrowserAsync()
    {
        if (_browser is not null) return _browser;

        await _initLock.WaitAsync();
        try
        {
            if (_browser is not null) return _browser;

            _playwright = await Playwright.CreateAsync();
            _browser = await _playwright.Chromium
            .LaunchPersistentContextAsync(userDataDir: "user-data", new BrowserTypeLaunchPersistentContextOptions
            {
                Headless = false,
                Args = new[] { "--disable-blink-features=AutomationControlled" }
            });
        }
        finally
        {
            _initLock.Release();
        }

        var page = await _browser.NewPageAsync();
        _page = page;

        var game = await page.GotoAsync(Endpoint);

        return _browser;
    }
}
