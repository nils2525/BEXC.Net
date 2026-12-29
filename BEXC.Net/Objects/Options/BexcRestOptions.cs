using CryptoExchange.Net.Objects.Options;

namespace BEXC.Net.Objects.Options;

/// <summary>
/// BEXC Rest client settings.
/// </summary>
public sealed class BexcRestOptions : RestExchangeOptions<BexcEnvironment, BexcCredentials>
{
    /// <summary>
    /// Spot API settings.
    /// </summary>
    public RestApiOptions SpotOptions { get; } = new();

    /// <summary>
    /// Configure production spot defaults.
    /// </summary>
    public BexcRestOptions()
    {
        Environment = BexcEnvironment.Live;
    }
}
