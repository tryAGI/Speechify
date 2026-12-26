
#nullable enable

#pragma warning disable CS0618 // Type or member is obsolete

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public sealed partial class JsonSerializerContextTypes
    {
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? StringStringDictionary { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, object>? StringObjectDictionary { get; set; }

        /// <summary>
        /// Runtime object lists used by dynamic JSON payloads such as tool arguments.
        /// </summary>
        public global::System.Collections.Generic.List<object>? ObjectList { get; set; }

        /// <summary>
        /// String arrays used by dynamic JSON option values.
        /// </summary>
        public string[]? StringArray { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Text.Json.JsonElement? JsonElement { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetSpeechRequest? Type0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetSpeechRequestAudioFormat? Type1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public string? Type2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetSpeechRequestModel? Type3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetSpeechOptionsRequest? Type4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.AudioOutputFormat? Type5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Speechify.Pronunciation>? Type6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public bool? Type7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.Pronunciation? Type8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.PronunciationIpa? Type9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.PronunciationAlias? Type10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetSpeechResponse? Type11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public byte[]? Type12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetSpeechResponseAudioFormat? Type13 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public long? Type14 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.SpeechMarks? Type15 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Speechify.NestedChunk>? Type16 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.NestedChunk? Type17 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public double? Type18 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.Error? Type19 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ErrorDetail? Type20 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ErrorCode? Type21 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, string>? Type22 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public object? Type23 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetStreamRequest? Type24 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetStreamRequestModel? Type25 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetStreamOptionsRequest? Type26 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.AudioStreamOutputFormat? Type27 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.SpeechStreamEvent? Type28 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.SpeechChunkEvent? Type29 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.SpeechDoneEvent? Type30 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.SpeechErrorEvent? Type31 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.SpeechStreamEventDiscriminator? Type32 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.SpeechStreamEventDiscriminatorType? Type33 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public int? Type34 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ModelsResponse? Type35 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Speechify.Model>? Type36 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.Model? Type37 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.DateTime? Type38 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<string>? Type39 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WatermarkDetectionResponse? Type40 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WatermarkVerificationResponse? Type41 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.CreateClientSecretRequest? Type42 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Speechify.ClientSecretScope>? Type43 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ClientSecretScope? Type44 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ClientSecret? Type45 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListVoicesResponse? Type46 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.PaginationMeta? Type47 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListVoicesResponseVariant2? Type48 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Speechify.GetVoice>? Type49 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetVoice? Type50 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetVoiceGender? Type51 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Speechify.GetVoicesModel>? Type52 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetVoicesModel? Type53 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetVoiceType? Type54 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Speechify.GetVoiceLanguage>? Type55 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetVoiceLanguage? Type56 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetVoicesModelName? Type57 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.CreateConsentChallengeRequest? Type58 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ConsentChallenge? Type59 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListProjectsResponse? Type60 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListProjectsResponseVariant2? Type61 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Speechify.Project>? Type62 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.Project? Type63 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ProjectMonthlyBudgetStatus? Type64 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.CreateProjectRequest? Type65 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.UpdateProjectRequest? Type66 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.DeleteProjectRequest? Type67 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.DeleteProjectRequestMode? Type68 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ProjectRestore? Type69 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ProjectStillRevokedCounts? Type70 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ProjectAuditResponse? Type71 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ProjectAuditResponseVariant2? Type72 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Speechify.ProjectAuditEvent>? Type73 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ProjectAuditEvent? Type74 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ProjectAuditEventType? Type75 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ProjectMembersResponse? Type76 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ProjectMembersResponseVariant2? Type77 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Speechify.ProjectMember>? Type78 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ProjectMember? Type79 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GrantProjectMemberRequest? Type80 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListWebhookEndpointsResponse? Type81 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListWebhookEndpointsResponseVariant2? Type82 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Speechify.WebhookEndpoint>? Type83 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WebhookEndpoint? Type84 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.CreateWebhookEndpointRequest? Type85 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.UpdateWebhookEndpointRequest? Type86 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListWebhookEndpointDeliveriesResponse? Type87 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2? Type88 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Speechify.WebhookEndpointDelivery>? Type89 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WebhookEndpointDelivery? Type90 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WebhookDeliveryStatus? Type91 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.EntitlementsResponse? Type92 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.Dictionary<string, global::Speechify.BillingEntitlements>? Type93 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.BillingEntitlements? Type94 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WorkspaceBalance? Type95 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.AutoRechargeStatusResponse? Type96 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WorkspaceBalanceMonthlyBudgetStatus? Type97 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WorkspaceUsageReport? Type98 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WorkspaceUsageReportVariant2? Type99 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WorkspaceUsageReportVariant2GroupBy? Type100 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.IList<global::Speechify.WorkspaceUsageGroup>? Type101 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WorkspaceUsageGroup? Type102 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WorkspaceUsageGroupProduct? Type103 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.WorkspaceUsageGroupUnit? Type104 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.DetectWatermarkRequest? Type105 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.VerifyWatermarkRequest? Type106 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.CreateVoiceRequest? Type107 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.CreateVoiceRequestGender? Type108 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.StreamSpeechAccept? Type109 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.StreamSpeechWithTimestampsAccept? Type110 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListVoicesType? Type111 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.ListVoicesGender? Type112 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.GetWorkspaceUsageReportGroupBy? Type113 { get; set; }

        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Speechify.Pronunciation>? ListType0 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Speechify.NestedChunk>? ListType1 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Speechify.Model>? ListType2 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<string>? ListType3 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Speechify.ClientSecretScope>? ListType4 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Speechify.GetVoice>? ListType5 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Speechify.GetVoicesModel>? ListType6 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Speechify.GetVoiceLanguage>? ListType7 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Speechify.Project>? ListType8 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Speechify.ProjectAuditEvent>? ListType9 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Speechify.ProjectMember>? ListType10 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Speechify.WebhookEndpoint>? ListType11 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Speechify.WebhookEndpointDelivery>? ListType12 { get; set; }
        /// <summary>
        ///
        /// </summary>
        public global::System.Collections.Generic.List<global::Speechify.WorkspaceUsageGroup>? ListType13 { get; set; }
    }
}