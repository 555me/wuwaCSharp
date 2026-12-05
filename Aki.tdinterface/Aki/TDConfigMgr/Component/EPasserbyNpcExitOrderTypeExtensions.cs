using System;

namespace Aki.TDConfigMgr.Component;

public static class EPasserbyNpcExitOrderTypeExtensions
{
	public static string ToEnumString(this EPasserbyNpcExitOrderType value)
	{
		if (value == EPasserbyNpcExitOrderType.NearSplineStartFirst)
		{
			return "NearSplineStartFirst";
		}
		return value.ToString();
	}

	public static EPasserbyNpcExitOrderType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPasserbyNpcExitOrderType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPasserbyNpcExitOrderType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPasserbyNpcExitOrderType.NearSplineStartFirst;
			return false;
		}
		if (name == "NearSplineStartFirst")
		{
			value = EPasserbyNpcExitOrderType.NearSplineStartFirst;
			return true;
		}
		value = EPasserbyNpcExitOrderType.NearSplineStartFirst;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "NearSplineStartFirst" };
	}

	public static EPasserbyNpcExitOrderType[] GetValues()
	{
		return new EPasserbyNpcExitOrderType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "NearSplineStartFirst" };
	}
}
