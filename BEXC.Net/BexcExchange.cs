using BEXC.Net.Converters;
using CryptoExchange.Net.Converters;
using System.Text.Json.Serialization;

namespace BEXC.Net;

/// <summary>
/// BEXC spot exchange settings. See <see href="https://bexc.io/api-docs">API documentation</see>.
/// </summary>
public static class BexcExchange
{
    /// <summary>
    /// Exchange identifier.
    /// </summary>
    public const string ExchangeName = "Bexc";

    /// <summary>
    /// BEXC rejects the 31st symbol on a socket with MAX_SUBSCRIPTIONS.
    /// </summary>
    internal const int MaxSubscriptions = 30;

    /// <summary>
    /// Shared serializer metadata.
    /// </summary>
    internal static JsonSerializerContext SerializerContext { get; } = JsonSerializerContextCache.GetOrCreate<BexcSourceGenerationContext>();

    /// <summary>
    /// Shared limits for public requests.
    /// </summary>
    public static BexcRateLimiters RateLimiter { get; } = new();

    /// <summary>
    /// Format the asset codes as a BEXC trading pair.
    /// </summary>
    public static string FormatSymbol(string baseAsset, string quoteAsset) => $"{baseAsset}_{quoteAsset}".ToUpperInvariant();
}
