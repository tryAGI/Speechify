
#nullable enable

namespace Speechify
{
    /// <summary>
    /// What a plan includes. Numbers are limits, and true or false says whether you have a<br/>
    /// feature.
    /// </summary>
    public sealed partial class BillingEntitlements
    {
        /// <summary>
        /// Members allowed in a single workspace (owner + invitees).
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_members")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxMembers { get; set; }

        /// <summary>
        /// How many service accounts you can have. At `0`, creating one returns `402<br/>
        /// service_accounts_not_in_plan`. Those you have keep working.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_service_accounts")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxServiceAccounts { get; set; }

        /// <summary>
        /// How many speech requests you can send per second.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts_requests_per_second")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int TtsRequestsPerSecond { get; set; }

        /// <summary>
        /// How many speech requests can run at once.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts_concurrency")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int TtsConcurrency { get; set; }

        /// <summary>
        /// How many speech requests per second one of your users (`safety_identifier`) can<br/>
        /// send. `0` means no limit of their own.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts_end_user_requests_per_second")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int TtsEndUserRequestsPerSecond { get; set; }

        /// <summary>
        /// How many speech requests of one of your users (`safety_identifier`) can run at<br/>
        /// once. `0` means no limit of their own.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("tts_end_user_concurrency")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int TtsEndUserConcurrency { get; set; }

        /// <summary>
        /// Whether the workspace may create ADDITIONAL workspaces.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("can_create_workspaces")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool CanCreateWorkspaces { get; set; }

        /// <summary>
        /// Whether prepaid funds may be added beyond the monthly grant.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("topup_allowed")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool TopupAllowed { get; set; }

        /// <summary>
        /// Whether voice cloning is available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_cloning")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool VoiceCloning { get; set; }

        /// <summary>
        /// Always false. Hosted APIs and stores are retired.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("hosted_apis_access")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool HostedApisAccess { get; set; }

        /// <summary>
        /// Always 0. Hosted APIs and stores are retired.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_store_documents")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxStoreDocuments { get; set; }

        /// <summary>
        /// Always 0. Hosted APIs, stores and files are retired.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_store_bytes")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required long MaxStoreBytes { get; set; }

        /// <summary>
        /// Whether enterprise SAML/OIDC SSO is available.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("enterprise_sso")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool EnterpriseSso { get; set; }

        /// <summary>
        /// Whether zero data retention applies to the speech of this caller's project. We<br/>
        /// make it available to your workspace, as your contract says.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("zero_data_retention")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool ZeroDataRetention { get; set; }

        /// <summary>
        /// Whether your workspace can clone a voice without a consent challenge, because<br/>
        /// your contract with us says that you collect the consent yourself. Only we can<br/>
        /// set it. You still need `voice_cloning`.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("voice_cloning_consent_exempt")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool VoiceCloningConsentExempt { get; set; }

        /// <summary>
        /// Whether your workspace can use Speechify Dictation (`GET<br/>
        /// /v1/audio/dictation/ws`). Free, Starter, Pro, Scale and Enterprise include it.<br/>
        /// Older plans do not.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("dictation_access")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required bool DictationAccess { get; set; }

        /// <summary>
        /// The most you can top up at once, in whole US dollars. `0` means your plan has no<br/>
        /// top-ups.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_manual_top_up_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxManualTopUpUsd { get; set; }

