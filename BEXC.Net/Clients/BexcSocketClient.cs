using BEXC.Net.Interfaces.Clients;
using BEXC.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BEXC.Net.Clients;

/// <inheritdoc />
public sealed class BexcSocketClient : BaseSocketClient<BexcEnvironment, BexcCredentials>, IBexcSocketClient
{
    /// <inheritdoc />
    public IBexcSocketClientSpotApi SpotApi { get; }

    /// <summary>
    /// Create a public spot client with optional custom settings.
    /// </summary>
    public BexcSocketClient(Action<BexcSocketOptions>? configure = null)
        : this(Options.Create(BexcOptions.Create(o => configure?.Invoke(o.Socket)).Socket))
    {
    }

    /// <summary>
    /// Create a client with the configured transport and logging services.
    /// </summary>
    public BexcSocketClient(IOptions<BexcSocketOptions> options, ILoggerFactory? loggerFactory = null)
        : base(loggerFactory, BexcExchange.ExchangeName)
    {
        Initialize(options.Value);
        SpotApi = AddApiClient(new BexcSocketClientSpotApi(loggerFactory, options.Value));
    }
}
