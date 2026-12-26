
#nullable enable

namespace Speechify
{
    /// <summary>
    /// What you grouped by.
    /// </summary>
    public enum WorkspaceUsageReportVariant2GroupBy
    {
        /// <summary>
        ///
        /// </summary>
        ApiKeyId,
        /// <summary>
        ///
        /// </summary>
        Model,
        /// <summary>
        ///
        /// </summary>
        ProjectId,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class WorkspaceUsageReportVariant2GroupByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this WorkspaceUsageReportVariant2GroupBy value)
        {
            return value switch
            {
                WorkspaceUsageReportVariant2GroupBy.ApiKeyId => "api_key_id",
                WorkspaceUsageReportVariant2GroupBy.Model => "model",
                WorkspaceUsageReportVariant2GroupBy.ProjectId => "project_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static WorkspaceUsageReportVariant2GroupBy? ToEnum(string value)
        {
            return value switch
            {
                "api_key_id" => WorkspaceUsageReportVariant2GroupBy.ApiKeyId,
                "model" => WorkspaceUsageReportVariant2GroupBy.Model,
                "project_id" => WorkspaceUsageReportVariant2GroupBy.ProjectId,
                _ => null,
            };
        }
    }
}