        /// <summary>
        /// The most one automatic recharge can be, in whole US dollars. `0` means your plan<br/>
        /// has none.
        /// </summary>
        [global::System.Text.Json.Serialization.JsonPropertyName("max_auto_recharge_charge_usd")]
        [global::System.Text.Json.Serialization.JsonRequired]
        public required int MaxAutoRechargeChargeUsd { get; set; }

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingEntitlements" /> class.
        /// </summary>
        /// <param name="maxMembers">
        /// Members allowed in a single workspace (owner + invitees).
        /// </param>
        /// <param name="maxServiceAccounts">
        /// How many service accounts you can have. At `0`, creating one returns `402<br/>
        /// service_accounts_not_in_plan`. Those you have keep working.
        /// </param>
        /// <param name="ttsRequestsPerSecond">
        /// How many speech requests you can send per second.
        /// </param>
        /// <param name="ttsConcurrency">
        /// How many speech requests can run at once.
        /// </param>
        /// <param name="ttsEndUserRequestsPerSecond">
        /// How many speech requests per second one of your users (`safety_identifier`) can<br/>
        /// send. `0` means no limit of their own.
        /// </param>
        /// <param name="ttsEndUserConcurrency">
        /// How many speech requests of one of your users (`safety_identifier`) can run at<br/>
        /// once. `0` means no limit of their own.
        /// </param>
        /// <param name="canCreateWorkspaces">
        /// Whether the workspace may create ADDITIONAL workspaces.
        /// </param>
        /// <param name="topupAllowed">
        /// Whether prepaid funds may be added beyond the monthly grant.
        /// </param>
        /// <param name="voiceCloning">
        /// Whether voice cloning is available.
        /// </param>
        /// <param name="hostedApisAccess">
        /// Always false. Hosted APIs and stores are retired.
        /// </param>
        /// <param name="maxStoreDocuments">
        /// Always 0. Hosted APIs and stores are retired.
        /// </param>
        /// <param name="maxStoreBytes">
        /// Always 0. Hosted APIs, stores and files are retired.
        /// </param>
        /// <param name="enterpriseSso">
        /// Whether enterprise SAML/OIDC SSO is available.
        /// </param>
        /// <param name="zeroDataRetention">
        /// Whether zero data retention applies to the speech of this caller's project. We<br/>
        /// make it available to your workspace, as your contract says.
        /// </param>
        /// <param name="voiceCloningConsentExempt">
        /// Whether your workspace can clone a voice without a consent challenge, because<br/>
        /// your contract with us says that you collect the consent yourself. Only we can<br/>
        /// set it. You still need `voice_cloning`.
        /// </param>
        /// <param name="dictationAccess">
        /// Whether your workspace can use Speechify Dictation (`GET<br/>
        /// /v1/audio/dictation/ws`). Free, Starter, Pro, Scale and Enterprise include it.<br/>
        /// Older plans do not.
        /// </param>
        /// <param name="maxManualTopUpUsd">
        /// The most you can top up at once, in whole US dollars. `0` means your plan has no<br/>
        /// top-ups.
        /// </param>
        /// <param name="maxAutoRechargeChargeUsd">
        /// The most one automatic recharge can be, in whole US dollars. `0` means your plan<br/>
        /// has none.
        /// </param>
#if NET7_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.SetsRequiredMembers]
#endif
        public BillingEntitlements(
            int maxMembers,
            int maxServiceAccounts,
            int ttsRequestsPerSecond,
            int ttsConcurrency,
            int ttsEndUserRequestsPerSecond,
            int ttsEndUserConcurrency,
            bool canCreateWorkspaces,
            bool topupAllowed,
            bool voiceCloning,
            bool hostedApisAccess,
            int maxStoreDocuments,
            long maxStoreBytes,
            bool enterpriseSso,
            bool zeroDataRetention,
            bool voiceCloningConsentExempt,
            bool dictationAccess,
            int maxManualTopUpUsd,
            int maxAutoRechargeChargeUsd)
        {
            this.MaxMembers = maxMembers;
            this.MaxServiceAccounts = maxServiceAccounts;
            this.TtsRequestsPerSecond = ttsRequestsPerSecond;
            this.TtsConcurrency = ttsConcurrency;
            this.TtsEndUserRequestsPerSecond = ttsEndUserRequestsPerSecond;
            this.TtsEndUserConcurrency = ttsEndUserConcurrency;
            this.CanCreateWorkspaces = canCreateWorkspaces;
            this.TopupAllowed = topupAllowed;
            this.VoiceCloning = voiceCloning;
            this.HostedApisAccess = hostedApisAccess;
            this.MaxStoreDocuments = maxStoreDocuments;
            this.MaxStoreBytes = maxStoreBytes;
            this.EnterpriseSso = enterpriseSso;
            this.ZeroDataRetention = zeroDataRetention;
            this.VoiceCloningConsentExempt = voiceCloningConsentExempt;
            this.DictationAccess = dictationAccess;
            this.MaxManualTopUpUsd = maxManualTopUpUsd;
            this.MaxAutoRechargeChargeUsd = maxAutoRechargeChargeUsd;
        }

        /// <summary>
        /// Initializes a new instance of the <see cref="BillingEntitlements" /> class.
        /// </summary>
        public BillingEntitlements()
        {
        }

    }
}