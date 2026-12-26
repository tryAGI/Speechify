#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Speechify
{
    /// <summary>
    /// A page of voices.
    /// </summary>
    public readonly partial struct ListVoicesResponse : global::System.IEquatable<ListVoicesResponse>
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
        public global::Speechify.ListVoicesResponseVariant2? ListVoicesResponseVariant2 { get; init; }
#else
        public global::Speechify.ListVoicesResponseVariant2? ListVoicesResponseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListVoicesResponseVariant2))]
#endif
        public bool IsListVoicesResponseVariant2 => ListVoicesResponseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListVoicesResponseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Speechify.ListVoicesResponseVariant2? value)
        {
            value = ListVoicesResponseVariant2;
            return IsListVoicesResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListVoicesResponseVariant2 PickListVoicesResponseVariant2() => ListVoicesResponseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListVoicesResponseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ListVoicesResponse(global::Speechify.PaginationMeta value) => new ListVoicesResponse((global::Speechify.PaginationMeta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.PaginationMeta?(ListVoicesResponse @this) => @this.PaginationMeta;

        /// <summary>
        ///
        /// </summary>
        public ListVoicesResponse(global::Speechify.PaginationMeta? value)
        {
            PaginationMeta = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ListVoicesResponse FromPaginationMeta(global::Speechify.PaginationMeta? value) => new ListVoicesResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ListVoicesResponse(global::Speechify.ListVoicesResponseVariant2 value) => new ListVoicesResponse((global::Speechify.ListVoicesResponseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.ListVoicesResponseVariant2?(ListVoicesResponse @this) => @this.ListVoicesResponseVariant2;

        /// <summary>
        ///
        /// </summary>
        public ListVoicesResponse(global::Speechify.ListVoicesResponseVariant2? value)
        {
            ListVoicesResponseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ListVoicesResponse FromListVoicesResponseVariant2(global::Speechify.ListVoicesResponseVariant2? value) => new ListVoicesResponse(value);

        /// <summary>
        ///
        /// </summary>
        public ListVoicesResponse(
            global::Speechify.PaginationMeta? paginationMeta,
            global::Speechify.ListVoicesResponseVariant2? listVoicesResponseVariant2
            )
        {
            PaginationMeta = paginationMeta;
            ListVoicesResponseVariant2 = listVoicesResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ListVoicesResponseVariant2 as object ??
            PaginationMeta as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            PaginationMeta?.ToString() ??
            ListVoicesResponseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPaginationMeta && IsListVoicesResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Speechify.PaginationMeta, TResult>? paginationMeta = null,
            global::System.Func<global::Speechify.ListVoicesResponseVariant2, TResult>? listVoicesResponseVariant2 = null,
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
            else if (ListVoicesResponseVariant2 is { } __value1 && listVoicesResponseVariant2 != null)
            {
                return listVoicesResponseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,

            global::System.Action<global::Speechify.ListVoicesResponseVariant2>? listVoicesResponseVariant2 = null,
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
            else if (ListVoicesResponseVariant2 is { } __value1)
            {
                listVoicesResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,
            global::System.Action<global::Speechify.ListVoicesResponseVariant2>? listVoicesResponseVariant2 = null,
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
            else if (ListVoicesResponseVariant2 is { } __value1)
            {
                listVoicesResponseVariant2?.Invoke(__value1);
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
                ListVoicesResponseVariant2,
                typeof(global::Speechify.ListVoicesResponseVariant2),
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
        public bool Equals(ListVoicesResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Speechify.PaginationMeta?>.Default.Equals(PaginationMeta, other.PaginationMeta) &&
                global::System.Collections.Generic.EqualityComparer<global::Speechify.ListVoicesResponseVariant2?>.Default.Equals(ListVoicesResponseVariant2, other.ListVoicesResponseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ListVoicesResponse obj1, ListVoicesResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ListVoicesResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ListVoicesResponse obj1, ListVoicesResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ListVoicesResponse o && Equals(o);
        }
    }
}
