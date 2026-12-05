using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDangoBrawlLevelPassed : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("ActivityId");
		string limitParams2 = inConditionInfo.GetLimitParams("LevelId");
		if (limitParams == null || limitParams2 == null)
		{
			return false;
		}
		DangoBrawlOutGameData dangoBrawlOutGameData = (ActivityModel.Instance.GetActivityById(int.Parse(limitParams)) as ActivityDangoBrawlData)?.GetOutGameData();
		if (dangoBrawlOutGameData == null)
		{
			return false;
		}
		return dangoBrawlOutGameData.GetLevelData(int.Parse(limitParams2))?.IsPassed ?? false;
	}
}
