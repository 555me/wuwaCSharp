using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnSelectActivityAndSubViewReady : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		if (!int.TryParse(inConditionInfo.GetLimitParams("ActivityId"), out var result) || result == 0)
		{
			return false;
		}
		return (int)eventArgs[0] == result;
	}
}
