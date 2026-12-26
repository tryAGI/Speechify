#nullable enable

namespace Speechify
{
    public partial interface IAudioClient
    {
        /// <summary>
        /// Create Speech<br/>
        /// Speech as one finished file. You get JSON with the audio in Base64, the time of<br/>
        /// every word, and the number of characters we billed. To play it sooner, or for longer<br/>
        /// text, use `POST /v1/audio/stream`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.GetSpeechResponse> CreateSpeechAsync(

            global::Speechify.GetSpeechRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Speech<br/>
        /// Speech as one finished file. You get JSON with the audio in Base64, the time of<br/>
        /// every word, and the number of characters we billed. To play it sooner, or for longer<br/>
        /// text, use `POST /v1/audio/stream`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the declared base64 payload is decoded into incrementally, without materializing the response model or a payload array. Array payloads concatenate in document order; a missing or null payload writes nothing. If the call fails after some payload was decoded, the destination may already contain a partial payload.</param>
        /// <returns>The number of payload bytes written to <paramref name="destination"/>.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> CreateSpeechWriteToAsync(

            global::Speechify.GetSpeechRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Speech<br/>
        /// Speech as one finished file. You get JSON with the audio in Base64, the time of<br/>
        /// every word, and the number of characters we billed. To play it sooner, or for longer<br/>
        /// text, use `POST /v1/audio/stream`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.GetSpeechResponse>> CreateSpeechAsResponseAsync(

            global::Speechify.GetSpeechRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Speech<br/>
        /// Speech as one finished file. You get JSON with the audio in Base64, the time of<br/>
        /// every word, and the number of characters we billed. To play it sooner, or for longer<br/>
        /// text, use `POST /v1/audio/stream`.
        /// </summary>
        /// <param name="audioFormat">
        /// The format of the audio. You get `wav` when you send none, but that can change,<br/>
        /// so always send one. `output_format` gives you more control.<br/>
        /// Default Value: wav
        /// </param>
        /// <param name="input">
        /// The text to speak, or SSML. Up to 2,000 spoken characters, which are the ones we<br/>
        /// bill, and up to 20,000 with the SSML tags.<br/>
        /// [SSML](https://docs.speechify.ai/build/guides/text-to-speech/ssml) sets pauses,<br/>
        /// speed, pitch, volume and pronunciation. Emotion and emphasis tags are accepted<br/>
        /// and change nothing.
        /// </param>
        /// <param name="language">
        /// The language of the text, such as `fr-FR` or `fr`. Without it, the voice's own<br/>
        /// language decides. [All<br/>
        /// languages](https://docs.speechify.ai/build/guides/text-to-speech/language-support)
        /// </param>
        /// <param name="model">
        /// Without it you get `simba-3.0`.<br/>
        /// | Model | Languages |<br/>
        /// | --- | --- |<br/>
        /// | `simba-3.5`, recommended | 48, with every voice |<br/>
        /// | `simba-3.2` | English. A voice in another language returns 400 |<br/>
        /// | `simba-3.0` | English, German, Spanish, French, Italian, Brazilian Portuguese |<br/>
        /// `simba-english` and `simba-multilingual` are retired. From API version<br/>
        /// `2026-09-21` they return `400 model_retired`, and before it they are served by<br/>
        /// Simba 3.5. `GET /v1/audio/models` lists what you can use.<br/>
        /// Default Value: simba-3.0
        /// </param>
        /// <param name="options">
        /// How loud it is, and how it reads numbers.
        /// </param>
        /// <param name="outputFormat">
        /// The format, sample rate and bitrate, such as `mp3_24000_128`. It wins over<br/>
        /// `audio_format`.<br/>
        /// Example: mp3_24000_128
        /// </param>
        /// <param name="pronunciations">
        /// How to say certain words in `input`. Each entry has a `text`, and either its sounds<br/>
        /// (`ipa`) or other words to say in its place (`alias`). At most 200 entries, not<br/>
        /// billed.<br/>
        /// - **Matching:** whole words, whatever their capitals unless you set<br/>
        ///   `case_sensitive`. In Chinese, Japanese, Korean, Thai, Lao, Khmer and Burmese,<br/>
        ///   anywhere in the text. The longest entry wins.<br/>
        /// - **Languages:** those in `pronunciation_languages` of the model. Any other returns<br/>
        ///   `400 pronunciations_unsupported`.<br/>
        /// - **Mistakes:** `400 validation_failed` names each wrong entry in `fields`, such as<br/>
        ///   `pronunciations[3].ipa`, before anything is made or billed. With every `alias` in<br/>
        ///   place, `input` can have 20,000 characters.<br/>
        /// Word timings still count in `input` as you sent it.<br/>
        /// [Pronunciation](https://docs.speechify.ai/build/guides/text-to-speech/pronunciation)<br/>
        /// Example: [{"text":"Kubernetes","alias":"koo-ber-net-eez"}, {"text":"Speechify","ipa":"s p \u02C8i\u02D0 t\u0283 \u026A f a\u026A","case_sensitive":true}]
        /// </param>
        /// <param name="safetyIdentifier">
        /// An id for the person you make this speech for: a hash of your own user id, never<br/>
        /// an email address or other personal data. We keep it with the request, even with<br/>
        /// zero data retention, so that limits and blocks can apply to one person instead<br/>
        /// of your whole workspace. [Safety<br/>
        /// identifiers](https://docs.speechify.ai/build/guides/concepts/safety-identifiers)
        /// </param>
        /// <param name="voiceId">
        /// The voice, such as `harper_32`. `GET /v1/voices` lists them all.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.GetSpeechResponse> CreateSpeechAsync(
            string input,
            string voiceId,
            global::Speechify.GetSpeechRequestAudioFormat? audioFormat = default,
            string? language = default,
            global::Speechify.GetSpeechRequestModel? model = default,
            global::Speechify.GetSpeechOptionsRequest? options = default,
            global::Speechify.AudioOutputFormat? outputFormat = default,
            global::System.Collections.Generic.IList<global::Speechify.Pronunciation>? pronunciations = default,
            string? safetyIdentifier = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}