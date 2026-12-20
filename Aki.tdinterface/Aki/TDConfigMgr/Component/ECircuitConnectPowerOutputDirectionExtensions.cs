using System;

namespace Aki.TDConfigMgr.Component;

public static class ECircuitConnectPowerOutputDirectionExtensions
{
	public static string ToEnumString(this ECircuitConnectPowerOutputDirection value)
	{
		return value switch
		{
			ECircuitConnectPowerOutputDirection.Inward => "Inward", 
			ECircuitConnectPowerOutputDirection.Outward => "Outward", 
			_ => value.ToString(), 
		};
	}

	public static ECircuitConnectPowerOutputDirection FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECircuitConnectPowerOutputDirection 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECircuitConnectPowerOutputDirection value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECircuitConnectPowerOutputDirection.Inward;
			return false;
		}
		if (!(name == "Inward"))
		{
			if (name == "Outward")
			{
				value = ECircuitConnectPowerOutputDirection.Outward;
				return true;
			}
			value = ECircuitConnectPowerOutputDirection.Inward;
			return false;
		}
		value = ECircuitConnectPowerOutputDirection.Inward;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Inward", "Outward" };
	}

	public static ECircuitConnectPowerOutputDirection[] GetValues()
	{
		return new ECircuitConnectPowerOutputDirection[2]
		{
			ECircuitConnectPowerOutputDirection.Inward,
			ECircuitConnectPowerOutputDirection.Outward
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Inward", "Outward" };
	}
}
