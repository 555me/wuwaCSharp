using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace CSharpScript.Game.Common.LocalStorageJson;

public static class LocalStorageJsonDecoder
{
	private const NumberStyles BigIntNumberStyles = NumberStyles.Integer;

	private static ReadOnlySpan<byte> UndefinedUtf8 => "___undefined___"u8;

	private static ReadOnlySpan<byte> NaNUtf8 => "___NaN___"u8;

	private static ReadOnlySpan<byte> InfinityUtf8 => "___Infinity___"u8;

	private static ReadOnlySpan<byte> InfinityNegativeUtf8 => "___-Infinity___"u8;

	private static ReadOnlySpan<byte> BooleanTrueUtf8 => "___1B___"u8;

	private static ReadOnlySpan<byte> BooleanFalseUtf8 => "___0B___"u8;

	private static ReadOnlySpan<byte> BigIntMarkerUtf8 => "___BI___"u8;

	private static ReadOnlySpan<char> BigIntMarkerChars => "___BI___";

	private static ReadOnlySpan<byte> MetaTypePropertyNameUtf8 => "___MetaType___"u8;

	private static ReadOnlySpan<byte> ContentPropertyNameUtf8 => "Content"u8;

	private static ReadOnlySpan<byte> MetaMapValueUtf8 => "___Map___"u8;

	private static ReadOnlySpan<byte> MetaSetValueUtf8 => "___Set___"u8;

	public static T? Decode<T>(ref Utf8JsonReader reader, JsonSerializerOptions options)
	{
		Type targetType = LocalStorageJsonContext.UnwrapNullable(typeof(T));
		return reader.TokenType switch
		{
			JsonTokenType.Null => default, 
			JsonTokenType.String => DecodeStringPayload<T>(ref reader, targetType), 
			JsonTokenType.StartObject => DecodeObjectPayload<T>(ref reader, targetType, options), 
			JsonTokenType.Number => DecodeNumberPayload<T>(ref reader, targetType), 
			_ => JsonSerializer.Deserialize<T>(ref reader, LocalStorageJsonContext.InternalJsonOptions), 
		};
	}

	private static T? DecodeStringPayload<T>(ref Utf8JsonReader reader, Type targetType)
	{
		if (reader.ValueTextEquals(UndefinedUtf8))
		{
			return default;
		}
		if (reader.ValueTextEquals(NaNUtf8))
		{
			return CastFloating<T>(double.NaN, targetType);
		}
		if (reader.ValueTextEquals(InfinityUtf8))
		{
			return CastFloating<T>(double.PositiveInfinity, targetType);
		}
		if (reader.ValueTextEquals(InfinityNegativeUtf8))
		{
			return CastFloating<T>(double.NegativeInfinity, targetType);
		}
		if (reader.ValueTextEquals(BooleanTrueUtf8))
		{
			return CastBoolean<T>(b: true, targetType);
		}
		if (reader.ValueTextEquals(BooleanFalseUtf8))
		{
			return CastBoolean<T>(b: false, targetType);
		}
		string text = reader.GetString();
		if (text == null)
		{
			return default;
		}
		if (text.EndsWith(BigIntMarkerChars, StringComparison.Ordinal))
		{
			return CastBigInt<T>(text.AsSpan(0, text.Length - BigIntMarkerChars.Length), targetType);
		}
		if (targetType == typeof(string))
		{
			return (T)(object)text;
		}
		return JsonSerializer.Deserialize<T>("\"" + text + "\"", LocalStorageJsonContext.InternalJsonOptions);
	}

	private static T? DecodeNumberPayload<T>(ref Utf8JsonReader reader, Type targetType)
	{
		if (targetType == typeof(bool))
		{
			bool source = reader.GetDecimal() != 0m;
			if (!(typeof(T) != targetType))
			{
				return Unsafe.As<bool, T>(ref source);
			}
			return (T)(object)source;
		}
		return JsonSerializer.Deserialize<T>(ref reader, LocalStorageJsonContext.InternalJsonOptions);
	}

