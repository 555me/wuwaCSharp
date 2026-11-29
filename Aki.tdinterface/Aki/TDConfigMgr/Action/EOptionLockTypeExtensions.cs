using System;

namespace Aki.TDConfigMgr.Action;

public static class EOptionLockTypeExtensions
{
	public static string ToEnumString(this EOptionLockType value)
	{
		if (value == EOptionLockType.OnMotor)
		{
			return "OnMotor";
		}
		return value.ToString();
	}

	public static EOptionLockType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EOptionLockType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EOptionLockType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EOptionLockType.OnMotor;
			return false;
		}
		if (name == "OnMotor")
		{
			value = EOptionLockType.OnMotor;
			return true;
		}
		value = EOptionLockType.OnMotor;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "OnMotor" };
	}

	public static EOptionLockType[] GetValues()
	{
		return new EOptionLockType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "OnMotor" };
	}
}
