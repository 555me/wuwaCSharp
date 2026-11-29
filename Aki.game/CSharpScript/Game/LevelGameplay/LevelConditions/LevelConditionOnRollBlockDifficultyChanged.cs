using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnRollBlockDifficultyChanged : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("Difficulty");
		if (limitParams == null)
		{
			return false;
		}
		if (!int.TryParse(limitParams, out var result))
		{
			return false;
		}
		return (int)eventArgs[0] == result;
	}
}
