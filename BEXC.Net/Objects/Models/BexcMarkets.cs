using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Models;

/// <summary>
/// The full spot market list.
/// </summary>
public sealed class BexcMarkets
{
    /// <summary>
    /// [<c>count</c>] Market count.
    /// </summary>
    [JsonPropertyName("count")]
    public required int Count { get; set; }

    /// <summary>
    /// [<c>markets</c>] Spot markets.
    /// </summary>
    [JsonPropertyName("markets")]
    public required BexcMarket[] Markets { get; set; }
}
