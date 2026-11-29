using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.FlagChallenge;

public class FlagChallengeData
{
	private readonly List<FlagChallengeTaskData> TaskDataList = new List<FlagChallengeTaskData>();

	private readonly List<FlagChallengeLevelData> LevelDataList = new List<FlagChallengeLevelData>();

	private readonly Dictionary<int, FlagChallengeLevelData> LevelDataMap = new Dictionary<int, FlagChallengeLevelData>();

	private FlagChallengeRoleLevelInfo LevelInfo;

	private bool IsInited;

	private int ActivityIdIntl;

	private HashSet<int> FormationRoleIdSet = new HashSet<int>();

	private readonly List<FlagChallengeBuffData> BuffDataList = new List<FlagChallengeBuffData>();

	private readonly Dictionary<int, FlagChallengeBuffData> BuffDataMap = new Dictionary<int, FlagChallengeBuffData>();

	private readonly List<FlagChallengeBuffActiveTipsInfo> BuffActiveTipsList = new List<FlagChallengeBuffActiveTipsInfo>();

	private readonly Dictionary<int, List<FlagChallengeStrongholdData>> Level2Strongholds = new Dictionary<int, List<FlagChallengeStrongholdData>>();

	private readonly Dictionary<int, FlagChallengeStrongholdData> StrongholdMap = new Dictionary<int, FlagChallengeStrongholdData>();

	private readonly Dictionary<int, List<FlagChallengeAreaData>> Level2Areas = new Dictionary<int, List<FlagChallengeAreaData>>();

	private readonly Dictionary<int, FlagChallengeAreaData> AreaMap = new Dictionary<int, FlagChallengeAreaData>();

	private readonly Dictionary<int, List<FlagChallengeStrongholdData>> Area2Strongholds = new Dictionary<int, List<FlagChallengeStrongholdData>>();

	private readonly Dictionary<int, int> MarkId2StrongholdId = new Dictionary<int, int>();

	private int? MainViewSelectLevelId;

	public int ActivityId
	{
		get
		{
			return ActivityIdIntl;
		}
		set
		{
			ActivityIdIntl = value;
		}
	}

	public void ParseActivityData(FlagChallengeActivityInfo activityData)
	{
		InitData();
		ParseTaskData((IList<ConditionTask>)activityData.ConditionTasks);
		ParseLevelData((IList<FlagChallengeLevelInfo>)activityData.FlagChallengeLevelInfos);
		ParseStrongHoldData((IList<FlagStrongholdInfo>)activityData.FlagStrongholdInfos);
		ParseRoleLevelData(activityData.FlagChallengeRoleLevelInfo);
		PostParseActivityData();
	}

	private void PostParseActivityData()
	{
		foreach (List<FlagChallengeStrongholdData> value in Area2Strongholds.Values)
		{
			value.Sort((FlagChallengeStrongholdData a, FlagChallengeStrongholdData b) => a.StrongholdConfig.Index - b.StrongholdConfig.Index);
		}
	}

	private void InitData()
	{
		if (!IsInited)
		{
			IsInited = true;
			InitFormationInfo();
			InitBuffData();
			InitAreaData();
			InitRoleLevelData();
		}
	}

	public int? GetMainViewSelectLevelId()
	{
		return MainViewSelectLevelId;
	}

	public void SetMainViewSelectLevelId(int? id)
	{
		MainViewSelectLevelId = id;
	}

	private void ParseTaskData(IList<ConditionTask> tasks)
	{
		foreach (ConditionTask task in tasks)
		{
			UpdateTaskData(task);
		}
	}

	public void UpdateTaskData(ConditionTask task)
	{
		GetOrCreateTaskData(task.Id).Refresh(task);
	}

	private FlagChallengeTaskData GetOrCreateTaskData(int taskId)
	{
		FlagChallengeTaskData flagChallengeTaskData = GetTaskData(taskId);
		if (flagChallengeTaskData == null)
		{
			flagChallengeTaskData = new FlagChallengeTaskData(taskId);
			TaskDataList.Add(flagChallengeTaskData);
		}
		return flagChallengeTaskData;
	}

	public FlagChallengeTaskData? GetTaskData(int id)
	{
		foreach (FlagChallengeTaskData taskData in TaskDataList)
		{
			if (taskData.Id == id)
			{
				return taskData;
			}
		}
		return null;
	}

	public List<FlagChallengeTaskData> GetTaskDataList()
	{
		TaskDataList.Sort(SortTaskData);
		return TaskDataList;
	}

