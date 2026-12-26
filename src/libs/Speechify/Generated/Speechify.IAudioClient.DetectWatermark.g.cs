#nullable enable

namespace Speechify
{
    public partial interface IAudioClient
    {
        /// <summary>
        /// Detect Watermark<br/>
        /// Check whether an audio clip carries the watermark that Speechify puts into speech it<br/>
        /// makes. Send the clip as `audio`. We store nothing.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// This endpoint has a much lower rate limit than speech.
        /// </summary>
        /// <param name="speechifyVersion">
        /// Example: 2026-06-25
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WatermarkDetectionResponse> DetectWatermarkAsync(

            global::Speechify.DetectWatermarkRequest request,
            global::System.DateTime? speechifyVersion = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Detect Watermark<br/>
        /// Check whether an audio clip carries the watermark that Speechify puts into speech it<br/>
        /// makes. Send the clip as `audio`. We store nothing.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// This endpoint has a much lower rate limit than speech.
        /// </summary>
        /// <param name="speechifyVersion">
        /// Example: 2026-06-25
        /// </param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.WatermarkDetectionResponse>> DetectWatermarkAsResponseAsync(

            global::Speechify.DetectWatermarkRequest request,
            global::System.DateTime? speechifyVersion = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Detect Watermark<br/>
        /// Check whether an audio clip carries the watermark that Speechify puts into speech it<br/>
        /// makes. Send the clip as `audio`. We store nothing.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// This endpoint has a much lower rate limit than speech.
        /// </summary>
        /// <param name="speechifyVersion">
        /// Example: 2026-06-25
        /// </param>
        /// <param name="audio">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its confidence is<br/>
        /// not worth acting on, and below half a second it always<br/>
        /// reports zero.
        /// </param>
        /// <param name="audioname">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its confidence is<br/>
        /// not worth acting on, and below half a second it always<br/>
        /// reports zero.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WatermarkDetectionResponse> DetectWatermarkAsync(
            byte[] audio,
            string audioname,
            global::System.DateTime? speechifyVersion = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Detect Watermark<br/>
        /// Check whether an audio clip carries the watermark that Speechify puts into speech it<br/>
        /// makes. Send the clip as `audio`. We store nothing.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// This endpoint has a much lower rate limit than speech.
        /// </summary>
        /// <param name="speechifyVersion">
        /// Example: 2026-06-25
        /// </param>
        /// <param name="audio">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its confidence is<br/>
        /// not worth acting on, and below half a second it always<br/>
        /// reports zero.
        /// </param>
        /// <param name="audioname">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its confidence is<br/>
        /// not worth acting on, and below half a second it always<br/>
        /// reports zero.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WatermarkDetectionResponse> DetectWatermarkAsync(
            global::System.IO.Stream audio,
            string audioname,
            global::System.DateTime? speechifyVersion = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Detect Watermark<br/>
        /// Check whether an audio clip carries the watermark that Speechify puts into speech it<br/>
        /// makes. Send the clip as `audio`. We store nothing.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// This endpoint has a much lower rate limit than speech.
        /// </summary>
        /// <param name="speechifyVersion">
        /// Example: 2026-06-25
        /// </param>
        /// <param name="audio">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its confidence is<br/>
        /// not worth acting on, and below half a second it always<br/>
        /// reports zero.
        /// </param>
        /// <param name="audioname">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its confidence is<br/>
        /// not worth acting on, and below half a second it always<br/>
        /// reports zero.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.WatermarkDetectionResponse>> DetectWatermarkAsResponseAsync(
            global::System.IO.Stream audio,
            string audioname,
            global::System.DateTime? speechifyVersion = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);

        /// <summary>
        /// Detect Watermark<br/>
        /// Check whether an audio clip carries the watermark that Speechify puts into speech it<br/>
        /// makes. Send the clip as `audio`. We store nothing.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// This endpoint has a much lower rate limit than speech.
        /// </summary>
        /// <param name="speechifyVersion">
        /// Example: 2026-06-25
        /// </param>
        /// <param name="audio">
        /// The memory to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its confidence is<br/>
        /// not worth acting on, and below half a second it always<br/>
        /// reports zero.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WatermarkDetectionResponse> DetectWatermarkAsync(
            global::System.ReadOnlyMemory<byte> audio,
            string audioname,
            global::System.DateTime? speechifyVersion = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Detect Watermark<br/>
        /// Check whether an audio clip carries the watermark that Speechify puts into speech it<br/>
        /// makes. Send the clip as `audio`. We store nothing.<br/>
        /// `watermarked: true` is good evidence that we made it. `watermarked: false` proves<br/>
        /// nothing: not every model marks its audio, a check needs at least three seconds of<br/>
        /// clear speech, and re-encoding or a speed change weakens the mark.<br/>
        /// This endpoint has a much lower rate limit than speech.
        /// </summary>
        /// <param name="speechifyVersion">
        /// Example: 2026-06-25
        /// </param>
        /// <param name="audio">
        /// The sequence to send as the multipart 'audio' file part without copying it into an array. Keep it valid and unmodified until the call completes, including retries; it is resent as-is on each attempt and never retained.
        /// </param>
        /// <param name="audioname">
        /// The clip to check, at most 25MB. Give the detector at least<br/>
        /// three seconds of clear speech; below that its confidence is<br/>
        /// not worth acting on, and below half a second it always<br/>
        /// reports zero.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WatermarkDetectionResponse> DetectWatermarkAsync(
            global::System.Buffers.ReadOnlySequence<byte> audio,
            string audioname,
            global::System.DateTime? speechifyVersion = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}