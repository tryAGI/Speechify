#nullable enable

namespace Speechify
{
    public partial interface IWebhooksClient
    {
        /// <summary>
        /// Rotate webhook endpoint secret<br/>
        /// Get a new signing secret. You see it once, in `secret`. We stop signing with the old<br/>
        /// one at once, so let your server accept both while you switch.
        /// </summary>
        /// <param name="webhookEndpointId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WebhookEndpoint> RotateWebhookEndpointSecretAsync(
            string webhookEndpointId,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Rotate webhook endpoint secret<br/>
        /// Get a new signing secret. You see it once, in `secret`. We stop signing with the old<br/>
        /// one at once, so let your server accept both while you switch.
        /// </summary>
        /// <param name="webhookEndpointId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.WebhookEndpoint>> RotateWebhookEndpointSecretAsResponseAsync(
            string webhookEndpointId,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}