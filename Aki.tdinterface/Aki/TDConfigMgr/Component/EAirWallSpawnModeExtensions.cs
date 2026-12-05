using System;

namespace Aki.TDConfigMgr.Component;

public static class EAirWallSpawnModeExtensions
{
	public static string ToEnumString(this EAirWallSpawnMode value)
	{
		if (value == EAirWallSpawnMode.Whole)
		{
			return "Whole";
		}
		return value.ToString();
	}

	public static EAirWallSpawnMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAirWallSpawnMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAirWallSpawnMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAirWallSpawnMode.Whole;
			return false;
		}
		if (name == "Whole")
		{
			value = EAirWallSpawnMode.Whole;
			return true;
		}
		value = EAirWallSpawnMode.Whole;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Whole" };
	}

	public static EAirWallSpawnMode[] GetValues()
	{
		return new EAirWallSpawnMode[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Whole" };
	}
}
