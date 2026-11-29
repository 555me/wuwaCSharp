using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnDiceGameRoundIntroFinished : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (!int.TryParse(inConditionInfo.GetLimitParams("LevelId"), out var result) || result <= 0 || !int.TryParse(inConditionInfo.GetLimitParams("RoundNumber"), out var result2) || result2 < 1)
		{
			return false;
		}
		if (eventArgs.Length >= 2 && eventArgs[0] is int num && num == result && eventArgs[1] is int num2)
		{
			return num2 == result2;
		}
		return false;
	}
}
