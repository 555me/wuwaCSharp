using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionOnTrapDefenseAuxiliaryMachineUpgradeToMax : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (!(eventArgs[0] is TrapDefenseBuildingDevelopItemData trapDefenseBuildingDevelopItemData))
		{
			return false;
		}
		if (trapDefenseBuildingDevelopItemData.GetHasBranch() && trapDefenseBuildingDevelopItemData.GetIsUnlock())
		{
			return !trapDefenseBuildingDevelopItemData.IsBuilding;
		}
		return false;
	}
}
