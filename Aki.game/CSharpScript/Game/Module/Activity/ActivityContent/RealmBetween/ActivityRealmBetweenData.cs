using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;

public class ActivityRealmBetweenData : ActivityBaseData
{
	public const int PHANTOM_ID_OFFSET = 6000000;

	public readonly Dictionary<int, IRealmBetweenLevelData> TravelLevelData = new Dictionary<int, IRealmBetweenLevelData>();

	public int TravelLevel;

	private int LastTravelLevelInternal;

	private int LastExpCountInternal;

	private int LastCurrentExpCountInternal;

	protected Dictionary<int, RealmBetweenAreaData> AreaDataMap = new Dictionary<int, RealmBetweenAreaData>();

	public Dictionary<int, ActivityTaskData> AreaTaskMap = new Dictionary<int, ActivityTaskData>();

	public FinalTravelTaskData? TaskFinalRewardData;

	public Dictionary<int, bool> PhantomDataMap = new Dictionary<int, bool>();

	public Dictionary<int, ActivityTaskData> MotorChallengeRewardDataMap = new Dictionary<int, ActivityTaskData>();

	public Dictionary<int, MotorChallengePlayData> MotorChallengePlayDataMap = new Dictionary<int, MotorChallengePlayData>();

	public int LastTravelLevel
	{
		get
		{
			int lastTravelLevelInternal = LastTravelLevelInternal;
			LastTravelLevelInternal = TravelLevel;
			return lastTravelLevelInternal;
		}
	}

	public int LastCurrentExpCount
	{
		get
		{
			int lastCurrentExpCountInternal = LastCurrentExpCountInternal;
			LastCurrentExpCountInternal = GetCurrentExp();
			return lastCurrentExpCountInternal;
		}
	}

	public int LastExpCount
	{
		get
		{
			int lastExpCountInternal = LastExpCountInternal;
			LastExpCountInternal = GetExpItemCount();
			return lastExpCountInternal;
		}
	}

