using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.TrapDefense;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionCheckTrapDefenseLevelFinish : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		if (!int.TryParse(inConditionInfo.GetLimitParams("TargetLevelId"), out var result) || result == 0)
		{
			return false;
		}
		bool flag = false;
		List<TrapDefenseLevelData> levelDataList = TrapDefenseModel.Instance.LevelModeData.LevelDataList;
		for (int i = 0; i < levelDataList.Count; i++)
		{
			TrapDefenseLevelData trapDefenseLevelData = levelDataList[i];
			if (trapDefenseLevelData.Id == result)
			{
				flag = trapDefenseLevelData.IsPassed;
				break;
			}
		}
		bool flag2 = false;
		List<TrapDefenseLevelData> levelDataList2 = TrapDefenseModel.Instance.RougeModeData.LevelDataList;
		for (int j = 0; j < levelDataList2.Count; j++)
		{
			TrapDefenseLevelData trapDefenseLevelData2 = levelDataList2[j];
			if (trapDefenseLevelData2.Id == result)
			{
				flag2 = trapDefenseLevelData2.IsPassed;
				break;
			}
		}
		return flag | flag2;
	}
}
