using System;

namespace Aki.TDConfigMgr.Quest;

public static class ETrapDefenseConditionStepExtensions
{
	public static string ToEnumString(this ETrapDefenseConditionStep value)
	{
		return value switch
		{
			ETrapDefenseConditionStep.Reward => "Reward", 
			ETrapDefenseConditionStep.MapChange => "MapChange", 
			ETrapDefenseConditionStep.Preview => "Preview", 
			ETrapDefenseConditionStep.SpawnMonster => "SpawnMonster", 
			ETrapDefenseConditionStep.LoadAndRestoreMap => "LoadAndRestoreMap", 
			_ => value.ToString(), 
		};
	}

	public static ETrapDefenseConditionStep FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ETrapDefenseConditionStep 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ETrapDefenseConditionStep value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ETrapDefenseConditionStep.Reward;
			return false;
		}
		switch (name)
		{
		case "Reward":
			value = ETrapDefenseConditionStep.Reward;
			return true;
		case "MapChange":
			value = ETrapDefenseConditionStep.MapChange;
			return true;
		case "Preview":
			value = ETrapDefenseConditionStep.Preview;
			return true;
		case "SpawnMonster":
			value = ETrapDefenseConditionStep.SpawnMonster;
			return true;
		case "LoadAndRestoreMap":
			value = ETrapDefenseConditionStep.LoadAndRestoreMap;
			return true;
		default:
			value = ETrapDefenseConditionStep.Reward;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Reward", "MapChange", "Preview", "SpawnMonster", "LoadAndRestoreMap" };
	}

	public static ETrapDefenseConditionStep[] GetValues()
	{
		return new ETrapDefenseConditionStep[5]
		{
			ETrapDefenseConditionStep.Reward,
			ETrapDefenseConditionStep.MapChange,
			ETrapDefenseConditionStep.Preview,
			ETrapDefenseConditionStep.SpawnMonster,
			ETrapDefenseConditionStep.LoadAndRestoreMap
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Reward", "MapChange", "Preview", "SpawnMonster", "LoadAndRestoreMap" };
	}
}
