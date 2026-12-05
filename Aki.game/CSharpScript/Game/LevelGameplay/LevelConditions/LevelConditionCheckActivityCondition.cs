using Aki.Config;
using CSharpScript.Game.Module.ActivityCondition;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckActivityCondition : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		int conditionId = int.Parse(inConditionInfo.GetLimitParams("ActivityConditionId"));
		return ActivityConditionCenter.Instance.CheckCondition(conditionId);
	}
}
