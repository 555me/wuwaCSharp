using System;

namespace Aki.TDConfigMgr.Component;

public static class ESpawnMonsterPreConditionExtensions
{
	public static string ToEnumString(this ESpawnMonsterPreCondition value)
	{
		if (value == ESpawnMonsterPreCondition.DependOnPreceding)
		{
			return "DependOnPreceding";
		}
		return value.ToString();
	}

	public static ESpawnMonsterPreCondition FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESpawnMonsterPreCondition 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESpawnMonsterPreCondition value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESpawnMonsterPreCondition.DependOnPreceding;
			return false;
		}
		if (name == "DependOnPreceding")
		{
			value = ESpawnMonsterPreCondition.DependOnPreceding;
			return true;
		}
		value = ESpawnMonsterPreCondition.DependOnPreceding;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "DependOnPreceding" };
	}

	public static ESpawnMonsterPreCondition[] GetValues()
	{
		return new ESpawnMonsterPreCondition[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "DependOnPreceding" };
	}
}
