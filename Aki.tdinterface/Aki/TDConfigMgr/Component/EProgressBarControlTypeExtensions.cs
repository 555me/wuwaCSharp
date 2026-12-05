using System;

namespace Aki.TDConfigMgr.Component;

public static class EProgressBarControlTypeExtensions
{
	public static string ToEnumString(this EProgressBarControlType value)
	{
		return value switch
		{
			EProgressBarControlType.CaptureStrategicPoint => "CaptureStrategicPoint", 
			EProgressBarControlType.CaptureStrategicPoint2 => "CaptureStrategicPoint2", 
			EProgressBarControlType.ChargingDevice => "ChargingDevice", 
			EProgressBarControlType.TimedStrikeDevice => "TimedStrikeDevice", 
			EProgressBarControlType.MatchTargetChargingDevice => "MatchTargetChargingDevice", 
			_ => value.ToString(), 
		};
	}

	public static EProgressBarControlType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EProgressBarControlType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EProgressBarControlType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EProgressBarControlType.CaptureStrategicPoint;
			return false;
		}
		switch (name)
		{
		case "CaptureStrategicPoint":
			value = EProgressBarControlType.CaptureStrategicPoint;
			return true;
		case "CaptureStrategicPoint2":
			value = EProgressBarControlType.CaptureStrategicPoint2;
			return true;
		case "ChargingDevice":
			value = EProgressBarControlType.ChargingDevice;
			return true;
		case "TimedStrikeDevice":
			value = EProgressBarControlType.TimedStrikeDevice;
			return true;
		case "MatchTargetChargingDevice":
			value = EProgressBarControlType.MatchTargetChargingDevice;
			return true;
		default:
			value = EProgressBarControlType.CaptureStrategicPoint;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "CaptureStrategicPoint", "CaptureStrategicPoint2", "ChargingDevice", "TimedStrikeDevice", "MatchTargetChargingDevice" };
	}

	public static EProgressBarControlType[] GetValues()
	{
		return new EProgressBarControlType[5]
		{
			EProgressBarControlType.CaptureStrategicPoint,
			EProgressBarControlType.CaptureStrategicPoint2,
			EProgressBarControlType.ChargingDevice,
			EProgressBarControlType.TimedStrikeDevice,
			EProgressBarControlType.MatchTargetChargingDevice
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "CaptureStrategicPoint", "CaptureStrategicPoint2", "ChargingDevice", "TimedStrikeDevice", "MatchTargetChargingDevice" };
	}
}
