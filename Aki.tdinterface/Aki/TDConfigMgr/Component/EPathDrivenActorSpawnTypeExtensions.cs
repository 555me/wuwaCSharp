using System;

namespace Aki.TDConfigMgr.Component;

public static class EPathDrivenActorSpawnTypeExtensions
{
	public static string ToEnumString(this EPathDrivenActorSpawnType value)
	{
		if (value == EPathDrivenActorSpawnType.IntervalSplineSpawn)
		{
			return "IntervalSplineSpawn";
		}
		return value.ToString();
	}

	public static EPathDrivenActorSpawnType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPathDrivenActorSpawnType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPathDrivenActorSpawnType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPathDrivenActorSpawnType.IntervalSplineSpawn;
			return false;
		}
		if (name == "IntervalSplineSpawn")
		{
			value = EPathDrivenActorSpawnType.IntervalSplineSpawn;
			return true;
		}
		value = EPathDrivenActorSpawnType.IntervalSplineSpawn;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "IntervalSplineSpawn" };
	}

	public static EPathDrivenActorSpawnType[] GetValues()
	{
		return new EPathDrivenActorSpawnType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "IntervalSplineSpawn" };
	}
}
