
#nullable enable

namespace Speechify
{
    /// <summary>
    /// Every error has this shape. Check `error.code` in your code, show `error.message` to<br/>
    /// people, and read `error.fields` for what is wrong with each field. `request_id` is<br/>
    /// also in the `Speechify-Request-Id` header: send it to us when you ask for help.<br/>
    /// Example: {"error":{"code":"caller_not_found","message":"Agent \u0027agent_01arz3ndektsv4rrffq69g5fav\u0027 does not exist or is not accessible to this workspace.","fields":{"tools[0].config.url":"must be a valid URL","tools[0].config.method":"must be POST or GET"}},"request_id":"7f3a2c1b4d5e6f7a"}
    /// </summary>
    public sealed partial class Error
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("error")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.ErrorDetail Error1 { get; set; }

        /// <summary>
        /// The id of this request. Send it to us when you ask for help.<br/>
        /// Example: 7f3a2c1b4d5e6f7a
        /// </summary>
        /// <example>7f3a2c1b4d5e6f7a</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("request_id")]
        public string? RequestId { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Error" /> class.
        /// </summary>
        /// <param name="error1"></param>
        /// <param name="requestId">
        /// The id of this request. Send it to us when you ask for help.<br/>
        /// Example: 7f3a2c1b4d5e6f7a
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Error(
            global::Speechify.ErrorDetail error1,
            string? requestId)
        {
            this.Error1 = error1 ?? throw new global::System.ArgumentNullException(nameof(error1));
            this.RequestId = requestId;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Error" /> class.
        /// </summary>
        public Error()
        {
        }

    }
}