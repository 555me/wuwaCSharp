using System;

namespace Aki.TDConfigMgr.Quest;

public static class ESpecificDeadMonsterTypeExtensions
{
	public static string ToEnumString(this ESpecificDeadMonsterType value)
	{
		if (value == ESpecificDeadMonsterType.LastDead)
		{
			return "LastDead";
		}
		return value.ToString();
	}

	public static ESpecificDeadMonsterType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESpecificDeadMonsterType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESpecificDeadMonsterType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESpecificDeadMonsterType.LastDead;
			return false;
		}
		if (name == "LastDead")
		{
			value = ESpecificDeadMonsterType.LastDead;
			return true;
		}
		value = ESpecificDeadMonsterType.LastDead;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "LastDead" };
	}

	public static ESpecificDeadMonsterType[] GetValues()
	{
		return new ESpecificDeadMonsterType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "LastDead" };
	}
}
