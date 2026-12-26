#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Speechify
{
    /// <summary>
    /// One event of the stream. `type` says which one.
    /// </summary>
    public readonly partial struct SpeechStreamEvent : global::System.IEquatable<SpeechStreamEvent>
    {
        /// <summary>
        ///
        /// </summary>
        public global::Speechify.SpeechStreamEventDiscriminatorType? Type { get; }

        /// <summary>
        /// A piece of the audio, word timings, or both. The last one often has timings only.<br/>
        /// Times are milliseconds from the start of the whole speech, so join the audio pieces<br/>
        /// into one and use the times on that.<br/>
        /// Example: {"type":"speech.chunk","audio":"SUQzBAAAAAAAI1RTU0UAAAAPAAADTGF2ZjYxLjcuMTAw...","speech_marks":[{"type":"word","value":"Hello","start":0,"end":5,"start_time":0,"end_time":320}]}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Speechify.SpeechChunkEvent? SpeechChunk { get; init; }
#else
        public global::Speechify.SpeechChunkEvent? SpeechChunk { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SpeechChunk))]
#endif
        public bool IsSpeechChunk => SpeechChunk != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSpeechChunk(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Speechify.SpeechChunkEvent? value)
        {
            value = SpeechChunk;
            return IsSpeechChunk;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.SpeechChunkEvent PickSpeechChunk() => SpeechChunk is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SpeechChunk' but the value was {ToString()}.");

        /// <summary>
        /// The speech is complete, and nothing more follows. There is no `[DONE]`.<br/>
        /// Example: {"type":"speech.done","billable_characters_count":11,"audio_duration_ms":1400}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Speechify.SpeechDoneEvent? SpeechDone { get; init; }
#else
        public global::Speechify.SpeechDoneEvent? SpeechDone { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SpeechDone))]
#endif
        public bool IsSpeechDone => SpeechDone != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSpeechDone(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Speechify.SpeechDoneEvent? value)
        {
            value = SpeechDone;
            return IsSpeechDone;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.SpeechDoneEvent PickSpeechDone() => SpeechDone is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SpeechDone' but the value was {ToString()}.");

        /// <summary>
        /// Something failed after the start, so the status code was already sent:<br/>
        /// `upstream_failure`, or `content_policy_violation` when our content policy refused<br/>
        /// the text. Nothing more follows.<br/>
        /// Example: {"type":"speech.error","error":{"code":"upstream_failure","message":"synthesis failed mid-stream"},"request_id":"7f3a2c1b4d5e6f7a"}
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Speechify.SpeechErrorEvent? SpeechError { get; init; }
#else
        public global::Speechify.SpeechErrorEvent? SpeechError { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(SpeechError))]
