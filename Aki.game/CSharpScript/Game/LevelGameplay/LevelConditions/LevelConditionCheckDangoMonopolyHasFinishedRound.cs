using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckDangoMonopolyHasFinishedRound : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		return (ActivityDangoMonopolyController.Instance.GetData()?.GetFinishedRoundNum() ?? 0) > 0;
	}
}
