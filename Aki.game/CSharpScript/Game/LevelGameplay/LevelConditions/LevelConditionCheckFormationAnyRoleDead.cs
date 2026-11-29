using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckFormationAnyRoleDead : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		foreach (SceneTeamItem teamItem in SceneTeamModel.Instance.GetTeamItems())
		{
			if (teamItem.IsDead())
			{
				return true;
			}
		}
		return false;
	}
}
