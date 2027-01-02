
#nullable enable

namespace Speechify
{
    /// <summary>
    /// A restored project, and what did not come back with it. `still_revoked` counts the<br/>
    /// keys and other credentials that stay revoked. Member grants and invites stay ended<br/>
    /// too, and are only named in `not_restored_note`. The project comes back archived,<br/>
    /// until you unarchive it.<br/>
    /// Example: {"id":"proj_01jqr8x9zg5k2m3n4p5q6r7s8t","name":"Staging","purged_at":"2026-08-01T09:14:22Z","archived_at":"2026-07-31T16:02:10Z","still_revoked":{"api_keys":2,"service_accounts":1,"credentials":1,"webhook_endpoints":0},"not_restored_note":"Credentials this project\u0027s purge revoked stay revoked and access it cleared stays cleared: API keys, service accounts, vault credentials and webhook endpoints are not re-issued, and member grants and pending-invite scopes are not restored. Re-create the credentials and re-grant the members this project still needs."}
    /// </summary>
    public sealed partial class ProjectRestore
    {
        /// <summary>
        /// Example: proj_01jqr8x9zg5k2m3n4p5q6r7s8t
        /// </summary>
        /// <example>proj_01jqr8x9zg5k2m3n4p5q6r7s8t</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        public string? Id { get; set; }

        /// <summary>
        /// Example: Staging
        /// </summary>
        /// <example>Staging</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// When the project was purged.<br/>
        /// Example: 2026-08-01T09:14:22Z
        /// </summary>
        /// <example>2026-08-01T09:14:22Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("purged_at")]
        public global::System.DateTime? PurgedAt { get; set; }

        /// <summary>
        /// When the project was archived. Always set on a restore: a project<br/>
        /// comes back suspended, never live.<br/>
        /// Example: 2026-07-31T16:02:10Z
        /// </summary>
        /// <example>2026-07-31T16:02:10Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("archived_at")]
        public global::System.DateTime? ArchivedAt { get; set; }

        /// <summary>
        /// What the restore deliberately left revoked: the credentials the purge<br/>
        /// killed. Every field is a real count, including zero.<br/>
        /// Example: {"api_keys":2,"service_accounts":1,"credentials":1,"webhook_endpoints":0}
        /// </summary>
        /// <example>{"api_keys":2,"service_accounts":1,"credentials":1,"webhook_endpoints":0}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("still_revoked")]
        public global::Speechify.ProjectStillRevokedCounts? StillRevoked { get; set; }

        /// <summary>
        /// A plain-language statement of what a restore does not bring back.<br/>
        /// Constant text, meant to be shown to a person; branch on<br/>
        /// `still_revoked` rather than parsing it.<br/>
        /// Example: Credentials this project's purge revoked stay revoked and access it cleared stays cleared.
        /// </summary>
        /// <example>Credentials this project's purge revoked stay revoked and access it cleared stays cleared.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("not_restored_note")]
        public string? NotRestoredNote { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectRestore" /> class.
        /// </summary>
        /// <param name="id">
        /// Example: proj_01jqr8x9zg5k2m3n4p5q6r7s8t
        /// </param>
        /// <param name="name">
        /// Example: Staging
        /// </param>
        /// <param name="purgedAt">
        /// When the project was purged.<br/>
        /// Example: 2026-08-01T09:14:22Z
        /// </param>
        /// <param name="archivedAt">
        /// When the project was archived. Always set on a restore: a project<br/>
        /// comes back suspended, never live.<br/>
        /// Example: 2026-07-31T16:02:10Z
        /// </param>
        /// <param name="stillRevoked">
        /// What the restore deliberately left revoked: the credentials the purge<br/>
        /// killed. Every field is a real count, including zero.<br/>
        /// Example: {"api_keys":2,"service_accounts":1,"credentials":1,"webhook_endpoints":0}
        /// </param>
        /// <param name="notRestoredNote">
        /// A plain-language statement of what a restore does not bring back.<br/>
        /// Constant text, meant to be shown to a person; branch on<br/>
        /// `still_revoked` rather than parsing it.<br/>
        /// Example: Credentials this project's purge revoked stay revoked and access it cleared stays cleared.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ProjectRestore(
            string? id,
            string? name,
            global::System.DateTime? purgedAt,
            global::System.DateTime? archivedAt,
            global::Speechify.ProjectStillRevokedCounts? stillRevoked,
            string? notRestoredNote)
        {
            this.Id = id;
            this.Name = name;
            this.PurgedAt = purgedAt;
            this.ArchivedAt = archivedAt;
            this.StillRevoked = stillRevoked;
            this.NotRestoredNote = notRestoredNote;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ProjectRestore" /> class.
        /// </summary>
        public ProjectRestore()
        {
        }

    }
}