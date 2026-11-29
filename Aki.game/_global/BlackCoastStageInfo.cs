using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.SkipInterface;

public class BlackCoastStageInfo
{
	private class TaskComparer : IComparer<BlackCoastTaskData>
	{
		public int Compare(BlackCoastTaskData a, BlackCoastTaskData b)
		{
			if (a.Status != b.Status)
			{
				return a.Status - b.Status;
			}
			if (a.SortId != b.SortId)
			{
				return a.SortId - b.SortId;
			}
			return a.TaskId - b.TaskId;
		}
	}

	public readonly Dictionary<int, BlackCoastTaskData> TaskMap = new Dictionary<int, BlackCoastTaskData>();

	private bool IsUnlockInternal;

	public EStageState StageState
	{
		get
		{
			if (!IsUnlockInternal)
			{
				return EStageState.Lock;
			}
			foreach (BlackCoastTaskData value in TaskMap.Values)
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

	public int StageId { get; private set; }

	public int Index { get; private set; }

	public BlackCoastStageInfo(int stageId, int index)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		StageId = stageId;
		Index = index;
		foreach (BlackCoastThemeTaskRe item in ActivityBlackCoastConfig.Instance.GetAllTaskConfigByStageId(StageId))
		{
			BlackCoastThemeTaskRe current = item;
			BlackCoastTaskData value = new BlackCoastTaskData(current.TaskId)
			{
				JumpId = current.JumpId,
				SortId = current.SortId,
				TitleTextId = current.TaskName,
				RewardList = RewardConfig.Instance.GetDropPackagePreviewItemList(current.DropId),
				ReceiveDelegate = RequestTaskReward
			};
			TaskMap[current.TaskId] = value;
		}
	}

	public string GetVideoSource()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		BlackCoastThemeStageRe value = ActivityBlackCoastConfig.Instance.GetStageConfig(StageId).Value;
		return value.VideoSource;
	}

	public bool GetRewardState()
	{
		foreach (BlackCoastTaskData value in TaskMap.Values)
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
		foreach (BlackCoastTaskData value in TaskMap.Values)
		{
			if (value.IsTaken)
			{
				num++;
			}
		}
		return (int)Math.Ceiling((float)num * 1f / (float)count * 100f);
	}

	public List<BlackCoastTaskData> GetTaskList()
	{
		List<BlackCoastTaskData> list = new List<BlackCoastTaskData>(TaskMap.Values);
		NoLinq.SortStable<BlackCoastTaskData>(list, (Comparison<BlackCoastTaskData>)new TaskComparer().Compare);
		return list;
	}

	public string GetLockConditionText()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		BlackCoastThemeStageRe value = ActivityBlackCoastConfig.Instance.GetStageConfig(StageId).Value;
		return LevelGeneralCommons.GetConditionGroupHintText(value.OpenConditionId) ?? "";
	}

	public void StageUpdate(BlackCoastThemeStageInfo stageInfo)
	{
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		foreach (ActivityTask task in stageInfo.Tasks)
		{
			if (TaskMap.TryGetValue(task.Id, out BlackCoastTaskData value))
			{
				bool isFinished = value.IsFinished;
				value.Current = task.Current;
				value.Target = task.Target;
				value.Status = TaskStateResolver.TaskState[task.Status];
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
				buffer[1] = ("TaskId", task.Id);
				instance.Warn((ELogModule)202, (ELogAuthor)38, "[BlackCoastActivity] 活动Task不存在", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
		IsUnlockInternal = true;
	}

	public void SetTaskRewardGot(int taskId)
	{
		if (TaskMap.TryGetValue(taskId, out BlackCoastTaskData value))
		{
			value.Status = EActivityTaskState.FinishedAndClaimed;
		}
	}

	private void OnStageTaskInfoChange(int taskId)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		if (TaskMap.TryGetValue(taskId, out BlackCoastTaskData value) && value.JumpId > 0)
		{
			AccessPath value2 = SkipInterfaceConfig.Instance.GetAccessPathConfig(value.JumpId).Value;
			if (value2.SkipName == 8)
			{
				int value3 = int.Parse(value2.Val1);
				MapModel.Instance.RemoveMapMarksByConfigId(EMarkType.Entity, value3);
			}
		}
	}

	private void RequestTaskReward(int taskId)
	{
		if (taskId != 0)
		{
			ActivityBlackCoastController.Instance.RequestTaskReward(StageId, taskId);
		}
	}
}
