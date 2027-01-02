
#nullable enable

namespace Speechify
{
    /// <summary>
    /// What to say, and how.<br/>
    /// Example: {"input":"Hello! This is the Speechify text-to-speech API.","voice_id":"geffen_32","audio_format":"mp3","model":"simba-3.5"}
    /// </summary>
    public sealed partial class GetSpeechRequest
    {
        /// <summary>
        /// The format of the audio. You get `wav` when you send none, but that can change,<br/>
        /// so always send one. `output_format` gives you more control.<br/>
        /// Default Value: wav
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.GetSpeechRequestAudioFormatJsonConverter))]
        public global::Speechify.GetSpeechRequestAudioFormat? AudioFormat { get; set; }

        /// <summary>
        /// The text to speak, or SSML. Up to 2,000 spoken characters, which are the ones we<br/>
        /// bill, and up to 20,000 with the SSML tags.<br/>
        /// [SSML](https://docs.speechify.ai/build/guides/text-to-speech/ssml) sets pauses,<br/>
        /// speed, pitch, volume and pronunciation. Emotion and emphasis tags are accepted<br/>
        /// and change nothing.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("input")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Input { get; set; }

        /// <summary>
        /// The language of the text, such as `fr-FR` or `fr`. Without it, the voice's own<br/>
        /// language decides. [All<br/>
        /// languages](https://docs.speechify.ai/build/guides/text-to-speech/language-support)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("language")]
        public string? Language { get; set; }

        /// <summary>
        /// Without it you get `simba-3.0`.<br/>
        /// | Model | Languages |<br/>
        /// | --- | --- |<br/>
        /// | `simba-3.5`, recommended | 48, with every voice |<br/>
        /// | `simba-3.2` | English. A voice in another language returns 400 |<br/>
        /// | `simba-3.0` | English, German, Spanish, French, Italian, Brazilian Portuguese |<br/>
        /// `simba-english` and `simba-multilingual` are retired. From API version<br/>
        /// `2026-09-21` they return `400 model_retired`, and before it they are served by<br/>
        /// Simba 3.5. `GET /v1/audio/models` lists what you can use.<br/>
        /// Default Value: simba-3.0
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("model")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.GetSpeechRequestModelJsonConverter))]
        public global::Speechify.GetSpeechRequestModel? Model { get; set; }

        /// <summary>
        /// How loud it is, and how it reads numbers.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("options")]
        public global::Speechify.GetSpeechOptionsRequest? Options { get; set; }

        /// <summary>
        /// The format, sample rate and bitrate, such as `mp3_24000_128`. It wins over<br/>
        /// `audio_format`.<br/>
        /// Example: mp3_24000_128
        /// </summary>
        /// <example>mp3_24000_128</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.AudioOutputFormatJsonConverter))]
        public global::Speechify.AudioOutputFormat? OutputFormat { get; set; }

        /// <summary>
        /// How to say certain words in `input`. Each entry has a `text`, and either its sounds<br/>
        /// (`ipa`) or other words to say in its place (`alias`). At most 200 entries, not<br/>
        /// billed.<br/>
        /// - **Matching:** whole words, whatever their capitals unless you set<br/>
        ///   `case_sensitive`. In Chinese, Japanese, Korean, Thai, Lao, Khmer and Burmese,<br/>
        ///   anywhere in the text. The longest entry wins.<br/>
        /// - **Languages:** those in `pronunciation_languages` of the model. Any other returns<br/>
        ///   `400 pronunciations_unsupported`.<br/>
        /// - **Mistakes:** `400 validation_failed` names each wrong entry in `fields`, such as<br/>
        ///   `pronunciations[3].ipa`, before anything is made or billed. With every `alias` in<br/>
        ///   place, `input` can have 20,000 characters.<br/>
        /// Word timings still count in `input` as you sent it.<br/>
        /// [Pronunciation](https://docs.speechify.ai/build/guides/text-to-speech/pronunciation)<br/>
        /// Example: [{"text":"Kubernetes","alias":"koo-ber-net-eez"}, {"text":"Speechify","ipa":"s p \u02C8i\u02D0 t\u0283 \u026A f a\u026A","case_sensitive":true}]
        /// </summary>
        /// <example>[{"text":"Kubernetes","alias":"koo-ber-net-eez"}, {"text":"Speechify","ipa":"s p \u02C8i\u02D0 t\u0283 \u026A f a\u026A","case_sensitive":true}]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pronunciations")]
        public global::System.Collections.Generic.IList<global::Speechify.Pronunciation>? Pronunciations { get; set; }

        /// <summary>
        /// An id for the person you make this speech for: a hash of your own user id, never<br/>
        /// an email address or other personal data. We keep it with the request, even with<br/>
        /// zero data retention, so that limits and blocks can apply to one person instead<br/>
        /// of your whole workspace. [Safety<br/>
        /// identifiers](https://docs.speechify.ai/build/guides/concepts/safety-identifiers)
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("safety_identifier")]
        public string? SafetyIdentifier { get; set; }

        /// <summary>
        /// The voice, such as `harper_32`. `GET /v1/voices` lists them all.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string VoiceId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSpeechRequest" /> class.
        /// </summary>
        /// <param name="input">
        /// The text to speak, or SSML. Up to 2,000 spoken characters, which are the ones we<br/>
        /// bill, and up to 20,000 with the SSML tags.<br/>
        /// [SSML](https://docs.speechify.ai/build/guides/text-to-speech/ssml) sets pauses,<br/>
        /// speed, pitch, volume and pronunciation. Emotion and emphasis tags are accepted<br/>
        /// and change nothing.
        /// </param>
        /// <param name="voiceId">
        /// The voice, such as `harper_32`. `GET /v1/voices` lists them all.
        /// </param>
        /// <param name="audioFormat">
        /// The format of the audio. You get `wav` when you send none, but that can change,<br/>
        /// so always send one. `output_format` gives you more control.<br/>
        /// Default Value: wav
        /// </param>
        /// <param name="language">
        /// The language of the text, such as `fr-FR` or `fr`. Without it, the voice's own<br/>
        /// language decides. [All<br/>
        /// languages](https://docs.speechify.ai/build/guides/text-to-speech/language-support)
        /// </param>
        /// <param name="model">
        /// Without it you get `simba-3.0`.<br/>
        /// | Model | Languages |<br/>
        /// | --- | --- |<br/>
        /// | `simba-3.5`, recommended | 48, with every voice |<br/>
        /// | `simba-3.2` | English. A voice in another language returns 400 |<br/>
        /// | `simba-3.0` | English, German, Spanish, French, Italian, Brazilian Portuguese |<br/>
        /// `simba-english` and `simba-multilingual` are retired. From API version<br/>
        /// `2026-09-21` they return `400 model_retired`, and before it they are served by<br/>
        /// Simba 3.5. `GET /v1/audio/models` lists what you can use.<br/>
        /// Default Value: simba-3.0
        /// </param>
        /// <param name="options">
        /// How loud it is, and how it reads numbers.
        /// </param>
        /// <param name="outputFormat">
        /// The format, sample rate and bitrate, such as `mp3_24000_128`. It wins over<br/>
        /// `audio_format`.<br/>
        /// Example: mp3_24000_128
        /// </param>
        /// <param name="pronunciations">
        /// How to say certain words in `input`. Each entry has a `text`, and either its sounds<br/>
        /// (`ipa`) or other words to say in its place (`alias`). At most 200 entries, not<br/>
        /// billed.<br/>
        /// - **Matching:** whole words, whatever their capitals unless you set<br/>
        ///   `case_sensitive`. In Chinese, Japanese, Korean, Thai, Lao, Khmer and Burmese,<br/>
        ///   anywhere in the text. The longest entry wins.<br/>
        /// - **Languages:** those in `pronunciation_languages` of the model. Any other returns<br/>
        ///   `400 pronunciations_unsupported`.<br/>
        /// - **Mistakes:** `400 validation_failed` names each wrong entry in `fields`, such as<br/>
        ///   `pronunciations[3].ipa`, before anything is made or billed. With every `alias` in<br/>
        ///   place, `input` can have 20,000 characters.<br/>
        /// Word timings still count in `input` as you sent it.<br/>
        /// [Pronunciation](https://docs.speechify.ai/build/guides/text-to-speech/pronunciation)<br/>
        /// Example: [{"text":"Kubernetes","alias":"koo-ber-net-eez"}, {"text":"Speechify","ipa":"s p \u02C8i\u02D0 t\u0283 \u026A f a\u026A","case_sensitive":true}]
        /// </param>
        /// <param name="safetyIdentifier">
        /// An id for the person you make this speech for: a hash of your own user id, never<br/>
        /// an email address or other personal data. We keep it with the request, even with<br/>
        /// zero data retention, so that limits and blocks can apply to one person instead<br/>
        /// of your whole workspace. [Safety<br/>
        /// identifiers](https://docs.speechify.ai/build/guides/concepts/safety-identifiers)
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetSpeechRequest(
            string input,
            string voiceId,
            global::Speechify.GetSpeechRequestAudioFormat? audioFormat,
            string? language,
            global::Speechify.GetSpeechRequestModel? model,
            global::Speechify.GetSpeechOptionsRequest? options,
            global::Speechify.AudioOutputFormat? outputFormat,
            global::System.Collections.Generic.IList<global::Speechify.Pronunciation>? pronunciations,
            string? safetyIdentifier)
        {
            this.AudioFormat = audioFormat;
            this.Input = input ?? throw new global::System.ArgumentNullException(nameof(input));
            this.Language = language;
            this.Model = model;
            this.Options = options;
            this.OutputFormat = outputFormat;
            this.Pronunciations = pronunciations;
            this.SafetyIdentifier = safetyIdentifier;
            this.VoiceId = voiceId ?? throw new global::System.ArgumentNullException(nameof(voiceId));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSpeechRequest" /> class.
        /// </summary>
        public GetSpeechRequest()
        {
        }

    }
}