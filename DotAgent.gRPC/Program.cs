using DotAgent.gRPC.Application.Agents;
using DotAgent.gRPC.Infrastructure.Grpc.Services;
using TickerQ.DependencyInjection;

DotNetEnv.Env.Load();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddGrpc();


builder.Services.AddSingleton<OgameAgent>();
builder.Services.AddTickerQ();

var app = builder.Build();
app.UseTickerQ();

var agent = app.Services.GetRequiredService<OgameAgent>();

// IF you need to manually login to the game
// The game login contains captcha, so it cant be automated, but after you login once, the session cookies are stored and can be reused for subsequent logins until they expire
// await agent.PlanetManager.GetBrowserAsync();
// Console.ReadLine();
// After the successful login return the comments to the above lines and run the application

app.Lifetime.ApplicationStarted.Register(() =>
{
    _ = Task.Run(async () =>
    {
        await agent.PlanetManager.GetBrowserAsync();

        await Task.Delay(5000);
        await agent.RunCommanderCycle();
    });
});

app.MapGrpcService<MachineService>();
app.MapGet("/", () => "Communication with gRPC endpoints must be made through a gRPC client. To learn how to create a client, visit: https://go.microsoft.com/fwlink/?linkid=2086909");

app.Run();
