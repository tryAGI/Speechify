
#nullable enable

namespace Speechify
{
    /// <summary>
    /// You can send an empty body. The secret then opens dictations for ten minutes.<br/>
    /// Example: {"expires_in_seconds":600,"safety_identifier":"5f2b9c1e7a4d8f03b6e2c9a1d7f40e85"}
    /// </summary>
    public sealed partial class CreateClientSecretRequest
    {
        /// <summary>
        /// What the secret may do, a subset of the scopes of the key creating it. Defaults to `["audio:dictation"]`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("scopes")]
        public global::System.Collections.Generic.IList<global::Speechify.ClientSecretScope>? Scopes { get; set; }

        /// <summary>
        /// How long the secret opens dictations for, in seconds. Defaults to 600.<br/>
        /// Example: 600
        /// </summary>
        /// <example>600</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_in_seconds")]
        public int? ExpiresInSeconds { get; set; }

        /// <summary>
        /// An id for one of your own users. Use it when many people share your Speechify<br/>
        /// workspace, such as in an app you sell.<br/>
        /// Send a hash of your user id, or any id that means nothing outside your system. Never<br/>
        /// send an email address, a name, a phone number or other personal data. Only letters,<br/>
        /// digits and `. _ - : | + / =` are allowed.<br/>
        /// We keep it with the request, even with zero data retention, so that abuse can be<br/>
        /// traced to one person instead of your whole workspace. Your workspace can have limits<br/>
        /// for each id (`429`), and a blocked id gets `403 safety_identifier_blocked` while<br/>
        /// everyone else goes on. [Safety<br/>
        /// identifiers](https://docs.speechify.ai/build/guides/concepts/safety-identifiers)<br/>
        /// Example: 5f2b9c1e7a4d8f03b6e2c9a1d7f40e85
        /// </summary>
        /// <example>5f2b9c1e7a4d8f03b6e2c9a1d7f40e85</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("safety_identifier")]
        public string? SafetyIdentifier { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateClientSecretRequest" /> class.
        /// </summary>
        /// <param name="scopes">
        /// What the secret may do, a subset of the scopes of the key creating it. Defaults to `["audio:dictation"]`.
        /// </param>
        /// <param name="expiresInSeconds">
        /// How long the secret opens dictations for, in seconds. Defaults to 600.<br/>
        /// Example: 600
        /// </param>
        /// <param name="safetyIdentifier">
        /// An id for one of your own users. Use it when many people share your Speechify<br/>
        /// workspace, such as in an app you sell.<br/>
        /// Send a hash of your user id, or any id that means nothing outside your system. Never<br/>
        /// send an email address, a name, a phone number or other personal data. Only letters,<br/>
        /// digits and `. _ - : | + / =` are allowed.<br/>
        /// We keep it with the request, even with zero data retention, so that abuse can be<br/>
        /// traced to one person instead of your whole workspace. Your workspace can have limits<br/>
        /// for each id (`429`), and a blocked id gets `403 safety_identifier_blocked` while<br/>
        /// everyone else goes on. [Safety<br/>
        /// identifiers](https://docs.speechify.ai/build/guides/concepts/safety-identifiers)<br/>
        /// Example: 5f2b9c1e7a4d8f03b6e2c9a1d7f40e85
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateClientSecretRequest(
            global::System.Collections.Generic.IList<global::Speechify.ClientSecretScope>? scopes,
            int? expiresInSeconds,
            string? safetyIdentifier)
        {
            this.Scopes = scopes;
            this.ExpiresInSeconds = expiresInSeconds;
            this.SafetyIdentifier = safetyIdentifier;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateClientSecretRequest" /> class.
        /// </summary>
        public CreateClientSecretRequest()
        {
        }

    }
}