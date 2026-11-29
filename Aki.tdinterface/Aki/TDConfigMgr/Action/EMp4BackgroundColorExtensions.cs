using System;

namespace Aki.TDConfigMgr.Action;

public static class EMp4BackgroundColorExtensions
{
	public static string ToEnumString(this EMp4BackgroundColor value)
	{
		return value switch
		{
			EMp4BackgroundColor.Black => "Black", 
			EMp4BackgroundColor.White => "White", 
			_ => value.ToString(), 
		};
	}

	public static EMp4BackgroundColor FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMp4BackgroundColor 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMp4BackgroundColor value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMp4BackgroundColor.Black;
			return false;
		}
		if (!(name == "Black"))
		{
			if (name == "White")
			{
				value = EMp4BackgroundColor.White;
				return true;
			}
			value = EMp4BackgroundColor.Black;
			return false;
		}
		value = EMp4BackgroundColor.Black;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Black", "White" };
	}

	public static EMp4BackgroundColor[] GetValues()
	{
		return new EMp4BackgroundColor[2]
		{
			EMp4BackgroundColor.Black,
			EMp4BackgroundColor.White
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Black", "White" };
	}
}
