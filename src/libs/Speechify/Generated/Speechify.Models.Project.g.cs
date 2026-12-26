
#nullable enable

namespace Speechify
{
    /// <summary>
    /// A project groups things in your workspace, such as one of your own customers. It<br/>
    /// shows what that customer costs (`monthly_spend`) and can limit it (`monthly_budget`<br/>
    /// and capacity limits such as `max_requests_per_minute`). Members and keys can be<br/>
    /// limited to a project.<br/>
    /// Anything without a `project_id` is in the Default project. Your invoice stays one<br/>
    /// for the whole workspace. An archived project runs and bills nothing new. A workspace<br/>
    /// can have only so many projects: one too many returns `409 project_limit_reached`.<br/>
    /// Example: {"id":"proj_01arz3ndektsv4rrffq69g5fav","name":"Production","monthly_budget":500,"monthly_spend":128.4412,"monthly_budget_status":"ok","monthly_budget_remaining":371.5588,"archived_at":null,"max_requests_per_minute":600,"resource_count":12,"created_at":"2026-08-18T18:03:11Z","updated_at":"2026-08-18T18:03:11Z"}
    /// </summary>
    public sealed partial class Project
    {
        /// <summary>
        /// When the project was archived, or `null`. An archived project starts and bills<br/>
        /// nothing new, and answers `409 project_archived`. Treat a missing field like<br/>
        /// `null`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("archived_at")]
        public global::System.DateTime? ArchivedAt { get; set; }

        /// <summary>
        /// When the project was purged. You have 30 days from then to bring it back with<br/>
        /// `POST /v1/projects/{project_id}/restore`. It is there only with<br/>
        /// `include_purged=true`.<br/>
        /// Example: 2026-08-01T09:14:22Z
        /// </summary>
        /// <example>2026-08-01T09:14:22Z</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("purged_at")]
        public global::System.DateTime? PurgedAt { get; set; }

        /// <summary>
        /// How many requests a minute this project's keys can make, over all endpoints. One<br/>
        /// more returns `429 rate_limited`, while other projects go on. The workspace's own<br/>
        /// limit still counts first. Absent when there is no limit. The console, and keys<br/>
        /// without a project, do not count.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_requests_per_minute")]
        public int? MaxRequestsPerMinute { get; set; }

        /// <summary>
        /// The project's spend limit for a calendar month (UTC), in US dollars. When<br/>
        /// `monthly_spend` reaches it, new work returns `402 project_spend_limit_exceeded`<br/>
        /// until the next month. Absent when there is no limit.<br/>
        /// Work counts for the project whose key or resource did it. The Default project<br/>
        /// cannot have a limit: the workspace's `monthly_budget` covers it.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("monthly_budget")]
        public double? MonthlyBudget { get; set; }

        /// <summary>
        /// What the project has cost this month (UTC), in US dollars. Absent when our<br/>
        /// billing system did not answer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("monthly_spend")]
        public double? MonthlySpend { get; set; }

        /// <summary>
        /// How much of `monthly_budget` is spent: `ok` below 80%, `warning` from 80%, and<br/>
        /// `reached` when new work is refused with `402 project_spend_limit_exceeded`. The<br/>
        /// `project.spend_budget.*` webhooks fire at the same points. Absent without a<br/>
        /// budget.<br/>
        /// Example: warning
        /// </summary>
        /// <example>warning</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("monthly_budget_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.ProjectMonthlyBudgetStatusJsonConverter))]
        public global::Speechify.ProjectMonthlyBudgetStatus? MonthlyBudgetStatus { get; set; }

        /// <summary>
        /// `monthly_budget` minus `monthly_spend`, in US dollars. It can go below zero,<br/>
        /// since we count spending a couple of minutes late. Absent without a budget.<br/>
        /// Example: 2.5F
        /// </summary>
        /// <example>2.5F</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("monthly_budget_remaining")]
        public double? MonthlyBudgetRemaining { get; set; }

        /// <summary>
        /// The id of the project.<br/>
        /// Example: proj_01arz3ndektsv4rrffq69g5fav
        /// </summary>
        /// <example>proj_01arz3ndektsv4rrffq69g5fav</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("id")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Id { get; set; }

        /// <summary>
        /// The name of the project.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("name")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required string Name { get; set; }

