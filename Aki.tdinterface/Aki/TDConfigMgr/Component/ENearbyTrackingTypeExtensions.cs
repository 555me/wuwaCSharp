using System;

namespace Aki.TDConfigMgr.Component;

public static class ENearbyTrackingTypeExtensions
{
	public static string ToEnumString(this ENearbyTrackingType value)
	{
		return value switch
		{
			ENearbyTrackingType.Icon => "Icon", 
			ENearbyTrackingType.AudioPoint => "AudioPoint", 
			ENearbyTrackingType.Compass => "Compass", 
			ENearbyTrackingType.DarkTide => "DarkTide", 
			ENearbyTrackingType.Stealth => "Stealth", 
			_ => value.ToString(), 
		};
	}

	public static ENearbyTrackingType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ENearbyTrackingType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ENearbyTrackingType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ENearbyTrackingType.Icon;
			return false;
		}
		switch (name)
		{
		case "Icon":
			value = ENearbyTrackingType.Icon;
			return true;
		case "AudioPoint":
			value = ENearbyTrackingType.AudioPoint;
			return true;
		case "Compass":
			value = ENearbyTrackingType.Compass;
			return true;
		case "DarkTide":
			value = ENearbyTrackingType.DarkTide;
			return true;
		case "Stealth":
			value = ENearbyTrackingType.Stealth;
			return true;
		default:
			value = ENearbyTrackingType.Icon;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Icon", "AudioPoint", "Compass", "DarkTide", "Stealth" };
	}

	public static ENearbyTrackingType[] GetValues()
	{
		return new ENearbyTrackingType[5]
		{
			ENearbyTrackingType.Icon,
			ENearbyTrackingType.AudioPoint,
			ENearbyTrackingType.Compass,
			ENearbyTrackingType.DarkTide,
			ENearbyTrackingType.Stealth
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Icon", "AudioPoint", "Compass", "DarkTide", "Stealth" };
	}
}
