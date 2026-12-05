using System;

namespace Aki.TDConfigMgr.Component;

public static class EEffectAreaTypeExtensions
{
	public static string ToEnumString(this EEffectAreaType value)
	{
		if (value == EEffectAreaType.BuffArea)
		{
			return "BuffArea";
		}
		return value.ToString();
	}

	public static EEffectAreaType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEffectAreaType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEffectAreaType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEffectAreaType.BuffArea;
			return false;
		}
		if (name == "BuffArea")
		{
			value = EEffectAreaType.BuffArea;
			return true;
		}
		value = EEffectAreaType.BuffArea;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "BuffArea" };
	}

	public static EEffectAreaType[] GetValues()
	{
		return new EEffectAreaType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "BuffArea" };
	}
}
