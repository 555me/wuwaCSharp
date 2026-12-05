using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;

public class MotorFightActivityData : ActivityBaseData
{
	private readonly Dictionary<int, MotorFightLevelData> LevelDataMap = new Dictionary<int, MotorFightLevelData>();

	private List<List<MotorFightLevelData>> LevelTreeList = new List<List<MotorFightLevelData>>();

	private MotorFightLastSaveData LastSavedLevelData;

	private readonly Dictionary<int, MotorFightTaskData> TaskDataMap = new Dictionary<int, MotorFightTaskData>();

	private readonly Dictionary<int, List<MotorFightTaskData>> TabToTaskDataListMap = new Dictionary<int, List<MotorFightTaskData>>();

	private List<MotorFightTaskTab> MotorFightTaskTabList = new List<MotorFightTaskTab>();

	private readonly Dictionary<int, MotorFightItemData> ItemDataMap = new Dictionary<int, MotorFightItemData>();

	private readonly Dictionary<int, List<MotorFightItemData>> TypeToItemDataMap = new Dictionary<int, List<MotorFightItemData>>();

	private List<MotorFightItemType> MotorFightItemTypeList = new List<MotorFightItemType>();

	private readonly Dictionary<int, MotorFightTalentData> TalentDataMap = new Dictionary<int, MotorFightTalentData>();

	private readonly List<MotorFightTalentData> TalentList = new List<MotorFightTalentData>();

	private List<List<MotorFightTalentData>> TalentTreeList = new List<List<MotorFightTalentData>>();

	public int TalentTreeItemId;

	private int SelectedTalentNodeIdInternal;

	private readonly Dictionary<int, MotorFightRoleData> RoleMap = new Dictionary<int, MotorFightRoleData>();

	private readonly List<MotorFightRoleData> RoleList = new List<MotorFightRoleData>();

	private List<MotorFightRankData> MotorFightFriendsRankList = new List<MotorFightRankData>();

	private readonly List<MotorFightRankData> MotorFightRobotRankList = new List<MotorFightRankData>();

	public readonly MotorFightRankData MyRankData = new MotorFightRankData(isMyRank: true);

	public int SelectedTalentNodeId
	{
		get
		{
			if (SelectedTalentNodeIdInternal == 0)
			{
				SelectedTalentNodeIdInternal = GetNextCanUnlockTalentId();
			}
			return SelectedTalentNodeIdInternal;
		}
		set
		{
			SelectedTalentNodeIdInternal = value;
		}
	}