	public bool HasCanReceiveTask()
	{
		foreach (FlagChallengeTaskData taskData in TaskDataList)
		{
			if (taskData.CanReceiveReward())
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetFinishedTaskIdList()
	{
		List<int> list = new List<int>();
		foreach (FlagChallengeTaskData taskData in TaskDataList)
		{
			if (taskData.CanReceiveReward() || taskData.IsTaskReceived())
			{
				list.Add(taskData.Id);
			}
		}
		return list;
	}

	public List<int> GetCanReceiveTaskIdList()
	{
		List<int> list = new List<int>();
		foreach (FlagChallengeTaskData taskData in TaskDataList)
		{
			if (taskData.CanReceiveReward())
			{
				list.Add(taskData.Id);
			}
		}
		return list;
	}

	private int SortTaskData(FlagChallengeTaskData a, FlagChallengeTaskData b)
	{
		if (a.CanReceiveReward() && !b.CanReceiveReward())
		{
			return -1;
		}
		if (!a.CanReceiveReward() && b.CanReceiveReward())
		{
			return 1;
		}
		if (!a.IsTaskReceived() && b.IsTaskReceived())
		{
			return -1;
		}
		if (a.IsTaskReceived() && !b.IsTaskReceived())
		{
			return 1;
		}
		return a.Id - b.Id;
	}

	public string GetTaskProgressText()
	{
		List<FlagChallengeTaskData> taskDataList = GetTaskDataList();
		List<int> finishedTaskIdList = GetFinishedTaskIdList();
		return $"{finishedTaskIdList.Count}/{taskDataList.Count}";
	}

	public bool IsAllTaskReceived()
	{
		foreach (FlagChallengeTaskData taskData in GetTaskDataList())
		{
			if (!taskData.IsTaskReceived())
			{
				return false;
			}
		}
		return true;
	}

	private void ParseLevelData(IList<FlagChallengeLevelInfo> levels)
	{
		foreach (FlagChallengeLevelInfo level in levels)
		{
			UpdateLevelData(level);
		}
		List<FlagChallengeLevelData> levelDataList = GetLevelDataList();
		for (int i = 0; i < levelDataList.Count; i++)
		{
			levelDataList[i].Index = i + 1;
		}
		EventSystem.Instance.Emit(EEventName.OnFlagChallengeUpdateLevelData);
	}

	public void UpdateLevelData(FlagChallengeLevelInfo level)
	{
		int id = level.Id;
		if (!LevelDataMap.TryGetValue(id, out FlagChallengeLevelData value))
		{
			value = new FlagChallengeLevelData(id);
			LevelDataList.Add(value);
			LevelDataMap[id] = value;
		}
		else if (value.IsLocked() && level.State == 1)
		{
			SetLevelNewlyUnlocked(id, value: true);
		}
		value.Refresh(level);
	}

	public FlagChallengeLevelData? GetLevelData(int id)
	{
		LevelDataMap.TryGetValue(id, out FlagChallengeLevelData value);
		return value;
	}

	public List<FlagChallengeLevelData> GetLevelDataList(bool checkHiddenLevel = false)
	{
		LevelDataList.Sort(SortLevelData);
		if (checkHiddenLevel)
		{
			List<FlagChallengeLevelData> list = new List<FlagChallengeLevelData>();
			for (int i = 0; i < LevelDataList.Count; i++)
			{
				FlagChallengeLevelData flagChallengeLevelData = LevelDataList[i];
				if (!flagChallengeLevelData.IsHidden())
				{
					list.Add(flagChallengeLevelData);
				}
			}
			return list;
		}
		return new List<FlagChallengeLevelData>(LevelDataList);
	}

	private int SortLevelData(FlagChallengeLevelData a, FlagChallengeLevelData b)
	{
		return a.Id - b.Id;
	}

	public bool IsAllLevelPassWithoutHidden()
	{
		foreach (FlagChallengeLevelData levelData in GetLevelDataList())
		{
			if (!levelData.IsHiddenLevel() && !levelData.IsCompleted())
			{
				return false;
			}
		}
		return true;
	}

	public bool IsAllLevelPass()
	{
		foreach (FlagChallengeLevelData levelData in GetLevelDataList())
		{
			if (!levelData.IsCompleted())
			{
				return false;
			}
		}
		return true;
	}

	private void InitAreaData()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		foreach (FlagChallengeArea item in FlagChallengeConfig.Instance.GetAreaConfigList() ?? new List<FlagChallengeArea>())
		{
			FlagChallengeArea current = item;
			int id = current.Id;
			FlagChallengeAreaData flagChallengeAreaData = new FlagChallengeAreaData(id, ActivityId);
			int levelId = flagChallengeAreaData.GetLevelId();
			if (!Level2Areas.TryGetValue(levelId, out List<FlagChallengeAreaData> value))
			{
				value = new List<FlagChallengeAreaData>();
				Level2Areas[levelId] = value;
			}
			value.Add(flagChallengeAreaData);
			AreaMap[id] = flagChallengeAreaData;
		}
	}

	public FlagChallengeAreaData? GetAreaData(int areaId)
	{
		AreaMap.TryGetValue(areaId, out FlagChallengeAreaData value);
		return value;
	}

	public List<FlagChallengeAreaData> GetLevelAreaDataList(int levelId)
	{
		Level2Areas.TryGetValue(levelId, out List<FlagChallengeAreaData> value);
		return value ?? new List<FlagChallengeAreaData>();
	}

	public bool IsAreaAllBossStrongholdPass(int areaId)
	{
		foreach (FlagChallengeStrongholdData areaStrongholdData in GetAreaStrongholdDataList(areaId))
		{
			if (areaStrongholdData.IsBossStronghold() && !areaStrongholdData.IsPass)
			{
				return false;
			}
		}
		return true;
	}

	private void ParseStrongHoldData(IList<FlagStrongholdInfo> strongholds)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		foreach (FlagStrongholdInfo stronghold in strongholds)
		{
			FlagStronghold value = FlagChallengeConfig.Instance.GetStrongholdConfig(stronghold.Id).Value;
			UpdateStrongholdData(value.ChallengeLevelId, stronghold);
		}
		EventSystem.Instance.Emit(EEventName.OnFlagChallengeUpdateStrongholdData);
	}

