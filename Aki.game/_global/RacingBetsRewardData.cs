using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

public class RacingBetsRewardData
{
	public readonly int Id;

	public readonly Nullable RewardConfig;

	private ConditionTaskStatus TaskStatus;

	private int CurTaskRate;

	private int TaskTarget;

	public RacingBetsRewardData(int id)
	{
		Id = id;
		RewardConfig = RacingBetsConfig.Instance.GetRacingBetsReward(id);
	}

	public void Refresh(ConditionTaskData taskData)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		TaskStatus = taskData.Status;
		CurTaskRate = taskData.Rate;
		TaskTarget = taskData.Target;
	}

	public ERacingBetsRewardType GetRewardType()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RacingBetsReward value = RewardConfig.Value;
		return (ERacingBetsRewardType)value.RewardType;
	}

	public List<TItem> GetRewardList()
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		RacingBetsReward value = RewardConfig.Value;
		foreach (KeyValuePair<int, int> item in value.TargetReward())
		{
			int key = item.Key;
			int value2 = item.Value;
			list.Add(new TItem(new InventoryDefine.GetItemData(key, 0), value2));
		}
		return list;
	}

	public string GetRewardName()
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		RacingBetsReward value = RewardConfig.Value;
		return value.RewardName;
	}

	public string GetProgressText()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		if ((int)TaskStatus != 0)
		{
			return $"{TaskTarget}/{TaskTarget}";
		}
		return $"{CurTaskRate}/{TaskTarget}";
	}

	public ConditionTaskStatus GetTaskStatus()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		return TaskStatus;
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
}
