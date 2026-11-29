using System;

namespace CSharpScript.Game.Module.Kurotato;

public static class EKurotatoSystemVarTypeExtensions
{
	public static string ToEnumString(this EKurotatoSystemVarType value)
	{
		return value switch
		{
			EKurotatoSystemVarType.Gold => "Gold", 
			EKurotatoSystemVarType.SpareGold => "SpareGold", 
			EKurotatoSystemVarType.RoleLevel => "RoleLevel", 
			EKurotatoSystemVarType.TotalRoleExp => "TotalRoleExp", 
			EKurotatoSystemVarType.Batch => "Batch", 
			EKurotatoSystemVarType.RealBatch => "RealBatch", 
			EKurotatoSystemVarType.BatchType => "BatchType", 
			EKurotatoSystemVarType.BatchConfigId => "BatchConfigId", 
			EKurotatoSystemVarType.MaxBatch => "MaxBatch", 
			EKurotatoSystemVarType.TreasureBoxCount => "TreasureBoxCount", 
			EKurotatoSystemVarType.UpgradeCount => "UpgradeCount", 
			EKurotatoSystemVarType.ConsecutiveKillCount => "ConsecutiveKillCount", 
			EKurotatoSystemVarType.GoldGainEfficiency => "GoldGainEfficiency", 
			EKurotatoSystemVarType.NeedRollback => "NeedRollback", 
			_ => value.ToString(), 
		};
	}

	public static EKurotatoSystemVarType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EKurotatoSystemVarType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EKurotatoSystemVarType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EKurotatoSystemVarType.Gold;
			return false;
		}
		switch (name)
		{
		case "Gold":
			value = EKurotatoSystemVarType.Gold;
			return true;
		case "SpareGold":
			value = EKurotatoSystemVarType.SpareGold;
			return true;
		case "RoleLevel":
			value = EKurotatoSystemVarType.RoleLevel;
			return true;
		case "TotalRoleExp":
			value = EKurotatoSystemVarType.TotalRoleExp;
			return true;
		case "Batch":
			value = EKurotatoSystemVarType.Batch;
			return true;
		case "RealBatch":
			value = EKurotatoSystemVarType.RealBatch;
			return true;
		case "BatchType":
			value = EKurotatoSystemVarType.BatchType;
			return true;
		case "BatchConfigId":
			value = EKurotatoSystemVarType.BatchConfigId;
			return true;
		case "MaxBatch":
			value = EKurotatoSystemVarType.MaxBatch;
			return true;
		case "TreasureBoxCount":
			value = EKurotatoSystemVarType.TreasureBoxCount;
			return true;
		case "UpgradeCount":
			value = EKurotatoSystemVarType.UpgradeCount;
			return true;
		case "ConsecutiveKillCount":
			value = EKurotatoSystemVarType.ConsecutiveKillCount;
			return true;
		case "GoldGainEfficiency":
			value = EKurotatoSystemVarType.GoldGainEfficiency;
			return true;
		case "NeedRollback":
			value = EKurotatoSystemVarType.NeedRollback;
			return true;
		default:
			value = EKurotatoSystemVarType.Gold;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[14]
		{
			"Gold", "SpareGold", "RoleLevel", "TotalRoleExp", "Batch", "RealBatch", "BatchType", "BatchConfigId", "MaxBatch", "TreasureBoxCount",
			"UpgradeCount", "ConsecutiveKillCount", "GoldGainEfficiency", "NeedRollback"
		};
	}

	public static EKurotatoSystemVarType[] GetValues()
	{
		return new EKurotatoSystemVarType[14]
		{
			EKurotatoSystemVarType.Gold,
			EKurotatoSystemVarType.SpareGold,
			EKurotatoSystemVarType.RoleLevel,
			EKurotatoSystemVarType.TotalRoleExp,
			EKurotatoSystemVarType.Batch,
			EKurotatoSystemVarType.RealBatch,
			EKurotatoSystemVarType.BatchType,
			EKurotatoSystemVarType.BatchConfigId,
			EKurotatoSystemVarType.MaxBatch,
			EKurotatoSystemVarType.TreasureBoxCount,
			EKurotatoSystemVarType.UpgradeCount,
			EKurotatoSystemVarType.ConsecutiveKillCount,
			EKurotatoSystemVarType.GoldGainEfficiency,
			EKurotatoSystemVarType.NeedRollback
		};
	}

	public static string[] GetNames()
	{
		return new string[14]
		{
			"Gold", "SpareGold", "RoleLevel", "TotalRoleExp", "Batch", "RealBatch", "BatchType", "BatchConfigId", "MaxBatch", "TreasureBoxCount",
			"UpgradeCount", "ConsecutiveKillCount", "GoldGainEfficiency", "NeedRollback"
		};
	}
}
