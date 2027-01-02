#nullable enable

namespace Speechify
{
    public partial interface IWebhooksClient
    {
        /// <summary>
        /// List webhook endpoints<br/>
        /// Your workspace's webhook endpoints, 50 at a time or up to 200 with `limit`. While<br/>
        /// `has_more` is true, send `next_cursor` as `cursor`. `project_id` filters by project.<br/>
        /// The `secret` is never in this list.
        /// </summary>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="projectId">
        /// Example: proj_01arz3ndektsv4rrffq69g5fav
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.ListWebhookEndpointsResponse> ListWebhookEndpointsAsync(
            string? cursor = default,
            int? limit = default,
            string? projectId = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List webhook endpoints<br/>
        /// Your workspace's webhook endpoints, 50 at a time or up to 200 with `limit`. While<br/>
        /// `has_more` is true, send `next_cursor` as `cursor`. `project_id` filters by project.<br/>
        /// The `secret` is never in this list.
        /// </summary>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="projectId">
        /// Example: proj_01arz3ndektsv4rrffq69g5fav
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.ListWebhookEndpointsResponse>> ListWebhookEndpointsAsResponseAsync(
            string? cursor = default,
            int? limit = default,
            string? projectId = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}