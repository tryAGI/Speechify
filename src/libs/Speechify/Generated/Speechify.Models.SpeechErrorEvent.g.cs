
#nullable enable

namespace Speechify
{
    /// <summary>
    /// Something failed after the start, so the status code was already sent:<br/>
    /// `upstream_failure`, or `content_policy_violation` when our content policy refused<br/>
    /// the text. Nothing more follows.<br/>
    /// Example: {"type":"speech.error","error":{"code":"upstream_failure","message":"synthesis failed mid-stream"},"request_id":"7f3a2c1b4d5e6f7a"}
    /// </summary>
    public sealed partial class SpeechErrorEvent
    {
        /// <summary>
        ///
        /// </summary>
        /// <default>"speech.error"</default>
        [global::System.Text.Json.Serialization.JsonPropertyName("type")]
        public string Type { get; set; } = "speech.error";

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.ErrorDetail Error { get; set; }

        /// <summary>
        /// The id of this request. Send it to us when you ask for help.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechErrorEvent" /> class.
        /// </summary>
        /// <param name="error"></param>
        /// <param name="requestId">
        /// The id of this request. Send it to us when you ask for help.
        /// </param>
        /// <param name="type"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public SpeechErrorEvent(
            global::Speechify.ErrorDetail error,
            string? requestId,
            string type = "speech.error")
        {
            this.Type = type;
            this.Error = error ?? throw new global::System.ArgumentNullException(nameof(error));
            this.RequestId = requestId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="SpeechErrorEvent" /> class.
        /// </summary>
        public SpeechErrorEvent()
        {
        }

        /// <summary>
        /// Creates a new <see cref="SpeechErrorEvent"/> from its single non-const required field,
        /// hardcoding any const discriminator fields.
        /// </summary>
        public static SpeechErrorEvent FromError(global::Speechify.ErrorDetail error)
        {
            return new SpeechErrorEvent
            {
                Error = error,
            };
        }

    }
}