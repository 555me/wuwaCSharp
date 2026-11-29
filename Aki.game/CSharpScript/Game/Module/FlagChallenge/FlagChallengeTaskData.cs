using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeTaskData
{
	public readonly int Id;

	public readonly FlagChallengeTask TaskConfig;

	private ConditionTaskState TaskStatus;

	private int TaskCurrent;

	private int TaskTarget;

	public FlagChallengeTaskData(int id)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Id = id;
		TaskConfig = FlagChallengeConfig.Instance.GetTaskConfig(id).Value;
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
		FlagChallengeTask taskConfig = TaskConfig;
		int dropId = taskConfig.DropId;
		if (dropId <= 0)
		{
			return new List<TItem>();
		}
		return RewardConfig.Instance.GetDropPackagePreviewItemList(dropId);
	}

	public string GetRewardName()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		FlagChallengeTask taskConfig = TaskConfig;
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
