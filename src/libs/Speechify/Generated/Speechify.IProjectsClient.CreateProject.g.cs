#nullable enable

namespace Speechify
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Create Project<br/>
        /// Create a project. A name can be used once in a workspace, whatever its capitals. A<br/>
        /// workspace can have 100 projects: one more returns `409 project_limit_reached`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.Project> CreateProjectAsync(

            global::Speechify.CreateProjectRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Project<br/>
        /// Create a project. A name can be used once in a workspace, whatever its capitals. A<br/>
        /// workspace can have 100 projects: one more returns `409 project_limit_reached`.
        /// </summary>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.Project>> CreateProjectAsResponseAsync(

            global::Speechify.CreateProjectRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Create Project<br/>
        /// Create a project. A name can be used once in a workspace, whatever its capitals. A<br/>
        /// workspace can have 100 projects: one more returns `409 project_limit_reached`.
        /// </summary>
        /// <param name="name">
        /// A name that no other project in the workspace has, whatever its capitals.<br/>
        /// Example: Production
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.Project> CreateProjectAsync(
            string name,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}