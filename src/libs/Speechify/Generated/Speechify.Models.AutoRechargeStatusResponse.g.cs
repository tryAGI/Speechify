
#nullable enable

namespace Speechify
{
    /// <summary>
    /// The workspace's current auto-recharge rule.
    /// </summary>
    public sealed partial class AutoRechargeStatusResponse
    {
        /// <summary>
        ///
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enabled")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool Enabled { get; set; }

        /// <summary>
        /// Amount charged each firing. Absent when no rule is configured.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("amount_usd")]
        public double? AmountUsd { get; set; }

        /// <summary>
        /// Balance level that triggers a recharge. Absent when no rule is configured.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("threshold_usd")]
        public double? ThresholdUsd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoRechargeStatusResponse" /> class.
        /// </summary>
        /// <param name="enabled"></param>
        /// <param name="amountUsd">
        /// Amount charged each firing. Absent when no rule is configured.
        /// </param>
        /// <param name="thresholdUsd">
        /// Balance level that triggers a recharge. Absent when no rule is configured.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public AutoRechargeStatusResponse(
            bool enabled,
            double? amountUsd,
            double? thresholdUsd)
        {
            this.Enabled = enabled;
            this.AmountUsd = amountUsd;
            this.ThresholdUsd = thresholdUsd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="AutoRechargeStatusResponse" /> class.
        /// </summary>
        public AutoRechargeStatusResponse()
        {
        }

    }
}