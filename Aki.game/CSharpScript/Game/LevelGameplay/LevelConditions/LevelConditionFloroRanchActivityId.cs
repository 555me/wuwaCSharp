using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionFloroRanchActivityId : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("ActivityID");
		if (limitParams == null || !int.TryParse(limitParams, out var result))
		{
			return false;
		}
		return result == FloroRanchGamePlayModel.Instance.ActivityId;
	}
}