	protected override void OnInit(ActivityData data)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (data.MotorFightActivityPb == null)
		{
			Log.Instance.Error((ELogModule)319, (ELogAuthor)72, "摩托战斗活动数据不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		MotorFightActivity value = MotorFightConfig.Instance.GetMotorFightActivityConfig(Id).Value;
		TalentTreeItemId = value.TalentTreeItemId;
		InitLevelData();
		InitTaskData();
		InitMotorFightItemData();
		InitMotorFightTalentData();
		InitRoleData();
	}

	protected override void PhraseEx(ActivityData data)
	{
		MotorFightActivityPb motorFightActivityPb = data.MotorFightActivityPb;
		if (motorFightActivityPb == null)
		{
			Log.Instance.Error((ELogModule)319, (ELogAuthor)72, "摩托战斗活动数据不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UpdateLevelDataList((IReadOnlyList<MotorFightLevelPb>)motorFightActivityPb.MotorFightLevelPb);
		UpdateTaskData((IReadOnlyList<ConditionTask>)motorFightActivityPb.Task);
		UpdateMotorFightItemDataList((IReadOnlyList<int>)motorFightActivityPb.UnlockedItem);
		if (motorFightActivityPb.TalentTree != null)
		{
			UpdateMotorFightTalentDataList((IReadOnlyList<MotorFightTalentPb>)motorFightActivityPb.TalentTree.Talent);
		}
		UpdateRoleData((IReadOnlyList<int>)motorFightActivityPb.UnlockedRole);
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!IsUnLock())
		{
			return false;
		}
		if (!IsLevelHasRedDot() && !IsTaskHasRedDot() && !IsTalentTreeHasRedDot())
		{
			return IsHandBookHasRedDot();
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		foreach (MotorFightLevelData value in LevelDataMap.Values)
		{
			if (!value.IsFinished)
			{
				return false;
			}
		}
		foreach (MotorFightTaskData value2 in TaskDataMap.Values)
		{
			if (!value2.IsFinished)
			{
				return false;
			}
		}
		return true;
	}

	private void InitLevelData()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorFightLevel config in ConfigMotorFightLevelByActivityId.GetConfigList(Id, true))
		{
			MotorFightLevel current = config;
			MotorFightLevelData motorFightLevelData = new MotorFightLevelData(current);
			LevelDataMap[current.Id] = motorFightLevelData;
			while (LevelTreeList.Count <= motorFightLevelData.Column)
			{
				LevelTreeList.Add(new List<MotorFightLevelData>());
			}
			LevelTreeList[motorFightLevelData.Column].Add(motorFightLevelData);
		}
		foreach (List<MotorFightLevelData> levelTree in LevelTreeList)
		{
			levelTree.Sort((MotorFightLevelData a, MotorFightLevelData b) => a.Row - b.Row);
		}
		foreach (MotorFightLevelData value in LevelDataMap.Values)
		{
			if (value.PreLevelIds.Count > 0)
			{
				value.PreMotorFightLevelData = GetLevelDataById(value.PreLevelIds[0]);
			}
		}
	}

	public MotorFightLevelData? GetLevelDataById(int id)
	{
		if (LevelDataMap.TryGetValue(id, out MotorFightLevelData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)319, (ELogAuthor)72, "摩托战斗关卡数据不存在", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		return null;
	}

	public void UpdateLevelDataList(IReadOnlyList<MotorFightLevelPb> levelInfoList, bool needEmit = false)
	{
		foreach (MotorFightLevelPb levelInfo in levelInfoList)
		{
			MotorFightLevelData levelDataById = GetLevelDataById(levelInfo.LevelId);
			if (levelDataById != null)
			{
				levelDataById.UnlockTime = levelInfo.OpenTime;
				levelDataById.BestScore = levelInfo.BestScore;
				levelDataById.IsFinished = levelInfo.Cleared;
				levelDataById.RoleId = levelInfo.LastRoleId;
			}
		}
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public bool IsLevelHasRedDot()
	{
		foreach (MotorFightLevelData value in LevelDataMap.Values)
		{
			if (value.HasLevelRedDot)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsEndlessLevelUnlock()
	{
		foreach (MotorFightLevelData value in LevelDataMap.Values)
		{
			if (value.Type == EMotorFightLevelType.Endless && value.IsUnLock)
			{
				return true;
			}
		}
		return false;
	}

	public List<List<MotorFightLevelData>> GetLevelTreeList()
	{
		return LevelTreeList;
	}

	public void SetLastSavedLevelData(MotorFightLastSaveData lastSavedLevelData)
	{
		LastSavedLevelData = lastSavedLevelData;
	}

	public MotorFightLastSaveData? GetLastSavedLevelData()
	{
		return LastSavedLevelData;
	}

	public bool HasLastSavedLevelData()
	{
		return LastSavedLevelData != null;
	}

	private void InitTaskData()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorFightTask config in ConfigMotorFightTaskByActivityId.GetConfigList(Id, true))
		{
			MotorFightTask current = config;
			MotorFightTaskData motorFightTaskData = new MotorFightTaskData(current);
			TaskDataMap[current.Id] = motorFightTaskData;
			if (!TabToTaskDataListMap.ContainsKey(current.PageType))
			{
				TabToTaskDataListMap[current.PageType] = new List<MotorFightTaskData>();
			}
			TabToTaskDataListMap[current.PageType].Add(motorFightTaskData);
		}
	}

	private MotorFightTaskData? GetMotorFightTaskData(int taskId)
	{
		if (TaskDataMap.TryGetValue(taskId, out MotorFightTaskData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)319, (ELogAuthor)72, "摩托战斗任务配置不存在", new ReadOnlySpan<(string, object)>(("taskId", (object)taskId)));
		return null;
	}

	public void UpdateTaskData(IReadOnlyList<ConditionTask> taskList, bool needEmit = false)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		foreach (ConditionTask task in taskList)
		{
			MotorFightTaskData? motorFightTaskData = GetMotorFightTaskData(task.Id);
			motorFightTaskData.Status = TaskStateResolver.ConditionState[task.Status];
			motorFightTaskData.Current = task.Current;
			motorFightTaskData.Target = task.Target;
		}
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public void RequestTaskReward(int tabId)
	{
		List<MotorFightTaskData> taskDataList = GetTaskDataList(tabId);
		List<int> list = new List<int>();
		foreach (MotorFightTaskData item in taskDataList)
		{
			if (item.IsUnclaimed)
			{
				list.Add(item.Id);
			}
		}
		MotorFightController.Instance.RequestTaskReward(list);
	}

	public void UpdateTaskRewardStatus(List<ConditionTask> taskInfoList, bool needEmit = false)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		foreach (ConditionTask taskInfo in taskInfoList)
		{
			GetMotorFightTaskData(taskInfo.Id).Status = TaskStateResolver.ConditionState[taskInfo.Status];
		}
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public void GetTaskReward(List<int> taskIds)
	{
		foreach (int taskId in taskIds)
		{
			GetMotorFightTaskData(taskId).Status = EActivityTaskState.FinishedAndClaimed;
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool IsTaskHasRedDot()
	{
		foreach (MotorFightTaskData value in TaskDataMap.Values)
		{
			if (value.IsUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsTaskHasRedDotByTab(int tabId)
	{
		List<MotorFightTaskData> value;
		foreach (MotorFightTaskData item in TabToTaskDataListMap.TryGetValue(tabId, out value) ? value : new List<MotorFightTaskData>())
		{
			if (item.IsUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public List<MotorFightTaskData> GetTaskDataList(int tabId)
	{
		List<MotorFightTaskData> list = (TabToTaskDataListMap.TryGetValue(tabId, out List<MotorFightTaskData> value) ? value : new List<MotorFightTaskData>());
		list.Sort(SortTaskData);
		return list;
	}

	private int SortTaskData(MotorFightTaskData a, MotorFightTaskData b)
	{
		if (a.Status != b.Status)
		{
			return a.Status - b.Status;
		}
		return a.Id - b.Id;
	}

	public int GetTotalTaskNum()
	{
		return TaskDataMap.Count;
	}

	public int GetFinishedTaskNum()
	{
		int num = 0;
		foreach (MotorFightTaskData value in TaskDataMap.Values)
		{
			if (value.IsFinished)
			{
				num++;
			}
		}
		return num;
	}

	public List<MotorFightTaskTab> GetMotorFightTaskTabList()
	{
		if (MotorFightTaskTabList.Count == 0)
		{
			IReadOnlyList<MotorFightTaskTab> configList = ConfigMotorFightTaskTabByActivityId.GetConfigList(Id, true);
			MotorFightTaskTabList = new List<MotorFightTaskTab>(configList);
		}
		return MotorFightTaskTabList;
	}

	private void InitMotorFightItemData()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorFightItem config in ConfigMotorFightItemByActivityId.GetConfigList(Id, true))
		{
			MotorFightItem current = config;
			if (current.IsShowInHandBook)
			{
				MotorFightItemData motorFightItemData = new MotorFightItemData(current);
				ItemDataMap[current.Id] = motorFightItemData;
				int type = current.Type;
				if (!TypeToItemDataMap.ContainsKey(type))
				{
					TypeToItemDataMap[type] = new List<MotorFightItemData>();
				}
				TypeToItemDataMap[type].Add(motorFightItemData);
			}
		}
	}

	public void UpdateMotorFightItemDataList(IReadOnlyList<int> itemIdList, bool needEmit = false)
	{
		foreach (int itemId in itemIdList)
		{
			UpdateMotorFightItemData(itemId);
		}
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public void UpdateMotorFightItemData(int itemId)
	{
		MotorFightItemData motorFightItemData = GetMotorFightItemData(itemId);
		if (motorFightItemData != null)
		{
			motorFightItemData.IsUnLock = true;
		}
	}

	public MotorFightItemData? GetMotorFightItemData(int id)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (ItemDataMap.TryGetValue(id, out MotorFightItemData value))
		{
			return value;
		}
		MotorFightItem value2 = MotorFightConfig.Instance.GetMotorFightItemConfig(id).Value;
		if (value2.IsShowInHandBook)
		{
			Log.Instance.Error((ELogModule)319, (ELogAuthor)72, "获取MotorFightItemData失败", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		}
		return null;
	}

	public Tuple<int, int> GetItemUnlockNum(int type)
	{
		int num = 0;
		if (!TypeToItemDataMap.TryGetValue(type, out List<MotorFightItemData> value))
		{
			return new Tuple<int, int>(0, 0);
		}
		foreach (MotorFightItemData item in value)
		{
			if (item.IsUnLock)
			{
				num++;
			}
		}
		return new Tuple<int, int>(num, value.Count);
	}

	public (int, int) GetAllItemUnlockNum()
	{
		int num = 0;
		foreach (MotorFightItemData value in ItemDataMap.Values)
		{
			if (value.IsUnLock)
			{
				num++;
			}
		}
		return (num, ItemDataMap.Count);
	}

	public List<MotorFightItemData>? GetMotorFightItemDataListByType(int type)
	{
		if (!TypeToItemDataMap.TryGetValue(type, out List<MotorFightItemData> value))
		{
			Log.Instance.Error((ELogModule)319, (ELogAuthor)72, "通过类型获取MotorFightItemDataList失败", new ReadOnlySpan<(string, object)>(("TypeId", (object)type)));
			return null;
		}
		return NoLinq.SortToList<MotorFightItemData>((IEnumerable<MotorFightItemData>)value, (Comparison<MotorFightItemData>)((MotorFightItemData left, MotorFightItemData right) =>
		{
			int num = right.IsUnLock.CompareTo(left.IsUnLock);
			if (num != 0)
			{
				return num;
			}
			num = right.Quality.CompareTo(left.Quality);
			return (num == 0) ? left.Id.CompareTo(right.Id) : num;
		}));
	}

	public bool IsHandBookHasRedDot()
	{
		foreach (MotorFightItemData value in ItemDataMap.Values)
		{
			if (value.HasItemRedDot)
			{
				return true;
			}
		}
		return false;
	}

	public void ReadHandBookRedDot()
	{
		foreach (MotorFightItemData value in ItemDataMap.Values)
		{
			if (value.HasItemRedDot)
			{
				value.ReadItemRedDot();
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public List<MotorFightItemType> GetMotorFightItemTypeList()
	{
		if (MotorFightItemTypeList.Count == 0)
		{
			IReadOnlyList<MotorFightItemType> configList = ConfigMotorFightItemTypeAll.GetConfigList(true);
			MotorFightItemTypeList = new List<MotorFightItemType>(configList);
		}
		return MotorFightItemTypeList;
	}

	private void InitMotorFightTalentData()
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		foreach (MotorFightTalent config in ConfigMotorFightTalentByActivityId.GetConfigList(Id, true))
		{
			MotorFightTalent current = config;
			MotorFightTalentData motorFightTalentData = new MotorFightTalentData(current);
			TalentDataMap[current.Id] = motorFightTalentData;
			TalentList.Add(motorFightTalentData);
			while (TalentTreeList.Count <= motorFightTalentData.Column)
			{
				TalentTreeList.Add(new List<MotorFightTalentData>());
			}
			TalentTreeList[motorFightTalentData.Column].Add(motorFightTalentData);
		}
		foreach (List<MotorFightTalentData> talentTree in TalentTreeList)
		{
			talentTree?.Sort((MotorFightTalentData a, MotorFightTalentData b) => a.Row - b.Row);
		}
		TalentList.Sort((MotorFightTalentData a, MotorFightTalentData b) => a.Id - b.Id);
	}

	public void UpdateMotorFightTalentDataList(IReadOnlyList<MotorFightTalentPb> talentInfoList, bool needEmit = false)
	{
		foreach (MotorFightTalentPb talentInfo in talentInfoList)
		{
			MotorFightTalentData motorFightTalentData = GetMotorFightTalentData(talentInfo.Id);
			if (motorFightTalentData != null)
			{
				motorFightTalentData.IsFinishPreCondition = talentInfo.Unlock;
				motorFightTalentData.IsUnLock = talentInfo.InUse;
			}
		}
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public void UpdateMotorFightTalentData(int talentId)
	{
		MotorFightTalentData motorFightTalentData = GetMotorFightTalentData(talentId);
		if (motorFightTalentData != null)
		{
			motorFightTalentData.IsUnLock = true;
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public MotorFightTalentData? GetMotorFightTalentData(int id)
	{
		if (TalentDataMap.TryGetValue(id, out MotorFightTalentData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)319, (ELogAuthor)72, "获取MotorFightTalentData失败", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
		return null;
	}

	public List<List<MotorFightTalentData>> GetTalentTreeList()
	{
		return TalentTreeList;
	}

	public string GetTalentProgress()
	{
		int count = TalentDataMap.Count;
		int num = 0;
		foreach (MotorFightTalentData value in TalentDataMap.Values)
		{
			if (value.IsUnLock)
			{
				num++;
			}
		}
		return $"{num}/{count}";
	}

	public int GetTalentCoinNum()
	{
		return InventoryModel.Instance.GetItemCountByConfigId(TalentTreeItemId);
	}

	public bool IsPreNodeAllUnlock(MotorFightTalentData data)
	{
		Span<int> preNode = data.PreNode;
		for (int i = 0; i < preNode.Length; i++)
		{
			int id = preNode[i];
			MotorFightTalentData? motorFightTalentData = GetMotorFightTalentData(id);
			if (motorFightTalentData == null || !motorFightTalentData.IsUnLock)
			{
				return false;
			}
		}
		return true;
	}

	public bool IsTalentCanUnlock(MotorFightTalentData data)
	{
		if (!data.IsUnLock && data.IsFinishPreCondition && IsPreNodeAllUnlock(data) && GetTalentCoinNum() >= data.Cost)
		{
			return true;
		}
		return false;
	}

	public bool IsTalentTreeHasRedDot()
	{
		foreach (MotorFightTalentData value in TalentDataMap.Values)
		{
			if (IsTalentCanUnlock(value))
			{
				return true;
			}
		}
		return false;
	}

	public int GetNextCanUnlockTalentId()
	{
		int num = -1;
		foreach (MotorFightTalentData talent in TalentList)
		{
			if (num == -1 && !talent.IsUnLock)
			{
				num = talent.Id;
			}
			if (IsTalentCanUnlock(talent))
			{
				return talent.Id;
			}
		}
		if (num != -1)
		{
			return num;
		}
		return TalentList[TalentList.Count - 1].Id;
	}

	private void InitRoleData()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		foreach (MotorFightRole motorFightRole in MotorFightConfig.Instance.GetMotorFightRoleList(Id))
		{
			MotorFightRole current = motorFightRole;
			MotorFightRoleData motorFightRoleData = new MotorFightRoleData(current);
			RoleMap[current.Id] = motorFightRoleData;
			if (CheckRoleIsValid((EMotorFightRoleType)current.Type, playerGender))
			{
				RoleList.Add(motorFightRoleData);
			}
		}
		RoleList.Sort((MotorFightRoleData a, MotorFightRoleData b) => a.Id - b.Id);
	}

	private bool CheckRoleIsValid(EMotorFightRoleType type, EPlayerGender gender)
	{
		if (type == EMotorFightRoleType.Normal || (type == EMotorFightRoleType.MainRoleMale && gender == EPlayerGender.Male) || (type == EMotorFightRoleType.MainRoleFemale && gender == EPlayerGender.Female))
		{
			return true;
		}
		return false;
	}

	public MotorFightRoleData? GetMotorFightRoleData(int id)
	{
		if (RoleMap.TryGetValue(id, out MotorFightRoleData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)319, (ELogAuthor)72, "获取MotorFightRoleData失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		return null;
	}

	public void UpdateRoleData(IReadOnlyList<int> roleIds, bool needEmit = false)
	{
		foreach (int roleId in roleIds)
		{
			MotorFightRoleData motorFightRoleData = GetMotorFightRoleData(roleId);
			if (motorFightRoleData != null)
			{
				motorFightRoleData.IsUnLock = true;
			}
		}
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public List<MotorFightRoleData> GetMotorFightRoleList()
	{
		return RoleList;
	}

	public int GetLevelUsedRole(int levelId)
	{
		int id = RoleList[0].Id;
		MotorFightLevelData levelDataById = GetLevelDataById(levelId);
		if (levelDataById.RoleId != 0)
		{
			return levelDataById.RoleId;
		}
		int num = ((levelDataById.PreLevelIds.Count > 0) ? levelDataById.PreLevelIds[0] : 0);
		if (num == 0)
		{
			return id;
		}
		MotorFightLevelData levelDataById2 = GetLevelDataById(num);
		if (levelDataById2.RoleId != 0)
		{
			return levelDataById2.RoleId;
		}
		return id;
	}

	public bool IsRoleHasRedDot()
	{
		foreach (MotorFightRoleData value in RoleMap.Values)
		{
			if (value.HasRedDot)
			{
				return true;
			}
		}
		return false;
	}

	public void UpdateFriendsRankList(IReadOnlyList<MotorFightPlayerRankingInfo> list)
	{
		MotorFightFriendsRankList = new List<MotorFightRankData>();
		foreach (MotorFightPlayerRankingInfo item in list)
		{
			MotorFightRankData motorFightRankData = new MotorFightRankData();
			motorFightRankData.SetDataByServerInfo(item);
			MotorFightFriendsRankList.Add(motorFightRankData);
		}
	}

	public void UpdateMyRank(MotorFightPlayerRankingInfo? rankInfo)
	{
		MyRankData.SetDataByServerInfo(rankInfo);
	}

	private List<MotorFightRankData> GetRobotRankList()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (MotorFightRobotRankList.Count == 0)
		{
			foreach (MotorFightRank motorFightRobotRank in MotorFightConfig.Instance.GetMotorFightRobotRankList())
			{
				MotorFightRankData motorFightRankData = new MotorFightRankData();
				motorFightRankData.SetDataByConfig(motorFightRobotRank);
				MotorFightRobotRankList.Add(motorFightRankData);
			}
		}
		return MotorFightRobotRankList;
	}

	public List<MotorFightRankData> GetRankList()
	{
		List<MotorFightRankData> list = new List<MotorFightRankData>(MotorFightFriendsRankList);
		if (MyRankData.HasData)
		{
			list.Add(MyRankData);
		}
		int count = list.Count;
		foreach (MotorFightRankData robotRank in GetRobotRankList())
		{
			if (count < robotRank.DisplayThreshold)
			{
				list.Add(robotRank);
			}
		}
		list.Sort((MotorFightRankData a, MotorFightRankData b) => b.Score - a.Score);
		return list;
	}
}
