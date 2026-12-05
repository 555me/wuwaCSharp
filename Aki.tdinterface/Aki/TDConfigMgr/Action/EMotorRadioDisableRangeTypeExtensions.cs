using System;

namespace Aki.TDConfigMgr.Action;

public static class EMotorRadioDisableRangeTypeExtensions
{
	public static string ToEnumString(this EMotorRadioDisableRangeType value)
	{
		return value switch
		{
			EMotorRadioDisableRangeType.ByAreaId => "ByAreaId", 
			EMotorRadioDisableRangeType.ByAbsoluteRange => "ByAbsoluteRange", 
			EMotorRadioDisableRangeType.ByRangeEntities => "ByRangeEntities", 
			_ => value.ToString(), 
		};
	}

	public static EMotorRadioDisableRangeType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EMotorRadioDisableRangeType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EMotorRadioDisableRangeType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EMotorRadioDisableRangeType.ByAreaId;
			return false;
		}
		switch (name)
		{
		case "ByAreaId":
			value = EMotorRadioDisableRangeType.ByAreaId;
			return true;
		case "ByAbsoluteRange":
			value = EMotorRadioDisableRangeType.ByAbsoluteRange;
			return true;
		case "ByRangeEntities":
			value = EMotorRadioDisableRangeType.ByRangeEntities;
			return true;
		default:
			value = EMotorRadioDisableRangeType.ByAreaId;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "ByAreaId", "ByAbsoluteRange", "ByRangeEntities" };
	}

	public static EMotorRadioDisableRangeType[] GetValues()
	{
		return new EMotorRadioDisableRangeType[3]
		{
			EMotorRadioDisableRangeType.ByAreaId,
			EMotorRadioDisableRangeType.ByAbsoluteRange,
			EMotorRadioDisableRangeType.ByRangeEntities
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "ByAreaId", "ByAbsoluteRange", "ByRangeEntities" };
	}
}
