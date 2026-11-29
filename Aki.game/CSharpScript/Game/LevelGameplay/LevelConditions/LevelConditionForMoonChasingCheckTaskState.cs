using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionForMoonChasingCheckTaskState : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("TargetState");
		string limitParams2 = inConditionInfo.GetLimitParams("TargetCount");
		string limitParams3 = inConditionInfo.GetLimitParams("Op");
		if (limitParams == null || limitParams2 == null || limitParams3 == null)
		{
			return false;
		}
		EEditTeamDataUnLockState eEditTeamDataUnLockState = (EEditTeamDataUnLockState)int.Parse(limitParams);
		int num = int.Parse(limitParams2);
		int num2 = 0;
		foreach (EditTeamData helpEditTeamData in MoonChasingBusinessModel.Instance.GetHelpEditTeamDataList())
		{
			if (helpEditTeamData.GetTeamDataUnLockState() == eEditTeamDataUnLockState)
			{
				num2++;
			}
		}
		return CheckCompareValue(limitParams3, num2, num);
	}
}
