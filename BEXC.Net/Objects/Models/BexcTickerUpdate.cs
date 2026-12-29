using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Models;

/// <summary>
/// Initial ticker snapshot or a batch of changed rows.
/// </summary>
public sealed class BexcTickerUpdate
{
    /// <summary>
    /// [<c>type</c>] Message type.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; set; }

    /// <summary>
    /// [<c>delta</c>] Whether this is an incremental update.
    /// </summary>
    [JsonPropertyName("delta")]
    public required bool Delta { get; set; }

    /// <summary>
    /// [<c>tickers</c>] Ticker rows.
    /// </summary>
    [JsonPropertyName("tickers")]
    public required BexcTicker[] Tickers { get; set; }

    /// <summary>
    /// [<c>removed</c>] Removed symbols when supplied.
    /// </summary>
    [JsonPropertyName("removed")]
    public string[]? Removed { get; set; }
}
