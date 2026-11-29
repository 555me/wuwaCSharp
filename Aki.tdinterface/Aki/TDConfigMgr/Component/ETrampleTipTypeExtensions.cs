using System;

namespace Aki.TDConfigMgr.Component;

public static class ETrampleTipTypeExtensions
{
	public static string ToEnumString(this ETrampleTipType value)
	{
		return value switch
		{
			ETrampleTipType.CountDownTextTip => "CountDownTextTip", 
			ETrampleTipType.MechaTrackCountDownTip => "MechaTrackCountDownTip", 
			_ => value.ToString(), 
		};
	}

	public static ETrampleTipType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETrampleTipType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETrampleTipType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETrampleTipType.CountDownTextTip;
			return false;
		}
		if (!(name == "CountDownTextTip"))
		{
			if (name == "MechaTrackCountDownTip")
			{
				value = ETrampleTipType.MechaTrackCountDownTip;
				return true;
			}
			value = ETrampleTipType.CountDownTextTip;
			return false;
		}
		value = ETrampleTipType.CountDownTextTip;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "CountDownTextTip", "MechaTrackCountDownTip" };
	}

	public static ETrampleTipType[] GetValues()
	{
		return new ETrampleTipType[2]
		{
			ETrampleTipType.CountDownTextTip,
			ETrampleTipType.MechaTrackCountDownTip
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "CountDownTextTip", "MechaTrackCountDownTip" };
	}
}
