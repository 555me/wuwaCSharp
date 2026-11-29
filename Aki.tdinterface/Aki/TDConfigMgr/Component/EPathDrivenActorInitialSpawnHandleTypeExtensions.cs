using System;

namespace Aki.TDConfigMgr.Component;

public static class EPathDrivenActorInitialSpawnHandleTypeExtensions
{
	public static string ToEnumString(this EPathDrivenActorInitialSpawnHandleType value)
	{
		if (value == EPathDrivenActorInitialSpawnHandleType.WaterBoxStagnation)
		{
			return "WaterBoxStagnation";
		}
		return value.ToString();
	}

	public static EPathDrivenActorInitialSpawnHandleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPathDrivenActorInitialSpawnHandleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPathDrivenActorInitialSpawnHandleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPathDrivenActorInitialSpawnHandleType.WaterBoxStagnation;
			return false;
		}
		if (name == "WaterBoxStagnation")
		{
			value = EPathDrivenActorInitialSpawnHandleType.WaterBoxStagnation;
			return true;
		}
		value = EPathDrivenActorInitialSpawnHandleType.WaterBoxStagnation;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "WaterBoxStagnation" };
	}

	public static EPathDrivenActorInitialSpawnHandleType[] GetValues()
	{
		return new EPathDrivenActorInitialSpawnHandleType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "WaterBoxStagnation" };
	}
}
