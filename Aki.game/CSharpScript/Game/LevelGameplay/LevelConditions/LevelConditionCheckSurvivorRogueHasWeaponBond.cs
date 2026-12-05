using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckSurvivorRogueHasWeaponBond : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		List<ISurvivorsWeaponGridData> weaponGridDataList = SurvivorsRogueModel.Instance.GainData.GetWeaponGridDataList();
		for (int i = 0; i < weaponGridDataList.Count; i++)
		{
			if (weaponGridDataList[i].BondPosition != 0)
			{
				return true;
			}
		}
		return false;
	}
}
