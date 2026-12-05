using System;

namespace Aki.TDConfigMgr.Action;

public static class ETalkOptionConditionSystemExtensions
{
	public static string ToEnumString(this ETalkOptionConditionSystem value)
	{
		if (value == ETalkOptionConditionSystem.SolarSchool)
		{
			return "SolarSchool";
		}
		return value.ToString();
	}

	public static ETalkOptionConditionSystem FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETalkOptionConditionSystem 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETalkOptionConditionSystem value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETalkOptionConditionSystem.SolarSchool;
			return false;
		}
		if (name == "SolarSchool")
		{
			value = ETalkOptionConditionSystem.SolarSchool;
			return true;
		}
		value = ETalkOptionConditionSystem.SolarSchool;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "SolarSchool" };
	}

	public static ETalkOptionConditionSystem[] GetValues()
	{
		return new ETalkOptionConditionSystem[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "SolarSchool" };
	}
}
