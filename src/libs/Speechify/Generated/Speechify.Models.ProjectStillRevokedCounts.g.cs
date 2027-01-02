
#nullable enable

namespace Speechify
{
    /// <summary>
    /// What the restore deliberately left revoked: the credentials the purge<br/>
    /// killed. Every field is a real count, including zero.<br/>
    /// Example: {"api_keys":2,"service_accounts":1,"credentials":1,"webhook_endpoints":0}
    /// </summary>
    public sealed partial class ProjectStillRevokedCounts
    {
        /// <summary>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("api_keys")]
        public int? ApiKeys { get; set; }

        /// <summary>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("service_accounts")]
        public int? ServiceAccounts { get; set; }

        /// <summary>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("credentials")]
        public int? Credentials { get; set; }

        /// <summary>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("webhook_endpoints")]
        public int? WebhookEndpoints { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectStillRevokedCounts" /> class.
        /// </summary>
        /// <param name="apiKeys">
        /// Example: 2
        /// </param>
        /// <param name="serviceAccounts">
        /// Example: 1
        /// </param>
        /// <param name="credentials">
        /// Example: 1
        /// </param>
        /// <param name="webhookEndpoints">
        /// Example: 0
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectStillRevokedCounts(
            int? apiKeys,
            int? serviceAccounts,
            int? credentials,
            int? webhookEndpoints)
        {
            this.ApiKeys = apiKeys;
            this.ServiceAccounts = serviceAccounts;
            this.Credentials = credentials;
            this.WebhookEndpoints = webhookEndpoints;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectStillRevokedCounts" /> class.
        /// </summary>
        public ProjectStillRevokedCounts()
        {
        }

    }
}