using System;

namespace Aki.TDConfigMgr.Quest;

public static class ECheckTrapDefenseEventExtensions
{
	public static string ToEnumString(this ECheckTrapDefenseEvent value)
	{
		return value switch
		{
			ECheckTrapDefenseEvent.MonsterKilled => "MonsterKilled", 
			ECheckTrapDefenseEvent.BdBuffQualityUp => "BdBuffQualityUp", 
			_ => value.ToString(), 
		};
	}

	public static ECheckTrapDefenseEvent FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECheckTrapDefenseEvent 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECheckTrapDefenseEvent value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECheckTrapDefenseEvent.MonsterKilled;
			return false;
		}
		if (!(name == "MonsterKilled"))
		{
			if (name == "BdBuffQualityUp")
			{
				value = ECheckTrapDefenseEvent.BdBuffQualityUp;
				return true;
			}
			value = ECheckTrapDefenseEvent.MonsterKilled;
			return false;
		}
		value = ECheckTrapDefenseEvent.MonsterKilled;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "MonsterKilled", "BdBuffQualityUp" };
	}

	public static ECheckTrapDefenseEvent[] GetValues()
	{
		return new ECheckTrapDefenseEvent[2]
		{
			ECheckTrapDefenseEvent.MonsterKilled,
			ECheckTrapDefenseEvent.BdBuffQualityUp
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "MonsterKilled", "BdBuffQualityUp" };
	}
}
