using System;

namespace Aki.TDConfigMgr.Component;

public static class EPathDrivenActorMoveTypeExtensions
{
	public static string ToEnumString(this EPathDrivenActorMoveType value)
	{
		if (value == EPathDrivenActorMoveType.Spline)
		{
			return "Spline";
		}
		return value.ToString();
	}

	public static EPathDrivenActorMoveType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPathDrivenActorMoveType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPathDrivenActorMoveType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPathDrivenActorMoveType.Spline;
			return false;
		}
		if (name == "Spline")
		{
			value = EPathDrivenActorMoveType.Spline;
			return true;
		}
		value = EPathDrivenActorMoveType.Spline;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Spline" };
	}

	public static EPathDrivenActorMoveType[] GetValues()
	{
		return new EPathDrivenActorMoveType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Spline" };
	}
}
