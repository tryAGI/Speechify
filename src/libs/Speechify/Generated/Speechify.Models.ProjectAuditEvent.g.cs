
#nullable enable

namespace Speechify
{
    /// <summary>
    /// One change to who can reach this project, or to its state. Every field is always<br/>
    /// there, and is `null` when the event has no such person.<br/>
    /// Example: {"time":"2026-08-24T18:03:11Z","type":"access_granted","subject_user_id":"user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk","actor_user_id":"user_mzxw6ytboi7hy3tbnvsqorsxg5c7nzqw2zi","actor_email":"admin@example.com","actor_role":"admin","impersonator_email":null,"remaining_grants":2}
    /// </summary>
    public sealed partial class ProjectAuditEvent
    {
        /// <summary>
        /// When the change was recorded.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("time")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime Time { get; set; }

        /// <summary>
        /// What changed. `access_widened_to_workspace` is the revoke that<br/>
        /// removed the subject's LAST grant anywhere: a member with no grants<br/>
        /// reaches the whole workspace, so that revoke widened them rather<br/>
        /// than narrowing them.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.ProjectAuditEventTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.ProjectAuditEventType Type { get; set; }

        /// <summary>
        /// The member whose access changed. Null on a lifecycle change, which is done to the project rather than to a person.<br/>
        /// Example: user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk
        /// </summary>
        /// <example>user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("subject_user_id")]
        public string? SubjectUserId { get; set; }

        /// <summary>
        /// The member who made the change. Null when the change was system-initiated.<br/>
        /// Example: user_mzxw6ytboi7hy3tbnvsqorsxg5c7nzqw2zi
        /// </summary>
        /// <example>user_mzxw6ytboi7hy3tbnvsqorsxg5c7nzqw2zi</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("actor_user_id")]
        public string? ActorUserId { get; set; }

        /// <summary>
        /// The actor's email at the time of the change. Null when the change carried no email.<br/>
        /// Example: admin@example.com
        /// </summary>
        /// <example>admin@example.com</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("actor_email")]
        public string? ActorEmail { get; set; }

        /// <summary>
        /// The workspace role the actor held at the time. A role read back today cannot answer what they held when they acted. Null when the change carried no role.<br/>
        /// Example: admin
        /// </summary>
        /// <example>admin</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("actor_role")]
        public string? ActorRole { get; set; }

        /// <summary>
        /// The Speechify support admin acting on the workspace's behalf. Null unless the change came through support.<br/>
        /// Example: support@speechify.ai
        /// </summary>
        /// <example>support@speechify.ai</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("impersonator_email")]
        public string? ImpersonatorEmail { get; set; }

        /// <summary>
        /// How many projects the subject held after the change. Null on a lifecycle change; zero is what makes a revoke a widening to the whole workspace.<br/>
        /// Example: 2
        /// </summary>
        /// <example>2</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("remaining_grants")]
        public int? RemainingGrants { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectAuditEvent" /> class.
        /// </summary>
        /// <param name="time">
        /// When the change was recorded.
        /// </param>
        /// <param name="type">
        /// What changed. `access_widened_to_workspace` is the revoke that<br/>
        /// removed the subject's LAST grant anywhere: a member with no grants<br/>
        /// reaches the whole workspace, so that revoke widened them rather<br/>
        /// than narrowing them.
        /// </param>
        /// <param name="subjectUserId">
        /// The member whose access changed. Null on a lifecycle change, which is done to the project rather than to a person.<br/>
        /// Example: user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk
        /// </param>
        /// <param name="actorUserId">
        /// The member who made the change. Null when the change was system-initiated.<br/>
        /// Example: user_mzxw6ytboi7hy3tbnvsqorsxg5c7nzqw2zi
        /// </param>
        /// <param name="actorEmail">
        /// The actor's email at the time of the change. Null when the change carried no email.<br/>
        /// Example: admin@example.com
        /// </param>
        /// <param name="actorRole">
        /// The workspace role the actor held at the time. A role read back today cannot answer what they held when they acted. Null when the change carried no role.<br/>
        /// Example: admin
        /// </param>
        /// <param name="impersonatorEmail">
        /// The Speechify support admin acting on the workspace's behalf. Null unless the change came through support.<br/>
        /// Example: support@speechify.ai
        /// </param>
        /// <param name="remainingGrants">
        /// How many projects the subject held after the change. Null on a lifecycle change; zero is what makes a revoke a widening to the whole workspace.<br/>
        /// Example: 2
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectAuditEvent(
            global::System.DateTime time,
            global::Speechify.ProjectAuditEventType type,
            string? subjectUserId,
            string? actorUserId,
            string? actorEmail,
            string? actorRole,
            string? impersonatorEmail,
            int? remainingGrants)
        {
            this.Time = time;
            this.Type = type;
            this.SubjectUserId = subjectUserId;
            this.ActorUserId = actorUserId;
            this.ActorEmail = actorEmail;
            this.ActorRole = actorRole;
            this.ImpersonatorEmail = impersonatorEmail;
            this.RemainingGrants = remainingGrants;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectAuditEvent" /> class.
        /// </summary>
        public ProjectAuditEvent()
        {
        }

    }
}