#nullable enable

namespace Speechify
{
    public partial interface IVoicesClient
    {
        /// <summary>
        /// Delete Voice<br/>
        /// Delete one of your workspace's clones. A member needs the `content.manage`<br/>
        /// permission (owner, admin or member). A service account's key needs the scope.<br/>
        /// A voice that is also someone's personal voice leaves the workspace, and the person<br/>
        /// keeps it.
        /// </summary>
        /// <param name="voiceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteVoiceAsync(
            string voiceId,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Voice<br/>
        /// Delete one of your workspace's clones. A member needs the `content.manage`<br/>
        /// permission (owner, admin or member). A service account's key needs the scope.<br/>
        /// A voice that is also someone's personal voice leaves the workspace, and the person<br/>
        /// keeps it.
        /// </summary>
        /// <param name="voiceId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse> DeleteVoiceAsResponseAsync(
            string voiceId,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}