using System;

namespace Aki.TDConfigMgr.Action;

public static class ETrapDefenseTipTypeExtensions
{
	public static string ToEnumString(this ETrapDefenseTipType value)
	{
		if (value == ETrapDefenseTipType.OpenNewAreaTip)
		{
			return "OpenNewAreaTip";
		}
		return value.ToString();
	}

	public static ETrapDefenseTipType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETrapDefenseTipType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETrapDefenseTipType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETrapDefenseTipType.OpenNewAreaTip;
			return false;
		}
		if (name == "OpenNewAreaTip")
		{
			value = ETrapDefenseTipType.OpenNewAreaTip;
			return true;
		}
		value = ETrapDefenseTipType.OpenNewAreaTip;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "OpenNewAreaTip" };
	}

	public static ETrapDefenseTipType[] GetValues()
	{
		return new ETrapDefenseTipType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "OpenNewAreaTip" };
	}
}
