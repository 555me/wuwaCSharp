using System;

namespace Aki.TDConfigMgr.Component;

public static class ESyncDataSystemTypeExtensions
{
	public static string ToEnumString(this ESyncDataSystemType value)
	{
		if (value == ESyncDataSystemType.MotorRacing)
		{
			return "MotorRacing";
		}
		return value.ToString();
	}

	public static ESyncDataSystemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESyncDataSystemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESyncDataSystemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESyncDataSystemType.MotorRacing;
			return false;
		}
		if (name == "MotorRacing")
		{
			value = ESyncDataSystemType.MotorRacing;
			return true;
		}
		value = ESyncDataSystemType.MotorRacing;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "MotorRacing" };
	}

	public static ESyncDataSystemType[] GetValues()
	{
		return new ESyncDataSystemType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "MotorRacing" };
	}
}
