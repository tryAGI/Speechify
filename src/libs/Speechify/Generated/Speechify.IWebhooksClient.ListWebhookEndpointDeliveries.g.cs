#nullable enable

namespace Speechify
{
    public partial interface IWebhooksClient
    {
        /// <summary>
        /// List webhook endpoint deliveries<br/>
        /// What we sent to one endpoint, newest first, 50 at a time or up to 200 with `limit`.<br/>
        /// There is one row per event, updated when we try again.<br/>
        /// A row has exactly what we sent (`request_body`, `request_headers`) and what your<br/>
        /// server answered (`last_status_code`, `last_response_body`, `last_response_headers`),<br/>
        /// so you can check the signature and find the problem.<br/>
        /// An endpoint has no row for an event it was not meant to get, such as another<br/>
        /// project's.
        /// </summary>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="webhookEndpointId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.ListWebhookEndpointDeliveriesResponse> ListWebhookEndpointDeliveriesAsync(
            string webhookEndpointId,
            string? cursor = default,
            int? limit = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List webhook endpoint deliveries<br/>
        /// What we sent to one endpoint, newest first, 50 at a time or up to 200 with `limit`.<br/>
        /// There is one row per event, updated when we try again.<br/>
        /// A row has exactly what we sent (`request_body`, `request_headers`) and what your<br/>
        /// server answered (`last_status_code`, `last_response_body`, `last_response_headers`),<br/>
        /// so you can check the signature and find the problem.<br/>
        /// An endpoint has no row for an event it was not meant to get, such as another<br/>
        /// project's.
        /// </summary>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="webhookEndpointId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.ListWebhookEndpointDeliveriesResponse>> ListWebhookEndpointDeliveriesAsResponseAsync(
            string webhookEndpointId,
            string? cursor = default,
            int? limit = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}