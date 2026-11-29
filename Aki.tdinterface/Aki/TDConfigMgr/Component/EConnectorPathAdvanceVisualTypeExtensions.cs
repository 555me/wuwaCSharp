using System;

namespace Aki.TDConfigMgr.Component;

public static class EConnectorPathAdvanceVisualTypeExtensions
{
	public static string ToEnumString(this EConnectorPathAdvanceVisualType value)
	{
		if (value == EConnectorPathAdvanceVisualType.VasePlant)
		{
			return "VasePlant";
		}
		return value.ToString();
	}

	public static EConnectorPathAdvanceVisualType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EConnectorPathAdvanceVisualType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EConnectorPathAdvanceVisualType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EConnectorPathAdvanceVisualType.VasePlant;
			return false;
		}
		if (name == "VasePlant")
		{
			value = EConnectorPathAdvanceVisualType.VasePlant;
			return true;
		}
		value = EConnectorPathAdvanceVisualType.VasePlant;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "VasePlant" };
	}

	public static EConnectorPathAdvanceVisualType[] GetValues()
	{
		return new EConnectorPathAdvanceVisualType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "VasePlant" };
	}
}
