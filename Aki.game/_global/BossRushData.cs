using System;
using System.Collections.Generic;
using System.Linq;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Ui;

public class BossRushData : ActivityBaseData
{
	private const int UNLOCKLOCALKEY = 100;

	private const int UNLOCKBUFFKEY = 200;

	private List<IActivityRewardData> CurrentLevelRewardInfo = new List<IActivityRewardData>();

	private readonly Dictionary<int, List<IActivityRewardData>> CurrentLevelRewardInfoMap = new Dictionary<int, List<IActivityRewardData>>();

	private readonly Dictionary<int, ActivityTaskData> TaskData = new Dictionary<int, ActivityTaskData>();

	private readonly Dictionary<int, List<ActivityTaskData>> TabTaskData = new Dictionary<int, List<ActivityTaskData>>();

	private List<IActivityRewardData> CurrentScoreRewardInfo = new List<IActivityRewardData>();

	private bool NewOpenBossRushState;

	private bool NeedShowNewUnlock;

	private bool NeedShowNewBuff;

	private List<BossRushLevelDetailInfo> CurrentLevelInfo = new List<BossRushLevelDetailInfo>();

	private int[] CurrentBuffs = new int[0];

	private ActivityData? CurrentData;

	private readonly Dictionary<int, int[]> InsSelectedBuffIdMap = new Dictionary<int, int[]>();

