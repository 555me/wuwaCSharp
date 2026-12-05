using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

public class FightPhotoActivityData : ActivityBaseData
{
	private readonly Dictionary<int, FightPhotoLevelGroupData> LevelGroupDataMap = new Dictionary<int, FightPhotoLevelGroupData>();

	private readonly Dictionary<int, FightPhotoLevelData> LevelDataMap = new Dictionary<int, FightPhotoLevelData>();

	private readonly List<FightPhotoLevelGroupData> LevelGroupDataList = new List<FightPhotoLevelGroupData>();

	public bool IsNeedShowTip;

	private readonly Dictionary<int, FightPhotoTaskData> TaskDataMap = new Dictionary<int, FightPhotoTaskData>();

	private readonly Dictionary<int, List<FightPhotoTaskData>> TabToTaskDataListMap = new Dictionary<int, List<FightPhotoTaskData>>();

	private List<PhotoFightRewardTab> FightPhotoTaskTabList = new List<PhotoFightRewardTab>();

	private int CurrentLevelId;

	private bool NeedShowFightPhotoMainView;

	public bool IsNeedShowFightPhotoMainView
	{
		get
		{
			return NeedShowFightPhotoMainView;
		}
		set
		{
			NeedShowFightPhotoMainView = value;
		}
	}

