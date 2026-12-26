
#nullable enable

namespace Speechify
{
    /// <summary>
    /// How much of `monthly_budget` is spent: `ok` below 80%, `warning` from 80%, and<br/>
    /// `reached` when new work is refused with `402 project_spend_limit_exceeded`. The<br/>
    /// `project.spend_budget.*` webhooks fire at the same points. Absent without a<br/>
    /// budget.<br/>
    /// Example: warning
    /// </summary>
    public enum ProjectMonthlyBudgetStatus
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
    public static class ProjectMonthlyBudgetStatusExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ProjectMonthlyBudgetStatus value)
        {
            return value switch
            {
                ProjectMonthlyBudgetStatus.Ok => "ok",
                ProjectMonthlyBudgetStatus.Reached => "reached",
                ProjectMonthlyBudgetStatus.Warning => "warning",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ProjectMonthlyBudgetStatus? ToEnum(string value)
        {
            return value switch
            {
                "ok" => ProjectMonthlyBudgetStatus.Ok,
                "reached" => ProjectMonthlyBudgetStatus.Reached,
                "warning" => ProjectMonthlyBudgetStatus.Warning,
                _ => null,
            };
        }
    }
}