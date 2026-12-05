using System;

namespace Aki.TDConfigMgr.Quest;

public static class EStatisticsEventTypeExtensions
{
	public static string ToEnumString(this EStatisticsEventType value)
	{
		return value switch
		{
			EStatisticsEventType.Collect => "Collect", 
			EStatisticsEventType.UseSkill => "UseSkill", 
			EStatisticsEventType.UseSkillNew => "UseSkillNew", 
			EStatisticsEventType.PlayerTriggerMotion => "PlayerTriggerMotion", 
			EStatisticsEventType.Timer => "Timer", 
			EStatisticsEventType.MonsterPoint => "MonsterPoint", 
			EStatisticsEventType.MonsterRemainingHealth => "MonsterRemainingHealth", 
			EStatisticsEventType.MonsterHealthScore => "MonsterHealthScore", 
			EStatisticsEventType.PlayerHit => "PlayerHit", 
			EStatisticsEventType.MechaTrackScore => "MechaTrackScore", 
			_ => value.ToString(), 
		};
	}

	public static EStatisticsEventType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EStatisticsEventType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EStatisticsEventType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EStatisticsEventType.Collect;
			return false;
		}
		switch (name)
		{
		case "Collect":
			value = EStatisticsEventType.Collect;
			return true;
		case "UseSkill":
			value = EStatisticsEventType.UseSkill;
			return true;
		case "UseSkillNew":
			value = EStatisticsEventType.UseSkillNew;
			return true;
		case "PlayerTriggerMotion":
			value = EStatisticsEventType.PlayerTriggerMotion;
			return true;
		case "Timer":
			value = EStatisticsEventType.Timer;
			return true;
		case "MonsterPoint":
			value = EStatisticsEventType.MonsterPoint;
			return true;
		case "MonsterRemainingHealth":
			value = EStatisticsEventType.MonsterRemainingHealth;
			return true;
		case "MonsterHealthScore":
			value = EStatisticsEventType.MonsterHealthScore;
			return true;
		case "PlayerHit":
			value = EStatisticsEventType.PlayerHit;
			return true;
		case "MechaTrackScore":
			value = EStatisticsEventType.MechaTrackScore;
			return true;
		default:
			value = EStatisticsEventType.Collect;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[10] { "Collect", "UseSkill", "UseSkillNew", "PlayerTriggerMotion", "Timer", "MonsterPoint", "MonsterRemainingHealth", "MonsterHealthScore", "PlayerHit", "MechaTrackScore" };
	}

	public static EStatisticsEventType[] GetValues()
	{
		return new EStatisticsEventType[10]
		{
			EStatisticsEventType.Collect,
			EStatisticsEventType.UseSkill,
			EStatisticsEventType.UseSkillNew,
			EStatisticsEventType.PlayerTriggerMotion,
			EStatisticsEventType.Timer,
			EStatisticsEventType.MonsterPoint,
			EStatisticsEventType.MonsterRemainingHealth,
			EStatisticsEventType.MonsterHealthScore,
			EStatisticsEventType.PlayerHit,
			EStatisticsEventType.MechaTrackScore
		};
	}

	public static string[] GetNames()
	{
		return new string[10] { "Collect", "UseSkill", "UseSkillNew", "PlayerTriggerMotion", "Timer", "MonsterPoint", "MonsterRemainingHealth", "MonsterHealthScore", "PlayerHit", "MechaTrackScore" };
	}
}
