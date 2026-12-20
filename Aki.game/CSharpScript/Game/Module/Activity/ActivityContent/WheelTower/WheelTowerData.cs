using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.WheelTower;

public class WheelTowerData : ActivityBaseData
{
	private readonly Dictionary<bool, NewTowerClimbingLevelRecord> LevelRecordMap = new Dictionary<bool, NewTowerClimbingLevelRecord>();

	private readonly Dictionary<bool, EnergyInfo> EnergyInfoMap = new Dictionary<bool, EnergyInfo>();

	private readonly Dictionary<int, ActivityTaskData> TaskMap = new Dictionary<int, ActivityTaskData>();

	private readonly Dictionary<int, ActivityTaskData> SeasonTaskDataMap = new Dictionary<int, ActivityTaskData>();

	private readonly Dictionary<int, Dictionary<int, IList<NewTowerRecommendTeam>>> RecommendLineUpMap = new Dictionary<int, Dictionary<int, IList<NewTowerRecommendTeam>>>();

	private readonly List<int> ReceivedSeasonScoreRewards = new List<int>();

	private readonly Dictionary<int, IWheelTowerMedalGroupData> MedalGroupDataMap = new Dictionary<int, IWheelTowerMedalGroupData>();

	private readonly Dictionary<int, List<NewTowerMedal>> SortedMedalConfigCache = new Dictionary<int, List<NewTowerMedal>>();

	public int CycleId { get; private set; } = -1;

	public double CycleBeginTime { get; private set; } = -1.0;

	public double CycleEndTime { get; private set; } = -1.0;

	public bool IsRequestedRecommendLineUp { get; private set; }

	public int SeasonId { get; private set; } = 1;

	public double SeasonBeginTime { get; private set; }

	public double SeasonEndTime { get; private set; }

	protected override void PhraseEx(ActivityData data)
	{
		WheelTowerModel.Instance.SetActivityId(Id);
		NewTowerClimbingActivityData newTowerClimbingActivityData = data.NewTowerClimbingActivityData;
		if (newTowerClimbingActivityData != null)
		{
			ParseCycleInfo(newTowerClimbingActivityData);
			ParseLevelRecord((IEnumerable<NewTowerClimbingLevelRecord>)newTowerClimbingActivityData.Records);
			ParseEnergyInfo((IEnumerable<NewTowerClimbingLevelRecord>)newTowerClimbingActivityData.Records);
			ParseTaskInfo(newTowerClimbingActivityData);
			ParseSeasonInfo(newTowerClimbingActivityData);
		}
	}

	private void ParseCycleInfo(NewTowerClimbingActivityData activityData)
	{
		if (CycleId != -1 && CycleId != activityData.CycleId)
		{
			EventSystem.Instance.Emit(EEventName.WheelTowerCycleChange);
		}
		CycleId = activityData.CycleId;
		CycleBeginTime = MathUtils.Instance.LongToNumber(activityData.CycleBeginTime);
		CycleEndTime = MathUtils.Instance.LongToNumber(activityData.CycleCloseTime);
	}

	private void ParseLevelRecord(IEnumerable<NewTowerClimbingLevelRecord> levelRecords)
	{
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		LevelRecordMap.Clear();
		foreach (NewTowerClimbingLevelRecord levelRecord in levelRecords)
		{
			Nullable levelConfigById = WheelTowerConfig.Instance.GetLevelConfigById(levelRecord.LevelId);
			if (levelConfigById.HasValue)
			{
				NewTowerLevel value = levelConfigById.Value;
				bool key = value.Diff != 0;
				LevelRecordMap[key] = levelRecord;
			}
		}
		UpdateLevelRecordRoleId();
	}

	private void UpdateLevelRecordRoleId()
	{
		foreach (NewTowerClimbingLevelRecord value in LevelRecordMap.Values)
		{
			foreach (TeamChallengeInfo teamChallengeInfo in value.TeamChallengeInfos)
			{
				foreach (RoleSaveInfo roleSaveInfo in teamChallengeInfo.RoleSaveInfos)
				{
					roleSaveInfo.RoleId = CheckMainCharacterCorrect(roleSaveInfo.RoleId);
				}
			}
		}
	}

