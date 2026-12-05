using System;

namespace Aki.TDConfigMgr.Action;

public static class EHighlightExploreSkillIconTypeExtensions
{
	public static string ToEnumString(this EHighlightExploreSkillIconType value)
	{
		return value switch
		{
			EHighlightExploreSkillIconType.Show => "Show", 
			EHighlightExploreSkillIconType.Hide => "Hide", 
			EHighlightExploreSkillIconType.ToggleAndHighlightItem => "ToggleAndHighlightItem", 
			_ => value.ToString(), 
		};
	}

	public static EHighlightExploreSkillIconType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EHighlightExploreSkillIconType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EHighlightExploreSkillIconType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EHighlightExploreSkillIconType.Show;
			return false;
		}
		switch (name)
		{
		case "Show":
			value = EHighlightExploreSkillIconType.Show;
			return true;
		case "Hide":
			value = EHighlightExploreSkillIconType.Hide;
			return true;
		case "ToggleAndHighlightItem":
			value = EHighlightExploreSkillIconType.ToggleAndHighlightItem;
			return true;
		default:
			value = EHighlightExploreSkillIconType.Show;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Show", "Hide", "ToggleAndHighlightItem" };
	}

	public static EHighlightExploreSkillIconType[] GetValues()
	{
		return new EHighlightExploreSkillIconType[3]
		{
			EHighlightExploreSkillIconType.Show,
			EHighlightExploreSkillIconType.Hide,
			EHighlightExploreSkillIconType.ToggleAndHighlightItem
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Show", "Hide", "ToggleAndHighlightItem" };
	}
}
