using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckFloroRanchLevel : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("TargetLevel");
		if (limitParams == null || !int.TryParse(limitParams, out var result))
		{
			return false;
		}
		return FloroRanchGamePlayModel.Instance.SubInstanceId == result;
	}
}
