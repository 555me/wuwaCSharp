using System;

namespace Aki.TDConfigMgr.Component;

public static class EPasserbyNpcLiftMoveTypeExtensions
{
	public static string ToEnumString(this EPasserbyNpcLiftMoveType value)
	{
		if (value == EPasserbyNpcLiftMoveType.RideLiftLeaveOnArrival)
		{
			return "RideLiftLeaveOnArrival";
		}
		return value.ToString();
	}

	public static EPasserbyNpcLiftMoveType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPasserbyNpcLiftMoveType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPasserbyNpcLiftMoveType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPasserbyNpcLiftMoveType.RideLiftLeaveOnArrival;
			return false;
		}
		if (name == "RideLiftLeaveOnArrival")
		{
			value = EPasserbyNpcLiftMoveType.RideLiftLeaveOnArrival;
			return true;
		}
		value = EPasserbyNpcLiftMoveType.RideLiftLeaveOnArrival;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "RideLiftLeaveOnArrival" };
	}

	public static EPasserbyNpcLiftMoveType[] GetValues()
	{
		return new EPasserbyNpcLiftMoveType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "RideLiftLeaveOnArrival" };
	}
}
