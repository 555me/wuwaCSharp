using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckMatchThreeLevelUnlocked : LevelConditionBase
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
		ActivityMatchThreeData matchThreeData = ActivityMatchThreeController.Instance.GetMatchThreeData();
		if (matchThreeData == null)
		{
			return false;
		}
		int challengeId = int.Parse(limitParams);
		if (matchThreeData.CheckPreChallengeComplete(challengeId))
		{
			return matchThreeData.CheckChallengeIsOpen(challengeId);
		}
		return false;
	}
}
