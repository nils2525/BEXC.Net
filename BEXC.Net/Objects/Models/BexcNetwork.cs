using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Models;

/// <summary>
/// Network-specific availability for a currency.
/// </summary>
public sealed class BexcNetwork
{
    /// <summary>
    /// [<c>id</c>] Network identifier.
    /// </summary>
    [JsonPropertyName("id")]
    public required string Id { get; set; }

    /// <summary>
    /// [<c>network</c>] Network code.
    /// </summary>
    [JsonPropertyName("network")]
    public required string Network { get; set; }

    /// <summary>
    /// [<c>name</c>] Display name.
    /// </summary>
    [JsonPropertyName("name")]
    public required string Name { get; set; }

    /// <summary>
    /// [<c>active</c>] Whether the network is active.
    /// </summary>
    [JsonPropertyName("active")]
    public required bool Active { get; set; }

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
    /// [<c>fee</c>] Withdrawal fee in this asset.
    /// </summary>
    [JsonPropertyName("fee")]
    public required decimal Fee { get; set; }
}
