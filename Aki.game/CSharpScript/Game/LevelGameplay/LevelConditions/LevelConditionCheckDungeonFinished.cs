using Aki.Config;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDungeonFinished : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("InstanceId");
		if (limitParams == null)
		{
			return false;
		}
		string limitParams2 = inConditionInfo.GetLimitParams("Finish");
		if (limitParams == null)
		{
			return false;
		}
		int instanceId = int.Parse(limitParams);
		return int.Parse(limitParams2) == 1 == ExchangeRewardModel.Instance?.IsFinishInstance(instanceId);
	}
}
