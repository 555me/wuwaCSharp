using System;

namespace Aki.TDConfigMgr.Action;

public static class ELiveInteractDanmakuTriggerTypeExtensions
{
	public static string ToEnumString(this ELiveInteractDanmakuTriggerType value)
	{
		return value switch
		{
			ELiveInteractDanmakuTriggerType.SkillGenre => "SkillGenre", 
			ELiveInteractDanmakuTriggerType.SkillId => "SkillId", 
			ELiveInteractDanmakuTriggerType.BattleEvent => "BattleEvent", 
			_ => value.ToString(), 
		};
	}

	public static ELiveInteractDanmakuTriggerType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELiveInteractDanmakuTriggerType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELiveInteractDanmakuTriggerType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELiveInteractDanmakuTriggerType.SkillGenre;
			return false;
		}
		switch (name)
		{
		case "SkillGenre":
			value = ELiveInteractDanmakuTriggerType.SkillGenre;
			return true;
		case "SkillId":
			value = ELiveInteractDanmakuTriggerType.SkillId;
			return true;
		case "BattleEvent":
			value = ELiveInteractDanmakuTriggerType.BattleEvent;
			return true;
		default:
			value = ELiveInteractDanmakuTriggerType.SkillGenre;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "SkillGenre", "SkillId", "BattleEvent" };
	}

	public static ELiveInteractDanmakuTriggerType[] GetValues()
	{
		return new ELiveInteractDanmakuTriggerType[3]
		{
			ELiveInteractDanmakuTriggerType.SkillGenre,
			ELiveInteractDanmakuTriggerType.SkillId,
			ELiveInteractDanmakuTriggerType.BattleEvent
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "SkillGenre", "SkillId", "BattleEvent" };
	}
}
