
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class CreateVoiceRequest
    {
        /// <summary>
        /// What to call the voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// The language the speaker speaks in the sample, such as `en-US` or<br/>
        /// `es-ES`.<br/>
        /// Default Value: en-US
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("locale")]
        public string? Locale { get; set; }

        /// <summary>
        /// The gender of the voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("gender")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.CreateVoiceRequestGenderJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.CreateVoiceRequestGender Gender { get; set; }

        /// <summary>
        /// 10 to 30 seconds of clean speech of the voice to clone.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("sample")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required byte[] Sample { get; set; }

        /// <summary>
        /// 10 to 30 seconds of clean speech of the voice to clone.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("samplename")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Samplename { get; set; }

        /// <summary>
        /// A picture for the voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatar")]
        public byte[]? Avatar { get; set; }

        /// <summary>
        /// A picture for the voice.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("avatarname")]
        public string? Avatarname { get; set; }

        /// <summary>
        /// The `id` of the consent challenge this create consumes, from<br/>
        /// `POST /v1/voices/consent-challenges`. Single use: once a<br/>
        /// create has consumed it, whether or not that create<br/>
        /// succeeded, it cannot be used again.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("consent_challenge_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConsentChallengeId { get; set; }

        /// <summary>
        /// The speaker reading the challenge's `phrase` aloud, 5 to 30 seconds, at<br/>
        /// most 25 MB, in any common audio format. It must be the same person as in<br/>
        /// `sample`. We keep it as proof of consent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("consent_recording")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required byte[] ConsentRecording { get; set; }

        /// <summary>
        /// The speaker reading the challenge's `phrase` aloud, 5 to 30 seconds, at<br/>
        /// most 25 MB, in any common audio format. It must be the same person as in<br/>
        /// `sample`. We keep it as proof of consent.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("consent_recordingname")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string ConsentRecordingname { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVoiceRequest" /> class.
        /// </summary>
        /// <param name="name">
        /// What to call the voice.
        /// </param>
        /// <param name="gender">
        /// The gender of the voice.
        /// </param>
        /// <param name="sample">
        /// 10 to 30 seconds of clean speech of the voice to clone.
        /// </param>
        /// <param name="samplename">
        /// 10 to 30 seconds of clean speech of the voice to clone.
        /// </param>
        /// <param name="consentChallengeId">
        /// The `id` of the consent challenge this create consumes, from<br/>
        /// `POST /v1/voices/consent-challenges`. Single use: once a<br/>
        /// create has consumed it, whether or not that create<br/>
        /// succeeded, it cannot be used again.
        /// </param>
        /// <param name="consentRecording">
        /// The speaker reading the challenge's `phrase` aloud, 5 to 30 seconds, at<br/>
        /// most 25 MB, in any common audio format. It must be the same person as in<br/>
        /// `sample`. We keep it as proof of consent.
        /// </param>
        /// <param name="consentRecordingname">
        /// The speaker reading the challenge's `phrase` aloud, 5 to 30 seconds, at<br/>
        /// most 25 MB, in any common audio format. It must be the same person as in<br/>
        /// `sample`. We keep it as proof of consent.
        /// </param>
        /// <param name="locale">
        /// The language the speaker speaks in the sample, such as `en-US` or<br/>
        /// `es-ES`.<br/>
        /// Default Value: en-US
        /// </param>
        /// <param name="avatar">
        /// A picture for the voice.
        /// </param>
        /// <param name="avatarname">
        /// A picture for the voice.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public CreateVoiceRequest(
            string name,
            global::Speechify.CreateVoiceRequestGender gender,
            byte[] sample,
            string samplename,
            string consentChallengeId,
            byte[] consentRecording,
            string consentRecordingname,
            string? locale,
            byte[]? avatar,
            string? avatarname)
        {
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Locale = locale;
            this.Gender = gender;
            this.Sample = sample ?? throw new global::System.ArgumentNullException(nameof(sample));
            this.Samplename = samplename ?? throw new global::System.ArgumentNullException(nameof(samplename));
            this.Avatar = avatar;
            this.Avatarname = avatarname;
            this.ConsentChallengeId = consentChallengeId ?? throw new global::System.ArgumentNullException(nameof(consentChallengeId));
            this.ConsentRecording = consentRecording ?? throw new global::System.ArgumentNullException(nameof(consentRecording));
            this.ConsentRecordingname = consentRecordingname ?? throw new global::System.ArgumentNullException(nameof(consentRecordingname));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="CreateVoiceRequest" /> class.
        /// </summary>
        public CreateVoiceRequest()
        {
        }

    }
}