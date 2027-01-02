#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Speechify.JsonConverters
{
    /// <inheritdoc />
    public class PronunciationJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Speechify.Pronunciation>
    {
        /// <inheritdoc />
        public override global::Speechify.Pronunciation Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            using var __jsonDocument = global::System.Text.Json.JsonDocument.ParseValue(ref reader);
            var __rawJson = __jsonDocument.RootElement.GetRawText();
            var __jsonProps = new global::System.Collections.Generic.HashSet<string>();
            if (__jsonDocument.RootElement.ValueKind == global::System.Text.Json.JsonValueKind.Object)
            {
                foreach (var __jsonProp in __jsonDocument.RootElement.EnumerateObject())
                {
                    __jsonProps.Add(__jsonProp.Name);

                }
            }

            var __score0 = 0;
            if (__jsonProps.Contains("case_sensitive")) __score0++;
            if (__jsonProps.Contains("ipa")) __score0++;
            if (__jsonProps.Contains("text")) __score0++;
            var __score1 = 0;
            if (__jsonProps.Contains("alias")) __score1++;
            if (__jsonProps.Contains("case_sensitive")) __score1++;
            if (__jsonProps.Contains("text")) __score1++;
            var __bestScore = 0;
            var __bestIndex = -1;
            if (__score0 > __bestScore) { __bestScore = __score0; __bestIndex = 0; }
            if (__score1 > __bestScore) { __bestScore = __score1; __bestIndex = 1; }

            global::Speechify.PronunciationIpa? ipa = default;
            global::Speechify.PronunciationAlias? alias = default;
            if (__bestIndex >= 0)
            {
                if (__bestIndex == 0)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Speechify.PronunciationIpa), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Speechify.PronunciationIpa> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Speechify.PronunciationIpa).Name}");
                        ipa = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
                else if (__bestIndex == 1)
                {
                    try
                    {
                        var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Speechify.PronunciationAlias), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Speechify.PronunciationAlias> ??
                                       throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Speechify.PronunciationAlias).Name}");
                        alias = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                    }
                    catch (global::System.Text.Json.JsonException)
                    {
                    }
                    catch (global::System.InvalidOperationException)
                    {
                    }
                    catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                    {
                        // Legacy enum converters signal an incompatible JSON token with this exception.
                    }
                }
            }

            if (ipa == null && alias == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Speechify.PronunciationIpa), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Speechify.PronunciationIpa> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Speechify.PronunciationIpa).Name}");
                    ipa = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            if (ipa == null && alias == null)
            {
                try
                {

                    var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Speechify.PronunciationAlias), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Speechify.PronunciationAlias> ??
                                   throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Speechify.PronunciationAlias).Name}");
                    alias = global::System.Text.Json.JsonSerializer.Deserialize(__rawJson, typeInfo);
                }
                catch (global::System.Text.Json.JsonException)
                {
                }
                catch (global::System.InvalidOperationException)
                {
                }
                catch (global::System.ArgumentOutOfRangeException __enumTokenException) when (__enumTokenException.ParamName == "reader")
                {
                    // Legacy enum converters signal an incompatible JSON token with this exception.
                }
            }

            var __value = new global::Speechify.Pronunciation(
                ipa,

                alias
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Speechify.Pronunciation value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsIpa)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Speechify.PronunciationIpa), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Speechify.PronunciationIpa?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Speechify.PronunciationIpa).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickIpa(), typeInfo);
            }
            else if (value.IsAlias)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Speechify.PronunciationAlias), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Speechify.PronunciationAlias?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Speechify.PronunciationAlias).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickAlias(), typeInfo);
            }
        }
    }
}