using CryptoExchange.Net.Attributes;
using CryptoExchange.Net.Converters.SystemTextJson;
using System.Text.Json.Serialization;

namespace BEXC.Net.Enums;

/// <summary>
/// Aggressor side of an execution.
/// </summary>
[JsonConverter(typeof(EnumConverter<OrderSide>))]
public enum OrderSide
{
    /// <summary>
    /// [<c>buy</c>] The taker bought the base asset.
    /// </summary>
    [Map("buy")]
    Buy,

    /// <summary>
    /// [<c>sell</c>] The taker sold the base asset.
    /// </summary>
    [Map("sell")]
    Sell
}
