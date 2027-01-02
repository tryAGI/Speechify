
#nullable enable

namespace Speechify
{
    /// <summary>
    /// What we found in one clip. `watermarked: true` is good evidence that we made it.<br/>
    /// `watermarked: false` proves nothing.<br/>
    /// Example: {"watermarked":true,"confidence":0.98}
    /// </summary>
    public sealed partial class WatermarkDetectionResponse
    {
        /// <summary>
        /// Whether the clip carries our watermark.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("watermarked")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Watermarked { get; set; }

        /// <summary>
        /// How sure we are, from 0 to 1. The numbers can shift when we update the detector.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("confidence")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Confidence { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WatermarkDetectionResponse" /> class.
        /// </summary>
        /// <param name="watermarked">
        /// Whether the clip carries our watermark.
        /// </param>
        /// <param name="confidence">
        /// How sure we are, from 0 to 1. The numbers can shift when we update the detector.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WatermarkDetectionResponse(
            bool watermarked,
            double confidence)
        {
            this.Watermarked = watermarked;
            this.Confidence = confidence;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WatermarkDetectionResponse" /> class.
        /// </summary>
        public WatermarkDetectionResponse()
        {
        }

    }
}