	private static T CastBoolean<T>(bool b, Type targetType)
	{
		if (targetType != typeof(bool))
		{
			throw new JsonException("Cannot convert " + (b ? "___1B___" : "___0B___") + " to " + typeof(T).Name);
		}
		if (!(typeof(T) != targetType))
		{
			return Unsafe.As<bool, T>(ref b);
		}
		return (T)(object)b;
	}

	private static T? CastFloating<T>(double v, Type targetType)
	{
		bool flag = typeof(T) != targetType;
		if (targetType == typeof(double))
		{
			double source = v;
			if (!flag)
			{
				return Unsafe.As<double, T>(ref source);
			}
			return (T)(object)source;
		}
		if (targetType == typeof(float))
		{
			float source2 = (float)v;
			if (!flag)
			{
				return Unsafe.As<float, T>(ref source2);
			}
			return (T)(object)source2;
		}
		throw new JsonException("特殊浮点值无法赋给类型 " + targetType.Name);
	}

	private static T? CastBigInt<T>(ReadOnlySpan<char> num, Type targetType)
	{
		bool flag = typeof(T) != targetType;
		if (targetType == typeof(long) && long.TryParse(num, out var result))
		{
			if (!flag)
			{
				return Unsafe.As<long, T>(ref result);
			}
			return (T)(object)result;
		}
		if (targetType == typeof(ulong) && ulong.TryParse(num, out var result2))
		{
			if (!flag)
			{
				return Unsafe.As<ulong, T>(ref result2);
			}
			return (T)(object)result2;
		}
		if (targetType == typeof(int) && int.TryParse(num, out var result3))
		{
			if (!flag)
			{
				return Unsafe.As<int, T>(ref result3);
			}
			return (T)(object)result3;
		}
		if (targetType == typeof(uint) && uint.TryParse(num, out var result4))
		{
			if (!flag)
			{
				return Unsafe.As<uint, T>(ref result4);
			}
			return (T)(object)result4;
		}
		if (targetType == typeof(short) && short.TryParse(num, out var result5))
		{
			if (!flag)
			{
				return Unsafe.As<short, T>(ref result5);
			}
			return (T)(object)result5;
		}
		if (targetType == typeof(ushort) && ushort.TryParse(num, out var result6))
		{
			if (!flag)
			{
				return Unsafe.As<ushort, T>(ref result6);
			}
			return (T)(object)result6;
		}
		if (targetType == typeof(byte) && byte.TryParse(num, out var result7))
		{
			if (!flag)
			{
				return Unsafe.As<byte, T>(ref result7);
			}
			return (T)(object)result7;
		}
		if (targetType == typeof(sbyte) && sbyte.TryParse(num, out var result8))
		{
			if (!flag)
			{
				return Unsafe.As<sbyte, T>(ref result8);
			}
			return (T)(object)result8;
		}
		if (targetType == typeof(BigInteger) && BigInteger.TryParse(num, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result9))
		{
			if (!flag)
			{
				return Unsafe.As<BigInteger, T>(ref result9);
			}
			return (T)(object)result9;
		}
		if (BigInteger.TryParse(num, NumberStyles.Integer, CultureInfo.InvariantCulture, out var result10))
		{
			try
			{
				return (T)Convert.ChangeType(result10, targetType);
			}
			catch
			{
			}
		}
		throw new JsonException("BigInt(" + num.ToString() + ") 无法转换到目标类型 " + targetType.Name);
	}

	private static T? DecodeObjectPayload<T>(ref Utf8JsonReader reader, Type targetType, JsonSerializerOptions options)
	{
		using JsonDocument jsonDocument = JsonDocument.ParseValue(ref reader);
		JsonElement rootElement = jsonDocument.RootElement;
		if (rootElement.ValueKind == JsonValueKind.Object && rootElement.TryGetProperty(MetaTypePropertyNameUtf8, out var value) && value.ValueKind == JsonValueKind.String)
		{
			if (!rootElement.TryGetProperty(ContentPropertyNameUtf8, out var value2))
			{
				throw new JsonException("MetaJson 缺少 Content 字段");
			}
			if (value.ValueEquals(MetaMapValueUtf8))
			{
				return DecodeMap<T>(value2, targetType);
			}
			if (value.ValueEquals(MetaSetValueUtf8))
			{
				return DecodeSet<T>(value2, targetType);
			}
		}
		return (T)DeserializeObjectByMembers(rootElement, targetType);
	}

