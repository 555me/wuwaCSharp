using System;

namespace Aki.TDConfigMgr.Component;

public static class EExtraRangeTypeExtensions
{
	public static string ToEnumString(this EExtraRangeType value)
	{
		if (value == EExtraRangeType.SunSpiritBlock)
		{
			return "SunSpiritBlock";
		}
		return value.ToString();
	}

	public static EExtraRangeType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EExtraRangeType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EExtraRangeType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EExtraRangeType.SunSpiritBlock;
			return false;
		}
		if (name == "SunSpiritBlock")
		{
			value = EExtraRangeType.SunSpiritBlock;
			return true;
		}
		value = EExtraRangeType.SunSpiritBlock;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "SunSpiritBlock" };
	}

	public static EExtraRangeType[] GetValues()
	{
		return new EExtraRangeType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "SunSpiritBlock" };
	}
}
