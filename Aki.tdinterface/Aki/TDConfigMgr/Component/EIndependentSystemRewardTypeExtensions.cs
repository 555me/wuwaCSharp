using System;

namespace Aki.TDConfigMgr.Component;

public static class EIndependentSystemRewardTypeExtensions
{
	public static string ToEnumString(this EIndependentSystemRewardType value)
	{
		if (value == EIndependentSystemRewardType.DarkTide)
		{
			return "DarkTide";
		}
		return value.ToString();
	}

	public static EIndependentSystemRewardType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EIndependentSystemRewardType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EIndependentSystemRewardType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EIndependentSystemRewardType.DarkTide;
			return false;
		}
		if (name == "DarkTide")
		{
			value = EIndependentSystemRewardType.DarkTide;
			return true;
		}
		value = EIndependentSystemRewardType.DarkTide;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "DarkTide" };
	}

	public static EIndependentSystemRewardType[] GetValues()
	{
		return new EIndependentSystemRewardType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "DarkTide" };
	}
}
