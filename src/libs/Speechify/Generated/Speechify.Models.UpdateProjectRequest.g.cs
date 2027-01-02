
#nullable enable

namespace Speechify
{
    /// <summary>
    /// Change the name, the monthly spend limit or the capacity limits. Send at least one.<br/>
    /// A field you leave out stays as it is. `null` removes a capacity limit, and `0`<br/>
    /// removes the spend limit.
    /// </summary>
    public sealed partial class UpdateProjectRequest
    {
        /// <summary>
        /// How many requests a minute this project can make, starting with the next one.<br/>
        /// `null` removes the limit. It must be a whole number above zero and no higher<br/>
        /// than the workspace's own, otherwise you get `400 validation_failed`. You need<br/>
        /// `billing.manage`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_requests_per_minute")]
        public int? MaxRequestsPerMinute { get; set; }

        /// <summary>
        /// A name that no other project in the workspace has, whatever its capitals.<br/>
        /// Example: Staging
        /// </summary>
        /// <example>Staging</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        public string? Name { get; set; }

        /// <summary>
        /// The project's spend limit for a calendar month (UTC), in US dollars and whole<br/>
        /// cents. `0` removes it. Once `monthly_spend` reaches it, new work returns `402<br/>
        /// project_spend_limit_exceeded` until the next month or a higher limit. You need<br/>
        /// `billing.manage` (owner or admin).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("monthly_budget")]
        public double? MonthlyBudget { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectRequest" /> class.
        /// </summary>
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
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public UpdateProjectRequest(
            int? maxRequestsPerMinute,
            string? name,
            double? monthlyBudget)
        {
            this.MaxRequestsPerMinute = maxRequestsPerMinute;
            this.Name = name;
            this.MonthlyBudget = monthlyBudget;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="UpdateProjectRequest" /> class.
        /// </summary>
        public UpdateProjectRequest()
        {
        }

    }
}