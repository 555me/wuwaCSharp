using System;
using System.Collections;
using System.Runtime.CompilerServices;
using System.Text.Json;

namespace CSharpScript.Launcher.Util.Json;

public static class LauncherJsonReader
{
	public static T? Read<T>(ref Utf8JsonReader reader, JsonSerializerOptions options)
	{
		switch (reader.TokenType)
		{
		case JsonTokenType.StartObject:
		{
			if (reader.TryReadMetaJson(options, out LauncherJsonSettings.MetaJson metaJson))
			{
				return ReadMetaObject<T>(metaJson, options);
			}
			return JsonSerializer.Deserialize<T>(ref reader, LauncherJsonSettings.JsonOptions);
		}
		case JsonTokenType.String:
			return ReadString<T>(ref reader);
		case JsonTokenType.Number:
			return ReadNumber<T>(ref reader);
		default:
			return JsonSerializer.Deserialize<T>(ref reader, LauncherJsonSettings.JsonOptions);
		}
	}

	public static T? ReadString<T>(ref Utf8JsonReader reader)
	{
		string source = reader.GetString();
		if (source == null)
		{
			return default;
		}
		switch (source)
		{
		case "___undefined___":
			return ReadStringUndefined<T>(source);
		case "___NaN___":
			return ReadStringNaN<T>(source);
		case "___Infinity___":
			return ReadStringInfinity<T>(source);
		case "___-Infinity___":
			return ReadStringInfinityNegative<T>(source);
		case "___1B___":
			return ReadStringBoolean<T>(source, result: true);
		case "___0B___":
			return ReadStringBoolean<T>(source, result: false);
		default:
			if (source.EndsWith("___BI___", StringComparison.Ordinal) && typeof(T) != typeof(string))
			{
				return ReadStringBigInt<T>(source);
			}
			if (source.StartsWith("__kr_long__"))
			{
				Type typeFromHandle = typeof(T);
				Type type = Nullable.GetUnderlyingType(typeFromHandle) ?? typeFromHandle;
				if (type == typeof(long) && long.TryParse(source.AsSpan("__kr_long__".Length), out var result))
				{
					if (!(type != typeFromHandle))
					{
						return Unsafe.As<long, T>(ref result);
					}
					return (T)(object)result;
				}
			}
			if (typeof(T) == typeof(string))
			{
				return Unsafe.As<string, T>(ref source);
			}
			throw new ArgumentException(source + " with " + typeof(T).Name + " is not support");
		}
	}

	private static T? ReadStringBoolean<T>(string value, bool result)
	{
		Type typeFromHandle = typeof(T);
		if (typeFromHandle == typeof(bool))
		{
			return Unsafe.As<bool, T>(ref result);
		}
		if (Nullable.GetUnderlyingType(typeFromHandle) == typeof(bool))
		{
			return (T)(object)result;
		}
		throw new ArgumentException(value + " with " + typeFromHandle.Name + " is not support");
	}

	private static T? ReadStringUndefined<T>(string value)
	{
		Type typeFromHandle = typeof(T);
		if (!typeFromHandle.IsValueType)
		{
			return default;
		}
		if (Nullable.GetUnderlyingType(typeFromHandle) != null)
		{
			return default;
		}
		throw new JsonException("Cannot assign 'undefined' to non-nullable value type " + typeFromHandle.Name);
	}

	private static T? ReadStringNaN<T>(string value)
	{
		return ReadStringFloating<T>(value, double.NaN, "NaN");
	}

	private static T? ReadStringInfinity<T>(string value)
	{
		return ReadStringFloating<T>(value, double.PositiveInfinity, "Infinity");
	}

	private static T? ReadStringInfinityNegative<T>(string value)
	{
		return ReadStringFloating<T>(value, double.NegativeInfinity, "InfinityNegative");
	}

