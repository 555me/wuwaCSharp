using Aki.Config;
using Aki.Protocol;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckNewPlayerSupportV2 : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("Has");
		if (limitParams == null)
		{
			return false;
		}
		bool flag = int.Parse(limitParams) == 1;
		return ActivityModel.Instance.GetCurrentActivitiesByType((ActivityType)108).Count > 0 == flag;
	}
}
