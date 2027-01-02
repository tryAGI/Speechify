
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public enum StreamSpeechWithTimestampsAccept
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
        ///
        /// </summary>
        AudioPcm,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class StreamSpeechWithTimestampsAcceptExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this StreamSpeechWithTimestampsAccept value)
        {
            return value switch
            {
                StreamSpeechWithTimestampsAccept.AudioAac => "audio/aac",
                StreamSpeechWithTimestampsAccept.AudioMpeg => "audio/mpeg",
                StreamSpeechWithTimestampsAccept.AudioOgg => "audio/ogg",
                StreamSpeechWithTimestampsAccept.AudioPcm => "audio/pcm",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static StreamSpeechWithTimestampsAccept? ToEnum(string value)
        {
            return value switch
            {
                "audio/aac" => StreamSpeechWithTimestampsAccept.AudioAac,
                "audio/mpeg" => StreamSpeechWithTimestampsAccept.AudioMpeg,
                "audio/ogg" => StreamSpeechWithTimestampsAccept.AudioOgg,
                "audio/pcm" => StreamSpeechWithTimestampsAccept.AudioPcm,
                _ => null,
            };
        }
    }
}