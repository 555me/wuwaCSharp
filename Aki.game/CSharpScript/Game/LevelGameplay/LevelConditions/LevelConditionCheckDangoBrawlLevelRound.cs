using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDangoBrawlLevelRound : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("ActivityId");
		string limitParams2 = inConditionInfo.GetLimitParams("LevelId");
		string limitParams3 = inConditionInfo.GetLimitParams("RoundNum");
		if (limitParams == null || limitParams2 == null || limitParams3 == null)
		{
			return false;
		}
		DangoBrawlInstBaseNotify val = (ActivityModel.Instance.GetActivityById(int.Parse(limitParams)) as ActivityDangoBrawlData)?.InstBase;
		if (val == null)
		{
			return false;
		}
		if (val.ChallengeId == int.Parse(limitParams2))
		{
			return val.RoundNum == int.Parse(limitParams3);
		}
		return false;
	}
}
