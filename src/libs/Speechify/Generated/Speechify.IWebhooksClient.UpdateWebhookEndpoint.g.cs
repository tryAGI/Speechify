#nullable enable

namespace Speechify
{
    public partial interface IWebhooksClient
    {
        /// <summary>
        /// Update webhook endpoint<br/>
        /// Change an endpoint. A field you leave out stays as it is. Set `disabled` to pause it<br/>
        /// without deleting it.
        /// </summary>
        /// <param name="webhookEndpointId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WebhookEndpoint> UpdateWebhookEndpointAsync(
            string webhookEndpointId,

            global::Speechify.UpdateWebhookEndpointRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update webhook endpoint<br/>
        /// Change an endpoint. A field you leave out stays as it is. Set `disabled` to pause it<br/>
        /// without deleting it.
        /// </summary>
        /// <param name="webhookEndpointId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.WebhookEndpoint>> UpdateWebhookEndpointAsResponseAsync(
            string webhookEndpointId,

            global::Speechify.UpdateWebhookEndpointRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update webhook endpoint<br/>
        /// Change an endpoint. A field you leave out stays as it is. Set `disabled` to pause it<br/>
        /// without deleting it.
        /// </summary>
        /// <param name="webhookEndpointId"></param>
        /// <param name="url">
        /// HTTPS destination for event deliveries. Must be a publicly<br/>
        /// reachable host: loopback, private, link-local, and cloud-metadata<br/>
        /// addresses (and reserved hostnames like `localhost`) are rejected.<br/>
        /// Example: https://example.com/speechify/webhooks
        /// </param>
        /// <param name="projectId">
        /// Moves the endpoint to one project's events, or with `null` to every project's.<br/>
        /// Its secret and history stay, so your server needs no change. An unknown id<br/>
        /// returns `404 project_not_found`. A project's key can only choose its own<br/>
        /// project.<br/>
        /// Example: proj_01arz3ndektsv4rrffq69g5fav
        /// </param>
        /// <param name="enabledEvents"></param>
        /// <param name="include">
        /// Extra data to add to each event. `[]` removes it all.
        /// </param>
        /// <param name="apiVersion">
        /// The API version to write events in, as `YYYY-MM-DD`.<br/>
        /// Example: 2026-06-28
        /// </param>
        /// <param name="description"></param>
        /// <param name="disabled"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WebhookEndpoint> UpdateWebhookEndpointAsync(
            string webhookEndpointId,
            string? url = default,
            string? projectId = default,
            global::System.Collections.Generic.IList<string>? enabledEvents = default,
            global::System.Collections.Generic.IList<string>? include = default,
            global::System.DateTime? apiVersion = default,
            string? description = default,
            bool? disabled = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}