using BEXC.Net.Objects.Models;
using BEXC.Net.Objects.Sockets;
using CryptoExchange.Net.Converters.MessageParsing.DynamicConverters;
using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using System.Text.Json;

namespace BEXC.Net.Clients.MessageHandlers;

/// <summary>
/// BEXC returns no client request id. Route pair responses and executions by their native symbol.
/// </summary>
internal sealed class BexcSocketMessageHandler : JsonSocketMessageHandler
{
    /// <inheritdoc />
    public override JsonSerializerOptions Options { get; } = SerializerOptions.WithConverters(BexcExchange.SerializerContext);

    /// <inheritdoc />
    protected override MessageTypeDefinition[] TypeEvaluators { get; } =
    [
        new MessageTypeDefinition
        {
            ForceIfFound = true,
            Fields = [new PropertyFieldReference("type")],
            TypeIdentifierCallback = fields => fields.FieldValue("type")!
        }
    ];

    /// <inheritdoc />
    public override string? GetTopicFilter(object deserializedObject) => deserializedObject switch
    {
        BexcTrade trade => trade.Symbol,
        BexcSubscriptionResponse response => response.Symbol,
        _ => null
    };
}
