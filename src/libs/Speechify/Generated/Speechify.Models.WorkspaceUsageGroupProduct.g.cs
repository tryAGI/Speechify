
#nullable enable

namespace Speechify
{
    /// <summary>
    /// What the usage was: `tts` speech synthesis, `calls` live voice<br/>
    /// calls, `llm` language-model tokens, `stt` speech to text audio<br/>
    /// (Speechify Dictation), or `other` for usage of a product this<br/>
    /// report does not name yet.
    /// </summary>
    public enum WorkspaceUsageGroupProduct
    {
        /// <summary>
        /// `tts` speech synthesis, `calls` live voice
        /// </summary>
        Calls,
        /// <summary>
        ///
        /// </summary>
        Llm,
        /// <summary>
        ///
        /// </summary>
        Other,
        /// <summary>
        ///
        /// </summary>
        Stt,
        /// <summary>
        /// `tts` speech synthesis, `calls` live voice
        /// </summary>
        Tts,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class WorkspaceUsageGroupProductExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this WorkspaceUsageGroupProduct value)
        {
            return value switch
            {
                WorkspaceUsageGroupProduct.Calls => "calls",
                WorkspaceUsageGroupProduct.Llm => "llm",
                WorkspaceUsageGroupProduct.Other => "other",
                WorkspaceUsageGroupProduct.Stt => "stt",
                WorkspaceUsageGroupProduct.Tts => "tts",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static WorkspaceUsageGroupProduct? ToEnum(string value)
        {
            return value switch
            {
                "calls" => WorkspaceUsageGroupProduct.Calls,
                "llm" => WorkspaceUsageGroupProduct.Llm,
                "other" => WorkspaceUsageGroupProduct.Other,
                "stt" => WorkspaceUsageGroupProduct.Stt,
                "tts" => WorkspaceUsageGroupProduct.Tts,
                _ => null,
            };
        }
    }
}