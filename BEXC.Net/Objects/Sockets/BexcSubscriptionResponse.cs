using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Sockets;

/// <summary>
/// Receipt fields used to correlate the initial book snapshot or subscription error.
/// </summary>
internal sealed class BexcSubscriptionResponse
{
    /// <summary>
    /// [<c>type</c>] Message type.
    /// </summary>
    [JsonPropertyName("type")]
    public required string Type { get; set; }

    /// <summary>
    /// [<c>symbol</c>] Requested trading pair.
    /// </summary>
    [JsonPropertyName("symbol")]
    public string? Symbol { get; set; }

    /// <summary>
    /// [<c>snapshot</c>] Only an initial book snapshot confirms the pair subscription.
    /// </summary>
    [JsonPropertyName("snapshot")]
    public bool? Snapshot { get; set; }

    /// <summary>
    /// [<c>code</c>] Error code.
    /// </summary>
    [JsonPropertyName("code")]
    public string? Code { get; set; }

    /// <summary>
    /// [<c>message</c>] Error description.
    /// </summary>
    [JsonPropertyName("message")]
    public string? Message { get; set; }
}
