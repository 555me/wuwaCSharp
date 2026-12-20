using System;

namespace Aki.TDConfigMgr.Component;

public static class EAirWallChannelStyleExtensions
{
	public static string ToEnumString(this EAirWallChannelStyle value)
	{
		if (value == EAirWallChannelStyle.CirclePipe)
		{
			return "CirclePipe";
		}
		return value.ToString();
	}

	public static EAirWallChannelStyle FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAirWallChannelStyle 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAirWallChannelStyle value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAirWallChannelStyle.CirclePipe;
			return false;
		}
		if (name == "CirclePipe")
		{
			value = EAirWallChannelStyle.CirclePipe;
			return true;
		}
		value = EAirWallChannelStyle.CirclePipe;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "CirclePipe" };
	}

	public static EAirWallChannelStyle[] GetValues()
	{
		return new EAirWallChannelStyle[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "CirclePipe" };
	}
}
