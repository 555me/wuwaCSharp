using System;

namespace Aki.TDConfigMgr.Action;

public static class ESpecialCustomLoadingTypeExtensions
{
	public static string ToEnumString(this ESpecialCustomLoadingType value)
	{
		if (value == ESpecialCustomLoadingType.HonamiStory)
		{
			return "HonamiStory";
		}
		return value.ToString();
	}

	public static ESpecialCustomLoadingType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESpecialCustomLoadingType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESpecialCustomLoadingType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESpecialCustomLoadingType.HonamiStory;
			return false;
		}
		if (name == "HonamiStory")
		{
			value = ESpecialCustomLoadingType.HonamiStory;
			return true;
		}
		value = ESpecialCustomLoadingType.HonamiStory;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "HonamiStory" };
	}

	public static ESpecialCustomLoadingType[] GetValues()
	{
		return new ESpecialCustomLoadingType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "HonamiStory" };
	}
}
