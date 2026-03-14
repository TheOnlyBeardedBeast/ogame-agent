using System.Threading.RateLimiting;

namespace DotAgent.gRPC.Utilities;

public class RateLimitHandler : DelegatingHandler
{
    private readonly RateLimiter _limiter;

    public RateLimitHandler(int permits, TimeSpan window)
    {
        _limiter = new FixedWindowRateLimiter(new FixedWindowRateLimiterOptions
        {
            PermitLimit = permits,
            Window = window,
            QueueProcessingOrder = QueueProcessingOrder.OldestFirst,
            QueueLimit = 100
        });
    }

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        using var lease = await _limiter.AcquireAsync(1, cancellationToken);

        if (!lease.IsAcquired)
            throw new HttpRequestException("Rate limit exceeded");

        return await base.SendAsync(request, cancellationToken);
    }
}