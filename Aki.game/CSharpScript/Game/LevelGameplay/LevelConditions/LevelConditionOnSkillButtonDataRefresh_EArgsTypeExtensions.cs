using System;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public static class LevelConditionOnSkillButtonDataRefresh_EArgsTypeExtensions
{
	public static string ToEnumString(this LevelConditionOnSkillButtonDataRefresh.EArgsType value)
	{
		if (value == LevelConditionOnSkillButtonDataRefresh.EArgsType.ActionType)
		{
			return "skillId";
		}
		return value.ToString();
	}

	public static LevelConditionOnSkillButtonDataRefresh.EArgsType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 LevelConditionOnSkillButtonDataRefresh.EArgsType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out LevelConditionOnSkillButtonDataRefresh.EArgsType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = LevelConditionOnSkillButtonDataRefresh.EArgsType.ActionType;
			return false;
		}
		if (name == "skillId")
		{
			value = LevelConditionOnSkillButtonDataRefresh.EArgsType.ActionType;
			return true;
		}
		value = LevelConditionOnSkillButtonDataRefresh.EArgsType.ActionType;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "skillId" };
	}

	public static LevelConditionOnSkillButtonDataRefresh.EArgsType[] GetValues()
	{
		return new LevelConditionOnSkillButtonDataRefresh.EArgsType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "ActionType" };
	}
}
