using CryptoExchange.Net.Objects;
using CryptoExchange.Net.RateLimiting;
using CryptoExchange.Net.RateLimiting.Filters;
using CryptoExchange.Net.RateLimiting.Guards;
using CryptoExchange.Net.RateLimiting.Interfaces;

namespace BEXC.Net;

/// <summary>
/// Rate limits shared by BEXC spot clients.
/// </summary>
public sealed class BexcRateLimiters
{
    /// <summary>
    /// A request hit a rate limit.
    /// </summary>
    public event Action<RateLimitEvent>? RateLimitTriggered;

    /// <summary>
    /// Public REST pacing uses the documented ten requests per second as a conservative host budget.
    /// </summary>
    internal IRateLimitGate Rest { get; } = new RateLimitGate("Bexc REST")
        .AddGuard(new RateLimitGuard(RateLimitGuard.PerHost, [], 10, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));

    /// <summary>
    /// Pace connection creation across clients and follow the terminal's subscription budget per socket.
    /// </summary>
    internal IRateLimitGate Socket { get; } = new RateLimitGate("Bexc socket")
        .AddGuard(new RateLimitGuard(RateLimitGuard.PerHost, [new LimitItemTypeFilter(RateLimitItemType.Connection)], 1, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding))
        .AddGuard(new RateLimitGuard(RateLimitGuard.PerConnection, [new LimitItemTypeFilter(RateLimitItemType.Request)], 8, TimeSpan.FromSeconds(1), RateLimitWindowType.Sliding));

    /// <summary>
    /// Forward triggered limits from both transports.
    /// </summary>
    internal BexcRateLimiters()
    {
        Rest.RateLimitTriggered += limit => RateLimitTriggered?.Invoke(limit);
        Socket.RateLimitTriggered += limit => RateLimitTriggered?.Invoke(limit);
    }
}
