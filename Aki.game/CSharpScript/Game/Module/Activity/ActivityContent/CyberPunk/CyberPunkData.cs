using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;

public class CyberPunkData : ActivityBaseData
{
	private readonly Dictionary<int, EdgeRunnerLordGymPassRecord> AdamSmasherData = new Dictionary<int, EdgeRunnerLordGymPassRecord>();

	private readonly Dictionary<int, ECyberPunkTrialState> TrialRewardStateMap = new Dictionary<int, ECyberPunkTrialState>();

	private List<int> EdgeRunnerFunctionIds = new List<int>();

	private int RewardScoreId;

	private List<ConditionTask> ConditionTasks = new List<ConditionTask>();

	private readonly HashSet<int> UnlockedFunctionIds = new HashSet<int>();

	private readonly HashSet<int> PreUnlockedQuestIds = new HashSet<int>();

	private readonly Dictionary<int, CyberPunkTaskData> TaskDataMap = new Dictionary<int, CyberPunkTaskData>();

	private readonly Dictionary<int, int> LordGymPassRecords = new Dictionary<int, int>();

	protected override void PhraseEx(ActivityData data)
	{
		EdgeRunnerActivityInfo edgeRunnerActivityInfo = data.EdgeRunnerActivityInfo;
		if (edgeRunnerActivityInfo == null)
		{
			return;
		}
		EdgeRunnerFunctionIds = new List<int>((IEnumerable<int>)edgeRunnerActivityInfo.EdgeRunnerFunctionIds);
		ConditionTasks = new List<ConditionTask>((IEnumerable<ConditionTask>)edgeRunnerActivityInfo.ConditionTasks);
		RewardScoreId = edgeRunnerActivityInfo.RewardScoreId;
		AdamSmasherData.Clear();
		LordGymPassRecords.Clear();
		UnlockedFunctionIds.Clear();
		PreUnlockedQuestIds.Clear();
		TaskDataMap.Clear();
		foreach (int preUnlockId in edgeRunnerActivityInfo.PreUnlockIds)
		{
			PreUnlockedQuestIds.Add(preUnlockId);
		}
		InitAdamSmasherData(edgeRunnerActivityInfo);
		InitUnlockedFunctionIds(edgeRunnerActivityInfo);
		InitLordGymPassRecords(edgeRunnerActivityInfo);
		InitTaskDataMap(edgeRunnerActivityInfo);
		InitPreUnlockedQuestIds(edgeRunnerActivityInfo);
		EventSystem.Instance.Emit(EEventName.OnCyberPunkUpdate);
		EventSystem.Instance.Emit(EEventName.OnCyberPunkTaskRefresh);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	private void InitAdamSmasherData(EdgeRunnerActivityInfo activityData)
	{
		foreach (EdgeRunnerLordGymPassRecord edgeRunnerLordGymPassRecord in activityData.EdgeRunnerLordGymPassRecords)
		{
			AdamSmasherData[edgeRunnerLordGymPassRecord.LoadGymId] = edgeRunnerLordGymPassRecord;
		}
	}

	private void InitUnlockedFunctionIds(EdgeRunnerActivityInfo activityData)
	{
		foreach (int edgeRunnerFunctionId in activityData.EdgeRunnerFunctionIds)
		{
			UnlockedFunctionIds.Add(edgeRunnerFunctionId);
		}
	}

	private void InitLordGymPassRecords(EdgeRunnerActivityInfo activityData)
	{
		foreach (EdgeRunnerLordGymPassRecord edgeRunnerLordGymPassRecord in activityData.EdgeRunnerLordGymPassRecords)
		{
			LordGymPassRecords[edgeRunnerLordGymPassRecord.LoadGymId] = edgeRunnerLordGymPassRecord.PassTime;
		}
	}

	private void InitTaskDataMap(EdgeRunnerActivityInfo activityData)
	{
		foreach (ConditionTask conditionTask in activityData.ConditionTasks)
		{
			UpdateSingleTaskData(conditionTask);
		}
	}

	private void InitPreUnlockedQuestIds(EdgeRunnerActivityInfo activityData)
	{
		foreach (int preUnlockId in activityData.PreUnlockIds)
		{
			PreUnlockedQuestIds.Add(preUnlockId);
		}
	}

	public int GetRewardScoreId()
	{
		return RewardScoreId;
	}

	public void UpdateRewardScoreId(int scoreId)
	{
		if (scoreId != RewardScoreId)
		{
			RewardScoreId = scoreId;
		}
	}

	public void AddUnlockedFunctionId(int functionId)
	{
		UnlockedFunctionIds.Add(functionId);
		EventSystem.Instance.Emit(EEventName.OnCyberPunkUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void AddPreUnlockedQuestIds(EdgeRunnerPreUnlockAvailableNotify notify)
	{
		foreach (int preUnlockId in notify.PreUnlockIds)
		{
			PreUnlockedQuestIds.Add(preUnlockId);
		}
		EventSystem.Instance.Emit(EEventName.OnCyberPunkUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool IsFunctionUnlocked(int functionId)
	{
		return UnlockedFunctionIds.Contains(functionId);
	}

	public bool IsFunctionPreUnlocked(int questId)
	{
		return PreUnlockedQuestIds.Contains(questId);
	}

	public List<int> GetUnlockedFunctionIds()
	{
		return new List<int>(UnlockedFunctionIds);
	}

	public List<int> GetPreUnlockedQuestIds()
	{
		return new List<int>(PreUnlockedQuestIds);
	}

	public bool IsLordGymPassed(int lordGymId)
	{
		return LordGymPassRecords.ContainsKey(lordGymId);
	}

	public int GetLordGymPassTime(int lordGymId)
	{
		if (!LordGymPassRecords.TryGetValue(lordGymId, out var value))
		{
			return 0;
		}
		return value;
	}

	public Dictionary<int, int> GetAllLordGymPassRecords()
	{
		return LordGymPassRecords;
	}

	public void RefreshSingleTaskData(ConditionTask task)
	{
		UpdateSingleTaskData(task);
		EventSystem.Instance.Emit(EEventName.OnCyberPunkTaskRefresh);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	private void UpdateSingleTaskData(ConditionTask task)
	{
		if (!TaskDataMap.TryGetValue(task.Id, out CyberPunkTaskData value))
		{
			value = new CyberPunkTaskData();
			TaskDataMap[task.Id] = value;
		}
		bool flag = value.IsClaimed();
		value.Refresh(task);
		if (flag)
		{
			value.SetClaimed();
		}
	}

	public void MarkTaskAsClaimed(int taskId)
	{
		if (TaskDataMap.TryGetValue(taskId, out CyberPunkTaskData value))
		{
			value.SetClaimed();
		}
	}

	public List<CyberPunkTaskData> GetAllTaskData()
	{
		return new List<CyberPunkTaskData>(TaskDataMap.Values);
	}

	public CyberPunkTaskData? GetTaskDataById(int taskId)
	{
		if (!TaskDataMap.TryGetValue(taskId, out CyberPunkTaskData value))
		{
			return null;
		}
		return value;
	}

	public int GetFinishedTaskCount()
	{
		int num = 0;
		foreach (CyberPunkTaskData value in TaskDataMap.Values)
		{
			if (value.IsFinished() || value.IsClaimed())
			{
				num++;
			}
		}
		return num;
	}

	public int GetTotalTaskCount()
	{
		return TaskDataMap.Count;
	}

	public int GetClaimableTaskCount()
	{
		int num = 0;
		foreach (CyberPunkTaskData value in TaskDataMap.Values)
		{
			if (value.IsFinished())
			{
				num++;
			}
		}
		return num;
	}

	public bool HasClaimableTask()
	{
		return GetClaimableTaskCount() > 0;
	}

	public List<int> GetClaimableTaskIds()
	{
		List<int> list = new List<int>();
		foreach (CyberPunkTaskData value in TaskDataMap.Values)
		{
			if (value.IsFinished())
			{
				list.Add(value.Id);
			}
		}
		return list;
	}

	public string GetOverallProgressText()
	{
		return $"{GetFinishedTaskCount()}/{GetTotalTaskCount()}";
	}

	public bool IsAllCompleted()
	{
		return GetFinishedTaskCount() >= GetTotalTaskCount();
	}

	public (int, int) GetTaskProgress()
	{
		int finishedTaskCount = GetFinishedTaskCount();
		int totalTaskCount = GetTotalTaskCount();
		return (finishedTaskCount, totalTaskCount);
	}

	public override bool GetExDataRedPointShowState()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Invalid comparison between Unknown and I4
		if (GetPreGuideQuestFinishState() && HasClaimableTask())
		{
			return true;
		}
		if (HasClaimableTrialRoleReward())
		{
			return true;
		}
		if ((int)GetCyberPunkTaskSliderData().Status == 1)
		{
			return true;
		}
		return HasUnclickedBossEntrance();
	}

	private bool HasUnclickedBossEntrance()
	{
		if (!IsFunctionUnlocked(5))
		{
			return false;
		}
		return !LocalStorage.GetPlayer(ELocalStoragePlayerKey.CyberPunkBossEntranceFirstClicked, defaultValue: false);
	}

	private bool HasClaimableTrialRoleReward()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<EdgeRunnerTrial> configList = ConfigEdgeRunnerTrialByCyberPunkActivityId.GetConfigList(Id, true);
		if (configList == null || configList.Count == 0)
		{
			return false;
		}
		foreach (EdgeRunnerTrial item in configList)
		{
			EdgeRunnerTrial current = item;
			if (ActivityModel.Instance.GetActivityById(current.ActivityId) is ActivityRoleTrialData activityRoleTrialData && activityRoleTrialData.GetRewardStateByRoleId(current.Id) == ERoleTrialRewardState.FinishedAndUnClaimed)
			{
				return true;
			}
		}
		return false;
	}

	public int GetRecommendTaskId()
	{
		List<int> preGuideQuestIds = GetPreGuideQuestIds();
		if (preGuideQuestIds != null && preGuideQuestIds.Count > 0)
		{
			return preGuideQuestIds[0];
		}
		return 0;
	}

	public bool IsRecommendTaskAccepted()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Invalid comparison between Unknown and I4
		int recommendTaskId = GetRecommendTaskId();
		if (recommendTaskId == 0)
		{
			return true;
		}
		return (int)QuestNewModel.Instance.GetQuestState(recommendTaskId) >= 1;
	}

	public string GetRecommendTaskDisplayName()
	{
		int recommendTaskId = GetRecommendTaskId();
		if (recommendTaskId == 0)
		{
			return "";
		}
		string questName = QuestNewModel.Instance.GetQuestName(recommendTaskId);
		if (!string.IsNullOrEmpty(questName))
		{
			return questName;
		}
		IQuest? questConfig = QuestNewModel.Instance.GetQuestConfig(recommendTaskId);
		string text = ((questConfig != null) ? questConfig.TidName : null);
		if (!string.IsNullOrEmpty(text))
		{
			return PublicUtil.Instance.GetConfigTextByKey(text) ?? "";
		}
		return "";
	}

	public List<CyberPunkTaskTabData> GetCyberPunkTaskTabDataList()
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0128: Unknown result type (might be due to invalid IL or missing references)
		//IL_012d: Unknown result type (might be due to invalid IL or missing references)
		int id = Id;
		IReadOnlyList<EdgeRunnerReward> configList = ConfigEdgeRunnerRewardAll.GetConfigList(true);
		IReadOnlyList<EdgeRunnerTag> configList2 = ConfigEdgeRunnerTagAll.GetConfigList(true);
		Dictionary<int, List<EdgeRunnerReward>> dictionary = new Dictionary<int, List<EdgeRunnerReward>>();
		if (configList != null)
		{
			foreach (EdgeRunnerReward item in configList)
			{
				EdgeRunnerReward current = item;
				if (current.ActivityId == id && current.TabId > 0)
				{
					if (!dictionary.TryGetValue(current.TabId, out var value))
					{
						value = new List<EdgeRunnerReward>();
						dictionary[current.TabId] = value;
					}
					value.Add(current);
				}
			}
		}
		List<CyberPunkTaskTabData> list = new List<CyberPunkTaskTabData>();
		if (configList2 == null)
		{
			return list;
		}
		List<EdgeRunnerTag> list2 = new List<EdgeRunnerTag>(configList2);
		NoLinq.SortStable<EdgeRunnerTag>(list2, (Comparison<EdgeRunnerTag>)((EdgeRunnerTag left, EdgeRunnerTag right) => left.Id.CompareTo(right.Id)));
		foreach (EdgeRunnerTag item2 in list2)
		{
			EdgeRunnerTag current2 = item2;
			if (dictionary.TryGetValue(current2.Id, out var value2) && value2.Count > 0)
			{
				string tabName = ConfigMultiTextLang.GetLocalTextNew(current2.TextKey, (string)null) ?? "";
				List<int> list3 = new List<int>(value2.Count);
				for (int num = 0; num < value2.Count; num++)
				{
					EdgeRunnerReward val = value2[num];
					list3.Add(val.Id);
				}
				list.Add(new CyberPunkTaskTabData
				{
					TabId = current2.Id,
					TabName = tabName,
					RewardIds = list3
				});
			}
		}
		return list;
	}

	public List<CyberPunkTaskData> GetCyberPunkTaskListByTabId(int tabId)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0110: Unknown result type (might be due to invalid IL or missing references)
		//IL_0115: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		int id = Id;
		IReadOnlyList<EdgeRunnerReward> configList = ConfigEdgeRunnerRewardAll.GetConfigList(true);
		List<CyberPunkTaskData> allTaskData = GetAllTaskData();
		Dictionary<int, CyberPunkTaskData> dictionary = new Dictionary<int, CyberPunkTaskData>();
		foreach (CyberPunkTaskData item in allTaskData)
		{
			dictionary[item.Id] = item;
		}
		List<EdgeRunnerReward> list = new List<EdgeRunnerReward>();
		if (configList != null)
		{
			foreach (EdgeRunnerReward item2 in configList)
			{
				EdgeRunnerReward current2 = item2;
				if (current2.ActivityId == id && current2.TabId == tabId)
				{
					list.Add(current2);
				}
			}
		}
		Dictionary<int, int> sortMap = new Dictionary<int, int>();
		foreach (EdgeRunnerReward item3 in list)
		{
			EdgeRunnerReward current3 = item3;
			sortMap[current3.Id] = current3.Sort;
		}
		List<CyberPunkTaskData> list2 = new List<CyberPunkTaskData>();
		foreach (EdgeRunnerReward item4 in list)
		{
			EdgeRunnerReward current4 = item4;
			if (dictionary.TryGetValue(current4.Id, out var value))
			{
				list2.Add(value);
				continue;
			}
			CyberPunkTaskData cyberPunkTaskData = new CyberPunkTaskData();
			cyberPunkTaskData.Id = current4.Id;
			cyberPunkTaskData.Current = 0;
			cyberPunkTaskData.Target = 1;
			cyberPunkTaskData.Status = (ConditionTaskState)0;
			cyberPunkTaskData.InitQuestName();
			cyberPunkTaskData.InitRewardList();
			list2.Add(cyberPunkTaskData);
		}
		list2.Sort((CyberPunkTaskData a, CyberPunkTaskData b) =>
		{
			if (a.IsClaimed() != b.IsClaimed())
			{
				if (!a.IsClaimed())
				{
					return -1;
				}
				return 1;
			}
			if (a.IsFinished() != b.IsFinished())
			{
				if (!a.IsFinished())
				{
					return 1;
				}
				return -1;
			}
			int num = (sortMap.TryGetValue(a.Id, out var value2) ? value2 : 0);
			int num2 = (sortMap.TryGetValue(b.Id, out var value3) ? value3 : 0);
			return num - num2;
		});
		return list2;
	}

	public bool HasCyberPunkTaskRedDot(int tabId)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		int id = Id;
		IReadOnlyList<EdgeRunnerReward> configList = ConfigEdgeRunnerRewardAll.GetConfigList(true);
		List<CyberPunkTaskData> allTaskData = GetAllTaskData();
		if (configList == null)
		{
			return false;
		}
		foreach (EdgeRunnerReward item in configList)
		{
			EdgeRunnerReward current = item;
			if (current.ActivityId != id || current.TabId != tabId)
			{
				continue;
			}
			CyberPunkTaskData cyberPunkTaskData = null;
			foreach (CyberPunkTaskData item2 in allTaskData)
			{
				if (item2.Id == current.Id)
				{
					cyberPunkTaskData = item2;
					break;
				}
			}
			if (cyberPunkTaskData != null && cyberPunkTaskData.IsFinished() && !cyberPunkTaskData.IsClaimed())
			{
				return true;
			}
		}
		return false;
	}

