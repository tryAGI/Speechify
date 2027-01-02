
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    public enum ListVoicesType
    {
        /// <summary>
        ///
        /// </summary>
        Personal,
        /// <summary>
        ///
        /// </summary>
        Shared,
    }

    /// <summary>
    /// Enum extensions to do fast conversions without the reflection.
    /// </summary>
    public static class ListVoicesTypeExtensions
    {
        /// <summary>
        /// Converts an enum to a string.
        /// </summary>
        public static string ToValueString(this ListVoicesType value)
        {
            return value switch
            {
                ListVoicesType.Personal => "personal",
                ListVoicesType.Shared => "shared",
                _ => throw new global::System.ArgumentOutOfRangeException(nameof(value), value, null),
            };
        }
        /// <summary>
        /// Converts an string to a enum.
        /// </summary>
        public static ListVoicesType? ToEnum(string value)
        {
            return value switch
            {
                "personal" => ListVoicesType.Personal,
                "shared" => ListVoicesType.Shared,
                _ => null,
            };
        }
    }
}