using System;
using System.Collections;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using CSharpScript.Core.Common;

namespace CSharpScript.Core.Define.TdConfigExtensions;

public static class RpcArgUtils
{
	public static T To<T>(object? value) where T : notnull
	{
		if (value == null || IsJsonNull(value))
		{
			throw new ArgumentException("RpcArgUtils.To<" + typeof(T).Name + ">: 需要非空参数,实际为 null");
		}
		return Decode<T>(value) ?? throw new ArgumentException("RpcArgUtils.To<" + typeof(T).Name + ">: 解析结果为 null");
	}

	public static T? ToNullable<T>(object? value)
	{
		if (value == null || IsJsonNull(value))
		{
			return default;
		}
		return Decode<T>(value);
	}

	private static T? Decode<T>(object value)
	{
		if (value is T)
		{
			return (T)value;
		}
		if (!(value is JsonElement element))
		{
			if (value == null)
			{
				return default;
			}
			if (TryConvert<T>(value, out T result))
			{
				return result;
			}
			throw new ArgumentException($"RpcArgUtils.To<{typeof(T).Name}>: 需要 {typeof(T).Name},实际为 {value.GetType().Name}");
		}
		return element.Deserialize<T>(JsonSettings.DecodeOptions);
	}

	private static bool IsJsonNull(object? value)
	{
		if (value is JsonElement { ValueKind: var valueKind } && (valueKind == JsonValueKind.Undefined || valueKind == JsonValueKind.Null))
		{
			return true;
		}
		return false;
	}

	private static bool TryConvert<T>(object value, out T? result)
	{
		Type type = Nullable.GetUnderlyingType(typeof(T)) ?? typeof(T);
		try
		{
			if (type.IsEnum)
			{
				result = (T)Enum.ToObject(type, value);
				return true;
			}
			if (value is IConvertible && typeof(IConvertible).IsAssignableFrom(type))
			{
				result = (T)Convert.ChangeType(value, type);
				return true;
			}
		}
		catch
		{
		}
		result = default;
		return false;
	}

	public static OneOf<T1, T2> ToOneOf<T1, T2>(object? value)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		if (value == null || IsJsonNull(value))
		{
			throw new ArgumentException($"RpcArgUtils.ToOneOf<{typeof(T1).Name},{typeof(T2).Name}>: 需要非空参数,实际为 null");
		}
		return DecodeOneOf<T1, T2>(value);
	}

	public static Nullable ToOneOfNullable<T1, T2>(object? value)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		if (value == null || IsJsonNull(value))
		{
			return null;
		}
		return DecodeOneOf<T1, T2>(value);
	}

	private static OneOf<T1, T2> DecodeOneOf<T1, T2>(object value)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (value is OneOf<T1, T2>)
		{
			return (OneOf<T1, T2>)value;
		}
		if (!(value is T1 val))
		{
			if (!(value is T2 val2))
			{
				if (value is JsonElement element)
				{
					return FromJsonElement<T1, T2>(element);
				}
				throw new ArgumentException($"RpcArgUtils.DecodeOneOf<{typeof(T1).Name},{typeof(T2).Name}>: 无法转换 {value.GetType().Name}");
			}
			return OneOf<T1, T2>.op_Implicit(val2);
		}
		return OneOf<T1, T2>.op_Implicit(val);
	}

	private static OneOf<T1, T2> FromJsonElement<T1, T2>(JsonElement element)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		bool flag = KindMatches(typeof(T1), element.ValueKind);
		bool flag2 = KindMatches(typeof(T2), element.ValueKind);
		if (flag && !flag2)
		{
			return new OneOf<T1, T2>(element.Deserialize<T1>(JsonSettings.DecodeOptions));
		}
		if (flag2 && !flag)
		{
			return new OneOf<T1, T2>(element.Deserialize<T2>(JsonSettings.DecodeOptions));
		}
		try
		{
			T1 val = element.Deserialize<T1>(JsonSettings.DecodeOptions);
			if (val != null)
			{
				return new OneOf<T1, T2>(val);
			}
		}
		catch
		{
		}
		try
		{
			T2 val2 = element.Deserialize<T2>(JsonSettings.DecodeOptions);
			if (val2 != null)
			{
				return new OneOf<T1, T2>(val2);
			}
		}
		catch
		{
		}
		throw new ArgumentException($"RpcArgUtils.FromJsonElement<{typeof(T1).Name},{typeof(T2).Name}>: JSON 形态 {element.ValueKind} 无法解析为任一分支");
	}

	private static bool KindMatches(Type type, JsonValueKind kind)
	{
		Type type2 = Nullable.GetUnderlyingType(type) ?? type;
		if (type2 == typeof(string))
		{
			return kind == JsonValueKind.String;
		}
		if (IsBase64Bytes(type2))
		{
			return kind == JsonValueKind.String;
		}
		if (IsDictionary(type2))
		{
			return kind == JsonValueKind.Object;
		}
		if (typeof(IEnumerable).IsAssignableFrom(type2))
		{
			return kind == JsonValueKind.Array;
		}
		if (type2 == typeof(bool))
		{
			if (kind - 5 <= JsonValueKind.Object)
			{
				return true;
			}
			return false;
		}
		if (type2.IsEnum)
		{
			bool flag = Attribute.IsDefined(type2, typeof(EnumExtensionsAttribute)) && Attribute.IsDefined(type2, typeof(JsonConverterAttribute));
			return (int)kind == (flag ? 3 : 4);
		}
		if (type2.IsPrimitive || type2 == typeof(decimal))
		{
			return kind == JsonValueKind.Number;
		}
		return kind == JsonValueKind.Object;
	}

	private static bool IsBase64Bytes(Type t)
	{
		if (!(t == typeof(byte[])) && !(t == typeof(Memory<byte>)))
		{
			return t == typeof(ReadOnlyMemory<byte>);
		}
		return true;
	}

	private static bool IsDictionary(Type t)
	{
		if (typeof(IDictionary).IsAssignableFrom(t))
		{
			return true;
		}
		if (IsDictionaryGenericInterface(t))
		{
			return true;
		}
		Type[] interfaces = t.GetInterfaces();
		for (int i = 0; i < interfaces.Length; i++)
		{
			if (IsDictionaryGenericInterface(interfaces[i]))
			{
				return true;
			}
		}
		return false;
	}

	private static bool IsDictionaryGenericInterface(Type i)
	{
		if (!i.IsGenericType)
		{
			return false;
		}
		Type genericTypeDefinition = i.GetGenericTypeDefinition();
		if (!(genericTypeDefinition == typeof(IDictionary<, >)))
		{
			return genericTypeDefinition == typeof(IReadOnlyDictionary<, >);
		}
		return true;
	}
}
