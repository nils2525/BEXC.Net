using System.Text.Json.Serialization;

namespace BEXC.Net.Objects.Models;

/// <summary>
/// Exchange clock response.
/// </summary>
public sealed class BexcServerTime
{
    /// <summary>
    /// [<c>server_time</c>] Unix time in milliseconds.
    /// </summary>
    [JsonPropertyName("server_time")]
    public required long ServerTime { get; set; }
}
