
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class WorkspaceUsageReportVariant2
    {
        /// <summary>
        /// Start of the period.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("starting_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime StartingAt { get; set; }

        /// <summary>
        /// End of the period, not included. When the period runs until now, it is the<br/>
        /// moment we read the usage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("ending_at")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime EndingAt { get; set; }

        /// <summary>
        /// What you grouped by.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("group_by")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.WorkspaceUsageReportVariant2GroupByJsonConverter))]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.WorkspaceUsageReportVariant2GroupBy GroupBy { get; set; }

        /// <summary>
        /// What the usage of this period cost, in US dollars, with up to 6 decimal<br/>
        /// places. For this month so far it equals `monthly_spend` in the balance. It is<br/>
        /// below zero only when your plan's credits are larger than the usage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("total_cost_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double TotalCostUsd { get; set; }

        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("groups")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Speechify.WorkspaceUsageGroup> Groups { get; set; }

        /// <summary>
        /// When we read the usage.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("as_of")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.DateTime AsOf { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkspaceUsageReportVariant2" /> class.
        /// </summary>
        /// <param name="startingAt">
        /// Start of the period.
        /// </param>
        /// <param name="endingAt">
        /// End of the period, not included. When the period runs until now, it is the<br/>
        /// moment we read the usage.
        /// </param>
        /// <param name="groupBy">
        /// What you grouped by.
        /// </param>
        /// <param name="totalCostUsd">
        /// What the usage of this period cost, in US dollars, with up to 6 decimal<br/>
        /// places. For this month so far it equals `monthly_spend` in the balance. It is<br/>
        /// below zero only when your plan's credits are larger than the usage.
        /// </param>
        /// <param name="groups"></param>
        /// <param name="asOf">
        /// When we read the usage.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WorkspaceUsageReportVariant2(
            global::System.DateTime startingAt,
            global::System.DateTime endingAt,
            global::Speechify.WorkspaceUsageReportVariant2GroupBy groupBy,
            double totalCostUsd,
            global::System.Collections.Generic.IList<global::Speechify.WorkspaceUsageGroup> groups,
            global::System.DateTime asOf)
        {
            this.StartingAt = startingAt;
            this.EndingAt = endingAt;
            this.GroupBy = groupBy;
            this.TotalCostUsd = totalCostUsd;
            this.Groups = groups ?? throw new global::System.ArgumentNullException(nameof(groups));
            this.AsOf = asOf;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkspaceUsageReportVariant2" /> class.
        /// </summary>
        public WorkspaceUsageReportVariant2()
        {
        }

    }
}