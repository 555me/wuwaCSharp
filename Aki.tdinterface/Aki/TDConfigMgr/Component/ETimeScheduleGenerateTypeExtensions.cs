using System;

namespace Aki.TDConfigMgr.Component;

public static class ETimeScheduleGenerateTypeExtensions
{
	public static string ToEnumString(this ETimeScheduleGenerateType value)
	{
		if (value == ETimeScheduleGenerateType.FixedIntervalRefresh)
		{
			return "FixedIntervalRefresh";
		}
		return value.ToString();
	}

	public static ETimeScheduleGenerateType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETimeScheduleGenerateType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETimeScheduleGenerateType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETimeScheduleGenerateType.FixedIntervalRefresh;
			return false;
		}
		if (name == "FixedIntervalRefresh")
		{
			value = ETimeScheduleGenerateType.FixedIntervalRefresh;
			return true;
		}
		value = ETimeScheduleGenerateType.FixedIntervalRefresh;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "FixedIntervalRefresh" };
	}

	public static ETimeScheduleGenerateType[] GetValues()
	{
		return new ETimeScheduleGenerateType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "FixedIntervalRefresh" };
	}
}
