using System;

namespace Aki.TDConfigMgr.Quest;

public static class EDarkTideModuleTypeExtensions
{
	public static string ToEnumString(this EDarkTideModuleType value)
	{
		if (value == EDarkTideModuleType.BossEvent)
		{
			return "BossEvent";
		}
		return value.ToString();
	}

	public static EDarkTideModuleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDarkTideModuleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDarkTideModuleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDarkTideModuleType.BossEvent;
			return false;
		}
		if (name == "BossEvent")
		{
			value = EDarkTideModuleType.BossEvent;
			return true;
		}
		value = EDarkTideModuleType.BossEvent;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "BossEvent" };
	}

	public static EDarkTideModuleType[] GetValues()
	{
		return new EDarkTideModuleType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "BossEvent" };
	}
}
