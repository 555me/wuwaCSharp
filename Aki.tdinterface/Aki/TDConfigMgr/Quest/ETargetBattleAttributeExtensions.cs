using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETargetBattleAttributeExtensions
{
	public static string ToEnumString(this ETargetBattleAttribute value)
	{
		return value switch
		{
			ETargetBattleAttribute.Player => "Player", 
			ETargetBattleAttribute.Monster => "Monster", 
			_ => value.ToString(), 
		};
	}

	public static ETargetBattleAttribute FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETargetBattleAttribute 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETargetBattleAttribute value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETargetBattleAttribute.Player;
			return false;
		}
		if (!(name == "Player"))
		{
			if (name == "Monster")
			{
				value = ETargetBattleAttribute.Monster;
				return true;
			}
			value = ETargetBattleAttribute.Player;
			return false;
		}
		value = ETargetBattleAttribute.Player;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Player", "Monster" };
	}

	public static ETargetBattleAttribute[] GetValues()
	{
		return new ETargetBattleAttribute[2]
		{
			ETargetBattleAttribute.Player,
			ETargetBattleAttribute.Monster
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Player", "Monster" };
	}
}
