using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.HonamiStory;

public class HonamiStoryActivityData : ActivityBaseData
{
	private readonly Dictionary<int, HonamiStoryAreaData> AreaDataMap = new Dictionary<int, HonamiStoryAreaData>();

	private readonly List<HonamiStoryAreaData> AreaDataList = new List<HonamiStoryAreaData>();

	private readonly Dictionary<int, int> TowerDangerLv2MaxFloorMap = new Dictionary<int, int>();

	private readonly Dictionary<int, HonamiStoryMascotData> MascotDataMap = new Dictionary<int, HonamiStoryMascotData>();

	private readonly List<HonamiStoryMascotData> MascotDataList = new List<HonamiStoryMascotData>();

	private readonly Dictionary<int, HonamiStoryPermanentTaskData> PermanentTaskDataMap = new Dictionary<int, HonamiStoryPermanentTaskData>();

	private readonly Dictionary<int, HonamiStoryLimitTaskData> LimitTaskDataMap = new Dictionary<int, HonamiStoryLimitTaskData>();

	private readonly Dictionary<int, HonamiStoryScoreRewardData> ScoreRewardDataMap = new Dictionary<int, HonamiStoryScoreRewardData>();

	private readonly Dictionary<int, HonamiStorySubQuestData> SubQuestDataMap = new Dictionary<int, HonamiStorySubQuestData>();

	private readonly List<HonamiStoryQuestDataBase> SubTaskDataList = new List<HonamiStoryQuestDataBase>();

	private readonly Dictionary<int, HonamiStoryItemCollectionData> ItemCollectionDataMap = new Dictionary<int, HonamiStoryItemCollectionData>();

	public int CurTarget;

	public int CurHonamiLv;

	public int CurTowerLv;

	private Nullable Config => HonamiStoryConfig.Instance.GetHonamiStoryActivityConfig(Id);

