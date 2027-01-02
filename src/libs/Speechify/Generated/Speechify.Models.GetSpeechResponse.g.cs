
#nullable enable

namespace Speechify
{
    /// <summary>
    /// Example: {"audio_data":"example","audio_format":"wav","billable_characters_count":10,"speech_marks":{"chunks":[{}],"end":1,"end_time":1,"start":1,"start_time":1,"type":"example","value":"example"}}
    /// </summary>
    public sealed partial class GetSpeechResponse
    {
        /// <summary>
        /// The audio, in Base64.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_data")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required byte[] AudioData { get; set; }

        /// <summary>
        /// The format of the audio.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.GetSpeechResponseAudioFormatJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.GetSpeechResponseAudioFormat AudioFormat { get; set; }

        /// <summary>
        /// How many characters we billed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billable_characters_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long BillableCharactersCount { get; set; }

        /// <summary>
        /// The format you asked for with `output_format`. When you asked for more than an<br/>
        /// mp3 can hold, it is the bitrate you got.<br/>
        /// Example: mp3_24000_128
        /// </summary>
        /// <example>mp3_24000_128</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("output_format")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.AudioOutputFormatJsonConverter))]
        public global::Speechify.AudioOutputFormat? OutputFormat { get; set; }

        /// <summary>
        /// When each word is spoken, for highlighting text or captions.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speech_marks")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.SpeechMarks SpeechMarks { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSpeechResponse" /> class.
        /// </summary>
        /// <param name="audioData">
        /// The audio, in Base64.
        /// </param>
        /// <param name="audioFormat">
        /// The format of the audio.
        /// </param>
        /// <param name="billableCharactersCount">
        /// How many characters we billed.
        /// </param>
        /// <param name="speechMarks">
        /// When each word is spoken, for highlighting text or captions.
        /// </param>
        /// <param name="outputFormat">
        /// The format you asked for with `output_format`. When you asked for more than an<br/>
        /// mp3 can hold, it is the bitrate you got.<br/>
        /// Example: mp3_24000_128
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetSpeechResponse(
            byte[] audioData,
            global::Speechify.GetSpeechResponseAudioFormat audioFormat,
            long billableCharactersCount,
            global::Speechify.SpeechMarks speechMarks,
            global::Speechify.AudioOutputFormat? outputFormat)
        {
            this.AudioData = audioData ?? throw new global::System.ArgumentNullException(nameof(audioData));
            this.AudioFormat = audioFormat;
            this.BillableCharactersCount = billableCharactersCount;
            this.OutputFormat = outputFormat;
            this.SpeechMarks = speechMarks ?? throw new global::System.ArgumentNullException(nameof(speechMarks));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetSpeechResponse" /> class.
        /// </summary>
        public GetSpeechResponse()
        {
        }

    }
}