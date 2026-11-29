using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;

public class ActivityNewPlayerSupportTaskData
{
	public readonly int Id;

	public readonly NewPlayerSupportTask TaskConfig;

	private ConditionTaskState TaskStatus;

	private int TaskCurrent;

	private int TaskTarget;

	public ActivityNewPlayerSupportTaskData(int id)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		TaskConfig = ActivityNewPlayerSupportConfig.Instance.GetTaskConfig(id);
	}

	public void Refresh(ConditionTask taskData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		TaskStatus = taskData.Status;
		TaskCurrent = taskData.Current;
		TaskTarget = taskData.Target;
	}

	public List<TItem> GetRewardList()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		NewPlayerSupportTask taskConfig = TaskConfig;
		int normalDropId = taskConfig.NormalDropId;
		if (normalDropId <= 0)
		{
			return new List<TItem>();
		}
		return RewardConfig.Instance.GetDropPackagePreviewItemList(normalDropId);
	}

	public string GetRewardName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		NewPlayerSupportTask taskConfig = TaskConfig;
		return taskConfig.RewardName;
	}

	public string GetProgressText()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)TaskStatus != 0)
		{
			return $"{TaskTarget}/{TaskTarget}";
		}
		return $"{TaskCurrent}/{TaskTarget}";
	}

	public void SetTaskStatus(ConditionTaskState status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		TaskStatus = status;
	}

	public ConditionTaskState GetTaskStatus()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return TaskStatus;
	}

	public int GetTaskTarget()
	{
		return TaskTarget;
	}

	public bool CanReceiveReward()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)TaskStatus == 1;
	}

	public bool IsTaskReceived()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)TaskStatus == 2;
	}

	public bool IsTaskRunning()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)TaskStatus == 0;
	}
}
