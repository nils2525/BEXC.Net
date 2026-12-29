using BEXC.Net.Clients;
using BEXC.Net.Interfaces.Clients;
using BEXC.Net.Objects.Options;
using CryptoExchange.Net;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace Microsoft.Extensions.DependencyInjection;

/// <summary>
/// BEXC client registrations.
/// </summary>
public static class ServiceCollectionExtensions
{
    /// <summary>
    /// Register public spot clients and the client provider.
    /// </summary>
    public static IServiceCollection AddBexc(this IServiceCollection services, Action<BexcOptions>? configure = null)
    {
        var options = BexcOptions.Create(configure);
        services.AddSingleton(Options.Options.Create(options));
        services.AddSingleton(Options.Options.Create(options.Rest));
        services.AddSingleton(Options.Options.Create(options.Socket));
        services.AddHttpClient<IBexcRestClient, BexcRestClient>((client, provider) =>
        {
            var rest = provider.GetRequiredService<IOptions<BexcRestOptions>>();
            client.Timeout = rest.Value.RequestTimeout;
            return new BexcRestClient(client, provider.GetRequiredService<ILoggerFactory>(), rest);
        }).ConfigurePrimaryHttpMessageHandler(provider =>
            LibraryHelpers.CreateHttpClientMessageHandler(provider.GetRequiredService<IOptions<BexcRestOptions>>().Value))
            .SetHandlerLifetime(Timeout.InfiniteTimeSpan);

        services.Add(new ServiceDescriptor(typeof(IBexcSocketClient), provider => new BexcSocketClient(
            provider.GetRequiredService<IOptions<BexcSocketOptions>>(),
            provider.GetRequiredService<ILoggerFactory>()), options.SocketClientLifeTime ?? ServiceLifetime.Singleton));
        services.AddSingleton<IBexcUserClientProvider>(provider => new BexcUserClientProvider(
            provider.GetRequiredService<IHttpClientFactory>().CreateClient(nameof(IBexcRestClient)),
            provider.GetRequiredService<ILoggerFactory>(),
            provider.GetRequiredService<IOptions<BexcRestOptions>>(),
            provider.GetRequiredService<IOptions<BexcSocketOptions>>()));
        return services;
    }
}
