using System;

namespace Aki.TDConfigMgr.Action;

public static class EToggleAirWallExtensions
{
	public static string ToEnumString(this EToggleAirWall value)
	{
		return value switch
		{
			EToggleAirWall.Open => "Open", 
			EToggleAirWall.Close => "Close", 
			_ => value.ToString(), 
		};
	}

	public static EToggleAirWall FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EToggleAirWall 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EToggleAirWall value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EToggleAirWall.Open;
			return false;
		}
		if (!(name == "Open"))
		{
			if (name == "Close")
			{
				value = EToggleAirWall.Close;
				return true;
			}
			value = EToggleAirWall.Open;
			return false;
		}
		value = EToggleAirWall.Open;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Open", "Close" };
	}

	public static EToggleAirWall[] GetValues()
	{
		return new EToggleAirWall[2]
		{
			EToggleAirWall.Open,
			EToggleAirWall.Close
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Open", "Close" };
	}
}
