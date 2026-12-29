using BEXC.Net.Enums;
using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Models;

/// <summary>
/// One spot execution from the pair stream.
/// </summary>
public sealed class BexcTrade
{
    /// <summary>
    /// [<c>type</c>] Message type.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; set; }

    /// <summary>
    /// [<c>symbol</c>] Trading pair.
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol { get; set; }

    /// <summary>
    /// [<c>trade_id</c>] Execution identifier.
    /// </summary>
    [JsonPropertyName("trade_id")]
    public required string TradeId { get; set; }

    /// <summary>
    /// [<c>price</c>] Trade price.
    /// </summary>
    [JsonPropertyName("price")]
    public required decimal Price { get; set; }

    /// <summary>
    /// [<c>quantity</c>] Base quantity.
    /// </summary>
    [JsonPropertyName("quantity")]
    public required decimal Quantity { get; set; }

    /// <summary>
    /// [<c>taker_side</c>] Aggressor side.
    /// </summary>
    [JsonPropertyName("taker_side")]
    public required OrderSide TakerSide { get; set; }

    /// <summary>
    /// [<c>timestamp</c>] UTC execution time.
    /// </summary>
    [JsonPropertyName("timestamp")]
    public required DateTime Timestamp { get; set; }
}
