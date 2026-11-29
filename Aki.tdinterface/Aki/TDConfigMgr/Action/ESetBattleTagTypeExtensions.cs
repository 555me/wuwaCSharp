using System;

namespace Aki.TDConfigMgr.Action;

public static class ESetBattleTagTypeExtensions
{
	public static string ToEnumString(this ESetBattleTagType value)
	{
		return value switch
		{
			ESetBattleTagType.BattleMonsterLanding => "怪物.common.关卡.通信专用.幻象落地开启", 
			ESetBattleTagType.BattleFinalMonsterLanding => "怪物.common.关卡.通信专用.唤醒者", 
			ESetBattleTagType.BattleMonsterSleep => "怪物.common.关卡.睡觉", 
			_ => value.ToString(), 
		};
	}

	public static ESetBattleTagType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESetBattleTagType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESetBattleTagType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESetBattleTagType.BattleMonsterLanding;
			return false;
		}
		switch (name)
		{
		case "怪物.common.关卡.通信专用.幻象落地开启":
			value = ESetBattleTagType.BattleMonsterLanding;
			return true;
		case "怪物.common.关卡.通信专用.唤醒者":
			value = ESetBattleTagType.BattleFinalMonsterLanding;
			return true;
		case "怪物.common.关卡.睡觉":
			value = ESetBattleTagType.BattleMonsterSleep;
			return true;
		default:
			value = ESetBattleTagType.BattleMonsterLanding;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "怪物.common.关卡.通信专用.幻象落地开启", "怪物.common.关卡.通信专用.唤醒者", "怪物.common.关卡.睡觉" };
	}

	public static ESetBattleTagType[] GetValues()
	{
		return new ESetBattleTagType[3]
		{
			ESetBattleTagType.BattleMonsterLanding,
			ESetBattleTagType.BattleFinalMonsterLanding,
			ESetBattleTagType.BattleMonsterSleep
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "BattleMonsterLanding", "BattleFinalMonsterLanding", "BattleMonsterSleep" };
	}
}
