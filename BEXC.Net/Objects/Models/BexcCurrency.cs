using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Models;

/// <summary>
/// A BEXC currency and the networks available for transfers.
/// </summary>
public sealed class BexcCurrency
{
    /// <summary>
    /// [<c>id</c>] Currency identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// [<c>code</c>] Asset code used by spot markets.
    /// </summary>
    [JsonPropertyName("code")]
    public required string Code { get; set; }

    /// <summary>
    /// [<c>name</c>] Display name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// [<c>active</c>] Whether the currency is active.
    /// </summary>
    [JsonPropertyName("active")]
    public required bool Active { get; set; }

    /// <summary>
    /// [<c>fee</c>] Withdrawal fee.
    /// </summary>
    [JsonPropertyName("fee")]
    public required decimal Fee { get; set; }

    /// <summary>
    /// [<c>precision</c>] Decimal precision.
    /// </summary>
    [JsonPropertyName("precision")]
    public required int Precision { get; set; }

    /// <summary>
    /// [<c>deposit</c>] Whether deposits are enabled.
    /// </summary>
    [JsonPropertyName("deposit")]
    public required bool DepositEnabled { get; set; }

    /// <summary>
    /// [<c>withdraw</c>] Whether withdrawals are enabled.
    /// </summary>
    [JsonPropertyName("withdraw")]
    public required bool WithdrawalEnabled { get; set; }

    /// <summary>
    /// [<c>limits</c>] Transfer limits.
    /// </summary>
    [JsonPropertyName("limits")]
    public required BexcTransferLimits Limits { get; set; }

    /// <summary>
    /// [<c>networks</c>] Transfer networks.
    /// </summary>
    [JsonPropertyName("networks")]
    public required BexcNetwork[] Networks { get; set; }
}
