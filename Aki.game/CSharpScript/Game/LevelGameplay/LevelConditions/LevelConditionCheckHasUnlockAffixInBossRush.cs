using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckHasUnlockAffixInBossRush : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		int num = int.Parse(inConditionInfo.GetLimitParams("ActivityId"));
		if (num == 0)
		{
			return false;
		}
		return (ActivityModel.Instance.GetActivityById(num) as BossRushData).GetUnlockedBuffIndices().Length > 1;
	}
}
