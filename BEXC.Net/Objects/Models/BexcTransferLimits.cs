using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Models;

/// <summary>
/// Currency limits by transfer direction.
/// </summary>
public sealed class BexcTransferLimits
{
    /// <summary>
    /// [<c>withdraw</c>] Withdrawal limits.
    /// </summary>
    [JsonPropertyName("withdraw")]
    public required BexcLimits Withdrawal { get; set; }

    /// <summary>
    /// [<c>deposit</c>] Deposit limits.
    /// </summary>
    [JsonPropertyName("deposit")]
    public required BexcLimits Deposit { get; set; }
}
