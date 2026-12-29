using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Models;

/// <summary>
/// Transfer amount bounds supplied by the exchange.
/// </summary>
public sealed class BexcLimits
{
    /// <summary>
    /// [<c>min</c>] Minimum amount if supplied.
    /// </summary>
    [JsonPropertyName("min")]
    public decimal? Minimum { get; set; }

    /// <summary>
    /// [<c>max</c>] Maximum amount if supplied.
    /// </summary>
    [JsonPropertyName("max")]
    public decimal? Maximum { get; set; }
}
