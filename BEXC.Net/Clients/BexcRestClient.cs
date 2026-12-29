using BEXC.Net.Interfaces.Clients;
using BEXC.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BEXC.Net.Clients;

/// <inheritdoc />
public sealed class BexcRestClient : BaseRestClient<BexcEnvironment, BexcCredentials>, IBexcRestClient
{
    /// <inheritdoc />
    public IBexcRestClientSpotApi SpotApi { get; }

    /// <summary>
    /// Create a public spot client with optional custom settings.
    /// </summary>
    public BexcRestClient(Action<BexcRestOptions>? configure = null)
        : this(null, null, Options.Create(BexcOptions.Create(o => configure?.Invoke(o.Rest)).Rest))
    {
    }

    /// <summary>
    /// Create a client with the configured transport and logging services.
    /// </summary>
    public BexcRestClient(HttpClient? httpClient, ILoggerFactory? loggerFactory, IOptions<BexcRestOptions> options)
        : base(loggerFactory, BexcExchange.ExchangeName)
    {
        Initialize(options.Value);
        SpotApi = AddApiClient(new BexcRestClientSpotApi(loggerFactory, httpClient, options.Value));
    }
}
