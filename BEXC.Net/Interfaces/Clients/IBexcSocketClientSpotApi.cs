using BEXC.Net.Objects.Models;
using CryptoExchange.Net.Interfaces.Clients;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;

namespace BEXC.Net.Interfaces.Clients;

/// <summary>
/// Spot streams on the <see href="https://bexc.io/api-docs">BEXC WebSocket API</see>.
/// </summary>
public interface IBexcSocketClientSpotApi : ISocketApiClient<BexcCredentials>
{
    /// <summary>
    /// Subscribe to <c>trade_update</c> using the documented
    /// <see href="https://bexc.io/api-docs#:~:text=%22action%22%3A%22subscribe%22%2C%22symbol%22%3A%22BTC_USDT%22">pair subscription</see>.
    /// Uses the terminal's undocumented <c>/ws?lean=1&amp;book=delta</c> options to disable the default feeds.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<BexcTrade>> handler, CancellationToken ct = default);

    /// <summary>
    /// Get the initial snapshot and subsequent ticker deltas for all pairs. The
    /// <see href="https://bexc.io/exchange/BTC-USDT">BEXC terminal</see> uses the undocumented
    /// <c>channel=tickers</c> subscription on <c>/ws?lean=1&amp;book=delta</c>.
    /// </summary>
    Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(Action<DataEvent<BexcTickerUpdate>> handler, CancellationToken ct = default);
}
