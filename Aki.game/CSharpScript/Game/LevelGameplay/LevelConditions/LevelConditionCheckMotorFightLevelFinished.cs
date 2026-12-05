using Aki.Config;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckMotorFightLevelFinished : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (inConditionInfo.LimitParamsLength == 0)
		{
			return false;
		}
		int num = int.Parse(inConditionInfo.GetLimitParams("ActivityId"));
		int num2 = int.Parse(inConditionInfo.GetLimitParams("LevelId"));
		if (num == 0 || num2 == 0)
		{
			return false;
		}
		if (!(ActivityModel.Instance.GetActivityById(num) is MotorFightActivityData motorFightActivityData))
		{
			return false;
		}
		return motorFightActivityData.GetLevelDataById(num2)?.IsFinished ?? false;
	}
}
