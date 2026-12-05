using System;

namespace Aki.TDConfigMgr.Action;

public static class ESplineMoveMontageTypeExtensions
{
	public static string ToEnumString(this ESplineMoveMontageType value)
	{
		if (value == ESplineMoveMontageType.ThreeStageMontage)
		{
			return "ThreeStageMontage";
		}
		return value.ToString();
	}

	public static ESplineMoveMontageType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESplineMoveMontageType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESplineMoveMontageType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESplineMoveMontageType.ThreeStageMontage;
			return false;
		}
		if (name == "ThreeStageMontage")
		{
			value = ESplineMoveMontageType.ThreeStageMontage;
			return true;
		}
		value = ESplineMoveMontageType.ThreeStageMontage;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "ThreeStageMontage" };
	}

	public static ESplineMoveMontageType[] GetValues()
	{
		return new ESplineMoveMontageType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "ThreeStageMontage" };
	}
}
