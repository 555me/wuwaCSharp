using System;

namespace Aki.TDConfigMgr.Component;

public static class ERangeConstraintExtensions
{
	public static string ToEnumString(this ERangeConstraint value)
	{
		if (value == ERangeConstraint.SearchSpawnMonsterPoint)
		{
			return "SearchSpawnMonsterPoint";
		}
		return value.ToString();
	}

	public static ERangeConstraint FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERangeConstraint 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERangeConstraint value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERangeConstraint.SearchSpawnMonsterPoint;
			return false;
		}
		if (name == "SearchSpawnMonsterPoint")
		{
			value = ERangeConstraint.SearchSpawnMonsterPoint;
			return true;
		}
		value = ERangeConstraint.SearchSpawnMonsterPoint;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "SearchSpawnMonsterPoint" };
	}

	public static ERangeConstraint[] GetValues()
	{
		return new ERangeConstraint[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "SearchSpawnMonsterPoint" };
	}
}
