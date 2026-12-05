using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckWeeklyChallenge : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (FunctionModel.Instance.IsOpen(EFunctionType.WeeklyChallenge))
		{
			return WeeklyChallengeModel.Instance.WeeklyConfigId != 0;
		}
		return false;
	}
}
