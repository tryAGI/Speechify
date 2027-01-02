#nullable enable

namespace Speechify
{
    public partial interface IVoicesClient
    {
        /// <summary>
        /// List Voices<br/>
        /// The voices you can use: our catalog, and your workspace's own clones. A clone in a<br/>
        /// project is listed only for callers who can reach that project.<br/>
        /// You get 50 voices at a time, or up to 200 with `limit`. While `has_more` is true,<br/>
        /// send `next_cursor` as `cursor` for the next page. A page can be short or even empty<br/>
        /// before the end, so go by `has_more`.<br/>
        /// API versions before `2026-07-16` return the whole list when you send no `limit`.
        /// </summary>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="type"></param>
        /// <param name="locale"></param>
        /// <param name="gender"></param>
        /// <param name="model"></param>
        /// <param name="projectId">
        /// Example: proj_01arz3ndektsv4rrffq69g5fav
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.ListVoicesResponse> ListVoicesAsync(
            string? cursor = default,
            int? limit = default,
            global::Speechify.ListVoicesType? type = default,
            string? locale = default,
            global::Speechify.ListVoicesGender? gender = default,
            string? model = default,
            string? projectId = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Voices<br/>
        /// The voices you can use: our catalog, and your workspace's own clones. A clone in a<br/>
        /// project is listed only for callers who can reach that project.<br/>
        /// You get 50 voices at a time, or up to 200 with `limit`. While `has_more` is true,<br/>
        /// send `next_cursor` as `cursor` for the next page. A page can be short or even empty<br/>
        /// before the end, so go by `has_more`.<br/>
        /// API versions before `2026-07-16` return the whole list when you send no `limit`.
        /// </summary>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="type"></param>
        /// <param name="locale"></param>
        /// <param name="gender"></param>
        /// <param name="model"></param>
        /// <param name="projectId">
        /// Example: proj_01arz3ndektsv4rrffq69g5fav
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.ListVoicesResponse>> ListVoicesAsResponseAsync(
            string? cursor = default,
            int? limit = default,
            global::Speechify.ListVoicesType? type = default,
            string? locale = default,
            global::Speechify.ListVoicesGender? gender = default,
            string? model = default,
            string? projectId = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}