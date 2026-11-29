using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnTrapDefenseMachineCanChooseBranch : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (!(eventArgs[0] is TrapDefenseBuildingDevelopItemData trapDefenseBuildingDevelopItemData))
		{
			return false;
		}
		if (trapDefenseBuildingDevelopItemData.GetHasBranch())
		{
			return trapDefenseBuildingDevelopItemData.GetIsUnlock();
		}
		return false;
	}
}
