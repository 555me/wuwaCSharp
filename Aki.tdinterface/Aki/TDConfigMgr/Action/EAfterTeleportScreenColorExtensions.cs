using System;

namespace Aki.TDConfigMgr.Action;

public static class EAfterTeleportScreenColorExtensions
{
	public static string ToEnumString(this EAfterTeleportScreenColor value)
	{
		return value switch
		{
			EAfterTeleportScreenColor.Black => "Black", 
			EAfterTeleportScreenColor.White => "White", 
			_ => value.ToString(), 
		};
	}

	public static EAfterTeleportScreenColor FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAfterTeleportScreenColor 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAfterTeleportScreenColor value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAfterTeleportScreenColor.Black;
			return false;
		}
		if (!(name == "Black"))
		{
			if (name == "White")
			{
				value = EAfterTeleportScreenColor.White;
				return true;
			}
			value = EAfterTeleportScreenColor.Black;
			return false;
		}
		value = EAfterTeleportScreenColor.Black;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Black", "White" };
	}

	public static EAfterTeleportScreenColor[] GetValues()
	{
		return new EAfterTeleportScreenColor[2]
		{
			EAfterTeleportScreenColor.Black,
			EAfterTeleportScreenColor.White
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Black", "White" };
	}
}
