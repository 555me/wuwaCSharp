using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.Json.Serialization.Metadata;
using CSharpScript.Launcher.Util.Json.Generated;

namespace CSharpScript.Launcher.Util.Json;

public class LauncherJsonSettings : IStaticVariableResetter
{
	public static class ESpecialValue
	{
		public const string Undefined = "___undefined___";

		public const string NaN = "___NaN___";

		public const string Infinity = "___Infinity___";

		public const string InfinityNegative = "___-Infinity___";

		public const string BigInt = "___BI___";

		public const string Long = "__kr_long__";

		public const string BooleanTrue = "___1B___";

		public const string BooleanFalse = "___0B___";

		public const string Map = "__kr_map__";
	}

	public static class EMetaType
	{
		public const string Map = "___Map___";

		public const string Set = "___Set___";
	}

	public static class EMetaPropertyName
	{
		public const string MetaType = "___MetaType___";

		public const string Content = "Content";
	}

	public class MetaJson
	{
		[JsonPropertyName("___MetaType___")]
		public string? MetaType { get; set; }

		[JsonPropertyName("Content")]
		public object? Content { get; set; }
	}

	public static JsonSerializerOptions? JsonOptions;

	private static IJsonTypeInfoResolver? SharedTypeInfoResolver;

	private static IJsonTypeInfoResolver? SerializerTypeInfoResolver;

	static LauncherJsonSettings()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		SharedTypeInfoResolver = new DefaultJsonTypeInfoResolver();
		_003C_003Ey__InlineArray2<IJsonTypeInfoResolver> buffer = default;
		buffer[0] = LauncherJsonSourceGenContext.Default;
		buffer[1] = SharedTypeInfoResolver;
		SerializerTypeInfoResolver = JsonTypeInfoResolver.Combine(buffer);
		JsonOptions = new JsonSerializerOptions
		{
			IncludeFields = true,
			DefaultIgnoreCondition = JsonIgnoreCondition.Never,
			TypeInfoResolver = SharedTypeInfoResolver
		};
	}

	public static void ResetStaticDefaultValue()
	{
		JsonOptions = null;
		SharedTypeInfoResolver = null;
		SerializerTypeInfoResolver = null;
	}

	public static JsonSerializerOptions GetSerializerOptions<T>()
	{
		return CreateSerializerOptions<T>();
	}

	private static JsonSerializerOptions CreateSerializerOptions<T>()
	{
		JsonSerializerOptions jsonSerializerOptions = CreateOptions(JsonIgnoreCondition.WhenWritingNull);
		jsonSerializerOptions.Converters.Add(new LauncherJsonConverter<T>());
		return jsonSerializerOptions;
	}

	public static JsonSerializerOptions CreateOptions(JsonIgnoreCondition defaultIgnoreCondition)
	{
		return new JsonSerializerOptions
		{
			IncludeFields = true,
			DefaultIgnoreCondition = defaultIgnoreCondition,
			TypeInfoResolver = SerializerTypeInfoResolver
		};
	}

	public static JsonSerializerOptions CreateOptionsLike(JsonSerializerOptions options)
	{
		return new JsonSerializerOptions
		{
			IncludeFields = options.IncludeFields,
			DefaultIgnoreCondition = options.DefaultIgnoreCondition,
			TypeInfoResolver = options.TypeInfoResolver
		};
	}

	public static JsonSerializerOptions CreateOptionsWithMarkerConverters(JsonSerializerOptions options)
	{
		JsonSerializerOptions jsonSerializerOptions = CreateOptionsLike(options);
		HashSet<Type> hashSet = new HashSet<Type>
		{
			typeof(LauncherJsonConverter<bool>),
			typeof(LauncherJsonConverter<long>),
			typeof(LauncherJsonConverter<float>),
			typeof(LauncherJsonConverter<double>)
		};
		foreach (JsonConverter converter in options.Converters)
		{
			jsonSerializerOptions.Converters.Add(converter);
			hashSet.Remove(converter.GetType());
		}
		if (hashSet.Contains(typeof(LauncherJsonConverter<bool>)))
		{
			jsonSerializerOptions.Converters.Add(new LauncherJsonConverter<bool>());
		}
		if (hashSet.Contains(typeof(LauncherJsonConverter<long>)))
		{
			jsonSerializerOptions.Converters.Add(new LauncherJsonConverter<long>());
		}
		if (hashSet.Contains(typeof(LauncherJsonConverter<float>)))
		{
			jsonSerializerOptions.Converters.Add(new LauncherJsonConverter<float>());
		}
		if (hashSet.Contains(typeof(LauncherJsonConverter<double>)))
		{
			jsonSerializerOptions.Converters.Add(new LauncherJsonConverter<double>());
		}
		return jsonSerializerOptions;
	}

	public static bool IsGenericDictionary(Type type)
	{
		if (type.IsGenericType)
		{
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			if (genericTypeDefinition == typeof(Dictionary<, >) || genericTypeDefinition == typeof(IDictionary<, >) || genericTypeDefinition == typeof(IReadOnlyDictionary<, >))
			{
				return true;
			}
		}
		Type[] interfaces = type.GetInterfaces();
		foreach (Type type2 in interfaces)
		{
			if (type2.IsGenericType && type2.GetGenericTypeDefinition() == typeof(IDictionary<, >))
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsGenericHashSet(Type type)
	{
		if (type.IsGenericType)
		{
			Type genericTypeDefinition = type.GetGenericTypeDefinition();
			if (genericTypeDefinition == typeof(HashSet<>) || genericTypeDefinition == typeof(ISet<>))
			{
				return true;
			}
		}
		Type[] interfaces = type.GetInterfaces();
		foreach (Type type2 in interfaces)
		{
			if (type2.IsGenericType && type2.GetGenericTypeDefinition() == typeof(ISet<>))
			{
				return true;
			}
		}
		return false;
	}
}
