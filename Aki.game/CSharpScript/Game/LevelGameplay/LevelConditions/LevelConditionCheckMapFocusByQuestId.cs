using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckMapFocusByQuestId : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		if (eventArgs.Length < 1)
		{
			return false;
		}
		int num = int.Parse(inConditionInfo.GetLimitParams("QuestId"));
		int num2 = (int)eventArgs[0];
		return num == num2;
	}
}
