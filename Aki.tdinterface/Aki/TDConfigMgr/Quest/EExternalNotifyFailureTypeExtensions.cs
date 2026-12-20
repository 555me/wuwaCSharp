using System;

namespace Aki.TDConfigMgr.Quest;

public static class EExternalNotifyFailureTypeExtensions
{
	public static string ToEnumString(this EExternalNotifyFailureType value)
	{
		if (value == EExternalNotifyFailureType.SurfingActivityGiveUp)
		{
			return "SurfingActivityGiveUp";
		}
		return value.ToString();
	}

	public static EExternalNotifyFailureType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EExternalNotifyFailureType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EExternalNotifyFailureType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EExternalNotifyFailureType.SurfingActivityGiveUp;
			return false;
		}
		if (name == "SurfingActivityGiveUp")
		{
			value = EExternalNotifyFailureType.SurfingActivityGiveUp;
			return true;
		}
		value = EExternalNotifyFailureType.SurfingActivityGiveUp;
		return false;
	}

	public static string[] GetStringValues()
	{
		return new string[1] { "SurfingActivityGiveUp" };
	}

	public static EExternalNotifyFailureType[] GetValues()
	{
		return new EExternalNotifyFailureType[1];
	}

	public static string[] GetNames()
	{
		return new string[1] { "SurfingActivityGiveUp" };
	}
}
