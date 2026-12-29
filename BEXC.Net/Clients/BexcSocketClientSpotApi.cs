using BEXC.Net.Clients.MessageHandlers;
using BEXC.Net.Interfaces.Clients;
using BEXC.Net.Objects.Models;
using BEXC.Net.Objects.Options;
using BEXC.Net.Objects.Sockets.Subscriptions;
using CryptoExchange.Net;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Sockets;
using CryptoExchange.Net.SharedApis;
using CryptoExchange.Net.Sockets.Default;
using Microsoft.Extensions.Logging;
using System.Net.WebSockets;

namespace BEXC.Net.Clients;

/// <inheritdoc />
internal sealed class BexcSocketClientSpotApi : SocketApiClient<BexcEnvironment, BexcCredentials>, IBexcSocketClientSpotApi
{
    private readonly string _streamAddress;

    /// <summary>
    /// Use the terminal's lean connection so only explicitly requested streams are started.
    /// </summary>
    internal BexcSocketClientSpotApi(ILoggerFactory? loggerFactory, BexcSocketOptions options)
        : base(loggerFactory, BexcExchange.ExchangeName, options.Environment.SocketBaseAddress, options, options.SpotOptions)
    {
        _streamAddress = options.Environment.SocketBaseAddress + "?lean=1&book=delta";
        MaxIndividualSubscriptionsPerConnection = BexcExchange.MaxSubscriptions;
        RateLimiter = BexcExchange.RateLimiter.Socket;
    }

    /// <inheritdoc />
    protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(SerializerOptions.WithConverters(BexcExchange.SerializerContext));

    /// <inheritdoc />
    public override ISocketMessageHandler CreateMessageConverter(WebSocketMessageType messageType) => new BexcSocketMessageHandler();

    /// <inheritdoc />
    public override ReadOnlySpan<byte> PreprocessStreamMessage(SocketConnection connection, WebSocketMessageType type, ReadOnlySpan<byte> data)
        => type == WebSocketMessageType.Binary ? data.Decompress() : data;

    /// <inheritdoc />
    protected override bool HandleUnhandledMessage(SocketConnection connection, string typeIdentifier, ReadOnlySpan<byte> data)
        => typeIdentifier is "book_update" or "candle_update";

    /// <inheritdoc />
    public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
        => BexcExchange.FormatSymbol(baseAsset, quoteAsset);

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTradeUpdatesAsync(string symbol, Action<DataEvent<BexcTrade>> handler, CancellationToken ct = default)
    {
        var subscription = new BexcSubscription<BexcTrade>(_logger, "trade_update", symbol, (time, raw, trade) =>
            handler(new DataEvent<BexcTrade>(BexcExchange.ExchangeName, trade, time, raw)
                .WithStreamId("trade_update")
                .WithSymbol(trade.Symbol)
                .WithUpdateType(SocketUpdateType.Update)
                .WithDataTimestamp(trade.Timestamp, GetTimeOffset())));
        return SubscribeAsync(_streamAddress, subscription, ct);
    }

    /// <inheritdoc />
    public Task<WebSocketResult<UpdateSubscription>> SubscribeToTickerUpdatesAsync(Action<DataEvent<BexcTickerUpdate>> handler, CancellationToken ct = default)
    {
        var subscription = new BexcSubscription<BexcTickerUpdate>(_logger, "ticker_update", null, (time, raw, update) =>
            handler(new DataEvent<BexcTickerUpdate>(BexcExchange.ExchangeName, update, time, raw)
                .WithStreamId("ticker_update")
                .WithUpdateType(update.Delta ? SocketUpdateType.Update : SocketUpdateType.Snapshot)));
        return SubscribeAsync(_streamAddress, subscription, ct);
    }
}
