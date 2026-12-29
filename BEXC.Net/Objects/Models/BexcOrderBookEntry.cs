using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Models;

/// <summary>
/// A price level of the spot order book.
/// </summary>
public sealed class BexcOrderBookEntry
{
    /// <summary>
    /// [<c>price</c>] Level price.
    /// </summary>
    [JsonPropertyName("price")]
    public required decimal Price { get; set; }

    /// <summary>
    /// [<c>quantity</c>] Total base quantity.
    /// </summary>
    [JsonPropertyName("quantity")]
    public required decimal Quantity { get; set; }

    /// <summary>
    /// [<c>order_count</c>] Number of orders.
    /// </summary>
    [JsonPropertyName("order_count")]
    public required int OrderCount { get; set; }
}
