#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Speechify
{
    /// <summary>
    /// One page of a project's audit trail, newest change first.<br/>
    /// Example: {"events":[{"time":"2026-08-24T18:03:11Z","type":"access_granted","subject_user_id":"user_kb3fim3yjnyto3kxli4g4ysdmyzgiuttjrudswlkgbawk","actor_user_id":"user_mzxw6ytboi7hy3tbnvsqorsxg5c7nzqw2zi","actor_email":"admin@example.com","actor_role":"admin","impersonator_email":null,"remaining_grants":2},{"time":"2026-08-21T09:14:02Z","type":"archived","subject_user_id":null,"actor_user_id":"user_mzxw6ytboi7hy3tbnvsqorsxg5c7nzqw2zi","actor_email":"owner@example.com","actor_role":"owner","impersonator_email":"support@speechify.ai","remaining_grants":null}],"next_cursor":"eyJrIjoicHJvamF1ZGl0IiwibyI6Mn0","has_more":true}
    /// </summary>
    public readonly partial struct ProjectAuditResponse : global::System.IEquatable<ProjectAuditResponse>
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
        public global::Speechify.ProjectAuditResponseVariant2? ProjectAuditResponseVariant2 { get; init; }
#else
        public global::Speechify.ProjectAuditResponseVariant2? ProjectAuditResponseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProjectAuditResponseVariant2))]
#endif
        public bool IsProjectAuditResponseVariant2 => ProjectAuditResponseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProjectAuditResponseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Speechify.ProjectAuditResponseVariant2? value)
        {
            value = ProjectAuditResponseVariant2;
            return IsProjectAuditResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ProjectAuditResponseVariant2 PickProjectAuditResponseVariant2() => ProjectAuditResponseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProjectAuditResponseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProjectAuditResponse(global::Speechify.PaginationMeta value) => new ProjectAuditResponse((global::Speechify.PaginationMeta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.PaginationMeta?(ProjectAuditResponse @this) => @this.PaginationMeta;

        /// <summary>
        ///
        /// </summary>
        public ProjectAuditResponse(global::Speechify.PaginationMeta? value)
        {
            PaginationMeta = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProjectAuditResponse FromPaginationMeta(global::Speechify.PaginationMeta? value) => new ProjectAuditResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProjectAuditResponse(global::Speechify.ProjectAuditResponseVariant2 value) => new ProjectAuditResponse((global::Speechify.ProjectAuditResponseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.ProjectAuditResponseVariant2?(ProjectAuditResponse @this) => @this.ProjectAuditResponseVariant2;

        /// <summary>
        ///
        /// </summary>
        public ProjectAuditResponse(global::Speechify.ProjectAuditResponseVariant2? value)
        {
            ProjectAuditResponseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProjectAuditResponse FromProjectAuditResponseVariant2(global::Speechify.ProjectAuditResponseVariant2? value) => new ProjectAuditResponse(value);

        /// <summary>
        ///
        /// </summary>
        public ProjectAuditResponse(
            global::Speechify.PaginationMeta? paginationMeta,
            global::Speechify.ProjectAuditResponseVariant2? projectAuditResponseVariant2
            )
        {
            PaginationMeta = paginationMeta;
            ProjectAuditResponseVariant2 = projectAuditResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ProjectAuditResponseVariant2 as object ??
            PaginationMeta as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            PaginationMeta?.ToString() ??
            ProjectAuditResponseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPaginationMeta && IsProjectAuditResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Speechify.PaginationMeta, TResult>? paginationMeta = null,
            global::System.Func<global::Speechify.ProjectAuditResponseVariant2, TResult>? projectAuditResponseVariant2 = null,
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
            else if (ProjectAuditResponseVariant2 is { } __value1 && projectAuditResponseVariant2 != null)
            {
                return projectAuditResponseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,

            global::System.Action<global::Speechify.ProjectAuditResponseVariant2>? projectAuditResponseVariant2 = null,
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
            else if (ProjectAuditResponseVariant2 is { } __value1)
            {
                projectAuditResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,
            global::System.Action<global::Speechify.ProjectAuditResponseVariant2>? projectAuditResponseVariant2 = null,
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
            else if (ProjectAuditResponseVariant2 is { } __value1)
            {
                projectAuditResponseVariant2?.Invoke(__value1);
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
                ProjectAuditResponseVariant2,
                typeof(global::Speechify.ProjectAuditResponseVariant2),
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
        public bool Equals(ProjectAuditResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Speechify.PaginationMeta?>.Default.Equals(PaginationMeta, other.PaginationMeta) &&
                global::System.Collections.Generic.EqualityComparer<global::Speechify.ProjectAuditResponseVariant2?>.Default.Equals(ProjectAuditResponseVariant2, other.ProjectAuditResponseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ProjectAuditResponse obj1, ProjectAuditResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ProjectAuditResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProjectAuditResponse obj1, ProjectAuditResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProjectAuditResponse o && Equals(o);
        }
    }
}
