
#nullable enable

namespace Speechify
{
    /// <summary>
    /// One event that we sent to an endpoint, updated when we try again. It has exactly<br/>
    /// what we sent and what your server answered, so you can check the signature and find<br/>
    /// a problem.
    /// </summary>
    public sealed partial class WebhookEndpointDelivery
    {
        /// <summary>
        /// The id of the delivery.<br/>
        /// Example: whd_01krzmwm42h2hpk18sxc1hf937
        /// </summary>
        /// <example>whd_01krzmwm42h2hpk18sxc1hf937</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The endpoint we sent it to.<br/>
        /// Example: whe_01kwxwcbyb6wk952swa0432cf1
        /// </summary>
        /// <example>whe_01kwxwcbyb6wk952swa0432cf1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_endpoint_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string WebhookEndpointId { get; set; }

        /// <summary>
        /// The type of the event.<br/>
        /// Example: project.spend_budget.warning
        /// </summary>
        /// <example>project.spend_budget.warning</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("event")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Event { get; set; }

        /// <summary>
        /// The address at that time.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("url")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Url { get; set; }

        /// <summary>
        /// How the delivery went. It changes when we try again.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.WebhookDeliveryStatusJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.WebhookDeliveryStatus Status { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("attempt_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int AttemptCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_attempt_at")]
        public global::System.DateTime? LastAttemptAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_status_code")]
        public int? LastStatusCode { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_error")]
        public string? LastError { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Exactly what we sent. The signature is made from the timestamp, a dot and this<br/>
        /// text.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_body")]
        public string? RequestBody { get; set; }

        /// <summary>
        /// Headers sent, including `Speechify-Signature` / `Speechify-Event` / `Speechify-Delivery-Id`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? RequestHeaders { get; set; }

        /// <summary>
        /// What your server answered the last time, up to 8 KiB.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_response_body")]
        public string? LastResponseBody { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("last_response_headers")]
        public global::System.Collections.Generic.Dictionary<string, string>? LastResponseHeaders { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookEndpointDelivery" /> class.
        /// </summary>
        /// <param name="id">
        /// The id of the delivery.<br/>
        /// Example: whd_01krzmwm42h2hpk18sxc1hf937
        /// </param>
        /// <param name="webhookEndpointId">
        /// The endpoint we sent it to.<br/>
        /// Example: whe_01kwxwcbyb6wk952swa0432cf1
        /// </param>
        /// <param name="event">
        /// The type of the event.<br/>
        /// Example: project.spend_budget.warning
        /// </param>
        /// <param name="url">
        /// The address at that time.
        /// </param>
        /// <param name="status">
        /// How the delivery went. It changes when we try again.
        /// </param>
        /// <param name="attemptCount"></param>
        /// <param name="createdAt"></param>
        /// <param name="lastAttemptAt"></param>
        /// <param name="lastStatusCode"></param>
        /// <param name="lastError"></param>
        /// <param name="requestBody">
        /// Exactly what we sent. The signature is made from the timestamp, a dot and this<br/>
        /// text.
        /// </param>
        /// <param name="requestHeaders">
        /// Headers sent, including `Speechify-Signature` / `Speechify-Event` / `Speechify-Delivery-Id`.
        /// </param>
        /// <param name="lastResponseBody">
        /// What your server answered the last time, up to 8 KiB.
        /// </param>
        /// <param name="lastResponseHeaders"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WebhookEndpointDelivery(
            string id,
            string webhookEndpointId,
            string @event,
            string url,
            global::Speechify.WebhookDeliveryStatus status,
            int attemptCount,
            global::System.DateTime createdAt,
            global::System.DateTime? lastAttemptAt,
            int? lastStatusCode,
            string? lastError,
            string? requestBody,
            global::System.Collections.Generic.Dictionary<string, string>? requestHeaders,
            string? lastResponseBody,
            global::System.Collections.Generic.Dictionary<string, string>? lastResponseHeaders)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.WebhookEndpointId = webhookEndpointId ?? throw new global::System.ArgumentNullException(nameof(webhookEndpointId));
            this.Event = @event ?? throw new global::System.ArgumentNullException(nameof(@event));
            this.Url = url ?? throw new global::System.ArgumentNullException(nameof(url));
            this.Status = status;
            this.AttemptCount = attemptCount;
            this.LastAttemptAt = lastAttemptAt;
            this.LastStatusCode = lastStatusCode;
            this.LastError = lastError;
            this.CreatedAt = createdAt;
            this.RequestBody = requestBody;
            this.RequestHeaders = requestHeaders;
            this.LastResponseBody = lastResponseBody;
            this.LastResponseHeaders = lastResponseHeaders;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WebhookEndpointDelivery" /> class.
        /// </summary>
        public WebhookEndpointDelivery()
        {
        }

    }
}