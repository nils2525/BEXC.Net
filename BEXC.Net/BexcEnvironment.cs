using CryptoExchange.Net.Objects;

namespace BEXC.Net;

/// <summary>
/// BEXC spot endpoints.
/// </summary>
public sealed class BexcEnvironment : TradeEnvironment
{
    /// <summary>
    /// Production endpoints used by the BEXC spot terminal.
    /// </summary>
    public static BexcEnvironment Live { get; } = new(TradeEnvironmentNames.Live, "https://api.bexc.io", "wss://engine-v3.bexc.io/ws");

    /// <summary>
    /// Public REST base address.
    /// </summary>
    public string RestBaseAddress { get; }

    /// <summary>
    /// Spot WebSocket address.
    /// </summary>
    public string SocketBaseAddress { get; }

    /// <summary>
    /// Create an environment with custom endpoint addresses.
    /// </summary>
    public BexcEnvironment(string name, string restBaseAddress, string socketBaseAddress) : base(name)
    {
        RestBaseAddress = restBaseAddress;
        SocketBaseAddress = socketBaseAddress;
    }
}
