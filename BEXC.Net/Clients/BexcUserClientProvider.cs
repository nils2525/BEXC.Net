using BEXC.Net.Interfaces.Clients;
using BEXC.Net.Objects.Options;
using CryptoExchange.Net.Clients;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace BEXC.Net.Clients;

/// <inheritdoc />
public sealed class BexcUserClientProvider : UserClientProvider<IBexcRestClient, IBexcSocketClient, BexcRestOptions, BexcSocketOptions, BexcCredentials, BexcEnvironment>, IBexcUserClientProvider
{
    /// <inheritdoc />
    public override string ExchangeName => BexcExchange.ExchangeName;

    /// <summary>
    /// Create a provider using the configured BEXC transports.
    /// </summary>
    public BexcUserClientProvider(HttpClient httpClient, ILoggerFactory? loggerFactory, IOptions<BexcRestOptions> restOptions, IOptions<BexcSocketOptions> socketOptions)
        : base(httpClient, loggerFactory, restOptions, socketOptions)
    {
    }

    /// <inheritdoc />
    protected override IBexcRestClient ConstructRestClient(HttpClient client, ILoggerFactory? loggerFactory, IOptions<BexcRestOptions> options)
        => new BexcRestClient(client, loggerFactory, options);

    /// <inheritdoc />
    protected override IBexcSocketClient ConstructSocketClient(ILoggerFactory? loggerFactory, IOptions<BexcSocketOptions> options)
        => new BexcSocketClient(options, loggerFactory);
}
