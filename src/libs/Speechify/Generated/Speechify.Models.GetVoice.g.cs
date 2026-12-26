
#nullable enable

namespace Speechify
{
    /// <summary>
    /// Example: {"avatar_image":"example","display_name":"Example name","gender":"male","locale":"en-US","id":"scott","models":[{"languages":[],"name":"simba-3.0"}],"preview_audio":"example","tags":["example"],"type":"shared"}
    /// </summary>
    public sealed partial class GetVoice
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatar_image")]
        public string? AvatarImage { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("display_name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string DisplayName { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gender")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.GetVoiceGenderJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.GetVoiceGender Gender { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("locale")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Locale { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("models")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Speechify.GetVoicesModel> Models { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("preview_audio")]
        public string? PreviewAudio { get; set; }

        /// <summary>
        /// The project this clone is in, set when a project's key made it. Absent for a<br/>
        /// voice of our catalog, and for a clone the whole workspace shares.<br/>
        /// Example: proj_01kwxwcbyb6wk952swa0432cf1
        /// </summary>
        /// <example>proj_01kwxwcbyb6wk952swa0432cf1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("project_id")]
        public string? ProjectId { get; set; }

        /// <summary>
        /// Whether your workspace can delete this voice and download its sample here.<br/>
        /// `true` for your workspace's own clones. `false` for our catalog, and for a clone<br/>
        /// that belongs to a member's personal account.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_manage")]
        public bool? CanManage { get; set; }

        /// <summary>
        /// The voice's place among our picks for its `locale`: `1` is the one we recommend<br/>
        /// first. Absent for any other voice, and for clones. A voice sounds best in its<br/>
        /// own language, so filter by `locale` and take the lowest number.<br/>
        /// Example: 1
        /// </summary>
        /// <example>1</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("staff_pick_rank")]
        public int? StaffPickRank { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tags")]
        public global::System.Collections.Generic.IList<string>? Tags { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.GetVoiceTypeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.GetVoiceType Type { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetVoice" /> class.
        /// </summary>
        /// <param name="displayName"></param>
        /// <param name="gender"></param>
        /// <param name="locale"></param>
        /// <param name="id"></param>
        /// <param name="models"></param>
        /// <param name="type"></param>
        /// <param name="avatarImage"></param>
        /// <param name="previewAudio"></param>
        /// <param name="projectId">
        /// The project this clone is in, set when a project's key made it. Absent for a<br/>
        /// voice of our catalog, and for a clone the whole workspace shares.<br/>
        /// Example: proj_01kwxwcbyb6wk952swa0432cf1
        /// </param>
        /// <param name="canManage">
        /// Whether your workspace can delete this voice and download its sample here.<br/>
        /// `true` for your workspace's own clones. `false` for our catalog, and for a clone<br/>
        /// that belongs to a member's personal account.
        /// </param>
        /// <param name="staffPickRank">
        /// The voice's place among our picks for its `locale`: `1` is the one we recommend<br/>
        /// first. Absent for any other voice, and for clones. A voice sounds best in its<br/>
        /// own language, so filter by `locale` and take the lowest number.<br/>
        /// Example: 1
        /// </param>
        /// <param name="tags"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetVoice(
            string displayName,
            global::Speechify.GetVoiceGender gender,
            string locale,
            string id,
            global::System.Collections.Generic.IList<global::Speechify.GetVoicesModel> models,
            global::Speechify.GetVoiceType type,
            string? avatarImage,
            string? previewAudio,
            string? projectId,
            bool? canManage,
            int? staffPickRank,
            global::System.Collections.Generic.IList<string>? tags)
        {
            this.AvatarImage = avatarImage;
            this.DisplayName = displayName ?? throw new global::System.ArgumentNullException(nameof(displayName));
            this.Gender = gender;
            this.Locale = locale ?? throw new global::System.ArgumentNullException(nameof(locale));
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Models = models ?? throw new global::System.ArgumentNullException(nameof(models));
            this.PreviewAudio = previewAudio;
            this.ProjectId = projectId;
            this.CanManage = canManage;
            this.StaffPickRank = staffPickRank;
            this.Tags = tags;
            this.Type = type;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetVoice" /> class.
        /// </summary>
        public GetVoice()
        {
        }

    }
}