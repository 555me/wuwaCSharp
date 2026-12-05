using System;

namespace Aki.TDConfigMgr.Quest;

public static class ERogueTowerTrialSystemVarTypeExtensions
{
	public static string ToEnumString(this ERogueTowerTrialSystemVarType value)
	{
		return value switch
		{
			ERogueTowerTrialSystemVarType.KillBoss1 => "KillBoss1", 
			ERogueTowerTrialSystemVarType.KillBoss2 => "KillBoss2", 
			ERogueTowerTrialSystemVarType.KillBoss3 => "KillBoss3", 
			ERogueTowerTrialSystemVarType.KillBoss4 => "KillBoss4", 
			ERogueTowerTrialSystemVarType.UnlockBoss5 => "UnlockBoss5", 
			ERogueTowerTrialSystemVarType.LevelPhase => "LevelPhase", 
			ERogueTowerTrialSystemVarType.TotalProgress => "TotalProgress", 
			ERogueTowerTrialSystemVarType.CurProgress => "CurProgress", 
			ERogueTowerTrialSystemVarType.CurChosenBoss => "CurChosenBoss", 
			ERogueTowerTrialSystemVarType.IsPlayerDead => "IsPlayerDead", 
			_ => value.ToString(), 
		};
	}

	public static ERogueTowerTrialSystemVarType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERogueTowerTrialSystemVarType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERogueTowerTrialSystemVarType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERogueTowerTrialSystemVarType.KillBoss1;
			return false;
		}
		switch (name)
		{
		case "KillBoss1":
			value = ERogueTowerTrialSystemVarType.KillBoss1;
			return true;
		case "KillBoss2":
			value = ERogueTowerTrialSystemVarType.KillBoss2;
			return true;
		case "KillBoss3":
			value = ERogueTowerTrialSystemVarType.KillBoss3;
			return true;
		case "KillBoss4":
			value = ERogueTowerTrialSystemVarType.KillBoss4;
			return true;
		case "UnlockBoss5":
			value = ERogueTowerTrialSystemVarType.UnlockBoss5;
			return true;
		case "LevelPhase":
			value = ERogueTowerTrialSystemVarType.LevelPhase;
			return true;
		case "TotalProgress":
			value = ERogueTowerTrialSystemVarType.TotalProgress;
			return true;
		case "CurProgress":
			value = ERogueTowerTrialSystemVarType.CurProgress;
			return true;
		case "CurChosenBoss":
			value = ERogueTowerTrialSystemVarType.CurChosenBoss;
			return true;
		case "IsPlayerDead":
			value = ERogueTowerTrialSystemVarType.IsPlayerDead;
			return true;
		default:
			value = ERogueTowerTrialSystemVarType.KillBoss1;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[10] { "KillBoss1", "KillBoss2", "KillBoss3", "KillBoss4", "UnlockBoss5", "LevelPhase", "TotalProgress", "CurProgress", "CurChosenBoss", "IsPlayerDead" };
	}

	public static ERogueTowerTrialSystemVarType[] GetValues()
	{
		return new ERogueTowerTrialSystemVarType[10]
		{
			ERogueTowerTrialSystemVarType.KillBoss1,
			ERogueTowerTrialSystemVarType.KillBoss2,
			ERogueTowerTrialSystemVarType.KillBoss3,
			ERogueTowerTrialSystemVarType.KillBoss4,
			ERogueTowerTrialSystemVarType.UnlockBoss5,
			ERogueTowerTrialSystemVarType.LevelPhase,
			ERogueTowerTrialSystemVarType.TotalProgress,
			ERogueTowerTrialSystemVarType.CurProgress,
			ERogueTowerTrialSystemVarType.CurChosenBoss,
			ERogueTowerTrialSystemVarType.IsPlayerDead
		};
	}

	public static string[] GetNames()
	{
		return new string[10] { "KillBoss1", "KillBoss2", "KillBoss3", "KillBoss4", "UnlockBoss5", "LevelPhase", "TotalProgress", "CurProgress", "CurChosenBoss", "IsPlayerDead" };
	}
}
