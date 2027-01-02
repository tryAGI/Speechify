#nullable enable

namespace Speechify
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// List Projects<br/>
        /// Your workspace's projects, newest first, 50 at a time or up to 200 with `limit`.<br/>
        /// While `has_more` is true, send `next_cursor` as `cursor`.<br/>
        /// The Default project is not in the list: it holds everything without a `project_id`.<br/>
        /// Archived and purged projects are hidden unless you ask for them.
        /// </summary>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="includeArchived">
        /// Default Value: false
        /// </param>
        /// <param name="includePurged">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.ListProjectsResponse> ListProjectsAsync(
            string? cursor = default,
            int? limit = default,
            bool? includeArchived = default,
            bool? includePurged = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// List Projects<br/>
        /// Your workspace's projects, newest first, 50 at a time or up to 200 with `limit`.<br/>
        /// While `has_more` is true, send `next_cursor` as `cursor`.<br/>
        /// The Default project is not in the list: it holds everything without a `project_id`.<br/>
        /// Archived and purged projects are hidden unless you ask for them.
        /// </summary>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="includeArchived">
        /// Default Value: false
        /// </param>
        /// <param name="includePurged">
        /// Default Value: false
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.ListProjectsResponse>> ListProjectsAsResponseAsync(
            string? cursor = default,
            int? limit = default,
            bool? includeArchived = default,
            bool? includePurged = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}