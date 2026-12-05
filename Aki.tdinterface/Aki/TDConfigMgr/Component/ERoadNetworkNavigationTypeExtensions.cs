using System;

namespace Aki.TDConfigMgr.Component;

public static class ERoadNetworkNavigationTypeExtensions
{
	public static string ToEnumString(this ERoadNetworkNavigationType value)
	{
		if (value == ERoadNetworkNavigationType.Traffic)
		{
			return "Traffic";
		}
		return value.ToString();
	}

	public static ERoadNetworkNavigationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERoadNetworkNavigationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERoadNetworkNavigationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERoadNetworkNavigationType.Traffic;
			return false;
		}
		if (name == "Traffic")
		{
			value = ERoadNetworkNavigationType.Traffic;
			return true;
		}
		value = ERoadNetworkNavigationType.Traffic;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Traffic" };
	}

	public static ERoadNetworkNavigationType[] GetValues()
	{
		return new ERoadNetworkNavigationType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Traffic" };
	}
}
