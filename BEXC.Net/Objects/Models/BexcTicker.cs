using CryptoExchange.Net.Converters;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Models;

/// <summary>
/// A compact BEXC terminal ticker row.
/// </summary>
[JsonConverter(typeof(ArrayConverter<BexcTicker>))]
public sealed class BexcTicker
{
    /// <summary>
    /// [<c>0</c>] Trading pair.
    /// </summary>
    [ArrayProperty(0)]
    public string Symbol { get; set; } = null!;

    /// <summary>
    /// [<c>1</c>] Last price.
    /// </summary>
    [ArrayProperty(1)]
    public decimal LastPrice { get; set; }

    /// <summary>
    /// [<c>2</c>] 24-hour price change in percentage points.
    /// </summary>
    [ArrayProperty(2)]
    public decimal PriceChangePercentage { get; set; }

    /// <summary>
    /// [<c>3</c>] 24-hour base volume.
    /// </summary>
    [ArrayProperty(3)]
    public decimal Volume { get; set; }

    /// <summary>
    /// [<c>4</c>] 24-hour quote volume.
    /// </summary>
    [ArrayProperty(4)]
    public decimal QuoteVolume { get; set; }

    /// <summary>
    /// [<c>5</c>] 24-hour high.
    /// </summary>
    [ArrayProperty(5)]
    public decimal HighPrice { get; set; }

    /// <summary>
    /// [<c>6</c>] 24-hour low.
    /// </summary>
    [ArrayProperty(6)]
    public decimal LowPrice { get; set; }

    /// <summary>
    /// [<c>7</c>] Whether the ticker is warming up.
    /// </summary>
    [ArrayProperty(7)]
    public bool Warming { get; set; }
}
