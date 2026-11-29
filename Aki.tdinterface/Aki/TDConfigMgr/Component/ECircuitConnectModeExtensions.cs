using System;

namespace Aki.TDConfigMgr.Component;

public static class ECircuitConnectModeExtensions
{
	public static string ToEnumString(this ECircuitConnectMode value)
	{
		return value switch
		{
			ECircuitConnectMode.TwoRings => "TwoRings", 
			ECircuitConnectMode.ThreeRings => "ThreeRings", 
			_ => value.ToString(), 
		};
	}

	public static ECircuitConnectMode FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECircuitConnectMode 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECircuitConnectMode value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECircuitConnectMode.TwoRings;
			return false;
		}
		if (!(name == "TwoRings"))
		{
			if (name == "ThreeRings")
			{
				value = ECircuitConnectMode.ThreeRings;
				return true;
			}
			value = ECircuitConnectMode.TwoRings;
			return false;
		}
		value = ECircuitConnectMode.TwoRings;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "TwoRings", "ThreeRings" };
	}

	public static ECircuitConnectMode[] GetValues()
	{
		return new ECircuitConnectMode[2]
		{
			ECircuitConnectMode.TwoRings,
			ECircuitConnectMode.ThreeRings
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "TwoRings", "ThreeRings" };
	}
}
