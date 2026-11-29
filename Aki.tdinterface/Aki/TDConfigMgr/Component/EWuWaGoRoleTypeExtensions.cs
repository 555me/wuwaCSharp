using System;

namespace Aki.TDConfigMgr.Component;

public static class EWuWaGoRoleTypeExtensions
{
	public static string ToEnumString(this EWuWaGoRoleType value)
	{
		return value switch
		{
			EWuWaGoRoleType.AircraftSoldiers => "AircraftSoldiers", 
			EWuWaGoRoleType.HeatFusionEnemy => "HeatFusionEnemy", 
			EWuWaGoRoleType.DiffractionEnemy => "DiffractionEnemy", 
			_ => value.ToString(), 
		};
	}

	public static EWuWaGoRoleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EWuWaGoRoleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EWuWaGoRoleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EWuWaGoRoleType.AircraftSoldiers;
			return false;
		}
		switch (name)
		{
		case "AircraftSoldiers":
			value = EWuWaGoRoleType.AircraftSoldiers;
			return true;
		case "HeatFusionEnemy":
			value = EWuWaGoRoleType.HeatFusionEnemy;
			return true;
		case "DiffractionEnemy":
			value = EWuWaGoRoleType.DiffractionEnemy;
			return true;
		default:
			value = EWuWaGoRoleType.AircraftSoldiers;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[3] { "AircraftSoldiers", "HeatFusionEnemy", "DiffractionEnemy" };
	}

	public static EWuWaGoRoleType[] GetValues()
	{
		return new EWuWaGoRoleType[3]
		{
			EWuWaGoRoleType.AircraftSoldiers,
			EWuWaGoRoleType.HeatFusionEnemy,
			EWuWaGoRoleType.DiffractionEnemy
		};
	}

	public static string[] GetNames()
	{
		return new string[3] { "AircraftSoldiers", "HeatFusionEnemy", "DiffractionEnemy" };
	}
}
