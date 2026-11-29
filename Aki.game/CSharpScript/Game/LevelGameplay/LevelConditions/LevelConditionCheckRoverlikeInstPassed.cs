using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckRoverlikeInstPassed : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("InstId");
		if (string.IsNullOrEmpty(limitParams))
		{
			return false;
		}
		string limitParams2 = inConditionInfo.GetLimitParams("Passed");
		if (string.IsNullOrEmpty(limitParams2))
		{
			return false;
		}
		RoverlikeLevelSelectData roverlikeLevelSelectData = RoverlikeActivityController.Instance?.GetCurrentActivityData()?.LevelSelectData;
		if (roverlikeLevelSelectData == null)
		{
			return false;
		}
		bool flag = int.Parse(limitParams2) == 1;
		return roverlikeLevelSelectData.IsPassed(int.Parse(limitParams)) == flag;
	}
}
