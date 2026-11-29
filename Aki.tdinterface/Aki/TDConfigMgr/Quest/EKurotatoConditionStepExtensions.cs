using System;

namespace Aki.TDConfigMgr.Quest;

public static class EKurotatoConditionStepExtensions
{
	public static string ToEnumString(this EKurotatoConditionStep value)
	{
		return value switch
		{
			EKurotatoConditionStep.Prepare => "Prepare", 
			EKurotatoConditionStep.Battle => "Battle", 
			EKurotatoConditionStep.End => "End", 
			EKurotatoConditionStep.SaveRole => "SaveRole", 
			EKurotatoConditionStep.ChestReward => "ChestReward", 
			EKurotatoConditionStep.UpgradeReward => "UpgradeReward", 
			EKurotatoConditionStep.Shopping => "Shopping", 
			EKurotatoConditionStep.UpdateBatch => "UpdateBatch", 
			_ => value.ToString(), 
		};
	}

	public static EKurotatoConditionStep FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EKurotatoConditionStep 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EKurotatoConditionStep value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EKurotatoConditionStep.Prepare;
			return false;
		}
		switch (name)
		{
		case "Prepare":
			value = EKurotatoConditionStep.Prepare;
			return true;
		case "Battle":
			value = EKurotatoConditionStep.Battle;
			return true;
		case "End":
			value = EKurotatoConditionStep.End;
			return true;
		case "SaveRole":
			value = EKurotatoConditionStep.SaveRole;
			return true;
		case "ChestReward":
			value = EKurotatoConditionStep.ChestReward;
			return true;
		case "UpgradeReward":
			value = EKurotatoConditionStep.UpgradeReward;
			return true;
		case "Shopping":
			value = EKurotatoConditionStep.Shopping;
			return true;
		case "UpdateBatch":
			value = EKurotatoConditionStep.UpdateBatch;
			return true;
		default:
			value = EKurotatoConditionStep.Prepare;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[8] { "Prepare", "Battle", "End", "SaveRole", "ChestReward", "UpgradeReward", "Shopping", "UpdateBatch" };
	}

	public static EKurotatoConditionStep[] GetValues()
	{
		return new EKurotatoConditionStep[8]
		{
			EKurotatoConditionStep.Prepare,
			EKurotatoConditionStep.Battle,
			EKurotatoConditionStep.End,
			EKurotatoConditionStep.SaveRole,
			EKurotatoConditionStep.ChestReward,
			EKurotatoConditionStep.UpgradeReward,
			EKurotatoConditionStep.Shopping,
			EKurotatoConditionStep.UpdateBatch
		};
	}

	public static string[] GetNames()
	{
		return new string[8] { "Prepare", "Battle", "End", "SaveRole", "ChestReward", "UpgradeReward", "Shopping", "UpdateBatch" };
	}
}
