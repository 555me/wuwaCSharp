using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Inventory;

public class AchievementGroupData
{
	private bool? HasGetRewardState = false;

	private long? FinishTime = 0L;

	private List<TItem> Rewards = new List<TItem>();

	private bool RewardInitState;

	private bool IfUnLock;

	private int Id;

	public long UUID { get; set; }

	public void OnSetUUID(long uuid)
	{
		Id = (int)UUID;
	}

	public AchievementGroupData(int id)
	{
		Id = id;
	}

	public void Phrase(AchievementGroupEntry message)
	{
		HasGetRewardState = message.IsReceive;
		FinishTime = message.FinishTime;
		IfUnLock = true;
	}

	public int GetId()
	{
		return Id;
	}

	public int GetSort()
	{
		return AchievementConfig.Instance.GetAchievementGroupSort(Id);
	}

	public string GetTitle()
	{
		return AchievementConfig.Instance.GetAchievementGroupTitle(Id);
	}

	public string GetTitleId()
	{
		return AchievementConfig.Instance.GetAchievementGroupTitleId(Id);
	}

	public string GetTexture()
	{
		return AchievementConfig.Instance.GetAchievementGroupIcon(Id);
	}

	public string GetSmallIcon()
	{
		return AchievementConfig.Instance.GetAchievementGroupSmallIcon(Id);
	}

	public string GetBackgroundIcon()
	{
		return AchievementConfig.Instance.GetAchievementGroupBackgroundIcon(Id);
	}

	public int GetCategory()
	{
		return AchievementConfig.Instance.GetAchievementGroupCategory(Id);
	}

	public long? GetFinishTime()
	{
		return FinishTime;
	}

	public bool GetShowState()
	{
		if (!IfUnLock)
		{
			return false;
		}
		if (!AchievementConfig.Instance.GetAchievementGroupEnable(Id))
		{
			return false;
		}
		return true;
	}

	public List<TItem> GetRewards()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (!RewardInitState)
		{
			Rewards = new List<TItem>();
			Nullable achievementGroupReward = AchievementConfig.Instance.GetAchievementGroupReward(Id);
			if (achievementGroupReward.HasValue)
			{
				DropPackage value = achievementGroupReward.Value;
				int dropPreviewLength = value.DropPreviewLength;
				for (int i = 0; i < dropPreviewLength; i++)
				{
					value = achievementGroupReward.Value;
					Nullable val = value.DropPreview(i);
					DicIntInt value2 = val.Value;
					int key = value2.Key;
					value2 = val.Value;
					int value3 = value2.Value;
					TItem item = new TItem(new InventoryDefine.GetItemData(key, 0), value3);
					Rewards.Add(item);
				}
			}
			RewardInitState = true;
		}
		return Rewards;
	}

	public bool SmallItemRedPoint()
	{
		if (RedPoint())
		{
			return true;
		}
		return AchievementModel.Instance.GetGroupAchievementsIsRedDot(Id);
	}

	public bool RedPoint()
	{
		if (GetFinishState() != EAchievementStateEnum.CanGetReward)
		{
			return false;
		}
		if (!GetShowState())
		{
			return false;
		}
		if (GetRewards().Count <= 0)
		{
			return false;
		}
		return true;
	}

	public int GetCurrentProgress()
	{
		List<AchievementData> groupAchievements = AchievementModel.Instance.GetGroupAchievements(Id);
		int num = 0;
		foreach (AchievementData item in groupAchievements)
		{
			if (item.GetFinishState() != EAchievementStateEnum.UnFinished)
			{
				num++;
			}
		}
		return num;
	}

	public int GetMaxProgress()
	{
		List<AchievementData> groupAchievements = AchievementModel.Instance.GetGroupAchievements(Id);
		int num = 0;
		foreach (AchievementData item in groupAchievements)
		{
			if (item.GetShowState())
			{
				num++;
			}
		}
		return num;
	}

	public EAchievementStateEnum GetFinishState()
	{
		if (HasGetRewardState == true)
		{
			return EAchievementStateEnum.HaveGetReward;
		}
		if (FinishTime > 0)
		{
			return EAchievementStateEnum.CanGetReward;
		}
		return EAchievementStateEnum.UnFinished;
	}

	public string GetAchievementGroupProgress()
	{
		int num = 0;
		int num2 = 0;
		foreach (AchievementData groupAchievement in AchievementModel.Instance.GetGroupAchievements(Id, filterShowState: false))
		{
			if (groupAchievement.GetId() == 200101)
			{
				groupAchievement.PrintUnsafeAddress();
			}
			EAchievementStateEnum finishState = groupAchievement.GetFinishState();
			if ((!groupAchievement.GetHiddenState() || finishState != EAchievementStateEnum.UnFinished) && groupAchievement.GetMaxProgress().HasValue)
			{
				num++;
				if (finishState != EAchievementStateEnum.UnFinished)
				{
					num2++;
				}
			}
		}
		int value = (int)Math.Round((double)num2 * 100.0 / (double)num);
		return $"{value}%";
	}
}
