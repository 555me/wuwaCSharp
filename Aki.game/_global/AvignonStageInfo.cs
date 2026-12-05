using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.SkipInterface;

public class AvignonStageInfo
{
	public readonly Dictionary<int, AvignonTaskData> TaskMap = new Dictionary<int, AvignonTaskData>();

	private bool IsUnlockInternal;

	public int StageId { get; private set; }

	public int Index { get; private set; }

	public EStageState StageState
	{
		get
		{
			if (!IsUnlockInternal)
			{
				return EStageState.Lock;
			}
			foreach (AvignonTaskData value in TaskMap.Values)
			{
				if (!value.IsTaken)
				{
					return EStageState.Active;
				}
			}
			return EStageState.Finished;
		}
	}

	public bool IsUnlock => StageState != EStageState.Lock;

	public void UnlockStage()
	{
		IsUnlockInternal = true;
	}

	public AvignonStageInfo(int StageId, int Index)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		this.StageId = StageId;
		this.Index = Index;
		IReadOnlyList<AvignonTask> readOnlyList = AvignonConfig.Instance?.GetAvignonTaskConfigByStageId(StageId);
		if (readOnlyList == null)
		{
			return;
		}
		foreach (AvignonTask item in readOnlyList)
		{
			AvignonTask current = item;
			AvignonTaskData value = new AvignonTaskData(current.TaskId)
			{
				JumpId = current.JumpId,
				TitleTextId = current.TaskName,
				RewardList = RewardConfig.Instance.GetDropPackagePreviewItemList(current.TaskReward),
				ReceiveDelegate = RequestTaskReward
			};
			TaskMap.Add(current.TaskId, value);
		}
	}

	public bool HasNewStageFlag()
	{
		if (StageState != EStageState.Active)
		{
			return false;
		}
		int avignonActivityId = AvignonModel.Instance.GetAvignonActivityId();
		return ActivityModel.Instance.GetActivityCacheData(avignonActivityId, 0, StageId, 0, 0) == 0;
	}

	public bool GetRewardState()
	{
		if (StageState != EStageState.Active)
		{
			return false;
		}
		foreach (AvignonTaskData value in TaskMap.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public int GetTaskProgress()
	{
		int count = TaskMap.Count;
		int num = 0;
		foreach (AvignonTaskData value in TaskMap.Values)
		{
			if (value.IsTaken)
			{
				num++;
			}
		}
		return (int)Math.Ceiling((double)((float)num * 1f / (float)count) * 100.0);
	}

	public List<AvignonTaskData> GetTaskList()
	{
		List<AvignonTaskData> list = new List<AvignonTaskData>(TaskMap.Values);
		list.Sort(TaskSort);
		return list;
	}

	private int TaskSort(AvignonTaskData a, AvignonTaskData b)
	{
		if (a.Status != b.Status)
		{
			return a.Status - b.Status;
		}
		return a.TaskId - b.TaskId;
	}

	public string GetLockConditionText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		AvignonStage value = AvignonConfig.Instance.GetStageConfigById(StageId).Value;
		return LevelGeneralCommons.GetConditionGroupHintText(value.OpenConditionId) ?? "";
	}

	public void UpdateTask(ActivityTask taskInfo)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		if (TaskMap.TryGetValue(taskInfo.Id, out AvignonTaskData value))
		{
			bool isFinished = value.IsFinished;
			value.Current = taskInfo.Current;
			value.Target = taskInfo.Target;
			value.Status = TaskStateResolver.TaskState[taskInfo.Status];
			bool isFinished2 = value.IsFinished;
			if (!isFinished & isFinished2)
			{
				OnStageTaskInfoChange(value.TaskId);
			}
		}
		else
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("StageId", StageId);
			buffer[1] = ("TaskId", taskInfo.Id);
			instance.Warn((ELogModule)199, (ELogAuthor)72, "[AvignonActivity] 活动Task不存在", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	public void SetTaskRewardGot(int taskId)
	{
		TaskMap[taskId].Status = EActivityTaskState.FinishedAndClaimed;
	}

	private void OnStageTaskInfoChange(int taskId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		AvignonTaskData avignonTaskData = TaskMap[taskId];
		if (avignonTaskData.JumpId > 0)
		{
			Nullable accessPathConfig = SkipInterfaceConfig.Instance.GetAccessPathConfig(avignonTaskData.JumpId);
			AccessPath value = accessPathConfig.Value;
			if (value.SkipName == 8)
			{
				value = accessPathConfig.Value;
				int value2 = Convert.ToInt32(value.Val1);
				MapModel.Instance.RemoveMapMarksByConfigId(EMarkType.Entity, value2);
			}
		}
	}

	private void RequestTaskReward(int taskId)
	{
		if (taskId > 0)
		{
			AvignonController.Instance.RequestTaskReward(taskId);
		}
	}
}
