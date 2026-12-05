using System;

namespace Aki.TDConfigMgr.Action;

public static class ECameraLockTargetTypeExtensions
{
	public static string ToEnumString(this ECameraLockTargetType value)
	{
		if (value == ECameraLockTargetType.TargetPosition)
		{
			return "TargetPosition";
		}
		return value.ToString();
	}

	public static ECameraLockTargetType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ECameraLockTargetType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ECameraLockTargetType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ECameraLockTargetType.TargetPosition;
			return false;
		}
		if (name == "TargetPosition")
		{
			value = ECameraLockTargetType.TargetPosition;
			return true;
		}
		value = ECameraLockTargetType.TargetPosition;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "TargetPosition" };
	}

	public static ECameraLockTargetType[] GetValues()
	{
		return new ECameraLockTargetType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "TargetPosition" };
	}
}
