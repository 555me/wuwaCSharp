using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionTrapDefensePassFullStar : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		int.TryParse(inConditionInfo.GetLimitParams("ChallengeId"), out var result);
		if (!TrapDefenseModel.Instance.LevelDataFromIdMap.TryGetValue(result, out TrapDefenseLevelData value))
		{
			return false;
		}
		return value.IsFullStarPassed();
	}
}
