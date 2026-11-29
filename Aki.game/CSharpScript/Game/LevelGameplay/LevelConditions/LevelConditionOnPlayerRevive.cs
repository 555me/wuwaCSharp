using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnPlayerRevive : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		bool flag = (bool)eventArgs[0];
		ETeamGroupType eTeamGroupType = (ETeamGroupType)eventArgs[1];
		ETeamLivingState eTeamLivingState = (ETeamLivingState)eventArgs[2];
		ETeamLivingState eTeamLivingState2 = (ETeamLivingState)eventArgs[3];
		if (flag && eTeamGroupType == ETeamGroupType.Battle && eTeamLivingState == ETeamLivingState.Alive)
		{
			return eTeamLivingState2 == ETeamLivingState.Dead;
		}
		return false;
	}
}
