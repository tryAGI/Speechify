#nullable enable

namespace Speechify
{
    public partial interface IWorkspacesClient
    {
        /// <summary>
        /// Get Workspace Usage Report<br/>
        /// What your usage cost, by model, project or API key. Use it to bill your own<br/>
        /// customers, or to see what changed. Your invoice also has fees, discounts, credits<br/>
        /// and taxes, so it will not match exactly.<br/>
        /// - **Period:** this calendar month (UTC) so far, unless you set `starting_at` and<br/>
        ///   `ending_at`. It can start up to 100 days back.<br/>
        /// - **Total:** for this month, `total_cost_usd` equals `monthly_spend` in the balance.<br/>
        ///   For another period it is the sum of the groups.<br/>
        /// - **Groups:** one for each `value` and `product`, so a model can appear once for<br/>
        ///   `tts` and once for `calls`. Rounded to 6 decimal places, they add up to the total.<br/>
        /// - **Prices:** usage from before a plan change is priced at the old plan.<br/>
        /// - **Freshness:** up to a minute old. `as_of` says when.<br/>
        /// Groups are sorted by `value`, with `null` last. While `has_more` is true, send<br/>
        /// `next_cursor` as `cursor`. All pages show the same moment. A cursor works for at<br/>
        /// least 15 minutes after `as_of`, and is refused with `400` later or with a different<br/>
        /// period.<br/>
        /// New questions are limited to 12 a minute for each workspace, one for every plan in<br/>
        /// the period. Asking the same again within a minute does not count. On a `429`, wait<br/>
        /// as long as `Retry-After` says.<br/>
        /// It needs a key with `billing:read`, or one without limits. A key of a project gets<br/>
        /// `403`, and so does a key whose owner may not see usage.
        /// </summary>
        /// <param name="groupBy"></param>
        /// <param name="startingAt">
        /// Example: 2026-11-01T00:00:00Z
        /// </param>
        /// <param name="endingAt">
        /// Example: 2026-11-27T12:00:00Z
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.WorkspaceUsageReport> GetWorkspaceUsageReportAsync(
            global::Speechify.GetWorkspaceUsageReportGroupBy groupBy,
            global::System.DateTime? startingAt = default,
            global::System.DateTime? endingAt = default,
            string? cursor = default,
            int? limit = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
        /// <summary>
        /// Get Workspace Usage Report<br/>
        /// What your usage cost, by model, project or API key. Use it to bill your own<br/>
        /// customers, or to see what changed. Your invoice also has fees, discounts, credits<br/>
        /// and taxes, so it will not match exactly.<br/>
        /// - **Period:** this calendar month (UTC) so far, unless you set `starting_at` and<br/>
        ///   `ending_at`. It can start up to 100 days back.<br/>
        /// - **Total:** for this month, `total_cost_usd` equals `monthly_spend` in the balance.<br/>
        ///   For another period it is the sum of the groups.<br/>
        /// - **Groups:** one for each `value` and `product`, so a model can appear once for<br/>
        ///   `tts` and once for `calls`. Rounded to 6 decimal places, they add up to the total.<br/>
        /// - **Prices:** usage from before a plan change is priced at the old plan.<br/>
        /// - **Freshness:** up to a minute old. `as_of` says when.<br/>
        /// Groups are sorted by `value`, with `null` last. While `has_more` is true, send<br/>
        /// `next_cursor` as `cursor`. All pages show the same moment. A cursor works for at<br/>
        /// least 15 minutes after `as_of`, and is refused with `400` later or with a different<br/>
        /// period.<br/>
        /// New questions are limited to 12 a minute for each workspace, one for every plan in<br/>
        /// the period. Asking the same again within a minute does not count. On a `429`, wait<br/>
        /// as long as `Retry-After` says.<br/>
        /// It needs a key with `billing:read`, or one without limits. A key of a project gets<br/>
        /// `403`, and so does a key whose owner may not see usage.
        /// </summary>
        /// <param name="groupBy"></param>
        /// <param name="startingAt">
        /// Example: 2026-11-01T00:00:00Z
        /// </param>
        /// <param name="endingAt">
        /// Example: 2026-11-27T12:00:00Z
        /// </param>
        /// <param name="cursor"></param>
        /// <param name="limit">
        /// Default Value: 50
        /// </param>
        /// <param name="requestOptions">Per-request overrides such as headers, query parameters, timeout, retries, and response buffering.</param>
        /// <param name="cancellationToken">The token to cancel the operation with</param>
        /// <exception cref="global::Speechify.ApiException"></exception>
        global::System.Threading.Tasks.Task<global::Speechify.AutoSDKHttpResponse<global::Speechify.WorkspaceUsageReport>> GetWorkspaceUsageReportAsResponseAsync(
            global::Speechify.GetWorkspaceUsageReportGroupBy groupBy,
            global::System.DateTime? startingAt = default,
            global::System.DateTime? endingAt = default,
            string? cursor = default,
            int? limit = default,
            global::Speechify.AutoSDKRequestOptions? requestOptions = default,
            global::System.Threading.CancellationToken cancellationToken = default);
    }
}