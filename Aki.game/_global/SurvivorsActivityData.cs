using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;

public class SurvivorsActivityData : ActivityBaseData
{
	public int ActId;

	public Dictionary<int, ActivityTaskData> RewardTaskMap = new Dictionary<int, ActivityTaskData>();

	public Dictionary<int, List<int>> RewardType2TaskIdList = new Dictionary<int, List<int>>();

	private readonly Dictionary<int, SurvivorsMilestoneData> MilestoneRewardMap = new Dictionary<int, SurvivorsMilestoneData>();

	public int MilestoneRewardMaxCount;

	public int MilestoneItemId;

	public readonly Dictionary<int, SurvivorsChallengeInfo> LevelMap = new Dictionary<int, SurvivorsChallengeInfo>();

	public Dictionary<int, SurvivorsTalentNode> TalentNodeMap = new Dictionary<int, SurvivorsTalentNode>();

	public Dictionary<int, SurvivorsTalentAreaData> TalentAreaMap = new Dictionary<int, SurvivorsTalentAreaData>();

	public SurvivorsTalentNode? CurrentSelectNode;

	public Dictionary<int, bool> RoleMap = new Dictionary<int, bool>();

	public Dictionary<int, bool> WeaponMap = new Dictionary<int, bool>();

	public Dictionary<int, bool> ItemMap = new Dictionary<int, bool>();

	public bool NotTipsEnterInst
	{
		get
		{
			return ActivityModel.Instance.GetActivityCacheData(Id, 0, 6, 0, 0) == 1;
		}
		set
		{
			int saveValue = (value ? 1 : 0);
			SaveCacheState(ESurvivorsActivitySaveFlags.NotTipsEnterInst, 0, 0, saveValue);
		}
	}

	public List<SurvivorsTalentAreaData> AreaDataList
	{
		get
		{
			List<SurvivorsTalentAreaData> list = new List<SurvivorsTalentAreaData>();
			foreach (KeyValuePair<int, SurvivorsTalentAreaData> item in TalentAreaMap)
			{
				int key = item.Key;
				SurvivorsTalentAreaData value = item.Value;
				if (key != 0)
				{
					list.Add(value);
				}
			}
			return list;
		}
	}

	protected override void OnInit(ActivityData data)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsActivityConfigByActivityId = SurvivorsRogueConfig.Instance.GetSurvivorsActivityConfigByActivityId(Id);
		if (survivorsActivityConfigByActivityId.HasValue)
		{
			SurvivorsActivityConfig value = survivorsActivityConfigByActivityId.Value;
			ActId = value.Id;
			InitRewardTaskData();
			InitMilestoneReward();
			InitRole();
			InitWeapon();
			InitItem();
			InitTalentTree();
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		if (CheckIfInShowTime())
		{
			SurvivorsRogueModel.Instance.SetCurrentActivityId(Id);
		}
		SurvivorsActivityData survivorsActivityData = data.SurvivorsActivityData;
		if (survivorsActivityData == null)
		{
			return;
		}
		foreach (SurvivorsChallengeInfo survivorsChallengeInfo in survivorsActivityData.SurvivorsChallengeInfos)
		{
			LevelMap[survivorsChallengeInfo.LevelId] = survivorsChallengeInfo;
		}
		if (survivorsActivityData.NormalTaskData != null)
		{
			foreach (ActivityTask activityTask in survivorsActivityData.NormalTaskData.ActivityTasks)
			{
				RefreshRewardTaskData(activityTask);
			}
		}
		foreach (int scoreTaskData in survivorsActivityData.ScoreTaskDatas)
		{
			RefreshGotMilestoneReward(scoreTaskData);
		}
		foreach (int unlockRoleHandBook in survivorsActivityData.UnlockRoleHandBooks)
		{
			RoleMap[unlockRoleHandBook] = true;
		}
		foreach (int unlockWeaponHandBook in survivorsActivityData.UnlockWeaponHandBooks)
		{
			WeaponMap[unlockWeaponHandBook] = true;
		}
		foreach (int unlockItemHandBook in survivorsActivityData.UnlockItemHandBooks)
		{
			ItemMap[unlockItemHandBook] = true;
		}
		foreach (KeyValuePair<int, int> item in survivorsActivityData.TalentSkillDict)
		{
			RefreshTalentTreeNode(item.Key, item.Value);
		}
	}

