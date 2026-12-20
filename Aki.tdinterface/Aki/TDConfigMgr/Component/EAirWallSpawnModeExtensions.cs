using System;

namespace Aki.TDConfigMgr.Component;

public static class EAirWallSpawnModeExtensions
{
	public static string ToEnumString(this EAirWallSpawnMode value)
	{
		return value switch
		{
			EAirWallSpawnMode.Whole => "Whole", 
			EAirWallSpawnMode.Channel => "Channel", 
			_ => value.ToString(), 
		};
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
		if (!(name == "Whole"))
		{
			if (name == "Channel")
			{
				value = EAirWallSpawnMode.Channel;
				return true;
			}
			value = EAirWallSpawnMode.Whole;
			return false;
		}
		value = EAirWallSpawnMode.Whole;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Whole", "Channel" };
	}

	public static EAirWallSpawnMode[] GetValues()
	{
		return new EAirWallSpawnMode[2]
		{
			EAirWallSpawnMode.Whole,
			EAirWallSpawnMode.Channel
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Whole", "Channel" };
	}
}
