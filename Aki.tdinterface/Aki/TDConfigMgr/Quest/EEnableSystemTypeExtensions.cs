using System;

namespace Aki.TDConfigMgr.Quest;

public static class EEnableSystemTypeExtensions
{
	public static string ToEnumString(this EEnableSystemType value)
	{
		return value switch
		{
			EEnableSystemType.GradingSystem => "GradingSystem", 
			EEnableSystemType.TrapDefense => "TrapDefense", 
			EEnableSystemType.SurvivorsRouge => "SurvivorsRouge", 
			EEnableSystemType.GameDifficulty => "GameDifficulty", 
			EEnableSystemType.LinkSystem => "LinkSystem", 
			EEnableSystemType.MotorRacing => "MotorRacing", 
			EEnableSystemType.NightmareSettlement => "NightmareSettlement", 
			EEnableSystemType.MotorFight => "MotorFight", 
			EEnableSystemType.Kurotato => "Kurotato", 
			EEnableSystemType.FlagChallenge => "FlagChallenge", 
			EEnableSystemType.Flipper => "Flipper", 
			EEnableSystemType.RogueTowerTrial => "RogueTowerTrial", 
			EEnableSystemType.KuroSimpleCombatKillMonster => "KuroSimpleCombatKillMonster", 
			EEnableSystemType.RoleTower => "RoleTower", 
			EEnableSystemType.DarkTide => "DarkTide", 
			_ => value.ToString(), 
		};
	}

	public static EEnableSystemType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EEnableSystemType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EEnableSystemType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EEnableSystemType.GradingSystem;
			return false;
		}
		switch (name)
		{
		case "GradingSystem":
			value = EEnableSystemType.GradingSystem;
			return true;
		case "TrapDefense":
			value = EEnableSystemType.TrapDefense;
			return true;
		case "SurvivorsRouge":
			value = EEnableSystemType.SurvivorsRouge;
			return true;
		case "GameDifficulty":
			value = EEnableSystemType.GameDifficulty;
			return true;
		case "LinkSystem":
			value = EEnableSystemType.LinkSystem;
			return true;
		case "MotorRacing":
			value = EEnableSystemType.MotorRacing;
			return true;
		case "NightmareSettlement":
			value = EEnableSystemType.NightmareSettlement;
			return true;
		case "MotorFight":
			value = EEnableSystemType.MotorFight;
			return true;
		case "Kurotato":
			value = EEnableSystemType.Kurotato;
			return true;
		case "FlagChallenge":
			value = EEnableSystemType.FlagChallenge;
			return true;
		case "Flipper":
			value = EEnableSystemType.Flipper;
			return true;
		case "RogueTowerTrial":
			value = EEnableSystemType.RogueTowerTrial;
			return true;
		case "KuroSimpleCombatKillMonster":
			value = EEnableSystemType.KuroSimpleCombatKillMonster;
			return true;
		case "RoleTower":
			value = EEnableSystemType.RoleTower;
			return true;
		case "DarkTide":
			value = EEnableSystemType.DarkTide;
			return true;
		default:
			value = EEnableSystemType.GradingSystem;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[15]
		{
			"GradingSystem", "TrapDefense", "SurvivorsRouge", "GameDifficulty", "LinkSystem", "MotorRacing", "NightmareSettlement", "MotorFight", "Kurotato", "FlagChallenge",
			"Flipper", "RogueTowerTrial", "KuroSimpleCombatKillMonster", "RoleTower", "DarkTide"
		};
	}

	public static EEnableSystemType[] GetValues()
	{
		return new EEnableSystemType[15]
		{
			EEnableSystemType.GradingSystem,
			EEnableSystemType.TrapDefense,
			EEnableSystemType.SurvivorsRouge,
			EEnableSystemType.GameDifficulty,
			EEnableSystemType.LinkSystem,
			EEnableSystemType.MotorRacing,
			EEnableSystemType.NightmareSettlement,
			EEnableSystemType.MotorFight,
			EEnableSystemType.Kurotato,
			EEnableSystemType.FlagChallenge,
			EEnableSystemType.Flipper,
			EEnableSystemType.RogueTowerTrial,
			EEnableSystemType.KuroSimpleCombatKillMonster,
			EEnableSystemType.RoleTower,
			EEnableSystemType.DarkTide
		};
	}

	public static string[] GetNames()
	{
		return new string[15]
		{
			"GradingSystem", "TrapDefense", "SurvivorsRouge", "GameDifficulty", "LinkSystem", "MotorRacing", "NightmareSettlement", "MotorFight", "Kurotato", "FlagChallenge",
			"Flipper", "RogueTowerTrial", "KuroSimpleCombatKillMonster", "RoleTower", "DarkTide"
		};
	}
}
