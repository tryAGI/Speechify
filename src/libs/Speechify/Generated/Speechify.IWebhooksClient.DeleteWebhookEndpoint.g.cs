#nullable enable

namespace Speechify
{
    public partial interface IWebhooksClient
    {
        /// <summary>
        /// Delete webhook endpoint<br/>
        /// Delete an endpoint. We stop sending to it at once.
        /// </summary>
        /// <param name="webhookEndpointId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteWebhookEndpointAsync(
            string webhookEndpointId,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete webhook endpoint<br/>
        /// Delete an endpoint. We stop sending to it at once.
        /// </summary>
        /// <param name="webhookEndpointId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse> DeleteWebhookEndpointAsResponseAsync(
            string webhookEndpointId,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}