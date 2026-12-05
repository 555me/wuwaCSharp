using System;

namespace Aki.TDConfigMgr.Quest;

public static class ESurvivorsRougeSystemVarTypeExtensions
{
	public static string ToEnumString(this ESurvivorsRougeSystemVarType value)
	{
		return value switch
		{
			ESurvivorsRougeSystemVarType.Gold => "Gold", 
			ESurvivorsRougeSystemVarType.Batch => "Batch", 
			ESurvivorsRougeSystemVarType.MaxBatch => "MaxBatch", 
			ESurvivorsRougeSystemVarType.EndlessBatchLimit => "EndlessBatchLimit", 
			ESurvivorsRougeSystemVarType.TreasureBoxCount => "TreasureBoxCount", 
			ESurvivorsRougeSystemVarType.ConsecutiveKillCount => "ConsecutiveKillCount", 
			ESurvivorsRougeSystemVarType.GoldGainEfficiency => "GoldGainEfficiency", 
			ESurvivorsRougeSystemVarType.LoopCountOfBatch => "LoopCountOfBatch", 
			ESurvivorsRougeSystemVarType.CurLoopOfCurBatch => "CurLoopOfCurBatch", 
			_ => value.ToString(), 
		};
	}

	public static ESurvivorsRougeSystemVarType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESurvivorsRougeSystemVarType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESurvivorsRougeSystemVarType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESurvivorsRougeSystemVarType.Gold;
			return false;
		}
		switch (name)
		{
		case "Gold":
			value = ESurvivorsRougeSystemVarType.Gold;
			return true;
		case "Batch":
			value = ESurvivorsRougeSystemVarType.Batch;
			return true;
		case "MaxBatch":
			value = ESurvivorsRougeSystemVarType.MaxBatch;
			return true;
		case "EndlessBatchLimit":
			value = ESurvivorsRougeSystemVarType.EndlessBatchLimit;
			return true;
		case "TreasureBoxCount":
			value = ESurvivorsRougeSystemVarType.TreasureBoxCount;
			return true;
		case "ConsecutiveKillCount":
			value = ESurvivorsRougeSystemVarType.ConsecutiveKillCount;
			return true;
		case "GoldGainEfficiency":
			value = ESurvivorsRougeSystemVarType.GoldGainEfficiency;
			return true;
		case "LoopCountOfBatch":
			value = ESurvivorsRougeSystemVarType.LoopCountOfBatch;
			return true;
		case "CurLoopOfCurBatch":
			value = ESurvivorsRougeSystemVarType.CurLoopOfCurBatch;
			return true;
		default:
			value = ESurvivorsRougeSystemVarType.Gold;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[9] { "Gold", "Batch", "MaxBatch", "EndlessBatchLimit", "TreasureBoxCount", "ConsecutiveKillCount", "GoldGainEfficiency", "LoopCountOfBatch", "CurLoopOfCurBatch" };
	}

	public static ESurvivorsRougeSystemVarType[] GetValues()
	{
		return new ESurvivorsRougeSystemVarType[9]
		{
			ESurvivorsRougeSystemVarType.Gold,
			ESurvivorsRougeSystemVarType.Batch,
			ESurvivorsRougeSystemVarType.MaxBatch,
			ESurvivorsRougeSystemVarType.EndlessBatchLimit,
			ESurvivorsRougeSystemVarType.TreasureBoxCount,
			ESurvivorsRougeSystemVarType.ConsecutiveKillCount,
			ESurvivorsRougeSystemVarType.GoldGainEfficiency,
			ESurvivorsRougeSystemVarType.LoopCountOfBatch,
			ESurvivorsRougeSystemVarType.CurLoopOfCurBatch
		};
	}

	public static string[] GetNames()
	{
		return new string[9] { "Gold", "Batch", "MaxBatch", "EndlessBatchLimit", "TreasureBoxCount", "ConsecutiveKillCount", "GoldGainEfficiency", "LoopCountOfBatch", "CurLoopOfCurBatch" };
	}
}
