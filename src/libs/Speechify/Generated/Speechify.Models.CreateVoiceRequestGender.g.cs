
#nullable enable

namespace Speechify
{
    /// <summary>
    /// The gender of the voice.
    /// </summary>
    public enum CreateVoiceRequestGender
    {
        /// <summary>
        ///
        /// </summary>
        Female,
        /// <summary>
        ///
        /// </summary>
        Male,
        /// <summary>
        ///
        /// </summary>
        NotSpecified,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class CreateVoiceRequestGenderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this CreateVoiceRequestGender value)
        {
            return value switch
            {
                CreateVoiceRequestGender.Female => "female",
                CreateVoiceRequestGender.Male => "male",
                CreateVoiceRequestGender.NotSpecified => "not_specified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static CreateVoiceRequestGender? ToEnum(string value)
        {
            return value switch
            {
                "female" => CreateVoiceRequestGender.Female,
                "male" => CreateVoiceRequestGender.Male,
                "not_specified" => CreateVoiceRequestGender.NotSpecified,
                _ => null,
            };
        }
    }
}