using CryptoExchange.Net.Objects.Options;

namespace BEXC.Net.Objects.Options;

/// <summary>
/// BEXC Socket client settings.
/// </summary>
public sealed class BexcSocketOptions : SocketExchangeOptions<BexcEnvironment, BexcCredentials>
{
    /// <summary>
    /// Spot API settings.
    /// </summary>
    public SocketApiOptions SpotOptions { get; } = new();

    /// <summary>
    /// Configure production spot defaults.
    /// </summary>
    public BexcSocketOptions()
    {
        Environment = BexcEnvironment.Live;
        // The public engine rejected the 11th concurrent handshake with HTTP 429 even at 8 s intervals.
        // Fail locally at the observed limit. Callers with a different agreed quota can override it.
        MaxSocketConnections = 10;
        ConnectDelayAfterRateLimited = TimeSpan.FromMinutes(1);
        SocketSubscriptionsCombineTarget = BexcExchange.MaxSubscriptions + 1;
        SocketIndividualSubscriptionCombineTarget = BexcExchange.MaxSubscriptions;
    }
}
