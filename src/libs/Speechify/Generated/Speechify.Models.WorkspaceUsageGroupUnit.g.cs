
#nullable enable

namespace Speechify
{
    /// <summary>
    /// The unit `quantity` is in: `characters` for `tts`, `minutes` for<br/>
    /// `calls`, `seconds` of audio billed for `stt`, and `usd` for<br/>
    /// `llm`, because language-model tokens are metered by their<br/>
    /// list-price cost in US dollars rather than counted. `units` for<br/>
    /// `other`.
    /// </summary>
    public enum WorkspaceUsageGroupUnit
    {
        /// <summary>
        /// `characters` for `tts`, `minutes` for
        /// </summary>
        Characters,
        /// <summary>
        /// `characters` for `tts`, `minutes` for
        /// </summary>
        Minutes,
        /// <summary>
        ///
        /// </summary>
        Seconds,
        /// <summary>
        ///
        /// </summary>
        Units,
        /// <summary>
        ///
        /// </summary>
        Usd,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class WorkspaceUsageGroupUnitExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this WorkspaceUsageGroupUnit value)
        {
            return value switch
            {
                WorkspaceUsageGroupUnit.Characters => "characters",
                WorkspaceUsageGroupUnit.Minutes => "minutes",
                WorkspaceUsageGroupUnit.Seconds => "seconds",
                WorkspaceUsageGroupUnit.Units => "units",
                WorkspaceUsageGroupUnit.Usd => "usd",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static WorkspaceUsageGroupUnit? ToEnum(string value)
        {
            return value switch
            {
                "characters" => WorkspaceUsageGroupUnit.Characters,
                "minutes" => WorkspaceUsageGroupUnit.Minutes,
                "seconds" => WorkspaceUsageGroupUnit.Seconds,
                "units" => WorkspaceUsageGroupUnit.Units,
                "usd" => WorkspaceUsageGroupUnit.Usd,
                _ => null,
            };
        }
    }
}