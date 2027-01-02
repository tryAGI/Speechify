
#nullable enable

namespace Speechify
{
    /// <summary>
    /// Without it you get `simba-3.0`.<br/>
    /// | Model | Languages |<br/>
    /// | --- | --- |<br/>
    /// | `simba-3.5`, recommended | 48, with every voice |<br/>
    /// | `simba-3.2` | English. A voice in another language returns 400 |<br/>
    /// | `simba-3.0` | English, German, Spanish, French, Italian, Brazilian Portuguese |<br/>
    /// `simba-english` and `simba-multilingual` are retired. From API version<br/>
    /// `2026-09-21` they return `400 model_retired`, and before it they are served by<br/>
    /// Simba 3.5. `GET /v1/audio/models` lists what you can use.<br/>
    /// Default Value: simba-3.0
    /// </summary>
    public enum GetSpeechRequestModel
    {
        /// <summary>
        ///
        /// </summary>
        Simba30,
        /// <summary>
        ///
        /// </summary>
        Simba32,
        /// <summary>
        ///
        /// </summary>
        Simba35,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class GetSpeechRequestModelExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this GetSpeechRequestModel value)
        {
            return value switch
            {
                GetSpeechRequestModel.Simba30 => "simba-3.0",
                GetSpeechRequestModel.Simba32 => "simba-3.2",
                GetSpeechRequestModel.Simba35 => "simba-3.5",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static GetSpeechRequestModel? ToEnum(string value)
        {
            return value switch
            {
                "simba-3.0" => GetSpeechRequestModel.Simba30,
                "simba-3.2" => GetSpeechRequestModel.Simba32,
                "simba-3.5" => GetSpeechRequestModel.Simba35,
                _ => null,
            };
        }
    }
}