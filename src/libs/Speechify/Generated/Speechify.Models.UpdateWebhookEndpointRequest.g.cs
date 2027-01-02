
#nullable enable

namespace Speechify
{
    /// <summary>
    /// Partial update; omitted fields are left unchanged.<br/>
    /// Example: {"url":"https://example.com/webhook","enabled_events":["example"],"description":"Example description.","disabled":false}
    /// </summary>
    public sealed partial class UpdateWebhookEndpointRequest
    {
        /// <summary>
        /// HTTPS destination for event deliveries. Must be a publicly<br/>
        /// reachable host: loopback, private, link-local, and cloud-metadata<br/>
        /// addresses (and reserved hostnames like `localhost`) are rejected.<br/>
        /// Example: https://example.com/speechify/webhooks
        /// </summary>
        /// <example>https://example.com/speechify/webhooks</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        public string? Url { get; set; }

        /// <summary>
        /// Moves the endpoint to one project's events, or with `null` to every project's.<br/>
        /// Its secret and history stay, so your server needs no change. An unknown id<br/>
        /// returns `404 project_not_found`. A project's key can only choose its own<br/>
        /// project.<br/>
        /// Example: proj_01arz3ndektsv4rrffq69g5fav
        /// </summary>
        /// <example>proj_01arz3ndektsv4rrffq69g5fav</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        public string? ProjectId { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled_events")]
        public global::System.Collections.Generic.IList<string>? EnabledEvents { get; set; }

        /// <summary>
        /// Extra data to add to each event. `[]` removes it all.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("include")]
        public global::System.Collections.Generic.IList<string>? Include { get; set; }

        /// <summary>
        /// The API version to write events in, as `YYYY-MM-DD`.<br/>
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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled")]
        public bool? Disabled { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateWebhookEndpointRequest" /> class.
        /// </summary>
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateWebhookEndpointRequest(
            string? url,
            string? projectId,
            global::System.Collections.Generic.IList<string>? enabledEvents,
            global::System.Collections.Generic.IList<string>? include,
            global::System.DateTime? apiVersion,
            string? description,
            bool? disabled)
        {
            this.Url = url;
            this.ProjectId = projectId;
            this.EnabledEvents = enabledEvents;
            this.Include = include;
            this.ApiVersion = apiVersion;
            this.Description = description;
            this.Disabled = disabled;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateWebhookEndpointRequest" /> class.
        /// </summary>
        public UpdateWebhookEndpointRequest()
        {
        }

    }
}