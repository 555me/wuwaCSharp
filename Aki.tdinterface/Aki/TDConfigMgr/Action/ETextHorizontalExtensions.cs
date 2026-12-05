using System;

namespace Aki.TDConfigMgr.Action;

public static class ETextHorizontalExtensions
{
	public static string ToEnumString(this ETextHorizontal value)
	{
		return value switch
		{
			ETextHorizontal.Left => "Left", 
			ETextHorizontal.Center => "Center", 
			ETextHorizontal.Right => "Right", 
			_ => value.ToString(), 
		};
	}

	public static ETextHorizontal FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETextHorizontal 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETextHorizontal value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETextHorizontal.Left;
			return false;
		}
		switch (name)
		{
		case "Left":
			value = ETextHorizontal.Left;
			return true;
		case "Center":
			value = ETextHorizontal.Center;
			return true;
		case "Right":
			value = ETextHorizontal.Right;
			return true;
		default:
			value = ETextHorizontal.Left;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Left", "Center", "Right" };
	}

	public static ETextHorizontal[] GetValues()
	{
		return new ETextHorizontal[3]
		{
			ETextHorizontal.Left,
			ETextHorizontal.Center,
			ETextHorizontal.Right
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Left", "Center", "Right" };
	}
}
