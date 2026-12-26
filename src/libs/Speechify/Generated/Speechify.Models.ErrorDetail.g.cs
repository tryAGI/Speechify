
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ErrorDetail
    {
        /// <summary>
        /// Stable machine-readable error code. Additive only: codes are<br/>
        /// never renamed, only deprecated. SDKs may map each code to a<br/>
        /// typed exception class. Status-code semantics:<br/>
        /// 4xx codes describe caller-fixable issues; 5xx codes describe<br/>
        /// server-side failures and are safe to retry with backoff for<br/>
        /// idempotent requests.<br/>
        /// Example: caller_not_found
        /// </summary>
        /// <example>caller_not_found</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("code")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.ErrorCodeJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.ErrorCode Code { get; set; }

        /// <summary>
        /// What went wrong, for people to read. The words can change, so let your code<br/>
        /// check `code`.<br/>
        /// Example: Agent 'agent_01arz3ndektsv4rrffq69g5fav' does not exist or is not accessible to this workspace.
        /// </summary>
        /// <example>Agent 'agent_01arz3ndektsv4rrffq69g5fav' does not exist or is not accessible to this workspace.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("message")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Message { get; set; }

        /// <summary>
        /// What is wrong with each field, by its path. Only on a 400 for a field, mostly<br/>
        /// with `validation_failed`.<br/>
        /// Example: {"tools[0].config.url":"must be a valid URL","tools[0].config.method":"must be POST or GET"}
        /// </summary>
        /// <example>{"tools[0].config.url":"must be a valid URL","tools[0].config.method":"must be POST or GET"}</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("fields")]
        public global::System.Collections.Generic.Dictionary<string, string>? Fields { get; set; }

        /// <summary>
        /// More about the problem, on the few errors that have more to say. What is in it<br/>
        /// depends on the `code`. You can ignore what you do not know.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("details")]
        public object? Details { get; set; }

        /// <summary>
        /// A page that helps with this error, when there is one.<br/>
        /// Example: https://docs.speechify.ai/docs/api-limits
        /// </summary>
        /// <example>https://docs.speechify.ai/docs/api-limits</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("docs_url")]
        public string? DocsUrl { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorDetail" /> class.
        /// </summary>
        /// <param name="code">
        /// Stable machine-readable error code. Additive only: codes are<br/>
        /// never renamed, only deprecated. SDKs may map each code to a<br/>
        /// typed exception class. Status-code semantics:<br/>
        /// 4xx codes describe caller-fixable issues; 5xx codes describe<br/>
        /// server-side failures and are safe to retry with backoff for<br/>
        /// idempotent requests.<br/>
        /// Example: caller_not_found
        /// </param>
        /// <param name="message">
        /// What went wrong, for people to read. The words can change, so let your code<br/>
        /// check `code`.<br/>
        /// Example: Agent 'agent_01arz3ndektsv4rrffq69g5fav' does not exist or is not accessible to this workspace.
        /// </param>
        /// <param name="fields">
        /// What is wrong with each field, by its path. Only on a 400 for a field, mostly<br/>
        /// with `validation_failed`.<br/>
        /// Example: {"tools[0].config.url":"must be a valid URL","tools[0].config.method":"must be POST or GET"}
        /// </param>
        /// <param name="details">
        /// More about the problem, on the few errors that have more to say. What is in it<br/>
        /// depends on the `code`. You can ignore what you do not know.
        /// </param>
        /// <param name="docsUrl">
        /// A page that helps with this error, when there is one.<br/>
        /// Example: https://docs.speechify.ai/docs/api-limits
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ErrorDetail(
            global::Speechify.ErrorCode code,
            string message,
            global::System.Collections.Generic.Dictionary<string, string>? fields,
            object? details,
            string? docsUrl)
        {
            this.Code = code;
            this.Message = message ?? throw new global::System.ArgumentNullException(nameof(message));
            this.Fields = fields;
            this.Details = details;
            this.DocsUrl = docsUrl;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ErrorDetail" /> class.
        /// </summary>
        public ErrorDetail()
        {
        }

    }
}