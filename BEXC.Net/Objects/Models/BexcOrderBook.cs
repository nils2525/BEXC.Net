using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Models;

/// <summary>
/// A spot order book snapshot.
/// </summary>
public sealed class BexcOrderBook
{
    /// <summary>
    /// [<c>symbol</c>] Trading pair.
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol { get; set; }

    /// <summary>
    /// [<c>last_update_id</c>] Latest update identifier.
    /// </summary>
    [JsonPropertyName("last_update_id")]
    public required long LastUpdateId { get; set; }

    /// <summary>
    /// [<c>bids</c>] Buy levels.
    /// </summary>
    [JsonPropertyName("bids")]
    public required BexcOrderBookEntry[] Bids { get; set; }

    /// <summary>
    /// [<c>asks</c>] Sell levels.
    /// </summary>
    [JsonPropertyName("asks")]
    public required BexcOrderBookEntry[] Asks { get; set; }
}
