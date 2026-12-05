using System;
using System.Buffers.Text;
using System.Collections;
using System.Globalization;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization.Metadata;

namespace CSharpScript.Game.Common.LocalStorageJson;

public static class LocalStorageJsonEncoder
{
	private const int LongUtf8BufferSize = 32;

	private const int UlongUtf8BufferSize = 32;

	private const int BigIntegerCharBufferSize = 64;

	private static ReadOnlySpan<byte> BigIntMarkerUtf8 => "___BI___"u8;

	private static ReadOnlySpan<byte> MetaTypePropertyNameUtf8 => "___MetaType___"u8;

	private static ReadOnlySpan<byte> ContentPropertyNameUtf8 => "Content"u8;

	private static ReadOnlySpan<byte> MetaMapValueUtf8 => "___Map___"u8;

	private static ReadOnlySpan<byte> MetaSetValueUtf8 => "___Set___"u8;

	private static ReadOnlySpan<char> BigIntMarkerChars => "___BI___";

	public static void Encode<T>(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		Type type = (typeof(T).IsValueType ? LocalStorageJsonContext.UnwrapNullable(typeof(T)) : LocalStorageJsonContext.UnwrapNullable(value.GetType()));
		if (LocalStorageJsonContext.IsScalarType(type))
		{
			WriteScalar(writer, value, type);
		}
		else if (LocalStorageJsonContext.IsDictionaryType(type))
		{
			WriteAsMap(writer, (IDictionary)(object)value, type);
		}
		else if (LocalStorageJsonContext.IsSetType(type))
		{
			WriteAsSet(writer, (IEnumerable)(object)value, type);
		}
		else if (value is IEnumerable && !(value is string))
		{
			WriteAsArray(writer, (IEnumerable)(object)value, type);
		}
		else
		{
			WriteAsObject(writer, value, type);
		}
	}

	private static void WriteAsObject(Utf8JsonWriter writer, object value, Type runtimeType)
	{
		writer.WriteStartObject();
		JsonTypeInfo typeInfo = LocalStorageJsonContext.GetTypeInfo(runtimeType);
		JsonSerializerOptions nestedJsonOptions = LocalStorageJsonContext.NestedJsonOptions;
		foreach (JsonPropertyInfo property in typeInfo.Properties)
		{
			if (property.Get != null)
			{
				object obj;
				try
				{
					obj = property.Get(value);
				}
				catch
				{
					continue;
				}
				if ((property.ShouldSerialize == null || property.ShouldSerialize(value, obj)) && obj != null)
				{
					writer.WritePropertyName(property.Name);
					JsonSerializer.Serialize(writer, obj, property.PropertyType, nestedJsonOptions);
				}
			}
		}
		writer.WriteEndObject();
	}

	private static void WriteScalar(Utf8JsonWriter writer, object value, Type runtimeType)
	{
		if (!(value is bool flag))
		{
			if (!(value is long value2))
			{
				if (!(value is ulong value3))
				{
					if (!(value is BigInteger value4))
					{
						if (!(value is float num))
						{
							if (value is double num2)
							{
								if (double.IsNaN(num2))
								{
									writer.WriteStringValue("___NaN___");
								}
								else if (double.IsPositiveInfinity(num2))
								{
									writer.WriteStringValue("___Infinity___");
								}
								else if (double.IsNegativeInfinity(num2))
								{
									writer.WriteStringValue("___-Infinity___");
								}
								else
								{
									writer.WriteNumberValue(num2);
								}
							}
							else
							{
								JsonSerializer.Serialize(writer, value, runtimeType, LocalStorageJsonContext.InternalJsonOptions);
							}
						}
						else if (float.IsNaN(num))
						{
							writer.WriteStringValue("___NaN___");
						}
						else if (float.IsPositiveInfinity(num))
						{
							writer.WriteStringValue("___Infinity___");
						}
						else if (float.IsNegativeInfinity(num))
						{
							writer.WriteStringValue("___-Infinity___");
						}
						else
						{
							writer.WriteNumberValue(num);
						}
					}
					else
					{
						WriteBigIntegerWithBigIntMarker(writer, value4);
					}
				}
				else
				{
					WriteUlongWithBigIntMarker(writer, value3);
				}
			}
			else
			{
				WriteLongWithBigIntMarker(writer, value2);
			}
		}
		else
		{
			writer.WriteStringValue(flag ? "___1B___" : "___0B___");
		}
	}

