
#nullable enable

namespace Speechify
{
    /// <summary>
    /// A member who can reach this project.<br/>
    /// Example: {"user_id":"user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk","created_at":"2026-08-24T18:03:11Z","granted_by":"user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk"}
    /// </summary>
    public sealed partial class ProjectMember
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
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        /// Who gave them access.<br/>
        /// Example: user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk
        /// </summary>
        /// <example>user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("granted_by")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string GrantedBy { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectMember" /> class.
        /// </summary>
        /// <param name="userId">
        /// The id of the member.<br/>
        /// Example: user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="grantedBy">
        /// Who gave them access.<br/>
        /// Example: user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectMember(
            string userId,
            global::System.DateTime createdAt,
            string grantedBy)
        {
            this.UserId = userId ?? throw new global::System.ArgumentNullException(nameof(userId));
            this.CreatedAt = createdAt;
            this.GrantedBy = grantedBy ?? throw new global::System.ArgumentNullException(nameof(grantedBy));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectMember" /> class.
        /// </summary>
        public ProjectMember()
        {
        }

    }
}