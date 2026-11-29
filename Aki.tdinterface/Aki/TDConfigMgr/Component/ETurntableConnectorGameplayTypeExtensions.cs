using System;

namespace Aki.TDConfigMgr.Component;

public static class ETurntableConnectorGameplayTypeExtensions
{
	public static string ToEnumString(this ETurntableConnectorGameplayType value)
	{
		if (value == ETurntableConnectorGameplayType.CircuitConnect)
		{
			return "CircuitConnect";
		}
		return value.ToString();
	}

	public static ETurntableConnectorGameplayType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETurntableConnectorGameplayType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETurntableConnectorGameplayType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETurntableConnectorGameplayType.CircuitConnect;
			return false;
		}
		if (name == "CircuitConnect")
		{
			value = ETurntableConnectorGameplayType.CircuitConnect;
			return true;
		}
		value = ETurntableConnectorGameplayType.CircuitConnect;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "CircuitConnect" };
	}

	public static ETurntableConnectorGameplayType[] GetValues()
	{
		return new ETurntableConnectorGameplayType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "CircuitConnect" };
	}
}
