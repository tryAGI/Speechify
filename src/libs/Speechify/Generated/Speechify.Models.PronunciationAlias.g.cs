
#nullable enable

namespace Speechify
{
    /// <summary>
    /// Say other words in its place.
    /// </summary>
    public sealed partial class PronunciationAlias
    {
        /// <summary>
        /// The word or phrase as it stands in `input`, up to 64 characters. Two entries for the<br/>
        /// same text return `400 validation_failed`. Capitals count only when both are<br/>
        /// `case_sensitive`.<br/>
        /// Example: Speechify
        /// </summary>
        /// <example>Speechify</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// What to say instead, up to 160 characters: a spelling that sounds right<br/>
        /// (`koo-ber-net-eez`), or another word (`sass` for `SaaS`).<br/>
        /// Example: koo-ber-net-eez
        /// </summary>
        /// <example>koo-ber-net-eez</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("alias")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Alias { get; set; }

        /// <summary>
        /// Whether capitals must match. They do not by default.<br/>
        /// Default Value: false
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("case_sensitive")]
        public bool? CaseSensitive { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="PronunciationAlias" /> class.
        /// </summary>
        /// <param name="text">
        /// The word or phrase as it stands in `input`, up to 64 characters. Two entries for the<br/>
        /// same text return `400 validation_failed`. Capitals count only when both are<br/>
        /// `case_sensitive`.<br/>
        /// Example: Speechify
        /// </param>
        /// <param name="alias">
        /// What to say instead, up to 160 characters: a spelling that sounds right<br/>
        /// (`koo-ber-net-eez`), or another word (`sass` for `SaaS`).<br/>
        /// Example: koo-ber-net-eez
        /// </param>
        /// <param name="caseSensitive">
        /// Whether capitals must match. They do not by default.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PronunciationAlias(
            string text,
            string alias,
            bool? caseSensitive)
        {
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.Alias = alias ?? throw new global::System.ArgumentNullException(nameof(alias));
            this.CaseSensitive = caseSensitive;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PronunciationAlias" /> class.
        /// </summary>
        public PronunciationAlias()
        {
        }

    }
}