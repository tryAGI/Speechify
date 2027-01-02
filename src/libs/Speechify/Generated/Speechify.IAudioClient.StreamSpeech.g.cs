#nullable enable

namespace Speechify
{
    public partial interface IAudioClient
    {
        /// <summary>
        /// Stream Speech<br/>
        /// Speech as it is made, for playing right away. The reply is raw audio, piece by<br/>
        /// piece. Choose the format with `output_format`, or with the `Accept` header. To get<br/>
        /// one JSON reply with word timings, use `POST /v1/audio/speech`.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<byte[]> StreamSpeechAsync(

            global::Speechify.GetStreamRequest request,
            global::Speechify.StreamSpeechAccept? accept = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stream Speech<br/>
        /// Speech as it is made, for playing right away. The reply is raw audio, piece by<br/>
        /// piece. Choose the format with `output_format`, or with the `Accept` header. To get<br/>
        /// one JSON reply with word timings, use `POST /v1/audio/speech`.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::System.IO.Stream> StreamSpeechAsStreamAsync(

            global::Speechify.GetStreamRequest request,
            global::Speechify.StreamSpeechAccept? accept = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stream Speech<br/>
        /// Speech as it is made, for playing right away. The reply is raw audio, piece by<br/>
        /// piece. Choose the format with `output_format`, or with the `Accept` header. To get<br/>
        /// one JSON reply with word timings, use `POST /v1/audio/speech`.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="request"></param>
        /// <returns>The response metadata and an unbuffered body stream. The caller must dispose Body to release the HTTP response.</returns>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::System.IO.Stream>> StreamSpeechAsStreamAsResponseAsync(

            global::Speechify.GetStreamRequest request,
            global::Speechify.StreamSpeechAccept? accept = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stream Speech<br/>
        /// Speech as it is made, for playing right away. The reply is raw audio, piece by<br/>
        /// piece. Choose the format with `output_format`, or with the `Accept` header. To get<br/>
        /// one JSON reply with word timings, use `POST /v1/audio/speech`.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="request"></param>
        /// <param name="destination">The buffer writer the response body is written to without materializing a byte array.</param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <returns>The number of bytes written to <paramref name="destination"/>.</returns>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<long> StreamSpeechWriteToAsync(

            global::Speechify.GetStreamRequest request,
            global::System.Buffers.IBufferWriter<byte> destination,
            global::Speechify.StreamSpeechAccept? accept = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stream Speech<br/>
        /// Speech as it is made, for playing right away. The reply is raw audio, piece by<br/>
        /// piece. Choose the format with `output_format`, or with the `Accept` header. To get<br/>
        /// one JSON reply with word timings, use `POST /v1/audio/speech`.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<byte[]>> StreamSpeechAsResponseAsync(

            global::Speechify.GetStreamRequest request,
            global::Speechify.StreamSpeechAccept? accept = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Stream Speech<br/>
        /// Speech as it is made, for playing right away. The reply is raw audio, piece by<br/>
        /// piece. Choose the format with `output_format`, or with the `Accept` header. To get<br/>
        /// one JSON reply with word timings, use `POST /v1/audio/speech`.
        /// </summary>
        /// <param name="accept"></param>
        /// <param name="input">
        /// The text to speak, or SSML. Up to 20,000 spoken characters, which are the ones<br/>
        /// we bill, and up to 32,000 with the SSML tags.<br/>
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
        /// The format, sample rate and bitrate, such as `mp3_24000_128`. It wins over the<br/>
        /// `Accept` header. For `wav_*`, use `POST /v1/audio/speech`.<br/>
        /// Example: pcm_16000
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
        global::System.Threading.Tasks.Task<byte[]> StreamSpeechAsync(
            string input,
            string voiceId,
            global::Speechify.StreamSpeechAccept? accept = default,
            string? language = default,
            global::Speechify.GetStreamRequestModel? model = default,
            global::Speechify.GetStreamOptionsRequest? options = default,
            global::Speechify.AudioStreamOutputFormat? outputFormat = default,
            global::System.Collections.Generic.IList<global::Speechify.Pronunciation>? pronunciations = default,
            string? safetyIdentifier = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}