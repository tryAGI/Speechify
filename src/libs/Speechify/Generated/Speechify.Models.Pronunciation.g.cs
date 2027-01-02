#pragma warning disable CS0618 // Type or member is obsolete

#nullable enable

namespace Speechify
{
    /// <summary>
    /// One pronunciation entry. Set `text` and exactly one of `ipa` or `alias`.
    /// </summary>
    public readonly partial struct Pronunciation : global::System.IEquatable<Pronunciation>
    {
        /// <summary>
        /// Say the word with these sounds.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Speechify.PronunciationIpa? Ipa { get; init; }
#else
        public global::Speechify.PronunciationIpa? Ipa { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Ipa))]
#endif
        public bool IsIpa => Ipa != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickIpa(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Speechify.PronunciationIpa? value)
        {
            value = Ipa;
            return IsIpa;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.PronunciationIpa PickIpa() => Ipa is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Ipa' but the value was {ToString()}.");

        /// <summary>
        /// Say other words in its place.
        /// </summary>
#if NET6_0_OR_GREATER
        public global::Speechify.PronunciationAlias? Alias { get; init; }
#else
        public global::Speechify.PronunciationAlias? Alias { get; }
#endif

        /// <summary>
        ///
        /// </summary>
#if NET6_0_OR_GREATER
        [global::System.Diagnostics.CodeAnalysis.MemberNotNullWhen(true, nameof(Alias))]
#endif
        public bool IsAlias => Alias != null;

        /// <summary>
        ///
        /// </summary>
        public bool TryPickAlias(
#if NET6_0_OR_GREATER
            [global::System.Diagnostics.CodeAnalysis.NotNullWhen(true)]
#endif
            out global::Speechify.PronunciationAlias? value)
        {
            value = Alias;
            return IsAlias;
        }

        /// <summary>
        ///
        /// </summary>
        public global::Speechify.PronunciationAlias PickAlias() => Alias is { } value
            ? value
            : throw new global::System.InvalidOperationException($"Expected union variant 'Alias' but the value was {ToString()}.");
        /// <summary>
        ///
        /// </summary>
        public static implicit operator Pronunciation(global::Speechify.PronunciationIpa value) => new Pronunciation((global::Speechify.PronunciationIpa?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.PronunciationIpa?(Pronunciation @this) => @this.Ipa;

        /// <summary>
        ///
        /// </summary>
        public Pronunciation(global::Speechify.PronunciationIpa? value)
        {
            Ipa = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Pronunciation FromIpa(global::Speechify.PronunciationIpa? value) => new Pronunciation(value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator Pronunciation(global::Speechify.PronunciationAlias value) => new Pronunciation((global::Speechify.PronunciationAlias?)value);

        /// <summary>
        ///
        /// </summary>
        public static implicit operator global::Speechify.PronunciationAlias?(Pronunciation @this) => @this.Alias;

        /// <summary>
        ///
        /// </summary>
        public Pronunciation(global::Speechify.PronunciationAlias? value)
        {
            Alias = value;
        }

        /// <summary>
        ///
        /// </summary>
        public static Pronunciation FromAlias(global::Speechify.PronunciationAlias? value) => new Pronunciation(value);

        /// <summary>
        ///
        /// </summary>
        public Pronunciation(
            global::Speechify.PronunciationIpa? ipa,
            global::Speechify.PronunciationAlias? alias
            )
        {
            Ipa = ipa;
            Alias = alias;
        }

        /// <summary>
        ///
        /// </summary>
        public object? Object =>
            Alias as object ??
            Ipa as object
            ;

        /// <summary>
        ///
        /// </summary>
        public override string? ToString() =>
            Ipa?.ToString() ??
            Alias?.ToString()
            ;

        /// <summary>
        ///
        /// </summary>
        public bool Validate()
        {
            return IsIpa && !IsAlias || !IsIpa && IsAlias;
        }

        /// <summary>
        ///
        /// </summary>
        public TResult? Match<TResult>(
            global::System.Func<global::Speechify.PronunciationIpa, TResult>? ipa = null,
            global::System.Func<global::Speechify.PronunciationAlias, TResult>? alias = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Ipa is { } __value0 && ipa != null)
            {
                return ipa(__value0);
            }
            else if (Alias is { } __value1 && alias != null)
            {
                return alias(__value1);
            }

            return default(TResult);
        }

        /// <summary>
        ///
        /// </summary>
        public void Match(
            global::System.Action<global::Speechify.PronunciationIpa>? ipa = null,

            global::System.Action<global::Speechify.PronunciationAlias>? alias = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Ipa is { } __value0)
            {
                ipa?.Invoke(__value0);
            }
            else if (Alias is { } __value1)
            {
                alias?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public void Switch(
            global::System.Action<global::Speechify.PronunciationIpa>? ipa = null,
            global::System.Action<global::Speechify.PronunciationAlias>? alias = null,
            bool validate = true)
        {
            if (validate)
            {
                Validate();
            }

            if (Ipa is { } __value0)
            {
                ipa?.Invoke(__value0);
            }
            else if (Alias is { } __value1)
            {
                alias?.Invoke(__value1);
            }
        }

        /// <summary>
        ///
        /// </summary>
        public override int GetHashCode()
        {
            var fields = new object?[]
            {
                Ipa,
                typeof(global::Speechify.PronunciationIpa),
                Alias,
                typeof(global::Speechify.PronunciationAlias),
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
        public bool Equals(Pronunciation other)
        {
            return
                global::System.Collections.Generic.EqualityComparer<global::Speechify.PronunciationIpa?>.Default.Equals(Ipa, other.Ipa) &&
                global::System.Collections.Generic.EqualityComparer<global::Speechify.PronunciationAlias?>.Default.Equals(Alias, other.Alias)
                ;
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator ==(Pronunciation obj1, Pronunciation obj2)
        {
            return global::System.Collections.Generic.EqualityComparer<Pronunciation>.Default.Equals(obj1, obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public static bool operator !=(Pronunciation obj1, Pronunciation obj2)
        {
            return !(obj1 == obj2);
        }

        /// <summary>
        ///
        /// </summary>
        public override bool Equals(object? obj)
        {
            return obj is Pronunciation o && Equals(o);
        }
    }
}
