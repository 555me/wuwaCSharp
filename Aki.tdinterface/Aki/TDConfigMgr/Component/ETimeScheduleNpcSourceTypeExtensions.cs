using System;

namespace Aki.TDConfigMgr.Component;

public static class ETimeScheduleNpcSourceTypeExtensions
{
	public static string ToEnumString(this ETimeScheduleNpcSourceType value)
	{
		if (value == ETimeScheduleNpcSourceType.EntityTemplate)
		{
			return "EntityTemplate";
		}
		return value.ToString();
	}

	public static ETimeScheduleNpcSourceType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETimeScheduleNpcSourceType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETimeScheduleNpcSourceType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETimeScheduleNpcSourceType.EntityTemplate;
			return false;
		}
		if (name == "EntityTemplate")
		{
			value = ETimeScheduleNpcSourceType.EntityTemplate;
			return true;
		}
		value = ETimeScheduleNpcSourceType.EntityTemplate;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "EntityTemplate" };
	}

	public static ETimeScheduleNpcSourceType[] GetValues()
	{
		return new ETimeScheduleNpcSourceType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "EntityTemplate" };
	}
}
