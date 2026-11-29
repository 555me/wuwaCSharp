using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckActivityOpen : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		string limitParams = inConditionInfo.GetLimitParams("ActivityId");
		if (limitParams == null)
		{
			return false;
		}
		int id = int.Parse(limitParams);
		ActivityBaseData activityById = ActivityModel.Instance.GetActivityById(id);
		if (activityById != null)
		{
			return !activityById.CheckIfClose();
		}
		return false;
	}
}
