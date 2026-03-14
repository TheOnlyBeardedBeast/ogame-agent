

using DotAgent.gRPC.Application.Agents;
using TickerQ.Utilities.Base;

namespace DotAgent.gRPC.Application.Jobs;

public class Cycle
{
    private readonly OgameAgent _agent;

    [TickerQConstructor] // Preferred constructor for TickerQ
    public Cycle(
        OgameAgent agent)
    {
        _agent = agent;
    }

    [TickerFunction("Cycle")]
    public async Task TestJob(
        TickerFunctionContext context,
        CancellationToken cancellationToken)
    {
        await _agent.RunCommanderCycle();
    }
}