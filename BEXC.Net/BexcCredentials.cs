using CryptoExchange.Net.Authentication;

namespace BEXC.Net;

/// <summary>
/// Credential holder for the CryptoExchange.Net client provider. Public market data uses no credentials.
/// </summary>
public sealed class BexcCredentials : ApiCredentials
{
    private readonly HMACCredential _credential;

    /// <summary>
    /// Store the credentials associated with a client.
    /// </summary>
    public BexcCredentials(HMACCredential credential)
    {
        _credential = credential;
    }

    /// <inheritdoc />
    public override ApiCredentials Copy() => new BexcCredentials(_credential);

    /// <inheritdoc />
    public override void Validate() => _credential.Validate();
}
