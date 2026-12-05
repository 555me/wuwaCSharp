using System;

namespace Aki.TDConfigMgr.Action;

public static class EUnlockSystemItemTypeExtensions
{
	public static string ToEnumString(this EUnlockSystemItemType value)
	{
		return value switch
		{
			EUnlockSystemItemType.CookSystem => "CookSystem", 
			EUnlockSystemItemType.AtlasSystem => "AtlasSystem", 
			EUnlockSystemItemType.AchievementSystem => "AchievementSystem", 
			EUnlockSystemItemType.PhotoMemoryCollect => "MemoirsSystem", 
			EUnlockSystemItemType.DangoCollect => "DangoCollect", 
			_ => value.ToString(), 
		};
	}

	public static EUnlockSystemItemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EUnlockSystemItemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EUnlockSystemItemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EUnlockSystemItemType.CookSystem;
			return false;
		}
		switch (name)
		{
		case "CookSystem":
			value = EUnlockSystemItemType.CookSystem;
			return true;
		case "AtlasSystem":
			value = EUnlockSystemItemType.AtlasSystem;
			return true;
		case "AchievementSystem":
			value = EUnlockSystemItemType.AchievementSystem;
			return true;
		case "MemoirsSystem":
			value = EUnlockSystemItemType.PhotoMemoryCollect;
			return true;
		case "DangoCollect":
			value = EUnlockSystemItemType.DangoCollect;
			return true;
		default:
			value = EUnlockSystemItemType.CookSystem;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "CookSystem", "AtlasSystem", "AchievementSystem", "MemoirsSystem", "DangoCollect" };
	}

	public static EUnlockSystemItemType[] GetValues()
	{
		return new EUnlockSystemItemType[5]
		{
			EUnlockSystemItemType.CookSystem,
			EUnlockSystemItemType.AtlasSystem,
			EUnlockSystemItemType.AchievementSystem,
			EUnlockSystemItemType.PhotoMemoryCollect,
			EUnlockSystemItemType.DangoCollect
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "CookSystem", "AtlasSystem", "AchievementSystem", "PhotoMemoryCollect", "DangoCollect" };
	}
}
