
#nullable enable

namespace Speechify
{
    /// <summary>
    /// `current` has what your workspace may use, with everything agreed only with you.<br/>
    /// `catalog` has what each plan includes, by its name: `free`, `starter`, `pro`,<br/>
    /// `scale` and `enterprise`.<br/>
    /// Example: {"catalog":{"pro":{"max_members":10,"max_service_accounts":50,"tts_requests_per_second":40,"tts_concurrency":30,"tts_end_user_requests_per_second":0,"tts_end_user_concurrency":0,"can_create_workspaces":true,"topup_allowed":true,"voice_cloning":true,"hosted_apis_access":false,"max_store_documents":0,"max_store_bytes":0,"enterprise_sso":false,"zero_data_retention":false,"voice_cloning_consent_exempt":false,"dictation_access":true,"max_manual_top_up_usd":750,"max_auto_recharge_charge_usd":500}},"current":{"max_members":10,"max_service_accounts":50,"tts_requests_per_second":40,"tts_concurrency":30,"tts_end_user_requests_per_second":0,"tts_end_user_concurrency":0,"can_create_workspaces":true,"topup_allowed":true,"voice_cloning":true,"hosted_apis_access":false,"max_store_documents":0,"max_store_bytes":0,"enterprise_sso":false,"zero_data_retention":false,"voice_cloning_consent_exempt":false,"dictation_access":true,"max_manual_top_up_usd":750,"max_auto_recharge_charge_usd":500}}
    /// </summary>
    public sealed partial class EntitlementsResponse
    {
        /// <summary>
        /// What each plan includes, by its name.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("catalog")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::System.Collections.Generic.Dictionary<string, global::Speechify.BillingEntitlements> Catalog { get; set; }

        /// <summary>
        /// What a plan includes. Numbers are limits, and true or false says whether you have a<br/>
        /// feature.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("current")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required global::Speechify.BillingEntitlements Current { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="EntitlementsResponse" /> class.
        /// </summary>
        /// <param name="catalog">
        /// What each plan includes, by its name.
        /// </param>
        /// <param name="current">
        /// What a plan includes. Numbers are limits, and true or false says whether you have a<br/>
        /// feature.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public EntitlementsResponse(
            global::System.Collections.Generic.Dictionary<string, global::Speechify.BillingEntitlements> catalog,
            global::Speechify.BillingEntitlements current)
        {
            this.Catalog = catalog ?? throw new global::System.ArgumentNullException(nameof(catalog));
            this.Current = current ?? throw new global::System.ArgumentNullException(nameof(current));
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="EntitlementsResponse" /> class.
        /// </summary>
        public EntitlementsResponse()
        {
        }

    }
}