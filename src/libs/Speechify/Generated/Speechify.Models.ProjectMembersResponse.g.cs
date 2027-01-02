#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ProjectMembersResponse : global::System.IEquatable<ProjectMembersResponse>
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
        public global::Speechify.ProjectMembersResponseVariant2? ProjectMembersResponseVariant2 { get; init; }
#else
        public global::Speechify.ProjectMembersResponseVariant2? ProjectMembersResponseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ProjectMembersResponseVariant2))]
#endif
        public bool IsProjectMembersResponseVariant2 => ProjectMembersResponseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickProjectMembersResponseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Speechify.ProjectMembersResponseVariant2? value)
        {
            value = ProjectMembersResponseVariant2;
            return IsProjectMembersResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ProjectMembersResponseVariant2 PickProjectMembersResponseVariant2() => ProjectMembersResponseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ProjectMembersResponseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProjectMembersResponse(global::Speechify.PaginationMeta value) => new ProjectMembersResponse((global::Speechify.PaginationMeta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.PaginationMeta?(ProjectMembersResponse @this) => @this.PaginationMeta;

        /// <summary>
        ///
        /// </summary>
        public ProjectMembersResponse(global::Speechify.PaginationMeta? value)
        {
            PaginationMeta = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProjectMembersResponse FromPaginationMeta(global::Speechify.PaginationMeta? value) => new ProjectMembersResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ProjectMembersResponse(global::Speechify.ProjectMembersResponseVariant2 value) => new ProjectMembersResponse((global::Speechify.ProjectMembersResponseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.ProjectMembersResponseVariant2?(ProjectMembersResponse @this) => @this.ProjectMembersResponseVariant2;

        /// <summary>
        ///
        /// </summary>
        public ProjectMembersResponse(global::Speechify.ProjectMembersResponseVariant2? value)
        {
            ProjectMembersResponseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ProjectMembersResponse FromProjectMembersResponseVariant2(global::Speechify.ProjectMembersResponseVariant2? value) => new ProjectMembersResponse(value);

        /// <summary>
        ///
        /// </summary>
        public ProjectMembersResponse(
            global::Speechify.PaginationMeta? paginationMeta,
            global::Speechify.ProjectMembersResponseVariant2? projectMembersResponseVariant2
            )
        {
            PaginationMeta = paginationMeta;
            ProjectMembersResponseVariant2 = projectMembersResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ProjectMembersResponseVariant2 as object ??
            PaginationMeta as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            PaginationMeta?.ToString() ??
            ProjectMembersResponseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPaginationMeta && IsProjectMembersResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Speechify.PaginationMeta, TResult>? paginationMeta = null,
            global::System.Func<global::Speechify.ProjectMembersResponseVariant2, TResult>? projectMembersResponseVariant2 = null,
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
            else if (ProjectMembersResponseVariant2 is { } __value1 && projectMembersResponseVariant2 != null)
            {
                return projectMembersResponseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,

            global::System.Action<global::Speechify.ProjectMembersResponseVariant2>? projectMembersResponseVariant2 = null,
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
            else if (ProjectMembersResponseVariant2 is { } __value1)
            {
                projectMembersResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,
            global::System.Action<global::Speechify.ProjectMembersResponseVariant2>? projectMembersResponseVariant2 = null,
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
            else if (ProjectMembersResponseVariant2 is { } __value1)
            {
                projectMembersResponseVariant2?.Invoke(__value1);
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
                ProjectMembersResponseVariant2,
                typeof(global::Speechify.ProjectMembersResponseVariant2),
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
        public bool Equals(ProjectMembersResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Speechify.PaginationMeta?>.Default.Equals(PaginationMeta, other.PaginationMeta) &&
                global::System.Collections.Generic.EqualityComparer<global::Speechify.ProjectMembersResponseVariant2?>.Default.Equals(ProjectMembersResponseVariant2, other.ProjectMembersResponseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ProjectMembersResponse obj1, ProjectMembersResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ProjectMembersResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ProjectMembersResponse obj1, ProjectMembersResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ProjectMembersResponse o && Equals(o);
        }
    }
}
