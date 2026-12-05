using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckAnyMoraleAreaFinishWithReward : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		foreach (MoraleAreaData areaData in MoraleModel.Instance.AreaDataList)
		{
			if (areaData.HighDifficultyFlagSomeActive() && areaData.IsExistBox())
			{
				return true;
			}
		}
		return false;
	}
}
