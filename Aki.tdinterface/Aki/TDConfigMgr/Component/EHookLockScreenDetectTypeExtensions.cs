using System;

namespace Aki.TDConfigMgr.Component;

public static class EHookLockScreenDetectTypeExtensions
{
	public static string ToEnumString(this EHookLockScreenDetectType value)
	{
		return value switch
		{
			EHookLockScreenDetectType.CentralEllipse => "CentralEllipse", 
			EHookLockScreenDetectType.FullScreen => "FullScreen", 
			_ => value.ToString(), 
		};
	}

	public static EHookLockScreenDetectType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EHookLockScreenDetectType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EHookLockScreenDetectType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EHookLockScreenDetectType.CentralEllipse;
			return false;
		}
		if (!(name == "CentralEllipse"))
		{
			if (name == "FullScreen")
			{
				value = EHookLockScreenDetectType.FullScreen;
				return true;
			}
			value = EHookLockScreenDetectType.CentralEllipse;
			return false;
		}
		value = EHookLockScreenDetectType.CentralEllipse;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "CentralEllipse", "FullScreen" };
	}

	public static EHookLockScreenDetectType[] GetValues()
	{
		return new EHookLockScreenDetectType[2]
		{
			EHookLockScreenDetectType.CentralEllipse,
			EHookLockScreenDetectType.FullScreen
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "CentralEllipse", "FullScreen" };
	}
}
