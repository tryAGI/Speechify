#nullable enable

namespace Speechify
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Restore Project<br/>
        /// Undo a purge within 30 days. The project comes back archived, so nothing in it runs<br/>
        /// or bills until you unarchive it.<br/>
        /// **You get back** the project and what the purge removed. Something you deleted<br/>
        /// yourself before that stays deleted.<br/>
        /// **You do not get back** its keys, service accounts, vault credentials, webhook<br/>
        /// endpoints, member grants and invites. Someone ended that access on purpose.<br/>
        /// `still_revoked` counts the credentials and webhook endpoints to create again. It<br/>
        /// does not count member grants and invites, so give those people access again too.<br/>
        /// | `409` | Why |<br/>
        /// | --- | --- |<br/>
        /// | `project_not_purged` | It was never purged |<br/>
        /// | `project_restore_window_expired` | The 30 days are over |<br/>
        /// | `project_name_taken` | Another project has the name now. Rename that one first |
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.ProjectRestore> RestoreProjectAsync(
            string projectId,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Restore Project<br/>
        /// Undo a purge within 30 days. The project comes back archived, so nothing in it runs<br/>
        /// or bills until you unarchive it.<br/>
        /// **You get back** the project and what the purge removed. Something you deleted<br/>
        /// yourself before that stays deleted.<br/>
        /// **You do not get back** its keys, service accounts, vault credentials, webhook<br/>
        /// endpoints, member grants and invites. Someone ended that access on purpose.<br/>
        /// `still_revoked` counts the credentials and webhook endpoints to create again. It<br/>
        /// does not count member grants and invites, so give those people access again too.<br/>
        /// | `409` | Why |<br/>
        /// | --- | --- |<br/>
        /// | `project_not_purged` | It was never purged |<br/>
        /// | `project_restore_window_expired` | The 30 days are over |<br/>
        /// | `project_name_taken` | Another project has the name now. Rename that one first |
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.ProjectRestore>> RestoreProjectAsResponseAsync(
            string projectId,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}