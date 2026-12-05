using System;

namespace Aki.TDConfigMgr.Component;

public static class EHookInteractTypeExtensions
{
	public static string ToEnumString(this EHookInteractType value)
	{
		return value switch
		{
			EHookInteractType.FixedPointHook => "FixedPointHook", 
			EHookInteractType.MovementPointHook => "MovementPointHook", 
			EHookInteractType.SuiGuangHook => "SuiGuangHook", 
			EHookInteractType.KiteHook => "KiteHook", 
			EHookInteractType.RagDollJumpingPoint => "RagDollJumpingPoint", 
			EHookInteractType.RagDollClimbingPoint => "RagDollClimbingPoint", 
			EHookInteractType.SlashHook => "SlashHook", 
			EHookInteractType.ChargeSlashHook => "ChargeSlashHook", 
			EHookInteractType.GravityHook => "GravityHook", 
			EHookInteractType.FlyingFeather => "FlyingFeather", 
			EHookInteractType.PilotThrow => "PilotThrow", 
			EHookInteractType.SunSpiritLauncher => "SunSpiritLauncher", 
			EHookInteractType.CableWay => "CableWay", 
			EHookInteractType.FollowerShoot => "FollowerShoot", 
			EHookInteractType.MotorPullInteract => "MotorPullInteract", 
			EHookInteractType.SpaceStationEnergyCore => "SpaceStationEnergyCore", 
			EHookInteractType.MotorEject => "MotorEject", 
			EHookInteractType.FoxJumpingPoint => "FoxJumpingPoint", 
			EHookInteractType.WaterBoxBigWeapon => "WaterBoxBigWeapon", 
			EHookInteractType.MechTransformHook => "MechTransformHook", 
			EHookInteractType.ChongLouHook => "ChongLouHook", 
			_ => value.ToString(), 
		};
	}

	public static EHookInteractType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EHookInteractType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EHookInteractType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EHookInteractType.FixedPointHook;
			return false;
		}
		switch (name)
		{
		case "FixedPointHook":
			value = EHookInteractType.FixedPointHook;
			return true;
		case "MovementPointHook":
			value = EHookInteractType.MovementPointHook;
			return true;
		case "SuiGuangHook":
			value = EHookInteractType.SuiGuangHook;
			return true;
		case "KiteHook":
			value = EHookInteractType.KiteHook;
			return true;
		case "RagDollJumpingPoint":
			value = EHookInteractType.RagDollJumpingPoint;
			return true;
		case "RagDollClimbingPoint":
			value = EHookInteractType.RagDollClimbingPoint;
			return true;
		case "SlashHook":
			value = EHookInteractType.SlashHook;
			return true;
		case "ChargeSlashHook":
			value = EHookInteractType.ChargeSlashHook;
			return true;
		case "GravityHook":
			value = EHookInteractType.GravityHook;
			return true;
		case "FlyingFeather":
			value = EHookInteractType.FlyingFeather;
			return true;
		case "PilotThrow":
			value = EHookInteractType.PilotThrow;
			return true;
		case "SunSpiritLauncher":
			value = EHookInteractType.SunSpiritLauncher;
			return true;
		case "CableWay":
			value = EHookInteractType.CableWay;
			return true;
		case "FollowerShoot":
			value = EHookInteractType.FollowerShoot;
			return true;
		case "MotorPullInteract":
			value = EHookInteractType.MotorPullInteract;
			return true;
		case "SpaceStationEnergyCore":
			value = EHookInteractType.SpaceStationEnergyCore;
			return true;
		case "MotorEject":
			value = EHookInteractType.MotorEject;
			return true;
		case "FoxJumpingPoint":
			value = EHookInteractType.FoxJumpingPoint;
			return true;
		case "WaterBoxBigWeapon":
			value = EHookInteractType.WaterBoxBigWeapon;
			return true;
		case "MechTransformHook":
			value = EHookInteractType.MechTransformHook;
			return true;
		case "ChongLouHook":
			value = EHookInteractType.ChongLouHook;
			return true;
		default:
			value = EHookInteractType.FixedPointHook;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[21]
		{
			"FixedPointHook", "MovementPointHook", "SuiGuangHook", "KiteHook", "RagDollJumpingPoint", "RagDollClimbingPoint", "SlashHook", "ChargeSlashHook", "GravityHook", "FlyingFeather",
			"PilotThrow", "SunSpiritLauncher", "CableWay", "FollowerShoot", "MotorPullInteract", "SpaceStationEnergyCore", "MotorEject", "FoxJumpingPoint", "WaterBoxBigWeapon", "MechTransformHook",
			"ChongLouHook"
		};
	}

	public static EHookInteractType[] GetValues()
	{
		return new EHookInteractType[21]
		{
			EHookInteractType.FixedPointHook,
			EHookInteractType.MovementPointHook,
			EHookInteractType.SuiGuangHook,
			EHookInteractType.KiteHook,
			EHookInteractType.RagDollJumpingPoint,
			EHookInteractType.RagDollClimbingPoint,
			EHookInteractType.SlashHook,
			EHookInteractType.ChargeSlashHook,
			EHookInteractType.GravityHook,
			EHookInteractType.FlyingFeather,
			EHookInteractType.PilotThrow,
			EHookInteractType.SunSpiritLauncher,
			EHookInteractType.CableWay,
			EHookInteractType.FollowerShoot,
			EHookInteractType.MotorPullInteract,
			EHookInteractType.SpaceStationEnergyCore,
			EHookInteractType.MotorEject,
			EHookInteractType.FoxJumpingPoint,
			EHookInteractType.WaterBoxBigWeapon,
			EHookInteractType.MechTransformHook,
			EHookInteractType.ChongLouHook
		};
	}

	public static string[] GetNames()
	{
		return new string[21]
		{
			"FixedPointHook", "MovementPointHook", "SuiGuangHook", "KiteHook", "RagDollJumpingPoint", "RagDollClimbingPoint", "SlashHook", "ChargeSlashHook", "GravityHook", "FlyingFeather",
			"PilotThrow", "SunSpiritLauncher", "CableWay", "FollowerShoot", "MotorPullInteract", "SpaceStationEnergyCore", "MotorEject", "FoxJumpingPoint", "WaterBoxBigWeapon", "MechTransformHook",
			"ChongLouHook"
		};
	}
}
