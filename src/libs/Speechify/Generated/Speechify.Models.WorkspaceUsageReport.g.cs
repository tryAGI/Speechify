#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Speechify
{
    /// <summary>
    /// A window's usage grouped by one property, with each group's metered<br/>
    /// quantity and cost. The groups' costs add up to `total_cost_usd`<br/>
    /// across all pages, to the micro-dollar.<br/>
    /// Example: {"starting_at":"2026-11-01T00:00:00Z","ending_at":"2026-11-27T12:00:00Z","group_by":"model","total_cost_usd":128.4412,"groups":[{"value":"gpt-5-mini","product":"llm","quantity":3.7912,"unit":"usd","cost_usd":3.7912},{"value":"simba-3.2","product":"tts","quantity":2000000,"unit":"characters","cost_usd":20},{"value":"simba-3.5","product":"calls","quantity":120.5,"unit":"minutes","cost_usd":12.05},{"value":"simba-3.5","product":"tts","quantity":9260000,"unit":"characters","cost_usd":92.6}],"has_more":false,"next_cursor":null,"as_of":"2026-11-27T12:00:05Z"}
    /// </summary>
    public readonly partial struct WorkspaceUsageReport : global::System.IEquatable<WorkspaceUsageReport>
    {
        /// <summary>
        /// Whether there is another page, and how to get it.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Speechify.PaginationMeta? PaginationMeta { get; init; }
#else
        public global::Speechify.PaginationMeta? PaginationMeta { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(PaginationMeta))]
#endif
        public bool IsPaginationMeta => PaginationMeta != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickPaginationMeta(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Speechify.PaginationMeta? value)
        {
            value = PaginationMeta;
            return IsPaginationMeta;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.PaginationMeta PickPaginationMeta() => PaginationMeta is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'PaginationMeta' but the value was {ToString()}.");

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Speechify.WorkspaceUsageReportVariant2? WorkspaceUsageReportVariant2 { get; init; }
#else
        public global::Speechify.WorkspaceUsageReportVariant2? WorkspaceUsageReportVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(WorkspaceUsageReportVariant2))]
#endif
        public bool IsWorkspaceUsageReportVariant2 => WorkspaceUsageReportVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickWorkspaceUsageReportVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Speechify.WorkspaceUsageReportVariant2? value)
        {
            value = WorkspaceUsageReportVariant2;
            return IsWorkspaceUsageReportVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WorkspaceUsageReportVariant2 PickWorkspaceUsageReportVariant2() => WorkspaceUsageReportVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'WorkspaceUsageReportVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator WorkspaceUsageReport(global::Speechify.PaginationMeta value) => new WorkspaceUsageReport((global::Speechify.PaginationMeta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.PaginationMeta?(WorkspaceUsageReport @this) => @this.PaginationMeta;

        /// <summary>
        ///
        /// </summary>
        public WorkspaceUsageReport(global::Speechify.PaginationMeta? value)
        {
            PaginationMeta = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WorkspaceUsageReport FromPaginationMeta(global::Speechify.PaginationMeta? value) => new WorkspaceUsageReport(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator WorkspaceUsageReport(global::Speechify.WorkspaceUsageReportVariant2 value) => new WorkspaceUsageReport((global::Speechify.WorkspaceUsageReportVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.WorkspaceUsageReportVariant2?(WorkspaceUsageReport @this) => @this.WorkspaceUsageReportVariant2;

        /// <summary>
        ///
        /// </summary>
        public WorkspaceUsageReport(global::Speechify.WorkspaceUsageReportVariant2? value)
        {
            WorkspaceUsageReportVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static WorkspaceUsageReport FromWorkspaceUsageReportVariant2(global::Speechify.WorkspaceUsageReportVariant2? value) => new WorkspaceUsageReport(value);

        /// <summary>
        ///
        /// </summary>
        public WorkspaceUsageReport(
            global::Speechify.PaginationMeta? paginationMeta,
            global::Speechify.WorkspaceUsageReportVariant2? workspaceUsageReportVariant2
            )
        {
            PaginationMeta = paginationMeta;
            WorkspaceUsageReportVariant2 = workspaceUsageReportVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            WorkspaceUsageReportVariant2 as object ??
            PaginationMeta as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            PaginationMeta?.ToString() ??
            WorkspaceUsageReportVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPaginationMeta && IsWorkspaceUsageReportVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Speechify.PaginationMeta, TResult>? paginationMeta = null,
            global::System.Func<global::Speechify.WorkspaceUsageReportVariant2, TResult>? workspaceUsageReportVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (PaginationMeta is { } __value0 && paginationMeta != null)
            {
                return paginationMeta(__value0);
            }
            else if (WorkspaceUsageReportVariant2 is { } __value1 && workspaceUsageReportVariant2 != null)
            {
                return workspaceUsageReportVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,

            global::System.Action<global::Speechify.WorkspaceUsageReportVariant2>? workspaceUsageReportVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (PaginationMeta is { } __value0)
            {
                paginationMeta?.Invoke(__value0);
            }
            else if (WorkspaceUsageReportVariant2 is { } __value1)
            {
                workspaceUsageReportVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,
            global::System.Action<global::Speechify.WorkspaceUsageReportVariant2>? workspaceUsageReportVariant2 = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (PaginationMeta is { } __value0)
            {
                paginationMeta?.Invoke(__value0);
            }
            else if (WorkspaceUsageReportVariant2 is { } __value1)
            {
                workspaceUsageReportVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                PaginationMeta,
                typeof(global::Speechify.PaginationMeta),
                WorkspaceUsageReportVariant2,
                typeof(global::Speechify.WorkspaceUsageReportVariant2),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(WorkspaceUsageReport other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Speechify.PaginationMeta?>.Default.Equals(PaginationMeta, other.PaginationMeta) &&
                global::System.Collections.Generic.EqualityComparer<global::Speechify.WorkspaceUsageReportVariant2?>.Default.Equals(WorkspaceUsageReportVariant2, other.WorkspaceUsageReportVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(WorkspaceUsageReport obj1, WorkspaceUsageReport obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<WorkspaceUsageReport>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(WorkspaceUsageReport obj1, WorkspaceUsageReport obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is WorkspaceUsageReport o && Equals(o);
        }
    }
}
