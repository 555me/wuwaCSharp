using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;

public class AvignonProtocolData : ActivityBaseData
{
	private readonly Dictionary<int, AvignonStageInfo> Stages = new Dictionary<int, AvignonStageInfo>();

	protected override void OnInit(ActivityData data)
	{
		InitStages();
	}

	private void InitStages()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Stages.Clear();
		IReadOnlyList<AvignonStage> stageConfigAll = AvignonConfig.Instance.GetStageConfigAll();
		for (int i = 0; i < stageConfigAll.Count; i++)
		{
			AvignonStage val = stageConfigAll[i];
			AvignonStageInfo value = new AvignonStageInfo(val.Id, i);
			Stages[val.Id] = value;
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		AvignonActivityInfo avignonActivityInfo = data.AvignonActivityInfo;
		if (avignonActivityInfo == null)
		{
			return;
		}
		foreach (ActivityTask activityTask in avignonActivityInfo.ActivityTaskDatas.ActivityTasks)
		{
			UpdateTask(activityTask);
		}
		foreach (int item in avignonActivityInfo.UnLockStepId)
		{
			UnlockStage(item);
		}
	}

	public void UpdateTask(ActivityTask taskInfo)
	{
		if (taskInfo != null && taskInfo.Id != 0)
		{
			int stageIdByTaskId = GetStageIdByTaskId(taskInfo.Id);
			if (Stages.TryGetValue(stageIdByTaskId, out AvignonStageInfo value))
			{
				value.UpdateTask(taskInfo);
			}
		}
	}

	public void UnlockStage(int stageId)
	{
		if (Stages.TryGetValue(stageId, out AvignonStageInfo value))
		{
			value.UnlockStage();
		}
	}

	public bool IsAllStagesUnlock()
	{
		foreach (AvignonStageInfo value in Stages.Values)
		{
			if (!value.IsUnlock)
			{
				return false;
			}
		}
		return true;
	}

	public bool HasStageRewardRedDot()
	{
		foreach (AvignonStageInfo value in Stages.Values)
		{
			if (value.GetRewardState())
			{
				return true;
			}
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		bool flag = AvignonModel.Instance.CheckRedDot();
		return HasStageRewardRedDot() | flag;
	}

	public AvignonStageInfo GetStageInfo(int stageId)
	{
		if (Stages.TryGetValue(stageId, out AvignonStageInfo value))
		{
			return value;
		}
		return null;
	}

	public int[] GetAllStagesId()
	{
		List<int> list = new List<int>(Stages.Keys);
		list.Sort((int a, int b) => a - b);
		return list.ToArray();
	}

	public int? GetCurrentLockQuestId()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		foreach (AvignonStageInfo value2 in Stages.Values)
		{
			if (!value2.IsUnlock)
			{
				AvignonStage value = AvignonConfig.Instance.GetStageConfigById(value2.StageId).Value;
				return value.QuestionId;
			}
		}
		return null;
	}

	private int GetStageIdByTaskId(int taskId)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		AvignonTask value = AvignonConfig.Instance.GetAvignonTaskConfigByTaskId(taskId).Value;
		return value.Step;
	}

	public void TaskRewardGot(int taskId)
	{
		int stageIdByTaskId = GetStageIdByTaskId(taskId);
		Stages[stageIdByTaskId].SetTaskRewardGot(taskId);
	}
}
