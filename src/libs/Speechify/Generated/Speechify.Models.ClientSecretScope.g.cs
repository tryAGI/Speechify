
#nullable enable

namespace Speechify
{
    /// <summary>
    /// A capability a client secret can carry. `audio:dictation` opens a dictation.
    /// </summary>
    public enum ClientSecretScope
    {
        /// <summary>
        /// dictation` opens a dictation.
        /// </summary>
        Audio_dictation,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ClientSecretScopeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ClientSecretScope value)
        {
            return value switch
            {
                ClientSecretScope.Audio_dictation => "audio:dictation",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ClientSecretScope? ToEnum(string value)
        {
            return value switch
            {
                "audio:dictation" => ClientSecretScope.Audio_dictation,
                _ => null,
            };
        }
    }
}