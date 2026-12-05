using System;

namespace Aki.TDConfigMgr.Action;

public static class ETimeScaleTypeExtensions
{
	public static string ToEnumString(this ETimeScaleType value)
	{
		if (value == ETimeScaleType.Global)
		{
			return "Global";
		}
		return value.ToString();
	}

	public static ETimeScaleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETimeScaleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETimeScaleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETimeScaleType.Global;
			return false;
		}
		if (name == "Global")
		{
			value = ETimeScaleType.Global;
			return true;
		}
		value = ETimeScaleType.Global;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Global" };
	}

	public static ETimeScaleType[] GetValues()
	{
		return new ETimeScaleType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Global" };
	}
}
