
#nullable enable

namespace Speechify
{
    /// <summary>
    /// The speech models your workspace can use. A model retired in your API version is not<br/>
    /// in the list, and returns `400 model_retired` when you name it.<br/>
    /// Example: {"models":[{"id":"simba-3.0","name":"Simba 3.0","default":true,"recommended":false,"deprecated":false,"description":"Streaming-native model serving both English and multilingual synthesis under one id: English, German, Spanish, French, Italian and Portuguese, routed by the request \u0060language\u0060. The default when a request omits \u0060model\u0060.","languages":["en","de-DE","es-ES","es-MX","fr-FR","it-IT","pt-BR"],"endpoints":["/v1/audio/speech","/v1/audio/stream","/v1/audio/stream/with-timestamps"],"curated_voices":false,"english_voices_only":false,"pronunciation_languages":[]},{"id":"simba-3.2","name":"Simba 3.2","default":false,"recommended":false,"deprecated":false,"description":"Streaming-native English model. Serves every English voice in the catalog, your workspace\u0027s own cloned voices included. Use \u0060simba-3.5\u0060 for any other language.","languages":["en"],"endpoints":["/v1/audio/speech","/v1/audio/stream","/v1/audio/stream/with-timestamps"],"curated_voices":false,"english_voices_only":true,"pronunciation_languages":[]},{"id":"simba-3.5","name":"Simba 3.5","default":false,"recommended":true,"deprecated":false,"description":"Streaming-native model covering 48 languages under one id, English included, routed by the request \u0060language\u0060. Accepted on /v1/audio/speech, /v1/audio/stream, /v1/audio/stream/with-timestamps and the /v1/audio/stream/ws input stream.","languages":["en","ar","be","bn","bs","ca","cs","da","de","el","es","fa","fi","fr","gu","he","hi","hr","hu","id","it","ja","ka","kk","ko","la","mr","ms","my","nl","no","pl","pt","ro","ru","sk","sl","sr","sv","ta","te","th","tl","tr","uk","ur","vi","zh"],"endpoints":["/v1/audio/speech","/v1/audio/stream","/v1/audio/stream/with-timestamps"],"curated_voices":false,"english_voices_only":false,"pronunciation_languages":["en","ar","be","bn","bs","ca","cs","da","de","el","es","fa","fi","fr","gu","he","hi","hr","hu","id","it","ja","ka","kk","ko","la","mr","ms","my","nl","no","pl","pt","ro","ru","sk","sl","sr","sv","ta","te","th","tl","tr","uk","ur","vi","zh"]}],"dialogue_models":[{"id":"simba-dialogue-1.0","name":"Simba Dialogue 1.0","default":true,"recommended":false,"deprecated":false,"description":"Multi-speaker model that renders a speaker-attributed script as one conversation with natural turn-taking.","languages":["en"],"endpoints":["/v1/audio/dialogue"],"curated_voices":false,"english_voices_only":true,"pronunciation_languages":[]}]}
    /// </summary>
    public sealed partial class ModelsResponse
    {
        /// <summary>
        /// The models for one speaker.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("models")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Speechify.Model> Models { get; set; }

        /// <summary>
        /// Models for more than one speaker. They work only on `POST /v1/audio/dialogue`,<br/>
        /// and the models in `models` do not work there. `default` marks the one you get<br/>
        /// without `model`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dialogue_models")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Speechify.Model> DialogueModels { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelsResponse" /> class.
        /// </summary>
        /// <param name="models">
        /// The models for one speaker.
        /// </param>
        /// <param name="dialogueModels">
        /// Models for more than one speaker. They work only on `POST /v1/audio/dialogue`,<br/>
        /// and the models in `models` do not work there. `default` marks the one you get<br/>
        /// without `model`.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ModelsResponse(
            global::System.Collections.Generic.IList<global::Speechify.Model> models,
            global::System.Collections.Generic.IList<global::Speechify.Model> dialogueModels)
        {
            this.Models = models ?? throw new global::System.ArgumentNullException(nameof(models));
            this.DialogueModels = dialogueModels ?? throw new global::System.ArgumentNullException(nameof(dialogueModels));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ModelsResponse" /> class.
        /// </summary>
        public ModelsResponse()
        {
        }

    }
}