	private static T? ReadStringFloating<T>(string value, double v, string name)
	{
		Type typeFromHandle = typeof(T);
		Type type = Nullable.GetUnderlyingType(typeFromHandle) ?? typeFromHandle;
		bool flag = type != typeFromHandle;
		if (type == typeof(float))
		{
			float source = (float)v;
			if (!flag)
			{
				return Unsafe.As<float, T>(ref source);
			}
			return (T)(object)source;
		}
		if (type == typeof(double))
		{
			double source2 = v;
			if (!flag)
			{
				return Unsafe.As<double, T>(ref source2);
			}
			return (T)(object)source2;
		}
		throw new JsonException("Cannot deserialize '" + name + "' to " + typeFromHandle.Name);
	}

	private static T? ReadStringBigInt<T>(string value)
	{
		if (long.TryParse(value.AsSpan(0, value.Length - "___BI___".Length), out var result))
		{
			Type typeFromHandle = typeof(T);
			Type type = Nullable.GetUnderlyingType(typeFromHandle) ?? typeFromHandle;
			if (type == typeof(long))
			{
				if (!(type != typeFromHandle))
				{
					return Unsafe.As<long, T>(ref result);
				}
				return (T)(object)result;
			}
		}
		throw new JsonException("Cannot deserialize 'BigInt':'" + value + "' to " + typeof(T).Name);
	}

	private static T? ReadNumber<T>(ref Utf8JsonReader reader)
	{
		Type typeFromHandle = typeof(T);
		Type? obj = Nullable.GetUnderlyingType(typeFromHandle) ?? typeFromHandle;
		bool flag = obj != typeFromHandle;
		switch (Type.GetTypeCode(obj))
		{
		case TypeCode.Byte:
		{
			byte source2 = reader.GetByte();
			if (!flag)
			{
				return Unsafe.As<byte, T>(ref source2);
			}
			return (T)(object)source2;
		}
		case TypeCode.Decimal:
		{
			decimal source8 = reader.GetDecimal();
			if (!flag)
			{
				return Unsafe.As<decimal, T>(ref source8);
			}
			return (T)(object)source8;
		}
		case TypeCode.Int16:
		{
			short source3 = reader.GetInt16();
			if (!flag)
			{
				return Unsafe.As<short, T>(ref source3);
			}
			return (T)(object)source3;
		}
		case TypeCode.UInt16:
		{
			ushort source6 = reader.GetUInt16();
			if (!flag)
			{
				return Unsafe.As<ushort, T>(ref source6);
			}
			return (T)(object)source6;
		}
		case TypeCode.Int32:
		{
			int source9 = reader.GetInt32();
			if (!flag)
			{
				return Unsafe.As<int, T>(ref source9);
			}
			return (T)(object)source9;
		}
		case TypeCode.UInt32:
		{
			uint source5 = reader.GetUInt32();
			if (!flag)
			{
				return Unsafe.As<uint, T>(ref source5);
			}
			return (T)(object)source5;
		}
		case TypeCode.Int64:
		{
			long source10 = reader.GetInt64();
			if (!flag)
			{
				return Unsafe.As<long, T>(ref source10);
			}
			return (T)(object)source10;
		}
		case TypeCode.UInt64:
		{
			ulong source7 = reader.GetUInt64();
			if (!flag)
			{
				return Unsafe.As<ulong, T>(ref source7);
			}
			return (T)(object)source7;
		}
		case TypeCode.Single:
		{
			float source4 = reader.GetSingle();
			if (!flag)
			{
				return Unsafe.As<float, T>(ref source4);
			}
			return (T)(object)source4;
		}
		case TypeCode.Double:
		{
			double source = reader.GetDouble();
			if (!flag)
			{
				return Unsafe.As<double, T>(ref source);
			}
			return (T)(object)source;
		}
		default:
			throw new JsonException("Cannot deserialize 'number' to " + typeFromHandle.Name);
		}
	}

	private static bool TryReadMetaJson(this ref Utf8JsonReader reader, JsonSerializerOptions options, out LauncherJsonSettings.MetaJson? metaJson)
	{
		Utf8JsonReader reader2 = reader;
		metaJson = JsonSerializer.Deserialize<LauncherJsonSettings.MetaJson>(ref reader2, options);
		if (metaJson != null && metaJson.Content != null)
		{
			reader = reader2;
			return true;
		}
		metaJson = null;
		return false;
	}

