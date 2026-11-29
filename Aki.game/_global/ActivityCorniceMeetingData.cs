using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;

public class ActivityCorniceMeetingData : ActivityBaseData
{
	private const int FIRST_VERSION_ACTIVITY_ID = 102400001;

	public Dictionary<int, ActivityCorniceMeetingLevelEntryData> LevelEntryMap = new Dictionary<int, ActivityCorniceMeetingLevelEntryData>();

	public int CurrentSelectLevelPlayId;

	public long UnlockTime;

	public bool NeedTailQuest => Id == 102400001;

	public string TaskTitleTextId
	{
		get
		{
			if (Id != 102400001)
			{
				return "ActivityCorniceMeetingPointNeed_02";
			}
			return "ActivityCorniceMeetingPointNeed";
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		UnlockTime = data.CorniceMeetingData.QuestUnlockTime;
		foreach (KeyValuePair<int, CorniceLevelPlayEnrty> corninceData in data.CorniceMeetingData.CorninceDataList)
		{
			int key = corninceData.Key;
			CorniceLevelPlayEnrty value = corninceData.Value;
			if (CurrentSelectLevelPlayId == 0)
			{
				CurrentSelectLevelPlayId = key;
			}
			if (LevelEntryMap.ContainsKey(key))
			{
				LevelEntryMap[key].UpdateData(value);
			}
			else
			{
				LevelEntryMap[key] = new ActivityCorniceMeetingLevelEntryData(value, key);
			}
		}
		RefreshAllLevelEntryDataRedDot();
	}

	public List<int> GetLevelPlayIdList(bool isSort = true)
	{
		List<int> list = new List<int>(LevelEntryMap.Keys);
		if (isSort)
		{
			list.Sort((int a, int b) =>
			{
				//IL_002e: Unknown result type (might be due to invalid IL or missing references)
				//IL_0033: Unknown result type (might be due to invalid IL or missing references)
				//IL_003d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0042: Unknown result type (might be due to invalid IL or missing references)
				Nullable corniceMeetingChallengeConfig = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingChallengeConfig(a);
				Nullable corniceMeetingChallengeConfig2 = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingChallengeConfig(b);
				if (!corniceMeetingChallengeConfig.HasValue || !corniceMeetingChallengeConfig2.HasValue)
				{
					return 0;
				}
				CorniceChallenge value = corniceMeetingChallengeConfig.Value;
				int sortId = value.SortId;
				value = corniceMeetingChallengeConfig2.Value;
				return sortId - value.SortId;
			});
		}
		return list;
	}

	public void UpdateRewarded(int levelPlayId, int score)
	{
		if (LevelEntryMap.TryGetValue(levelPlayId, out ActivityCorniceMeetingLevelEntryData value))
		{
			value.UpdateRewarded(score);
		}
	}

	public ActivityCorniceMeetingLevelEntryData? GetLevelEntryData(int levelPlayId)
	{
		LevelEntryMap.TryGetValue(levelPlayId, out ActivityCorniceMeetingLevelEntryData value);
		return value;
	}

	public int GetDefaultSelectLevelPlayId()
	{
		List<int> levelPlayIdList = GetLevelPlayIdList();
		CurrentSelectLevelPlayId = ((levelPlayIdList.Count > 0) ? levelPlayIdList[0] : 0);
		foreach (int item in levelPlayIdList)
		{
			ActivityCorniceMeetingLevelEntryData levelEntryData = GetLevelEntryData(item);
			if (levelEntryData != null && levelEntryData.IsUnlock() && !levelEntryData.IsRewardAllFinished())
			{
				CurrentSelectLevelPlayId = item;
				break;
			}
		}
		return CurrentSelectLevelPlayId;
	}

	public int GetSelectLevelPlayIdIndex()
	{
		return GetLevelPlayIdList().IndexOf(CurrentSelectLevelPlayId);
	}

	public List<TItem> GetScoreIndexPreviewItem(int levelPlayId, int score)
	{
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_011d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d6: Unknown result type (might be due to invalid IL or missing references)
		Nullable corniceMeetingChallengeConfig = ActivityCorniceMeetingConfig.Instance.GetCorniceMeetingChallengeConfig(levelPlayId);
		if (!corniceMeetingChallengeConfig.HasValue)
		{
			return new List<TItem>();
		}
		Nullable val = null;
		int num = 0;
		while (true)
		{
			int num2 = num;
			CorniceChallenge value = corniceMeetingChallengeConfig.Value;
			if (num2 >= value.RewardListLength)
			{
				break;
			}
			value = corniceMeetingChallengeConfig.Value;
			IntPair value2 = value.RewardList(num).Value;
			if (value2.Item1 == score)
			{
				val = value2;
				break;
			}
			num++;
		}
		if (!val.HasValue)
		{
			return new List<TItem>();
		}
		IntPair value3 = val.Value;
		int item = value3.Item2;
		List<TItem> list = new List<TItem>();
		if (item != 0)
		{
			Nullable dropPackage = RewardConfig.Instance.GetDropPackage(item);
			if (dropPackage.HasValue)
			{
				int num3 = 0;
				while (true)
				{
					int num4 = num3;
					DropPackage value4 = dropPackage.Value;
					if (num4 >= value4.DropPreviewLength)
					{
						break;
					}
					value4 = dropPackage.Value;
					DicIntInt value5 = value4.DropPreview(num3).Value;
					TItem item2 = new TItem
					{
						ItemData = new InventoryDefine.GetItemData(value5.Key, 0),
						Count = value5.Value
					};
					list.Add(item2);
					num3++;
				}
			}
		}
		return list;
	}

	public ECorniceMeetingRewardState GetRewardState(int levelPlayId, int index)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		ActivityCorniceMeetingLevelEntryData levelEntryData = GetLevelEntryData(levelPlayId);
		if (levelEntryData == null)
		{
			return ECorniceMeetingRewardState.Unfinished;
		}
		if (levelEntryData.IsRewarded(index))
		{
			return ECorniceMeetingRewardState.Rewarded;
		}
		IntPair rewardPair = levelEntryData.GetRewardPair(index);
		if (levelEntryData.MaxScore < rewardPair.Item1)
		{
			return ECorniceMeetingRewardState.Unfinished;
		}
		return ECorniceMeetingRewardState.Finished;
	}

