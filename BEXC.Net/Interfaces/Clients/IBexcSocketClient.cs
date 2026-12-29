using CryptoExchange.Net.Interfaces.Clients;

namespace BEXC.Net.Interfaces.Clients;

/// <summary>
/// BEXC Socket client. See <see href="https://bexc.io/api-docs">API documentation</see>.
/// </summary>
public interface IBexcSocketClient : ISocketClient<BexcCredentials>
{
    /// <summary>
    /// Public spot streams.
    /// </summary>
    IBexcSocketClientSpotApi SpotApi { get; }
}
