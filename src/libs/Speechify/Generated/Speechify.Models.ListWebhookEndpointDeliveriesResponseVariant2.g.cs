
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class ListWebhookEndpointDeliveriesResponseVariant2
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("deliveries")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.IList<global::Speechify.WebhookEndpointDelivery> Deliveries { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="ListWebhookEndpointDeliveriesResponseVariant2" /> class.
        /// </summary>
        /// <param name="deliveries"></param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public ListWebhookEndpointDeliveriesResponseVariant2(
            global::System.Collections.Generic.IList<global::Speechify.WebhookEndpointDelivery> deliveries)
        {
            this.Deliveries = deliveries ?? throw new global::System.ArgumentNullException(nameof(deliveries));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="ListWebhookEndpointDeliveriesResponseVariant2" /> class.
        /// </summary>
        public ListWebhookEndpointDeliveriesResponseVariant2()
        {
        }

    }
}