	public int MaxTravelLevel
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			RealmBetweenConfig activityConfig = GetActivityConfig();
			return activityConfig.MaxLevel;
		}
	}

	protected override void OnInit(ActivityData data)
	{
		InitTravelLevelData();
		InitTravelAreaData();
		InitPhantomData();
		InitMotorChallengeData();
		RealmBetweenActivityInfo realmBetweenActivityInfo = data.RealmBetweenActivityInfo;
		if (realmBetweenActivityInfo != null)
		{
			TravelLevel = realmBetweenActivityInfo.RealmBetweenLevel;
			LastTravelLevelInternal = realmBetweenActivityInfo.RealmBetweenLevel;
			LastCurrentExpCountInternal = GetCurrentExp();
			LastExpCountInternal = GetExpItemCount();
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		RealmBetweenActivityInfo realmBetweenActivityInfo = data.RealmBetweenActivityInfo;
		if (realmBetweenActivityInfo != null)
		{
			RefreshRealmBetweenData(realmBetweenActivityInfo);
		}
	}

	protected void RefreshRealmBetweenData(RealmBetweenActivityInfo info)
	{
		TravelLevel = info.RealmBetweenLevel;
		for (int i = 0; i < info.UnLockAreas.Count; i++)
		{
			UnlockAreaData(info.UnLockAreas[i]);
		}
		for (int j = 0; j < info.ActivityTasks.Count; j++)
		{
			ConditionTask task = info.ActivityTasks[j];
			RefreshTravelTaskData(task);
		}
		TaskFinalRewardData.IsReceived = info.GetFullReward;
		for (int k = 0; k < info.MonsterGain.Count; k++)
		{
			UnlockPhantom(info.MonsterGain[k]);
		}
		for (int l = 0; l < info.SoarLevels.Count; l++)
		{
			RealmBetweenMotorcycleInfo challengeInfo = info.SoarLevels[l];
			RefreshMotorChallengePlayData(challengeInfo);
		}
		foreach (int key in MotorChallengePlayDataMap.Keys)
		{
			RefreshMotorChallengeUnlockState(key);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		if (CanTravelLevelUp())
		{
			return true;
		}
		if (GetTaskRedDotState(checkAreaUnlock: true))
		{
			return true;
		}
		if (GetAllMotorItemRedDot())
		{
			return true;
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		if (MaxTravelLevel != TravelLevel)
		{
			return false;
		}
		if (TaskFinalRewardData != null && !TaskFinalRewardData.IsReceived)
		{
			return false;
		}
		foreach (ActivityTaskData value in AreaTaskMap.Values)
		{
			if (value.Status != EActivityTaskState.FinishedAndClaimed)
			{
				return false;
			}
		}
		foreach (ActivityTaskData value2 in MotorChallengeRewardDataMap.Values)
		{
			if (value2.Status != EActivityTaskState.FinishedAndClaimed)
			{
				return false;
			}
		}
		return true;
	}

	public bool SaveFirstCheckRedDotState(ERealmBetweenSaveFlag saveFlag, int id = 0)
	{
		if (ActivityModel.Instance.GetActivityCacheData(Id, 0, (int)saveFlag, id, 0) == 1)
		{
			return true;
		}
		ActivityModel.Instance.SaveActivityData(Id, (int)saveFlag, id, 0, 1);
		RefreshActivityRedDotState();
		return false;
	}

	public (int current, int total) GetTypeProgress(ERealmBetweenSubType subType)
	{
		int num = 0;
		int item = 1;
		switch (subType)
		{
		case ERealmBetweenSubType.TravelTask:
			num = GetFinishedAreaTaskCount();
			item = AreaTaskMap.Count;
			break;
		case ERealmBetweenSubType.PhantomCollect:
			foreach (bool value in PhantomDataMap.Values)
			{
				if (value)
				{
					num++;
				}
			}
			item = PhantomDataMap.Count;
			break;
		case ERealmBetweenSubType.MotorChallenge:
			foreach (ActivityTaskData value2 in MotorChallengeRewardDataMap.Values)
			{
				if (value2.Status == EActivityTaskState.FinishedAndClaimed)
				{
					num++;
				}
			}
			item = MotorChallengeRewardDataMap.Count;
			break;
		}
		return (current: num, total: item);
	}

	public bool GetTypeRedDotState(ERealmBetweenSubType subType)
	{
		return subType switch
		{
			ERealmBetweenSubType.TravelTask => GetTaskRedDotState(), 
			ERealmBetweenSubType.MotorChallenge => GetAllMotorItemRedDot(), 
			_ => false, 
		};
	}

	public bool GetTypeNewState(ERealmBetweenSubType subType)
	{
		return subType switch
		{
			ERealmBetweenSubType.TravelTask => GetAllAreaNewUnlockState(), 
			ERealmBetweenSubType.PhantomCollect => GetAllPhantomNewUnlockState(), 
			ERealmBetweenSubType.MotorChallenge => RefreshAndGetAllMotorItemNewUnlock(), 
			_ => false, 
		};
	}

	public void RefreshActivityRedDotState()
	{
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public RealmBetweenConfig GetActivityConfig()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		return ActivityRealmBetweenConfig.Instance.GetActivityConfig(Id).Value;
	}

	private Comparison<ActivityTaskData> SortTaskData()
	{
		return (ActivityTaskData a, ActivityTaskData b) => (a.Status == b.Status) ? (a.Id - b.Id) : (a.Status - b.Status);
	}

	private void InitTravelLevelData()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		TravelLevelData.Clear();
		IReadOnlyList<RealmBetweenLevelExp> allLevelExpConfig = ActivityRealmBetweenConfig.Instance.GetAllLevelExpConfig(Id);
		int num = 0;
		foreach (RealmBetweenLevelExp item in allLevelExpConfig)
		{
			RealmBetweenLevelExp current = item;
			RealmBetweenLevelData value = new RealmBetweenLevelData
			{
				Id = current.Id,
				Level = current.Level,
				AccumulateExp = num,
				TargetExp = current.NeedExp
			};
			TravelLevelData[current.Level] = value;
			num += current.NeedExp;
		}
	}

	public int GetExpItemCount()
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		RealmBetweenConfig activityConfig = GetActivityConfig();
		int expItemId = activityConfig.ExpItemId;
		return InventoryModel.Instance.GetItemCountByConfigId(expItemId);
	}

	public int GetCurrentExp()
	{
		int expItemCount = GetExpItemCount();
		int num = (TravelLevelData.TryGetValue(TravelLevel, out IRealmBetweenLevelData value) ? value.AccumulateExp : 0);
		return expItemCount - num;
	}

	public int GetCurrentTargetExp()
	{
		bool flag = MaxTravelLevel == TravelLevel;
		IRealmBetweenLevelData realmBetweenLevelData = TravelLevelData[TravelLevel];
		if (!flag)
		{
			return realmBetweenLevelData.TargetExp;
		}
		return realmBetweenLevelData.AccumulateExp;
	}

	public bool CanTravelLevelUp()
	{
		if (MaxTravelLevel == TravelLevel)
		{
			return false;
		}
		int expItemCount = GetExpItemCount();
		if (!TravelLevelData.TryGetValue(TravelLevel, out IRealmBetweenLevelData value))
		{
			return false;
		}
		int num = value.AccumulateExp + value.TargetExp;
		return expItemCount >= num;
	}

	private void InitTravelAreaData()
	{
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		AreaDataMap.Clear();
		TaskFinalRewardData = new FinalTravelTaskData();
		IReadOnlyList<RealmBetweenTask> allRealmBetweenTaskConfig = ActivityRealmBetweenConfig.Instance.GetAllRealmBetweenTaskConfig(Id);
		TaskFinalRewardData.Target = allRealmBetweenTaskConfig.Count;
		foreach (RealmBetweenArea item in ActivityRealmBetweenConfig.Instance.GetAllAreaConfig(Id))
		{
			RealmBetweenArea current = item;
			RealmBetweenAreaData value = new RealmBetweenAreaData(current.Id);
			AreaDataMap[current.Id] = value;
		}
	}

	public void UnlockAreaData(int areaId)
	{
		if (AreaDataMap.TryGetValue(areaId, out RealmBetweenAreaData value))
		{
			value.IsUnlock = true;
		}
	}

	public void OnNewAreaUnlocked(int areaId)
	{
		UnlockAreaData(areaId);
		ActivityModel.Instance.SaveActivityData(Id, 5, areaId, 0, 0);
	}

	public List<RealmBetweenAreaData> GetAllAreaData()
	{
		List<RealmBetweenAreaData> list = new List<RealmBetweenAreaData>(AreaDataMap.Values);
		list.Sort((RealmBetweenAreaData a, RealmBetweenAreaData b) =>
		{
			//IL_0013: Unknown result type (might be due to invalid IL or missing references)
			//IL_0018: Unknown result type (might be due to invalid IL or missing references)
			//IL_002c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0031: Unknown result type (might be due to invalid IL or missing references)
			RealmBetweenArea value = ActivityRealmBetweenConfig.Instance.GetAreaConfig(a.AreaId).Value;
			RealmBetweenArea value2 = ActivityRealmBetweenConfig.Instance.GetAreaConfig(b.AreaId).Value;
			return (value.Sort == value2.Sort) ? (a.AreaId - b.AreaId) : (value.Sort - value2.Sort);
		});
		return list;
	}

	public bool GetAllAreaNewUnlockState()
	{
		foreach (int key in AreaDataMap.Keys)
		{
			if (GetAreaNewUnlockState(key))
			{
				return true;
			}
		}
		return false;
	}

	public void RefreshTravelTaskData(ConditionTask task)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (!AreaTaskMap.TryGetValue(task.Id, out ActivityTaskData value))
		{
			value = new ActivityTaskData();
			RealmBetweenTask value2 = ActivityRealmBetweenConfig.Instance.GetRealmBetweenTaskConfig(task.Id).Value;
			AreaDataMap[value2.AreaId].TravelTaskIdSet.Add(task.Id);
			AreaTaskMap[task.Id] = value;
		}
		value.Refresh(task, (bool isChanged, EActivityTaskState former, EActivityTaskState after) =>
		{
			if (isChanged && after == EActivityTaskState.FinishedAndClaimed)
			{
				TaskFinalRewardData.FinishedIdSet.Add(task.Id);
			}
		});
	}

	public void SetTravelTaskDataDone(int taskId)
	{
		AreaTaskMap[taskId].Status = EActivityTaskState.FinishedAndClaimed;
		TaskFinalRewardData.FinishedIdSet.Add(taskId);
	}

	public bool IsAreaTaskFinish(int areaId)
	{
		foreach (int item in AreaDataMap[areaId].TravelTaskIdSet)
		{
			if (AreaTaskMap[item].Status != EActivityTaskState.FinishedAndClaimed)
			{
				return false;
			}
		}
		return true;
	}

	public int GetFinishedAreaTaskCount()
	{
		int num = 0;
		foreach (ActivityTaskData value in AreaTaskMap.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndClaimed)
			{
				num++;
			}
		}
		return num;
	}

	public List<ActivityTaskData> GetAreaTaskDataList(int areaId)
	{
		List<ActivityTaskData> list = new List<ActivityTaskData>();
		foreach (int item2 in AreaDataMap[areaId].TravelTaskIdSet)
		{
			ActivityTaskData item = AreaTaskMap[item2];
			list.Add(item);
		}
		list.Sort(SortTaskData());
		return list;
	}

	public bool GetAreaNewUnlockState(int areaId)
	{
		bool isUnlock = AreaDataMap[areaId].IsUnlock;
		bool flag = AreaDataMap[areaId].TravelTaskIdSet.Count > 0;
		bool flag2 = IsAreaTaskFinish(areaId);
		if ((isUnlock && !flag2) & flag)
		{
			return ActivityModel.Instance.GetActivityCacheData(Id, 0, 5, areaId, 0) == 0;
		}
		return false;
	}

	public bool GetAreaRewardState(int areaId)
	{
		RealmBetweenAreaData realmBetweenAreaData = AreaDataMap[areaId];
		if (!realmBetweenAreaData.IsUnlock)
		{
			return false;
		}
		foreach (int item in realmBetweenAreaData.TravelTaskIdSet)
		{
			if (AreaTaskMap[item].Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetTaskRedDotState(bool checkAreaUnlock = false)
	{
		if (TaskFinalRewardData != null && TaskFinalRewardData.CanReceive())
		{
			return true;
		}
		foreach (int key in AreaDataMap.Keys)
		{
			if (checkAreaUnlock && GetAreaNewUnlockState(key))
			{
				return true;
			}
			if (GetAreaRewardState(key))
			{
				return true;
			}
		}
		return false;
	}

	private void InitPhantomData()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		PhantomDataMap.Clear();
		foreach (RealmBetweenPhantomGain item in ActivityRealmBetweenConfig.Instance.GetAllPhantomConfig(Id))
		{
			RealmBetweenPhantomGain current = item;
			PhantomDataMap[current.Id] = false;
		}
	}

	public void UnlockPhantom(int phantomId)
	{
		PhantomDataMap[phantomId] = true;
	}

	public bool GetAllPhantomNewUnlockState()
	{
		foreach (KeyValuePair<int, bool> item in PhantomDataMap)
		{
			if (item.Value && GetPhantomNewUnlockState(item.Key))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetPhantomNewUnlockState(int phantomId)
	{
		int key = phantomId - 6000000;
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 4, key, 0) == 0;
	}

	private void InitMotorChallengeData()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		MotorChallengeRewardDataMap.Clear();
		int num = 0;
		foreach (RealmBetweenChallenge item in ActivityRealmBetweenConfig.Instance.GetAllMotorChallengeConfig())
		{
			RealmBetweenChallenge current = item;
			ActivityTaskData activityTaskData = new ActivityTaskData();
			activityTaskData.Id = current.Id;
			activityTaskData.Target = current.NeedScore;
			MotorChallengeRewardDataMap[current.Id] = activityTaskData;
			if (!MotorChallengePlayDataMap.TryGetValue(current.LevelPlayId, out MotorChallengePlayData value))
			{
				value = new MotorChallengePlayData();
				value.TabIndex = num;
				value.PlayId = current.LevelPlayId;
				value.NameTextId = current.Name;
				value.CheckRedDot = CheckMotorItemRedDot;
				value.CheckFinished = CheckMotorItemFinished;
				value.JumpId = current.JumpId;
				value.ClassId = current.ClassificationId;
				MotorChallengePlayDataMap[current.LevelPlayId] = value;
				num++;
			}
			value.RewardIds.Add(current.Id);
		}
	}

	public void RefreshMotorChallengePlayData(RealmBetweenMotorcycleInfo challengeInfo)
	{
		if (!MotorChallengePlayDataMap.TryGetValue(challengeInfo.MotorcyclePlayId, out MotorChallengePlayData value))
		{
			return;
		}
		value.IsUnlock = true;
		value.HighestPoint = challengeInfo.HistorySoarScore;
		foreach (int rewardId in value.RewardIds)
		{
			ActivityTaskData activityTaskData = MotorChallengeRewardDataMap[rewardId];
			activityTaskData.Current = value.HighestPoint;
			bool flag = false;
			for (int i = 0; i < challengeInfo.ReceiveIds.Count; i++)
			{
				if (challengeInfo.ReceiveIds[i] == rewardId)
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				activityTaskData.Status = EActivityTaskState.FinishedAndClaimed;
			}
			else if (activityTaskData.Current >= activityTaskData.Target)
			{
				activityTaskData.Status = EActivityTaskState.FinishedAndUnclaimed;
			}
			else
			{
				activityTaskData.Status = EActivityTaskState.Active;
			}
		}
	}

	public void SetMotorChallengeRewardDone(int rewardId)
	{
		MotorChallengeRewardDataMap[rewardId].Status = EActivityTaskState.FinishedAndClaimed;
	}

	protected void RefreshMotorChallengeUnlockState(int playId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		MotorChallengePlayData motorChallengePlayData = MotorChallengePlayDataMap[playId];
		RealmBetweenChallenge value = ActivityRealmBetweenConfig.Instance.GetMotorChallengeConfig(motorChallengePlayData.RewardIds[0]).Value;
		motorChallengePlayData.IsNew = false;
		if (TravelLevel >= value.UnlockTravelLevel)
		{
			if (value.UnlockQuestId != 0)
			{
				bool isUnlock = QuestNewModel.Instance.CheckQuestFinished(value.UnlockQuestId);
				motorChallengePlayData.IsUnlock = isUnlock;
			}
			else
			{
				motorChallengePlayData.IsUnlock = true;
			}
			motorChallengePlayData.IsNew = GetMotorItemNewUnlockState(playId);
		}
	}

	public string GetMotorPlayLockTips(int playId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		MotorChallengePlayData motorChallengePlayData = MotorChallengePlayDataMap[playId];
		RealmBetweenChallenge value = ActivityRealmBetweenConfig.Instance.GetMotorChallengeConfig(motorChallengePlayData.RewardIds[0]).Value;
		return value.LockTips;
	}

	public List<MotorChallengePlayData> GetAllMotorTabData()
	{
		return new List<MotorChallengePlayData>(MotorChallengePlayDataMap.Values);
	}

	public List<ActivityTaskData> GetMotorItemDataList(List<int> ids)
	{
		List<ActivityTaskData> list = new List<ActivityTaskData>();
		foreach (int id in ids)
		{
			if (MotorChallengeRewardDataMap.TryGetValue(id, out ActivityTaskData value))
			{
				list.Add(value);
			}
		}
		list.Sort(SortTaskData());
		return list;
	}

	protected bool GetAllMotorItemRedDot()
	{
		foreach (ActivityTaskData value in MotorChallengeRewardDataMap.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	protected bool RefreshAndGetAllMotorItemNewUnlock()
	{
		bool flag = false;
		foreach (int key in MotorChallengePlayDataMap.Keys)
		{
			RefreshMotorChallengeUnlockState(key);
			if (!flag && GetMotorItemNewUnlockState(key))
			{
				flag = true;
			}
		}
		return flag;
	}

	public bool GetMotorItemNewUnlockState(int playId)
	{
		MotorChallengePlayData motorChallengePlayData = MotorChallengePlayDataMap[playId];
		if (motorChallengePlayData.IsUnlock && ActivityModel.Instance.GetActivityCacheData(Id, 0, 7, motorChallengePlayData.TabIndex, 0) == 0)
		{
			return true;
		}
		return false;
	}

	protected bool CheckMotorItemRedDot(int[] ids)
	{
		foreach (int key in ids)
		{
			if (MotorChallengeRewardDataMap.TryGetValue(key, out ActivityTaskData value) && value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	protected bool CheckMotorItemFinished(int[] ids)
	{
		foreach (int key in ids)
		{
			if (MotorChallengeRewardDataMap.TryGetValue(key, out ActivityTaskData value) && value.Status != EActivityTaskState.FinishedAndClaimed)
			{
				return false;
			}
		}
		return true;
	}
}
