using System;

namespace Aki.TDConfigMgr.Component;

public static class EDynamicLevelPlayTypeExtensions
{
	public static string ToEnumString(this EDynamicLevelPlayType value)
	{
		if (value == EDynamicLevelPlayType.DarkTide)
		{
			return "DarkTide";
		}
		return value.ToString();
	}

	public static EDynamicLevelPlayType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDynamicLevelPlayType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDynamicLevelPlayType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDynamicLevelPlayType.DarkTide;
			return false;
		}
		if (name == "DarkTide")
		{
			value = EDynamicLevelPlayType.DarkTide;
			return true;
		}
		value = EDynamicLevelPlayType.DarkTide;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "DarkTide" };
	}

	public static EDynamicLevelPlayType[] GetValues()
	{
		return new EDynamicLevelPlayType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "DarkTide" };
	}
}
