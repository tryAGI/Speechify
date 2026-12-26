
#nullable enable

namespace Speechify
{
    /// <summary>
    /// The speech is complete, and nothing more follows. There is no `[DONE]`.<br/>
    /// Example: {"type":"speech.done","billable_characters_count":11,"audio_duration_ms":1400}
    /// </summary>
    public sealed partial class SpeechDoneEvent
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"speech.done"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "speech.done";

        /// <summary>
        /// How many characters we billed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("billable_characters_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int BillableCharactersCount { get; set; }

        /// <summary>
        /// How long the audio is, in milliseconds.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("audio_duration_ms")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int AudioDurationMs { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechDoneEvent" /> class.
        /// </summary>
        /// <param name="billableCharactersCount">
        /// How many characters we billed.
        /// </param>
        /// <param name="audioDurationMs">
        /// How long the audio is, in milliseconds.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechDoneEvent(
            int billableCharactersCount,
            int audioDurationMs,
            string type = "speech.done")
        {
            this.Type = type;
            this.BillableCharactersCount = billableCharactersCount;
            this.AudioDurationMs = audioDurationMs;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechDoneEvent" /> class.
        /// </summary>
        public SpeechDoneEvent()
        {
        }

    }
}