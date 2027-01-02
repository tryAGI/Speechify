
#nullable enable

namespace Speechify
{
    /// <summary>
    /// Example: {"user_id":"user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk"}
    /// </summary>
    public sealed partial class GrantProjectMemberRequest
    {
        /// <summary>
        /// The id of the member.<br/>
        /// Example: user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk
        /// </summary>
        /// <example>user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("user_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string UserId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GrantProjectMemberRequest" /> class.
        /// </summary>
        /// <param name="userId">
        /// The id of the member.<br/>
        /// Example: user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GrantProjectMemberRequest(
            string userId)
        {
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GrantProjectMemberRequest" /> class.
        /// </summary>
        public GrantProjectMemberRequest()
        {
        }

    }
}