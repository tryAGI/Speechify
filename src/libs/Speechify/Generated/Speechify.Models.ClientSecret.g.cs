
#nullable enable

namespace Speechify
{
    /// <summary>
    /// A short-lived credential for a browser or mobile app, returned once.<br/>
    /// Example: {"value":"sfcs_eyJhbGciOiJFZERTQSIsInR5cCI6IkpXVCJ9.eyJzdWIiOiJ1In0.c2ln","created_at":"2026-12-10T12:00:00Z","expires_in_seconds":600,"scopes":["audio:dictation"],"safety_identifier":"5f2b9c1e7a4d8f03b6e2c9a1d7f40e85"}
    /// </summary>
    public sealed partial class ClientSecret
    {
        /// <summary>
        /// The secret, which the client sends as `Authorization: Bearer &lt;value&gt;` when it opens a dictation.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Value { get; set; }

        /// <summary>
        /// When the secret was created. It expires `expires_in_seconds` later.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// How long the secret opens dictations for, in seconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_in_seconds")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ExpiresInSeconds { get; set; }

        /// <summary>
        /// What the secret may do.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Speechify.ClientSecretScope> Scopes { get; set; }

        /// <summary>
        /// The end user every dictation the secret opens is attributed to, or null when none was bound. A bound identifier wins over one the client sends.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("safety_identifier")]
        public string? SafetyIdentifier { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientSecret" /> class.
        /// </summary>
        /// <param name="value">
        /// The secret, which the client sends as `Authorization: Bearer &lt;value&gt;` when it opens a dictation.
        /// </param>
        /// <param name="createdAt">
        /// When the secret was created. It expires `expires_in_seconds` later.
        /// </param>
        /// <param name="expiresInSeconds">
        /// How long the secret opens dictations for, in seconds.
        /// </param>
        /// <param name="scopes">
        /// What the secret may do.
        /// </param>
        /// <param name="safetyIdentifier">
        /// The end user every dictation the secret opens is attributed to, or null when none was bound. A bound identifier wins over one the client sends.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ClientSecret(
            string value,
            global::System.DateTime createdAt,
            int expiresInSeconds,
            global::System.Collections.Generic.IList<global::Speechify.ClientSecretScope> scopes,
            string? safetyIdentifier)
        {
            this.Value = value ?? throw new global::System.ArgumentNullException(nameof(value));
            this.CreatedAt = createdAt;
            this.ExpiresInSeconds = expiresInSeconds;
            this.Scopes = scopes ?? throw new global::System.ArgumentNullException(nameof(scopes));
            this.SafetyIdentifier = safetyIdentifier;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ClientSecret" /> class.
        /// </summary>
        public ClientSecret()
        {
        }

    }
}