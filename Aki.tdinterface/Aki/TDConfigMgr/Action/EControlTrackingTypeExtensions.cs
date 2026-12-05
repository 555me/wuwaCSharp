using System;

namespace Aki.TDConfigMgr.Action;

public static class EControlTrackingTypeExtensions
{
	public static string ToEnumString(this EControlTrackingType value)
	{
		return value switch
		{
			EControlTrackingType.Self => "Self", 
			EControlTrackingType.Other => "Other", 
			_ => value.ToString(), 
		};
	}

	public static EControlTrackingType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EControlTrackingType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EControlTrackingType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EControlTrackingType.Self;
			return false;
		}
		if (!(name == "Self"))
		{
			if (name == "Other")
			{
				value = EControlTrackingType.Other;
				return true;
			}
			value = EControlTrackingType.Self;
			return false;
		}
		value = EControlTrackingType.Self;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "Self", "Other" };
	}

	public static EControlTrackingType[] GetValues()
	{
		return new EControlTrackingType[2]
		{
			EControlTrackingType.Self,
			EControlTrackingType.Other
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "Self", "Other" };
	}
}
