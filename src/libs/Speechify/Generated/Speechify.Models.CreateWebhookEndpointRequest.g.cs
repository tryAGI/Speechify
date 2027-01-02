
#nullable enable

namespace Speechify
{
    /// <summary>
    /// Example: {"url":"https://example.com/speechify/webhooks","enabled_events":["project.spend_budget.warning"],"description":"Example description."}
    /// </summary>
    public sealed partial class CreateWebhookEndpointRequest
    {
        /// <summary>
        /// The address to send events to. It must use HTTPS and be reachable from the<br/>
        /// internet.<br/>
        /// Example: https://example.com/speechify/webhooks
        /// </summary>
        /// <example>https://example.com/speechify/webhooks</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// Limits the endpoint to one project's events. Leave it out for every project's.<br/>
        /// An unknown id returns `404 project_not_found`. A project's key can only make<br/>
        /// endpoints for its own project.<br/>
        /// Example: proj_01arz3ndektsv4rrffq69g5fav
        /// </summary>
        /// <example>proj_01arz3ndektsv4rrffq69g5fav</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        public string? ProjectId { get; set; }

        /// <summary>
        /// The events you want, or `["*"]` for all of them.<br/>
        /// Example: [project.spend_budget.warning]
        /// </summary>
        /// <example>[project.spend_budget.warning]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled_events")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> EnabledEvents { get; set; }

        /// <summary>
        /// Extra data to add to each event. See `include` of the endpoint.<br/>
        /// Example: []
        /// </summary>
        /// <example>[]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("include")]
        public global::System.Collections.Generic.IList<string>? Include { get; set; }

        /// <summary>
        /// The API version to write events in, as `YYYY-MM-DD`. Leave it out for your<br/>
        /// workspace's current one.<br/>
        /// Example: 2026-06-28
        /// </summary>
        /// <example>2026-06-28</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_version")]
        public global::System.DateTime? ApiVersion { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateWebhookEndpointRequest" /> class.
        /// </summary>
        /// <param name="url">
        /// The address to send events to. It must use HTTPS and be reachable from the<br/>
        /// internet.<br/>
        /// Example: https://example.com/speechify/webhooks
        /// </param>
        /// <param name="enabledEvents">
        /// The events you want, or `["*"]` for all of them.<br/>
        /// Example: [project.spend_budget.warning]
        /// </param>
        /// <param name="projectId">
        /// Limits the endpoint to one project's events. Leave it out for every project's.<br/>
        /// An unknown id returns `404 project_not_found`. A project's key can only make<br/>
        /// endpoints for its own project.<br/>
        /// Example: proj_01arz3ndektsv4rrffq69g5fav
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateWebhookEndpointRequest(
            string url,
            global::System.Collections.Generic.IList<string> enabledEvents,
            string? projectId,
            global::System.Collections.Generic.IList<string>? include,
            global::System.DateTime? apiVersion,
            string? description)
        {
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.ProjectId = projectId;
            this.EnabledEvents = enabledEvents ?? throw new global::System.ArgumentNullException(nameof(enabledEvents));
            this.Include = include;
            this.ApiVersion = apiVersion;
            this.Description = description;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateWebhookEndpointRequest" /> class.
        /// </summary>
        public CreateWebhookEndpointRequest()
        {
        }

    }
}