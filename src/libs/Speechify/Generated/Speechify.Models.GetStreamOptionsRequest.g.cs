
#nullable enable

namespace Speechify
{
    /// <summary>
    /// How loud it is, and how it reads numbers.
    /// </summary>
    public sealed partial class GetStreamOptionsRequest
    {
        /// <summary>
        /// Brings every voice to the same loudness: -14 LUFS, a true peak of -2 dBTP and a<br/>
        /// range of 7 LU. It adds some waiting time. Without it, the audio is as loud as<br/>
        /// the voice was recorded, which can be quiet or loud.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("loudness_normalization")]
        public bool? LoudnessNormalization { get; set; }

        /// <summary>
        /// Turns numbers, dates and the like into words: "55" becomes "fifty five". It adds<br/>
        /// some waiting time.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("text_normalization")]
        public bool? TextNormalization { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetStreamOptionsRequest" /> class.
        /// </summary>
        /// <param name="loudnessNormalization">
        /// Brings every voice to the same loudness: -14 LUFS, a true peak of -2 dBTP and a<br/>
        /// range of 7 LU. It adds some waiting time. Without it, the audio is as loud as<br/>
        /// the voice was recorded, which can be quiet or loud.<br/>
        /// Default Value: false
        /// </param>
        /// <param name="textNormalization">
        /// Turns numbers, dates and the like into words: "55" becomes "fifty five". It adds<br/>
        /// some waiting time.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetStreamOptionsRequest(
            bool? loudnessNormalization,
            bool? textNormalization)
        {
            this.LoudnessNormalization = loudnessNormalization;
            this.TextNormalization = textNormalization;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetStreamOptionsRequest" /> class.
        /// </summary>
        public GetStreamOptionsRequest()
        {
        }

    }
}