using System;

namespace CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;

public static class EPreWarmTxtExtensions
{
	public static string ToEnumString(this EPreWarmTxt value)
	{
		return value switch
		{
			EPreWarmTxt.RewardTxtUnFinish => "RestoreFrequency_Reward_0", 
			EPreWarmTxt.RewardTxtFinished => "RestoreFrequency_Reward_1", 
			EPreWarmTxt.BtnLockTimeTxt => "RestoreFrequency_Unlock_0", 
			EPreWarmTxt.BtnLockQuestTxt => "RestoreFrequency_Unlock_1", 
			EPreWarmTxt.TitleUnlock => "RestoreFrequency_Title_0", 
			_ => value.ToString(), 
		};
	}

	public static EPreWarmTxt FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EPreWarmTxt 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EPreWarmTxt value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EPreWarmTxt.RewardTxtUnFinish;
			return false;
		}
		switch (name)
		{
		case "RestoreFrequency_Reward_0":
			value = EPreWarmTxt.RewardTxtUnFinish;
			return true;
		case "RestoreFrequency_Reward_1":
			value = EPreWarmTxt.RewardTxtFinished;
			return true;
		case "RestoreFrequency_Unlock_0":
			value = EPreWarmTxt.BtnLockTimeTxt;
			return true;
		case "RestoreFrequency_Unlock_1":
			value = EPreWarmTxt.BtnLockQuestTxt;
			return true;
		case "RestoreFrequency_Title_0":
			value = EPreWarmTxt.TitleUnlock;
			return true;
		default:
			value = EPreWarmTxt.RewardTxtUnFinish;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[5] { "RestoreFrequency_Reward_0", "RestoreFrequency_Reward_1", "RestoreFrequency_Unlock_0", "RestoreFrequency_Unlock_1", "RestoreFrequency_Title_0" };
	}

	public static EPreWarmTxt[] GetValues()
	{
		return new EPreWarmTxt[5]
		{
			EPreWarmTxt.RewardTxtUnFinish,
			EPreWarmTxt.RewardTxtFinished,
			EPreWarmTxt.BtnLockTimeTxt,
			EPreWarmTxt.BtnLockQuestTxt,
			EPreWarmTxt.TitleUnlock
		};
	}

	public static string[] GetNames()
	{
		return new string[5] { "RewardTxtUnFinish", "RewardTxtFinished", "BtnLockTimeTxt", "BtnLockQuestTxt", "TitleUnlock" };
	}
}
