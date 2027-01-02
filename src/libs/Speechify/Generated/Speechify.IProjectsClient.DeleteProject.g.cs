#nullable enable

namespace Speechify
{
    public partial interface IProjectsClient
    {
        /// <summary>
        /// Delete Project<br/>
        /// Delete a project. What happens to the things in it depends on `mode`.<br/>
        /// | `mode` | What it does |<br/>
        /// | --- | --- |<br/>
        /// | none | Deletes an empty project. Otherwise `409 project_not_empty`, with what is inside in `resource_count` and `contents` of `error.details` |<br/>
        /// | `detach` | Deletes only the project. Everything in it moves to the Default project |<br/>
        /// | `purge` | Deletes an archived project with everything in it. Send its exact name as `confirm`. You have 30 days to undo it |<br/>
        /// **Detach** is refused with `409 project_has_scoped_credentials` while a key, service<br/>
        /// account, vault credential, webhook endpoint, member grant or invite belongs to the<br/>
        /// project, since it would then reach further than before. A delete with no `mode` gets<br/>
        /// the same answer once the project holds nothing else.<br/>
        /// **Purge** needs an archived project, otherwise `409 project_not_archived`. It also<br/>
        /// revokes the project's keys and service accounts, deletes its webhook endpoints and<br/>
        /// vault credentials, and ends its member grants and invites. Files are<br/>
        /// kept and move to the Default project. It is refused with `409` while<br/>
        /// something must be released first, or while this project is the only<br/>
        /// one a member or an invite has.<br/>
        /// After a purge the project is gone from every list and its name is free. `POST<br/>
        /// /v1/projects/{project_id}/restore` brings it back within 30 days, but not the keys<br/>
        /// and grants.<br/>
        /// A `409` lists what is in the way in `error.details.blockers`, at most 50, and their<br/>
        /// number in `blocker_count`. `error.details.credentials` repeats the list for older<br/>
        /// clients.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task DeleteProjectAsync(
            string projectId,

            global::Speechify.DeleteProjectRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Project<br/>
        /// Delete a project. What happens to the things in it depends on `mode`.<br/>
        /// | `mode` | What it does |<br/>
        /// | --- | --- |<br/>
        /// | none | Deletes an empty project. Otherwise `409 project_not_empty`, with what is inside in `resource_count` and `contents` of `error.details` |<br/>
        /// | `detach` | Deletes only the project. Everything in it moves to the Default project |<br/>
        /// | `purge` | Deletes an archived project with everything in it. Send its exact name as `confirm`. You have 30 days to undo it |<br/>
        /// **Detach** is refused with `409 project_has_scoped_credentials` while a key, service<br/>
        /// account, vault credential, webhook endpoint, member grant or invite belongs to the<br/>
        /// project, since it would then reach further than before. A delete with no `mode` gets<br/>
        /// the same answer once the project holds nothing else.<br/>
        /// **Purge** needs an archived project, otherwise `409 project_not_archived`. It also<br/>
        /// revokes the project's keys and service accounts, deletes its webhook endpoints and<br/>
        /// vault credentials, and ends its member grants and invites. Files are<br/>
        /// kept and move to the Default project. It is refused with `409` while<br/>
        /// something must be released first, or while this project is the only<br/>
        /// one a member or an invite has.<br/>
        /// After a purge the project is gone from every list and its name is free. `POST<br/>
        /// /v1/projects/{project_id}/restore` brings it back within 30 days, but not the keys<br/>
        /// and grants.<br/>
        /// A `409` lists what is in the way in `error.details.blockers`, at most 50, and their<br/>
        /// number in `blocker_count`. `error.details.credentials` repeats the list for older<br/>
        /// clients.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="request"></param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse> DeleteProjectAsResponseAsync(
            string projectId,

            global::Speechify.DeleteProjectRequest request,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Delete Project<br/>
        /// Delete a project. What happens to the things in it depends on `mode`.<br/>
        /// | `mode` | What it does |<br/>
        /// | --- | --- |<br/>
        /// | none | Deletes an empty project. Otherwise `409 project_not_empty`, with what is inside in `resource_count` and `contents` of `error.details` |<br/>
        /// | `detach` | Deletes only the project. Everything in it moves to the Default project |<br/>
        /// | `purge` | Deletes an archived project with everything in it. Send its exact name as `confirm`. You have 30 days to undo it |<br/>
        /// **Detach** is refused with `409 project_has_scoped_credentials` while a key, service<br/>
        /// account, vault credential, webhook endpoint, member grant or invite belongs to the<br/>
        /// project, since it would then reach further than before. A delete with no `mode` gets<br/>
        /// the same answer once the project holds nothing else.<br/>
        /// **Purge** needs an archived project, otherwise `409 project_not_archived`. It also<br/>
        /// revokes the project's keys and service accounts, deletes its webhook endpoints and<br/>
        /// vault credentials, and ends its member grants and invites. Files are<br/>
        /// kept and move to the Default project. It is refused with `409` while<br/>
        /// something must be released first, or while this project is the only<br/>
        /// one a member or an invite has.<br/>
        /// After a purge the project is gone from every list and its name is free. `POST<br/>
        /// /v1/projects/{project_id}/restore` brings it back within 30 days, but not the keys<br/>
        /// and grants.<br/>
        /// A `409` lists what is in the way in `error.details.blockers`, at most 50, and their<br/>
        /// number in `blocker_count`. `error.details.credentials` repeats the list for older<br/>
        /// clients.
        /// </summary>
        /// <param name="projectId"></param>
        /// <param name="mode">
        /// `detach` removes the grouping row only and moves every resource<br/>
        /// to the Default project; `purge` removes the project with its<br/>
        /// contents. Omitted, the delete removes only an empty project.
        /// </param>
        /// <param name="confirm">
        /// Required for `purge`: the project's name, exactly as returned by<br/>
        /// GET. A mismatch answers 400 `validation_failed` naming this field.
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::System.InvalidOperationException"></exception>
        global::System.Threading.Tasks.Task DeleteProjectAsync(
            string projectId,
            global::Speechify.DeleteProjectRequestMode? mode = default,
            string? confirm = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}