	private void InitLevelGroupData()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhotoFightActivityGroup> configList = ConfigPhotoFightActivityGroupByActivityId.GetConfigList(Id, true);
		if (configList == null)
		{
			return;
		}
		foreach (PhotoFightActivityGroup item in configList)
		{
			PhotoFightActivityGroup current = item;
			FightPhotoLevelGroupData fightPhotoLevelGroupData = new FightPhotoLevelGroupData(current);
			LevelGroupDataMap[current.Id] = fightPhotoLevelGroupData;
			LevelGroupDataList.Add(fightPhotoLevelGroupData);
			Span<int> levelIdList = fightPhotoLevelGroupData.LevelIdList;
			for (int i = 0; i < levelIdList.Length; i++)
			{
				int num = levelIdList[i];
				Nullable config = ConfigPhotoFightActivityById.GetConfig(num, true);
				if (!config.HasValue)
				{
					Log.Instance.Error((ELogModule)291, (ELogAuthor)72, "战斗拍照关卡配置不存在", new ReadOnlySpan<(string, object)>(("levelId", (object)num)));
					continue;
				}
				FightPhotoLevelData fightPhotoLevelData = new FightPhotoLevelData(config.Value);
				fightPhotoLevelData.LevelGroupData = fightPhotoLevelGroupData;
				LevelDataMap[num] = fightPhotoLevelData;
				fightPhotoLevelGroupData.PushFightPhotoLevel(fightPhotoLevelData);
			}
		}
		LevelGroupDataList.Sort((FightPhotoLevelGroupData a, FightPhotoLevelGroupData b) => a.SortId - b.SortId);
	}

	private FightPhotoLevelGroupData? GetLevelGroupData(int levelGroupId)
	{
		if (!LevelGroupDataMap.TryGetValue(levelGroupId, out FightPhotoLevelGroupData value))
		{
			Log.Instance.Error((ELogModule)291, (ELogAuthor)72, "战斗拍照关卡组配置不存在", new ReadOnlySpan<(string, object)>(("levelGroupId", (object)levelGroupId)));
			return null;
		}
		return value;
	}

	public FightPhotoLevelData? GetLevelData(int levelId)
	{
		if (!LevelDataMap.TryGetValue(levelId, out FightPhotoLevelData value))
		{
			Log.Instance.Error((ELogModule)291, (ELogAuthor)72, "战斗拍照关卡配置不存在", new ReadOnlySpan<(string, object)>(("levelId", (object)levelId)));
			return null;
		}
		return value;
	}

	public FightPhotoLevelData? GetLevelDataById(int levelId)
	{
		LevelDataMap.TryGetValue(levelId, out FightPhotoLevelData value);
		return value;
	}

	public FightPhotoLevelData? GetNextLevelData(int currentLevelId)
	{
		if (!LevelDataMap.TryGetValue(currentLevelId, out FightPhotoLevelData currentLevelData))
		{
			return null;
		}
		List<FightPhotoLevelData> levelDataList = currentLevelData.LevelGroupData.LevelDataList;
		int num = levelDataList.FindIndex((FightPhotoLevelData d) => d.LevelId == currentLevelId);
		if (num >= 0 && num + 1 < levelDataList.Count)
		{
			return levelDataList[num + 1];
		}
		int num2 = LevelGroupDataList.FindIndex((FightPhotoLevelGroupData g) => g.Id == currentLevelData.LevelGroupData.Id);
		if (num2 < 0 || num2 + 1 >= LevelGroupDataList.Count)
		{
			return null;
		}
		List<FightPhotoLevelData> levelDataList2 = LevelGroupDataList[num2 + 1].LevelDataList;
		if (levelDataList2.Count <= 0)
		{
			return null;
		}
		return levelDataList2[0];
	}

	public void UpdateLevelGroupData(IReadOnlyList<PhotoFightLevelGroupPb> levelGroupInfoList)
	{
		foreach (PhotoFightLevelGroupPb levelGroupInfo in levelGroupInfoList)
		{
			FightPhotoLevelGroupData levelGroupData = GetLevelGroupData(levelGroupInfo.GroupId);
			if (levelGroupData != null)
			{
				levelGroupData.UnlockTime = MathUtils.Instance.LongToNumber(levelGroupInfo.OpenTime);
				UpdateLevelData((IReadOnlyList<PhotoFightLevelPb>)levelGroupInfo.PhotoFightLevelInfo);
			}
		}
	}

	public void UpdateLevelData(IReadOnlyList<PhotoFightLevelPb> levelInfoList, bool isInit = true)
	{
		foreach (PhotoFightLevelPb levelInfo in levelInfoList)
		{
			FightPhotoLevelData levelData = GetLevelData(levelInfo.LevelId);
			if (levelData != null)
			{
				if (!isInit && levelData.IsDifficulty && !levelData.IsUnLock && levelInfo.IsOpen)
				{
					IsNeedShowTip = true;
				}
				levelData.IsUnLock = levelInfo.IsOpen;
				levelData.IsFinished = levelInfo.ClearTimes > 0;
				levelData.SetRoleIdList(new List<int>((IEnumerable<int>)levelInfo.Roles));
			}
		}
	}

	public int GetSelectLevelGroupDataIndex()
	{
		FightPhotoLevelData currentLevel = GetCurrentLevelData(isNeedLog: false);
		if (currentLevel != null)
		{
			return LevelGroupDataList.FindIndex((FightPhotoLevelGroupData data) => data.Id == currentLevel.LevelGroupData.Id);
		}
		return GetFirstUnFinishedLevelGroupDataIndex();
	}

	public int GetFirstUnFinishedLevelGroupDataIndex()
	{
		int count = LevelGroupDataList.Count;
		int num = -1;
		for (int i = 0; i < count; i++)
		{
			FightPhotoLevelGroupData fightPhotoLevelGroupData = LevelGroupDataList[i];
			if (fightPhotoLevelGroupData.IsUnLock && !fightPhotoLevelGroupData.IsFinished)
			{
				return i;
			}
			if (num == -1 && !fightPhotoLevelGroupData.IsUnLock)
			{
				num = i;
			}
		}
		if (num != -1)
		{
			return num - 1;
		}
		return count - 1;
	}

	public bool IsLevelHasRedDot()
	{
		foreach (FightPhotoLevelData value in LevelDataMap.Values)
		{
			if (value.HasRedDot)
			{
				return true;
			}
		}
		return false;
	}

	public List<FightPhotoLevelGroupData> GetLevelGroupDataList()
	{
		return LevelGroupDataList;
	}

	public int GetTotalLevelNum()
	{
		return LevelGroupDataMap.Count;
	}

	public int GetFinishedLevelNum()
	{
		int num = 0;
		foreach (FightPhotoLevelGroupData value in LevelGroupDataMap.Values)
		{
			if (value.IsFinished)
			{
				num++;
			}
		}
		return num;
	}

	private void InitTaskData()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PhotoFightReward> configList = ConfigPhotoFightRewardByActivityId.GetConfigList(Id, true);
		if (configList == null)
		{
			return;
		}
		foreach (PhotoFightReward item in configList)
		{
			PhotoFightReward current = item;
			FightPhotoTaskData fightPhotoTaskData = new FightPhotoTaskData(current);
			TaskDataMap[current.Id] = fightPhotoTaskData;
			if (!TabToTaskDataListMap.TryGetValue(fightPhotoTaskData.TabType, out List<FightPhotoTaskData> value))
			{
				value = new List<FightPhotoTaskData>();
				TabToTaskDataListMap[fightPhotoTaskData.TabType] = value;
			}
			value.Add(fightPhotoTaskData);
		}
	}

	private FightPhotoTaskData? GetFightPhotoTaskData(int taskId)
	{
		if (!TaskDataMap.TryGetValue(taskId, out FightPhotoTaskData value))
		{
			Log.Instance.Error((ELogModule)291, (ELogAuthor)72, "战斗拍照任务配置不存在", new ReadOnlySpan<(string, object)>(("taskId", (object)taskId)));
			return null;
		}
		return value;
	}

	public void UpdateTaskData(IReadOnlyList<PhotoFightTargetPb> targetInfoList)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhotoFightTargetPb targetInfo in targetInfoList)
		{
			FightPhotoTaskData fightPhotoTaskData = GetFightPhotoTaskData(targetInfo.Id);
			if (fightPhotoTaskData != null)
			{
				fightPhotoTaskData.Status = TaskStateResolver.TaskState[targetInfo.Status];
			}
		}
	}

	public void RequestTaskReward(int tabId)
	{
		List<FightPhotoTaskData> taskDataList = GetTaskDataList(tabId);
		List<int> list = new List<int>();
		foreach (FightPhotoTaskData item in taskDataList)
		{
			if (item.IsUnclaimed)
			{
				list.Add(item.Id);
			}
		}
		FightPhotoController.Instance.RequestTaskReward(list.ToArray());
	}

	public void UpdateTaskRewardStatus(IReadOnlyList<PhotoFightTargetPb> taskInfoList)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		foreach (PhotoFightTargetPb taskInfo in taskInfoList)
		{
			FightPhotoTaskData fightPhotoTaskData = GetFightPhotoTaskData(taskInfo.Id);
			if (fightPhotoTaskData != null)
			{
				fightPhotoTaskData.Status = TaskStateResolver.TaskState[taskInfo.Status];
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool IsTaskHasRedDot()
	{
		foreach (FightPhotoTaskData value in TaskDataMap.Values)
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
		if (!TabToTaskDataListMap.TryGetValue(tabId, out List<FightPhotoTaskData> value))
		{
			value = new List<FightPhotoTaskData>();
		}
		foreach (FightPhotoTaskData item in value)
		{
			if (item.IsUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public List<FightPhotoTaskData> GetTaskDataList(int tabId)
	{
		if (!TabToTaskDataListMap.TryGetValue(tabId, out List<FightPhotoTaskData> value))
		{
			value = new List<FightPhotoTaskData>();
		}
		value.Sort(SortTaskData);
		return value;
	}

	private int SortTaskData(FightPhotoTaskData a, FightPhotoTaskData b)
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
		foreach (FightPhotoTaskData value in TaskDataMap.Values)
		{
			if (value.IsFinished)
			{
				num++;
			}
		}
		return num;
	}

	public List<PhotoFightRewardTab> GetFightPhotoTaskTabList()
	{
		if (FightPhotoTaskTabList.Count == 0)
		{
			IReadOnlyList<PhotoFightRewardTab> configList = ConfigPhotoFightRewardTabByActivityId.GetConfigList(Id, true);
			if (configList != null)
			{
				FightPhotoTaskTabList = new List<PhotoFightRewardTab>(configList);
			}
		}
		return FightPhotoTaskTabList;
	}

	public FightPhotoLevelData? GetCurrentLevelData(bool isNeedLog = true)
	{
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		if (CurrentLevelId != 0)
		{
			return GetLevelData(CurrentLevelId);
		}
		if (FightPhotoController.Instance.CheckInFightPhotoDungeon())
		{
			Nullable config = ConfigPhotoFightActivityByInstId.GetConfig(CreatureModel.Instance.GetInstanceId(), true);
			if (config.HasValue)
			{
				PhotoFightActivity value = config.Value;
				CurrentLevelId = value.Id;
			}
		}
		if (CurrentLevelId == 0)
		{
			if (isNeedLog)
			{
				Log.Instance.Error((ELogModule)291, (ELogAuthor)72, "当前不存在正在进行的战斗拍照关卡", default(ReadOnlySpan<(string, object)>));
			}
			return null;
		}
		return GetLevelData(CurrentLevelId);
	}

	public int GetCurrentLevelId()
	{
		return CurrentLevelId;
	}

	public void SetCurrentLevelId(int id)
	{
		CurrentLevelId = id;
	}

	protected override void OnInit(ActivityData data)
	{
		PhotoFightActivityPb photoFightActivityData = data.PhotoFightActivityData;
		if (photoFightActivityData == null)
		{
			Log.Instance.Error((ELogModule)291, (ELogAuthor)72, "PhotoFightActivityData未初始化 无效activityInfo", default(ReadOnlySpan<(string, object)>));
			return;
		}
		InitLevelGroupData();
		InitTaskData();
		UpdateLevelGroupData((IReadOnlyList<PhotoFightLevelGroupPb>)photoFightActivityData.PhotoFightLevelGroupInfo);
		UpdateTaskData((IReadOnlyList<PhotoFightTargetPb>)photoFightActivityData.Targets);
	}

	public override bool GetExDataRedPointShowState()
	{
		return CheckRedDot();
	}

	public bool CheckRedDot()
	{
		if (!IsUnLock())
		{
			return false;
		}
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		if (!IsTaskHasRedDot())
		{
			return IsLevelHasRedDot();
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		foreach (FightPhotoLevelGroupData levelGroupData in LevelGroupDataList)
		{
			if (!levelGroupData.IsFinished)
			{
				return false;
			}
		}
		foreach (FightPhotoTaskData value in TaskDataMap.Values)
		{
			if (!value.IsFinished)
			{
				return false;
			}
		}
		return true;
	}
}
