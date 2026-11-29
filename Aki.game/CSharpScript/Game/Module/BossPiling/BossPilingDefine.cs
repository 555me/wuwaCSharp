using System;
using System.Collections.Generic;
using Aki.Protocol;

namespace CSharpScript.Game.Module.BossPiling;

public class BossPilingDefine : IStaticVariableResetter
{
	public static Dictionary<int, string> BossPilingScoreTexMap;

	public static Dictionary<ConditionTaskState, EActivityRewardState> BossPilingTaskStateToRewardStateResolver;

	public static Dictionary<ConditionTaskState, string> BossPilingTaskStateToRewardText;

	static BossPilingDefine()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		BossPilingScoreTexMap = new Dictionary<int, string>
		{
			{ 1, "SP_BossPilingBossSelectScoreB" },
			{ 2, "SP_BossPilingBossSelectScoreA" },
			{ 3, "SP_BossPilingBossSelectScoreS" },
			{ 4, "SP_BossPilingBossSelectScoreSS" }
		};
		BossPilingTaskStateToRewardStateResolver = new Dictionary<ConditionTaskState, EActivityRewardState>
		{
			{
				(ConditionTaskState)0,
				EActivityRewardState.Disabled
			},
			{
				(ConditionTaskState)1,
				EActivityRewardState.Enable
			},
			{
				(ConditionTaskState)2,
				EActivityRewardState.Claimed
			}
		};
		BossPilingTaskStateToRewardText = new Dictionary<ConditionTaskState, string>
		{
			{
				(ConditionTaskState)0,
				"BossPilingActivity_Reward13"
			},
			{
				(ConditionTaskState)1,
				"BossPilingActivity_Reward12"
			},
			{
				(ConditionTaskState)2,
				"BossPilingActivity_Reward12"
			}
		};
	}

	public static void ResetStaticDefaultValue()
	{
		BossPilingScoreTexMap = null;
		BossPilingTaskStateToRewardStateResolver = null;
		BossPilingTaskStateToRewardText = null;
	}
}
