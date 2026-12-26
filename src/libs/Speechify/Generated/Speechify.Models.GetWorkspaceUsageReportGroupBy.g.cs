
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public enum GetWorkspaceUsageReportGroupBy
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
    public static class GetWorkspaceUsageReportGroupByExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetWorkspaceUsageReportGroupBy value)
        {
            return value switch
            {
                GetWorkspaceUsageReportGroupBy.ApiKeyId => "api_key_id",
                GetWorkspaceUsageReportGroupBy.Model => "model",
                GetWorkspaceUsageReportGroupBy.ProjectId => "project_id",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetWorkspaceUsageReportGroupBy? ToEnum(string value)
        {
            return value switch
            {
                "api_key_id" => GetWorkspaceUsageReportGroupBy.ApiKeyId,
                "model" => GetWorkspaceUsageReportGroupBy.Model,
                "project_id" => GetWorkspaceUsageReportGroupBy.ProjectId,
                _ => null,
            };
        }
    }
}