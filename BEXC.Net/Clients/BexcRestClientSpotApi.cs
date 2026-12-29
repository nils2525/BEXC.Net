using BEXC.Net.Clients.MessageHandlers;
using BEXC.Net.Interfaces.Clients;
using BEXC.Net.Objects.Models;
using BEXC.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Interfaces;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.SharedApis;
using Microsoft.Extensions.Logging;

namespace BEXC.Net.Clients;

/// <inheritdoc />
internal sealed class BexcRestClientSpotApi : RestApiClient<BexcEnvironment, BexcCredentials>, IBexcRestClientSpotApi
{
    private static readonly RequestDefinitionCache _definitions = new();

    /// <inheritdoc />
    protected override IRestMessageHandler MessageHandler { get; } = new BexcRestMessageHandler();

    /// <summary>
    /// Create the public spot transport.
    /// </summary>
    internal BexcRestClientSpotApi(ILoggerFactory? loggerFactory, HttpClient? httpClient, BexcRestOptions options)
        : base(loggerFactory, BexcExchange.ExchangeName, httpClient, options.Environment.RestBaseAddress, options, options.SpotOptions)
    {
    }

    /// <inheritdoc />
    protected override IMessageSerializer CreateSerializer() => new SystemTextJsonMessageSerializer(SerializerOptions.WithConverters(BexcExchange.SerializerContext));

    /// <inheritdoc />
    public override string FormatSymbol(string baseAsset, string quoteAsset, TradingMode tradingMode, DateTime? deliverDate = null)
        => BexcExchange.FormatSymbol(baseAsset, quoteAsset);

    /// <inheritdoc />
    public Task<HttpResult<BexcCurrency[]>> GetCurrenciesAsync(CancellationToken ct = default)
    {
        var request = _definitions.GetOrCreate(HttpMethod.Get, BaseAddress, "api/v1/currencies", BexcExchange.RateLimiter.Rest, 1, false);
        return SendAsync<BexcCurrency[]>(request, null, ct);
    }

    /// <inheritdoc />
    public Task<HttpResult<BexcMarkets>> GetMarketsAsync(CancellationToken ct = default)
    {
        var request = _definitions.GetOrCreate(HttpMethod.Get, BaseAddress, "api/v1/markets", BexcExchange.RateLimiter.Rest, 1, false);
        return SendAsync<BexcMarkets>(request, null, ct);
    }

    /// <inheritdoc />
    public Task<HttpResult<BexcServerTime>> GetServerTimeAsync(CancellationToken ct = default)
    {
        var request = _definitions.GetOrCreate(HttpMethod.Get, BaseAddress, "api/v1/time", BexcExchange.RateLimiter.Rest, 1, false,
            preventCaching: true, preventRequestCoalescing: true);
        return SendAsync<BexcServerTime>(request, null, ct);
    }

    /// <inheritdoc />
    protected override async Task<HttpResult<DateTime>> GetServerTimestampAsync()
    {
        var result = await GetServerTimeAsync().ConfigureAwait(false);
        return result.Success
            ? HttpResult.Ok(result, DateTimeOffset.FromUnixTimeMilliseconds(result.Data.ServerTime).UtcDateTime)
            : HttpResult.Fail<DateTime>(result);
    }

    /// <inheritdoc />
    public Task<HttpResult<BexcOrderBook>> GetOrderBookAsync(string symbol, int depth, CancellationToken ct = default)
    {
        var parameters = new Parameters(ParameterSerializationSettings.Default) { { "depth", depth } };
        var request = _definitions.GetOrCreate(HttpMethod.Get, BaseAddress, $"api/v1/orderbook/{Uri.EscapeDataString(symbol)}",
            BexcExchange.RateLimiter.Rest, 1, false, identifier: "api/v1/orderbook/{symbol}", cacheDefinition: false);
        return SendAsync<BexcOrderBook>(request, parameters, ct);
    }
}
