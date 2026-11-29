using System;

namespace Aki.TDConfigMgr.Action;

public static class EFixedLookAtTargetTypeExtensions
{
	public static string ToEnumString(this EFixedLookAtTargetType value)
	{
		if (value == EFixedLookAtTargetType.RangeEntity)
		{
			return "RangeEntity";
		}
		return value.ToString();
	}

	public static EFixedLookAtTargetType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EFixedLookAtTargetType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EFixedLookAtTargetType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EFixedLookAtTargetType.RangeEntity;
			return false;
		}
		if (name == "RangeEntity")
		{
			value = EFixedLookAtTargetType.RangeEntity;
			return true;
		}
		value = EFixedLookAtTargetType.RangeEntity;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "RangeEntity" };
	}

	public static EFixedLookAtTargetType[] GetValues()
	{
		return new EFixedLookAtTargetType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "RangeEntity" };
	}
}
