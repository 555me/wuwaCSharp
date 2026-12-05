using Aki.Config;
using CSharpScript.Game.Module.PermanentRogue;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckMovieRogueFinishedEndingCount : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		int newSeasonId = ActivityPermanentRogueModel.Instance.GetNewSeasonId();
		string limitParams = inConditionInfo.GetLimitParams("TargetCount");
		int num = ((limitParams != null) ? int.Parse(limitParams) : 0);
		return ActivityPermanentRogueModel.Instance.GetEndingCount(newSeasonId)[0] >= num;
	}
}
