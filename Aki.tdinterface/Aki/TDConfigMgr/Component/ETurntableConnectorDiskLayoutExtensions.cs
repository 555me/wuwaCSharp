using System;

namespace Aki.TDConfigMgr.Component;

public static class ETurntableConnectorDiskLayoutExtensions
{
	public static string ToEnumString(this ETurntableConnectorDiskLayout value)
	{
		if (value == ETurntableConnectorDiskLayout.Normal)
		{
			return "Normal";
		}
		return value.ToString();
	}

	public static ETurntableConnectorDiskLayout FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETurntableConnectorDiskLayout 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETurntableConnectorDiskLayout value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETurntableConnectorDiskLayout.Normal;
			return false;
		}
		if (name == "Normal")
		{
			value = ETurntableConnectorDiskLayout.Normal;
			return true;
		}
		value = ETurntableConnectorDiskLayout.Normal;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "Normal" };
	}

	public static ETurntableConnectorDiskLayout[] GetValues()
	{
		return new ETurntableConnectorDiskLayout[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "Normal" };
	}
}
