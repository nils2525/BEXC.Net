using CryptoExchange.Net.Converters.SystemTextJson;
using CryptoExchange.Net.Converters.SystemTextJson.MessageHandlers;
using CryptoExchange.Net.Objects;
using CryptoExchange.Net.Objects.Errors;
using System.Net.Http.Headers;
using System.Text.Json;

namespace BEXC.Net.Clients.MessageHandlers;

/// <summary>
/// Preserves native BEXC error codes for the caller.
/// </summary>
internal sealed class BexcRestMessageHandler : JsonRestMessageHandler
{
    /// <inheritdoc />
    public override JsonSerializerOptions Options { get; } = SerializerOptions.WithConverters(BexcExchange.SerializerContext);

    /// <inheritdoc />
    public override async ValueTask<Error> ParseErrorResponse(int httpStatusCode, HttpResponseHeaders responseHeaders, Stream responseStream)
    {
        var (error, document) = await GetJsonDocument(responseStream).ConfigureAwait(false);
        if (error != null)
            return error;

        using (document)
        {
            var root = document!.RootElement;
            if (root.ValueKind == JsonValueKind.Object && root.TryGetProperty("code", out var code) && root.TryGetProperty("error", out var message))
                return new ServerError(code.ToString(), new ErrorInfo(ErrorType.Unknown, message.ToString()));

            return new ServerError(httpStatusCode, new ErrorInfo(ErrorType.Unknown, root.ToString()));
        }
    }
}
