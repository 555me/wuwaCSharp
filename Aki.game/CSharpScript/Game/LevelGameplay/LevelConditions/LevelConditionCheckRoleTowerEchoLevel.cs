using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckRoleTowerEchoLevel : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (!int.TryParse(inConditionInfo.GetLimitParams("LevelId"), out var result) || result <= 0 || !int.TryParse(inConditionInfo.GetLimitParams("EchoLevelIndex"), out var result2) || result2 <= 0)
		{
			return false;
		}
		RoleTowerModel instance = RoleTowerModel.Instance;
		if (instance.IsInRoleTowerDungeon() && instance.TryGetCurrentEchoLevel(result, out var echoLevel))
		{
			return echoLevel >= result2;
		}
		return false;
	}
}
