#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Speechify
{
    /// <summary>
    /// Payload for GET /v1/webhooks/endpoints.
    /// </summary>
    public readonly partial struct ListWebhookEndpointsResponse : global::System.IEquatable<ListWebhookEndpointsResponse>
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
        public global::Speechify.ListWebhookEndpointsResponseVariant2? ListWebhookEndpointsResponseVariant2 { get; init; }
#else
        public global::Speechify.ListWebhookEndpointsResponseVariant2? ListWebhookEndpointsResponseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListWebhookEndpointsResponseVariant2))]
#endif
        public bool IsListWebhookEndpointsResponseVariant2 => ListWebhookEndpointsResponseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListWebhookEndpointsResponseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Speechify.ListWebhookEndpointsResponseVariant2? value)
        {
            value = ListWebhookEndpointsResponseVariant2;
            return IsListWebhookEndpointsResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListWebhookEndpointsResponseVariant2 PickListWebhookEndpointsResponseVariant2() => ListWebhookEndpointsResponseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListWebhookEndpointsResponseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ListWebhookEndpointsResponse(global::Speechify.PaginationMeta value) => new ListWebhookEndpointsResponse((global::Speechify.PaginationMeta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.PaginationMeta?(ListWebhookEndpointsResponse @this) => @this.PaginationMeta;

        /// <summary>
        ///
        /// </summary>
        public ListWebhookEndpointsResponse(global::Speechify.PaginationMeta? value)
        {
            PaginationMeta = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ListWebhookEndpointsResponse FromPaginationMeta(global::Speechify.PaginationMeta? value) => new ListWebhookEndpointsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ListWebhookEndpointsResponse(global::Speechify.ListWebhookEndpointsResponseVariant2 value) => new ListWebhookEndpointsResponse((global::Speechify.ListWebhookEndpointsResponseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.ListWebhookEndpointsResponseVariant2?(ListWebhookEndpointsResponse @this) => @this.ListWebhookEndpointsResponseVariant2;

        /// <summary>
        ///
        /// </summary>
        public ListWebhookEndpointsResponse(global::Speechify.ListWebhookEndpointsResponseVariant2? value)
        {
            ListWebhookEndpointsResponseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ListWebhookEndpointsResponse FromListWebhookEndpointsResponseVariant2(global::Speechify.ListWebhookEndpointsResponseVariant2? value) => new ListWebhookEndpointsResponse(value);

        /// <summary>
        ///
        /// </summary>
        public ListWebhookEndpointsResponse(
            global::Speechify.PaginationMeta? paginationMeta,
            global::Speechify.ListWebhookEndpointsResponseVariant2? listWebhookEndpointsResponseVariant2
            )
        {
            PaginationMeta = paginationMeta;
            ListWebhookEndpointsResponseVariant2 = listWebhookEndpointsResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ListWebhookEndpointsResponseVariant2 as object ??
            PaginationMeta as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            PaginationMeta?.ToString() ??
            ListWebhookEndpointsResponseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPaginationMeta && IsListWebhookEndpointsResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Speechify.PaginationMeta, TResult>? paginationMeta = null,
            global::System.Func<global::Speechify.ListWebhookEndpointsResponseVariant2, TResult>? listWebhookEndpointsResponseVariant2 = null,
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
            else if (ListWebhookEndpointsResponseVariant2 is { } __value1 && listWebhookEndpointsResponseVariant2 != null)
            {
                return listWebhookEndpointsResponseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,

            global::System.Action<global::Speechify.ListWebhookEndpointsResponseVariant2>? listWebhookEndpointsResponseVariant2 = null,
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
            else if (ListWebhookEndpointsResponseVariant2 is { } __value1)
            {
                listWebhookEndpointsResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,
            global::System.Action<global::Speechify.ListWebhookEndpointsResponseVariant2>? listWebhookEndpointsResponseVariant2 = null,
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
            else if (ListWebhookEndpointsResponseVariant2 is { } __value1)
            {
                listWebhookEndpointsResponseVariant2?.Invoke(__value1);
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
                ListWebhookEndpointsResponseVariant2,
                typeof(global::Speechify.ListWebhookEndpointsResponseVariant2),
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
        public bool Equals(ListWebhookEndpointsResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Speechify.PaginationMeta?>.Default.Equals(PaginationMeta, other.PaginationMeta) &&
                global::System.Collections.Generic.EqualityComparer<global::Speechify.ListWebhookEndpointsResponseVariant2?>.Default.Equals(ListWebhookEndpointsResponseVariant2, other.ListWebhookEndpointsResponseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ListWebhookEndpointsResponse obj1, ListWebhookEndpointsResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ListWebhookEndpointsResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ListWebhookEndpointsResponse obj1, ListWebhookEndpointsResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ListWebhookEndpointsResponse o && Equals(o);
        }
    }
}
