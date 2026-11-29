using System;

namespace Aki.TDConfigMgr.Component;

public static class ESwordRiderRailWallExtensions
{
	public static string ToEnumString(this ESwordRiderRailWall value)
	{
		return value switch
		{
			ESwordRiderRailWall.Inner => "Inner", 
			ESwordRiderRailWall.Outer => "Outer", 
			_ => value.ToString(), 
		};
	}

	public static ESwordRiderRailWall FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESwordRiderRailWall 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESwordRiderRailWall value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESwordRiderRailWall.Inner;
			return false;
		}
		if (!(name == "Inner"))
		{
			if (name == "Outer")
			{
				value = ESwordRiderRailWall.Outer;
				return true;
			}
			value = ESwordRiderRailWall.Inner;
			return false;
		}
		value = ESwordRiderRailWall.Inner;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Inner", "Outer" };
	}

	public static ESwordRiderRailWall[] GetValues()
	{
		return new ESwordRiderRailWall[2]
		{
			ESwordRiderRailWall.Inner,
			ESwordRiderRailWall.Outer
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Inner", "Outer" };
	}
}
