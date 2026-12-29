using CryptoExchange.Net.Interfaces;

namespace BEXC.Net.Interfaces.Clients;

/// <summary>
/// Provides separately managed BEXC clients for each user.
/// </summary>
public interface IBexcUserClientProvider : IExchangeService
{
    /// <summary>
    /// Get or create a REST client.
    /// </summary>
    IBexcRestClient GetRestClient(string userIdentifier, BexcCredentials? credentials = null, BexcEnvironment? environment = null);

    /// <summary>
    /// Get or create a socket client.
    /// </summary>
    IBexcSocketClient GetSocketClient(string userIdentifier, BexcCredentials? credentials = null, BexcEnvironment? environment = null);

    /// <summary>
    /// Release one user's clients.
    /// </summary>
    void ClearUserClients(string userIdentifier);

    /// <summary>
    /// Release all clients.
    /// </summary>
    void Clear();
}
