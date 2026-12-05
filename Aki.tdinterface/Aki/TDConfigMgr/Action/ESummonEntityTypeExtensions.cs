using System;

namespace Aki.TDConfigMgr.Action;

public static class ESummonEntityTypeExtensions
{
	public static string ToEnumString(this ESummonEntityType value)
	{
		if (value == ESummonEntityType.Vehicle)
		{
			return "Vehicle";
		}
		return value.ToString();
	}

	public static ESummonEntityType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESummonEntityType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESummonEntityType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESummonEntityType.Vehicle;
			return false;
		}
		if (name == "Vehicle")
		{
			value = ESummonEntityType.Vehicle;
			return true;
		}
		value = ESummonEntityType.Vehicle;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Vehicle" };
	}

	public static ESummonEntityType[] GetValues()
	{
		return new ESummonEntityType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Vehicle" };
	}
}
