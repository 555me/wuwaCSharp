using System;

namespace Aki.TDConfigMgr.Action;

public static class EFadeBackgroundUiPrefabTypeExtensions
{
	public static string ToEnumString(this EFadeBackgroundUiPrefabType value)
	{
		if (value == EFadeBackgroundUiPrefabType.BlackScreenWhiteText)
		{
			return "BlackScreenWhiteText";
		}
		return value.ToString();
	}

	public static EFadeBackgroundUiPrefabType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFadeBackgroundUiPrefabType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFadeBackgroundUiPrefabType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFadeBackgroundUiPrefabType.BlackScreenWhiteText;
			return false;
		}
		if (name == "BlackScreenWhiteText")
		{
			value = EFadeBackgroundUiPrefabType.BlackScreenWhiteText;
			return true;
		}
		value = EFadeBackgroundUiPrefabType.BlackScreenWhiteText;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "BlackScreenWhiteText" };
	}

	public static EFadeBackgroundUiPrefabType[] GetValues()
	{
		return new EFadeBackgroundUiPrefabType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "BlackScreenWhiteText" };
	}
}
