#nullable enable

namespace Speechify
{
    public partial interface IApiKeysClient
    {
        /// <summary>
        /// Create Client Secret<br/>
        /// Create a short-lived secret that lets a browser or an app open a dictation, so your<br/>
        /// API key stays on your server.<br/>
        /// Call this from your server with a key that has `audio:all` or `audio:dictation`, and<br/>
        /// pass `value` to the client. A browser sends it as a WebSocket subprotocol: `new<br/>
        /// WebSocket(url, ["speechify", value])`. Any other client sends `Authorization: Bearer<br/>
        /// &lt;value&gt;`.<br/>
        /// - It opens dictations and nothing else, until it runs out. One that is already open<br/>
        ///   keeps going.<br/>
        /// - Its dictations are billed and limited like those of the key that made it, and<br/>
        ///   carry your `safety_identifier` if you set one.<br/>
        /// - It cannot be revoked, so keep `expires_in_seconds` short.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.ClientSecret> CreateClientSecretAsync(

            global::Speechify.CreateClientSecretRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Client Secret<br/>
        /// Create a short-lived secret that lets a browser or an app open a dictation, so your<br/>
        /// API key stays on your server.<br/>
        /// Call this from your server with a key that has `audio:all` or `audio:dictation`, and<br/>
        /// pass `value` to the client. A browser sends it as a WebSocket subprotocol: `new<br/>
        /// WebSocket(url, ["speechify", value])`. Any other client sends `Authorization: Bearer<br/>
        /// &lt;value&gt;`.<br/>
        /// - It opens dictations and nothing else, until it runs out. One that is already open<br/>
        ///   keeps going.<br/>
        /// - Its dictations are billed and limited like those of the key that made it, and<br/>
        ///   carry your `safety_identifier` if you set one.<br/>
        /// - It cannot be revoked, so keep `expires_in_seconds` short.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.ClientSecret>> CreateClientSecretAsResponseAsync(

            global::Speechify.CreateClientSecretRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Client Secret<br/>
        /// Create a short-lived secret that lets a browser or an app open a dictation, so your<br/>
        /// API key stays on your server.<br/>
        /// Call this from your server with a key that has `audio:all` or `audio:dictation`, and<br/>
        /// pass `value` to the client. A browser sends it as a WebSocket subprotocol: `new<br/>
        /// WebSocket(url, ["speechify", value])`. Any other client sends `Authorization: Bearer<br/>
        /// &lt;value&gt;`.<br/>
        /// - It opens dictations and nothing else, until it runs out. One that is already open<br/>
        ///   keeps going.<br/>
        /// - Its dictations are billed and limited like those of the key that made it, and<br/>
        ///   carry your `safety_identifier` if you set one.<br/>
        /// - It cannot be revoked, so keep `expires_in_seconds` short.
        /// </summary>
        /// <param name="scopes">
        /// What the secret may do, a subset of the scopes of the key creating it. Defaults to `["audio:dictation"]`.
        /// </param>
        /// <param name="expiresInSeconds">
        /// How long the secret opens dictations for, in seconds. Defaults to 600.<br/>
        /// Example: 600
        /// </param>
        /// <param name="safetyIdentifier">
        /// An id for one of your own users. Use it when many people share your Speechify<br/>
        /// workspace, such as in an app you sell.<br/>
        /// Send a hash of your user id, or any id that means nothing outside your system. Never<br/>
        /// send an email address, a name, a phone number or other personal data. Only letters,<br/>
        /// digits and `. _ - : | + / =` are allowed.<br/>
        /// We keep it with the request, even with zero data retention, so that abuse can be<br/>
        /// traced to one person instead of your whole workspace. Your workspace can have limits<br/>
        /// for each id (`429`), and a blocked id gets `403 safety_identifier_blocked` while<br/>
        /// everyone else goes on. [Safety<br/>
        /// identifiers](https://docs.speechify.ai/build/guides/concepts/safety-identifiers)<br/>
        /// Example: 5f2b9c1e7a4d8f03b6e2c9a1d7f40e85
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.ClientSecret> CreateClientSecretAsync(
            global::System.Collections.Generic.IList<global::Speechify.ClientSecretScope>? scopes = default,
            int? expiresInSeconds = default,
            string? safetyIdentifier = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}