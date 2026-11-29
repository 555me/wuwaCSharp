using System;

namespace Aki.TDConfigMgr.Action;

public static class EDetectBattleTagTypeExtensions
{
	public static string ToEnumString(this EDetectBattleTagType value)
	{
		if (value == EDetectBattleTagType.MonsterOnTheGround)
		{
			return "怪物.common.关卡.通信专用.进入战斗";
		}
		return value.ToString();
	}

	public static EDetectBattleTagType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDetectBattleTagType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDetectBattleTagType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDetectBattleTagType.MonsterOnTheGround;
			return false;
		}
		if (name == "怪物.common.关卡.通信专用.进入战斗")
		{
			value = EDetectBattleTagType.MonsterOnTheGround;
			return true;
		}
		value = EDetectBattleTagType.MonsterOnTheGround;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "怪物.common.关卡.通信专用.进入战斗" };
	}

	public static EDetectBattleTagType[] GetValues()
	{
		return new EDetectBattleTagType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "MonsterOnTheGround" };
	}
}
