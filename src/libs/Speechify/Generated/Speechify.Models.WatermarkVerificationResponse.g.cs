
#nullable enable

namespace Speechify
{
    /// <summary>
    /// What we found in one clip. `watermarked: true` is good evidence that we made it.<br/>
    /// `watermarked: false` proves nothing. For a confidence score, use `POST<br/>
    /// /v1/audio/watermark/detect`.<br/>
    /// Example: {"watermarked":true}
    /// </summary>
    public sealed partial class WatermarkVerificationResponse
    {
        /// <summary>
        /// Whether the clip carries the Speechify watermark.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("watermarked")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Watermarked { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WatermarkVerificationResponse" /> class.
        /// </summary>
        /// <param name="watermarked">
        /// Whether the clip carries the Speechify watermark.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WatermarkVerificationResponse(
            bool watermarked)
        {
            this.Watermarked = watermarked;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WatermarkVerificationResponse" /> class.
        /// </summary>
        public WatermarkVerificationResponse()
        {
        }

    }
}