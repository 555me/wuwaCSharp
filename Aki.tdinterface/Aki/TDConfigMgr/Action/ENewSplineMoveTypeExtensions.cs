using System;

namespace Aki.TDConfigMgr.Action;

public static class ENewSplineMoveTypeExtensions
{
	public static string ToEnumString(this ENewSplineMoveType value)
	{
		if (value == ENewSplineMoveType.FrontAxleTracking)
		{
			return "FrontAxleTracking";
		}
		return value.ToString();
	}

	public static ENewSplineMoveType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENewSplineMoveType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENewSplineMoveType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENewSplineMoveType.FrontAxleTracking;
			return false;
		}
		if (name == "FrontAxleTracking")
		{
			value = ENewSplineMoveType.FrontAxleTracking;
			return true;
		}
		value = ENewSplineMoveType.FrontAxleTracking;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "FrontAxleTracking" };
	}

	public static ENewSplineMoveType[] GetValues()
	{
		return new ENewSplineMoveType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "FrontAxleTracking" };
	}
}
