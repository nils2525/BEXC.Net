using CryptoExchange.Net.Interfaces.Clients;

namespace BEXC.Net.Interfaces.Clients;

/// <summary>
/// BEXC Rest client. See <see href="https://bexc.io/api-docs">API documentation</see>.
/// </summary>
public interface IBexcRestClient : IRestClient<BexcCredentials>
{
    /// <summary>
    /// Public spot requests.
    /// </summary>
    IBexcRestClientSpotApi SpotApi { get; }
}
