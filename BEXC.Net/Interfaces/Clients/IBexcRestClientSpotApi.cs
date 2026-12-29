using BEXC.Net.Objects.Models;
using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;

namespace BEXC.Net.Interfaces.Clients;

/// <summary>
/// Public spot requests in the <see href="https://bexc.io/api-docs">BEXC API</see>.
/// </summary>
public interface IBexcRestClientSpotApi : IRestApiClient<BexcCredentials>
{
    /// <summary>
    /// Get currencies and transfer networks.
    /// <para><see href="https://bexc.io/api-docs#:~:text=List%20currencies">GET /api/v1/currencies</see></para>
    /// </summary>
    Task<HttpResult<BexcCurrency[]>> GetCurrenciesAsync(CancellationToken ct = default);

    /// <summary>
    /// Get spot pairs and their trading rules.
    /// <para><see href="https://bexc.io/api-docs#:~:text=List%20markets">GET /api/v1/markets</see></para>
    /// </summary>
    Task<HttpResult<BexcMarkets>> GetMarketsAsync(CancellationToken ct = default);

    /// <summary>
    /// Get the exchange clock.
    /// <para><see href="https://bexc.io/api-docs#:~:text=Server%20time">GET /api/v1/time</see></para>
    /// </summary>
    Task<HttpResult<BexcServerTime>> GetServerTimeAsync(CancellationToken ct = default);

    /// <summary>
    /// Get a spot order book with the requested depth on each side.
    /// <para><see href="https://bexc.io/api-docs#:~:text=Order%20book">GET /api/v1/orderbook/{symbol}</see></para>
    /// </summary>
    Task<HttpResult<BexcOrderBook>> GetOrderBookAsync(string symbol, int depth, CancellationToken ct = default);
}
