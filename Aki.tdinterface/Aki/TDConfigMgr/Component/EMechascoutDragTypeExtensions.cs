using System;

namespace Aki.TDConfigMgr.Component;

public static class EMechascoutDragTypeExtensions
{
	public static string ToEnumString(this EMechascoutDragType value)
	{
		return value switch
		{
			EMechascoutDragType.Instant => "Instant", 
			EMechascoutDragType.LongPress => "LongPress", 
			_ => value.ToString(), 
		};
	}

	public static EMechascoutDragType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMechascoutDragType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMechascoutDragType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMechascoutDragType.Instant;
			return false;
		}
		if (!(name == "Instant"))
		{
			if (name == "LongPress")
			{
				value = EMechascoutDragType.LongPress;
				return true;
			}
			value = EMechascoutDragType.Instant;
			return false;
		}
		value = EMechascoutDragType.Instant;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Instant", "LongPress" };
	}

	public static EMechascoutDragType[] GetValues()
	{
		return new EMechascoutDragType[2]
		{
			EMechascoutDragType.Instant,
			EMechascoutDragType.LongPress
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Instant", "LongPress" };
	}
}
