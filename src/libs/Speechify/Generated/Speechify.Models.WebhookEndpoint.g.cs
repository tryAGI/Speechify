
#nullable enable

namespace Speechify
{
    /// <summary>
    /// An address that receives your events, for one project (`project_id`) or for the<br/>
    /// whole workspace. The signing `secret` is only in the reply to creating it or<br/>
    /// rotating its secret.<br/>
    /// Example: {"id":"whe_01kwxwcbyb6wk952swa0432cf1","url":"https://example.com/speechify/webhooks","enabled_events":["project.spend_budget.warning"],"description":"Example description.","disabled":false,"include":[],"api_version":"2026-06-28","secret":"whsec_demo\u2022\u2022\u2022\u20220000","created_at":"2026-06-24T18:03:11Z","updated_at":"2026-06-24T18:03:11Z"}
    /// </summary>
    public sealed partial class WebhookEndpoint
    {
        /// <summary>
        /// The id of the endpoint.<br/>
        /// Example: whe_01kwxwcbyb6wk952swa0432cf1
        /// </summary>
        /// <example>whe_01kwxwcbyb6wk952swa0432cf1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The address we send events to.<br/>
        /// Example: https://example.com/speechify/webhooks
        /// </summary>
        /// <example>https://example.com/speechify/webhooks</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// The project whose events this endpoint gets. `null` means every project's.<br/>
        /// Events of the workspace itself, such as `workspace.spend_budget.*`, go only to<br/>
        /// endpoints without a project. An endpoint of a project that asks for nothing else<br/>
        /// is refused with `400`.<br/>
        /// Example: proj_01arz3ndektsv4rrffq69g5fav
        /// </summary>
        /// <example>proj_01arz3ndektsv4rrffq69g5fav</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        public string? ProjectId { get; set; }

        /// <summary>
        /// The events it gets, such as `workspace.spend_budget.warning`, or `["*"]` for all<br/>
        /// of them, later ones too.<br/>
        /// Example: [project.spend_budget.warning]
        /// </summary>
        /// <example>[project.spend_budget.warning]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled_events")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> EnabledEvents { get; set; }

        /// <summary>
        /// Extra data to add to an event, next to `data.object`. It is empty by default,<br/>
        /// which keeps events small. The page of each event names what you can add.<br/>
        /// Example: []
        /// </summary>
        /// <example>[]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("include")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Include { get; set; }

        /// <summary>
        /// The API version your events are written in, as `YYYY-MM-DD`. It is also in the<br/>
        /// `Speechify-Version` header and in `version` of each event. A new endpoint gets<br/>
        /// your workspace's current version.<br/>
        /// Example: 2026-06-28
        /// </summary>
        /// <example>2026-06-28</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_version")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ApiVersion { get; set; }

        /// <summary>
        /// A name for the endpoint, for you to read.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        public string? Description { get; set; }

        /// <summary>
        /// Whether it is paused.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("disabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Disabled { get; set; }

        /// <summary>
        /// The secret (`whsec_...`) to check the `Speechify-Signature` header with, by<br/>
        /// HMAC-SHA256. You see it once: when you create the endpoint, or rotate its<br/>
        /// secret.<br/>
        /// Example: whsec_demo••••0000
        /// </summary>
        /// <example>whsec_demo••••0000</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("secret")]
        public string? Secret { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookEndpoint" /> class.
        /// </summary>
        /// <param name="id">
        /// The id of the endpoint.<br/>
        /// Example: whe_01kwxwcbyb6wk952swa0432cf1
        /// </param>
        /// <param name="url">
        /// The address we send events to.<br/>
        /// Example: https://example.com/speechify/webhooks
        /// </param>
        /// <param name="enabledEvents">
        /// The events it gets, such as `workspace.spend_budget.warning`, or `["*"]` for all<br/>
        /// of them, later ones too.<br/>
        /// Example: [project.spend_budget.warning]
        /// </param>
        /// <param name="include">
        /// Extra data to add to an event, next to `data.object`. It is empty by default,<br/>
        /// which keeps events small. The page of each event names what you can add.<br/>
        /// Example: []
        /// </param>
        /// <param name="apiVersion">
        /// The API version your events are written in, as `YYYY-MM-DD`. It is also in the<br/>
        /// `Speechify-Version` header and in `version` of each event. A new endpoint gets<br/>
        /// your workspace's current version.<br/>
        /// Example: 2026-06-28
        /// </param>
        /// <param name="disabled">
        /// Whether it is paused.
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="projectId">
        /// The project whose events this endpoint gets. `null` means every project's.<br/>
        /// Events of the workspace itself, such as `workspace.spend_budget.*`, go only to<br/>
        /// endpoints without a project. An endpoint of a project that asks for nothing else<br/>
        /// is refused with `400`.<br/>
        /// Example: proj_01arz3ndektsv4rrffq69g5fav
        /// </param>
        /// <param name="description">
        /// A name for the endpoint, for you to read.
        /// </param>
        /// <param name="secret">
        /// The secret (`whsec_...`) to check the `Speechify-Signature` header with, by<br/>
        /// HMAC-SHA256. You see it once: when you create the endpoint, or rotate its<br/>
        /// secret.<br/>
        /// Example: whsec_demo••••0000
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WebhookEndpoint(
            string id,
            string url,
            global::System.Collections.Generic.IList<string> enabledEvents,
            global::System.Collections.Generic.IList<string> include,
            global::System.DateTime apiVersion,
            bool disabled,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            string? projectId,
            string? description,
            string? secret)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.ProjectId = projectId;
            this.EnabledEvents = enabledEvents ?? throw new global::System.ArgumentNullException(nameof(enabledEvents));
            this.Include = include ?? throw new global::System.ArgumentNullException(nameof(include));
            this.ApiVersion = apiVersion;
            this.Description = description;
            this.Disabled = disabled;
            this.Secret = secret;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookEndpoint" /> class.
        /// </summary>
        public WebhookEndpoint()
        {
        }

    }
}