	private void ParseEnergyInfo(IEnumerable<NewTowerClimbingLevelRecord> levelRecords)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		EnergyInfoMap.Clear();
		foreach (NewTowerClimbingLevelRecord levelRecord in levelRecords)
		{
			Nullable levelConfigById = WheelTowerConfig.Instance.GetLevelConfigById(levelRecord.LevelId);
			if (!levelConfigById.HasValue)
			{
				continue;
			}
			NewTowerLevel value = levelConfigById.Value;
			bool key = value.Diff != 0;
			Dictionary<int, int> dictionary = new Dictionary<int, int>();
			foreach (KeyValuePair<int, int> item in levelRecord.RoleEnergyDict)
			{
				dictionary[CheckMainCharacterCorrect(item.Key)] = item.Value;
			}
			EnergyInfoMap[key] = CreateEnergyInfo(dictionary, (IEnumerable<TeamChallengeInfo>)levelRecord.TeamChallengeInfos);
		}
	}

	public EnergyInfo GetRoundEnergyInfo(bool endless, int round)
	{
		NewTowerClimbingLevelRecord levelRecord = GetLevelRecord(endless);
		int num = Math.Min(round, levelRecord.TeamChallengeInfos.Count);
		HashSet<int> hashSet = new HashSet<int>();
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		for (int i = 0; i < num; i++)
		{
			TeamChallengeInfo val = levelRecord.TeamChallengeInfos[i];
			foreach (int burnRoleId in val.BurnRoleIds)
			{
				hashSet.Add(WheelTowerModel.Instance.TryGetRealRoleId(burnRoleId));
			}
			foreach (RoleSaveInfo roleSaveInfo in val.RoleSaveInfos)
			{
				int key = WheelTowerModel.Instance.TryGetRealRoleId(roleSaveInfo.RoleId);
				dictionary[key] = dictionary.GetValueOrDefault(key, 0) + 1;
			}
		}
		Dictionary<int, int> dictionary2 = new Dictionary<int, int>();
		foreach (int key2 in EnergyInfoMap[endless].RoleEnergyMap.Keys)
		{
			if (hashSet.Contains(key2))
			{
				dictionary2[key2] = 0;
				continue;
			}
			int roleMaxEnergy = WheelTowerModel.Instance.GetRoleMaxEnergy(key2);
			int roleCost = WheelTowerModel.Instance.GetRoleCost(key2);
			dictionary2[key2] = roleMaxEnergy - dictionary.GetValueOrDefault(key2, 0) * roleCost;
		}
		List<TeamChallengeInfo> list = new List<TeamChallengeInfo>();
		for (int j = 0; j < num; j++)
		{
			list.Add(levelRecord.TeamChallengeInfos[j]);
		}
		return CreateEnergyInfo(dictionary2, list);
	}

	private EnergyInfo CreateEnergyInfo(Dictionary<int, int> roleEnergyDict, IEnumerable<TeamChallengeInfo> teamChallengeInfos)
	{
		EnergyInfo energyInfo = new EnergyInfo();
		foreach (KeyValuePair<int, int> item in roleEnergyDict)
		{
			energyInfo.RoleEnergyMap[item.Key] = item.Value;
		}
		foreach (TeamChallengeInfo teamChallengeInfo in teamChallengeInfos)
		{
			foreach (RoleSaveInfo roleSaveInfo in teamChallengeInfo.RoleSaveInfos)
			{
				int num = WheelTowerModel.Instance.TryGetRealRoleId(roleSaveInfo.RoleId);
				if (roleSaveInfo.WeaponIncId != 0)
				{
					energyInfo.WeaponEnergyMap[roleSaveInfo.WeaponIncId] = num;
				}
				foreach (int item2 in roleSaveInfo.PhantomIncId)
				{
					if (item2 != 0)
					{
						energyInfo.PhantomEnergyMap[item2] = num;
					}
				}
				energyInfo.SkillBranchMap[num] = roleSaveInfo.SkillBranchId;
			}
		}
		return energyInfo;
	}

	public int CheckMainCharacterCorrect(int roleId)
	{
		int roleId2 = WheelTowerModel.Instance.TryGetRealRoleId(roleId);
		if (RoleModel.Instance.IsMainRole(roleId2))
		{
			int valueOrDefault = RoleModel.Instance.GetCurSelectMainRoleId().GetValueOrDefault();
			if (WheelTowerModel.Instance.IsTemplateRole(roleId))
			{
				return WheelTowerModel.Instance.GetTemplateRoleId(valueOrDefault);
			}
			return valueOrDefault;
		}
		return roleId;
	}

	private void ParseTaskInfo(NewTowerClimbingActivityData activityData)
	{
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (NewTowerClimbingLevelRecord record in activityData.Records)
		{
			Nullable levelConfigById = WheelTowerConfig.Instance.GetLevelConfigById(record.LevelId);
			if (!levelConfigById.HasValue)
			{
				continue;
			}
			NewTowerLevel value = levelConfigById.Value;
			int diff = value.Diff;
			IReadOnlyList<NewTowerScoreReward> rewardConfigListByLevelId = WheelTowerConfig.Instance.GetRewardConfigListByLevelId(record.LevelId);
			if (rewardConfigListByLevelId == null)
			{
				continue;
			}
			foreach (NewTowerScoreReward item in rewardConfigListByLevelId)
			{
				NewTowerScoreReward current2 = item;
				dictionary[current2.Id] = diff;
			}
		}
		TaskMap.Clear();
		foreach (ActivityTask activityTask in activityData.ActivityTasks)
		{
			ActivityTaskData activityTaskData = new ActivityTaskData();
			activityTaskData.Refresh(activityTask);
			if (dictionary.TryGetValue(activityTaskData.Id, out var value2))
			{
				activityTaskData.TypeId = value2;
			}
			TaskMap[activityTaskData.Id] = activityTaskData;
		}
	}

	public void ParseSeasonInfo(NewTowerClimbingActivityData activityData)
	{
		SeasonId = activityData.SeasonId;
		SeasonBeginTime = MathUtils.Instance.LongToNumber(activityData.SeasonBeginTime);
		SeasonEndTime = MathUtils.Instance.LongToNumber(activityData.SeasonCloseTime);
		ReceivedSeasonScoreRewards.Clear();
		ReceivedSeasonScoreRewards.AddRange((IEnumerable<int>)activityData.ScoreTasks);
		SeasonTaskDataMap.Clear();
		UpdateSeasonTaskList((IList<ActivityTask>)activityData.SeasonTasks);
	}

	public void UpdateSeasonTaskList(IList<ActivityTask> taskList)
	{
		foreach (ActivityTask task in taskList)
		{
			UpdateSeasonTask(task);
		}
	}

	public void RemoveSeasonTaskList(IList<int> taskIds)
	{
		foreach (int taskId in taskIds)
		{
			SeasonTaskDataMap.Remove(taskId);
		}
	}

	private void UpdateSeasonTask(ActivityTask task)
	{
		if (!SeasonTaskDataMap.TryGetValue(task.Id, out ActivityTaskData value))
		{
			value = new ActivityTaskData();
		}
		value.Refresh(task);
		SeasonTaskDataMap[task.Id] = value;
	}

	public bool IsInCycle()
	{
		return CycleId > 0;
	}

	public bool IsInCycleTime()
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime >= CycleBeginTime)
		{
			return serverTime <= CycleEndTime;
		}
		return false;
	}

	public double GetCycleRemainTime()
	{
		return (double)EndShowTime - Time.Instance.ServerTimeStamp / 1000.0;
	}

	public ICountDown GetCycleCountDownData()
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		double num = GetCycleRemainTime();
		if (num <= 1.0)
		{
			num = 1.0;
		}
		ETimeType value = (ETimeType)((num >= 86400.0) ? 3 : ((!(num >= 3600.0)) ? 1 : 2));
		ETimeType value2 = (ETimeType)((num >= 86400.0) ? 2 : ((num >= 3600.0) ? 1 : 0));
		return TimeUtil.Instance.GetCountDownDataFormat2(num, value, value2);
	}

	public bool IsTowerUnlocked()
	{
		if (!IsUnLock())
		{
			return false;
		}
		foreach (NewTowerClimbingLevelRecord value in LevelRecordMap.Values)
		{
			if (value.IsUnlock)
			{
				return true;
			}
		}
		return false;
	}

	public NewTowerClimbingLevelRecord GetLevelRecord(bool isEndless)
	{
		return LevelRecordMap[isEndless];
	}

	public NewTowerClimbingLevelRecord? TryGetLevelRecord(bool isEndless)
	{
		if (!LevelRecordMap.TryGetValue(isEndless, out NewTowerClimbingLevelRecord value))
		{
			return null;
		}
		return value;
	}

	public bool IsLevelUnlocked(bool endless)
	{
		if (LevelRecordMap.TryGetValue(endless, out NewTowerClimbingLevelRecord value))
		{
			return value.IsUnlock;
		}
		return false;
	}

	public int GetHistoryBestScore(bool isEndless)
	{
		return GetLevelRecord(isEndless).HistoryScore;
	}

	public int GetRoundScore(bool isEndless, int round)
	{
		RepeatedField<TeamChallengeInfo> teamChallengeInfos = GetLevelRecord(isEndless).TeamChallengeInfos;
		if (round < 0 || round >= teamChallengeInfos.Count)
		{
			return 0;
		}
		TeamChallengeInfo val = teamChallengeInfos[round];
		if (val == null)
		{
			return 0;
		}
		return val.TeamScore;
	}

	public int GetRoundTotalScore(bool isEndless, int round)
	{
		int num = 0;
		for (int i = 0; i <= round; i++)
		{
			num += GetRoundScore(isEndless, i);
		}
		return num;
	}

	public int GetTotalScore(bool isEndless)
	{
		if (GetLevelRecord(isEndless).TeamChallengeInfos.Count > 0)
		{
			return GetRoundTotalScore(isEndless, GetLevelRecord(isEndless).TeamChallengeInfos.Count - 1);
		}
		return 0;
	}

	public bool IsRewardCanReceive(int rewardId)
	{
		if (TaskMap.TryGetValue(rewardId, out ActivityTaskData value))
		{
			return value.Status == EActivityTaskState.FinishedAndUnclaimed;
		}
		return false;
	}

	public bool IsRewardCompleted(int rewardId)
	{
		if (TaskMap.TryGetValue(rewardId, out ActivityTaskData value))
		{
			return value.Status == EActivityTaskState.FinishedAndClaimed;
		}
		return false;
	}

	public bool HasAnyRewardCanReceive(EFilterMode filterMode = EFilterMode.All)
	{
		return GetCanReceiveRewardId(filterMode).Count > 0;
	}

	public EActivityTaskState GetTaskState(int taskId)
	{
		return TaskMap[taskId].Status;
	}

	public ActivityTaskData GetTask(int taskId)
	{
		return TaskMap[taskId];
	}

	public List<ActivityTaskData> GetFilterTaskList(EFilterMode filterMode = EFilterMode.All)
	{
		List<ActivityTaskData> list = new List<ActivityTaskData>(TaskMap.Values);
		List<ActivityTaskData> list2 = new List<ActivityTaskData>();
		foreach (ActivityTaskData item in list)
		{
			if ((filterMode != EFilterMode.Normal || item.TypeId == 0) && (filterMode != EFilterMode.Endless || item.TypeId != 0))
			{
				list2.Add(item);
			}
		}
		return list2;
	}

	public List<int> GetCanReceiveRewardId(EFilterMode filterMode = EFilterMode.All)
	{
		List<int> list = new List<int>();
		foreach (ActivityTaskData filterTask in GetFilterTaskList(filterMode))
		{
			if (filterTask.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				list.Add(filterTask.Id);
			}
		}
		return list;
	}

	public int GetCurrentRewardProgress(EFilterMode filterMode = EFilterMode.All)
	{
		int num = 0;
		foreach (ActivityTaskData filterTask in GetFilterTaskList(filterMode))
		{
			if (filterTask.Status == EActivityTaskState.FinishedAndClaimed)
			{
				num++;
			}
		}
		return num;
	}

	public int GetTotalRewardProgress(EFilterMode filterMode = EFilterMode.All)
	{
		return GetFilterTaskList(filterMode).Count;
	}

	public void OnSeasonTaskClaim(IList<int> taskIdList)
	{
		foreach (int taskId in taskIdList)
		{
			if (SeasonTaskDataMap.TryGetValue(taskId, out ActivityTaskData value))
			{
				value.Status = EActivityTaskState.FinishedAndClaimed;
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void OnSeasonScoreClaim(IList<int> scoreIdList)
	{
		foreach (int scoreId in scoreIdList)
		{
			if (!ReceivedSeasonScoreRewards.Contains(scoreId))
			{
				ReceivedSeasonScoreRewards.Add(scoreId);
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public List<ActivityTaskData> GetSeasonTaskList()
	{
		return new List<ActivityTaskData>(SeasonTaskDataMap.Values);
	}

	public List<int> GetCanReceiveSeasonRewardIds()
	{
		List<int> list = new List<int>();
		foreach (ActivityTaskData value in SeasonTaskDataMap.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				list.Add(value.Id);
			}
		}
		return list;
	}

	public List<int> GetReceivedSeasonRewardIds()
	{
		List<int> list = new List<int>();
		foreach (ActivityTaskData value in SeasonTaskDataMap.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndClaimed)
			{
				list.Add(value.Id);
			}
		}
		return list;
	}

	public List<int> GetCanReceiveSeasonScoreRewardIds()
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<NewTowerSeasonSAward> seasonScoreRewardConfigList = WheelTowerConfig.Instance.GetSeasonScoreRewardConfigList(SeasonId);
		if (seasonScoreRewardConfigList == null)
		{
			return new List<int>();
		}
		int seasonScoreItemId = WheelTowerConfig.Instance.GetSeasonScoreItemId(SeasonId);
		int itemCountByConfigId = InventoryModel.Instance.GetItemCountByConfigId(seasonScoreItemId);
		List<int> list = new List<int>();
		foreach (NewTowerSeasonSAward item in seasonScoreRewardConfigList)
		{
			NewTowerSeasonSAward current = item;
			if (ReceivedSeasonScoreRewards.IndexOf(current.Id) < 0 && itemCountByConfigId >= current.Score)
			{
				list.Add(current.Id);
			}
		}
		return list;
	}

	public bool IsSeasonScoreRewardReceived(int rewardId)
	{
		return ReceivedSeasonScoreRewards.Contains(rewardId);
	}

	public void OnAddNewRecord(NewTowerResultNotify notify)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		int levelId = notify.LevelId;
		Nullable levelConfigById = WheelTowerConfig.Instance.GetLevelConfigById(levelId);
		if (!levelConfigById.HasValue)
		{
			return;
		}
		NewTowerLevel value = levelConfigById.Value;
		bool flag = value.Diff != 0;
		NewTowerClimbingLevelRecord levelRecord = GetLevelRecord(flag);
		levelRecord.TeamChallengeInfos.Add(notify.TeamChallengeInfo);
		levelRecord.NextMonsterInfoPreview = notify.TeamChallengeInfo.LastMonsterInfoPreview;
		EnergyInfo energyInfo = EnergyInfoMap[flag];
		foreach (RoleSaveInfo roleSaveInfo in notify.TeamChallengeInfo.RoleSaveInfos)
		{
			int num = WheelTowerModel.Instance.TryGetRealRoleId(roleSaveInfo.RoleId);
			int roleCost = WheelTowerModel.Instance.GetRoleCost(num);
			energyInfo.RoleEnergyMap[num] = energyInfo.RoleEnergyMap[num] - roleCost;
			if (roleSaveInfo.WeaponIncId != 0)
			{
				energyInfo.WeaponEnergyMap[roleSaveInfo.WeaponIncId] = num;
			}
			foreach (int item in roleSaveInfo.PhantomIncId)
			{
				if (item != 0)
				{
					energyInfo.PhantomEnergyMap[item] = num;
				}
			}
		}
		levelRecord.Score = notify.AfterLevelScore;
		if (levelRecord.HistoryScore < notify.AfterLevelScore)
		{
			levelRecord.HistoryScore = notify.AfterLevelScore;
		}
	}

	public void ApplyAssistanceBurnEnergyCost(bool isEndless, IList<int> roleIdList)
	{
		if (!EnergyInfoMap.TryGetValue(isEndless, out EnergyInfo value))
		{
			return;
		}
		foreach (int roleId in roleIdList)
		{
			int key = WheelTowerModel.Instance.TryGetRealRoleId(roleId);
			if (value.RoleEnergyMap.ContainsKey(key))
			{
				value.RoleEnergyMap[key] = 0;
			}
		}
	}

	public void ConsumeSpecialBuffTimes(bool isEndless)
	{
		if (LevelRecordMap.TryGetValue(isEndless, out NewTowerClimbingLevelRecord value))
		{
			value.SpecialBuffRestTimes = Math.Max(0, value.SpecialBuffRestTimes - 1);
		}
	}

	public void OnLevelRecordUpdateNotify(NewTowerClimbingLevelRecord levelRecord)
	{
		ParseLevelRecord(new List<NewTowerClimbingLevelRecord> { levelRecord });
		ParseEnergyInfo(new List<NewTowerClimbingLevelRecord> { levelRecord });
	}

	public void OnRoleEnergyUpdateNotify(IList<RecordRoleEnergy> roleEnergyRecordList)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		UpdateLevelRecordRoleId();
		foreach (RecordRoleEnergy roleEnergyRecord in roleEnergyRecordList)
		{
			Nullable levelConfigById = WheelTowerConfig.Instance.GetLevelConfigById(roleEnergyRecord.LevelId);
			if (levelConfigById.HasValue)
			{
				NewTowerLevel value = levelConfigById.Value;
				bool key = value.Diff != 0;
				Dictionary<int, int> roleEnergyDict = new Dictionary<int, int>((IDictionary<int, int>)roleEnergyRecord.RoleEnergyDict);
				EnergyInfoMap[key] = CreateEnergyInfo(roleEnergyDict, (IEnumerable<TeamChallengeInfo>)LevelRecordMap[key].TeamChallengeInfos);
			}
		}
	}

	public void OnTaskClaim(IList<int> taskIdList)
	{
		foreach (int taskId in taskIdList)
		{
			if (TaskMap.TryGetValue(taskId, out ActivityTaskData value))
			{
				value.Status = EActivityTaskState.FinishedAndClaimed;
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void OnTaskUpdateNotify(IList<ActivityTask> activityTaskList)
	{
		foreach (ActivityTask activityTask in activityTaskList)
		{
			if (TaskMap.TryGetValue(activityTask.Id, out ActivityTaskData value))
			{
				value.Refresh(activityTask);
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool CheckFirstOpenPage()
	{
		if (GetExDataFinishShowState())
		{
			return false;
		}
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 0, CycleId, 0) == 0;
	}

	public void ReadRedDot()
	{
		ActivityModel.Instance.SaveActivityData(Id, 0, CycleId, 0, 1);
		EventSystem.Instance.Emit(EEventName.RedDotAdventurePeriodicityTabUpdate);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool ShouldShowSeasonRewardRedDot()
	{
		if (!CheckFirstReadSeasonReward())
		{
			return HasAnySeasonRewardCanReceive();
		}
		return true;
	}

	private bool CheckFirstReadSeasonReward()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 2, SeasonId, 0) == 0;
	}

	public void RecordReadSeasonReward()
	{
		ActivityModel.Instance.SaveActivityData(Id, 2, SeasonId, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool ShouldShowRewardRedDot()
	{
		if (!CheckFirstReadReward())
		{
			return HasAnyRewardCanReceive();
		}
		return true;
	}

	private bool CheckFirstReadReward()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 3, CycleId, 0) == 0;
	}

	public void RecordReadReward()
	{
		ActivityModel.Instance.SaveActivityData(Id, 3, CycleId, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool HasAnyLevelRedDot()
	{
		if (!HasLevelRedDot(endless: false))
		{
			return HasLevelRedDot(endless: true);
		}
		return true;
	}

	public bool HasLevelRedDot(bool endless)
	{
		if (LevelRecordMap.TryGetValue(endless, out NewTowerClimbingLevelRecord value) && value.IsUnlock)
		{
			return CheckFirstEnterLevel(value.LevelId);
		}
		return false;
	}

	private bool CheckFirstEnterLevel(int levelId)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, CycleId, levelId) == 0;
	}

	public void RecordEnterLevel(bool endless)
	{
		int key = (LevelRecordMap.TryGetValue(endless, out NewTowerClimbingLevelRecord value) ? value.LevelId : 0);
		ActivityModel.Instance.SaveActivityData(Id, 1, CycleId, key, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool HasBossHandBookRedDot()
	{
		return CheckFirstOpenBossHandBook();
	}

	private bool CheckFirstOpenBossHandBook()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 4, CycleId, 0) == 0;
	}

	public void RecordOpenBossHandBook()
	{
		ActivityModel.Instance.SaveActivityData(Id, 4, CycleId, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool HasAnySeasonRewardCanReceive()
	{
		if (GetCanReceiveSeasonRewardIds().Count <= 0)
		{
			return GetCanReceiveSeasonScoreRewardIds().Count > 0;
		}
		return true;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (IsInCycle())
		{
			if (!CheckFirstOpenPage() && !ShouldShowSeasonRewardRedDot() && !ShouldShowRewardRedDot())
			{
				return WheelTowerModel.Instance.HasUnreadSeasonMedalRedDot(SeasonId);
			}
			return true;
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		if (!IsInCycle())
		{
			return false;
		}
		bool flag = GetReceivedSeasonRewardIds().Count >= GetSeasonTaskList().Count;
		bool flag2 = GetCurrentRewardProgress() >= GetTotalRewardProgress();
		return flag & flag2;
	}

	public bool GetExDataFinishShowStateExternal()
	{
		return GetExDataFinishShowState();
	}

	public void UpdateRecommendLineUp(IList<NewTowerRecommendLevel> list)
	{
		foreach (NewTowerRecommendLevel item in list)
		{
			if (!RecommendLineUpMap.ContainsKey(item.LevelId))
			{
				RecommendLineUpMap[item.LevelId] = new Dictionary<int, IList<NewTowerRecommendTeam>>();
			}
			RecommendLineUpMap[item.LevelId][item.RecommendId] = (IList<NewTowerRecommendTeam>)item.RecommendTeams;
		}
		IsRequestedRecommendLineUp = true;
	}

	public IList<NewTowerRecommendTeam> GetLevelRecommendTeam(int levelId, int recommendId)
	{
		if (RecommendLineUpMap.TryGetValue(levelId, out Dictionary<int, IList<NewTowerRecommendTeam>> value) && value.TryGetValue(recommendId, out var value2))
		{
			return value2;
		}
		return new List<NewTowerRecommendTeam>();
	}

	private List<NewTowerMedal> GetSortedMedalConfigsByGroupId(int groupId)
	{
		if (SortedMedalConfigCache.TryGetValue(groupId, out List<NewTowerMedal> value))
		{
			return value;
		}
		IReadOnlyList<NewTowerMedal> medalConfigListByGroupId = WheelTowerConfig.Instance.GetMedalConfigListByGroupId(groupId);
		if (medalConfigListByGroupId == null || medalConfigListByGroupId.Count == 0)
		{
			return new List<NewTowerMedal>();
		}
		List<NewTowerMedal> list = new List<NewTowerMedal>(medalConfigListByGroupId);
		NoLinq.SortStable<NewTowerMedal>(list, (Comparison<NewTowerMedal>)((NewTowerMedal left, NewTowerMedal right) => left.Target.CompareTo(right.Target)));
		SortedMedalConfigCache[groupId] = list;
		return list;
	}

	private IWheelTowerMedalGroupData ResolveMedalGroupData(int groupId, int seasonId, int cycleId, int progress, long completeTime)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		//IL_0088: Unknown result type (might be due to invalid IL or missing references)
		List<NewTowerMedal> sortedMedalConfigsByGroupId = GetSortedMedalConfigsByGroupId(groupId);
		int currentMedalId = 0;
		int nextMedalId = 0;
		int currentTarget = 0;
		bool isMaxLevel = false;
		if (sortedMedalConfigsByGroupId.Count > 0)
		{
			bool flag = false;
			foreach (NewTowerMedal item in sortedMedalConfigsByGroupId)
			{
				NewTowerMedal current = item;
				if (current.Target <= progress)
				{
					currentMedalId = current.Id;
					continue;
				}
				nextMedalId = current.Id;
				currentTarget = current.Target;
				flag = true;
				break;
			}
			if (!flag)
			{
				isMaxLevel = true;
				NewTowerMedal val = sortedMedalConfigsByGroupId[sortedMedalConfigsByGroupId.Count - 1];
				currentTarget = val.Target;
			}
		}
		return new WheelTowerMedalGroupData
		{
			GroupId = groupId,
			SeasonId = seasonId,
			CycleId = cycleId,
			Progress = progress,
			CompleteTime = completeTime,
			CurrentMedalId = currentMedalId,
			NextMedalId = nextMedalId,
			CurrentTarget = currentTarget,
			IsMaxLevel = isMaxLevel
		};
	}

	public void ParseMedalInfos(IEnumerable<NewTowerMedalInfo>? infos)
	{
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (KeyValuePair<int, IWheelTowerMedalGroupData> item in MedalGroupDataMap)
		{
			dictionary[item.Key] = item.Value.CurrentMedalId;
		}
		MedalGroupDataMap.Clear();
		if (infos == null)
		{
			return;
		}
		bool flag = false;
		foreach (NewTowerMedalInfo info in infos)
		{
			IWheelTowerMedalGroupData wheelTowerMedalGroupData = ResolveMedalGroupData(info.MedalGroupId, info.SeasonId, info.CycleId, info.Progress, info.CompleteTime);
			MedalGroupDataMap[wheelTowerMedalGroupData.GroupId] = wheelTowerMedalGroupData;
			int valueOrDefault = dictionary.GetValueOrDefault(wheelTowerMedalGroupData.GroupId, 0);
			if (wheelTowerMedalGroupData.CurrentMedalId > valueOrDefault)
			{
				flag = true;
			}
		}
		if (flag)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public IWheelTowerMedalGroupData? GetMedalGroupData(int groupId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		if (MedalGroupDataMap.TryGetValue(groupId, out IWheelTowerMedalGroupData value))
		{
			return value;
		}
		List<NewTowerMedal> sortedMedalConfigsByGroupId = GetSortedMedalConfigsByGroupId(groupId);
		if (sortedMedalConfigsByGroupId.Count == 0)
		{
			return null;
		}
		NewTowerMedal val = sortedMedalConfigsByGroupId[0];
		return ResolveMedalGroupData(groupId, val.SeasonId, val.CycleId, 0, 0L);
	}

	public List<IWheelTowerMedalGroupData> GetAllMedalGroupData()
	{
		return new List<IWheelTowerMedalGroupData>(MedalGroupDataMap.Values);
	}
}
