using System;

namespace Aki.TDConfigMgr.Action;

public static class ESetVehicleSpeedImmediatelyTypeExtensions
{
	public static string ToEnumString(this ESetVehicleSpeedImmediatelyType value)
	{
		return value switch
		{
			ESetVehicleSpeedImmediatelyType.TotalSpeed => "TotalSpeed", 
			ESetVehicleSpeedImmediatelyType.HorizontalVerticalSpeed => "HorizontalVerticalSpeed", 
			_ => value.ToString(), 
		};
	}

	public static ESetVehicleSpeedImmediatelyType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESetVehicleSpeedImmediatelyType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESetVehicleSpeedImmediatelyType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESetVehicleSpeedImmediatelyType.TotalSpeed;
			return false;
		}
		if (!(name == "TotalSpeed"))
		{
			if (name == "HorizontalVerticalSpeed")
			{
				value = ESetVehicleSpeedImmediatelyType.HorizontalVerticalSpeed;
				return true;
			}
			value = ESetVehicleSpeedImmediatelyType.TotalSpeed;
			return false;
		}
		value = ESetVehicleSpeedImmediatelyType.TotalSpeed;
		return true;
	}

	public static string[] GetStringValues()
	{
		return new string[2] { "TotalSpeed", "HorizontalVerticalSpeed" };
	}

	public static ESetVehicleSpeedImmediatelyType[] GetValues()
	{
		return new ESetVehicleSpeedImmediatelyType[2]
		{
			ESetVehicleSpeedImmediatelyType.TotalSpeed,
			ESetVehicleSpeedImmediatelyType.HorizontalVerticalSpeed
		};
	}

	public static string[] GetNames()
	{
		return new string[2] { "TotalSpeed", "HorizontalVerticalSpeed" };
	}
}