	public override bool GetExDataRedPointShowState()
	{
		return GetActivityRedDotState();
	}

	public bool GetActivityRedDotState()
	{
		if (!GetActivityUnlockRedDotState() && !GetRewardRedDotState())
		{
			return GetLevelUnlockRedDotState();
		}
		return true;
	}

	public bool GetActivityUnlockRedDotState()
	{
		foreach (SurvivorsChallengeInfo value in LevelMap.Values)
		{
			ModeInfo normalModeInfos = value.NormalModeInfos;
			if (normalModeInfos != null && normalModeInfos.IsFinish)
			{
				return false;
			}
		}
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 0, 0, 0) == 0;
	}

	public bool SaveCacheState(ESurvivorsActivitySaveFlags saveFlag, int key1, int key2 = 0, int saveValue = 1)
	{
		if (ActivityModel.Instance.GetActivityCacheData(Id, 0, (int)saveFlag, key1, key2) == saveValue)
		{
			return true;
		}
		ActivityModel.Instance.SaveActivityData(Id, (int)saveFlag, key1, key2, saveValue);
		return false;
	}

	public void RefreshActivityRedDot()
	{
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void OnQuestStateChange(int questId, QuestState state)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Invalid comparison between Unknown and I4
		Activity value = LocalConfig.Value;
		int[] preShowGuideQuestArray = value.GetPreShowGuideQuestArray();
		bool flag = false;
		for (int i = 0; i < preShowGuideQuestArray.Length; i++)
		{
			if (preShowGuideQuestArray[i] == questId)
			{
				flag = true;
				break;
			}
		}
		if (flag && (int)state >= 3)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	private void InitRewardTaskData()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		foreach (SurvivorsTask item in SurvivorsRogueConfig.Instance.GetSurvivorsTaskByActId(ActId))
		{
			SurvivorsTask current = item;
			CreateRewardTaskData(current.Id);
		}
	}

	public void RefreshRewardTaskData(ActivityTask task)
	{
		ActivityTaskData activityTaskData = null;
		RewardTaskMap.TryGetValue(task.Id, out ActivityTaskData value);
		activityTaskData = ((value != null) ? value : CreateRewardTaskData(task.Id));
		activityTaskData.Refresh(task);
	}

	private ActivityTaskData CreateRewardTaskData(int taskId)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		ActivityTaskData activityTaskData = new ActivityTaskData();
		Nullable survivorsTask = SurvivorsRogueConfig.Instance.GetSurvivorsTask(taskId);
		int typeId;
		if (!survivorsTask.HasValue)
		{
			typeId = 0;
		}
		else
		{
			SurvivorsTask valueOrDefault = survivorsTask.GetValueOrDefault();
			typeId = valueOrDefault.PageType;
		}
		int key = (activityTaskData.TypeId = typeId);
		activityTaskData.Id = taskId;
		RewardTaskMap[taskId] = activityTaskData;
		if (!RewardType2TaskIdList.TryGetValue(key, out List<int> value))
		{
			value = new List<int>();
			RewardType2TaskIdList[key] = value;
		}
		value.Add(taskId);
		return activityTaskData;
	}

	public void SetRewardTaskDataDone(int taskId)
	{
		RewardTaskMap[taskId].Status = EActivityTaskState.FinishedAndClaimed;
	}

	public int GetFinishedRewardTaskCount()
	{
		int num = 0;
		foreach (ActivityTaskData value in RewardTaskMap.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndClaimed)
			{
				num++;
			}
		}
		return num;
	}

	public List<ActivityTaskData> GetRewardTaskDataListByTypeId(int typeId)
	{
		List<ActivityTaskData> list = new List<ActivityTaskData>();
		if (!RewardType2TaskIdList.TryGetValue(typeId, out List<int> value))
		{
			return list;
		}
		foreach (int item2 in value)
		{
			ActivityTaskData item = RewardTaskMap[item2];
			list.Add(item);
		}
		list.Sort(SortTaskData);
		return list;
	}

	public bool GetTypeRedDotState(int typeId)
	{
		if (!RewardType2TaskIdList.TryGetValue(typeId, out List<int> value))
		{
			return false;
		}
		foreach (int item in value)
		{
			if (RewardTaskMap[item].Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetRewardRedDotState()
	{
		if (GetAllAvailableGetMilestoneRewardIds().Count > 0)
		{
			return true;
		}
		foreach (ActivityTaskData value in RewardTaskMap.Values)
		{
			if (value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	private static int SortTaskData(ActivityTaskData a, ActivityTaskData b)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (a.Status == b.Status)
		{
			Nullable survivorsTask = SurvivorsRogueConfig.Instance.GetSurvivorsTask(a.Id);
			Nullable survivorsTask2 = SurvivorsRogueConfig.Instance.GetSurvivorsTask(b.Id);
			SurvivorsTask value = survivorsTask.Value;
			int sortId = value.SortId;
			value = survivorsTask2.Value;
			if (sortId == value.SortId)
			{
				return a.Id - b.Id;
			}
			value = survivorsTask.Value;
			int sortId2 = value.SortId;
			value = survivorsTask2.Value;
			return sortId2 - value.SortId;
		}
		return a.Status - b.Status;
	}

	public List<int> GetAvailableGetTaskRewardIdsByType(int typeId)
	{
		List<int> list = new List<int>();
		if (!RewardType2TaskIdList.TryGetValue(typeId, out List<int> value))
		{
			return list;
		}
		foreach (int item in value)
		{
			if (RewardTaskMap[item].Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private void InitMilestoneReward()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsActivityConfigByActivityId = SurvivorsRogueConfig.Instance.GetSurvivorsActivityConfigByActivityId(Id);
		SurvivorsActivityConfig value = survivorsActivityConfigByActivityId.Value;
		MilestoneItemId = value.ScoreItemId;
		MilestoneRewardMap.Clear();
		int num = -1;
		foreach (SurvivorsScoreReward item in SurvivorsRogueConfig.Instance.GetAllSurvivorsScoreRewardByActId(ActId))
		{
			SurvivorsScoreReward current = item;
			SurvivorsMilestoneData value2 = new SurvivorsMilestoneData(current.Id, current.Index, current.Score, current.DropId);
			MilestoneRewardMap[current.Id] = value2;
			if (current.Score > num)
			{
				num = current.Score;
			}
		}
		MilestoneRewardMaxCount = num;
	}

	public void RefreshGotMilestoneReward(int milestoneRewardId)
	{
		if (MilestoneRewardMap.TryGetValue(milestoneRewardId, out SurvivorsMilestoneData value))
		{
			value.IsGot = true;
		}
	}

	public int GetMilestoneItemCount()
	{
		return InventoryModel.Instance.GetItemCountByConfigId(MilestoneItemId);
	}

	public List<SurvivorsMilestoneData> GetAllMilestoneReward()
	{
		List<SurvivorsMilestoneData> list = new List<SurvivorsMilestoneData>(MilestoneRewardMap.Values);
		list.Sort((SurvivorsMilestoneData a, SurvivorsMilestoneData b) => a.SortId - b.SortId);
		return list;
	}

	public List<int> GetAllAvailableGetMilestoneRewardIds()
	{
		List<int> list = new List<int>();
		int milestoneItemCount = GetMilestoneItemCount();
		foreach (KeyValuePair<int, SurvivorsMilestoneData> item in MilestoneRewardMap)
		{
			int key = item.Key;
			if (item.Value.IsReceivable(milestoneItemCount))
			{
				list.Add(key);
			}
		}
		return list;
	}

	public List<int> GetAllLevelId()
	{
		List<int> list = new List<int>(LevelMap.Keys);
		list.Sort((int a, int b) => a - b);
		return list;
	}

	public ISurvivorsLevelInfo? GetCurrentLevelInfoByLevelId(int levelId)
	{
		if (!LevelMap.TryGetValue(levelId, out SurvivorsChallengeInfo value))
		{
			return null;
		}
		bool flag = IsEndlessMode(levelId);
		if (flag && value.InfiniteModeInfos == null)
		{
			return null;
		}
		return new SurvivorsLevelInfo
		{
			LevelId = value.LevelId,
			OpenTime = value.OpenTime,
			IsEndlessMode = flag,
			Info = (flag ? value.InfiniteModeInfos : value.NormalModeInfos)
		};
	}

	public bool IsEndlessMode(int levelId)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 3, levelId, 0) == 1;
	}

	public bool GetLevelUnlockRedDotState()
	{
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		foreach (SurvivorsChallengeInfo value in LevelMap.Values)
		{
			if (GetLevelNewUnlock(value))
			{
				return true;
			}
		}
		return false;
	}

	private bool GetLevelNewUnlock(SurvivorsChallengeInfo levelInfo)
	{
		ModeInfo normalModeInfos = levelInfo.NormalModeInfos;
		if (normalModeInfos != null && GetLevelUnlockState(levelInfo.LevelId, isInfinite: false) && !normalModeInfos.IsFinish && ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, levelInfo.LevelId, 0) == 0)
		{
			return true;
		}
		ModeInfo infiniteModeInfos = levelInfo.InfiniteModeInfos;
		if (infiniteModeInfos != null && GetLevelUnlockState(levelInfo.LevelId, isInfinite: true) && infiniteModeInfos.KillMonsterCount == 0 && ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, levelInfo.LevelId, 1) == 0)
		{
			return true;
		}
		return false;
	}

	public bool TryRemoveLevelNewUnlock(int levelId, bool isEndless)
	{
		if (!LevelMap.TryGetValue(levelId, out SurvivorsChallengeInfo _))
		{
			return false;
		}
		if (isEndless)
		{
			if (GetLevelUnlockState(levelId, isInfinite: true))
			{
				return !SaveCacheState(ESurvivorsActivitySaveFlags.NewLevel, levelId, 1);
			}
		}
		else if (GetLevelUnlockState(levelId, isInfinite: false))
		{
			return !SaveCacheState(ESurvivorsActivitySaveFlags.NewLevel, levelId);
		}
		return false;
	}

	public bool TryRemoveLevelNewFinished(int levelId)
	{
		if (!LevelMap.TryGetValue(levelId, out SurvivorsChallengeInfo value))
		{
			return false;
		}
		ModeInfo normalModeInfos = value.NormalModeInfos;
		if (normalModeInfos != null && normalModeInfos.IsFinish)
		{
			return !SaveCacheState(ESurvivorsActivitySaveFlags.LevelFinishedCheck, levelId);
		}
		return false;
	}

	public bool IsEndlessFirstOpenCheck()
	{
		bool flag = false;
		foreach (SurvivorsChallengeInfo value in LevelMap.Values)
		{
			if (GetLevelUnlockState(value.LevelId, isInfinite: true))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			return false;
		}
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 4, 0, 0) == 0;
	}

	public string? GetLevelUnlockRemainTime(int levelId)
	{
		if (!LevelMap.TryGetValue(levelId, out SurvivorsChallengeInfo value))
		{
			return null;
		}
		long openTime = value.OpenTime;
		if ((double)openTime <= TimeUtil.Instance.GetServerTime())
		{
			return null;
		}
		return TimeUtil.Instance.GetRemainTimeDataFormat3((double)openTime - TimeUtil.Instance.GetServerTime()).CountDownText;
	}

	public bool GetLevelTimeUnlockState(int levelId)
	{
		if (!LevelMap.TryGetValue(levelId, out SurvivorsChallengeInfo value))
		{
			return false;
		}
		return (double)value.OpenTime <= TimeUtil.Instance.GetServerTime();
	}

	public bool GetLevelUnlockState(int levelId, bool isInfinite)
	{
		if (!LevelMap.TryGetValue(levelId, out SurvivorsChallengeInfo value))
		{
			return false;
		}
		bool flag = false;
		if (!((!isInfinite || value.InfiniteModeInfos == null) ? value.NormalModeInfos.IsUnlock : value.InfiniteModeInfos.IsUnlock))
		{
			return false;
		}
		return (double)value.OpenTime <= TimeUtil.Instance.GetServerTime();
	}

	public int GetFocusLevelId()
	{
		List<int> allLevelId = GetAllLevelId();
		int result = allLevelId[0];
		foreach (int item in allLevelId)
		{
			SurvivorsChallengeInfo val = LevelMap[item];
			if (GetLevelNewUnlock(val))
			{
				result = item;
				break;
			}
			ISurvivorsLevelInfo currentLevelInfoByLevelId = GetCurrentLevelInfoByLevelId(item);
			if (GetLevelUnlockState(val.LevelId, currentLevelInfoByLevelId.IsEndlessMode))
			{
				result = item;
				if (currentLevelInfoByLevelId.Info.WaveId == 0)
				{
					result = item;
					break;
				}
			}
		}
		return result;
	}

	public ESurvivorsLevelDiff GetCurrentUnlockDiffId()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		SurvivorsActivityConfig value = SurvivorsRogueConfig.Instance.GetSurvivorsActivityConfigByActivityId(Id).Value;
		int[] areaBoundLevelIdArray = value.GetAreaBoundLevelIdArray();
		ESurvivorsLevelDiff eSurvivorsLevelDiff = ESurvivorsLevelDiff.Easy;
		for (int i = 1; i < areaBoundLevelIdArray.Length; i++)
		{
			int key = areaBoundLevelIdArray[i];
			SurvivorsChallengeInfo val = LevelMap[key];
			if (!GetLevelUnlockState(val.LevelId, isInfinite: false) || GetLevelNewUnlock(val))
			{
				break;
			}
			eSurvivorsLevelDiff++;
		}
		return eSurvivorsLevelDiff;
	}

	public bool GetTalentTreeRed()
	{
		bool result = false;
		foreach (int key in TalentNodeMap.Keys)
		{
			if (TalentNodeMap.TryGetValue(key, out SurvivorsTalentNode value))
			{
				bool flag = IsEnoughUpgradeNode(value);
				if ((value.Status == ESurvivorsTalentNodeStatus.CanUpgrade) & flag)
				{
					result = true;
					break;
				}
			}
		}
		return result;
	}

	public SurvivorsTalentNode? GetTalentNodeById(int nodeId)
	{
		TalentNodeMap.TryGetValue(nodeId, out SurvivorsTalentNode value);
		return value;
	}

	public SurvivorsTalentNode? GetFirstTalentNode()
	{
		SurvivorsTalentNode result = null;
		foreach (SurvivorsTalentNode value in TalentNodeMap.Values)
		{
			if (value.AreaId == 0)
			{
				result = value;
				break;
			}
		}
		return result;
	}

	public void RefreshTalentTreeNode(int nodeId, int status)
	{
		SurvivorsTalentNode talentNodeById = GetTalentNodeById(nodeId);
		if (talentNodeById != null)
		{
			talentNodeById.Status = (ESurvivorsTalentNodeStatus)status;
		}
	}

	public bool IsPreNodeUpgraded(SurvivorsTalentNode node)
	{
		bool flag = false;
		if (node.PreNodeIds == null || node.PreNodeIds.Length == 0)
		{
			flag = true;
		}
		if (!flag && node.PreNodeIds != null)
		{
			for (int i = 0; i < node.PreNodeIds.Length; i++)
			{
				int num = node.PreNodeIds[i];
				if (num == 0)
				{
					flag = true;
					break;
				}
				SurvivorsTalentNode talentNodeById = GetTalentNodeById(num);
				if (talentNodeById != null && talentNodeById.Status == ESurvivorsTalentNodeStatus.Upgraded)
				{
					flag = true;
					break;
				}
			}
		}
		return flag;
	}

	public bool IsEnoughUpgradeNode(SurvivorsTalentNode node)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Nullable talentTreeEffect = SurvivorsRogueConfig.Instance.GetTalentTreeEffect(node.EffectId);
		if (!talentTreeEffect.HasValue)
		{
			return false;
		}
		SurvivorsTalentEffect value = talentTreeEffect.Value;
		if (value.ConsumeLength <= 0)
		{
			return true;
		}
		bool result = true;
		int num = 0;
		while (true)
		{
			int num2 = num;
			value = talentTreeEffect.Value;
			if (num2 >= value.ConsumeLength)
			{
				break;
			}
			value = talentTreeEffect.Value;
			DicIntInt value2 = value.Consume(num).Value;
			int key = value2.Key;
			value = talentTreeEffect.Value;
			value2 = value.Consume(num).Value;
			int value3 = value2.Value;
			if (InventoryModel.Instance.GetItemCountByConfigId(key) < value3)
			{
				result = false;
				break;
			}
			num++;
		}
		return result;
	}

	public void CheckCurrentTalentTreeNode()
	{
		SurvivorsTalentNode survivorsTalentNode = null;
		SurvivorsTalentNode survivorsTalentNode2 = null;
		List<SurvivorsTalentNode> list = new List<SurvivorsTalentNode>();
		List<SurvivorsTalentNode> list2 = new List<SurvivorsTalentNode>(TalentNodeMap.Values);
		list2.Sort((SurvivorsTalentNode a, SurvivorsTalentNode b) => a.IndexSortId - b.IndexSortId);
		foreach (SurvivorsTalentNode item in list2)
		{
			bool flag = item.Status == ESurvivorsTalentNodeStatus.Lock;
			bool flag2 = item.Status == ESurvivorsTalentNodeStatus.CanUpgrade;
			bool flag3 = IsEnoughUpgradeNode(item);
			if (flag2)
			{
				if (flag3)
				{
					survivorsTalentNode = item;
					break;
				}
				list.Add(item);
			}
			else if (flag && survivorsTalentNode2 == null)
			{
				survivorsTalentNode2 = item;
			}
		}
		CurrentSelectNode = survivorsTalentNode2 ?? GetFirstTalentNode();
		if (survivorsTalentNode != null)
		{
			CurrentSelectNode = survivorsTalentNode;
		}
		else if (list.Count > 0)
		{
			CurrentSelectNode = list[0];
		}
	}

	private void InitTalentTree()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		TalentNodeMap.Clear();
		TalentAreaMap.Clear();
		foreach (SurvivorsTalentTree item in SurvivorsRogueConfig.Instance.GetAllTalentTreeNodeByActId(ActId))
		{
			SurvivorsTalentTree current = item;
			if (!TalentAreaMap.TryGetValue(current.Area, out SurvivorsTalentAreaData value))
			{
				value = new SurvivorsTalentAreaData();
				value.AreaId = current.Area;
				value.NodeIds = new List<int>();
				TalentAreaMap[current.Area] = value;
			}
			value.NodeIds.Add(current.Id);
			if (!TalentNodeMap.TryGetValue(current.Id, out SurvivorsTalentNode value2))
			{
				value2 = new SurvivorsTalentNode(current.Id, current.Area, current.GetPreNodeArray(), current.Effect, current.IndexId, current.IndexSortId);
				value2.Status = ESurvivorsTalentNodeStatus.Lock;
				TalentNodeMap[current.Id] = value2;
			}
		}
	}

	private void InitRole()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		RoleMap.Clear();
		foreach (SurvivorsRole item in SurvivorsRogueConfig.Instance.GetAllSurvivorsRoleByActId(ActId))
		{
			SurvivorsRole current = item;
			RoleMap[current.Id] = false;
		}
	}

	private void InitWeapon()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		WeaponMap.Clear();
		foreach (SurvivorsWeapon item in SurvivorsRogueConfig.Instance.GetAllSurvivorsWeaponByActId(ActId))
		{
			SurvivorsWeapon current = item;
			WeaponMap[current.Id] = false;
		}
	}

	private void InitItem()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		ItemMap.Clear();
		foreach (SurvivorsItem item in SurvivorsRogueConfig.Instance.GetAllSurvivorsItemByActId(ActId))
		{
			SurvivorsItem current = item;
			ItemMap[current.Id] = false;
		}
	}

	public List<int> GetShowRoleList()
	{
		List<int> list = new List<int>();
		foreach (int key in RoleMap.Keys)
		{
			if (IsRoleIdCanShow(key))
			{
				list.Add(key);
			}
		}
		list.Sort((int a, int b) =>
		{
			//IL_003f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0044: Unknown result type (might be due to invalid IL or missing references)
			//IL_004f: Unknown result type (might be due to invalid IL or missing references)
			//IL_0054: Unknown result type (might be due to invalid IL or missing references)
			//IL_0065: Unknown result type (might be due to invalid IL or missing references)
			//IL_006a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0075: Unknown result type (might be due to invalid IL or missing references)
			//IL_007a: Unknown result type (might be due to invalid IL or missing references)
			Nullable survivorsRole = SurvivorsRogueConfig.Instance.GetSurvivorsRole(a);
			Nullable survivorsRole2 = SurvivorsRogueConfig.Instance.GetSurvivorsRole(b);
			bool flag = RoleMap[a];
			bool flag2 = RoleMap[b];
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			SurvivorsRole value = survivorsRole.Value;
			int sortId = value.SortId;
			value = survivorsRole2.Value;
			if (sortId == value.SortId)
			{
				return a - b;
			}
			value = survivorsRole.Value;
			int sortId2 = value.SortId;
			value = survivorsRole2.Value;
			return sortId2 - value.SortId;
		});
		return list;
	}

	public bool IsRoleIdCanShow(int survivorsRoleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a5: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsRole = SurvivorsRogueConfig.Instance.GetSurvivorsRole(survivorsRoleId);
		if (!survivorsRole.HasValue)
		{
			return false;
		}
		SurvivorsRole value = survivorsRole.Value;
		int trialRoleId = value.TrialRoleId;
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(trialRoleId);
		if (roleDataById == null)
		{
			return false;
		}
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		int roleId = roleDataById.GetRoleId();
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		RoleInfo value2 = roleConfig.Value;
		int num;
		if (value2.ParentId == 0)
		{
			num = roleId;
		}
		else
		{
			value2 = roleConfig.Value;
			num = value2.ParentId;
		}
		int roleId2 = num;
		if (RoleModel.Instance.IsMainRole(roleId2))
		{
			TrialRoleInfo value3 = RoleConfig.Instance.GetTrialRoleConfig(trialRoleId).Value;
			if (value3.Gender != (int)playerGender)
			{
				return false;
			}
		}
		return true;
	}

	public List<int> GetAllNeedPopupWeaponId()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, bool> item in WeaponMap)
		{
			int key = item.Key;
			if (item.Value && !SaveCacheState(ESurvivorsActivitySaveFlags.WeaponNewUnlockCheck, key))
			{
				list.Add(key);
			}
		}
		return list;
	}

	public int GetAllItemUnlockCount()
	{
		int num = 0;
		foreach (int showRole in GetShowRoleList())
		{
			if (RoleMap[showRole])
			{
				num++;
			}
		}
		foreach (bool value in WeaponMap.Values)
		{
			if (value)
			{
				num++;
			}
		}
		foreach (bool value2 in ItemMap.Values)
		{
			if (value2)
			{
				num++;
			}
		}
		return num;
	}

	public int GetAllItemCount()
	{
		return 0 + GetShowRoleList().Count + WeaponMap.Count + ItemMap.Count;
	}
}
