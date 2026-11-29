using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnFloroRanchCardCountReachTarget : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("TargetCount");
		if (limitParams == null || !int.TryParse(limitParams, out var result))
		{
			return false;
		}
		return FloroRanchGamePlayModel.Instance.OwnCardEntityCount >= result;
	}
}