	public void UpdateStrongholdData(int levelId, FlagStrongholdInfo stronghold)
	{
		int id = stronghold.Id;
		if (!StrongholdMap.TryGetValue(id, out FlagChallengeStrongholdData value))
		{
			value = new FlagChallengeStrongholdData(id);
			StrongholdMap[id] = value;
			MarkId2StrongholdId[value.StrongholdConfig.MarkId] = id;
			if (!Level2Strongholds.TryGetValue(levelId, out List<FlagChallengeStrongholdData> value2))
			{
				value2 = new List<FlagChallengeStrongholdData>();
				Level2Strongholds[levelId] = value2;
			}
			value2.Add(value);
			int areaId = value.StrongholdConfig.AreaId;
			if (!Area2Strongholds.TryGetValue(areaId, out List<FlagChallengeStrongholdData> value3))
			{
				value3 = new List<FlagChallengeStrongholdData>();
				Area2Strongholds[areaId] = value3;
			}
			value3.Add(value);
		}
		value.Refresh(stronghold);
	}

	public FlagChallengeStrongholdData? GetStrongholdData(int strongholdId)
	{
		StrongholdMap.TryGetValue(strongholdId, out FlagChallengeStrongholdData value);
		return value;
	}

	public List<FlagChallengeStrongholdData> GetLevelStrongholdDataList(int levelId)
	{
		Level2Strongholds.TryGetValue(levelId, out List<FlagChallengeStrongholdData> value);
		return value ?? new List<FlagChallengeStrongholdData>();
	}

	public List<FlagChallengeStrongholdData> GetAreaStrongholdDataList(int areaId)
	{
		Area2Strongholds.TryGetValue(areaId, out List<FlagChallengeStrongholdData> value);
		return value ?? new List<FlagChallengeStrongholdData>();
	}

	public FlagChallengeStrongholdData? GetStrongholdDataByMarkId(int markId)
	{
		if (!MarkId2StrongholdId.TryGetValue(markId, out var value))
		{
			return null;
		}
		return GetStrongholdData(value);
	}

	public int? GetEasierStrongholdId(int strongholdId)
	{
		FlagChallengeStrongholdData strongholdData = GetStrongholdData(strongholdId);
		if (strongholdData == null)
		{
			return null;
		}
		int challengeLevelId = strongholdData.StrongholdConfig.ChallengeLevelId;
		List<FlagChallengeStrongholdData> levelStrongholdDataList = GetLevelStrongholdDataList(challengeLevelId);
		int? result = null;
		foreach (FlagChallengeStrongholdData item in levelStrongholdDataList)
		{
			if (item.StrongholdConfig.MonsterLevel < strongholdData.StrongholdConfig.MonsterLevel && !item.IsPass && (!result.HasValue || item.StrongholdConfig.MonsterLevel < GetStrongholdData(result.Value).StrongholdConfig.MonsterLevel))
			{
				result = item.Id;
			}
		}
		return result;
	}

	private void InitRoleLevelData()
	{
		LevelInfo = new FlagChallengeRoleLevelInfo
		{
			Level = 0,
			Exp = 0
		};
	}

