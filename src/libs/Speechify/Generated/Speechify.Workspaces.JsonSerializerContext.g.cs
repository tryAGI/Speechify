
#nullable enable

namespace Speechify
{
    /// <summary>
    ///
    /// </summary>
    [global::System.Text.Json.Serialization.JsonSourceGenerationOptions(
        DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
    )]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, string>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, object>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<object>), TypeInfoPropertyName = "SystemCollectionsGeneric_ObjectList")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string[]))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Text.Json.JsonElement?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(string))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.Error))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ErrorDetail))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ErrorCode), TypeInfoPropertyName = "ErrorCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(object))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.PaginationMeta))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.EntitlementsResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.Dictionary<string, global::Speechify.BillingEntitlements>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.BillingEntitlements))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceBalance))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.AutoRechargeStatusResponse))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceBalanceMonthlyBudgetStatus), TypeInfoPropertyName = "WorkspaceBalanceMonthlyBudgetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageReport), TypeInfoPropertyName = "WorkspaceUsageReport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageReportVariant2))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageReportVariant2GroupBy), TypeInfoPropertyName = "WorkspaceUsageReportVariant2GroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.IList<global::Speechify.WorkspaceUsageGroup>))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageGroup))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageGroupProduct), TypeInfoPropertyName = "WorkspaceUsageGroupProduct2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageGroupUnit), TypeInfoPropertyName = "WorkspaceUsageGroupUnit2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetWorkspaceUsageReportGroupBy), TypeInfoPropertyName = "GetWorkspaceUsageReportGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(bool?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(long?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(double?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.ErrorCode?), TypeInfoPropertyName = "NullableErrorCode2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(int?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.DateTime?))]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceBalanceMonthlyBudgetStatus?), TypeInfoPropertyName = "NullableWorkspaceBalanceMonthlyBudgetStatus2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageReport?), TypeInfoPropertyName = "NullableWorkspaceUsageReport2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageReportVariant2GroupBy?), TypeInfoPropertyName = "NullableWorkspaceUsageReportVariant2GroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageGroupProduct?), TypeInfoPropertyName = "NullableWorkspaceUsageGroupProduct2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.WorkspaceUsageGroupUnit?), TypeInfoPropertyName = "NullableWorkspaceUsageGroupUnit2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::Speechify.GetWorkspaceUsageReportGroupBy?), TypeInfoPropertyName = "NullableGetWorkspaceUsageReportGroupBy2")]
    [global::System.Text.Json.Serialization.JsonSerializable(typeof(global::System.Collections.Generic.List<global::Speechify.WorkspaceUsageGroup>))]
    internal sealed partial class WorkspacesSourceGenerationContextChunk0 : global::System.Text.Json.Serialization.JsonSerializerContext
    {
    }
    /// <summary>
    ///
    /// </summary>
    public sealed partial class WorkspacesSourceGenerationContext : global::System.Text.Json.Serialization.JsonSerializerContext
    {
        private static readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver Resolver = new LazyChunkResolver();

        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        internal static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver TypeInfoResolver => Resolver;


        private static readonly global::System.Text.Json.JsonSerializerOptions DefaultOptions = CreateDefaultOptions();

        /// <summary>
        ///
        /// </summary>
        public static WorkspacesSourceGenerationContext Default { get; } = new(DefaultOptions);

        private WorkspacesSourceGenerationContext(global::System.Text.Json.JsonSerializerOptions options)
            : base(options)
        {
        }

        /// <inheritdoc />
        protected override global::System.Text.Json.JsonSerializerOptions? GeneratedSerializerOptions => DefaultOptions;

        /// <inheritdoc />
        public override global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(global::System.Type type)
        {
            return Resolver.GetTypeInfo(type, Options);
        }

        /// <summary>
        /// Adds this package's converters to <paramref name="options"/>.
        /// </summary>
        /// <remarks>
        /// A converter has to be on the options a chained resolver builds its JsonTypeInfo against,
        /// and a context resolves types from every package below it. Each package contributes only
        /// what it owns and calls down the chain for the rest, so the family's converter table is
        /// written once rather than copied into all of them.
        /// </remarks>
        [global::System.ComponentModel.EditorBrowsable(global::System.ComponentModel.EditorBrowsableState.Never)]
        public static void AddConverters(global::System.Text.Json.JsonSerializerOptions options)
        {
            options.Converters.Add(new global::Speechify.JsonConverters.WorkspaceUsageReportJsonConverter());
            options.Converters.Add(new global::Speechify.JsonConverters.UnixTimestampJsonConverter());
            options.Converters.Add(new LazyEnumJsonConverterFactory());
        }

        private static global::System.Text.Json.JsonSerializerOptions CreateDefaultOptions()
        {
            var options = new global::System.Text.Json.JsonSerializerOptions
            {
                DefaultIgnoreCondition = global::System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull,
                TypeInfoResolver = Resolver,
            };
            AddConverters(options);

            return options;
        }


        private sealed class LazyEnumJsonConverterFactory : global::System.Text.Json.Serialization.JsonConverterFactory
        {
            public override bool CanConvert(global::System.Type typeToConvert)
            {
                return
                    typeToConvert == typeof(global::Speechify.ErrorCode)

                    || typeToConvert == typeof(global::Speechify.ErrorCode?)

                    || typeToConvert == typeof(global::Speechify.WorkspaceBalanceMonthlyBudgetStatus)

                    || typeToConvert == typeof(global::Speechify.WorkspaceBalanceMonthlyBudgetStatus?)

                    || typeToConvert == typeof(global::Speechify.WorkspaceUsageReportVariant2GroupBy)

                    || typeToConvert == typeof(global::Speechify.WorkspaceUsageReportVariant2GroupBy?)

                    || typeToConvert == typeof(global::Speechify.WorkspaceUsageGroupProduct)

                    || typeToConvert == typeof(global::Speechify.WorkspaceUsageGroupProduct?)

                    || typeToConvert == typeof(global::Speechify.WorkspaceUsageGroupUnit)

                    || typeToConvert == typeof(global::Speechify.WorkspaceUsageGroupUnit?)

                    || typeToConvert == typeof(global::Speechify.GetWorkspaceUsageReportGroupBy)

                    || typeToConvert == typeof(global::Speechify.GetWorkspaceUsageReportGroupBy?);
            }

            public override global::System.Text.Json.Serialization.JsonConverter CreateConverter(
                global::System.Type typeToConvert,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                if (typeToConvert == typeof(global::Speechify.ErrorCode))
                {
                    return new global::Speechify.JsonConverters.ErrorCodeJsonConverter();
                }

                if (typeToConvert == typeof(global::Speechify.ErrorCode?))
                {
                    return new global::Speechify.JsonConverters.ErrorCodeNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Speechify.WorkspaceBalanceMonthlyBudgetStatus))
                {
                    return new global::Speechify.JsonConverters.WorkspaceBalanceMonthlyBudgetStatusJsonConverter();
                }

                if (typeToConvert == typeof(global::Speechify.WorkspaceBalanceMonthlyBudgetStatus?))
                {
                    return new global::Speechify.JsonConverters.WorkspaceBalanceMonthlyBudgetStatusNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Speechify.WorkspaceUsageReportVariant2GroupBy))
                {
                    return new global::Speechify.JsonConverters.WorkspaceUsageReportVariant2GroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::Speechify.WorkspaceUsageReportVariant2GroupBy?))
                {
                    return new global::Speechify.JsonConverters.WorkspaceUsageReportVariant2GroupByNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Speechify.WorkspaceUsageGroupProduct))
                {
                    return new global::Speechify.JsonConverters.WorkspaceUsageGroupProductJsonConverter();
                }

                if (typeToConvert == typeof(global::Speechify.WorkspaceUsageGroupProduct?))
                {
                    return new global::Speechify.JsonConverters.WorkspaceUsageGroupProductNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Speechify.WorkspaceUsageGroupUnit))
                {
                    return new global::Speechify.JsonConverters.WorkspaceUsageGroupUnitJsonConverter();
                }

                if (typeToConvert == typeof(global::Speechify.WorkspaceUsageGroupUnit?))
                {
                    return new global::Speechify.JsonConverters.WorkspaceUsageGroupUnitNullableJsonConverter();
                }

                if (typeToConvert == typeof(global::Speechify.GetWorkspaceUsageReportGroupBy))
                {
                    return new global::Speechify.JsonConverters.GetWorkspaceUsageReportGroupByJsonConverter();
                }

                if (typeToConvert == typeof(global::Speechify.GetWorkspaceUsageReportGroupBy?))
                {
                    return new global::Speechify.JsonConverters.GetWorkspaceUsageReportGroupByNullableJsonConverter();
                }
                throw new global::System.NotSupportedException($"No generated enum converter is registered for '{typeToConvert}'.");
            }
        }

        private sealed class LazyChunkResolver : global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver
        {
            private readonly object _gate = new();
            private readonly global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[] _resolvers = new global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver?[1];

            public global::System.Text.Json.Serialization.Metadata.JsonTypeInfo? GetTypeInfo(
                global::System.Type type,
                global::System.Text.Json.JsonSerializerOptions options)
            {
                for (var index = 0; index < _resolvers.Length; index++)
                {
                    var typeInfo = GetResolver(index).GetTypeInfo(type, options);
                    if (typeInfo is not null)
                    {
                        return typeInfo;
                    }
                }

                return null;
            }

            private global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver GetResolver(int index)
            {
                var resolver = global::System.Threading.Volatile.Read(ref _resolvers[index]);
                if (resolver is not null)
                {
                    return resolver;
                }

                lock (_gate)
                {
                    return _resolvers[index] ??= CreateResolver(index);
                }
            }

            private static global::System.Text.Json.Serialization.Metadata.IJsonTypeInfoResolver CreateResolver(int index)
            {
                return index switch
                {
                    0 => new WorkspacesSourceGenerationContextChunk0(new global::System.Text.Json.JsonSerializerOptions()),
                    _ => throw new global::System.ArgumentOutOfRangeException(nameof(index)),
                };
            }
        }
    }
}