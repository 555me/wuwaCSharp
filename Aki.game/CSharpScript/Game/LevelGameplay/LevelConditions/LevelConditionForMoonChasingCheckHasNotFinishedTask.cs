using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionForMoonChasingCheckHasNotFinishedTask : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		foreach (EditTeamData helpEditTeamData in MoonChasingBusinessModel.Instance.GetHelpEditTeamDataList())
		{
			if (helpEditTeamData.GetTeamDataUnLockState() == EEditTeamDataUnLockState.TaskUnFinish)
			{
				return true;
			}
		}
		return false;
	}
}
