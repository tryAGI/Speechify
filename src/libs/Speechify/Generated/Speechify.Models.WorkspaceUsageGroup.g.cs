
#nullable enable

namespace Speechify
{
    /// <summary>
    /// What one model, project or API key used of one product.
    /// </summary>
    public sealed partial class WorkspaceUsageGroup
    {
        /// <summary>
        /// The id of the model, project or API key. `null` when there is none, such as for<br/>
        /// the Default project or the console.<br/>
        /// Example: simba-3.5
        /// </summary>
        /// <example>simba-3.5</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("value")]
        public string? Value { get; set; }

        /// <summary>
        /// What the usage was: `tts` speech synthesis, `calls` live voice<br/>
        /// calls, `llm` language-model tokens, `stt` speech to text audio<br/>
        /// (Speechify Dictation), or `other` for usage of a product this<br/>
        /// report does not name yet.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("product")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.WorkspaceUsageGroupProductJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.WorkspaceUsageGroupProduct Product { get; set; }

        /// <summary>
        /// How much was used, in `unit`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("quantity")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double Quantity { get; set; }

        /// <summary>
        /// The unit `quantity` is in: `characters` for `tts`, `minutes` for<br/>
        /// `calls`, `seconds` of audio billed for `stt`, and `usd` for<br/>
        /// `llm`, because language-model tokens are metered by their<br/>
        /// list-price cost in US dollars rather than counted. `units` for<br/>
        /// `other`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("unit")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.WorkspaceUsageGroupUnitJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.WorkspaceUsageGroupUnit Unit { get; set; }

        /// <summary>
        /// What this group cost, in US dollars, with up to 6 decimal places. It is below<br/>
        /// zero only when your plan counts it as a credit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double CostUsd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkspaceUsageGroup" /> class.
        /// </summary>
        /// <param name="product">
        /// What the usage was: `tts` speech synthesis, `calls` live voice<br/>
        /// calls, `llm` language-model tokens, `stt` speech to text audio<br/>
        /// (Speechify Dictation), or `other` for usage of a product this<br/>
        /// report does not name yet.
        /// </param>
        /// <param name="quantity">
        /// How much was used, in `unit`.
        /// </param>
        /// <param name="unit">
        /// The unit `quantity` is in: `characters` for `tts`, `minutes` for<br/>
        /// `calls`, `seconds` of audio billed for `stt`, and `usd` for<br/>
        /// `llm`, because language-model tokens are metered by their<br/>
        /// list-price cost in US dollars rather than counted. `units` for<br/>
        /// `other`.
        /// </param>
        /// <param name="costUsd">
        /// What this group cost, in US dollars, with up to 6 decimal places. It is below<br/>
        /// zero only when your plan counts it as a credit.
        /// </param>
        /// <param name="value">
        /// The id of the model, project or API key. `null` when there is none, such as for<br/>
        /// the Default project or the console.<br/>
        /// Example: simba-3.5
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WorkspaceUsageGroup(
            global::Speechify.WorkspaceUsageGroupProduct product,
            double quantity,
            global::Speechify.WorkspaceUsageGroupUnit unit,
            double costUsd,
            string? value)
        {
            this.Value = value;
            this.Product = product;
            this.Quantity = quantity;
            this.Unit = unit;
            this.CostUsd = costUsd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkspaceUsageGroup" /> class.
        /// </summary>
        public WorkspaceUsageGroup()
        {
        }

    }
}