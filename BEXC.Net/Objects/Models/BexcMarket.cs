using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Models;

/// <summary>
/// Configuration of one spot market.
/// </summary>
public sealed class BexcMarket
{
    /// <summary>
    /// [<c>id</c>] Market identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public required long Id { get; set; }

    /// <summary>
    /// [<c>symbol</c>] Trading pair.
    /// </summary>
    [JsonPropertyName("symbol")]
    public required string Symbol { get; set; }

    /// <summary>
    /// [<c>base_asset</c>] Base asset code.
    /// </summary>
    [JsonPropertyName("base_asset")]
    public required string BaseAsset { get; set; }

    /// <summary>
    /// [<c>quote_asset</c>] Quote asset code.
    /// </summary>
    [JsonPropertyName("quote_asset")]
    public required string QuoteAsset { get; set; }

    /// <summary>
    /// [<c>is_active</c>] Whether the market is active.
    /// </summary>
    [JsonPropertyName("is_active")]
    public required bool Active { get; set; }

    /// <summary>
    /// [<c>status</c>] Trading status.
    /// </summary>
    [JsonPropertyName("status")]
    public required string Status { get; set; }

    /// <summary>
    /// [<c>price_precision</c>] Price decimal places.
    /// </summary>
    [JsonPropertyName("price_precision")]
    public required int PricePrecision { get; set; }

    /// <summary>
    /// [<c>quantity_precision</c>] Quantity decimal places.
    /// </summary>
    [JsonPropertyName("quantity_precision")]
    public required int QuantityPrecision { get; set; }

    /// <summary>
    /// [<c>tick_size</c>] Price increment.
    /// </summary>
    [JsonPropertyName("tick_size")]
    public required decimal TickSize { get; set; }

    /// <summary>
    /// [<c>step_size</c>] Quantity increment.
    /// </summary>
    [JsonPropertyName("step_size")]
    public required decimal StepSize { get; set; }

    /// <summary>
    /// [<c>min_qty</c>] Minimum quantity in base units.
    /// </summary>
    [JsonPropertyName("min_qty")]
    public required decimal MinQuantity { get; set; }

    /// <summary>
    /// [<c>min_quantity</c>] Minimum base quantity as published under the long field name.
    /// </summary>
    [JsonPropertyName("min_quantity")]
    public required decimal MinimumQuantity { get; set; }

    /// <summary>
    /// [<c>max_qty</c>] Maximum quantity in base units.
    /// </summary>
    [JsonPropertyName("max_qty")]
    public required decimal MaxQuantity { get; set; }

    /// <summary>
    /// [<c>maker_fee</c>] Maker fee ratio.
    /// </summary>
    [JsonPropertyName("maker_fee")]
    public required decimal MakerFee { get; set; }

    /// <summary>
    /// [<c>taker_fee</c>] Taker fee ratio.
    /// </summary>
    [JsonPropertyName("taker_fee")]
    public required decimal TakerFee { get; set; }

    /// <summary>
    /// [<c>price_band_ratio</c>] Allowed price band ratio.
    /// </summary>
    [JsonPropertyName("price_band_ratio")]
    public required decimal PriceBandRatio { get; set; }

    /// <summary>
    /// [<c>protected_pair</c>] Whether pair protection applies.
    /// </summary>
    [JsonPropertyName("protected_pair")]
    public required bool ProtectedPair { get; set; }

    /// <summary>
    /// [<c>force_post_only_sell</c>] Whether sells must be post-only.
    /// </summary>
    [JsonPropertyName("force_post_only_sell")]
    public required bool ForcePostOnlySell { get; set; }

    /// <summary>
    /// [<c>allowed_buy_order_types</c>] Supported buy order types.
    /// </summary>
    [JsonPropertyName("allowed_buy_order_types")]
    public required string[] AllowedBuyOrderTypes { get; set; }

    /// <summary>
    /// [<c>allowed_sell_order_types</c>] Supported sell order types.
    /// </summary>
    [JsonPropertyName("allowed_sell_order_types")]
    public required string[] AllowedSellOrderTypes { get; set; }

    /// <summary>
    /// [<c>allowed_tifs</c>] Allowed time-in-force values.
    /// </summary>
    [JsonPropertyName("allowed_tifs")]
    public required string[] AllowedTimeInForce { get; set; }

    /// <summary>
    /// [<c>allowed_buy_tifs</c>] Allowed buy time-in-force values.
    /// </summary>
    [JsonPropertyName("allowed_buy_tifs")]
    public required string[] AllowedBuyTimeInForce { get; set; }

    /// <summary>
    /// [<c>allowed_sell_tifs</c>] Allowed sell time-in-force values.
    /// </summary>
    [JsonPropertyName("allowed_sell_tifs")]
    public required string[] AllowedSellTimeInForce { get; set; }
}
