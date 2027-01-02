#nullable enable

namespace Speechify
{
    public partial interface IModelsClient
    {
        /// <summary>
        /// List Models<br/>
        /// The speech models your workspace can use, with the languages, endpoints and voices<br/>
        /// each one takes. Send a model's `id` as `model`. The one marked `default` is used<br/>
        /// when you send none. The list comes in one piece, without pages. `dialogue_models`<br/>
        /// are only for `POST /v1/audio/dialogue`.
        /// </summary>
        /// <param name="speechifyVersion">
        /// Example: 2026-06-25
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.ModelsResponse> ListModelsAsync(
            global::System.DateTime? speechifyVersion = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Models<br/>
        /// The speech models your workspace can use, with the languages, endpoints and voices<br/>
        /// each one takes. Send a model's `id` as `model`. The one marked `default` is used<br/>
        /// when you send none. The list comes in one piece, without pages. `dialogue_models`<br/>
        /// are only for `POST /v1/audio/dialogue`.
        /// </summary>
        /// <param name="speechifyVersion">
        /// Example: 2026-06-25
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.ModelsResponse>> ListModelsAsResponseAsync(
            global::System.DateTime? speechifyVersion = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}