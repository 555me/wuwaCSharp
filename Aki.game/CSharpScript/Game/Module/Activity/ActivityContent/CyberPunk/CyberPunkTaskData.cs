using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class CyberPunkTaskData
{
	public int Id;

	public int Current;

	public int Target = 1;

	public ConditionTaskState Status;

	public List<TItem> RewardList = new List<TItem>();

	public string QuestName = "";

	public void Refresh(ConditionTask task)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		Id = task.Id;
		Current = task.Current;
		Target = task.Target;
		Status = task.Status;
		InitRewardList();
		InitQuestName();
	}

	public void InitRewardList()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigEdgeRunnerRewardById.GetConfig(Id, true);
		if (config.HasValue)
		{
			EdgeRunnerReward value = config.Value;
			if (value.DropId > 0)
			{
				RewardConfig instance = RewardConfig.Instance;
				value = config.Value;
				RewardList = instance.GetDropPackagePreviewItemList(value.DropId);
				return;
			}
		}
		RewardList = new List<TItem>();
	}

	public void InitQuestName()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigEdgeRunnerRewardById.GetConfig(Id, true);
		object obj;
		if (!config.HasValue)
		{
			obj = null;
		}
		else
		{
			EdgeRunnerReward valueOrDefault = config.GetValueOrDefault();
			obj = valueOrDefault.Desc;
		}
		if (obj == null)
		{
			obj = "";
		}
		QuestName = (string)obj;
	}

	public void SetClaimed()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		Status = (ConditionTaskState)2;
	}

	public string GetProgressText()
	{
		return $"{Current}/{Target}";
	}

	public bool IsFinished()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)Status == 1;
	}

	public bool IsClaimed()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)Status == 2;
	}

	public bool IsActive()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Invalid comparison between Unknown and I4
		return (int)Status == 0;
	}
}
