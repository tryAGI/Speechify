#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Speechify
{
    /// <summary>
    /// Payload for GET /v1/webhooks/endpoints/{webhook_endpoint_id}/deliveries.
    /// </summary>
    public readonly partial struct ListWebhookEndpointDeliveriesResponse : global::System.IEquatable<ListWebhookEndpointDeliveriesResponse>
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
        public global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2? ListWebhookEndpointDeliveriesResponseVariant2 { get; init; }
#else
        public global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2? ListWebhookEndpointDeliveriesResponseVariant2 { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(ListWebhookEndpointDeliveriesResponseVariant2))]
#endif
        public bool IsListWebhookEndpointDeliveriesResponseVariant2 => ListWebhookEndpointDeliveriesResponseVariant2 != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickListWebhookEndpointDeliveriesResponseVariant2(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2? value)
        {
            value = ListWebhookEndpointDeliveriesResponseVariant2;
            return IsListWebhookEndpointDeliveriesResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2 PickListWebhookEndpointDeliveriesResponseVariant2() => ListWebhookEndpointDeliveriesResponseVariant2 is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'ListWebhookEndpointDeliveriesResponseVariant2' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator ListWebhookEndpointDeliveriesResponse(global::Speechify.PaginationMeta value) => new ListWebhookEndpointDeliveriesResponse((global::Speechify.PaginationMeta?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.PaginationMeta?(ListWebhookEndpointDeliveriesResponse @this) => @this.PaginationMeta;

        /// <summary>
        ///
        /// </summary>
        public ListWebhookEndpointDeliveriesResponse(global::Speechify.PaginationMeta? value)
        {
            PaginationMeta = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ListWebhookEndpointDeliveriesResponse FromPaginationMeta(global::Speechify.PaginationMeta? value) => new ListWebhookEndpointDeliveriesResponse(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator ListWebhookEndpointDeliveriesResponse(global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2 value) => new ListWebhookEndpointDeliveriesResponse((global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2?(ListWebhookEndpointDeliveriesResponse @this) => @this.ListWebhookEndpointDeliveriesResponseVariant2;

        /// <summary>
        ///
        /// </summary>
        public ListWebhookEndpointDeliveriesResponse(global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2? value)
        {
            ListWebhookEndpointDeliveriesResponseVariant2 = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static ListWebhookEndpointDeliveriesResponse FromListWebhookEndpointDeliveriesResponseVariant2(global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2? value) => new ListWebhookEndpointDeliveriesResponse(value);

        /// <summary>
        ///
        /// </summary>
        public ListWebhookEndpointDeliveriesResponse(
            global::Speechify.PaginationMeta? paginationMeta,
            global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2? listWebhookEndpointDeliveriesResponseVariant2
            )
        {
            PaginationMeta = paginationMeta;
            ListWebhookEndpointDeliveriesResponseVariant2 = listWebhookEndpointDeliveriesResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            ListWebhookEndpointDeliveriesResponseVariant2 as object ??
            PaginationMeta as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            PaginationMeta?.ToString() ??
            ListWebhookEndpointDeliveriesResponseVariant2?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsPaginationMeta && IsListWebhookEndpointDeliveriesResponseVariant2;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Speechify.PaginationMeta, TResult>? paginationMeta = null,
            global::System.Func<global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2, TResult>? listWebhookEndpointDeliveriesResponseVariant2 = null,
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
            else if (ListWebhookEndpointDeliveriesResponseVariant2 is { } __value1 && listWebhookEndpointDeliveriesResponseVariant2 != null)
            {
                return listWebhookEndpointDeliveriesResponseVariant2(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,

            global::System.Action<global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2>? listWebhookEndpointDeliveriesResponseVariant2 = null,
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
            else if (ListWebhookEndpointDeliveriesResponseVariant2 is { } __value1)
            {
                listWebhookEndpointDeliveriesResponseVariant2?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Speechify.PaginationMeta>? paginationMeta = null,
            global::System.Action<global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2>? listWebhookEndpointDeliveriesResponseVariant2 = null,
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
            else if (ListWebhookEndpointDeliveriesResponseVariant2 is { } __value1)
            {
                listWebhookEndpointDeliveriesResponseVariant2?.Invoke(__value1);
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
                ListWebhookEndpointDeliveriesResponseVariant2,
                typeof(global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2),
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
        public bool Equals(ListWebhookEndpointDeliveriesResponse other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Speechify.PaginationMeta?>.Default.Equals(PaginationMeta, other.PaginationMeta) &&
                global::System.Collections.Generic.EqualityComparer<global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2?>.Default.Equals(ListWebhookEndpointDeliveriesResponseVariant2, other.ListWebhookEndpointDeliveriesResponseVariant2)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(ListWebhookEndpointDeliveriesResponse obj1, ListWebhookEndpointDeliveriesResponse obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<ListWebhookEndpointDeliveriesResponse>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(ListWebhookEndpointDeliveriesResponse obj1, ListWebhookEndpointDeliveriesResponse obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is ListWebhookEndpointDeliveriesResponse o && Equals(o);
        }
    }
}