	public int HelpId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryActivity value = Config.Value;
			return value.HelpId;
		}
	}

	public int MarkId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryActivity value = Config.Value;
			return value.MarkId;
		}
	}

	public int ShopId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryActivity value = Config.Value;
			return value.ShopId;
		}
	}

	public int GetActHelpId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryActivity value = Config.Value;
			return value.HelpId;
		}
	}

	public int ActivityQuestId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryActivity value = Config.Value;
			return value.MainQuestId;
		}
	}

	public int AreaInstId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryActivity value = Config.Value;
			return value.AreaInstId;
		}
	}

	public int OutCoinItemId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryActivity value = Config.Value;
			return value.OutCoinItemId;
		}
	}

	public string TowerName
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryActivity value = Config.Value;
			return value.TowerName;
		}
	}

	protected override void OnInit(ActivityData data)
	{
		HonamiStoryActivityInfo honamiStoryActivityInfo = data.HonamiStoryActivityInfo;
		if (honamiStoryActivityInfo == null)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)59, "HonamiStoryActivityData初始化 无效activityInfo", default(ReadOnlySpan<(string, object)>));
			return;
		}
		HonamiStoryModel.Instance.InitActivityInfo(Id, honamiStoryActivityInfo);
		InitHonamiStoryAreaData();
		InitHonamiStoryMascotData();
		InitHonamiStoryPermanentTaskData();
		InitHonamiStoryLimitTaskData();
		InitHonamiStoryScoreRewardData();
		InitItemCollectionData();
		InitSubQuestTaskDataList((IReadOnlyList<ConditionTask>)honamiStoryActivityInfo.AreaTask);
		UpdateHonamiStoryAreaDataList((IEnumerable<HonamiStoryAreaInfo>)honamiStoryActivityInfo.HonamiStoryAreaInfos);
		UpdateHonamiStoryMascotDataList((IEnumerable<HonamiStoryMascotInfo>)honamiStoryActivityInfo.HonamiStoryMascotInfos);
		UpdatePermanentTaskDataList((IEnumerable<ConditionTask>)honamiStoryActivityInfo.HonamiStoryResidentTask);
		UpdateLimitTaskDataList((IEnumerable<ConditionTask>)honamiStoryActivityInfo.HonamiStoryLimitTask);
		UpdateScoreRewardDataList((IEnumerable<HonamiStoryScoreRewardInfo>)honamiStoryActivityInfo.HonamiStoryScoreRewardInfos);
		UpdateItemCollectionDataList((IEnumerable<HonamiStoryItemCollectionInfo>)honamiStoryActivityInfo.HonamiStoryItemCollectionInfos);
		RefreshTowerData((IEnumerable<HonamiStoryTopInfo>)honamiStoryActivityInfo.HonamiStoryTopInfos);
		InitLevelSelectPanelData();
	}

	protected override void PhraseEx(ActivityData data)
	{
		HonamiStoryActivityInfo honamiStoryActivityInfo = data.HonamiStoryActivityInfo;
		if (honamiStoryActivityInfo == null)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)59, "HonamiStoryActivityDataPhrase 无效activityInfo", default(ReadOnlySpan<(string, object)>));
			return;
		}
		HonamiStoryModel.Instance.UpdateActivityInfo(Id, honamiStoryActivityInfo);
		UpdateHonamiStoryAreaDataList((IEnumerable<HonamiStoryAreaInfo>)honamiStoryActivityInfo.HonamiStoryAreaInfos);
		UpdateHonamiStoryMascotDataList((IEnumerable<HonamiStoryMascotInfo>)honamiStoryActivityInfo.HonamiStoryMascotInfos);
		UpdatePermanentTaskDataList((IEnumerable<ConditionTask>)honamiStoryActivityInfo.HonamiStoryResidentTask);
		UpdateLimitTaskDataList((IEnumerable<ConditionTask>)honamiStoryActivityInfo.HonamiStoryLimitTask);
		UpdateScoreRewardDataList((IEnumerable<HonamiStoryScoreRewardInfo>)honamiStoryActivityInfo.HonamiStoryScoreRewardInfos);
		UpdateItemCollectionDataList((IEnumerable<HonamiStoryItemCollectionInfo>)honamiStoryActivityInfo.HonamiStoryItemCollectionInfos);
		UpdateSubQuestTaskDataList((IEnumerable<ConditionTask>)honamiStoryActivityInfo.AreaTask);
		RefreshTowerData((IEnumerable<HonamiStoryTopInfo>)honamiStoryActivityInfo.HonamiStoryTopInfos);
		HonamiStoryModel.Instance.SetTotalRevenueInternal(honamiStoryActivityInfo.TotalRevenue);
	}

	protected override bool GetExDataFinishShowState()
	{
		foreach (HonamiStoryPermanentTaskData value in PermanentTaskDataMap.Values)
		{
			if (value.Status != EActivityTaskState.FinishedAndClaimed)
			{
				return false;
			}
		}
		foreach (HonamiStoryMascotData mascotData in MascotDataList)
		{
			if (mascotData.State != EHonamiStoryCollectState.GotReward)
			{
				return false;
			}
		}
		foreach (HonamiStoryAreaData honamiStoryMascotAreaData in GetHonamiStoryMascotAreaDataList())
		{
			if (honamiStoryMascotAreaData.CollectMascotState != EHonamiStoryCollectState.GotReward)
			{
				return false;
			}
		}
		foreach (HonamiStoryItemCollectionData value2 in ItemCollectionDataMap.Values)
		{
			if (value2.State != EHonamiStoryCollectState.GotReward)
			{
				return false;
			}
		}
		return true;
	}

	public override bool GetExDataRedPointShowState()
	{
		return CheckAllFunctionRedDot();
	}

	public bool CheckAllFunctionRedDot()
	{
		if (!IsUnLock())
		{
			return false;
		}
		bool flag = IsLimitTaskHasRedDot() || IsPermanentTaskHasRedDot();
		if (flag)
		{
			return flag;
		}
		FunctionModel instance = FunctionModel.Instance;
		if (instance != null && instance.IsOpen(10116))
		{
			flag = CanMascotCollectGetReward() || CanAreaCollectGetReward();
			if (flag)
			{
				return flag;
			}
		}
		FunctionModel instance2 = FunctionModel.Instance;
		if (instance2 != null && instance2.IsOpen(10123))
		{
			flag = LocalStorage.GetPlayer(ELocalStoragePlayerKey.HonamiStoryWeaponUnlockSet, new HashSet<int>()).Count > 0;
			if (flag)
			{
				return flag;
			}
		}
		if (FunctionModel.Instance.IsOpen(10118))
		{
			flag = IsItemCollectionHasRedDot();
			if (flag)
			{
				return flag;
			}
		}
		return false;
	}

	private void InitHonamiStoryAreaData()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		foreach (HonamiStoryArea honamiStoryAreaConfig in HonamiStoryConfig.Instance.GetHonamiStoryAreaConfigList(Id))
		{
			HonamiStoryArea current = honamiStoryAreaConfig;
			HonamiStoryAreaData honamiStoryAreaData = new HonamiStoryAreaData(current.Id);
			AreaDataMap[current.Id] = honamiStoryAreaData;
			AreaDataList.Add(honamiStoryAreaData);
		}
	}

	public void UpdateHonamiStoryAreaDataList(IEnumerable<HonamiStoryAreaInfo> areaInfoList)
	{
		foreach (HonamiStoryAreaInfo areaInfo in areaInfoList)
		{
			UpdateHonamiStoryAreaData(areaInfo);
		}
	}

	public void UpdateHonamiStoryAreaData(HonamiStoryAreaInfo areaInfo)
	{
		GetHonamiStoryAreaData(areaInfo.HonamiStoryAreaId)?.UpdateData(areaInfo);
	}

	public HonamiStoryAreaData? GetHonamiStoryAreaData(int id)
	{
		if (AreaDataMap.TryGetValue(id, out HonamiStoryAreaData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "HonamiStoryAreaData 无效Id", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		return null;
	}

	public List<HonamiStoryAreaData> GetHonamiStoryAreaDataList()
	{
		if (AreaDataList.Count == 0)
		{
			Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "HonamiStoryAreaDataList为空", default(ReadOnlySpan<(string, object)>));
		}
		return AreaDataList;
	}

	public List<HonamiStoryAreaData> GetHonamiStoryMascotAreaDataList()
	{
		List<HonamiStoryAreaData> list = new List<HonamiStoryAreaData>();
		foreach (HonamiStoryAreaData areaData in AreaDataList)
		{
			if (areaData.Id != 1 && GetHonamiStoryMascotDataListByAreaId(areaData.Id).Count != 0)
			{
				list.Add(areaData);
			}
		}
		return list;
	}

	public int GetCurrentProgressAreaDataId()
	{
		List<HonamiStoryAreaData> honamiStoryAreaDataList = GetHonamiStoryAreaDataList();
		if (honamiStoryAreaDataList.Count <= 0)
		{
			return 1;
		}
		foreach (HonamiStoryAreaData item in honamiStoryAreaDataList)
		{
			if (item.GetAreaState != EHonamiStoryAreaState.Finished)
			{
				return item.Id;
			}
		}
		return honamiStoryAreaDataList[honamiStoryAreaDataList.Count - 1].Id;
	}

	public bool IsAllAreaPass()
	{
		List<HonamiStoryAreaData> honamiStoryAreaDataList = GetHonamiStoryAreaDataList();
		int count = honamiStoryAreaDataList.Count;
		int num = 0;
		using (List<HonamiStoryAreaData>.Enumerator enumerator = honamiStoryAreaDataList.GetEnumerator())
		{
			while (enumerator.MoveNext() && enumerator.Current.GetAreaState == EHonamiStoryAreaState.Finished)
			{
				num++;
			}
		}
		if (count > 0)
		{
			return num == count;
		}
		return false;
	}

	public bool CanAreaCollectGetReward()
	{
		foreach (HonamiStoryAreaData areaData in AreaDataList)
		{
			if (areaData.IsAreaUnlock && areaData.IsSecretFinished)
			{
				return true;
			}
		}
		return false;
	}

	public void RefreshTowerData(IEnumerable<HonamiStoryTopInfo> towerInfoList)
	{
		foreach (HonamiStoryTopInfo towerInfo in towerInfoList)
		{
			TowerDangerLv2MaxFloorMap[towerInfo.DangerLevel] = towerInfo.MaxFloor;
		}
	}

	public int GetMaxFloorByDangerLv(int lv)
	{
		if (TowerDangerLv2MaxFloorMap.TryGetValue(lv, out var value))
		{
			return value;
		}
		return 0;
	}

	private void InitHonamiStoryMascotData()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		foreach (HonamiStoryMascot honamiStoryMascotConfig in HonamiStoryConfig.Instance.GetHonamiStoryMascotConfigList(Id))
		{
			HonamiStoryMascot current = honamiStoryMascotConfig;
			HonamiStoryMascotData honamiStoryMascotData = new HonamiStoryMascotData(current.Id);
			MascotDataMap[current.Id] = honamiStoryMascotData;
			MascotDataList.Add(honamiStoryMascotData);
		}
	}

	public void UpdateHonamiStoryMascotDataList(IEnumerable<HonamiStoryMascotInfo> mascotInfoList)
	{
		foreach (HonamiStoryMascotInfo mascotInfo in mascotInfoList)
		{
			UpdateHonamiStoryMascotData(mascotInfo);
		}
	}

	public void UpdateHonamiStoryMascotData(HonamiStoryMascotInfo mascotInfo)
	{
		GetHonamiStoryMascotData(mascotInfo.HonamiStoryMascotId)?.UpdateState((EHonamiStoryCollectState)mascotInfo.Status);
	}

	public HonamiStoryMascotData? GetHonamiStoryMascotData(int id)
	{
		if (MascotDataMap.TryGetValue(id, out HonamiStoryMascotData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "HonamiStoryMascotData 无效Id", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		return null;
	}

	public List<HonamiStoryMascotData> GetHonamiStoryMascotDataListByAreaId(int areaId)
	{
		List<HonamiStoryMascotData> list = new List<HonamiStoryMascotData>();
		foreach (HonamiStoryMascotData mascotData in MascotDataList)
		{
			if (mascotData.AreaId == areaId)
			{
				list.Add(mascotData);
			}
		}
		return list;
	}

	public bool CanMascotCollectGetReward()
	{
		foreach (HonamiStoryMascotData mascotData in MascotDataList)
		{
			if (mascotData.State == EHonamiStoryCollectState.Finished)
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckMascotCollectFinished()
	{
		foreach (HonamiStoryMascotData mascotData in MascotDataList)
		{
			if (mascotData.State == EHonamiStoryCollectState.Unfinished)
			{
				return false;
			}
		}
		return true;
	}

	private void InitHonamiStoryPermanentTaskData()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		foreach (HonamiStoryResidentTask honamiStoryPermanentTaskConfig in HonamiStoryConfig.Instance.GetHonamiStoryPermanentTaskConfigList(Id))
		{
			HonamiStoryResidentTask current = honamiStoryPermanentTaskConfig;
			HonamiStoryPermanentTaskData value = new HonamiStoryPermanentTaskData(current.Id);
			PermanentTaskDataMap[current.Id] = value;
		}
	}

	public void UpdatePermanentTaskDataList(IEnumerable<ConditionTask> taskInfoList)
	{
		foreach (ConditionTask taskInfo in taskInfoList)
		{
			UpdatePermanentTaskData(taskInfo);
		}
	}

	public void UpdatePermanentTaskData(ConditionTask taskInfo)
	{
		GetPermanentTaskData(taskInfo.Id)?.UpdateData(taskInfo);
	}

	public HonamiStoryPermanentTaskData? GetPermanentTaskData(int id)
	{
		if (PermanentTaskDataMap.TryGetValue(id, out HonamiStoryPermanentTaskData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "HonamiStoryPermanentTaskData 无效Id", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		return null;
	}

	public List<HonamiStoryPermanentTaskData> GetPermanentTaskDataList()
	{
		List<HonamiStoryPermanentTaskData> list = new List<HonamiStoryPermanentTaskData>();
		foreach (KeyValuePair<int, HonamiStoryPermanentTaskData> item in PermanentTaskDataMap)
		{
			list.Add(item.Value);
		}
		list.Sort((HonamiStoryPermanentTaskData a, HonamiStoryPermanentTaskData b) => (a.Status != b.Status) ? a.Status.CompareTo(b.Status) : a.Id.CompareTo(b.Id));
		return list;
	}

	public List<int> GetPermanentTaskIdsByState(EActivityTaskState state)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, HonamiStoryPermanentTaskData> item in PermanentTaskDataMap)
		{
			if (item.Value.Status == state)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public int GetPermanentTaskTotalNum()
	{
		return PermanentTaskDataMap.Count;
	}

	public bool IsPermanentTaskHasRedDot()
	{
		foreach (HonamiStoryPermanentTaskData value in PermanentTaskDataMap.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	private void InitHonamiStoryLimitTaskData()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		foreach (HonamiStoryLimitTask honamiStoryLimitTaskConfig in HonamiStoryConfig.Instance.GetHonamiStoryLimitTaskConfigList(Id))
		{
			HonamiStoryLimitTask current = honamiStoryLimitTaskConfig;
			HonamiStoryLimitTaskData value = new HonamiStoryLimitTaskData(current.Id);
			LimitTaskDataMap[current.Id] = value;
		}
	}

	public void UpdateLimitTaskDataList(IEnumerable<ConditionTask> limitTaskInfoList)
	{
		foreach (ConditionTask limitTaskInfo in limitTaskInfoList)
		{
			UpdateLimitTaskData(limitTaskInfo);
		}
	}

	public void UpdateLimitTaskData(ConditionTask limitTaskInfo)
	{
		GetLimitTaskData(limitTaskInfo.Id)?.UpdateData(limitTaskInfo);
	}

	public HonamiStoryLimitTaskData? GetLimitTaskData(int id)
	{
		if (LimitTaskDataMap.TryGetValue(id, out HonamiStoryLimitTaskData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "HonamiStoryLimitTaskData 无效Id", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		return null;
	}

	public List<HonamiStoryLimitTaskData> GetLimitTaskDataList()
	{
		List<HonamiStoryLimitTaskData> list = new List<HonamiStoryLimitTaskData>();
		foreach (KeyValuePair<int, HonamiStoryLimitTaskData> item in LimitTaskDataMap)
		{
			list.Add(item.Value);
		}
		list.Sort((HonamiStoryLimitTaskData a, HonamiStoryLimitTaskData b) => (a.Status != b.Status) ? a.Status.CompareTo(b.Status) : a.Id.CompareTo(b.Id));
		return list;
	}

	public List<int> GetFinishedLimitTaskIds()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, HonamiStoryLimitTaskData> item in LimitTaskDataMap)
		{
			if (item.Value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public bool IsLimitTaskHasRedDot()
	{
		foreach (HonamiStoryLimitTaskData value in LimitTaskDataMap.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		foreach (HonamiStoryScoreRewardData value2 in ScoreRewardDataMap.Values)
		{
			if (value2.State == EHonamiStoryCollectState.Finished)
			{
				return true;
			}
		}
		return false;
	}

	private void InitHonamiStoryScoreRewardData()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		foreach (HonamiStoryScoreReward honamiStoryScoreRewardConfig in HonamiStoryConfig.Instance.GetHonamiStoryScoreRewardConfigList(Id))
		{
			HonamiStoryScoreReward current = honamiStoryScoreRewardConfig;
			HonamiStoryScoreRewardData value = new HonamiStoryScoreRewardData(current.Id);
			ScoreRewardDataMap[current.Id] = value;
		}
	}

	public void UpdateScoreRewardDataList(IEnumerable<HonamiStoryScoreRewardInfo> infoList)
	{
		foreach (HonamiStoryScoreRewardInfo info in infoList)
		{
			UpdateScoreRewardData(info);
		}
	}

	public void UpdateScoreRewardData(HonamiStoryScoreRewardInfo info)
	{
		if (ScoreRewardDataMap.TryGetValue(info.ScoreRewardId, out HonamiStoryScoreRewardData value))
		{
			value.UpdateState((EHonamiStoryCollectState)info.Status);
		}
	}

	public HonamiStoryScoreRewardData? GetScoreRewardData(int scoreRewardId)
	{
		if (ScoreRewardDataMap.TryGetValue(scoreRewardId, out HonamiStoryScoreRewardData value))
		{
			return value;
		}
		return null;
	}

	public List<HonamiStoryScoreRewardData> GetScoreRewardDataList()
	{
		List<HonamiStoryScoreRewardData> list = new List<HonamiStoryScoreRewardData>();
		foreach (KeyValuePair<int, HonamiStoryScoreRewardData> item in ScoreRewardDataMap)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public List<int> GetFinishedScoreRewardIds()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, HonamiStoryScoreRewardData> item in ScoreRewardDataMap)
		{
			if (item.Value.State == EHonamiStoryCollectState.Finished)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public int GetCurrentScore()
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		InventoryModel instance = InventoryModel.Instance;
		HonamiStoryActivity value = Config.Value;
		return instance.GetItemCountByConfigId(value.ScoreItemId);
	}

	public int GetMaxScore()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (HonamiStoryScoreReward honamiStoryScoreRewardConfig in HonamiStoryConfig.Instance.GetHonamiStoryScoreRewardConfigList(Id))
		{
			HonamiStoryScoreReward current = honamiStoryScoreRewardConfig;
			if (num < current.Score)
			{
				num = current.Score;
			}
		}
		return num;
	}

	public void InitSubQuestTaskDataList(IReadOnlyList<ConditionTask> subQuestInfoList)
	{
		SubQuestDataMap.Clear();
		SubTaskDataList.Clear();
		foreach (ConditionTask subQuestInfo in subQuestInfoList)
		{
			HonamiStorySubQuestData honamiStorySubQuestData = new HonamiStorySubQuestData(subQuestInfo.Id);
			SubQuestDataMap[subQuestInfo.Id] = honamiStorySubQuestData;
			SubTaskDataList.Add(honamiStorySubQuestData);
			honamiStorySubQuestData.UpdateData(subQuestInfo);
		}
	}

	public void UpdateSubQuestTaskDataList(IEnumerable<ConditionTask> subQuestInfoList)
	{
		foreach (ConditionTask subQuestInfo in subQuestInfoList)
		{
			UpdateSubQuestTaskData(subQuestInfo);
		}
	}

	public void UpdateSubQuestTaskData(ConditionTask subQuestInfo)
	{
		GetSubQuestTaskData(subQuestInfo.Id)?.UpdateData(subQuestInfo);
	}

	public HonamiStorySubQuestData? GetSubQuestTaskData(int id)
	{
		if (SubQuestDataMap.TryGetValue(id, out HonamiStorySubQuestData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "HonamiStoryAreaTaskData 无效Id", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		return null;
	}

	public List<HonamiStoryQuestDataBase> GetSubQuestTaskDataList()
	{
		return SubTaskDataList;
	}

	private void InitItemCollectionData()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (HonamiStoryItemCollection honamiStoryItemCollectionConfig in HonamiStoryConfig.Instance.GetHonamiStoryItemCollectionConfigList(Id))
		{
			HonamiStoryItemCollection current = honamiStoryItemCollectionConfig;
			HonamiStoryItemCollectionData value = new HonamiStoryItemCollectionData(current);
			ItemCollectionDataMap[current.ItemId] = value;
		}
	}

	public void UpdateItemCollectionDataList(IEnumerable<HonamiStoryItemCollectionInfo> itemCollectionInfoList)
	{
		foreach (HonamiStoryItemCollectionInfo itemCollectionInfo in itemCollectionInfoList)
		{
			GetItemCollectionData(itemCollectionInfo.HonamiStoryItemId)?.UpdateData(itemCollectionInfo);
		}
	}

	public HonamiStoryItemCollectionData? GetItemCollectionData(int id)
	{
		if (ItemCollectionDataMap.TryGetValue(id, out HonamiStoryItemCollectionData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)287, (ELogAuthor)79, "HonamiStoryItemCollectionData 无效Id", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		return null;
	}

	public List<HonamiStoryItemCollectionData> GetItemCollectionDataList()
	{
		List<HonamiStoryItemCollectionData> list = new List<HonamiStoryItemCollectionData>();
		foreach (KeyValuePair<int, HonamiStoryItemCollectionData> item in ItemCollectionDataMap)
		{
			list.Add(item.Value);
		}
		return list;
	}

	public bool IsItemCollectionHasRedDot()
	{
		foreach (HonamiStoryItemCollectionData value in ItemCollectionDataMap.Values)
		{
			if (value.State == EHonamiStoryCollectState.Finished)
			{
				return true;
			}
		}
		return false;
	}

	private void InitLevelSelectPanelData()
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = Config;
		int curHonamiLv;
		HonamiStoryActivity valueOrDefault;
		if (!config.HasValue)
		{
			curHonamiLv = 0;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			curHonamiLv = valueOrDefault.OriAreaDangerLevel;
		}
		CurHonamiLv = curHonamiLv;
		config = Config;
		int curTowerLv;
		if (!config.HasValue)
		{
			curTowerLv = 0;
		}
		else
		{
			valueOrDefault = config.GetValueOrDefault();
			curTowerLv = valueOrDefault.OriTopTowerDangerLevel;
		}
		CurTowerLv = curTowerLv;
	}

	public bool IsLevelSelectHasViewRedDot()
	{
		if (!FunctionModel.Instance.IsOpen(10121))
		{
			int currentProgressAreaDataId = GetCurrentProgressAreaDataId();
			int count = GetHonamiStoryAreaDataList().Count;
			HonamiStoryAreaData honamiStoryAreaData = GetHonamiStoryAreaData(currentProgressAreaDataId);
			if (currentProgressAreaDataId <= count && honamiStoryAreaData != null && honamiStoryAreaData.IsAreaCanEnter)
			{
				return true;
			}
			return false;
		}
		return LocalStorage.GetPlayer(ELocalStoragePlayerKey.HonamiStorySelectLvTowerUnLockTogRedDot, defaultValue: false);
	}
}
