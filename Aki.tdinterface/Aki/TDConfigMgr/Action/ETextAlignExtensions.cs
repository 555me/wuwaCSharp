using System;

namespace Aki.TDConfigMgr.Action;

public static class ETextAlignExtensions
{
	public static string ToEnumString(this ETextAlign value)
	{
		return value switch
		{
			ETextAlign.Top => "Top", 
			ETextAlign.Middle => "Middle", 
			ETextAlign.Bottom => "Bottom", 
			_ => value.ToString(), 
		};
	}

	public static ETextAlign FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETextAlign 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETextAlign value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETextAlign.Top;
			return false;
		}
		switch (name)
		{
		case "Top":
			value = ETextAlign.Top;
			return true;
		case "Middle":
			value = ETextAlign.Middle;
			return true;
		case "Bottom":
			value = ETextAlign.Bottom;
			return true;
		default:
			value = ETextAlign.Top;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Top", "Middle", "Bottom" };
	}

	public static ETextAlign[] GetValues()
	{
		return new ETextAlign[3]
		{
			ETextAlign.Top,
			ETextAlign.Middle,
			ETextAlign.Bottom
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Top", "Middle", "Bottom" };
	}
}
