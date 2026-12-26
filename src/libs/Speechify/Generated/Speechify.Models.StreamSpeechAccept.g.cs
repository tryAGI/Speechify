
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public enum StreamSpeechAccept
    {
        /// <summary>
        ///
        /// </summary>
        AudioAac,
        /// <summary>
        ///
        /// </summary>
        AudioMpeg,
        /// <summary>
        ///
        /// </summary>
        AudioOgg,
        /// <summary>
        /// raw
        /// </summary>
        AudioPcm,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class StreamSpeechAcceptExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this StreamSpeechAccept value)
        {
            return value switch
            {
                StreamSpeechAccept.AudioAac => "audio/aac",
                StreamSpeechAccept.AudioMpeg => "audio/mpeg",
                StreamSpeechAccept.AudioOgg => "audio/ogg",
                StreamSpeechAccept.AudioPcm => "audio/pcm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static StreamSpeechAccept? ToEnum(string value)
        {
            return value switch
            {
                "audio/aac" => StreamSpeechAccept.AudioAac,
                "audio/mpeg" => StreamSpeechAccept.AudioMpeg,
                "audio/ogg" => StreamSpeechAccept.AudioOgg,
                "audio/pcm" => StreamSpeechAccept.AudioPcm,
                _ => null,
            };
        }
    }
}