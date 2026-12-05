using System;

namespace Aki.TDConfigMgr.Component;

public static class EDragHintTypeExtensions
{
	public static string ToEnumString(this EDragHintType value)
	{
		return value switch
		{
			EDragHintType.Horizontal => "Horizontal", 
			EDragHintType.Vertical => "Vertical", 
			EDragHintType.FourWay => "FourWay", 
			_ => value.ToString(), 
		};
	}

	public static EDragHintType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDragHintType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDragHintType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDragHintType.Horizontal;
			return false;
		}
		switch (name)
		{
		case "Horizontal":
			value = EDragHintType.Horizontal;
			return true;
		case "Vertical":
			value = EDragHintType.Vertical;
			return true;
		case "FourWay":
			value = EDragHintType.FourWay;
			return true;
		default:
			value = EDragHintType.Horizontal;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "Horizontal", "Vertical", "FourWay" };
	}

	public static EDragHintType[] GetValues()
	{
		return new EDragHintType[3]
		{
			EDragHintType.Horizontal,
			EDragHintType.Vertical,
			EDragHintType.FourWay
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "Horizontal", "Vertical", "FourWay" };
	}
}
