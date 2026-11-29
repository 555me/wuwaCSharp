using System;

namespace Aki.TDConfigMgr.Component;

public static class ECircuitConnectElementTypeExtensions
{
	public static string ToEnumString(this ECircuitConnectElementType value)
	{
		return value switch
		{
			ECircuitConnectElementType.Straight => "Straight", 
			ECircuitConnectElementType.Curve => "Curve", 
			ECircuitConnectElementType.PowerPort => "PowerPort", 
			ECircuitConnectElementType.OutputPort => "OutputPort", 
			_ => value.ToString(), 
		};
	}

	public static ECircuitConnectElementType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECircuitConnectElementType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECircuitConnectElementType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECircuitConnectElementType.Straight;
			return false;
		}
		switch (name)
		{
		case "Straight":
			value = ECircuitConnectElementType.Straight;
			return true;
		case "Curve":
			value = ECircuitConnectElementType.Curve;
			return true;
		case "PowerPort":
			value = ECircuitConnectElementType.PowerPort;
			return true;
		case "OutputPort":
			value = ECircuitConnectElementType.OutputPort;
			return true;
		default:
			value = ECircuitConnectElementType.Straight;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Straight", "Curve", "PowerPort", "OutputPort" };
	}

	public static ECircuitConnectElementType[] GetValues()
	{
		return new ECircuitConnectElementType[4]
		{
			ECircuitConnectElementType.Straight,
			ECircuitConnectElementType.Curve,
			ECircuitConnectElementType.PowerPort,
			ECircuitConnectElementType.OutputPort
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Straight", "Curve", "PowerPort", "OutputPort" };
	}
}
