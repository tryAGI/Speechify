
#nullable enable

namespace Speechify
{
    /// <summary>
    /// A piece of the audio, word timings, or both. The last one often has timings only.<br/>
    /// Times are milliseconds from the start of the whole speech, so join the audio pieces<br/>
    /// into one and use the times on that.<br/>
    /// Example: {"type":"speech.chunk","audio":"SUQzBAAAAAAAI1RTU0UAAAAPAAADTGF2ZjYxLjcuMTAw...","speech_marks":[{"type":"word","value":"Hello","start":0,"end":5,"start_time":0,"end_time":320}]}
    /// </summary>
    public sealed partial class SpeechChunkEvent
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"speech.chunk"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "speech.chunk";

        /// <summary>
        /// A piece of the audio, in Base64. Absent when the event has timings only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio")]
        public byte[]? Audio { get; set; }

        /// <summary>
        /// When each word is spoken, in milliseconds from the start of the whole speech.<br/>
        /// Absent when the event has audio only.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("speech_marks")]
        public global::System.Collections.Generic.IList<global::Speechify.NestedChunk>? SpeechMarks { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechChunkEvent" /> class.
        /// </summary>
        /// <param name="audio">
        /// A piece of the audio, in Base64. Absent when the event has timings only.
        /// </param>
        /// <param name="speechMarks">
        /// When each word is spoken, in milliseconds from the start of the whole speech.<br/>
        /// Absent when the event has audio only.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechChunkEvent(
            byte[]? audio,
            global::System.Collections.Generic.IList<global::Speechify.NestedChunk>? speechMarks,
            string type = "speech.chunk")
        {
            this.Type = type;
            this.Audio = audio;
            this.SpeechMarks = speechMarks;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechChunkEvent" /> class.
        /// </summary>
        public SpeechChunkEvent()
        {
        }

    }
}