
#nullable enable

namespace Speechify
{
    /// <summary>
    /// Where the workspace's money stands: the credit new work can spend,<br/>
    /// any credit held back, whether the balance tops itself up, and what<br/>
    /// the workspace has spent this calendar month.<br/>
    /// Example: {"available_usd":88.62,"held_usd":0,"auto_recharge":{"enabled":true,"amount_usd":50,"threshold_usd":10},"monthly_spend":128.4412,"monthly_budget":500,"monthly_budget_status":"ok","monthly_budget_remaining":371.5588,"as_of":"2026-11-27T12:00:05Z"}
    /// </summary>
    public sealed partial class WorkspaceBalance
    {
        /// <summary>
        /// What you can spend now, in US dollars: the credit you bought and the credit in<br/>
        /// your plan, without `held_usd`. At `0`, new work returns `402 payment_required`<br/>
        /// until you top up.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("available_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double AvailableUsd { get; set; }

        /// <summary>
        /// Credit of your plan that you cannot spend while an invoice is overdue, in US<br/>
        /// dollars. Paying it frees the credit.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("held_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required double HeldUsd { get; set; }

        /// <summary>
        /// The rule that tops up the balance when it gets low. Absent when our billing<br/>
        /// system did not answer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("auto_recharge")]
        public global::Speechify.AutoRechargeStatusResponse? AutoRecharge { get; set; }

        /// <summary>
        /// What the workspace has cost this month (UTC), in US dollars: all projects and<br/>
        /// the Default project. Absent when our billing system did not answer.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("monthly_spend")]
        public double? MonthlySpend { get; set; }

        /// <summary>
        /// The workspace's budget for a month, in US dollars. When `monthly_spend` reaches<br/>
        /// it, new work returns `402 spend_budget_exceeded`. Absent when there is none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("monthly_budget")]
        public double? MonthlyBudget { get; set; }

        /// <summary>
        /// How much of `monthly_budget` is spent: `ok` below 80%, `warning` from 80%, and<br/>
        /// `reached` when new work is refused. The `workspace.spend_budget.*` webhooks fire<br/>
        /// at the same points. Absent without a budget.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("monthly_budget_status")]
        [global::System.Text.Json.Serialization.JsonConverter(typeof(global::Speechify.JsonConverters.WorkspaceBalanceMonthlyBudgetStatusJsonConverter))]
        public global::Speechify.WorkspaceBalanceMonthlyBudgetStatus? MonthlyBudgetStatus { get; set; }

        /// <summary>
        /// `monthly_budget` minus `monthly_spend`, in US dollars. It can go below zero when<br/>
        /// work was already running. Absent without a budget.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("monthly_budget_remaining")]
        public double? MonthlyBudgetRemaining { get; set; }

        /// <summary>
        /// When we last read the balance. It can be a few minutes behind.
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
        /// Initializes a new instance of the <see cref="WorkspaceBalance" /> class.
        /// </summary>
        /// <param name="availableUsd">
        /// What you can spend now, in US dollars: the credit you bought and the credit in<br/>
        /// your plan, without `held_usd`. At `0`, new work returns `402 payment_required`<br/>
        /// until you top up.
        /// </param>
        /// <param name="heldUsd">
        /// Credit of your plan that you cannot spend while an invoice is overdue, in US<br/>
        /// dollars. Paying it frees the credit.
        /// </param>
        /// <param name="asOf">
        /// When we last read the balance. It can be a few minutes behind.
        /// </param>
        /// <param name="autoRecharge">
        /// The rule that tops up the balance when it gets low. Absent when our billing<br/>
        /// system did not answer.
        /// </param>
        /// <param name="monthlySpend">
        /// What the workspace has cost this month (UTC), in US dollars: all projects and<br/>
        /// the Default project. Absent when our billing system did not answer.
        /// </param>
        /// <param name="monthlyBudget">
        /// The workspace's budget for a month, in US dollars. When `monthly_spend` reaches<br/>
        /// it, new work returns `402 spend_budget_exceeded`. Absent when there is none.
        /// </param>
        /// <param name="monthlyBudgetStatus">
        /// How much of `monthly_budget` is spent: `ok` below 80%, `warning` from 80%, and<br/>
        /// `reached` when new work is refused. The `workspace.spend_budget.*` webhooks fire<br/>
        /// at the same points. Absent without a budget.
        /// </param>
        /// <param name="monthlyBudgetRemaining">
        /// `monthly_budget` minus `monthly_spend`, in US dollars. It can go below zero when<br/>
        /// work was already running. Absent without a budget.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public WorkspaceBalance(
            double availableUsd,
            double heldUsd,
            global::System.DateTime asOf,
            global::Speechify.AutoRechargeStatusResponse? autoRecharge,
            double? monthlySpend,
            double? monthlyBudget,
            global::Speechify.WorkspaceBalanceMonthlyBudgetStatus? monthlyBudgetStatus,
            double? monthlyBudgetRemaining)
        {
            this.AvailableUsd = availableUsd;
            this.HeldUsd = heldUsd;
            this.AutoRecharge = autoRecharge;
            this.MonthlySpend = monthlySpend;
            this.MonthlyBudget = monthlyBudget;
            this.MonthlyBudgetStatus = monthlyBudgetStatus;
            this.MonthlyBudgetRemaining = monthlyBudgetRemaining;
            this.AsOf = asOf;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="WorkspaceBalance" /> class.
        /// </summary>
        public WorkspaceBalance()
        {
        }

    }
}