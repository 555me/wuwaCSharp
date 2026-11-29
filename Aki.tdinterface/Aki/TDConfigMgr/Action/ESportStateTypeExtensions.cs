using System;

namespace Aki.TDConfigMgr.Action;

public static class ESportStateTypeExtensions
{
	public static string ToEnumString(this ESportStateType value)
	{
		return value switch
		{
			ESportStateType.Slide => "Slide", 
			ESportStateType.Ski => "Ski", 
			ESportStateType.PetalGrab => "PetalGrab", 
			ESportStateType.PetalFly => "PetalFly", 
			_ => value.ToString(), 
		};
	}

	public static ESportStateType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESportStateType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESportStateType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESportStateType.Slide;
			return false;
		}
		switch (name)
		{
		case "Slide":
			value = ESportStateType.Slide;
			return true;
		case "Ski":
			value = ESportStateType.Ski;
			return true;
		case "PetalGrab":
			value = ESportStateType.PetalGrab;
			return true;
		case "PetalFly":
			value = ESportStateType.PetalFly;
			return true;
		default:
			value = ESportStateType.Slide;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Slide", "Ski", "PetalGrab", "PetalFly" };
	}

	public static ESportStateType[] GetValues()
	{
		return new ESportStateType[4]
		{
			ESportStateType.Slide,
			ESportStateType.Ski,
			ESportStateType.PetalGrab,
			ESportStateType.PetalFly
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Slide", "Ski", "PetalGrab", "PetalFly" };
	}
}
