using System;

namespace Aki.TDConfigMgr.Action;

public static class EPetalGrabMoveTypeExtensions
{
	public static string ToEnumString(this EPetalGrabMoveType value)
	{
		if (value == EPetalGrabMoveType.Linear)
		{
			return "Linear";
		}
		return value.ToString();
	}

	public static EPetalGrabMoveType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPetalGrabMoveType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPetalGrabMoveType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPetalGrabMoveType.Linear;
			return false;
		}
		if (name == "Linear")
		{
			value = EPetalGrabMoveType.Linear;
			return true;
		}
		value = EPetalGrabMoveType.Linear;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Linear" };
	}

	public static EPetalGrabMoveType[] GetValues()
	{
		return new EPetalGrabMoveType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Linear" };
	}
}
