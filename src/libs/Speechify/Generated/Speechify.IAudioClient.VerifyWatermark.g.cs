#nullable enable

namespace Speechify
{
    public partial interface IAudioClient
    {
        /// <summary>
        /// Verify Watermark<br/>
        /// Check whether an audio clip was made with Speechify. It needs no account and no API<br/>
        /// key, and it is the same tool as [speechify.ai/detect](https://speechify.ai/detect).<br/>
        /// California's AI Transparency Act (BPC 22757.2) asks us to offer it. We store nothing<br/>
        /// about the clip and nothing about you.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// Calls are limited per address, and all callers share one limit. On a `429`, wait as<br/>
        /// long as `Retry-After` says. For a confidence score and your own limit, use `POST<br/>
        /// /v1/audio/watermark/detect` with an API key.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WatermarkVerificationResponse> VerifyWatermarkAsync(

            global::Speechify.VerifyWatermarkRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Verify Watermark<br/>
        /// Check whether an audio clip was made with Speechify. It needs no account and no API<br/>
        /// key, and it is the same tool as [speechify.ai/detect](https://speechify.ai/detect).<br/>
        /// California's AI Transparency Act (BPC 22757.2) asks us to offer it. We store nothing<br/>
        /// about the clip and nothing about you.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// Calls are limited per address, and all callers share one limit. On a `429`, wait as<br/>
        /// long as `Retry-After` says. For a confidence score and your own limit, use `POST<br/>
        /// /v1/audio/watermark/detect` with an API key.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.WatermarkVerificationResponse>> VerifyWatermarkAsResponseAsync(

            global::Speechify.VerifyWatermarkRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Verify Watermark<br/>
        /// Check whether an audio clip was made with Speechify. It needs no account and no API<br/>
        /// key, and it is the same tool as [speechify.ai/detect](https://speechify.ai/detect).<br/>
        /// California's AI Transparency Act (BPC 22757.2) asks us to offer it. We store nothing<br/>
        /// about the clip and nothing about you.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// Calls are limited per address, and all callers share one limit. On a `429`, wait as<br/>
        /// long as `Retry-After` says. For a confidence score and your own limit, use `POST<br/>
        /// /v1/audio/watermark/detect` with an API key.
        /// </summary>
        /// <param name="audio">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its answer is not<br/>
        /// worth acting on.
        /// </param>
        /// <param name="audioname">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its answer is not<br/>
        /// worth acting on.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WatermarkVerificationResponse> VerifyWatermarkAsync(
            byte[] audio,
            string audioname,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Verify Watermark<br/>
        /// Check whether an audio clip was made with Speechify. It needs no account and no API<br/>
        /// key, and it is the same tool as [speechify.ai/detect](https://speechify.ai/detect).<br/>
        /// California's AI Transparency Act (BPC 22757.2) asks us to offer it. We store nothing<br/>
        /// about the clip and nothing about you.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// Calls are limited per address, and all callers share one limit. On a `429`, wait as<br/>
        /// long as `Retry-After` says. For a confidence score and your own limit, use `POST<br/>
        /// /v1/audio/watermark/detect` with an API key.
        /// </summary>
        /// <param name="audio">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its answer is not<br/>
        /// worth acting on.
        /// </param>
        /// <param name="audioname">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its answer is not<br/>
        /// worth acting on.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WatermarkVerificationResponse> VerifyWatermarkAsync(
            global::System.IO.Stream audio,
            string audioname,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Verify Watermark<br/>
        /// Check whether an audio clip was made with Speechify. It needs no account and no API<br/>
        /// key, and it is the same tool as [speechify.ai/detect](https://speechify.ai/detect).<br/>
        /// California's AI Transparency Act (BPC 22757.2) asks us to offer it. We store nothing<br/>
        /// about the clip and nothing about you.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// Calls are limited per address, and all callers share one limit. On a `429`, wait as<br/>
        /// long as `Retry-After` says. For a confidence score and your own limit, use `POST<br/>
        /// /v1/audio/watermark/detect` with an API key.
        /// </summary>
        /// <param name="audio">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its answer is not<br/>
        /// worth acting on.
        /// </param>
        /// <param name="audioname">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its answer is not<br/>
        /// worth acting on.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.WatermarkVerificationResponse>> VerifyWatermarkAsResponseAsync(
            global::System.IO.Stream audio,
            string audioname,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Verify Watermark<br/>
        /// Check whether an audio clip was made with Speechify. It needs no account and no API<br/>
        /// key, and it is the same tool as [speechify.ai/detect](https://speechify.ai/detect).<br/>
        /// California's AI Transparency Act (BPC 22757.2) asks us to offer it. We store nothing<br/>
        /// about the clip and nothing about you.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// Calls are limited per address, and all callers share one limit. On a `429`, wait as<br/>
        /// long as `Retry-After` says. For a confidence score and your own limit, use `POST<br/>
        /// /v1/audio/watermark/detect` with an API key.
        /// </summary>
        /// <param name="audio">
        /// The memory to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its answer is not<br/>
        /// worth acting on.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WatermarkVerificationResponse> VerifyWatermarkAsync(
            global::System.ReadOnlyMemory<byte> audio,
            string audioname,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Verify Watermark<br/>
        /// Check whether an audio clip was made with Speechify. It needs no account and no API<br/>
        /// key, and it is the same tool as [speechify.ai/detect](https://speechify.ai/detect).<br/>
        /// California's AI Transparency Act (BPC 22757.2) asks us to offer it. We store nothing<br/>
        /// about the clip and nothing about you.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// Calls are limited per address, and all callers share one limit. On a `429`, wait as<br/>
        /// long as `Retry-After` says. For a confidence score and your own limit, use `POST<br/>
        /// /v1/audio/watermark/detect` with an API key.
        /// </summary>
        /// <param name="audio">
        /// The sequence to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its answer is not<br/>
        /// worth acting on.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WatermarkVerificationResponse> VerifyWatermarkAsync(
            global::System.Buffers.ReadOnlySequence<byte> audio,
            string audioname,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}