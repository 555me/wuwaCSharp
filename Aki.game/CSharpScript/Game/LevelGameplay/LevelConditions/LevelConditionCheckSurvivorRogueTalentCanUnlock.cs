using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckSurvivorRogueTalentCanUnlock : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		return SurvivorsRogueModel.Instance.ActivityData?.GetTalentTreeRed() ?? false;
	}
}
