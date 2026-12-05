using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETrapDefenseSystemVarTypeExtensions
{
	public static string ToEnumString(this ETrapDefenseSystemVarType value)
	{
		return value switch
		{
			ETrapDefenseSystemVarType.Health => "Health", 
			ETrapDefenseSystemVarType.Gold => "Gold", 
			ETrapDefenseSystemVarType.MaxBatch => "MaxBatch", 
			ETrapDefenseSystemVarType.Batch => "Batch", 
			ETrapDefenseSystemVarType.TrapCount => "TrapCount", 
			ETrapDefenseSystemVarType.MaxTrapCount => "MaxTrapCount", 
			ETrapDefenseSystemVarType.EnemyRemain => "EnemyRemain", 
			ETrapDefenseSystemVarType.MapChangeCount => "MapChangeCount", 
			ETrapDefenseSystemVarType.SpawnMonsterStepCompleteCount => "SpawnMonsterStepCompleteCount", 
			_ => value.ToString(), 
		};
	}

	public static ETrapDefenseSystemVarType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETrapDefenseSystemVarType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETrapDefenseSystemVarType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETrapDefenseSystemVarType.Health;
			return false;
		}
		switch (name)
		{
		case "Health":
			value = ETrapDefenseSystemVarType.Health;
			return true;
		case "Gold":
			value = ETrapDefenseSystemVarType.Gold;
			return true;
		case "MaxBatch":
			value = ETrapDefenseSystemVarType.MaxBatch;
			return true;
		case "Batch":
			value = ETrapDefenseSystemVarType.Batch;
			return true;
		case "TrapCount":
			value = ETrapDefenseSystemVarType.TrapCount;
			return true;
		case "MaxTrapCount":
			value = ETrapDefenseSystemVarType.MaxTrapCount;
			return true;
		case "EnemyRemain":
			value = ETrapDefenseSystemVarType.EnemyRemain;
			return true;
		case "MapChangeCount":
			value = ETrapDefenseSystemVarType.MapChangeCount;
			return true;
		case "SpawnMonsterStepCompleteCount":
			value = ETrapDefenseSystemVarType.SpawnMonsterStepCompleteCount;
			return true;
		default:
			value = ETrapDefenseSystemVarType.Health;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[9] { "Health", "Gold", "MaxBatch", "Batch", "TrapCount", "MaxTrapCount", "EnemyRemain", "MapChangeCount", "SpawnMonsterStepCompleteCount" };
	}

	public static ETrapDefenseSystemVarType[] GetValues()
	{
		return new ETrapDefenseSystemVarType[9]
		{
			ETrapDefenseSystemVarType.Health,
			ETrapDefenseSystemVarType.Gold,
			ETrapDefenseSystemVarType.MaxBatch,
			ETrapDefenseSystemVarType.Batch,
			ETrapDefenseSystemVarType.TrapCount,
			ETrapDefenseSystemVarType.MaxTrapCount,
			ETrapDefenseSystemVarType.EnemyRemain,
			ETrapDefenseSystemVarType.MapChangeCount,
			ETrapDefenseSystemVarType.SpawnMonsterStepCompleteCount
		};
	}

	public static string[] GetNames()
	{
		return new string[9] { "Health", "Gold", "MaxBatch", "Batch", "TrapCount", "MaxTrapCount", "EnemyRemain", "MapChangeCount", "SpawnMonsterStepCompleteCount" };
	}
}
