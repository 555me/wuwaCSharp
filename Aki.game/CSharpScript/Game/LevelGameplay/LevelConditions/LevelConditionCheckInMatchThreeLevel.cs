using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckInMatchThreeLevel : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("LevelId");
		if (limitParams == null)
		{
			return false;
		}
		MatchThreeGameplayContext context = MatchThreeController.Instance.Context;
		if (context != null)
		{
			return context.LevelId == int.Parse(limitParams);
		}
		return false;
	}
}