	private static object? DeserializeObjectByMembers(JsonElement root, Type targetType)
	{
		JsonTypeInfo typeInfo = LocalStorageJsonContext.GetTypeInfo(targetType);
		object obj = ((typeInfo.CreateObject != null) ? typeInfo.CreateObject() : RuntimeHelpers.GetUninitializedObject(targetType));
		JsonSerializerOptions nestedJsonOptions = LocalStorageJsonContext.NestedJsonOptions;
		Dictionary<string, JsonPropertyInfo> dictionary = new Dictionary<string, JsonPropertyInfo>(typeInfo.Properties.Count, StringComparer.Ordinal);
		foreach (JsonPropertyInfo property in typeInfo.Properties)
		{
			if (property.Set != null)
			{
				dictionary[property.Name] = property;
			}
		}
		foreach (JsonProperty item in root.EnumerateObject())
		{
			if (dictionary.TryGetValue(item.Name, out var value))
			{
				try
				{
					object arg = item.Value.Deserialize(value.PropertyType, nestedJsonOptions);
					value.Set(obj, arg);
				}
				catch
				{
				}
			}
		}
		return obj;
	}

	private static T? DecodeMap<T>(JsonElement contentArray, Type targetType)
	{
		if (!LocalStorageJsonContext.IsDictionaryType(targetType))
		{
			throw new JsonException("目标类型 " + targetType.Name + " 不是 Dictionary，但 JSON 是 Map MetaJson");
		}
		if (contentArray.ValueKind != JsonValueKind.Array)
		{
			throw new JsonException("Map.Content 不是数组");
		}
		Type[] genericArguments = targetType.GetGenericArguments();
		Type type = genericArguments[0];
		Type type2 = genericArguments[1];
		JsonSerializerOptions nestedSerializerOptions = LocalStorageJsonContext.GetNestedSerializerOptions(type);
		JsonSerializerOptions nestedSerializerOptions2 = LocalStorageJsonContext.GetNestedSerializerOptions(type2);
		if (LocalStorageJsonMapDecoder.TryDecode<T>(contentArray, targetType, nestedSerializerOptions, nestedSerializerOptions2, out T result))
		{
			return result;
		}
		IDictionary dictionary = (IDictionary)Activator.CreateInstance(typeof(Dictionary<, >).MakeGenericType(type, type2));
		foreach (JsonElement item in contentArray.EnumerateArray())
		{
			if (item.ValueKind != JsonValueKind.Array)
			{
				throw new JsonException("Map.Content 元素不是 [k,v] 数组");
			}
			using JsonElement.ArrayEnumerator arrayEnumerator2 = item.EnumerateArray().GetEnumerator();
			if (!arrayEnumerator2.MoveNext())
			{
				throw new JsonException("Map.Content 元素缺少 key");
			}
			object obj = arrayEnumerator2.Current.Deserialize(type, nestedSerializerOptions);
			if (!arrayEnumerator2.MoveNext())
			{
				throw new JsonException("Map.Content 元素缺少 value");
			}
			object value = arrayEnumerator2.Current.Deserialize(type2, nestedSerializerOptions2);
			if (obj != null)
			{
				dictionary[obj] = value;
			}
		}
		return (T)dictionary;
	}

	private static T? DecodeSet<T>(JsonElement contentArray, Type targetType)
	{
		if (!LocalStorageJsonContext.IsSetType(targetType))
		{
			throw new JsonException("目标类型 " + targetType.Name + " 不是 HashSet，但 JSON 是 Set MetaJson");
		}
		if (contentArray.ValueKind != JsonValueKind.Array)
		{
			throw new JsonException("Set.Content 不是数组");
		}
		JsonSerializerOptions nestedSerializerOptions = LocalStorageJsonContext.GetNestedSerializerOptions(targetType.GetGenericArguments()[0]);
		if (LocalStorageJsonSetDecoder.TryDecode<T>(contentArray, targetType, nestedSerializerOptions, out T result))
		{
			return result;
		}
		return contentArray.Deserialize<T>(LocalStorageJsonContext.InternalJsonOptions);
	}
}
