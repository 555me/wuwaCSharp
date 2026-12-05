using System;

namespace Aki.TDConfigMgr.Action;

public static class ETrackingEventTypeExtensions
{
	public static string ToEnumString(this ETrackingEventType value)
	{
		return value switch
		{
			ETrackingEventType.EasterEgg => "EasterEgg", 
			ETrackingEventType.MotorParkour => "MotorParkour", 
			_ => value.ToString(), 
		};
	}

	public static ETrackingEventType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETrackingEventType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETrackingEventType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETrackingEventType.EasterEgg;
			return false;
		}
		if (!(name == "EasterEgg"))
		{
			if (name == "MotorParkour")
			{
				value = ETrackingEventType.MotorParkour;
				return true;
			}
			value = ETrackingEventType.EasterEgg;
			return false;
		}
		value = ETrackingEventType.EasterEgg;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "EasterEgg", "MotorParkour" };
	}

	public static ETrackingEventType[] GetValues()
	{
		return new ETrackingEventType[2]
		{
			ETrackingEventType.EasterEgg,
			ETrackingEventType.MotorParkour
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "EasterEgg", "MotorParkour" };
	}
}
