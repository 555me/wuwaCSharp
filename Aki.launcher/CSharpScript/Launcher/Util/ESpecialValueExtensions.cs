using System;

namespace CSharpScript.Launcher.Util;

public static class ESpecialValueExtensions
{
	public static string ToEnumString(this ESpecialValue value)
	{
		return value switch
		{
			ESpecialValue.Undefined => "___undefined___", 
			ESpecialValue.NaN => "___NaN___", 
			ESpecialValue.Infinity => "___Infinity___", 
			ESpecialValue.InfinityNegative => "___-Infinity___", 
			ESpecialValue.BigInt => "___BI___", 
			ESpecialValue.BooleanTrue => "___1B___", 
			ESpecialValue.BooleanFalse => "___0B___", 
			_ => value.ToString(), 
		};
	}

	public static ESpecialValue FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESpecialValue 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESpecialValue value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESpecialValue.Undefined;
			return false;
		}
		switch (name)
		{
		case "___undefined___":
			value = ESpecialValue.Undefined;
			return true;
		case "___NaN___":
			value = ESpecialValue.NaN;
			return true;
		case "___Infinity___":
			value = ESpecialValue.Infinity;
			return true;
		case "___-Infinity___":
			value = ESpecialValue.InfinityNegative;
			return true;
		case "___BI___":
			value = ESpecialValue.BigInt;
			return true;
		case "___1B___":
			value = ESpecialValue.BooleanTrue;
			return true;
		case "___0B___":
			value = ESpecialValue.BooleanFalse;
			return true;
		default:
			value = ESpecialValue.Undefined;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[7] { "___undefined___", "___NaN___", "___Infinity___", "___-Infinity___", "___BI___", "___1B___", "___0B___" };
	}

	public static ESpecialValue[] GetValues()
	{
		return new ESpecialValue[7]
		{
			ESpecialValue.Undefined,
			ESpecialValue.NaN,
			ESpecialValue.Infinity,
			ESpecialValue.InfinityNegative,
			ESpecialValue.BigInt,
			ESpecialValue.BooleanTrue,
			ESpecialValue.BooleanFalse
		};
	}

	public static string[] GetNames()
	{
		return new string[7] { "Undefined", "NaN", "Infinity", "InfinityNegative", "BigInt", "BooleanTrue", "BooleanFalse" };
	}
}
