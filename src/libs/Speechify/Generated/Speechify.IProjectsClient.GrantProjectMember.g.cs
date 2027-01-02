#nullable enable

namespace Speechify
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Grant Project Access<br/>
        /// Give a member access to this project. From their first grant on, they see only the<br/>
        /// projects they were granted.<br/>
        /// You need `members.manage_project_scope` (owner or admin). An owner or billing admin<br/>
        /// cannot be limited this way. Granting twice changes nothing.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task GrantProjectMemberAsync(
            string projectId,

            global::Speechify.GrantProjectMemberRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Grant Project Access<br/>
        /// Give a member access to this project. From their first grant on, they see only the<br/>
        /// projects they were granted.<br/>
        /// You need `members.manage_project_scope` (owner or admin). An owner or billing admin<br/>
        /// cannot be limited this way. Granting twice changes nothing.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse> GrantProjectMemberAsResponseAsync(
            string projectId,

            global::Speechify.GrantProjectMemberRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Grant Project Access<br/>
        /// Give a member access to this project. From their first grant on, they see only the<br/>
        /// projects they were granted.<br/>
        /// You need `members.manage_project_scope` (owner or admin). An owner or billing admin<br/>
        /// cannot be limited this way. Granting twice changes nothing.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="userId">
        /// The id of the member.<br/>
        /// Example: user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task GrantProjectMemberAsync(
            string projectId,
            string userId,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}