using System;

namespace Aki.TDConfigMgr.Action;

public static class EQuestCommonTipTypeExtensions
{
	public static string ToEnumString(this EQuestCommonTipType value)
	{
		return value switch
		{
			EQuestCommonTipType.Branch => "Branch", 
			EQuestCommonTipType.Role => "Role", 
			EQuestCommonTipType.Guide => "Guide", 
			EQuestCommonTipType.POI => "POI", 
			EQuestCommonTipType.Activity => "Activity", 
			EQuestCommonTipType.Daily => "Daily", 
			EQuestCommonTipType.Tale => "Tale", 
			_ => value.ToString(), 
		};
	}

	public static EQuestCommonTipType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EQuestCommonTipType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EQuestCommonTipType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EQuestCommonTipType.Branch;
			return false;
		}
		switch (name)
		{
		case "Branch":
			value = EQuestCommonTipType.Branch;
			return true;
		case "Role":
			value = EQuestCommonTipType.Role;
			return true;
		case "Guide":
			value = EQuestCommonTipType.Guide;
			return true;
		case "POI":
			value = EQuestCommonTipType.POI;
			return true;
		case "Activity":
			value = EQuestCommonTipType.Activity;
			return true;
		case "Daily":
			value = EQuestCommonTipType.Daily;
			return true;
		case "Tale":
			value = EQuestCommonTipType.Tale;
			return true;
		default:
			value = EQuestCommonTipType.Branch;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[7] { "Branch", "Role", "Guide", "POI", "Activity", "Daily", "Tale" };
	}

	public static EQuestCommonTipType[] GetValues()
	{
		return new EQuestCommonTipType[7]
		{
			EQuestCommonTipType.Branch,
			EQuestCommonTipType.Role,
			EQuestCommonTipType.Guide,
			EQuestCommonTipType.POI,
			EQuestCommonTipType.Activity,
			EQuestCommonTipType.Daily,
			EQuestCommonTipType.Tale
		};
	}

	public static string[] GetNames()
	{
		return new string[7] { "Branch", "Role", "Guide", "POI", "Activity", "Daily", "Tale" };
	}
}
