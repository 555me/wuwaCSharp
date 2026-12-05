using System;

namespace Aki.TDConfigMgr.Action;

public static class EEnableClientFunctionTypeExtensions
{
	public static string ToEnumString(this EEnableClientFunctionType value)
	{
		if (value == EEnableClientFunctionType.HealthBarDisplay)
		{
			return "HealthBarDisplay";
		}
		return value.ToString();
	}

	public static EEnableClientFunctionType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEnableClientFunctionType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEnableClientFunctionType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEnableClientFunctionType.HealthBarDisplay;
			return false;
		}
		if (name == "HealthBarDisplay")
		{
			value = EEnableClientFunctionType.HealthBarDisplay;
			return true;
		}
		value = EEnableClientFunctionType.HealthBarDisplay;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "HealthBarDisplay" };
	}

	public static EEnableClientFunctionType[] GetValues()
	{
		return new EEnableClientFunctionType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "HealthBarDisplay" };
	}
}
