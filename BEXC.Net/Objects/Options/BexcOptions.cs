using CryptoExchange.Net.Objects.Options;

namespace BEXC.Net.Objects.Options;

/// <summary>
/// BEXC client settings.
/// </summary>
public sealed class BexcOptions : LibraryOptions<BexcRestOptions, BexcSocketOptions, BexcCredentials, BexcEnvironment>
{
    /// <summary>
    /// Apply shared settings where a transport has no override.
    /// </summary>
    public static BexcOptions Create(Action<BexcOptions>? configure = null)
    {
        var options = new BexcOptions();
        options.Rest.Environment = null!;
        options.Socket.Environment = null!;
        configure?.Invoke(options);
        options.Rest.Environment ??= options.Environment ?? BexcEnvironment.Live;
        options.Socket.Environment ??= options.Environment ?? BexcEnvironment.Live;
        options.Rest.ApiCredentials ??= options.ApiCredentials;
        options.Socket.ApiCredentials ??= options.ApiCredentials;
        return options;
    }
}