#endif
        public bool IsSpeechError => SpeechError != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickSpeechError(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Speechify.SpeechErrorEvent? value)
        {
            value = SpeechError;
            return IsSpeechError;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.SpeechErrorEvent PickSpeechError() => SpeechError is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'SpeechError' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator SpeechStreamEvent(global::Speechify.SpeechChunkEvent value) => new SpeechStreamEvent((global::Speechify.SpeechChunkEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.SpeechChunkEvent?(SpeechStreamEvent @this) => @this.SpeechChunk;

        /// <summary>
        ///
        /// </summary>
        public SpeechStreamEvent(global::Speechify.SpeechChunkEvent? value)
        {
            SpeechChunk = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SpeechStreamEvent FromSpeechChunk(global::Speechify.SpeechChunkEvent? value) => new SpeechStreamEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator SpeechStreamEvent(global::Speechify.SpeechDoneEvent value) => new SpeechStreamEvent((global::Speechify.SpeechDoneEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.SpeechDoneEvent?(SpeechStreamEvent @this) => @this.SpeechDone;

        /// <summary>
        ///
        /// </summary>
        public SpeechStreamEvent(global::Speechify.SpeechDoneEvent? value)
        {
            SpeechDone = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SpeechStreamEvent FromSpeechDone(global::Speechify.SpeechDoneEvent? value) => new SpeechStreamEvent(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator SpeechStreamEvent(global::Speechify.SpeechErrorEvent value) => new SpeechStreamEvent((global::Speechify.SpeechErrorEvent?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.SpeechErrorEvent?(SpeechStreamEvent @this) => @this.SpeechError;

        /// <summary>
        ///
        /// </summary>
        public SpeechStreamEvent(global::Speechify.SpeechErrorEvent? value)
        {
            SpeechError = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static SpeechStreamEvent FromSpeechError(global::Speechify.SpeechErrorEvent? value) => new SpeechStreamEvent(value);

        /// <summary>
        ///
        /// </summary>
        public SpeechStreamEvent(
            global::Speechify.SpeechStreamEventDiscriminatorType? type,
            global::Speechify.SpeechChunkEvent? speechChunk,
            global::Speechify.SpeechDoneEvent? speechDone,
            global::Speechify.SpeechErrorEvent? speechError
            )
        {
            Type = type;

            SpeechChunk = speechChunk;
            SpeechDone = speechDone;
            SpeechError = speechError;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            SpeechError as object ??
            SpeechDone as object ??
            SpeechChunk as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            SpeechChunk?.ToString() ??
            SpeechDone?.ToString() ??
            SpeechError?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsSpeechChunk && !IsSpeechDone && !IsSpeechError || !IsSpeechChunk && IsSpeechDone && !IsSpeechError || !IsSpeechChunk && !IsSpeechDone && IsSpeechError;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Speechify.SpeechChunkEvent, TResult>? speechChunk = null,
            global::System.Func<global::Speechify.SpeechDoneEvent, TResult>? speechDone = null,
            global::System.Func<global::Speechify.SpeechErrorEvent, TResult>? speechError = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SpeechChunk is { } __value0 && speechChunk != null)
            {
                return speechChunk(__value0);
            }
            else if (SpeechDone is { } __value1 && speechDone != null)
            {
                return speechDone(__value1);
            }
            else if (SpeechError is { } __value2 && speechError != null)
            {
                return speechError(__value2);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Speechify.SpeechChunkEvent>? speechChunk = null,

            global::System.Action<global::Speechify.SpeechDoneEvent>? speechDone = null,

            global::System.Action<global::Speechify.SpeechErrorEvent>? speechError = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SpeechChunk is { } __value0)
            {
                speechChunk?.Invoke(__value0);
            }
            else if (SpeechDone is { } __value1)
            {
                speechDone?.Invoke(__value1);
            }
            else if (SpeechError is { } __value2)
            {
                speechError?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Speechify.SpeechChunkEvent>? speechChunk = null,
            global::System.Action<global::Speechify.SpeechDoneEvent>? speechDone = null,
            global::System.Action<global::Speechify.SpeechErrorEvent>? speechError = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (SpeechChunk is { } __value0)
            {
                speechChunk?.Invoke(__value0);
            }
            else if (SpeechDone is { } __value1)
            {
                speechDone?.Invoke(__value1);
            }
            else if (SpeechError is { } __value2)
            {
                speechError?.Invoke(__value2);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                SpeechChunk,
                typeof(global::Speechify.SpeechChunkEvent),
                SpeechDone,
                typeof(global::Speechify.SpeechDoneEvent),
                SpeechError,
                typeof(global::Speechify.SpeechErrorEvent),
            };
            const int offset = unchecked((int)2166136261);
            const int prime = 16777619;
            static int HashCodeAggregator(int hashCode, object? value) => value == null
                ? (hashCode ^ 0) * prime
                : (hashCode ^ value.GetHashCode()) * prime;

            return global::System.Linq.Enumerable.Aggregate(fields, offset, HashCodeAggregator);
        }

        /// <summary>
        ///
        /// </summary>
        public bool Equals(SpeechStreamEvent other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Speechify.SpeechChunkEvent?>.Default.Equals(SpeechChunk, other.SpeechChunk) &&
                global::System.Collections.Generic.EqualityComparer<global::Speechify.SpeechDoneEvent?>.Default.Equals(SpeechDone, other.SpeechDone) &&
                global::System.Collections.Generic.EqualityComparer<global::Speechify.SpeechErrorEvent?>.Default.Equals(SpeechError, other.SpeechError)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(SpeechStreamEvent obj1, SpeechStreamEvent obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<SpeechStreamEvent>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(SpeechStreamEvent obj1, SpeechStreamEvent obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is SpeechStreamEvent o && Equals(o);
        }
    }
}
