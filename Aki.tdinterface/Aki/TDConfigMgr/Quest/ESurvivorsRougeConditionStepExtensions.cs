using System;

namespace Aki.TDConfigMgr.Quest;

public static class ESurvivorsRougeConditionStepExtensions
{
	public static string ToEnumString(this ESurvivorsRougeConditionStep value)
	{
		return value switch
		{
			ESurvivorsRougeConditionStep.Prepare => "Prepare", 
			ESurvivorsRougeConditionStep.Battle => "Battle", 
			ESurvivorsRougeConditionStep.End => "End", 
			ESurvivorsRougeConditionStep.ChestReward => "ChestReward", 
			ESurvivorsRougeConditionStep.ChooseWeapon => "ChooseWeapon", 
			ESurvivorsRougeConditionStep.ChooseItem => "ChooseItem", 
			ESurvivorsRougeConditionStep.Shopping => "Shopping", 
			_ => value.ToString(), 
		};
	}

	public static ESurvivorsRougeConditionStep FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ESurvivorsRougeConditionStep 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ESurvivorsRougeConditionStep value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ESurvivorsRougeConditionStep.Prepare;
			return false;
		}
		switch (name)
		{
		case "Prepare":
			value = ESurvivorsRougeConditionStep.Prepare;
			return true;
		case "Battle":
			value = ESurvivorsRougeConditionStep.Battle;
			return true;
		case "End":
			value = ESurvivorsRougeConditionStep.End;
			return true;
		case "ChestReward":
			value = ESurvivorsRougeConditionStep.ChestReward;
			return true;
		case "ChooseWeapon":
			value = ESurvivorsRougeConditionStep.ChooseWeapon;
			return true;
		case "ChooseItem":
			value = ESurvivorsRougeConditionStep.ChooseItem;
			return true;
		case "Shopping":
			value = ESurvivorsRougeConditionStep.Shopping;
			return true;
		default:
			value = ESurvivorsRougeConditionStep.Prepare;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[7] { "Prepare", "Battle", "End", "ChestReward", "ChooseWeapon", "ChooseItem", "Shopping" };
	}

	public static ESurvivorsRougeConditionStep[] GetValues()
	{
		return new ESurvivorsRougeConditionStep[7]
		{
			ESurvivorsRougeConditionStep.Prepare,
			ESurvivorsRougeConditionStep.Battle,
			ESurvivorsRougeConditionStep.End,
			ESurvivorsRougeConditionStep.ChestReward,
			ESurvivorsRougeConditionStep.ChooseWeapon,
			ESurvivorsRougeConditionStep.ChooseItem,
			ESurvivorsRougeConditionStep.Shopping
		};
	}

	public static string[] GetNames()
	{
		return new string[7] { "Prepare", "Battle", "End", "ChestReward", "ChooseWeapon", "ChooseItem", "Shopping" };
	}
}
