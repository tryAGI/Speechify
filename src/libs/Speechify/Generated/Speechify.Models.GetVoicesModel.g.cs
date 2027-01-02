
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class GetVoicesModel
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("languages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Speechify.GetVoiceLanguage> Languages { get; set; }

        /// <summary>
        /// A model this voice works with. Only models that your workspace can use are<br/>
        /// listed.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.GetVoicesModelNameJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.GetVoicesModelName Name { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="GetVoicesModel" /> class.
        /// </summary>
        /// <param name="languages"></param>
        /// <param name="name">
        /// A model this voice works with. Only models that your workspace can use are<br/>
        /// listed.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public GetVoicesModel(
            global::System.Collections.Generic.IList<global::Speechify.GetVoiceLanguage> languages,
            global::Speechify.GetVoicesModelName name)
        {
            this.Languages = languages ?? throw new global::System.ArgumentNullException(nameof(languages));
            this.Name = name;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="GetVoicesModel" /> class.
        /// </summary>
        public GetVoicesModel()
        {
        }

    }
}