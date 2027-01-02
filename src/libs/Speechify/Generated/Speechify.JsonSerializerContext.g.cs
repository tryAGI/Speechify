
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    #pragma warning disable CS3016 // Converter type array in this attribute is not CLS-compliant.
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
        Converters = new global::System.Type[]
        {
            typeof(global::Speechify.JsonConverters.GetSpeechRequestAudioFormatJsonConverter),

            typeof(global::Speechify.JsonConverters.GetSpeechRequestAudioFormatNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.GetSpeechRequestModelJsonConverter),

            typeof(global::Speechify.JsonConverters.GetSpeechRequestModelNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.AudioOutputFormatJsonConverter),

            typeof(global::Speechify.JsonConverters.AudioOutputFormatNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.GetSpeechResponseAudioFormatJsonConverter),

            typeof(global::Speechify.JsonConverters.GetSpeechResponseAudioFormatNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.ErrorCodeJsonConverter),

            typeof(global::Speechify.JsonConverters.ErrorCodeNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.GetStreamRequestModelJsonConverter),

            typeof(global::Speechify.JsonConverters.GetStreamRequestModelNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.AudioStreamOutputFormatJsonConverter),

            typeof(global::Speechify.JsonConverters.AudioStreamOutputFormatNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.SpeechStreamEventDiscriminatorTypeJsonConverter),

            typeof(global::Speechify.JsonConverters.SpeechStreamEventDiscriminatorTypeNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.ClientSecretScopeJsonConverter),

            typeof(global::Speechify.JsonConverters.ClientSecretScopeNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.GetVoiceGenderJsonConverter),

            typeof(global::Speechify.JsonConverters.GetVoiceGenderNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.GetVoiceTypeJsonConverter),

            typeof(global::Speechify.JsonConverters.GetVoiceTypeNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.GetVoicesModelNameJsonConverter),

            typeof(global::Speechify.JsonConverters.GetVoicesModelNameNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.ProjectMonthlyBudgetStatusJsonConverter),

            typeof(global::Speechify.JsonConverters.ProjectMonthlyBudgetStatusNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.DeleteProjectRequestModeJsonConverter),

            typeof(global::Speechify.JsonConverters.DeleteProjectRequestModeNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.ProjectAuditEventTypeJsonConverter),

            typeof(global::Speechify.JsonConverters.ProjectAuditEventTypeNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.WebhookDeliveryStatusJsonConverter),

            typeof(global::Speechify.JsonConverters.WebhookDeliveryStatusNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.WorkspaceBalanceMonthlyBudgetStatusJsonConverter),

            typeof(global::Speechify.JsonConverters.WorkspaceBalanceMonthlyBudgetStatusNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.WorkspaceUsageReportVariant2GroupByJsonConverter),

            typeof(global::Speechify.JsonConverters.WorkspaceUsageReportVariant2GroupByNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.WorkspaceUsageGroupProductJsonConverter),

            typeof(global::Speechify.JsonConverters.WorkspaceUsageGroupProductNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.WorkspaceUsageGroupUnitJsonConverter),

            typeof(global::Speechify.JsonConverters.WorkspaceUsageGroupUnitNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.CreateVoiceRequestGenderJsonConverter),

            typeof(global::Speechify.JsonConverters.CreateVoiceRequestGenderNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.StreamSpeechAcceptJsonConverter),

            typeof(global::Speechify.JsonConverters.StreamSpeechAcceptNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.StreamSpeechWithTimestampsAcceptJsonConverter),

            typeof(global::Speechify.JsonConverters.StreamSpeechWithTimestampsAcceptNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.ListVoicesTypeJsonConverter),

            typeof(global::Speechify.JsonConverters.ListVoicesTypeNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.ListVoicesGenderJsonConverter),

            typeof(global::Speechify.JsonConverters.ListVoicesGenderNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.GetWorkspaceUsageReportGroupByJsonConverter),

            typeof(global::Speechify.JsonConverters.GetWorkspaceUsageReportGroupByNullableJsonConverter),

            typeof(global::Speechify.JsonConverters.PronunciationJsonConverter),

            typeof(global::Speechify.JsonConverters.SpeechStreamEventJsonConverter),

            typeof(global::Speechify.JsonConverters.ListVoicesResponseJsonConverter),

            typeof(global::Speechify.JsonConverters.ListProjectsResponseJsonConverter),

            typeof(global::Speechify.JsonConverters.ProjectAuditResponseJsonConverter),

            typeof(global::Speechify.JsonConverters.ProjectMembersResponseJsonConverter),

            typeof(global::Speechify.JsonConverters.ListWebhookEndpointsResponseJsonConverter),

            typeof(global::Speechify.JsonConverters.ListWebhookEndpointDeliveriesResponseJsonConverter),

            typeof(global::Speechify.JsonConverters.WorkspaceUsageReportJsonConverter),

            typeof(global::Speechify.JsonConverters.UnixTimestampJsonConverter),
        })]
    #pragma warning restore CS3016
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.JsonSerializerContextTypes))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetSpeechRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetSpeechRequestAudioFormat), TypeInfoPropertyName = "GetSpeechRequestAudioFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetSpeechRequestModel), TypeInfoPropertyName = "GetSpeechRequestModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetSpeechOptionsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.AudioOutputFormat), TypeInfoPropertyName = "AudioOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.Pronunciation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.Pronunciation), TypeInfoPropertyName = "Pronunciation2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.PronunciationIpa))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.PronunciationAlias))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetSpeechResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(byte[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetSpeechResponseAudioFormat), TypeInfoPropertyName = "GetSpeechResponseAudioFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.SpeechMarks))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.NestedChunk>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.NestedChunk))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.Error))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ErrorDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ErrorCode), TypeInfoPropertyName = "ErrorCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetStreamRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetStreamRequestModel), TypeInfoPropertyName = "GetStreamRequestModel2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetStreamOptionsRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.AudioStreamOutputFormat), TypeInfoPropertyName = "AudioStreamOutputFormat2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.SpeechStreamEvent), TypeInfoPropertyName = "SpeechStreamEvent2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.SpeechChunkEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.SpeechDoneEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.SpeechErrorEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.SpeechStreamEventDiscriminator))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.SpeechStreamEventDiscriminatorType), TypeInfoPropertyName = "SpeechStreamEventDiscriminatorType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ModelsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.Model>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.Model))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WatermarkDetectionResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WatermarkVerificationResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.CreateClientSecretRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.ClientSecretScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ClientSecretScope), TypeInfoPropertyName = "ClientSecretScope2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ClientSecret))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ListVoicesResponse), TypeInfoPropertyName = "ListVoicesResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.PaginationMeta))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ListVoicesResponseVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.GetVoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetVoice))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetVoiceGender), TypeInfoPropertyName = "GetVoiceGender2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.GetVoicesModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetVoicesModel))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetVoiceType), TypeInfoPropertyName = "GetVoiceType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.GetVoiceLanguage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetVoiceLanguage))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetVoicesModelName), TypeInfoPropertyName = "GetVoicesModelName2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.CreateConsentChallengeRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ConsentChallenge))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ListProjectsResponse), TypeInfoPropertyName = "ListProjectsResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ListProjectsResponseVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.Project>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.Project))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ProjectMonthlyBudgetStatus), TypeInfoPropertyName = "ProjectMonthlyBudgetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.CreateProjectRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.UpdateProjectRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.DeleteProjectRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.DeleteProjectRequestMode), TypeInfoPropertyName = "DeleteProjectRequestMode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ProjectRestore))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ProjectStillRevokedCounts))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ProjectAuditResponse), TypeInfoPropertyName = "ProjectAuditResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ProjectAuditResponseVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.ProjectAuditEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ProjectAuditEvent))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ProjectAuditEventType), TypeInfoPropertyName = "ProjectAuditEventType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ProjectMembersResponse), TypeInfoPropertyName = "ProjectMembersResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ProjectMembersResponseVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.ProjectMember>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ProjectMember))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GrantProjectMemberRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ListWebhookEndpointsResponse), TypeInfoPropertyName = "ListWebhookEndpointsResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ListWebhookEndpointsResponseVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.WebhookEndpoint>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WebhookEndpoint))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.CreateWebhookEndpointRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.UpdateWebhookEndpointRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ListWebhookEndpointDeliveriesResponse), TypeInfoPropertyName = "ListWebhookEndpointDeliveriesResponse2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ListWebhookEndpointDeliveriesResponseVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.WebhookEndpointDelivery>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WebhookEndpointDelivery))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WebhookDeliveryStatus), TypeInfoPropertyName = "WebhookDeliveryStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.EntitlementsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::Speechify.BillingEntitlements>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.BillingEntitlements))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceBalance))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.AutoRechargeStatusResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceBalanceMonthlyBudgetStatus), TypeInfoPropertyName = "WorkspaceBalanceMonthlyBudgetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageReport), TypeInfoPropertyName = "WorkspaceUsageReport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageReportVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageReportVariant2GroupBy), TypeInfoPropertyName = "WorkspaceUsageReportVariant2GroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.WorkspaceUsageGroup>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageGroup))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageGroupProduct), TypeInfoPropertyName = "WorkspaceUsageGroupProduct2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageGroupUnit), TypeInfoPropertyName = "WorkspaceUsageGroupUnit2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.DetectWatermarkRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.VerifyWatermarkRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.CreateVoiceRequest))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.CreateVoiceRequestGender), TypeInfoPropertyName = "CreateVoiceRequestGender2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.StreamSpeechAccept), TypeInfoPropertyName = "StreamSpeechAccept2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.StreamSpeechWithTimestampsAccept), TypeInfoPropertyName = "StreamSpeechWithTimestampsAccept2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ListVoicesType), TypeInfoPropertyName = "ListVoicesType2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ListVoicesGender), TypeInfoPropertyName = "ListVoicesGender2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetWorkspaceUsageReportGroupBy), TypeInfoPropertyName = "GetWorkspaceUsageReportGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.Pronunciation>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.NestedChunk>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.Model>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.ClientSecretScope>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.GetVoice>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.GetVoicesModel>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.GetVoiceLanguage>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.Project>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.ProjectAuditEvent>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.ProjectMember>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.WebhookEndpoint>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.WebhookEndpointDelivery>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.WorkspaceUsageGroup>))]
    public sealed partial class SourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
}