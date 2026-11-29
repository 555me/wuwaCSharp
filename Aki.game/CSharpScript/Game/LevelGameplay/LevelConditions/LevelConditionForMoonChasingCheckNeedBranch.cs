using System.Collections.Generic;
using Aki.Config;
using UnrealEngine;

namespace CSharpScript.Game.LevelGamePlay.LevelConditions;

public class LevelConditionForMoonChasingCheckNeedBranch : LevelConditionBase
{
	public override bool Check(Condition inConditionInfo, AActor? inTrigger, params object[] eventArgs)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Invalid comparison between Unknown and I4
		string limitParams = inConditionInfo.GetLimitParams("TargetRewardId");
		if (limitParams == null)
		{
			return false;
		}
		int id = int.Parse(limitParams);
		TaskData taskDataById = MoonChasingRewardModel.Instance.GetTaskDataById(id);
		if (taskDataById == null)
		{
			return false;
		}
		IReadOnlyList<BranchLine> allBranchLineTask = TaskConfig.Instance.GetAllBranchLineTask();
		bool flag = false;
		foreach (BranchLine item in allBranchLineTask)
		{
			BranchLine current = item;
			if ((int)QuestNewModel.Instance.GetQuestState(current.TaskId) == 1)
			{
				flag = true;
				break;
			}
		}
		return taskDataById.IsFinished & flag;
	}
}
