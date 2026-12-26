
#nullable enable

namespace Speechify
{
    /// <summary>
    /// Say the word with these sounds.
    /// </summary>
    public sealed partial class PronunciationIpa
    {
        /// <summary>
        /// One word, as it stands in `input`, up to 64 characters and without spaces. For a<br/>
        /// phrase, use one entry for each word, or an `alias`. Two entries for the same word<br/>
        /// return `400 validation_failed`. Capitals count only when both are `case_sensitive`.<br/>
        /// Example: Speechify
        /// </summary>
        /// <example>Speechify</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("text")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Text { get; set; }

        /// <summary>
        /// The sounds of the word, 1 to 64, separated by spaces or `|`: `s p ˈiː tʃ ɪ f<br/>
        /// aɪ`. They come from the model's list for the language. Simba 3.5 has one for<br/>
        /// English and one for all other languages. A stress mark belongs to its vowel, so<br/>
        /// `ˈiː` is one sound. An unknown sound returns `400 validation_failed` and is<br/>
        /// named there.<br/>
        /// Example: s p ˈiː tʃ ɪ f aɪ
        /// </summary>
        /// <example>s p ˈiː tʃ ɪ f aɪ</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("ipa")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Ipa { get; set; }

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
        /// Initializes a new instance of the <see cref="PronunciationIpa" /> class.
        /// </summary>
        /// <param name="text">
        /// One word, as it stands in `input`, up to 64 characters and without spaces. For a<br/>
        /// phrase, use one entry for each word, or an `alias`. Two entries for the same word<br/>
        /// return `400 validation_failed`. Capitals count only when both are `case_sensitive`.<br/>
        /// Example: Speechify
        /// </param>
        /// <param name="ipa">
        /// The sounds of the word, 1 to 64, separated by spaces or `|`: `s p ˈiː tʃ ɪ f<br/>
        /// aɪ`. They come from the model's list for the language. Simba 3.5 has one for<br/>
        /// English and one for all other languages. A stress mark belongs to its vowel, so<br/>
        /// `ˈiː` is one sound. An unknown sound returns `400 validation_failed` and is<br/>
        /// named there.<br/>
        /// Example: s p ˈiː tʃ ɪ f aɪ
        /// </param>
        /// <param name="caseSensitive">
        /// Whether capitals must match. They do not by default.<br/>
        /// Default Value: false
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public PronunciationIpa(
            string text,
            string ipa,
            bool? caseSensitive)
        {
            this.Text = text ?? throw new global::System.ArgumentNullException(nameof(text));
            this.Ipa = ipa ?? throw new global::System.ArgumentNullException(nameof(ipa));
            this.CaseSensitive = caseSensitive;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="PronunciationIpa" /> class.
        /// </summary>
        public PronunciationIpa()
        {
        }

    }
}