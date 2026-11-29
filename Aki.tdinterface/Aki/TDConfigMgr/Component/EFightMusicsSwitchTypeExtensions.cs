using System;

namespace Aki.TDConfigMgr.Component;

public static class EFightMusicsSwitchTypeExtensions
{
	public static string ToEnumString(this EFightMusicsSwitchType value)
	{
		if (value == EFightMusicsSwitchType.SwitchByTag)
		{
			return "SwitchByTag";
		}
		return value.ToString();
	}

	public static EFightMusicsSwitchType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFightMusicsSwitchType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFightMusicsSwitchType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFightMusicsSwitchType.SwitchByTag;
			return false;
		}
		if (name == "SwitchByTag")
		{
			value = EFightMusicsSwitchType.SwitchByTag;
			return true;
		}
		value = EFightMusicsSwitchType.SwitchByTag;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "SwitchByTag" };
	}

	public static EFightMusicsSwitchType[] GetValues()
	{
		return new EFightMusicsSwitchType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "SwitchByTag" };
	}
}
