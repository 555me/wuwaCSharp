using System;

namespace Aki.TDConfigMgr.Quest;

public static class ERoleTowerSystemVarTypeExtensions
{
	public static string ToEnumString(this ERoleTowerSystemVarType value)
	{
		return value switch
		{
			ERoleTowerSystemVarType.Batch => "Batch", 
			ERoleTowerSystemVarType.MaxBatch => "MaxBatch", 
			ERoleTowerSystemVarType.IsLastFloor => "IsLastFloor", 
			ERoleTowerSystemVarType.CurrentFloorId => "CurrentFloorId", 
			ERoleTowerSystemVarType.IsMainRoleDead => "IsMainRoleDead", 
			ERoleTowerSystemVarType.IsChallengeTimeExhausted => "IsChallengeTimeExhausted", 
			_ => value.ToString(), 
		};
	}

	public static ERoleTowerSystemVarType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERoleTowerSystemVarType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERoleTowerSystemVarType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERoleTowerSystemVarType.Batch;
			return false;
		}
		switch (name)
		{
		case "Batch":
			value = ERoleTowerSystemVarType.Batch;
			return true;
		case "MaxBatch":
			value = ERoleTowerSystemVarType.MaxBatch;
			return true;
		case "IsLastFloor":
			value = ERoleTowerSystemVarType.IsLastFloor;
			return true;
		case "CurrentFloorId":
			value = ERoleTowerSystemVarType.CurrentFloorId;
			return true;
		case "IsMainRoleDead":
			value = ERoleTowerSystemVarType.IsMainRoleDead;
			return true;
		case "IsChallengeTimeExhausted":
			value = ERoleTowerSystemVarType.IsChallengeTimeExhausted;
			return true;
		default:
			value = ERoleTowerSystemVarType.Batch;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[6] { "Batch", "MaxBatch", "IsLastFloor", "CurrentFloorId", "IsMainRoleDead", "IsChallengeTimeExhausted" };
	}

	public static ERoleTowerSystemVarType[] GetValues()
	{
		return new ERoleTowerSystemVarType[6]
		{
			ERoleTowerSystemVarType.Batch,
			ERoleTowerSystemVarType.MaxBatch,
			ERoleTowerSystemVarType.IsLastFloor,
			ERoleTowerSystemVarType.CurrentFloorId,
			ERoleTowerSystemVarType.IsMainRoleDead,
			ERoleTowerSystemVarType.IsChallengeTimeExhausted
		};
	}

	public static string[] GetNames()
	{
		return new string[6] { "Batch", "MaxBatch", "IsLastFloor", "CurrentFloorId", "IsMainRoleDead", "IsChallengeTimeExhausted" };
	}
}
