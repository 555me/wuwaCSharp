using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckTrapDefenseHasCanUpgradeMachine : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		List<List<TrapDefenseBuildingDevelopItemData>> haveList = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetHaveList();
		for (int i = 0; i < haveList.Count; i++)
		{
			List<TrapDefenseBuildingDevelopItemData> list = haveList[i];
			int num = 0;
			if (num < list.Count)
			{
				return !list[num].GetIsMaxLevel(needCur: false);
			}
		}
		return false;
	}
}
