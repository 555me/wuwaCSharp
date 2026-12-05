using System;

namespace Aki.TDConfigMgr.Action;

public static class EMechStuntTypeExtensions
{
	public static string ToEnumString(this EMechStuntType value)
	{
		return value switch
		{
			EMechStuntType.Dive => "Dive", 
			EMechStuntType.ClimbFly => "ClimbFly", 
			EMechStuntType.LevelFly => "LevelFly", 
			EMechStuntType.HighSpeed => "HighSpeed", 
			EMechStuntType.Water => "Water", 
			EMechStuntType.Burrow => "Burrow", 
			_ => value.ToString(), 
		};
	}

	public static EMechStuntType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMechStuntType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMechStuntType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMechStuntType.Dive;
			return false;
		}
		switch (name)
		{
		case "Dive":
			value = EMechStuntType.Dive;
			return true;
		case "ClimbFly":
			value = EMechStuntType.ClimbFly;
			return true;
		case "LevelFly":
			value = EMechStuntType.LevelFly;
			return true;
		case "HighSpeed":
			value = EMechStuntType.HighSpeed;
			return true;
		case "Water":
			value = EMechStuntType.Water;
			return true;
		case "Burrow":
			value = EMechStuntType.Burrow;
			return true;
		default:
			value = EMechStuntType.Dive;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "Dive", "ClimbFly", "LevelFly", "HighSpeed", "Water", "Burrow" };
	}

	public static EMechStuntType[] GetValues()
	{
		return new EMechStuntType[6]
		{
			EMechStuntType.Dive,
			EMechStuntType.ClimbFly,
			EMechStuntType.LevelFly,
			EMechStuntType.HighSpeed,
			EMechStuntType.Water,
			EMechStuntType.Burrow
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "Dive", "ClimbFly", "LevelFly", "HighSpeed", "Water", "Burrow" };
	}
}
