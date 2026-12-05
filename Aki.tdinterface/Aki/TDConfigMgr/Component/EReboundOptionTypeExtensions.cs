using System;

namespace Aki.TDConfigMgr.Component;

public static class EReboundOptionTypeExtensions
{
	public static string ToEnumString(this EReboundOptionType value)
	{
		if (value == EReboundOptionType.ForwardFront)
		{
			return "ForwardFront";
		}
		return value.ToString();
	}

	public static EReboundOptionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EReboundOptionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EReboundOptionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EReboundOptionType.ForwardFront;
			return false;
		}
		if (name == "ForwardFront")
		{
			value = EReboundOptionType.ForwardFront;
			return true;
		}
		value = EReboundOptionType.ForwardFront;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "ForwardFront" };
	}

	public static EReboundOptionType[] GetValues()
	{
		return new EReboundOptionType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "ForwardFront" };
	}
}
