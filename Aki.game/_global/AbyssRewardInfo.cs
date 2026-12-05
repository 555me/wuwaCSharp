using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

public class AbyssRewardInfo
{
	private int Id;

	private bool HasGetReward;

	private int CurrentProgress;

	private int TargetProgress;

	private bool IfUnlock;

	public int GetId()
	{
		return Id;
	}

	public AbyssReward GetConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return DangoAbyssConfig.Instance.GetAbyssRewardById(Id).Value;
	}

	public bool GetHasGetReward()
	{
		return HasGetReward;
	}

	public bool GetCanGetReward()
	{
		return CurrentProgress == TargetProgress;
	}

	public int GetCurrentProgress()
	{
		return CurrentProgress;
	}

	public int GetTargetProgress()
	{
		return TargetProgress;
	}

	public bool GetIfUnlock()
	{
		return IfUnlock;
	}

	public int GetRewardType()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		AbyssReward config = GetConfig();
		int rewardType = config.RewardType;
		AbyssRewardType value = DangoAbyssConfig.Instance.GetAbyssRewardTypeById(rewardType).Value;
		return value.RewardType;
	}

	public int GetTabId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		AbyssReward config = GetConfig();
		int rewardType = config.RewardType;
		AbyssRewardType value = DangoAbyssConfig.Instance.GetAbyssRewardTypeById(rewardType).Value;
		return value.TabId;
	}

	public int[] GetAllSameRewardTypeRewardId()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (AbyssReward item in DangoAbyssConfig.Instance.GetAllAbyssReward())
		{
			AbyssReward current = item;
			int rewardType = current.RewardType;
			AbyssReward config = GetConfig();
			if (rewardType == config.RewardType)
			{
				AbyssRewardInfo rewardInfoById = DangoAbyssModel.Instance.GetRewardInfoById(current.Id);
				if (rewardInfoById != null && rewardInfoById.GetRewardTaskState() == EActivityTaskState.FinishedAndUnclaimed)
				{
					list.Add(current.Id);
				}
			}
		}
		return list.ToArray();
	}

	public EActivityTaskState GetRewardTaskState()
	{
		EActivityTaskState result = EActivityTaskState.Active;
		if (HasGetReward)
		{
			result = EActivityTaskState.FinishedAndClaimed;
		}
		else if (GetCanGetReward())
		{
			result = EActivityTaskState.FinishedAndUnclaimed;
		}
		return result;
	}

	public IActivityRewardData GetActivityRewardData()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		EActivityTaskState rewardTaskState = GetRewardTaskState();
		int currentProgress = CurrentProgress;
		int targetProgress = TargetProgress;
		AbyssReward config = GetConfig();
		ActivityRewardData activityRewardData = new ActivityRewardData();
		activityRewardData.Id = GetId();
		activityRewardData.NameText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(config.Title, (string)null), new string[1] { targetProgress.ToString() });
		activityRewardData.NameTextArgs = new string[2]
		{
			currentProgress.ToString() ?? "",
			targetProgress.ToString() ?? ""
		};
		activityRewardData.RewardState = TaskStateToRewardStateResolver.Value[rewardTaskState];
		activityRewardData.ClickFunction = () =>
		{
			DangoAbyssActivityController.Instance.RequestGetAbyssRewardList(GetAllSameRewardTypeRewardId());
		};
		activityRewardData.RewardList = GetRewardItems(GetDropId());
		activityRewardData.RewardButtonText = ConfigMultiTextLang.GetLocalTextNew(GetButtonText((int)TaskStateToRewardStateResolver.Value[rewardTaskState]), (string)null);
		return activityRewardData;
	}

	private string GetButtonText(int state)
	{
		string result = "";
		switch (state)
		{
		case 0:
			result = "PrefabTextItem_1443074454_Text";
			break;
		case 1:
			result = "CollectActivity_state_CanRecive";
			break;
		case 2:
			result = "CollectActivity_state_recived";
			break;
		}
		return result;
	}

	private int GetDropId()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		AbyssReward config = GetConfig();
		return config.DropId;
	}

	private TItem[] GetRewardItems(int dropId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		List<TItem> list = new List<TItem>();
		Nullable config = ConfigDropPackageById.GetConfig(dropId, true);
		DropPackage value = config.Value;
		int dropPreviewLength = value.DropPreviewLength;
		for (int i = 0; i < dropPreviewLength; i++)
		{
			value = config.Value;
			Nullable val = value.DropPreview(i);
			DicIntInt value2 = val.Value;
			int key = value2.Key;
			value2 = val.Value;
			int value3 = value2.Value;
			list.Add(new TItem(new InventoryDefine.GetItemData(key, 0), value3));
		}
		return list.ToArray();
	}

	public void Pharse(AbyssRewardInfo data)
	{
		Id = data.Id;
		HasGetReward = data.Rewarded;
		CurrentProgress = data.Current;
		TargetProgress = data.Target;
		IfUnlock = data.IsFinish;
	}
}
