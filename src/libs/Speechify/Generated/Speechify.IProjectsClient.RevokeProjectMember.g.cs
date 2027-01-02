#nullable enable

namespace Speechify
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Revoke Project Access<br/>
        /// Take away a member's access to this project. You need<br/>
        /// `members.manage_project_scope`.<br/>
        /// Careful: a member who loses their last grant reaches every project again. To limit<br/>
        /// someone, grant them the projects they should keep.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="userId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task RevokeProjectMemberAsync(
            string projectId,
            string userId,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Revoke Project Access<br/>
        /// Take away a member's access to this project. You need<br/>
        /// `members.manage_project_scope`.<br/>
        /// Careful: a member who loses their last grant reaches every project again. To limit<br/>
        /// someone, grant them the projects they should keep.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="userId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse> RevokeProjectMemberAsResponseAsync(
            string projectId,
            string userId,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}