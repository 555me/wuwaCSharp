using System;

namespace Aki.TDConfigMgr.Action;

public static class EMotorRadioOperationTypeExtensions
{
	public static string ToEnumString(this EMotorRadioOperationType value)
	{
		return value switch
		{
			EMotorRadioOperationType.EnableAll => "EnableAll", 
			EMotorRadioOperationType.DisableAll => "DisableAll", 
			EMotorRadioOperationType.EnableInRange => "EnableInRange", 
			EMotorRadioOperationType.DisableInRange => "DisableInRange", 
			_ => value.ToString(), 
		};
	}

	public static EMotorRadioOperationType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMotorRadioOperationType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMotorRadioOperationType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMotorRadioOperationType.EnableAll;
			return false;
		}
		switch (name)
		{
		case "EnableAll":
			value = EMotorRadioOperationType.EnableAll;
			return true;
		case "DisableAll":
			value = EMotorRadioOperationType.DisableAll;
			return true;
		case "EnableInRange":
			value = EMotorRadioOperationType.EnableInRange;
			return true;
		case "DisableInRange":
			value = EMotorRadioOperationType.DisableInRange;
			return true;
		default:
			value = EMotorRadioOperationType.EnableAll;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "EnableAll", "DisableAll", "EnableInRange", "DisableInRange" };
	}

	public static EMotorRadioOperationType[] GetValues()
	{
		return new EMotorRadioOperationType[4]
		{
			EMotorRadioOperationType.EnableAll,
			EMotorRadioOperationType.DisableAll,
			EMotorRadioOperationType.EnableInRange,
			EMotorRadioOperationType.DisableInRange
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "EnableAll", "DisableAll", "EnableInRange", "DisableInRange" };
	}
}
