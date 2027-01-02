
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateConsentChallengeRequest
    {
        /// <summary>
        /// The full name of the person who agrees to be cloned. We keep it with the consent<br/>
        /// recording, and it cannot be changed later. At most 120 bytes: 120 Latin letters,<br/>
        /// or about 40 Chinese, Japanese or Korean characters. A longer name returns<br/>
        /// `validation_failed` with its length.<br/>
        /// Example: Jane Doe
        /// </summary>
        /// <example>Jane Doe</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("full_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string FullName { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateConsentChallengeRequest" /> class.
        /// </summary>
        /// <param name="fullName">
        /// The full name of the person who agrees to be cloned. We keep it with the consent<br/>
        /// recording, and it cannot be changed later. At most 120 bytes: 120 Latin letters,<br/>
        /// or about 40 Chinese, Japanese or Korean characters. A longer name returns<br/>
        /// `validation_failed` with its length.<br/>
        /// Example: Jane Doe
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateConsentChallengeRequest(
            string fullName)
        {
            this.FullName = fullName ?? throw new global::System.ArgumentNullException(nameof(fullName));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateConsentChallengeRequest" /> class.
        /// </summary>
        public CreateConsentChallengeRequest()
        {
        }

    }
}