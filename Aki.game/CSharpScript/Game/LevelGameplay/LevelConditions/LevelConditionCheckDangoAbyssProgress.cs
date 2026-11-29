using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDangoAbyssProgress : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("Progress");
		if (limitParams == null || !int.TryParse(limitParams, out var result))
		{
			return false;
		}
		return (DangoAbyssModel.Instance.GetCurrentOpenAbyssActivityData()?.GetCanChallengeIdList().Length ?? 0) >= result + 1;
	}
}
