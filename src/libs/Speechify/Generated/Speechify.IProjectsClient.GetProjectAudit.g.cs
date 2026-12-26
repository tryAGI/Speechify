#nullable enable

namespace Speechify
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Project Audit Trail<br/>
        /// Who changed access to this project, or archived, purged or restored it, over the<br/>
        /// last 90 days, newest first. For the next page, send `next_cursor` as `cursor`.<br/>
        /// Each entry has the person whose access changed, who changed it, and the role that<br/>
        /// person had then. A change by our support team also has the email of that Speechify<br/>
        /// admin.<br/>
        /// You need `members.manage_project_scope` (owner or admin). Returns 404 for a project<br/>
        /// that is not in your workspace.
        /// </summary>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.ProjectAuditResponse> GetProjectAuditAsync(
            string projectId,
            string? cursor = default,
            int? limit = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Project Audit Trail<br/>
        /// Who changed access to this project, or archived, purged or restored it, over the<br/>
        /// last 90 days, newest first. For the next page, send `next_cursor` as `cursor`.<br/>
        /// Each entry has the person whose access changed, who changed it, and the role that<br/>
        /// person had then. A change by our support team also has the email of that Speechify<br/>
        /// admin.<br/>
        /// You need `members.manage_project_scope` (owner or admin). Returns 404 for a project<br/>
        /// that is not in your workspace.
        /// </summary>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="projectId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.ProjectAuditResponse>> GetProjectAuditAsResponseAsync(
            string projectId,
            string? cursor = default,
            int? limit = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}