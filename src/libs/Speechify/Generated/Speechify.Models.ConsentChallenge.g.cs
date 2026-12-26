
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ConsentChallenge
    {
        /// <summary>
        /// Send this as `consent_challenge_id` with the clone. Its format can change.<br/>
        /// Example: 9f8a1c04e7b24d1e8a3f
        /// </summary>
        /// <example>9f8a1c04e7b24d1e8a3f</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// What the speaker reads aloud. Show it exactly as it is, since we compare the<br/>
        /// recording with it.<br/>
        /// Example: I agree to have my voice cloned by Speechify. My verification code is four seven two nine.
        /// </summary>
        /// <example>I agree to have my voice cloned by Speechify. My verification code is four seven two nine.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("phrase")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Phrase { get; set; }

        /// <summary>
        /// When the challenge runs out. The time can change, so read it here. After it,<br/>
        /// create a new one and record its phrase.<br/>
        /// Example: 2026-10-01T09:05:00Z
        /// </summary>
        /// <example>2026-10-01T09:05:00Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("expires_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime ExpiresAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ConsentChallenge" /> class.
        /// </summary>
        /// <param name="id">
        /// Send this as `consent_challenge_id` with the clone. Its format can change.<br/>
        /// Example: 9f8a1c04e7b24d1e8a3f
        /// </param>
        /// <param name="phrase">
        /// What the speaker reads aloud. Show it exactly as it is, since we compare the<br/>
        /// recording with it.<br/>
        /// Example: I agree to have my voice cloned by Speechify. My verification code is four seven two nine.
        /// </param>
        /// <param name="expiresAt">
        /// When the challenge runs out. The time can change, so read it here. After it,<br/>
        /// create a new one and record its phrase.<br/>
        /// Example: 2026-10-01T09:05:00Z
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ConsentChallenge(
            string id,
            string phrase,
            global::System.DateTime expiresAt)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Phrase = phrase ?? throw new global::System.ArgumentNullException(nameof(phrase));
            this.ExpiresAt = expiresAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ConsentChallenge" /> class.
        /// </summary>
        public ConsentChallenge()
        {
        }

    }
}