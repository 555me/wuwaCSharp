using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnTrapDefenseDeployingBuilding : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (!int.TryParse(inConditionInfo.GetLimitParams("MachineId"), out var result) || result == 0)
		{
			return false;
		}
		return (int)eventArgs[0] == result;
	}
}
