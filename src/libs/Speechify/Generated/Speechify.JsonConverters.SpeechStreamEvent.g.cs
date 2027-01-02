#nullable enable
#pragma warning disable CS0618 // Type or member is obsolete

namespace Speechify.JsonConverters
{
    /// <inheritdoc />
    public class SpeechStreamEventJsonConverter : global::System.Text.Json.Serialization.JsonConverter<global::Speechify.SpeechStreamEvent>
    {
        /// <inheritdoc />
        public override global::Speechify.SpeechStreamEvent Read(
            ref global::System.Text.Json.Utf8JsonReader reader,
            global::System.Type typeToConvert,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");


            var readerCopy = reader;
            var discriminatorTypeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Speechify.SpeechStreamEventDiscriminator), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Speechify.SpeechStreamEventDiscriminator> ??
                            throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Speechify.SpeechStreamEventDiscriminator)}");
            var discriminator = global::System.Text.Json.JsonSerializer.Deserialize(ref readerCopy, discriminatorTypeInfo);

            global::Speechify.SpeechChunkEvent? speechChunk = default;
            if (discriminator?.Type == global::Speechify.SpeechStreamEventDiscriminatorType.SpeechChunk)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Speechify.SpeechChunkEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Speechify.SpeechChunkEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Speechify.SpeechChunkEvent)}");
                speechChunk = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Speechify.SpeechDoneEvent? speechDone = default;
            if (discriminator?.Type == global::Speechify.SpeechStreamEventDiscriminatorType.SpeechDone)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Speechify.SpeechDoneEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Speechify.SpeechDoneEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Speechify.SpeechDoneEvent)}");
                speechDone = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }
            global::Speechify.SpeechErrorEvent? speechError = default;
            if (discriminator?.Type == global::Speechify.SpeechStreamEventDiscriminatorType.SpeechError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Speechify.SpeechErrorEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Speechify.SpeechErrorEvent> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {nameof(global::Speechify.SpeechErrorEvent)}");
                speechError = global::System.Text.Json.JsonSerializer.Deserialize(ref reader, typeInfo);
            }

            var __value = new global::Speechify.SpeechStreamEvent(
                discriminator?.Type,
                speechChunk,

                speechDone,

                speechError
                );

            return __value;
        }

        /// <inheritdoc />
        public override void Write(
            global::System.Text.Json.Utf8JsonWriter writer,
            global::Speechify.SpeechStreamEvent value,
            global::System.Text.Json.JsonSerializerOptions options)
        {
            options = options ?? throw new global::System.ArgumentNullException(nameof(options));
            var typeInfoResolver = options.TypeInfoResolver ?? throw new global::System.InvalidOperationException("TypeInfoResolver is not set.");

            if (value.IsSpeechChunk)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Speechify.SpeechChunkEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Speechify.SpeechChunkEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Speechify.SpeechChunkEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSpeechChunk(), typeInfo);
            }
            else if (value.IsSpeechDone)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Speechify.SpeechDoneEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Speechify.SpeechDoneEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Speechify.SpeechDoneEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSpeechDone(), typeInfo);
            }
            else if (value.IsSpeechError)
            {
                var typeInfo = typeInfoResolver.GetTypeInfo(typeof(global::Speechify.SpeechErrorEvent), options) as global::System.Text.Json.Serialization.Metadata.JsonTypeInfo<global::Speechify.SpeechErrorEvent?> ??
                               throw new global::System.InvalidOperationException($"Cannot get type info for {typeof(global::Speechify.SpeechErrorEvent).Name}");
                global::System.Text.Json.JsonSerializer.Serialize(writer, value.PickSpeechError(), typeInfo);
            }
        }
    }
}