	protected override void PhraseEx(ActivityData data)
	{
		CurrentBuffs = ((IEnumerable<int>)data.BossRushActivityData.UnlockedBuffIndices).ToArray();
		PhraseLevelInfo(CurrentBuffs, (IReadOnlyList<BossRushLevelData>)data.BossRushActivityData.BossRushLevelInfo);
		CheckIfNewBossRushOpen();
		PhraseRewardInfo((IReadOnlyList<BossRushScoreRewardData>)data.BossRushActivityData.BossRushScoreScoreRewardInfo);
		RefreshTaskData((IReadOnlyList<ActivityTask>)data.BossRushActivityData.ActivityTasks);
		CurrentData = data;
		EventSystem.Instance.Emit(EEventName.BossRushDataUpdate);
		if (UiManager.Instance.IsViewOpen(EUiViewName.ActivityRewardPopUpView))
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRewardPopUpView, GetRewardViewData());
		}
		EventSystem.Instance.Emit(EEventName.BossRefreshBossRushRewardRedDot, Id);
	}

	public void RefreshSingleTaskData(ActivityTask task)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (!TaskData.TryGetValue(task.Id, out ActivityTaskData value))
		{
			value = new ActivityTaskData();
			BossRushTaskConfig bossRushTaskConfig = BossRushConfig.Instance.GetBossRushTaskConfig(task.Id);
			int tabId = bossRushTaskConfig.TabId;
			if (!TabTaskData.TryGetValue(tabId, out List<ActivityTaskData> value2))
			{
				value2 = new List<ActivityTaskData>();
			}
			value2.Add(value);
			TabTaskData[tabId] = value2;
		}
		value.Refresh(task);
		TaskData[task.Id] = value;
	}

	public void RefreshTaskData(IReadOnlyList<ActivityTask> tasks)
	{
		foreach (ActivityTask task in tasks)
		{
			RefreshSingleTaskData(task);
		}
	}

	public int GetFinishTaskCount()
	{
		int num = 0;
		foreach (ActivityTaskData value in TaskData.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndUnclaimed || value.Status == EActivityTaskState.FinishedAndClaimed)
			{
				num++;
			}
		}
		return num;
	}

	public int GetAllTaskCount()
	{
		return TaskData.Count;
	}

	public List<BossRushTaskTab> GetBossRushAllTabData()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<BossRushTaskTab> bossRushTabListByActivityId = BossRushConfig.Instance.GetBossRushTabListByActivityId(Id);
		List<BossRushTaskTab> list = new List<BossRushTaskTab>();
		foreach (BossRushTaskTab item in bossRushTabListByActivityId)
		{
			list.Add(item);
		}
		return list;
	}

	public bool GetTabRedDotState(int tabId)
	{
		if (!TabTaskData.TryGetValue(tabId, out List<ActivityTaskData> value))
		{
			return false;
		}
		foreach (ActivityTaskData item in value)
		{
			if (item.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public void RebuildData()
	{
		if (CurrentData != null)
		{
			PhraseEx(CurrentData);
		}
	}

	public void SetInsSelectedBuffIdMap(int levelId, int[] buffIds)
	{
		InsSelectedBuffIdMap[levelId] = buffIds;
	}

	public int[] GetInsSelectedBuffId(int levelId)
	{
		if (!InsSelectedBuffIdMap.TryGetValue(levelId, out int[] value))
		{
			return new int[0];
		}
		return value;
	}

	public void PhraseRewardInfo(IReadOnlyList<BossRushScoreRewardData> rewardData)
	{
		CurrentScoreRewardInfo = new List<IActivityRewardData>();
		foreach (BossRushScoreRewardData rewardDatum in rewardData)
		{
			IActivityRewardData item = CreateScoreReward(rewardDatum);
			CurrentScoreRewardInfo.Add(item);
		}
		if (CurrentData != null && CurrentData.BossRushActivityData != null)
		{
			CurrentData.BossRushActivityData.BossRushScoreScoreRewardInfo.Clear();
			CurrentData.BossRushActivityData.BossRushScoreScoreRewardInfo.AddRange((IEnumerable<BossRushScoreRewardData>)rewardData);
		}
	}

	public void PhraseLevelInfo(int[] unlockBuffs, IReadOnlyList<BossRushLevelData> data)
	{
		CurrentLevelInfo = new List<BossRushLevelDetailInfo>();
		CurrentLevelRewardInfo = new List<IActivityRewardData>();
		CurrentLevelRewardInfoMap.Clear();
		foreach (BossRushLevelData datum in data)
		{
			BossRushLevelDetailInfo bossRushLevelDetailInfo = new BossRushLevelDetailInfo();
			bossRushLevelDetailInfo.Phrase(Id, datum, unlockBuffs);
			CurrentLevelInfo.Add(bossRushLevelDetailInfo);
			List<IActivityRewardData> list = CreateLevelReward(bossRushLevelDetailInfo, datum);
			CurrentLevelRewardInfo.AddRange(list);
			CurrentLevelRewardInfoMap[bossRushLevelDetailInfo.GetId()] = list;
		}
		CurrentLevelRewardInfo.Reverse();
		if (CurrentData != null && CurrentData.BossRushActivityData != null)
		{
			CurrentData.BossRushActivityData.BossRushLevelInfo.Clear();
			CurrentData.BossRushActivityData.BossRushLevelInfo.AddRange((IEnumerable<BossRushLevelData>)data);
			CurrentData.BossRushActivityData.UnlockedBuffIndices.Clear();
			CurrentData.BossRushActivityData.UnlockedBuffIndices.AddRange((IEnumerable<int>)unlockBuffs);
		}
	}

	public BossRushLevelDetailInfo? GetBossRushLevelDetailInfoById(int instanceId)
	{
		foreach (BossRushLevelDetailInfo item in CurrentLevelInfo)
		{
			if (item.GetId() == instanceId)
			{
				return item;
			}
		}
		return null;
	}

	public List<BossRushLevelDetailInfo> GetBossRushLevelDetailInfo()
	{
		return CurrentLevelInfo;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (GetPreGuideQuestFinishState())
		{
			if (!NewOpenBossRushState)
			{
				return GetIfCanTakeReward();
			}
			return true;
		}
		return false;
	}

	public bool GetNewUnlockState()
	{
		return NeedShowNewUnlock;
	}

	public bool GetNewBuffState()
	{
		return NeedShowNewBuff;
	}

	private bool GetIfCanTakeReward()
	{
		foreach (ActivityTaskData value in TaskData.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	private bool GetIfCanTakeRewardByLevelId(int levelId)
	{
		foreach (IActivityRewardData item in CurrentLevelRewardInfo)
		{
			if (item.Id == levelId && item.RewardState == EActivityRewardState.Enable)
			{
				return true;
			}
		}
		return false;
	}

	public int[] GetUnlockedBuffIndices()
	{
		return CurrentBuffs;
	}

	public void CheckIfNewBossRushOpen()
	{
		int activityCacheData = ActivityModel.Instance.GetActivityCacheData(Id, 0, Id, 0, 0);
		int currentOpenBossNum = GetCurrentOpenBossNum();
		NewOpenBossRushState = currentOpenBossNum > activityCacheData;
		int activityCacheData2 = ActivityModel.Instance.GetActivityCacheData(Id, 0, Id, 100, 0);
		NeedShowNewUnlock = currentOpenBossNum > activityCacheData2;
		CheckIfNewBuffOpen();
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	private void CheckIfNewBuffOpen()
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		NeedShowNewBuff = false;
		int activityCacheData = ActivityModel.Instance.GetActivityCacheData(Id, 0, Id, 200, 0);
		int currentCheckBuffIndex = GetCurrentCheckBuffIndex();
		if (currentCheckBuffIndex > activityCacheData && currentCheckBuffIndex > 0)
		{
			BossRushLevelDetailInfo bossRushLevelDetailInfo = GetBossRushLevelDetailInfo()[currentCheckBuffIndex - 1];
			if (bossRushLevelDetailInfo != null && bossRushLevelDetailInfo.GetConfig().HasValue)
			{
				BossRushActivity value = bossRushLevelDetailInfo.GetConfig().Value;
				int[] array = value.UnlockBuff();
				NeedShowNewBuff = array != null && array.Length != 0;
			}
		}
	}

	private int GetCurrentCheckBuffIndex()
	{
		int result = 0;
		List<BossRushLevelDetailInfo> bossRushLevelDetailInfo = GetBossRushLevelDetailInfo();
		int count = bossRushLevelDetailInfo.Count;
		for (int i = 0; i < count; i++)
		{
			if (bossRushLevelDetailInfo[i].GetUnLockState())
			{
				result = i;
			}
		}
		return result;
	}

	private int GetCurrentOpenBossNum()
	{
		int num = 0;
		foreach (BossRushLevelDetailInfo item in GetBossRushLevelDetailInfo())
		{
			if (item.GetUnLockState())
			{
				num++;
			}
		}
		return num;
	}

	public void CacheNewBuffUnlock()
	{
		NeedShowNewBuff = false;
		int currentCheckBuffIndex = GetCurrentCheckBuffIndex();
		ActivityModel.Instance.SaveActivityData(Id, Id, 200, 0, currentCheckBuffIndex);
		CheckIfNewBuffOpen();
	}

	public void CacheNewUnlock()
	{
		NeedShowNewUnlock = false;
		int currentOpenBossNum = GetCurrentOpenBossNum();
		ActivityModel.Instance.SaveActivityData(Id, Id, 100, 0, currentOpenBossNum);
		CheckIfNewBossRushOpen();
	}

	public void CacheCurrentOpenBossNum()
	{
		int currentOpenBossNum = GetCurrentOpenBossNum();
		ActivityModel.Instance.SaveActivityData(Id, Id, 0, 0, currentOpenBossNum);
		CheckIfNewBossRushOpen();
	}

	public bool EntranceRedDot()
	{
		return GetExDataRedPointShowState();
	}

	public bool HaveRewardCanTake()
	{
		return GetIfCanTakeReward();
	}

	public bool HaveLevelRewardCanTake(int levelId)
	{
		return GetIfCanTakeRewardByLevelId(levelId);
	}

	public IActivityRewardViewData GetRewardPopUpViewData()
	{
		RebuildData();
		return GetRewardViewData();
	}

	public IActivityRewardViewData GetRewardViewData()
	{
		string tabTips = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew("BossRushFullPoint", (string)null) ?? "", new string[1] { GetFullScore().ToString() });
		List<IActivityRewardData> dataList = NoLinq.SortToList<IActivityRewardData>((IEnumerable<IActivityRewardData>)CurrentLevelRewardInfo, (Comparison<IActivityRewardData>)((IActivityRewardData left, IActivityRewardData right) =>
		{
			int num = GetRewardSort(right).CompareTo(GetRewardSort(left));
			return (num == 0) ? left.Id.GetValueOrDefault().CompareTo(right.Id.GetValueOrDefault()) : num;
		}));
		ActivityRewardDataPage item = new ActivityRewardDataPage
		{
			DataList = dataList,
			TabName = ConfigMultiTextLang.GetLocalTextNew("BossRushLevelRewardText", (string)null),
			TabTips = " "
		};
		List<IActivityRewardData> dataList2 = NoLinq.SortToList<IActivityRewardData>((IEnumerable<IActivityRewardData>)CurrentScoreRewardInfo, (Comparison<IActivityRewardData>)((IActivityRewardData left, IActivityRewardData right) =>
		{
			int num = GetRewardSort(left).CompareTo(GetRewardSort(right));
			return (num == 0) ? left.Id.GetValueOrDefault().CompareTo(right.Id.GetValueOrDefault()) : num;
		}));
		ActivityRewardDataPage item2 = new ActivityRewardDataPage
		{
			DataList = dataList2,
			TabName = ConfigMultiTextLang.GetLocalTextNew("BossRushScoreRewardText", (string)null),
			TabTips = tabTips
		};
		return new ActivityRewardViewData
		{
			DataPageList = new List<IActivityRewardDataPage> { item, item2 },
			Source = EActivityRewardSource.BossRush
		};
	}

	private int GetRewardSort(IActivityRewardData data)
	{
		int num = 0;
		return data.RewardState switch
		{
			EActivityRewardState.Disabled => 2, 
			EActivityRewardState.Enable => 3, 
			EActivityRewardState.Claimed => 1, 
			_ => 4, 
		};
	}

	public int GetFullScore()
	{
		int num = 0;
		foreach (BossRushLevelDetailInfo item in CurrentLevelInfo)
		{
			num += item.GetScore();
		}
		return num;
	}

	private IActivityRewardData CreateScoreReward(BossRushScoreRewardData reward)
	{
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Expected I4, but got Unknown
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f2: Unknown result type (might be due to invalid IL or missing references)
		//IL_010d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Expected I4, but got Unknown
		Nullable bossRushScoreConfigById = BossRushConfig.Instance.GetBossRushScoreConfigById(reward.RewardId);
		if (!bossRushScoreConfigById.HasValue)
		{
			throw new Exception($"BossRushScoreConfig not found for id: {reward.RewardId}");
		}
		string text = ConfigMultiTextLang.GetLocalTextNew("BossRushFullScoreTips", (string)null) ?? "";
		string[] array = new string[1];
		BossRushScore value = bossRushScoreConfigById.Value;
		array[0] = value.Score.ToString();
		string nameText = StringUtils.Format(text, array);
		ActivityRewardData activityRewardData = new ActivityRewardData
		{
			Id = reward.RewardId,
			NameText = nameText,
			RewardState = (EActivityRewardState)reward.RewardClaimStatus,
			ClickFunction = () =>
			{
				BossRushController.Instance.RequestGetBossRushReward(Id, reward.RewardId, (BossRushRewardType)1);
			}
		};
		value = bossRushScoreConfigById.Value;
		activityRewardData.RewardList = GetRewardItems(value.RewardId);
		activityRewardData.RewardButtonText = ConfigMultiTextLang.GetLocalTextNew(GetButtonText((int)reward.RewardClaimStatus), (string)null);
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

	private TItem[] GetRewardItems(int dropId)
	{
		List<TItem> list = new List<TItem>();
		Dictionary<int, int> dropPackagePreview = RewardConfig.Instance.GetDropPackagePreview(dropId);
		if (dropPackagePreview != null)
		{
			foreach (KeyValuePair<int, int> item in dropPackagePreview)
			{
				list.Add(new TItem(new InventoryDefine.GetItemData(item.Key, 0), item.Value));
			}
		}
		return list.ToArray();
	}

	private List<IActivityRewardData> CreateLevelReward(BossRushLevelDetailInfo levelInfo, BossRushLevelData levelData)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_010b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Expected I4, but got Unknown
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_0156: Expected I4, but got Unknown
		Nullable config = BossRushConfig.Instance.GetBossRushByActivityIdAndInstanceId(Id, levelData.InstId);
		if (!config.HasValue)
		{
			return new List<IActivityRewardData>();
		}
		List<IActivityRewardData> list = new List<IActivityRewardData>();
		int index = 0;
		foreach (BossRushRewardClaimStatus item2 in levelData.LevelScoreRewardStatus)
		{
			BossRushActivity value = config.Value;
			IntPair val = value.LevelScoreRewardList()[index];
			ActivityRewardData activityRewardData = new ActivityRewardData();
			activityRewardData.Id = levelInfo.GetId();
			value = config.Value;
			activityRewardData.NameText = ConfigMultiTextLang.GetLocalTextNew(value.LevelRewardDesc, (string)null) ?? "";
			activityRewardData.NameTextArgs = new string[2]
			{
				val.Item1.ToString() ?? "",
				levelData.Score.ToString() ?? ""
			};
			activityRewardData.RewardState = (EActivityRewardState)item2;
			activityRewardData.ClickFunction = () =>
			{
				//IL_001d: Unknown result type (might be due to invalid IL or missing references)
				//IL_0022: Unknown result type (might be due to invalid IL or missing references)
				//IL_0030: Unknown result type (might be due to invalid IL or missing references)
				//IL_0035: Unknown result type (might be due to invalid IL or missing references)
				int index2 = index;
				BossRushController instance = BossRushController.Instance;
				int id = Id;
				BossRushActivity value2 = config.Value;
				int id2 = value2.Id;
				value2 = config.Value;
				instance.RequestGetBossRushLevelReward(id, id2, value2.InstId, index2);
			};
			activityRewardData.RewardList = GetRewardItems(val.Item2);
			activityRewardData.RewardButtonText = ConfigMultiTextLang.GetLocalTextNew(GetButtonText((int)item2), (string)null);
			ActivityRewardData item = activityRewardData;
			list.Add(item);
			index++;
		}
		return list;
	}

	private IActivityRewardData CreateTaskReward(ActivityTaskData task)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		EActivityTaskState status = task.Status;
		int current = task.Current;
		int target = task.Target;
		BossRushTaskConfig config = BossRushConfig.Instance.GetBossRushTaskConfig(task.Id);
		ActivityRewardData activityRewardData = new ActivityRewardData();
		activityRewardData.Id = task.Id;
		activityRewardData.NameText = StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(config.Title, (string)null) ?? "", new string[1] { target.ToString() });
		activityRewardData.NameTextArgs = new string[2]
		{
			current.ToString() ?? "",
			target.ToString() ?? ""
		};
		activityRewardData.RewardState = TaskStateToRewardStateResolver.Value[status];
		activityRewardData.ClickFunction = () =>
		{
			BossRushController.Instance.RequestBossRushTaskReward(config.ActivityId);
		};
		activityRewardData.RewardList = GetRewardItems(config.DropId);
		activityRewardData.RewardButtonText = ConfigMultiTextLang.GetLocalTextNew(GetButtonText((int)TaskStateToRewardStateResolver.Value[status]), (string)null);
		return activityRewardData;
	}

	public List<IActivityRewardData> GetTabRewardData(int tabId)
	{
		if (tabId == 0)
		{
			return new List<IActivityRewardData>();
		}
		if (!TabTaskData.TryGetValue(tabId, out List<ActivityTaskData> value))
		{
			return new List<IActivityRewardData>();
		}
		List<IActivityRewardData> list = new List<IActivityRewardData>();
		foreach (ActivityTaskData item2 in value)
		{
			IActivityRewardData item = CreateTaskReward(item2);
			list.Add(item);
		}
		NoLinq.SortStable<IActivityRewardData>(list, (Comparison<IActivityRewardData>)((IActivityRewardData left, IActivityRewardData right) =>
		{
			int num = GetRewardSort(left).CompareTo(GetRewardSort(right));
			return (num == 0) ? left.Id.GetValueOrDefault().CompareTo(right.Id.GetValueOrDefault()) : num;
		}));
		return list;
	}

	public List<IActivityRewardData> GetRewardByLevelId(int? levelId = null)
	{
		int valueOrDefault = levelId.GetValueOrDefault();
		if (!CurrentLevelRewardInfoMap.TryGetValue(valueOrDefault, out List<IActivityRewardData> value))
		{
			return new List<IActivityRewardData>();
		}
		return value;
	}

	public void SetRewardStateClaimed(int levelId, int index)
	{
		if (CurrentLevelRewardInfoMap.TryGetValue(levelId, out List<IActivityRewardData> value) && index < value.Count)
		{
			IActivityRewardData activityRewardData = value[index];
			if (activityRewardData != null)
			{
				activityRewardData.RewardState = EActivityRewardState.Claimed;
			}
		}
	}

	protected override bool GetExDataFinishShowState()
	{
		foreach (ActivityTaskData value in TaskData.Values)
		{
			if (value.Status != EActivityTaskState.FinishedAndClaimed)
			{
				return false;
			}
		}
		return true;
	}

	public int[] GetFinishAndUnclaimedTaskList()
	{
		List<int> list = new List<int>();
		foreach (ActivityTaskData value in TaskData.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				list.Add(value.Id);
			}
		}
		return list.ToArray();
	}
}