	private void ParseRoleLevelData(FlagChallengeRoleLevelInfo? roleLevel)
	{
		if (roleLevel != null)
		{
			LevelInfo.Level = roleLevel.PerLevel;
			LevelInfo.Exp = roleLevel.PerExp;
		}
	}

	public void UpdateRoleLevelData(FlagChallengeRoleLevelInfo roleLevel)
	{
		int level = LevelInfo.Level;
		int perLevel = roleLevel.PerLevel;
		LevelInfo.Level = perLevel;
		LevelInfo.Exp = roleLevel.PerExp;
		if (level == perLevel)
		{
			return;
		}
		List<int> buffListByLevelRange = GetBuffListByLevelRange(level, perLevel);
		if (buffListByLevelRange == null || buffListByLevelRange.Count <= 0)
		{
			return;
		}
		SetBuffNewlyUnlocked(value: true);
		foreach (int item in buffListByLevelRange)
		{
			SetBuffNewlyUnlockedState(item, value: true);
		}
		EventSystem.Instance.Emit(EEventName.OnFlagChallengeBuffNewlyUnlock, ActivityId);
		EventSystem.Instance.Emit(EEventName.OnFlagChallengeBattleBuffNewlyUnlock);
	}

	public int GetFixedLevel()
	{
		return LevelInfo.Level;
	}

	public int GetFixedLevelExp()
	{
		return LevelInfo.Exp;
	}

	public int GetTempLevel()
	{
		return 0;
	}

	public int GetTempLevelExp()
	{
		return 0;
	}

	public int GetTotalLevel()
	{
		return LevelInfo.Level;
	}

	public int GetTotalLevelExp()
	{
		return LevelInfo.Exp;
	}

