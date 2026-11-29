using System;

namespace Aki.TDConfigMgr.Action;

public static class ETargetVehicleExtensions
{
	public static string ToEnumString(this ETargetVehicle value)
	{
		return value switch
		{
			ETargetVehicle.Current => "Current", 
			ETargetVehicle.Self => "Self", 
			ETargetVehicle.Appointed => "Appointed", 
			ETargetVehicle.Triggered => "Triggered", 
			ETargetVehicle.FishingBoat => "FishingBoat", 
			ETargetVehicle.VehicleTeam => "VehicleTeam", 
			ETargetVehicle.PlayerMotor => "PlayerMotor", 
			_ => value.ToString(), 
		};
	}

	public static ETargetVehicle FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETargetVehicle 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETargetVehicle value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETargetVehicle.Current;
			return false;
		}
		switch (name)
		{
		case "Current":
			value = ETargetVehicle.Current;
			return true;
		case "Self":
			value = ETargetVehicle.Self;
			return true;
		case "Appointed":
			value = ETargetVehicle.Appointed;
			return true;
		case "Triggered":
			value = ETargetVehicle.Triggered;
			return true;
		case "FishingBoat":
			value = ETargetVehicle.FishingBoat;
			return true;
		case "VehicleTeam":
			value = ETargetVehicle.VehicleTeam;
			return true;
		case "PlayerMotor":
			value = ETargetVehicle.PlayerMotor;
			return true;
		default:
			value = ETargetVehicle.Current;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[7] { "Current", "Self", "Appointed", "Triggered", "FishingBoat", "VehicleTeam", "PlayerMotor" };
	}

	public static ETargetVehicle[] GetValues()
	{
		return new ETargetVehicle[7]
		{
			ETargetVehicle.Current,
			ETargetVehicle.Self,
			ETargetVehicle.Appointed,
			ETargetVehicle.Triggered,
			ETargetVehicle.FishingBoat,
			ETargetVehicle.VehicleTeam,
			ETargetVehicle.PlayerMotor
		};
	}

	public static string[] GetNames()
	{
		return new string[7] { "Current", "Self", "Appointed", "Triggered", "FishingBoat", "VehicleTeam", "PlayerMotor" };
	}
}
