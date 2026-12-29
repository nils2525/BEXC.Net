using BEXC.Net.Objects.Models;
using BEXC.Net.Objects.Sockets;
using System.Text.Json.Serialization;

namespace BEXC.Net.Converters;

/// <summary>
/// Wire types used by the public spot clients.
/// </summary>
[JsonSerializable(typeof(BexcCurrency[]))]
[JsonSerializable(typeof(BexcMarkets))]
[JsonSerializable(typeof(BexcServerTime))]
[JsonSerializable(typeof(BexcOrderBook))]
[JsonSerializable(typeof(BexcTrade))]
[JsonSerializable(typeof(BexcTickerUpdate))]
[JsonSerializable(typeof(BexcSocketRequest))]
[JsonSerializable(typeof(BexcSubscriptionResponse))]
internal partial class BexcSourceGenerationContext : JsonSerializerContext
{
}