	private void InitFormationInfo()
	{
		HashSet<int> player = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.FlagChallengeFormationRoleIds);
		if (player != null)
		{
			FormationRoleIdSet = player;
		}
	}

	public void SaveFormationInfo(HashSet<int> roleIdSet)
	{
		FormationRoleIdSet = new HashSet<int>(roleIdSet);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.FlagChallengeFormationRoleIds, FormationRoleIdSet);
	}

	public HashSet<int> GetFormationInfo()
	{
		return FormationRoleIdSet;
	}

	private void InitBuffData()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		foreach (FlagChallengeRoleBuff item in FlagChallengeConfig.Instance.GetRoleBuffConfigListByActivityId(ActivityId) ?? new List<FlagChallengeRoleBuff>())
		{
			FlagChallengeRoleBuff current = item;
			int id = current.Id;
			FlagChallengeBuffData flagChallengeBuffData = new FlagChallengeBuffData(id);
			BuffDataMap[id] = flagChallengeBuffData;
			BuffDataList.Add(flagChallengeBuffData);
		}
		BuffDataList.Sort((FlagChallengeBuffData a, FlagChallengeBuffData b) => a.Id - b.Id);
		for (int num = 1; num < BuffDataList.Count; num++)
		{
			FlagChallengeBuffData flagChallengeBuffData2 = BuffDataList[num];
			FlagChallengeBuffData flagChallengeBuffData3 = BuffDataList[num - 1];
			flagChallengeBuffData2.SetStartLevel(flagChallengeBuffData3.GetEndLevel() + 1);
			flagChallengeBuffData2.SetIndex(num);
		}
	}

	public FlagChallengeBuffData? GetBuffData(int id)
	{
		BuffDataMap.TryGetValue(id, out FlagChallengeBuffData value);
		return value;
	}

	public List<FlagChallengeBuffData> GetBuffDataList()
	{
		return BuffDataList;
	}

	public FlagChallengeBuffData GetBuffDataByLevel(int level)
	{
		FlagChallengeBuffData flagChallengeBuffData = null;
		foreach (FlagChallengeBuffData buffData in BuffDataList)
		{
			if (buffData.GetStartLevel() <= level && buffData.GetEndLevel() >= level)
			{
				flagChallengeBuffData = buffData;
				break;
			}
		}
		if (flagChallengeBuffData == null)
		{
			return BuffDataList[BuffDataList.Count - 1];
		}
		return flagChallengeBuffData;
	}

	private List<int> GetBuffListByLevelRange(int oldLevel, int newLevel)
	{
		List<int> list = new List<int>();
		foreach (FlagChallengeBuffData buffData in BuffDataList)
		{
			if (buffData.GetEndLevel() > oldLevel && buffData.GetEndLevel() <= newLevel)
			{
				list.Add(buffData.Id);
			}
		}
		return list;
	}

	public void CheckBuffStatusChange(int oldLevel, int newLevel)
	{
		List<FlagChallengeBuffActiveTipsInfo> buffActiveTipsInfoListByLv = GetBuffActiveTipsInfoListByLv(oldLevel, newLevel);
		if (buffActiveTipsInfoListByLv.Count > 0)
		{
			BuffActiveTipsList.AddRange(buffActiveTipsInfoListByLv);
			EUiViewName flagChallengeBuffActiveTips = EUiViewName.FlagChallengeBuffActiveTips;
			if (!UiManager.Instance.IsViewOpen(flagChallengeBuffActiveTips))
			{
				FlagChallengeController.Instance.OpenBuffActiveTipsView(ActivityId);
			}
		}
	}

	public List<FlagChallengeBuffActiveTipsInfo> GetBuffActiveTipsInfoListByLv(int oldLevel, int newLevel)
	{
		if (oldLevel >= newLevel)
		{
			return new List<FlagChallengeBuffActiveTipsInfo>();
		}
		List<FlagChallengeBuffActiveTipsInfo> list = new List<FlagChallengeBuffActiveTipsInfo>();
		foreach (FlagChallengeBuffData buffData in GetBuffDataList())
		{
			if (oldLevel < buffData.GetEndLevel())
			{
				if (newLevel < buffData.GetEndLevel())
				{
					break;
				}
				list.Add(new FlagChallengeBuffActiveTipsInfo
				{
					BuffId = buffData.Id,
					State = buffData.GetBuffStatus()
				});
			}
		}
		return list;
	}

	public List<FlagChallengeBuffActiveTipsInfo> GetBuffActiveTipsList()
	{
		return BuffActiveTipsList;
	}

	public void ClearBuffActiveTipsList()
	{
		BuffActiveTipsList.Clear();
	}

	private ServerStorageSet GetNewlyUnlockedLevelIds()
	{
		return ServerStorageModel.Instance.Get((EClientStorageSystemIdType)29) as ServerStorageSet;
	}

	public bool HasLevelNewlyUnlocked()
	{
		return GetNewlyUnlockedLevelIds().Size() > 0;
	}

	public bool IsLevelNewlyUnlocked(int levelId)
	{
		return GetNewlyUnlockedLevelIds().Has(levelId);
	}

	public void SetLevelNewlyUnlocked(int levelId, bool value)
	{
		ServerStorageSet newlyUnlockedLevelIds = GetNewlyUnlockedLevelIds();
		if (!value)
		{
			if (!newlyUnlockedLevelIds.Has(levelId))
			{
				return;
			}
			newlyUnlockedLevelIds.Remove(levelId);
		}
		else
		{
			newlyUnlockedLevelIds.Add(levelId);
		}
		EventSystem.Instance.Emit(EEventName.OnFlagChallengeLevelNewlyUnlock, levelId);
		EventSystem.Instance.Emit(EEventName.OnFlagChallengeTaskUpdate, ActivityId);
	}

	public bool HasBuffNewlyUnlocked()
	{
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)30) as ServerStorageBoolean).Get() == true;
	}

	public void SetBuffNewlyUnlocked(bool value)
	{
		ServerStorageBoolean serverStorageBoolean = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)30) as ServerStorageBoolean;
		if (serverStorageBoolean.Get() == true != value)
		{
			serverStorageBoolean.Set(value);
			EventSystem.Instance.Emit(EEventName.OnFlagChallengeBuffNewlyUnlock, ActivityId);
			EventSystem.Instance.Emit(EEventName.OnFlagChallengeBattleBuffNewlyUnlock);
		}
	}

	public ServerStorageSet GetNewlyUnlockedBuffIds()
	{
		return ServerStorageModel.Instance.Get((EClientStorageSystemIdType)34) as ServerStorageSet;
	}

	public bool IsBuffNewlyUnlocked(int buffId)
	{
		return GetNewlyUnlockedBuffIds().Has(buffId);
	}

	public void SetBuffNewlyUnlockedState(int buffId, bool value)
	{
		ServerStorageSet newlyUnlockedBuffIds = GetNewlyUnlockedBuffIds();
		if (!value)
		{
			if (!newlyUnlockedBuffIds.Has(buffId))
			{
				return;
			}
			newlyUnlockedBuffIds.Remove(buffId);
		}
		else
		{
			newlyUnlockedBuffIds.Add(buffId);
		}
		EventSystem.Instance.Emit(EEventName.OnFlagChallengeBuffNewlyUnlockHintChanged, buffId);
	}

	public void ClearBuffNewlyUnlocked()
	{
		GetNewlyUnlockedBuffIds().Overwrite(new HashSet<int>());
	}
}
