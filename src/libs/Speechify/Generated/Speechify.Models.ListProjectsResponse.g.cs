#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public readonly partial struct ListProjectsResponse : global::System.IEquatable<ListProjectsResponse>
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
        public global::Speechify.ListProjectsResponseVariant2? ListProjectsResponseVariant2 { get; init; }
#else
        public global::Speechify.ListProjectsResponseVariant2? ListProjectsResponseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListProjectsResponseVariant2))]
#endif
        public bool IsListProjectsResponseVariant2 => ListProjectsResponseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListProjectsResponseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Speechify.ListProjectsResponseVariant2? value)
        {
            value = ListProjectsResponseVariant2;
            return IsListProjectsResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListProjectsResponseVariant2 PickListProjectsResponseVariant2() => ListProjectsResponseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListProjectsResponseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ListProjectsResponse(global::Speechify.PaginationMeta value) => new ListProjectsResponse((global::Speechify.PaginationMeta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.PaginationMeta?(ListProjectsResponse @this) => @this.PaginationMeta;

        /// <summary>
        ///
        /// </summary>
        public ListProjectsResponse(global::Speechify.PaginationMeta? value)
        {
            PaginationMeta = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ListProjectsResponse FromPaginationMeta(global::Speechify.PaginationMeta? value) => new ListProjectsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ListProjectsResponse(global::Speechify.ListProjectsResponseVariant2 value) => new ListProjectsResponse((global::Speechify.ListProjectsResponseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.ListProjectsResponseVariant2?(ListProjectsResponse @this) => @this.ListProjectsResponseVariant2;

        /// <summary>
        ///
        /// </summary>
        public ListProjectsResponse(global::Speechify.ListProjectsResponseVariant2? value)
        {
            ListProjectsResponseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ListProjectsResponse FromListProjectsResponseVariant2(global::Speechify.ListProjectsResponseVariant2? value) => new ListProjectsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public ListProjectsResponse(
            global::Speechify.PaginationMeta? paginationMeta,
            global::Speechify.ListProjectsResponseVariant2? listProjectsResponseVariant2
            )
        {
            PaginationMeta = paginationMeta;
            ListProjectsResponseVariant2 = listProjectsResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ListProjectsResponseVariant2 as object ??
            PaginationMeta as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            PaginationMeta?.ToString() ??
            ListProjectsResponseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPaginationMeta && IsListProjectsResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Speechify.PaginationMeta, TResult>? paginationMeta = null,
            global::System.Func<global::Speechify.ListProjectsResponseVariant2, TResult>? listProjectsResponseVariant2 = null,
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
            else if (ListProjectsResponseVariant2 is { } __value1 && listProjectsResponseVariant2 != null)
            {
                return listProjectsResponseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,

            global::System.Action<global::Speechify.ListProjectsResponseVariant2>? listProjectsResponseVariant2 = null,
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
            else if (ListProjectsResponseVariant2 is { } __value1)
            {
                listProjectsResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,
            global::System.Action<global::Speechify.ListProjectsResponseVariant2>? listProjectsResponseVariant2 = null,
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
            else if (ListProjectsResponseVariant2 is { } __value1)
            {
                listProjectsResponseVariant2?.Invoke(__value1);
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
                ListProjectsResponseVariant2,
                typeof(global::Speechify.ListProjectsResponseVariant2),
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
        public bool Equals(ListProjectsResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Speechify.PaginationMeta?>.Default.Equals(PaginationMeta, other.PaginationMeta) &&
                global::System.Collections.Generic.EqualityComparer<global::Speechify.ListProjectsResponseVariant2?>.Default.Equals(ListProjectsResponseVariant2, other.ListProjectsResponseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ListProjectsResponse obj1, ListProjectsResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ListProjectsResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ListProjectsResponse obj1, ListProjectsResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ListProjectsResponse o && Equals(o);
        }
    }
}
