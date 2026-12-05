using System;

namespace Aki.TDConfigMgr.Component;

public static class EQteTypeExtensions
{
	public static string ToEnumString(this EQteType value)
	{
		if (value == EQteType.SingleBtn)
		{
			return "SingleBtn";
		}
		return value.ToString();
	}

	public static EQteType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EQteType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EQteType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EQteType.SingleBtn;
			return false;
		}
		if (name == "SingleBtn")
		{
			value = EQteType.SingleBtn;
			return true;
		}
		value = EQteType.SingleBtn;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "SingleBtn" };
	}

	public static EQteType[] GetValues()
	{
		return new EQteType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "SingleBtn" };
	}
}
