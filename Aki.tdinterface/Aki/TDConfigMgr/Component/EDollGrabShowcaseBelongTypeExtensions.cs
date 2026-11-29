using System;

namespace Aki.TDConfigMgr.Component;

public static class EDollGrabShowcaseBelongTypeExtensions
{
	public static string ToEnumString(this EDollGrabShowcaseBelongType value)
	{
		if (value == EDollGrabShowcaseBelongType.LandOfXuanfang)
		{
			return "LandOfXuanfang";
		}
		return value.ToString();
	}

	public static EDollGrabShowcaseBelongType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EDollGrabShowcaseBelongType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EDollGrabShowcaseBelongType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EDollGrabShowcaseBelongType.LandOfXuanfang;
			return false;
		}
		if (name == "LandOfXuanfang")
		{
			value = EDollGrabShowcaseBelongType.LandOfXuanfang;
			return true;
		}
		value = EDollGrabShowcaseBelongType.LandOfXuanfang;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "LandOfXuanfang" };
	}

	public static EDollGrabShowcaseBelongType[] GetValues()
	{
		return new EDollGrabShowcaseBelongType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "LandOfXuanfang" };
	}
}
