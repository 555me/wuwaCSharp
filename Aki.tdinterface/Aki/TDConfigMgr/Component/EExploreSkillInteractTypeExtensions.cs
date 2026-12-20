using System;

namespace Aki.TDConfigMgr.Component;

public static class EExploreSkillInteractTypeExtensions
{
	public static string ToEnumString(this EExploreSkillInteractType value)
	{
		return value switch
		{
			EExploreSkillInteractType.PullGiant => "PullGiant", 
			EExploreSkillInteractType.StatueInteractPoint => "StatueInteractPoint", 
			EExploreSkillInteractType.PullStatue => "PullStatue", 
			EExploreSkillInteractType.RagDollCrushingRock => "RagDollCrushingRock", 
			EExploreSkillInteractType.RagDollDestroySolidRock => "RagDollDestroySolidRock", 
			EExploreSkillInteractType.LonelyDollPollutant => "LonelyDollPollutant", 
			EExploreSkillInteractType.QuantumDiffusion => "QuantumDiffusion", 
			EExploreSkillInteractType.Custom => "Custom", 
			EExploreSkillInteractType.MechascoutDrag => "MechascoutDrag", 
			EExploreSkillInteractType.ArrowInteractPoint => "ArrowInteractPoint", 
			EExploreSkillInteractType.FollowShooterInteractPoint => "FollowShooterInteractPoint", 
			EExploreSkillInteractType.FoxJumpInteractPoint => "FoxJumpInteractPoint", 
			EExploreSkillInteractType.MonsterSummonInteractPoint => "MonsterSummonInteractPoint", 
			EExploreSkillInteractType.Eavesdrop => "Eavesdrop", 
			EExploreSkillInteractType.GraffitiPuzzle => "GraffitiPuzzle", 
			EExploreSkillInteractType.MechaRailParkour => "MechaRailParkour", 
			_ => value.ToString(), 
		};
	}

	public static EExploreSkillInteractType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EExploreSkillInteractType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EExploreSkillInteractType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EExploreSkillInteractType.PullGiant;
			return false;
		}
		switch (name)
		{
		case "PullGiant":
			value = EExploreSkillInteractType.PullGiant;
			return true;
		case "StatueInteractPoint":
			value = EExploreSkillInteractType.StatueInteractPoint;
			return true;
		case "PullStatue":
			value = EExploreSkillInteractType.PullStatue;
			return true;
		case "RagDollCrushingRock":
			value = EExploreSkillInteractType.RagDollCrushingRock;
			return true;
		case "RagDollDestroySolidRock":
			value = EExploreSkillInteractType.RagDollDestroySolidRock;
			return true;
		case "LonelyDollPollutant":
			value = EExploreSkillInteractType.LonelyDollPollutant;
			return true;
		case "QuantumDiffusion":
			value = EExploreSkillInteractType.QuantumDiffusion;
			return true;
		case "Custom":
			value = EExploreSkillInteractType.Custom;
			return true;
		case "MechascoutDrag":
			value = EExploreSkillInteractType.MechascoutDrag;
			return true;
		case "ArrowInteractPoint":
			value = EExploreSkillInteractType.ArrowInteractPoint;
			return true;
		case "FollowShooterInteractPoint":
			value = EExploreSkillInteractType.FollowShooterInteractPoint;
			return true;
		case "FoxJumpInteractPoint":
			value = EExploreSkillInteractType.FoxJumpInteractPoint;
			return true;
		case "MonsterSummonInteractPoint":
			value = EExploreSkillInteractType.MonsterSummonInteractPoint;
			return true;
		case "Eavesdrop":
			value = EExploreSkillInteractType.Eavesdrop;
			return true;
		case "GraffitiPuzzle":
			value = EExploreSkillInteractType.GraffitiPuzzle;
			return true;
		case "MechaRailParkour":
			value = EExploreSkillInteractType.MechaRailParkour;
			return true;
		default:
			value = EExploreSkillInteractType.PullGiant;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[16]
		{
			"PullGiant", "StatueInteractPoint", "PullStatue", "RagDollCrushingRock", "RagDollDestroySolidRock", "LonelyDollPollutant", "QuantumDiffusion", "Custom", "MechascoutDrag", "ArrowInteractPoint",
			"FollowShooterInteractPoint", "FoxJumpInteractPoint", "MonsterSummonInteractPoint", "Eavesdrop", "GraffitiPuzzle", "MechaRailParkour"
		};
	}

	public static EExploreSkillInteractType[] GetValues()
	{
		return new EExploreSkillInteractType[16]
		{
			EExploreSkillInteractType.PullGiant,
			EExploreSkillInteractType.StatueInteractPoint,
			EExploreSkillInteractType.PullStatue,
			EExploreSkillInteractType.RagDollCrushingRock,
			EExploreSkillInteractType.RagDollDestroySolidRock,
			EExploreSkillInteractType.LonelyDollPollutant,
			EExploreSkillInteractType.QuantumDiffusion,
			EExploreSkillInteractType.Custom,
			EExploreSkillInteractType.MechascoutDrag,
			EExploreSkillInteractType.ArrowInteractPoint,
			EExploreSkillInteractType.FollowShooterInteractPoint,
			EExploreSkillInteractType.FoxJumpInteractPoint,
			EExploreSkillInteractType.MonsterSummonInteractPoint,
			EExploreSkillInteractType.Eavesdrop,
			EExploreSkillInteractType.GraffitiPuzzle,
			EExploreSkillInteractType.MechaRailParkour
		};
	}

	public static string[] GetNames()
	{
		return new string[16]
		{
			"PullGiant", "StatueInteractPoint", "PullStatue", "RagDollCrushingRock", "RagDollDestroySolidRock", "LonelyDollPollutant", "QuantumDiffusion", "Custom", "MechascoutDrag", "ArrowInteractPoint",
			"FollowShooterInteractPoint", "FoxJumpInteractPoint", "MonsterSummonInteractPoint", "Eavesdrop", "GraffitiPuzzle", "MechaRailParkour"
		};
	}
}
