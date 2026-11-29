using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlOutGameData
{
	private int ActivityId;

	private readonly List<int> UnlockRoleIdList = new List<int>();

	private readonly List<int> UnlockItemIdList = new List<int>();

	private readonly Dictionary<int, DangoBrawlLevelData> LevelDataMap = new Dictionary<int, DangoBrawlLevelData>();

	private bool IsEnterSave;

	private DangoBrawlSaveData? SaveData;

	private readonly List<int> UnlockNotifyRoleList = new List<int>();

	private readonly Dictionary<int, DangoBrawlTaskData> TaskDataMap = new Dictionary<int, DangoBrawlTaskData>();

	private int MilestoneItemId;

	private readonly HashSet<int> ScoreRewardReceivedIdSet = new HashSet<int>();

	private int ShopCoinCost;

	public void PhraseEx(int activityId, DangoBrawlActivityInfo activityInfo)
	{
		ActivityId = activityId;
		UpdateTaskDataList((IReadOnlyList<ConditionTask>)activityInfo.ConditionTasks);
		UpdateRoleDataList((IReadOnlyList<int>)activityInfo.UnlockedRoleIds);
		UpdateItemDataList((IReadOnlyList<int>)activityInfo.UnlockedItemIds);
		UpdateLevelDataList((IReadOnlyList<DangoBrawlChallengeInfo>)activityInfo.ChallengeInfos);
		UpdateShopCoinCost(activityInfo.LimitCoinCost);
		UpdateSaveData(activityInfo.SaveMatchBrief);
		InitScoreRewardReceivedData((IList<int>)activityInfo.RewardScoreIds);
	}

	public int GetRecommendQuestId()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfigById = DangoBrawlConfig.Instance.GetActivityConfigById(ActivityId);
		if (!activityConfigById.HasValue)
		{
			return 0;
		}
		DangoBrawlActivity valueOrDefault = activityConfigById.GetValueOrDefault();
		return valueOrDefault.RecommendQuestId;
	}

	public int GetRecommendQuestNodeId()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfigById = DangoBrawlConfig.Instance.GetActivityConfigById(ActivityId);
		if (!activityConfigById.HasValue)
		{
			return 0;
		}
		DangoBrawlActivity valueOrDefault = activityConfigById.GetValueOrDefault();
		return valueOrDefault.RecommendQuestNodeId;
	}

	public string GetRecommendQuestTipsTextId()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfigById = DangoBrawlConfig.Instance.GetActivityConfigById(ActivityId);
		object obj;
		if (!activityConfigById.HasValue)
		{
			obj = null;
		}
		else
		{
			DangoBrawlActivity valueOrDefault = activityConfigById.GetValueOrDefault();
			obj = valueOrDefault.RecommendQuestLabel;
		}
		if (obj == null)
		{
			obj = "";
		}
		return (string)obj;
	}

	public bool IsRecommendQuestFinished()
	{
		int recommendQuestId = GetRecommendQuestId();
		if (recommendQuestId == 0 || QuestNewModel.Instance.CheckQuestFinished(recommendQuestId))
		{
			return true;
		}
		return (QuestNewModel.Instance.GetQuest(recommendQuestId)?.GetNode(GetRecommendQuestNodeId()))?.IsSuccess ?? false;
	}

	public void UpdateTaskDataList(IReadOnlyList<ConditionTask> taskList)
	{
		foreach (ConditionTask task in taskList)
		{
			UpdateTaskData(task);
		}
	}

	public void UpdateTaskData(ConditionTask taskInfo)
	{
		if (!TaskDataMap.TryGetValue(taskInfo.Id, out DangoBrawlTaskData value))
		{
			value = new DangoBrawlTaskData(taskInfo.Id);
			TaskDataMap[taskInfo.Id] = value;
		}
		value.UpdateData(taskInfo);
	}

	public DangoBrawlTaskData? GetTaskData(int id)
	{
		return TaskDataMap.GetValueOrDefault(id);
	}

	public List<DangoBrawlTaskData> GetTaskDataList(int? tabId = null)
	{
		return NoLinq.WhereSortToList<DangoBrawlTaskData>((IEnumerable<DangoBrawlTaskData>)TaskDataMap.Values, (Func<DangoBrawlTaskData, bool>)((DangoBrawlTaskData task) => !tabId.HasValue || task.TabId == tabId.Value), (Comparison<DangoBrawlTaskData>)((DangoBrawlTaskData left, DangoBrawlTaskData right) =>
		{
			int num = left.Status.CompareTo(right.Status);
			return (num == 0) ? left.Id.CompareTo(right.Id) : num;
		}));
	}

	public int GetTaskTotalNum(int? tabId = null)
	{
		if (!tabId.HasValue)
		{
			return TaskDataMap.Count;
		}
		return NoLinq.Count<DangoBrawlTaskData>((IEnumerable<DangoBrawlTaskData>)TaskDataMap.Values, (Func<DangoBrawlTaskData, bool>)((DangoBrawlTaskData task) => task.TabId == tabId.Value));
	}

	public (int, int) GetTaskProgress(int? tabId = null)
	{
		return NoLinq.CountWhere<DangoBrawlTaskData>((IEnumerable<DangoBrawlTaskData>)TaskDataMap.Values, (Func<DangoBrawlTaskData, bool>)((DangoBrawlTaskData task) => !tabId.HasValue || task.TabId == tabId.Value), (Func<DangoBrawlTaskData, bool>)((DangoBrawlTaskData task) => task.Status == EActivityTaskState.FinishedAndClaimed));
	}

	public bool IsTaskHasRedDot(int? tabId = null)
	{
		foreach (DangoBrawlTaskData value in TaskDataMap.Values)
		{
			if ((!tabId.HasValue || value.TabId == tabId.Value) && value.Status == EActivityTaskState.FinishedAndUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public void SetTaskRewardReceived(List<int> idList)
	{
		foreach (int id in idList)
		{
			if (TaskDataMap.TryGetValue(id, out DangoBrawlTaskData value))
			{
				value.UpdateState(EActivityTaskState.FinishedAndClaimed);
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
	}

	public int GetCurrentMilestone()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		if (MilestoneItemId == 0)
		{
			Nullable activityConfigById = DangoBrawlConfig.Instance.GetActivityConfigById(ActivityId);
			int milestoneItemId;
			if (!activityConfigById.HasValue)
			{
				milestoneItemId = 0;
			}
			else
			{
				DangoBrawlActivity valueOrDefault = activityConfigById.GetValueOrDefault();
				milestoneItemId = valueOrDefault.ScoreItemId;
			}
			MilestoneItemId = milestoneItemId;
		}
		return InventoryModel.Instance.GetItemCountByConfigId(MilestoneItemId);
	}

	private void InitScoreRewardReceivedData(IList<int> scoreTaskList)
	{
		ScoreRewardReceivedIdSet.Clear();
		if (scoreTaskList == null)
		{
			return;
		}
		foreach (int scoreTask in scoreTaskList)
		{
			ScoreRewardReceivedIdSet.Add(scoreTask);
		}
	}

	public void SetScoreRewardReceived(List<int> idList)
	{
		foreach (int id in idList)
		{
			ScoreRewardReceivedIdSet.Add(id);
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityId);
	}

	public bool IsScoreRewardCanReceived(int id)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable scoreRewardConfigById = DangoBrawlConfig.Instance.GetScoreRewardConfigById(id);
		if (!scoreRewardConfigById.HasValue)
		{
			return false;
		}
		int currentMilestone = GetCurrentMilestone();
		DangoBrawlScoreReward value = scoreRewardConfigById.Value;
		if (currentMilestone >= value.Score)
		{
			return !IsScoreRewardReceived(id);
		}
		return false;
	}

	public bool IsScoreRewardReceived(int id)
	{
		return ScoreRewardReceivedIdSet.Contains(id);
	}

	public int GetLastNotTakenScoreRewardIndex()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<DangoBrawlScoreReward> allDangoBrawlScoreAwardConfig = DangoBrawlConfig.Instance.GetAllDangoBrawlScoreAwardConfig();
		for (int num = allDangoBrawlScoreAwardConfig.Count - 1; num >= 0; num--)
		{
			DangoBrawlScoreReward val = allDangoBrawlScoreAwardConfig[num];
			if (IsScoreRewardCanReceived(val.Id))
			{
				return num + 1;
			}
		}
		return 0;
	}

	public List<int> GetCanClaimedScoreRewardList()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (DangoBrawlScoreReward item in DangoBrawlConfig.Instance.GetAllDangoBrawlScoreAwardConfig())
		{
			DangoBrawlScoreReward current = item;
			if (IsScoreRewardCanReceived(current.Id))
			{
				list.Add(current.Id);
			}
		}
		return list;
	}

	public bool IsScoreRewardHasRedDot()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (DangoBrawlScoreReward item in DangoBrawlConfig.Instance.GetAllDangoBrawlScoreAwardConfig())
		{
			DangoBrawlScoreReward current = item;
			if (IsScoreRewardCanReceived(current.Id))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsAllLimitRewardClaimed()
	{
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		if (TaskDataMap.Count == 0)
		{
			return false;
		}
		foreach (DangoBrawlTaskData value in TaskDataMap.Values)
		{
			if (value.Status != EActivityTaskState.FinishedAndClaimed)
			{
				return false;
			}
		}
		foreach (DangoBrawlScoreReward item in DangoBrawlConfig.Instance.GetAllDangoBrawlScoreAwardConfig())
		{
			DangoBrawlScoreReward current = item;
			if (!IsScoreRewardReceived(current.Id))
			{
				return false;
			}
		}
		return true;
	}

	public List<int> UpdateRoleDataList(IReadOnlyList<int> unlockRoleIdList, bool isNotify = false)
	{
		List<int> list = new List<int>();
		foreach (int unlockRoleId in unlockRoleIdList)
		{
			if (!UnlockRoleIdList.Contains(unlockRoleId))
			{
				if (isNotify)
				{
					UnlockNotifyRoleList.Add(unlockRoleId);
				}
				UnlockRoleIdList.Add(unlockRoleId);
				list.Add(unlockRoleId);
			}
		}
		return list;
	}

	public int GetOppositePlayerRoleId(int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfigById = DangoBrawlConfig.Instance.GetRoleConfigById(roleId);
		if (!roleConfigById.HasValue)
		{
			return 0;
		}
		DangoBrawlRole value = roleConfigById.Value;
		EPlayerGender gender = (EPlayerGender)value.Gender;
		if (gender != EPlayerGender.Male && gender != EPlayerGender.Female)
		{
			return 0;
		}
		EPlayerGender ePlayerGender = ((gender != EPlayerGender.Male) ? EPlayerGender.Male : EPlayerGender.Female);
		foreach (DangoBrawlRole roleConfig in DangoBrawlConfig.Instance.GetRoleConfigList(ActivityId))
		{
			DangoBrawlRole current = roleConfig;
			if (current.Id != roleId)
			{
				int occupationId = current.OccupationId;
				value = roleConfigById.Value;
				if (occupationId == value.OccupationId && current.Gender == (int)ePlayerGender)
				{
					return current.Id;
				}
			}
		}
		return 0;
	}

	public int? DequeueUnlockNotifyRole()
	{
		if (UnlockNotifyRoleList.Count == 0)
		{
			return null;
		}
		int value = UnlockNotifyRoleList[0];
		UnlockNotifyRoleList.RemoveAt(0);
		return value;
	}

	public bool IsRoleUnlocked(int roleId)
	{
		return UnlockRoleIdList.Contains(roleId);
	}

	public IReadOnlyList<int> GetUnlockedRoleIds()
	{
		return UnlockRoleIdList;
	}

	public List<int> UpdateItemDataList(IReadOnlyList<int> unlockItemIdList, bool isNotify = false)
	{
		List<int> list = new List<int>();
		foreach (int unlockItemId in unlockItemIdList)
		{
			if (!UnlockItemIdList.Contains(unlockItemId))
			{
				UnlockItemIdList.Add(unlockItemId);
				list.Add(unlockItemId);
			}
		}
		return list;
	}

	public bool IsItemUnlocked(int itemId)
	{
		return UnlockItemIdList.Contains(itemId);
	}

	public IReadOnlyList<int> GetUnlockedItemIds()
	{
		return UnlockItemIdList;
	}

	public List<int> UpdateLevelDataList(IReadOnlyList<DangoBrawlChallengeInfo> levelList)
	{
		List<int> list = new List<int>();
		foreach (DangoBrawlChallengeInfo level in levelList)
		{
			bool num = !LevelDataMap.TryGetValue(level.ChallengeId, out DangoBrawlLevelData value) || value.IsLocked;
			if (value == null)
			{
				value = new DangoBrawlLevelData(level.ChallengeId);
				LevelDataMap[level.ChallengeId] = value;
			}
			value.UpdateData(level);
			if (num && !value.IsLocked)
			{
				list.Add(level.ChallengeId);
			}
		}
		return list;
	}

	public List<DangoBrawlLevelData> GetLevelDataList(bool isNormalMode)
	{
		List<DangoBrawlLevelData> list = new List<DangoBrawlLevelData>();
		foreach (DangoBrawlLevelData value in LevelDataMap.Values)
		{
			if (value.IsNormalMode == isNormalMode)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public List<DangoBrawlLevelData> GetAllLevelDataList()
	{
		return new List<DangoBrawlLevelData>(LevelDataMap.Values);
	}

	public DangoBrawlLevelData? GetLevelData(int levelId)
	{
		return LevelDataMap.GetValueOrDefault(levelId);
	}

	public (string LevelModeStr, int LevelNum) GetLevelModeInfo(int levelId)
	{
		bool flag = GetLevelData(levelId)?.IsNormalMode ?? true;
		string item = ConfigMultiTextLang.GetLocalTextNew(flag ? "DangoBrawlGeneral_1002" : "DangoBrawlGeneral_1003", (string)null) ?? "";
		int num = GetLevelDataList(flag).FindIndex((DangoBrawlLevelData level) => level.Id == levelId);
		int item2 = ((num >= 0) ? (num + 1) : 0);
		return (LevelModeStr: item, LevelNum: item2);
	}

	public (int, int) GetLevelProgress(bool isNormalMode)
	{
		return NoLinq.CountWhere<DangoBrawlLevelData>((IEnumerable<DangoBrawlLevelData>)LevelDataMap.Values, (Func<DangoBrawlLevelData, bool>)((DangoBrawlLevelData level) => level.IsNormalMode == isNormalMode), (Func<DangoBrawlLevelData, bool>)((DangoBrawlLevelData level) => level.IsPassed));
	}

	public bool IsAllNormalLevelPassed()
	{
		return NoLinq.All<DangoBrawlLevelData>((IEnumerable<DangoBrawlLevelData>)LevelDataMap.Values, (Func<DangoBrawlLevelData, bool>)((DangoBrawlLevelData level) => !level.IsNormalMode || level.IsPassed));
	}

	public void UpdateSaveData(DangoBrawlSaveMatchBrief? saveMatch)
	{
		SaveData = ((saveMatch == null) ? null : new DangoBrawlSaveData(saveMatch.ChallengeId, saveMatch.RoundNum, saveMatch.RoleId));
	}

	public void ClearSaveData()
	{
		SaveData = null;
	}

	public void SetIsEnterSave(bool isEnterSave)
	{
		IsEnterSave = isEnterSave;
	}

	public bool GetIsEnterSave()
	{
		return IsEnterSave;
	}

	public DangoBrawlSaveData? GetSaveData()
	{
		return SaveData;
	}

	public bool HasSaveData()
	{
		if (SaveData != null)
		{
			return SaveData.LevelId > 0;
		}
		return false;
	}

	public int GetShopCoinCost()
	{
		return ShopCoinCost;
	}

	public void UpdateShopCoinCost(int coinCost)
	{
		ShopCoinCost = coinCost;
	}

	public bool IsAllShopGoodsSoldOut()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfigById = DangoBrawlConfig.Instance.GetActivityConfigById(ActivityId);
		if (!activityConfigById.HasValue)
		{
			return false;
		}
		DangoBrawlActivity value = activityConfigById.Value;
		int limitCoinMax = value.LimitCoinMax;
		if (limitCoinMax <= 0)
		{
			return false;
		}
		return ShopCoinCost >= limitCoinMax;
	}
}
