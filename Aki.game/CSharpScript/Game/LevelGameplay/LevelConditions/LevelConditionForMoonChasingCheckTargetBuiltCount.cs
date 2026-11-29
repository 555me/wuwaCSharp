using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionForMoonChasingCheckTargetBuiltCount : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("TargetBuiltCount");
		string limitParams2 = inConditionInfo.GetLimitParams("Op");
		if (limitParams == null || limitParams2 == null)
		{
			return false;
		}
		int num = int.Parse(limitParams);
		return CheckCompareValue(limitParams2, MoonChasingBuildingModel.Instance.GetBuiltBuildingCount(), num);
	}
}
