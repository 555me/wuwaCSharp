using System;
using System.Collections.Generic;
using Aki.Protocol;

public class ActivityDailyAdventureDefine : IStaticVariableResetter
{
	public const int DAILY_ADVENTURE_PT_CONFIGID = 13;

	public static Dictionary<DailyAdventureTaskState, ERewardState> RewardStateResolver;

	static ActivityDailyAdventureDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		RewardStateResolver = new Dictionary<DailyAdventureTaskState, ERewardState>
		{
			{
				(DailyAdventureTaskState)0,
				ERewardState.Progress
			},
			{
				(DailyAdventureTaskState)1,
				ERewardState.FinishedAndUnClaimed
			},
			{
				(DailyAdventureTaskState)2,
				ERewardState.FinishedAndClaimed
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		RewardStateResolver = null;
	}
}
