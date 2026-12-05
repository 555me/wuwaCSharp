using System;

namespace Aki.TDConfigMgr.Quest;

public static class EQuestScheduleTypeExtensions
{
	public static string ToEnumString(this EQuestScheduleType value)
	{
		return value switch
		{
			EQuestScheduleType.None => "None", 
			EQuestScheduleType.ChildQuestCompleted => "ChildQuestCompleted", 
			EQuestScheduleType.EntityHP => "EntityHP", 
			EQuestScheduleType.Score => "Score", 
			EQuestScheduleType.ChildQuestCompletedCount => "ChildQuestCompletedCount", 
			EQuestScheduleType.TowerChallengeTitle => "TowerChallengeTitle", 
			EQuestScheduleType.RoleTowerChallengeTitle => "RoleTowerChallengeTitle", 
			EQuestScheduleType.Var => "Var", 
			EQuestScheduleType.MultiVar => "MultiVar", 
			EQuestScheduleType.TimeLeft => "TimeLeft", 
			EQuestScheduleType.Condition => "Condition", 
			EQuestScheduleType.ProgressValue => "ProgressValue", 
			EQuestScheduleType.DistanceValue => "DistanceValue", 
			_ => value.ToString(), 
		};
	}

	public static EQuestScheduleType FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EQuestScheduleType 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EQuestScheduleType value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EQuestScheduleType.None;
			return false;
		}
		switch (name)
		{
		case "None":
			value = EQuestScheduleType.None;
			return true;
		case "ChildQuestCompleted":
			value = EQuestScheduleType.ChildQuestCompleted;
			return true;
		case "EntityHP":
			value = EQuestScheduleType.EntityHP;
			return true;
		case "Score":
			value = EQuestScheduleType.Score;
			return true;
		case "ChildQuestCompletedCount":
			value = EQuestScheduleType.ChildQuestCompletedCount;
			return true;
		case "TowerChallengeTitle":
			value = EQuestScheduleType.TowerChallengeTitle;
			return true;
		case "RoleTowerChallengeTitle":
			value = EQuestScheduleType.RoleTowerChallengeTitle;
			return true;
		case "Var":
			value = EQuestScheduleType.Var;
			return true;
		case "MultiVar":
			value = EQuestScheduleType.MultiVar;
			return true;
		case "TimeLeft":
			value = EQuestScheduleType.TimeLeft;
			return true;
		case "Condition":
			value = EQuestScheduleType.Condition;
			return true;
		case "ProgressValue":
			value = EQuestScheduleType.ProgressValue;
			return true;
		case "DistanceValue":
			value = EQuestScheduleType.DistanceValue;
			return true;
		default:
			value = EQuestScheduleType.None;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[13]
		{
			"None", "ChildQuestCompleted", "EntityHP", "Score", "ChildQuestCompletedCount", "TowerChallengeTitle", "RoleTowerChallengeTitle", "Var", "MultiVar", "TimeLeft",
			"Condition", "ProgressValue", "DistanceValue"
		};
	}

	public static EQuestScheduleType[] GetValues()
	{
		return new EQuestScheduleType[13]
		{
			EQuestScheduleType.None,
			EQuestScheduleType.ChildQuestCompleted,
			EQuestScheduleType.EntityHP,
			EQuestScheduleType.Score,
			EQuestScheduleType.ChildQuestCompletedCount,
			EQuestScheduleType.TowerChallengeTitle,
			EQuestScheduleType.RoleTowerChallengeTitle,
			EQuestScheduleType.Var,
			EQuestScheduleType.MultiVar,
			EQuestScheduleType.TimeLeft,
			EQuestScheduleType.Condition,
			EQuestScheduleType.ProgressValue,
			EQuestScheduleType.DistanceValue
		};
	}

	public static string[] GetNames()
	{
		return new string[13]
		{
			"None", "ChildQuestCompleted", "EntityHP", "Score", "ChildQuestCompletedCount", "TowerChallengeTitle", "RoleTowerChallengeTitle", "Var", "MultiVar", "TimeLeft",
			"Condition", "ProgressValue", "DistanceValue"
		};
	}
}
