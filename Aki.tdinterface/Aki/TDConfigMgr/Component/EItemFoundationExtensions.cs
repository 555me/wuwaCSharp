using System;

namespace Aki.TDConfigMgr.Component;

public static class EItemFoundationExtensions
{
	public static string ToEnumString(this EItemFoundation value)
	{
		return value switch
		{
			EItemFoundation.CategoryMatching => "CategoryMatching", 
			EItemFoundation.BuildingBlock => "BuildingBlock", 
			EItemFoundation.PulseDevice => "PulseDevice", 
			EItemFoundation.RangeAdsorption => "RangeAdsorption", 
			EItemFoundation.ThrowArea => "ThrowArea", 
			_ => value.ToString(), 
		};
	}

	public static EItemFoundation FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EItemFoundation 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EItemFoundation value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EItemFoundation.CategoryMatching;
			return false;
		}
		switch (name)
		{
		case "CategoryMatching":
			value = EItemFoundation.CategoryMatching;
			return true;
		case "BuildingBlock":
			value = EItemFoundation.BuildingBlock;
			return true;
		case "PulseDevice":
			value = EItemFoundation.PulseDevice;
			return true;
		case "RangeAdsorption":
			value = EItemFoundation.RangeAdsorption;
			return true;
		case "ThrowArea":
			value = EItemFoundation.ThrowArea;
			return true;
		default:
			value = EItemFoundation.CategoryMatching;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "CategoryMatching", "BuildingBlock", "PulseDevice", "RangeAdsorption", "ThrowArea" };
	}

	public static EItemFoundation[] GetValues()
	{
		return new EItemFoundation[5]
		{
			EItemFoundation.CategoryMatching,
			EItemFoundation.BuildingBlock,
			EItemFoundation.PulseDevice,
			EItemFoundation.RangeAdsorption,
			EItemFoundation.ThrowArea
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "CategoryMatching", "BuildingBlock", "PulseDevice", "RangeAdsorption", "ThrowArea" };
	}
}
