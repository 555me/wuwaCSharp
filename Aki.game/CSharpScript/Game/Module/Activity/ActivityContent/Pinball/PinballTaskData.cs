using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball;

public class PinballTaskData
{
	public ConditionTask? Data { get; set; }

	public EPinballTaskState Status { get; set; }

	public List<TItem> RewardList { get; set; } = new List<TItem>();

	public int Current { get; set; }

	public int Target { get; set; } = 1;

	public string QuestName { get; set; } = "";

	public string? QuestNameTextKey { get; set; } = "";

	public int DropId { get; set; }

	public EPinballTaskTab TaskTab { get; set; }

	public bool IsDoing => Status == EPinballTaskState.UnLock;

	public bool IsUnclaimed => Status == EPinballTaskState.Claimable;

	public bool IsFinished => Status == EPinballTaskState.Finished;

	public PinballTaskData(ConditionTask taskData)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Data = taskData;
		Status = ConvertTaskState(taskData.Status);
		Current = taskData.Current;
		Target = taskData.Target;
		QuestName = "";
		QuestNameTextKey = "";
		RewardList = new List<TItem>();
	}

	public void UpdateTaskData(ConditionTask taskData)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		Data = taskData;
		Status = ConvertTaskState(taskData.Status);
		Current = taskData.Current;
		Target = taskData.Target;
	}

	public void SetRewardList(int dropId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		DropId = dropId;
		RewardList = new List<TItem>();
		if (dropId == 0)
		{
			return;
		}
		Nullable config = ConfigDropPackageById.GetConfig(dropId, true);
		if (!config.HasValue)
		{
			return;
		}
		DropPackage value = config.Value;
		if (value.DropPreviewLength == 0)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = config.Value;
			if (num2 < value.DropPreviewLength)
			{
				value = config.Value;
				Nullable val = value.DropPreview(num);
				if (val.HasValue)
				{
					DicIntInt value2 = val.Value;
					int key = value2.Key;
					value2 = val.Value;
					int value3 = value2.Value;
					RewardList.Add(new TItem(new InventoryDefine.GetItemData(key, 0), value3));
				}
				num++;
				continue;
			}
			break;
		}
	}

	private static EPinballTaskState ConvertTaskState(ConditionTaskState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (int)state switch
		{
			0 => EPinballTaskState.UnLock, 
			1 => EPinballTaskState.Claimable, 
			2 => EPinballTaskState.Finished, 
			_ => EPinballTaskState.UnLock, 
		};
	}
}
