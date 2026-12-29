using BEXC.Net.Objects.Models;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;

namespace BEXC.Net.Objects.Sockets.Queries;

/// <summary>
/// Pair streams start with a book snapshot even for quiet markets. The ticker stream starts with all rows.
/// </summary>
internal sealed class BexcSubscriptionQuery : Query<object>
{
    /// <summary>
    /// Send a single native subscription change. BEXC sends no unsubscribe acknowledgment.
    /// </summary>
    internal BexcSubscriptionQuery(string? symbol, bool subscribe)
        : base(new BexcSocketRequest
        {
            Action = subscribe ? "subscribe" : "unsubscribe",
            Symbol = symbol,
            Channel = symbol == null ? "tickers" : null
        }, false)
    {
        ExpectsResponse = subscribe;
        MessageRouter = symbol == null
            ? MessageRouter.CreateForQuery<BexcTickerUpdate, object>("ticker_update", HandleTickerSnapshot)
            : MessageRouter.Create(
                MessageRoute.CreateForQuery<BexcSubscriptionResponse, object>("book_update", symbol, HandlePairResponse),
                MessageRoute.CreateForQuery<BexcSubscriptionResponse, object>("error", symbol, HandlePairResponse));
    }

    private static CallResult<object>? HandleTickerSnapshot(SocketConnection connection, DateTime receiveTime, string? originalData, BexcTickerUpdate update)
        => update.Delta ? null : CallResult<object>.Ok(update, originalData);

    private static CallResult<object>? HandlePairResponse(SocketConnection connection, DateTime receiveTime, string? originalData, BexcSubscriptionResponse response)
    {
        if (response.Type == "error")
        {
            var error = new ServerError(response.Code ?? "error", new ErrorInfo(ErrorType.Unknown, response.Message ?? "Subscription rejected"));
            return CallResult<object>.Fail(error, originalData);
        }

        return response.Snapshot == true ? CallResult<object>.Ok(response, originalData) : null;
    }
}
