using System;

namespace Aki.TDConfigMgr.Quest;

public static class EInformationViewTypeExtensions
{
	public static string ToEnumString(this EInformationViewType value)
	{
		return value switch
		{
			EInformationViewType.LevelPlay => "LevelPlay", 
			EInformationViewType.BossRushBuffInfo => "BossRushBuffInfo", 
			EInformationViewType.DangoAbyss => "DangoAbyss", 
			_ => value.ToString(), 
		};
	}

	public static EInformationViewType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EInformationViewType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EInformationViewType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EInformationViewType.LevelPlay;
			return false;
		}
		switch (name)
		{
		case "LevelPlay":
			value = EInformationViewType.LevelPlay;
			return true;
		case "BossRushBuffInfo":
			value = EInformationViewType.BossRushBuffInfo;
			return true;
		case "DangoAbyss":
			value = EInformationViewType.DangoAbyss;
			return true;
		default:
			value = EInformationViewType.LevelPlay;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "LevelPlay", "BossRushBuffInfo", "DangoAbyss" };
	}

	public static EInformationViewType[] GetValues()
	{
		return new EInformationViewType[3]
		{
			EInformationViewType.LevelPlay,
			EInformationViewType.BossRushBuffInfo,
			EInformationViewType.DangoAbyss
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "LevelPlay", "BossRushBuffInfo", "DangoAbyss" };
	}
}
