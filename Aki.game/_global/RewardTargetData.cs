using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;

public class RewardTargetData
{
	public TrackMoonTargetState Status;

	private readonly TaskData TaskData = new TaskData();

	public readonly int Id;

	public int Current;

	public int Target = 1;

	public RewardTargetData(int id)
	{
		Id = id;
	}

	public bool IsFinished()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)Status == 1;
	}

	public bool IsTaken()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)Status == 2;
	}

	public List<TItem> GetRewardList()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		TrackMoonTarget rewardTargetById = MoonChasingRewardConfig.Instance.GetRewardTargetById(Id);
		Nullable dropPackage = RewardConfig.Instance.GetDropPackage(rewardTargetById.TargetReward);
		List<TItem> list = new List<TItem>();
		DropPackage value = dropPackage.Value;
		foreach (DicIntInt item in value.DropPreviewIter())
		{
			DicIntInt current = item;
			int key = current.Key;
			int value2 = current.Value;
			list.Add(new TItem
			{
				ItemData = new InventoryDefine.GetItemData(key, 0),
				Count = value2
			});
		}
		return list;
	}

	public TaskData ConvertToTaskData()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		TrackMoonTarget rewardTargetById = MoonChasingRewardConfig.Instance.GetRewardTargetById(Id);
		TaskData.TaskId = Id;
		TaskData.IsFinished = IsFinished();
		TaskData.IsTaken = IsTaken();
		TaskData.Status = TaskStateResolver.TrackMoonTargetState[Status];
		TaskData.RewardList = GetRewardList();
		TaskData.Current = Current;
		TaskData.Target = Target;
		TaskData.JumpId = rewardTargetById.TargetFunc;
		TaskData.TitleTextId = rewardTargetById.TargetName;
		TaskData.ReceiveDelegate = MoonChasingController.Instance.TrackMoonTargetRewardRequest;
		return TaskData;
	}
}
