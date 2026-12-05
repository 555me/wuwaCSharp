using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using CSharpScript.Core.Common;
using CSharpScript.Game.Common.LocalStorageJson.Generated;

namespace CSharpScript.Game.Common.LocalStorageJson;

public class LocalStorageJsonContext : IStaticVariableResetter
{
	public static class ESpecialValue
	{
		public const string Undefined = "___undefined___";

		public const string NaN = "___NaN___";

		public const string Infinity = "___Infinity___";

		public const string InfinityNegative = "___-Infinity___";

		public const string BigInt = "___BI___";

		public const string BooleanTrue = "___1B___";

		public const string BooleanFalse = "___0B___";
	}

	public static class EMetaType
	{
		public const string Map = "___Map___";

		public const string Set = "___Set___";
	}

	public class MetaJson
	{
		[JsonPropertyName("___MetaType___")]
		public string? MetaType { get; set; }

		[JsonPropertyName("Content")]
		public JsonElement Content { get; set; }
	}

	public readonly struct Scope : IDisposable
	{
		private readonly string? PreviousKey;

		internal Scope(string key)
		{
			PreviousKey = CurrentProcessKey;
			CurrentProcessKey = key;
		}

		public void Dispose()
		{
			CurrentProcessKey = PreviousKey;
		}
	}

	public static string? CurrentProcessKey;

	public static JsonSerializerOptions? InternalJsonOptions;

	[StaticVariableRuleIgnore]
	public static IJsonTypeInfoResolver? GeneratedTypeInfoResolver;

	private static ConcurrentDictionary<Type, JsonSerializerOptions>? OptionsCache;

	public static JsonSerializerOptions? NestedJsonOptions;

	static LocalStorageJsonContext()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static Scope EnterScope(ELocalStorageGlobalKey key)
	{
		return new Scope($"Global:{key}");
	}

	public static Scope EnterScope(ELocalStoragePlayerKey key)
	{
		return new Scope($"Player:{key}");
	}

	public static Scope EnterScope(ELocalStorageDeviceKey key)
	{
		return new Scope($"Device:{key}");
	}

	public static string GetCurrentProcessKey()
	{
		return CurrentProcessKey ?? "Unknown";
	}

	public static JsonSerializerOptions GetSerializerOptions<T>()
	{
		return OptionsCache.GetOrAdd(typeof(T), (Type _) => BuildSerializerOptions<T>());
	}

	private static JsonSerializerOptions BuildSerializerOptions<T>()
	{
		return new JsonSerializerOptions
		{
			IncludeFields = true,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			TypeInfoResolver = CreateTypeInfoResolver(),
			Converters = { (JsonConverter)new LocalStorageJsonConverter<T>() }
		};
	}

	public static JsonSerializerOptions GetNestedSerializerOptions(Type valueType)
	{
		return NestedJsonOptions;
	}

	public static ArrayToKvpConverter<TKey, TValue> GetArrayToKvpConverter<TKey, TValue>()
	{
		return new ArrayToKvpConverter<TKey, TValue>();
	}

	public static HashSetJsonConverter<T> GetHashSetJsonConverter<T>()
	{
		return new HashSetJsonConverter<T>();
	}

	public static JsonTypeInfo GetTypeInfo(Type type)
	{
		return InternalJsonOptions.GetTypeInfo(type);
	}

	public static Type UnwrapNullable(Type type)
	{
		return Nullable.GetUnderlyingType(type) ?? type;
	}

	public static bool IsScalarType(Type type)
	{
		type = UnwrapNullable(type);
		if (type.IsPrimitive)
		{
			return true;
		}
		if (type == typeof(string) || type == typeof(decimal) || type == typeof(BigInteger) || type == typeof(DateTime) || type == typeof(DateTimeOffset) || type == typeof(Guid) || type == typeof(TimeSpan))
		{
			return true;
		}
		return type.IsEnum;
	}

	public static bool IsDictionaryType(Type type)
	{
		type = UnwrapNullable(type);
		if (!type.IsGenericType)
		{
			return false;
		}
		Type genericTypeDefinition = type.GetGenericTypeDefinition();
		if (!(genericTypeDefinition == typeof(Dictionary<, >)) && !(genericTypeDefinition == typeof(IDictionary<, >)) && !(genericTypeDefinition == typeof(SortedDictionary<, >)))
		{
			return genericTypeDefinition == typeof(ConcurrentDictionary<, >);
		}
		return true;
	}

	public static bool IsSetType(Type type)
	{
		type = UnwrapNullable(type);
		if (!type.IsGenericType)
		{
			return false;
		}
		Type genericTypeDefinition = type.GetGenericTypeDefinition();
		if (!(genericTypeDefinition == typeof(HashSet<>)))
		{
			return genericTypeDefinition == typeof(SortedSet<>);
		}
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
		GeneratedTypeInfoResolver = LocalStorageJsonSourceGenContext.Default;
		InternalJsonOptions = new JsonSerializerOptions
		{
			IncludeFields = true,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			TypeInfoResolver = CreateTypeInfoResolver()
		};
		OptionsCache = new ConcurrentDictionary<Type, JsonSerializerOptions>();
		NestedJsonOptions = new JsonSerializerOptions
		{
			IncludeFields = true,
			DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
			TypeInfoResolver = CreateTypeInfoResolver()
		};
		NestedJsonOptions.Converters.Add(new LocalStorageJsonConverterFactory());
	}

	public static void ResetStaticDefaultValue()
	{
		InternalJsonOptions = null;
		OptionsCache = null;
		NestedJsonOptions = null;
		CurrentProcessKey = null;
	}

	private static IJsonTypeInfoResolver CreateTypeInfoResolver()
	{
		DefaultJsonTypeInfoResolver defaultJsonTypeInfoResolver = new DefaultJsonTypeInfoResolver();
		if (GeneratedTypeInfoResolver == null)
		{
			return defaultJsonTypeInfoResolver;
		}
		_003C_003Ey__InlineArray2<IJsonTypeInfoResolver> buffer = default;
		buffer[0] = GeneratedTypeInfoResolver;
		buffer[1] = defaultJsonTypeInfoResolver;
		return JsonTypeInfoResolver.Combine(buffer);
	}
}
