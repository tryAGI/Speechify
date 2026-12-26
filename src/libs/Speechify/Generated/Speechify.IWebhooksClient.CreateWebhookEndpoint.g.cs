#nullable enable

namespace Speechify
{
    public partial interface IWebhooksClient
    {
        /// <summary>
        /// Create webhook endpoint<br/>
        /// Add an address that receives your events. The reply has the signing `secret`, once:<br/>
        /// store it. If you lose it, rotate it.<br/>
        /// List the events you want in `enabled_events`, or send `["*"]` for all of them.<br/>
        /// `project_id` limits the endpoint to one project. A workspace can have 50 endpoints.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WebhookEndpoint> CreateWebhookEndpointAsync(

            global::Speechify.CreateWebhookEndpointRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create webhook endpoint<br/>
        /// Add an address that receives your events. The reply has the signing `secret`, once:<br/>
        /// store it. If you lose it, rotate it.<br/>
        /// List the events you want in `enabled_events`, or send `["*"]` for all of them.<br/>
        /// `project_id` limits the endpoint to one project. A workspace can have 50 endpoints.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.WebhookEndpoint>> CreateWebhookEndpointAsResponseAsync(

            global::Speechify.CreateWebhookEndpointRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create webhook endpoint<br/>
        /// Add an address that receives your events. The reply has the signing `secret`, once:<br/>
        /// store it. If you lose it, rotate it.<br/>
        /// List the events you want in `enabled_events`, or send `["*"]` for all of them.<br/>
        /// `project_id` limits the endpoint to one project. A workspace can have 50 endpoints.
        /// </summary>
        /// <param name="url">
        /// The address to send events to. It must use HTTPS and be reachable from the<br/>
        /// internet.<br/>
        /// Example: https://example.com/speechify/webhooks
        /// </param>
        /// <param name="projectId">
        /// Limits the endpoint to one project's events. Leave it out for every project's.<br/>
        /// An unknown id returns `404 project_not_found`. A project's key can only make<br/>
        /// endpoints for its own project.<br/>
        /// Example: proj_01arz3ndektsv4rrffq69g5fav
        /// </param>
        /// <param name="enabledEvents">
        /// The events you want, or `["*"]` for all of them.<br/>
        /// Example: [project.spend_budget.warning]
        /// </param>
        /// <param name="include">
        /// Extra data to add to each event. See `include` of the endpoint.<br/>
        /// Example: []
        /// </param>
        /// <param name="apiVersion">
        /// The API version to write events in, as `YYYY-MM-DD`. Leave it out for your<br/>
        /// workspace's current one.<br/>
        /// Example: 2026-06-28
        /// </param>
        /// <param name="description"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WebhookEndpoint> CreateWebhookEndpointAsync(
            string url,
            global::System.Collections.Generic.IList<string> enabledEvents,
            string? projectId = default,
            global::System.Collections.Generic.IList<string>? include = default,
            global::System.DateTime? apiVersion = default,
            string? description = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}