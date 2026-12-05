using System;

namespace Aki.TDConfigMgr.Component;

public static class EAirWallSpawnStyleExtensions
{
	public static string ToEnumString(this EAirWallSpawnStyle value)
	{
		return value switch
		{
			EAirWallSpawnStyle.AlongSpline => "AlongSpline", 
			EAirWallSpawnStyle.BothSides => "BothSides", 
			_ => value.ToString(), 
		};
	}

	public static EAirWallSpawnStyle FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAirWallSpawnStyle 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAirWallSpawnStyle value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAirWallSpawnStyle.AlongSpline;
			return false;
		}
		if (!(name == "AlongSpline"))
		{
			if (name == "BothSides")
			{
				value = EAirWallSpawnStyle.BothSides;
				return true;
			}
			value = EAirWallSpawnStyle.AlongSpline;
			return false;
		}
		value = EAirWallSpawnStyle.AlongSpline;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "AlongSpline", "BothSides" };
	}

	public static EAirWallSpawnStyle[] GetValues()
	{
		return new EAirWallSpawnStyle[2]
		{
			EAirWallSpawnStyle.AlongSpline,
			EAirWallSpawnStyle.BothSides
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "AlongSpline", "BothSides" };
	}
}
