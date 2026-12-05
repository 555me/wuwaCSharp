using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckTrapDefenseMachineLevel : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		string limitParams = inConditionInfo.GetLimitParams("MachineId");
		string limitParams2 = inConditionInfo.GetLimitParams("TargetLevel");
		string limitParams3 = inConditionInfo.GetLimitParams("Op");
		if (!int.TryParse(limitParams, out var result) || result == 0 || !int.TryParse(limitParams2, out var result2) || result2 == 0)
		{
			return false;
		}
		List<List<TrapDefenseBuildingDevelopItemData>> haveList = TrapDefenseModel.Instance.ViewModelBuildingDevelop.GetHaveList();
		for (int i = 1; i < haveList.Count; i++)
		{
			List<TrapDefenseBuildingDevelopItemData> list = haveList[i];
			for (int j = 0; j < list.Count; j++)
			{
				TrapDefenseBuildingDevelopItemData trapDefenseBuildingDevelopItemData = list[j];
				if (trapDefenseBuildingDevelopItemData.Id == result || result == -1)
				{
					int level = trapDefenseBuildingDevelopItemData.GetLevel();
					bool flag = false;
					flag = limitParams3 switch
					{
						"=" => level == result2, 
						">" => level > result2, 
						"<" => level < result2, 
						_ => false, 
					};
					if (result != -1 || flag)
					{
						return flag;
					}
				}
			}
		}
		return false;
	}
}
