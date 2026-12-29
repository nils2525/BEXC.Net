using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Sockets;

/// <summary>
/// Subscribe to or unsubscribe from a pair or the ticker channel.
/// </summary>
internal sealed class BexcSocketRequest
{
    /// <summary>
    /// [<c>action</c>] Operation.
    /// </summary>
    [JsonPropertyName("action")]
    public required string Action { get; set; }

    /// <summary>
    /// [<c>symbol</c>] Trading pair for a pair subscription.
    /// </summary>
    [JsonPropertyName("symbol")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Symbol { get; set; }

    /// <summary>
    /// [<c>channel</c>] Channel for an all-market subscription.
    /// </summary>
    [JsonPropertyName("channel")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Channel { get; set; }
}
