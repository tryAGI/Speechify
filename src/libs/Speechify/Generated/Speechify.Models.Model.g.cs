
#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Speechify
{
    /// <summary>
    /// One speech model.<br/>
    /// Example: {"id":"simba-3.0","name":"Simba 3.0","default":true,"recommended":false,"deprecated":false,"description":"Streaming-native model serving both English and multilingual synthesis under one id: English, German, Spanish, French, Italian and Portuguese, routed by the request \u0060language\u0060. The default when a request omits \u0060model\u0060.","languages":["en","de-DE","es-ES","es-MX","fr-FR","it-IT","pt-BR"],"endpoints":["/v1/audio/speech","/v1/audio/stream","/v1/audio/stream/with-timestamps"],"curated_voices":false,"english_voices_only":false,"pronunciation_languages":[]}
    /// </summary>
    public sealed partial class Model
    {
        /// <summary>
        /// Send this as `model`.<br/>
        /// Example: simba-3.0
        /// </summary>
        /// <example>simba-3.0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// Its name, for people.<br/>
        /// Example: Simba 3.0
        /// </summary>
        /// <example>Simba 3.0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// Whether you get this model when you send no `model`. One model is the default.<br/>
        /// It is not always the one we recommend.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("default")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Default { get; set; }

        /// <summary>
        /// Whether we recommend this model for new work. One model is.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("recommended")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Recommended { get; set; }

        /// <summary>
        /// Whether this is an old model. Choose another one for new work. `retired_at` says<br/>
        /// when it goes.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deprecated")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Deprecated { get; set; }

        /// <summary>
        /// The API version from which you can no longer choose this model, as `YYYY-MM-DD`.<br/>
        /// You see it only while your workspace is on an older version. Without a date, no<br/>
        /// end is planned.<br/>
        /// Example: 2026-09-21
        /// </summary>
        /// <example>2026-09-21</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("retired_at")]
        public global::System.DateTime? RetiredAt { get; set; }

        /// <summary>
        /// The day another model takes over this id, as `YYYY-MM-DD`, on every API version.<br/>
        /// Your requests keep working and the audio changes. Without a date, no end is<br/>
        /// planned.<br/>
        /// Example: 2026-11-21
        /// </summary>
        /// <example>2026-11-21</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("sunset_at")]
        public global::System.DateTime? SunsetAt { get; set; }

        /// <summary>
        /// What it is, in one line.<br/>
        /// Example: Streaming-native synthesis in English and six European languages, routed by the request `language`.
        /// </summary>
        /// <example>Streaming-native synthesis in English and six European languages, routed by the request `language`.</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("description")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Description { get; set; }

        /// <summary>
        /// The languages it speaks, as values for `language`, such as `en` or `fr-FR`. We<br/>
        /// may add more.<br/>
        /// Example: [en]
        /// </summary>
        /// <example>[en]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("languages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Languages { get; set; }

        /// <summary>
        /// The endpoints that take this model. Any other returns 400.<br/>
        /// Example: [/v1/audio/speech, /v1/audio/stream]
        /// </summary>
        /// <example>[/v1/audio/speech, /v1/audio/stream]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("endpoints")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> Endpoints { get; set; }

        /// <summary>
        /// Always `false`, and kept only so that older code does not break. Every voice<br/>
        /// works on every model, except where `english_voices_only` is true.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("curated_voices")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CuratedVoices { get; set; }

        /// <summary>
        /// Whether it takes only English voices.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("english_voices_only")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool EnglishVoicesOnly { get; set; }

        /// <summary>
        /// The languages in which `pronunciations` works with this model. Empty when it<br/>
        /// does not. In any other language, a request with `pronunciations` returns `400<br/>
        /// pronunciations_unsupported`. The request's `language` decides, or the voice's<br/>
        /// own.<br/>
        /// Example: [de-DE, es-ES, fr-FR]
        /// </summary>
        /// <example>[de-DE, es-ES, fr-FR]</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("pronunciation_languages")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<string> PronunciationLanguages { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Model" /> class.
        /// </summary>
        /// <param name="id">
        /// Send this as `model`.<br/>
        /// Example: simba-3.0
        /// </param>
        /// <param name="name">
        /// Its name, for people.<br/>
        /// Example: Simba 3.0
        /// </param>
        /// <param name="default">
        /// Whether you get this model when you send no `model`. One model is the default.<br/>
        /// It is not always the one we recommend.
        /// </param>
        /// <param name="recommended">
        /// Whether we recommend this model for new work. One model is.
        /// </param>
        /// <param name="deprecated">
        /// Whether this is an old model. Choose another one for new work. `retired_at` says<br/>
        /// when it goes.
        /// </param>
        /// <param name="description">
        /// What it is, in one line.<br/>
        /// Example: Streaming-native synthesis in English and six European languages, routed by the request `language`.
        /// </param>
        /// <param name="languages">
        /// The languages it speaks, as values for `language`, such as `en` or `fr-FR`. We<br/>
        /// may add more.<br/>
        /// Example: [en]
        /// </param>
        /// <param name="endpoints">
        /// The endpoints that take this model. Any other returns 400.<br/>
        /// Example: [/v1/audio/speech, /v1/audio/stream]
        /// </param>
        /// <param name="curatedVoices">
        /// Always `false`, and kept only so that older code does not break. Every voice<br/>
        /// works on every model, except where `english_voices_only` is true.
        /// </param>
        /// <param name="englishVoicesOnly">
        /// Whether it takes only English voices.
        /// </param>
        /// <param name="pronunciationLanguages">
        /// The languages in which `pronunciations` works with this model. Empty when it<br/>
        /// does not. In any other language, a request with `pronunciations` returns `400<br/>
        /// pronunciations_unsupported`. The request's `language` decides, or the voice's<br/>
        /// own.<br/>
        /// Example: [de-DE, es-ES, fr-FR]
        /// </param>
        /// <param name="retiredAt">
        /// The API version from which you can no longer choose this model, as `YYYY-MM-DD`.<br/>
        /// You see it only while your workspace is on an older version. Without a date, no<br/>
        /// end is planned.<br/>
        /// Example: 2026-09-21
        /// </param>
        /// <param name="sunsetAt">
        /// The day another model takes over this id, as `YYYY-MM-DD`, on every API version.<br/>
        /// Your requests keep working and the audio changes. Without a date, no end is<br/>
        /// planned.<br/>
        /// Example: 2026-11-21
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Model(
            string id,
            string name,
            bool @default,
            bool recommended,
            bool deprecated,
            string description,
            global::System.Collections.Generic.IList<string> languages,
            global::System.Collections.Generic.IList<string> endpoints,
            bool curatedVoices,
            bool englishVoicesOnly,
            global::System.Collections.Generic.IList<string> pronunciationLanguages,
            global::System.DateTime? retiredAt,
            global::System.DateTime? sunsetAt)
        {
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.Default = @default;
            this.Recommended = recommended;
            this.Deprecated = deprecated;
            this.RetiredAt = retiredAt;
            this.SunsetAt = sunsetAt;
            this.Description = description ?? throw new global::System.ArgumentNullException(nameof(description));
            this.Languages = languages ?? throw new global::System.ArgumentNullException(nameof(languages));
            this.Endpoints = endpoints ?? throw new global::System.ArgumentNullException(nameof(endpoints));
            this.CuratedVoices = curatedVoices;
            this.EnglishVoicesOnly = englishVoicesOnly;
            this.PronunciationLanguages = pronunciationLanguages ?? throw new global::System.ArgumentNullException(nameof(pronunciationLanguages));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Model" /> class.
        /// </summary>
        public Model()
        {
        }

    }
}