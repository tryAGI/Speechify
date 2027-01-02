#nullable enable

namespace Speechify
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Update Project<br/>
        /// Change a project's name, monthly spend limit or capacity limits. Its id stays the<br/>
        /// same, so nothing in it moves. A name can be used once in a workspace, whatever its<br/>
        /// capitals. The limits need `billing.manage`, and a capacity limit cannot be higher<br/>
        /// than the workspace's own.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.Project> UpdateProjectAsync(
            string projectId,

            global::Speechify.UpdateProjectRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Project<br/>
        /// Change a project's name, monthly spend limit or capacity limits. Its id stays the<br/>
        /// same, so nothing in it moves. A name can be used once in a workspace, whatever its<br/>
        /// capitals. The limits need `billing.manage`, and a capacity limit cannot be higher<br/>
        /// than the workspace's own.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.Project>> UpdateProjectAsResponseAsync(
            string projectId,

            global::Speechify.UpdateProjectRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Update Project<br/>
        /// Change a project's name, monthly spend limit or capacity limits. Its id stays the<br/>
        /// same, so nothing in it moves. A name can be used once in a workspace, whatever its<br/>
        /// capitals. The limits need `billing.manage`, and a capacity limit cannot be higher<br/>
        /// than the workspace's own.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="maxRequestsPerMinute">
        /// How many requests a minute this project can make, starting with the next one.<br/>
        /// `null` removes the limit. It must be a whole number above zero and no higher<br/>
        /// than the workspace's own, otherwise you get `400 validation_failed`. You need<br/>
        /// `billing.manage`.
        /// </param>
        /// <param name="name">
        /// A name that no other project in the workspace has, whatever its capitals.<br/>
        /// Example: Staging
        /// </param>
        /// <param name="monthlyBudget">
        /// The project's spend limit for a calendar month (UTC), in US dollars and whole<br/>
        /// cents. `0` removes it. Once `monthly_spend` reaches it, new work returns `402<br/>
        /// project_spend_limit_exceeded` until the next month or a higher limit. You need<br/>
        /// `billing.manage` (owner or admin).
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.Project> UpdateProjectAsync(
            string projectId,
            int? maxRequestsPerMinute = default,
            string? name = default,
            double? monthlyBudget = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}