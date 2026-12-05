using System;

namespace Aki.TDConfigMgr.Action;

public static class ESetBattleStateTypeExtensions
{
	public static string ToEnumString(this ESetBattleStateType value)
	{
		return value switch
		{
			ESetBattleStateType.SetBattleTag => "SetBattleTag", 
			ESetBattleStateType.NotifyMonsterPerception => "NotifyMonsterPerception", 
			ESetBattleStateType.NotifyMonsterPlayStandbyTags => "NotifyMonsterPlayStandbyTags", 
			_ => value.ToString(), 
		};
	}

	public static ESetBattleStateType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESetBattleStateType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESetBattleStateType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESetBattleStateType.SetBattleTag;
			return false;
		}
		switch (name)
		{
		case "SetBattleTag":
			value = ESetBattleStateType.SetBattleTag;
			return true;
		case "NotifyMonsterPerception":
			value = ESetBattleStateType.NotifyMonsterPerception;
			return true;
		case "NotifyMonsterPlayStandbyTags":
			value = ESetBattleStateType.NotifyMonsterPlayStandbyTags;
			return true;
		default:
			value = ESetBattleStateType.SetBattleTag;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "SetBattleTag", "NotifyMonsterPerception", "NotifyMonsterPlayStandbyTags" };
	}

	public static ESetBattleStateType[] GetValues()
	{
		return new ESetBattleStateType[3]
		{
			ESetBattleStateType.SetBattleTag,
			ESetBattleStateType.NotifyMonsterPerception,
			ESetBattleStateType.NotifyMonsterPlayStandbyTags
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "SetBattleTag", "NotifyMonsterPerception", "NotifyMonsterPlayStandbyTags" };
	}
}
