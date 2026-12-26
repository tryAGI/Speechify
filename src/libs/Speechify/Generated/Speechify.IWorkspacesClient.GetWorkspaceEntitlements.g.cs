#nullable enable

namespace Speechify
{
    public partial interface IWorkspacesClient
    {
        /// <summary>
        /// Get Workspace Entitlements<br/>
        /// What your workspace may use, and what each plan includes. Read it before you call an<br/>
        /// endpoint that could answer `402`. `current` has your own values, such as<br/>
        /// `current.voice_cloning`, and your limits in `current.tts_requests_per_second` and<br/>
        /// `current.tts_concurrency`.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.EntitlementsResponse> GetWorkspaceEntitlementsAsync(
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Workspace Entitlements<br/>
        /// What your workspace may use, and what each plan includes. Read it before you call an<br/>
        /// endpoint that could answer `402`. `current` has your own values, such as<br/>
        /// `current.voice_cloning`, and your limits in `current.tts_requests_per_second` and<br/>
        /// `current.tts_concurrency`.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.EntitlementsResponse>> GetWorkspaceEntitlementsAsResponseAsync(
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}