using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionTrapDefenseTotalStar : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		int num = int.Parse(inConditionInfo.GetLimitParams("ActivityId"));
		TrapDefenseModel instance = TrapDefenseModel.Instance;
		if (instance == null || instance.GetActivityId() != num)
		{
			return false;
		}
		int needNum = inConditionInfo.NeedNum;
		return TrapDefenseModel.Instance.GetAllGetStarByLevel() >= needNum;
	}
}
