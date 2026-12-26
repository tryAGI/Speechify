
#nullable enable

namespace Speechify
{
    /// <summary>
    /// How much of `monthly_budget` is spent: `ok` below 80%, `warning` from 80%, and<br/>
    /// `reached` when new work is refused. The `workspace.spend_budget.*` webhooks fire<br/>
    /// at the same points. Absent without a budget.
    /// </summary>
    public enum WorkspaceBalanceMonthlyBudgetStatus
    {
        /// <summary>
        /// `ok` below 80%, `warning` from 80%, and
        /// </summary>
        Ok,
        /// <summary>
        ///
        /// </summary>
        Reached,
        /// <summary>
        /// `ok` below 80%, `warning` from 80%, and
        /// </summary>
        Warning,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class WorkspaceBalanceMonthlyBudgetStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this WorkspaceBalanceMonthlyBudgetStatus value)
        {
            return value switch
            {
                WorkspaceBalanceMonthlyBudgetStatus.Ok => "ok",
                WorkspaceBalanceMonthlyBudgetStatus.Reached => "reached",
                WorkspaceBalanceMonthlyBudgetStatus.Warning => "warning",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static WorkspaceBalanceMonthlyBudgetStatus? ToEnum(string value)
        {
            return value switch
            {
                "ok" => WorkspaceBalanceMonthlyBudgetStatus.Ok,
                "reached" => WorkspaceBalanceMonthlyBudgetStatus.Reached,
                "warning" => WorkspaceBalanceMonthlyBudgetStatus.Warning,
                _ => null,
            };
        }
    }
}