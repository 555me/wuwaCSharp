using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionForMoonChasingCheckHasCanLevelUpBuilding : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		return MoonChasingBuildingModel.Instance.GetFirstCanLevelUpBuildingId().HasValue;
	}
}