	private static void WriteLongWithBigIntMarker(Utf8JsonWriter writer, long value)
	{
		Span<byte> destination = stackalloc byte[32];
		if (Utf8Formatter.TryFormat(value, destination, out var bytesWritten))
		{
			BigIntMarkerUtf8.CopyTo(destination.Slice(bytesWritten));
			writer.WriteStringValue(destination.Slice(0, bytesWritten + BigIntMarkerUtf8.Length));
		}
		else
		{
			writer.WriteStringValue($"{value}{"___BI___"}");
		}
	}

	private static void WriteUlongWithBigIntMarker(Utf8JsonWriter writer, ulong value)
	{
		Span<byte> destination = stackalloc byte[32];
		if (Utf8Formatter.TryFormat(value, destination, out var bytesWritten))
		{
			BigIntMarkerUtf8.CopyTo(destination.Slice(bytesWritten));
			writer.WriteStringValue(destination.Slice(0, bytesWritten + BigIntMarkerUtf8.Length));
		}
		else
		{
			writer.WriteStringValue($"{value}{"___BI___"}");
		}
	}

	private static void WriteBigIntegerWithBigIntMarker(Utf8JsonWriter writer, BigInteger value)
	{
		Span<char> span = stackalloc char[64];
		Span<char> destination = span;
		IFormatProvider invariantCulture = CultureInfo.InvariantCulture;
		if (value.TryFormat(destination, out var charsWritten, default, invariantCulture) && span.Slice(charsWritten).Length >= BigIntMarkerChars.Length)
		{
			BigIntMarkerChars.CopyTo(span.Slice(charsWritten));
			writer.WriteStringValue(span.Slice(0, charsWritten + BigIntMarkerChars.Length));
		}
		else
		{
			writer.WriteStringValue($"{value}{"___BI___"}");
		}
	}

	private static void WriteAsMap(Utf8JsonWriter writer, IDictionary dict, Type runtimeType)
	{
		Type[] genericArguments = runtimeType.GetGenericArguments();
		Type type = genericArguments[0];
		Type type2 = genericArguments[1];
		JsonSerializerOptions nestedSerializerOptions = LocalStorageJsonContext.GetNestedSerializerOptions(type);
		JsonSerializerOptions nestedSerializerOptions2 = LocalStorageJsonContext.GetNestedSerializerOptions(type2);
		writer.WriteStartObject();
		writer.WriteString(MetaTypePropertyNameUtf8, MetaMapValueUtf8);
		writer.WritePropertyName(ContentPropertyNameUtf8);
		writer.WriteStartArray();
		foreach (DictionaryEntry item in dict)
		{
			writer.WriteStartArray();
			JsonSerializer.Serialize(writer, item.Key, type, nestedSerializerOptions);
			JsonSerializer.Serialize(writer, item.Value, type2, nestedSerializerOptions2);
			writer.WriteEndArray();
		}
		writer.WriteEndArray();
		writer.WriteEndObject();
	}

	private static void WriteAsArray(Utf8JsonWriter writer, IEnumerable enumerable, Type runtimeType)
	{
		Type enumerableElementType = GetEnumerableElementType(runtimeType);
		JsonSerializerOptions nestedSerializerOptions = LocalStorageJsonContext.GetNestedSerializerOptions(enumerableElementType);
		writer.WriteStartArray();
		foreach (object item in enumerable)
		{
			JsonSerializer.Serialize(writer, item, enumerableElementType, nestedSerializerOptions);
		}
		writer.WriteEndArray();
	}

	private static void WriteAsSet(Utf8JsonWriter writer, IEnumerable set, Type runtimeType)
	{
		Type type = runtimeType.GetGenericArguments()[0];
		JsonSerializerOptions nestedSerializerOptions = LocalStorageJsonContext.GetNestedSerializerOptions(type);
		writer.WriteStartObject();
		writer.WriteString(MetaTypePropertyNameUtf8, MetaSetValueUtf8);
		writer.WritePropertyName(ContentPropertyNameUtf8);
		writer.WriteStartArray();
		foreach (object item in set)
		{
			JsonSerializer.Serialize(writer, item, type, nestedSerializerOptions);
		}
		writer.WriteEndArray();
		writer.WriteEndObject();
	}

	private static Type GetEnumerableElementType(Type runtimeType)
	{
		if (runtimeType.IsArray)
		{
			return runtimeType.GetElementType() ?? typeof(object);
		}
		if (runtimeType.IsGenericType)
		{
			Type[] genericArguments = runtimeType.GetGenericArguments();
			if (genericArguments.Length == 1)
			{
				return genericArguments[0];
			}
		}
		return typeof(object);
	}
}
