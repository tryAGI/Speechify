
#nullable enable

namespace Speechify
{
    /// <summary>
    /// What is wrong with each field, by its path. Only on a 400 for a field, mostly<br/>
    /// with `validation_failed`.<br/>
    /// Example: {"tools[0].config.url":"must be a valid URL","tools[0].config.method":"must be POST or GET"}
    /// </summary>
    public sealed partial class ErrorDetailFields
    {

        /// <summary>
        /// Additional properties that are not explicitly defined in the schema
        /// </summary>
        [global::System.Text.Json.Serialization.JsonExtensionData]
        public global::System.Collections.Generic.IDictionary<string, object> AdditionalProperties { get; set; } = new global::System.Collections.Generic.Dictionary<string, object>();

    }
}