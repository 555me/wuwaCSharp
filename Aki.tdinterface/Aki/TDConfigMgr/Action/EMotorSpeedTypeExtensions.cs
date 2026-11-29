using System;

namespace Aki.TDConfigMgr.Action;

public static class EMotorSpeedTypeExtensions
{
	public static string ToEnumString(this EMotorSpeedType value)
	{
		if (value == EMotorSpeedType.TargetSpeed)
		{
			return "TargetSpeed";
		}
		return value.ToString();
	}

	public static EMotorSpeedType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMotorSpeedType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMotorSpeedType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMotorSpeedType.TargetSpeed;
			return false;
		}
		if (name == "TargetSpeed")
		{
			value = EMotorSpeedType.TargetSpeed;
			return true;
		}
		value = EMotorSpeedType.TargetSpeed;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "TargetSpeed" };
	}

	public static EMotorSpeedType[] GetValues()
	{
		return new EMotorSpeedType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "TargetSpeed" };
	}
}