	private static T? ReadMetaObject<T>(LauncherJsonSettings.MetaJson metaJson, JsonSerializerOptions options)
	{
		if (metaJson.Content is JsonElement jsonElement)
		{
			if (metaJson.MetaType == "___Map___")
			{
				return DeserializeMap<T>(jsonElement, LauncherJsonSettings.JsonOptions);
			}
			if (metaJson.MetaType == "___Set___")
			{
				return DeserializeSet<T>(jsonElement, LauncherJsonSettings.JsonOptions);
			}
		}
		return default;
	}

	private static T? DeserializeMap<T>(JsonElement mapElement, JsonSerializerOptions options)
	{
		Type typeFromHandle = typeof(T);
		if (LauncherJsonSettings.IsGenericDictionary(typeFromHandle))
		{
			return (T)DeserializeDictionary(mapElement, typeFromHandle, options);
		}
		throw new JsonException("Failed to deserialize JSON to " + typeof(T).Name + ".");
	}

	private static object? DeserializeDictionary(JsonElement mapElement, Type dictType, JsonSerializerOptions options)
	{
		switch (mapElement.ValueKind)
		{
		case JsonValueKind.Object:
			return mapElement.Deserialize(dictType, options);
		case JsonValueKind.Array:
		{
			object obj = JsonSerializer.Deserialize("{}", dictType, options);
			if (!(obj is IDictionary dictionary))
			{
				throw new JsonException("Failed to create dictionary for " + dictType.Name + ".");
			}
			JsonSerializerOptions options2 = LauncherJsonSettings.CreateOptionsWithMarkerConverters(options);
			var (type, type2) = GetDictionaryGenericArguments(dictType);
			{
				foreach (JsonElement item in mapElement.EnumerateArray())
				{
					if (item.ValueKind != JsonValueKind.Array || item.GetArrayLength() != 2)
					{
						throw new JsonException($"Expected KeyValuePair array, got {item.ValueKind}");
					}
					JsonElement element = item[0];
					JsonElement element2 = item[1];
					object obj2 = DeserializeElement(element, type, options2);
					object value = DeserializeElement(element2, type2, options2);
					if (obj2 == null)
					{
						throw new JsonException($"Failed to deserialize JSON :{element.GetRawText()} to Dictionary Key: {type}.");
					}
					dictionary.Add(obj2, value);
				}
				return obj;
			}
		}
		default:
			throw new JsonException($"Expected JSON object or array, got {mapElement.ValueKind}");
		}
	}

	private static object? DeserializeElement(JsonElement element, Type type, JsonSerializerOptions options)
	{
		if (element.ValueKind == JsonValueKind.Object && element.TryGetProperty("___MetaType___", out var value))
		{
			string text = value.GetString();
			if (text == "___Set___" && element.TryGetProperty("Content", out var value2) && LauncherJsonSettings.IsGenericHashSet(type))
			{
				return value2.Deserialize(type, options);
			}
			if (text == "___Map___" && element.TryGetProperty("Content", out var value3) && LauncherJsonSettings.IsGenericDictionary(type))
			{
				return DeserializeDictionary(value3, type, options);
			}
		}
		return element.Deserialize(type, options);
	}

	private static T? DeserializeSet<T>(JsonElement setElement, JsonSerializerOptions options)
	{
		if (LauncherJsonSettings.IsGenericHashSet(typeof(T)))
		{
			JsonSerializerOptions options2 = LauncherJsonSettings.CreateOptionsWithMarkerConverters(options);
			return setElement.Deserialize<T>(options2);
		}
		throw new JsonException("Failed to deserialize JSON to " + typeof(T).Name + ".");
	}

	private static (Type Key, Type Value) GetDictionaryGenericArguments(Type type)
	{
		Type[] genericArguments = type.GetGenericArguments();
		if (genericArguments.Length == 2)
		{
			return (Key: genericArguments[0], Value: genericArguments[1]);
		}
		throw new JsonException("Failed to get Dictionary generic arguments for " + type.Name + ".");
	}
}
