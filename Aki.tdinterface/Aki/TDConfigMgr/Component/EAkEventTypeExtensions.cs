using System;

namespace Aki.TDConfigMgr.Component;

public static class EAkEventTypeExtensions
{
	public static string ToEnumString(this EAkEventType value)
	{
		return value switch
		{
			EAkEventType.Point => "Point", 
			EAkEventType.Box => "Box", 
			EAkEventType.Default => "Default", 
			_ => value.ToString(), 
		};
	}

	public static EAkEventType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EAkEventType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EAkEventType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EAkEventType.Point;
			return false;
		}
		switch (name)
		{
		case "Point":
			value = EAkEventType.Point;
			return true;
		case "Box":
			value = EAkEventType.Box;
			return true;
		case "Default":
			value = EAkEventType.Default;
			return true;
		default:
			value = EAkEventType.Point;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Point", "Box", "Default" };
	}

	public static EAkEventType[] GetValues()
	{
		return new EAkEventType[3]
		{
			EAkEventType.Point,
			EAkEventType.Box,
			EAkEventType.Default
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Point", "Box", "Default" };
	}
}
