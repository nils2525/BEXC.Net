using BEXC.Net.Objects.Sockets.Queries;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Sockets;
using CryptoExchange.Net.Sockets.Default;
using CryptoExchange.Net.Sockets.Default.Routing;
using Microsoft.Extensions.Logging;

namespace BEXC.Net.Objects.Sockets.Subscriptions;

/// <summary>
/// An all-market ticker stream or a single trading pair on a shared socket.
/// </summary>
internal sealed class BexcSubscription<T> : Subscription
{
    private readonly string? _symbol;

    /// <summary>
    /// Route an update to its subscriber, including the first ticker snapshot that also confirms the query.
    /// </summary>
    internal BexcSubscription(ILogger logger, string type, string? symbol, Action<DateTime, string?, T> handler)
        : base(logger, false)
    {
        _symbol = symbol;
        // The global ticker channel does not consume any of the 30 pair slots.
        IndividualSubscriptionCount = symbol == null ? 0 : 1;
        MessageRouter = MessageRouter.CreateForEvent<T>(type, symbol, (_, receiveTime, originalData, update) =>
        {
            handler(receiveTime, originalData, update);
            return CallResult.Ok();
        });
    }

    /// <inheritdoc />
    protected override Query GetSubQuery(SocketConnection connection) => new BexcSubscriptionQuery(_symbol, true);

    /// <inheritdoc />
    protected override Query GetUnsubQuery(SocketConnection connection) => new BexcSubscriptionQuery(_symbol, false);
}
