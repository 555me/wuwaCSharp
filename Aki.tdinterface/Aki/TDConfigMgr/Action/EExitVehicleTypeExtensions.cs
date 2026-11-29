using System;

namespace Aki.TDConfigMgr.Action;

public static class EExitVehicleTypeExtensions
{
	public static string ToEnumString(this EExitVehicleType value)
	{
		return value switch
		{
			EExitVehicleType.Launch => "Launch", 
			EExitVehicleType.Teleport => "Teleport", 
			EExitVehicleType.StandUp => "StandUp", 
			EExitVehicleType.SeatStandUp => "SeatStandUp", 
			_ => value.ToString(), 
		};
	}

	public static EExitVehicleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EExitVehicleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EExitVehicleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EExitVehicleType.Launch;
			return false;
		}
		switch (name)
		{
		case "Launch":
			value = EExitVehicleType.Launch;
			return true;
		case "Teleport":
			value = EExitVehicleType.Teleport;
			return true;
		case "StandUp":
			value = EExitVehicleType.StandUp;
			return true;
		case "SeatStandUp":
			value = EExitVehicleType.SeatStandUp;
			return true;
		default:
			value = EExitVehicleType.Launch;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[4] { "Launch", "Teleport", "StandUp", "SeatStandUp" };
	}

	public static EExitVehicleType[] GetValues()
	{
		return new EExitVehicleType[4]
		{
			EExitVehicleType.Launch,
			EExitVehicleType.Teleport,
			EExitVehicleType.StandUp,
			EExitVehicleType.SeatStandUp
		};
	}

	public static string[] GetNames()
	{
		return new string[4] { "Launch", "Teleport", "StandUp", "SeatStandUp" };
	}
}
