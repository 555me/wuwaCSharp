using System;

namespace Aki.TDConfigMgr.Component;

public static class ETimeScheduleRefreshPositionTypeExtensions
{
	public static string ToEnumString(this ETimeScheduleRefreshPositionType value)
	{
		if (value == ETimeScheduleRefreshPositionType.FixedPositions)
		{
			return "FixedPositions";
		}
		return value.ToString();
	}

	public static ETimeScheduleRefreshPositionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETimeScheduleRefreshPositionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETimeScheduleRefreshPositionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETimeScheduleRefreshPositionType.FixedPositions;
			return false;
		}
		if (name == "FixedPositions")
		{
			value = ETimeScheduleRefreshPositionType.FixedPositions;
			return true;
		}
		value = ETimeScheduleRefreshPositionType.FixedPositions;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "FixedPositions" };
	}

	public static ETimeScheduleRefreshPositionType[] GetValues()
	{
		return new ETimeScheduleRefreshPositionType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "FixedPositions" };
	}
}
