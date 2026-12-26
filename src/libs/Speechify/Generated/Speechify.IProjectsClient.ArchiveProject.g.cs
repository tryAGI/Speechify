#nullable enable

namespace Speechify
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Archive Project<br/>
        /// Stop all new work and spending in a project. New requests get `409<br/>
        /// project_archived`, and work already running finishes. You can still read everything<br/>
        /// in it and change its settings. Archiving twice changes nothing. Undo it with<br/>
        /// unarchive.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task ArchiveProjectAsync(
            string projectId,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Archive Project<br/>
        /// Stop all new work and spending in a project. New requests get `409<br/>
        /// project_archived`, and work already running finishes. You can still read everything<br/>
        /// in it and change its settings. Archiving twice changes nothing. Undo it with<br/>
        /// unarchive.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse> ArchiveProjectAsResponseAsync(
            string projectId,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}