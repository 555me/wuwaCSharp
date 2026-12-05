using System;

namespace Aki.TDConfigMgr.Action;

public static class ETetrisRotationExtensions
{
	public static string ToEnumString(this ETetrisRotation value)
	{
		return value switch
		{
			ETetrisRotation.Origin => "Origin", 
			ETetrisRotation.Clockwise90 => "Clockwise90", 
			ETetrisRotation.Clockwise180 => "Clockwise180", 
			ETetrisRotation.Clockwise270 => "Clockwise270", 
			_ => value.ToString(), 
		};
	}

	public static ETetrisRotation FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETetrisRotation 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETetrisRotation value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETetrisRotation.Origin;
			return false;
		}
		switch (name)
		{
		case "Origin":
			value = ETetrisRotation.Origin;
			return true;
		case "Clockwise90":
			value = ETetrisRotation.Clockwise90;
			return true;
		case "Clockwise180":
			value = ETetrisRotation.Clockwise180;
			return true;
		case "Clockwise270":
			value = ETetrisRotation.Clockwise270;
			return true;
		default:
			value = ETetrisRotation.Origin;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Origin", "Clockwise90", "Clockwise180", "Clockwise270" };
	}

	public static ETetrisRotation[] GetValues()
	{
		return new ETetrisRotation[4]
		{
			ETetrisRotation.Origin,
			ETetrisRotation.Clockwise90,
			ETetrisRotation.Clockwise180,
			ETetrisRotation.Clockwise270
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Origin", "Clockwise90", "Clockwise180", "Clockwise270" };
	}
}
