using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace CSharpScript.Launcher.Util.Json;

public static class LauncherJsonWriter
{
	private const long JS_MAX_SAFE_INTEGER = 9007199254740991L;

	public static void Write<T>(Utf8JsonWriter writer, T value, JsonSerializerOptions options)
	{
		if (value == null)
		{
			writer.WriteNullValue();
			return;
		}
		Type typeFromHandle = typeof(T);
		Type type = value.GetType();
		if (LauncherJsonSettings.IsGenericDictionary(type))
		{
			WriteDictionary(writer, value, type);
		}
		else if (LauncherJsonSettings.IsGenericHashSet(type))
		{
			WriteHashSet(writer, value, type);
		}
		else
		{
			WriteScalarValue(writer, value, typeFromHandle);
		}
	}

	private static void WriteScalarValue<T>(Utf8JsonWriter writer, T value, Type type)
	{
		if (value is long)
		{
			long num = (long)((((object)value) is long) ? ((object)value) : null);
			if (num >= -9007199254740991L && num <= 9007199254740991L)
			{
				writer.WriteNumberValue(num);
			}
			else
			{
				writer.WriteStringValue(num + "___BI___");
			}
		}
		else if (!(value is BigInteger))
		{
			if (value is bool)
			{
				bool flag = (bool)((((object)value) is bool) ? ((object)value) : null);
				writer.WriteStringValue(flag ? "___1B___" : "___0B___");
			}
			else if (value is float)
			{
				float num2 = (float)((((object)value) is float) ? ((object)value) : null);
				if (float.IsNaN(num2))
				{
					writer.WriteStringValue("___NaN___");
				}
				else if (float.IsPositiveInfinity(num2))
				{
					writer.WriteStringValue("___Infinity___");
				}
				else if (float.IsNegativeInfinity(num2))
				{
					writer.WriteStringValue("___-Infinity___");
				}
				else
				{
					writer.WriteNumberValue(num2);
				}
			}
			else if (value is double)
			{
				double num3 = (double)((((object)value) is double) ? ((object)value) : null);
				if (double.IsNaN(num3))
				{
					writer.WriteStringValue("___NaN___");
				}
				else if (double.IsPositiveInfinity(num3))
				{
					writer.WriteStringValue("___Infinity___");
				}
				else if (double.IsNegativeInfinity(num3))
				{
					writer.WriteStringValue("___-Infinity___");
				}
				else
				{
					writer.WriteNumberValue(num3);
				}
			}
			else if (value is int)
			{
				int value2 = (int)((((object)value) is int) ? ((object)value) : null);
				writer.WriteNumberValue(value2);
			}
			else if (value is uint)
			{
				uint value3 = (uint)((((object)value) is uint) ? ((object)value) : null);
				writer.WriteNumberValue(value3);
			}
			else if (value is short)
			{
				short value4 = (short)((((object)value) is short) ? ((object)value) : null);
				writer.WriteNumberValue(value4);
			}
			else if (value is ushort)
			{
				ushort value5 = (ushort)((((object)value) is ushort) ? ((object)value) : null);
				writer.WriteNumberValue(value5);
			}
			else if (value is byte)
			{
				byte value6 = (byte)((((object)value) is byte) ? ((object)value) : null);
				writer.WriteNumberValue(value6);
			}
			else if (value is sbyte)
			{
				sbyte value7 = (sbyte)((((object)value) is sbyte) ? ((object)value) : null);
				writer.WriteNumberValue(value7);
			}
			else if (value is ulong)
			{
				ulong value8 = (ulong)((((object)value) is ulong) ? ((object)value) : null);
				writer.WriteNumberValue(value8);
			}
			else if (value is decimal)
			{
				decimal value9 = (decimal)((((object)value) is decimal) ? ((object)value) : null);
				writer.WriteNumberValue(value9);
			}
			else
			{
				JsonSerializer.Serialize(writer, value, type, LauncherJsonSettings.JsonOptions);
			}
		}
		else
		{
			writer.WriteStringValue(((BigInteger)((((object)value) is BigInteger) ? ((object)value) : null)/*cast due to constrained. prefix*/).ToString() + "___BI___");
		}
	}

	private static void WriteDictionary<T>(Utf8JsonWriter writer, T value, Type type)
	{
		if (!(value is IDictionary dictionary))
		{
			throw new JsonException("Failed to serialize Dictionary: " + type.Name + ".");
		}
		(Type Key, Type Value) dictionaryKeyValueTypes = GetDictionaryKeyValueTypes(type);
		Type item = dictionaryKeyValueTypes.Key;
		Type item2 = dictionaryKeyValueTypes.Value;
		JsonSerializerOptions jsonSerializerOptions = LauncherJsonSettings.CreateOptionsWithMarkerConverters(LauncherJsonSettings.JsonOptions);
		if (LauncherJsonSettings.IsGenericDictionary(item2) || LauncherJsonSettings.IsGenericHashSet(item2))
		{
			Type type2 = typeof(LauncherJsonConverter<>).MakeGenericType(item2);
			jsonSerializerOptions.Converters.Add((JsonConverter)Activator.CreateInstance(type2));
		}
		writer.WriteStartObject();
		writer.WriteString("___MetaType___", "___Map___");
		writer.WritePropertyName("Content");
		writer.WriteStartArray();
		foreach (DictionaryEntry item3 in dictionary)
		{
			writer.WriteStartArray();
			JsonSerializer.Serialize(writer, item3.Key, item, jsonSerializerOptions);
			JsonSerializer.Serialize(writer, item3.Value, item2, jsonSerializerOptions);
			writer.WriteEndArray();
		}
		writer.WriteEndArray();
		writer.WriteEndObject();
	}

	private static (Type Key, Type Value) GetDictionaryKeyValueTypes(Type type)
	{
		Type[] interfaces = type.GetInterfaces();
		foreach (Type type2 in interfaces)
		{
			if (type2.IsGenericType && type2.GetGenericTypeDefinition() == typeof(IDictionary<, >))
			{
				Type[] genericArguments = type2.GetGenericArguments();
				return (Key: genericArguments[0], Value: genericArguments[1]);
			}
		}
		Type[] genericArguments2 = type.GetGenericArguments();
		if (genericArguments2.Length == 2)
		{
			return (Key: genericArguments2[0], Value: genericArguments2[1]);
		}
		throw new JsonException("Failed to get Dictionary generic arguments for " + type.Name + ".");
	}

	private static void WriteHashSet<T>(Utf8JsonWriter writer, T value, Type type)
	{
		JsonSerializerOptions options = LauncherJsonSettings.CreateOptionsWithMarkerConverters(LauncherJsonSettings.JsonOptions);
		writer.WriteStartObject();
		writer.WriteString("___MetaType___", "___Set___");
		writer.WritePropertyName("Content");
		JsonSerializer.Serialize(writer, value, type, options);
		writer.WriteEndObject();
	}
}
