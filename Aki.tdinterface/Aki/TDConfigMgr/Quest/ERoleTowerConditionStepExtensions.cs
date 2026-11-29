using System;

namespace Aki.TDConfigMgr.Quest;

public static class ERoleTowerConditionStepExtensions
{
	public static string ToEnumString(this ERoleTowerConditionStep value)
	{
		return value switch
		{
			ERoleTowerConditionStep.Prepare => "Prepare", 
			ERoleTowerConditionStep.Battle => "Battle", 
			ERoleTowerConditionStep.Settle => "Settle", 
			ERoleTowerConditionStep.TeamUpgrade => "TeamUpgrade", 
			ERoleTowerConditionStep.LoadSubLevel => "LoadSubLevel", 
			_ => value.ToString(), 
		};
	}

	public static ERoleTowerConditionStep FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERoleTowerConditionStep 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERoleTowerConditionStep value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERoleTowerConditionStep.Prepare;
			return false;
		}
		switch (name)
		{
		case "Prepare":
			value = ERoleTowerConditionStep.Prepare;
			return true;
		case "Battle":
			value = ERoleTowerConditionStep.Battle;
			return true;
		case "Settle":
			value = ERoleTowerConditionStep.Settle;
			return true;
		case "TeamUpgrade":
			value = ERoleTowerConditionStep.TeamUpgrade;
			return true;
		case "LoadSubLevel":
			value = ERoleTowerConditionStep.LoadSubLevel;
			return true;
		default:
			value = ERoleTowerConditionStep.Prepare;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "Prepare", "Battle", "Settle", "TeamUpgrade", "LoadSubLevel" };
	}

	public static ERoleTowerConditionStep[] GetValues()
	{
		return new ERoleTowerConditionStep[5]
		{
			ERoleTowerConditionStep.Prepare,
			ERoleTowerConditionStep.Battle,
			ERoleTowerConditionStep.Settle,
			ERoleTowerConditionStep.TeamUpgrade,
			ERoleTowerConditionStep.LoadSubLevel
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "Prepare", "Battle", "Settle", "TeamUpgrade", "LoadSubLevel" };
	}
}
