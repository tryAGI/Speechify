#nullable enable

namespace Speechify
{
    public partial interface IWorkspacesClient
    {
        /// <summary>
        /// Get Workspace Balance<br/>
        /// Your workspace's money, in US dollars: the credit you can spend (`available_usd`),<br/>
        /// credit held back by an unpaid invoice (`held_usd`), the auto-recharge rule, and this<br/>
        /// month's spend against your budget.<br/>
        /// Use it to show a balance in your own app, or to warn before a `402`. The<br/>
        /// `workspace.spend_budget.*` webhooks tell you when a budget is crossed. For what the<br/>
        /// money went on, see `GET /v1/workspaces/current/usage`.<br/>
        /// It needs a key with `billing:read`, or one without limits. A key of a project gets<br/>
        /// `403`, and so does a key whose owner may not see usage. A workspace without a<br/>
        /// billing account has a balance of zero.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WorkspaceBalance> GetWorkspaceBalanceAsync(
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Workspace Balance<br/>
        /// Your workspace's money, in US dollars: the credit you can spend (`available_usd`),<br/>
        /// credit held back by an unpaid invoice (`held_usd`), the auto-recharge rule, and this<br/>
        /// month's spend against your budget.<br/>
        /// Use it to show a balance in your own app, or to warn before a `402`. The<br/>
        /// `workspace.spend_budget.*` webhooks tell you when a budget is crossed. For what the<br/>
        /// money went on, see `GET /v1/workspaces/current/usage`.<br/>
        /// It needs a key with `billing:read`, or one without limits. A key of a project gets<br/>
        /// `403`, and so does a key whose owner may not see usage. A workspace without a<br/>
        /// billing account has a balance of zero.
        /// </summary>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.WorkspaceBalance>> GetWorkspaceBalanceAsResponseAsync(
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}