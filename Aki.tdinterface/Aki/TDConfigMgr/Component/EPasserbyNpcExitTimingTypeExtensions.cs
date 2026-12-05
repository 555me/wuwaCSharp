using System;

namespace Aki.TDConfigMgr.Component;

public static class EPasserbyNpcExitTimingTypeExtensions
{
	public static string ToEnumString(this EPasserbyNpcExitTimingType value)
	{
		if (value == EPasserbyNpcExitTimingType.LiftStop)
		{
			return "LiftStop";
		}
		return value.ToString();
	}

	public static EPasserbyNpcExitTimingType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPasserbyNpcExitTimingType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPasserbyNpcExitTimingType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPasserbyNpcExitTimingType.LiftStop;
			return false;
		}
		if (name == "LiftStop")
		{
			value = EPasserbyNpcExitTimingType.LiftStop;
			return true;
		}
		value = EPasserbyNpcExitTimingType.LiftStop;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "LiftStop" };
	}

	public static EPasserbyNpcExitTimingType[] GetValues()
	{
		return new EPasserbyNpcExitTimingType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "LiftStop" };
	}
}
