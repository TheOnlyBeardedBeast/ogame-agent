using System.ComponentModel;
using Microsoft.SemanticKernel;

namespace DotAgent.gRPC.Application.Plugins;

/// <summary>
/// Utility tools the agent can call during its reasoning loop.
/// </summary>
public class TimePlugin
{
    [KernelFunction, Description("Get the current UTC date and time")]
    public async Task<string> GetCurrentTime()
    {
        Console.WriteLine("###Time plugin invoked###");
        return DateTime.UtcNow.ToString("o");
    }

    [KernelFunction, Description("Wait for a specified amount of seconds")]
    public async Task<string> WaitSeconds(
        [Description("Number of seconds to wait")] int seconds,
        CancellationToken cancellationToken = default)
    {
        Console.WriteLine($"###Wait plugin invoked for {seconds} seconds###");
        await Task.Delay(seconds * 1000, cancellationToken);
        return $"Waited {seconds} seconds.";
    }

    [KernelFunction, Description("Calculate the number of days between two ISO-8601 dates")]
    public int DaysBetween(
        [Description("Start date in ISO-8601 format")] string from,
        [Description("End date in ISO-8601 format")] string to)
    {
        var start = DateTime.Parse(from);
        var end = DateTime.Parse(to);

        Console.WriteLine("###Days between plugin invoked###");
        return Math.Abs((end - start).Days);
    }
}