        /// <summary>
        /// How many things are in this project. At `0`, `DELETE /v1/projects/{project_id}`<br/>
        /// works without a `mode`. Records of past work do not count.<br/>
        /// Example: 0
        /// </summary>
        /// <example>0</example>
        [global::System.Text.Json.Serialization.JsonPropertyName("resource_count")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int ResourceCount { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("created_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime CreatedAt { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("updated_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime UpdatedAt { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="Project" /> class.
        /// </summary>
        /// <param name="id">
        /// The id of the project.<br/>
        /// Example: proj_01arz3ndektsv4rrffq69g5fav
        /// </param>
        /// <param name="name">
        /// The name of the project.
        /// </param>
        /// <param name="resourceCount">
        /// How many things are in this project. At `0`, `DELETE /v1/projects/{project_id}`<br/>
        /// works without a `mode`. Records of past work do not count.<br/>
        /// Example: 0
        /// </param>
        /// <param name="createdAt"></param>
        /// <param name="updatedAt"></param>
        /// <param name="archivedAt">
        /// When the project was archived, or `null`. An archived project starts and bills<br/>
        /// nothing new, and answers `409 project_archived`. Treat a missing field like<br/>
        /// `null`.
        /// </param>
        /// <param name="purgedAt">
        /// When the project was purged. You have 30 days from then to bring it back with<br/>
        /// `POST /v1/projects/{project_id}/restore`. It is there only with<br/>
        /// `include_purged=true`.<br/>
        /// Example: 2026-08-01T09:14:22Z
        /// </param>
        /// <param name="maxRequestsPerMinute">
        /// How many requests a minute this project's keys can make, over all endpoints. One<br/>
        /// more returns `429 rate_limited`, while other projects go on. The workspace's own<br/>
        /// limit still counts first. Absent when there is no limit. The console, and keys<br/>
        /// without a project, do not count.
        /// </param>
        /// <param name="monthlyBudget">
        /// The project's spend limit for a calendar month (UTC), in US dollars. When<br/>
        /// `monthly_spend` reaches it, new work returns `402 project_spend_limit_exceeded`<br/>
        /// until the next month. Absent when there is no limit.<br/>
        /// Work counts for the project whose key or resource did it. The Default project<br/>
        /// cannot have a limit: the workspace's `monthly_budget` covers it.
        /// </param>
        /// <param name="monthlySpend">
        /// What the project has cost this month (UTC), in US dollars. Absent when our<br/>
        /// billing system did not answer.
        /// </param>
        /// <param name="monthlyBudgetStatus">
        /// How much of `monthly_budget` is spent: `ok` below 80%, `warning` from 80%, and<br/>
        /// `reached` when new work is refused with `402 project_spend_limit_exceeded`. The<br/>
        /// `project.spend_budget.*` webhooks fire at the same points. Absent without a<br/>
        /// budget.<br/>
        /// Example: warning
        /// </param>
        /// <param name="monthlyBudgetRemaining">
        /// `monthly_budget` minus `monthly_spend`, in US dollars. It can go below zero,<br/>
        /// since we count spending a couple of minutes late. Absent without a budget.<br/>
        /// Example: 2.5F
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public Project(
            string id,
            string name,
            int resourceCount,
            global::System.DateTime createdAt,
            global::System.DateTime updatedAt,
            global::System.DateTime? archivedAt,
            global::System.DateTime? purgedAt,
            int? maxRequestsPerMinute,
            double? monthlyBudget,
            double? monthlySpend,
            global::Speechify.ProjectMonthlyBudgetStatus? monthlyBudgetStatus,
            double? monthlyBudgetRemaining)
        {
            this.ArchivedAt = archivedAt;
            this.PurgedAt = purgedAt;
            this.MaxRequestsPerMinute = maxRequestsPerMinute;
            this.MonthlyBudget = monthlyBudget;
            this.MonthlySpend = monthlySpend;
            this.MonthlyBudgetStatus = monthlyBudgetStatus;
            this.MonthlyBudgetRemaining = monthlyBudgetRemaining;
            this.Id = id ?? throw new global::System.ArgumentNullException(nameof(id));
            this.Name = name ?? throw new global::System.ArgumentNullException(nameof(name));
            this.ResourceCount = resourceCount;
            this.CreatedAt = createdAt;
            this.UpdatedAt = updatedAt;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="Project" /> class.
        /// </summary>
        public Project()
        {
        }

    }
}