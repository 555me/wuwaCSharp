using System;

namespace Aki.TDConfigMgr.Action;

public static class ERegionConfigTypeExtensions
{
	public static string ToEnumString(this ERegionConfigType value)
	{
		if (value == ERegionConfigType.Mpc)
		{
			return "Mpc";
		}
		return value.ToString();
	}

	public static ERegionConfigType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERegionConfigType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERegionConfigType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERegionConfigType.Mpc;
			return false;
		}
		if (name == "Mpc")
		{
			value = ERegionConfigType.Mpc;
			return true;
		}
		value = ERegionConfigType.Mpc;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Mpc" };
	}

	public static ERegionConfigType[] GetValues()
	{
		return new ERegionConfigType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Mpc" };
	}
}