	public bool IsUnlockTailQuest()
	{
		if (Id != 102400001)
		{
			return false;
		}
		bool flag = true;
		foreach (int levelPlayId in GetLevelPlayIdList())
		{
			ActivityCorniceMeetingLevelEntryData levelEntryData = GetLevelEntryData(levelPlayId);
			if (levelEntryData != null && levelEntryData.MaxScore == 0)
			{
				flag = false;
				break;
			}
		}
		if (UnlockTime == 0L)
		{
			return flag;
		}
		return (TimeUtil.Instance.GetServerTimeStamp() >= (double)UnlockTime) & flag;
	}

	public bool GetIsShow(int levelPlayId)
	{
		ActivityCorniceMeetingLevelEntryData levelEntryData = GetLevelEntryData(levelPlayId);
		if (levelEntryData != null && levelEntryData.IsUnlock() && CheckIfInShowTime() && GetPreGuideQuestFinishState())
		{
			return true;
		}
		return false;
	}

	public override bool CheckIfInShowTime()
	{
		if (BeginOpenTime == 0L && EndOpenTime == 0L)
		{
			return true;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime >= (double)BeginOpenTime && serverTime <= (double)EndOpenTime)
		{
			return true;
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (GetPreGuideQuestFinishState())
		{
			foreach (int levelPlayId in GetLevelPlayIdList())
			{
				ActivityCorniceMeetingLevelEntryData? levelEntryData = GetLevelEntryData(levelPlayId);
				if (levelEntryData != null && levelEntryData.GetRedDot())
				{
					return true;
				}
			}
			return false;
		}
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, GetUnFinishPreGuideQuestId(), 0, 0) == 0;
	}

	public void SavePreQuestRedDot(int preQuestId)
	{
		ActivityModel.Instance.SaveActivityData(Id, preQuestId, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void RefreshAllLevelEntryDataRedDot()
	{
		foreach (int levelPlayId in GetLevelPlayIdList())
		{
			EventSystem.Instance.Emit(EEventName.RefreshCorniceMeetingRedDot, levelPlayId);
		}
	}

	protected override bool GetExDataFinishShowState()
	{
		foreach (int levelPlayId in GetLevelPlayIdList())
		{
			ActivityCorniceMeetingLevelEntryData levelEntryData = GetLevelEntryData(levelPlayId);
			if (levelEntryData == null)
			{
				return false;
			}
			List<int> rewardList = levelEntryData.GetRewardList();
			for (int i = 0; i < rewardList.Count; i++)
			{
				if (GetRewardState(levelPlayId, i) != ECorniceMeetingRewardState.Rewarded)
				{
					return false;
				}
			}
		}
		return true;
	}
}
