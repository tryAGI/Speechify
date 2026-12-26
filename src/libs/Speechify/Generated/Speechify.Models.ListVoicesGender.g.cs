
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public enum ListVoicesGender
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
    public static class ListVoicesGenderExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListVoicesGender value)
        {
            return value switch
            {
                ListVoicesGender.Female => "female",
                ListVoicesGender.Male => "male",
                ListVoicesGender.NotSpecified => "not_specified",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListVoicesGender? ToEnum(string value)
        {
            return value switch
            {
                "female" => ListVoicesGender.Female,
                "male" => ListVoicesGender.Male,
                "not_specified" => ListVoicesGender.NotSpecified,
                _ => null,
            };
        }
    }
}