	public Nullable GetCyberPunkTaskSliderConfig()
	{
		return ConfigEdgeRunnerScoreRewardById.GetConfig(1, true);
	}

	public CyberPunkTaskSliderData GetCyberPunkTaskSliderData()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		Nullable cyberPunkTaskSliderConfig = GetCyberPunkTaskSliderConfig();
		Nullable config = ConfigEdgeRunnerById.GetConfig(Id, true);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			EdgeRunner valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.ScoreItemId;
		}
		int itemConfigId = num;
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(itemConfigId);
		CyberPunkTaskSliderData cyberPunkTaskSliderData = new CyberPunkTaskSliderData();
		int id;
		EdgeRunnerScoreReward valueOrDefault2;
		if (!cyberPunkTaskSliderConfig.HasValue)
		{
			id = 0;
		}
		else
		{
			valueOrDefault2 = cyberPunkTaskSliderConfig.GetValueOrDefault();
			id = valueOrDefault2.Id;
		}
		cyberPunkTaskSliderData.Id = id;
		int target;
		if (!cyberPunkTaskSliderConfig.HasValue)
		{
			target = 0;
		}
		else
		{
			valueOrDefault2 = cyberPunkTaskSliderConfig.GetValueOrDefault();
			target = valueOrDefault2.Score;
		}
		cyberPunkTaskSliderData.Target = target;
		cyberPunkTaskSliderData.Current = itemCountByConfigId;
		cyberPunkTaskSliderData.Status = (ConditionTaskState)0;
		CyberPunkTaskSliderData cyberPunkTaskSliderData2 = cyberPunkTaskSliderData;
		if (itemCountByConfigId >= cyberPunkTaskSliderData2.Target)
		{
			if (RewardScoreId >= cyberPunkTaskSliderData2.Id && RewardScoreId > 0)
			{
				cyberPunkTaskSliderData2.Status = (ConditionTaskState)2;
			}
			else
			{
				cyberPunkTaskSliderData2.Status = (ConditionTaskState)1;
			}
		}
		return cyberPunkTaskSliderData2;
	}

	public EdgeRunnerLordGymPassRecord? GetAdamSmasherData(int stageId)
	{
		if (!AdamSmasherData.TryGetValue(stageId, out EdgeRunnerLordGymPassRecord value))
		{
			return null;
		}
		return value;
	}

	public void UpdateAdamSmasherPassRecord(EdgeRunnerLordGymPassRecord passRecord)
	{
		AdamSmasherData[passRecord.LoadGymId] = passRecord;
		LordGymPassRecords[passRecord.LoadGymId] = passRecord.PassTime;
	}

	public ECyberPunkTrialState GetTrialRewardState(int trialId)
	{
		if (!TrialRewardStateMap.TryGetValue(trialId, out var value))
		{
			return ECyberPunkTrialState.Undone;
		}
		return value;
	}

	public void SetTrialRewardState(int trialId, ECyberPunkTrialState state)
	{
		TrialRewardStateMap[trialId] = state;
	}

	public List<int> GetEdgeRunnerFunctionIds()
	{
		return EdgeRunnerFunctionIds;
	}

	public List<ConditionTask> GetConditionTasks()
	{
		return ConditionTasks;
	}

	public bool IsEntranceUnlockedByProtocol(int conditionGroup, int unlockConfigId)
	{
		switch (conditionGroup)
		{
		case 1:
		case 2:
		case 3:
			return IsFunctionUnlocked(unlockConfigId);
		case 4:
			return GetFinishedTaskCount() > 0;
		default:
			return false;
		}
	}
}
