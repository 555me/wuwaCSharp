using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.PermanentRogue;

public class ActivityPermanentRogueData : ActivityBaseData
{
	private const int ALL_SEASON_ID = 0;

	private readonly Dictionary<ActivityTaskState, EActivityRewardState> TaskStateToRewardState = new Dictionary<ActivityTaskState, EActivityRewardState>
	{
		{
			(ActivityTaskState)0,
			EActivityRewardState.Disabled
		},
		{
			(ActivityTaskState)1,
			EActivityRewardState.Enable
		},
		{
			(ActivityTaskState)2,
			EActivityRewardState.Claimed
		}
	};

	private readonly Dictionary<int, RogueResSeasonData> RogueSeasonDataMap = new Dictionary<int, RogueResSeasonData>();

	private readonly Dictionary<int, SignState> IllustratedState = new Dictionary<int, SignState>();

	private readonly Dictionary<int, HashSet<int>> IllustratedTokenMap = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, HashSet<int>> IllustratedNormalMap = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, HashSet<int>> IllustratedMapMap = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, RogueTaskData> TaskDataMap = new Dictionary<int, RogueTaskData>();

	public long TaskEndTime;

	private readonly Dictionary<int, List<int>> TaskDataListMap = new Dictionary<int, List<int>>();

	private readonly Dictionary<int, HashSet<int>> EndingSetMap = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, List<int>> EndingMultiReward = new Dictionary<int, List<int>>();

	private readonly Dictionary<int, IActivityRewardData> EndingMultiRewardState = new Dictionary<int, IActivityRewardData>();

	private readonly Dictionary<int, int> ShopItemCount = new Dictionary<int, int>();

	private int RogueTaskConfigId;

	protected override bool GetExDataFinishShowState()
	{
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
		foreach (int key in RogueSeasonDataMap.Keys)
		{
			foreach (IActivityRewardData endingAward in instance.GetEndingAwardList(key))
			{
				if (endingAward.RewardState != EActivityRewardState.Claimed)
				{
					return false;
				}
			}
			if (!instance.HasShopGoodsSoldOut(key))
			{
				return false;
			}
		}
		return true;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		if (CheckAllRightSideRedDot())
		{
			return true;
		}
		ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
		int newSeasonId = GetNewSeasonId();
		if (instance.CheckAllTaskRedDot() || instance.CheckShopRedDot(newSeasonId))
		{
			return true;
		}
		return false;
	}

	public bool GetFirstCheckRedDotState(EPermanentRogueSaveFlag saveFlag)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, (int)saveFlag, 0, 0) == 0;
	}

	public bool SaveFirstCheckRedDotState(EPermanentRogueSaveFlag saveFlag)
	{
		if (ActivityModel.Instance.GetActivityCacheData(Id, 0, (int)saveFlag, 0, 0) == 1)
		{
			return true;
		}
		ActivityModel.Instance.SaveActivityData(Id, (int)saveFlag, 0, 0, 1);
		return false;
	}

	public bool CheckAllRightSideRedDot()
	{
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		int newSeasonId = GetNewSeasonId();
		ActivityPermanentRogueModel instance = ActivityPermanentRogueModel.Instance;
		if (instance.CheckSkillTreeRedDot(newSeasonId))
		{
			return true;
		}
		if (instance.CheckIllustratedRedDot())
		{
			return true;
		}
		if (instance.CheckEndingAwardRedDot(newSeasonId) || instance.CheckDungeonRedDot(newSeasonId))
		{
			return true;
		}
		return false;
	}

	public bool IsIllustratedReward()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Invalid comparison between Unknown and I4
		foreach (KeyValuePair<int, SignState> item in IllustratedState)
		{
			if ((int)item.Value == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsTaskReward()
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Invalid comparison between Unknown and I4
		if (GetFirstCheckRedDotState(EPermanentRogueSaveFlag.NewTaskCheck))
		{
			return true;
		}
		foreach (KeyValuePair<int, RogueTaskData> item in TaskDataMap)
		{
			if ((int)item.Value.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	protected override void PhraseEx(ActivityData data)
	{
		RogueResActivityData rogueResActivityData = data.RogueResActivityData;
		if (rogueResActivityData == null)
		{
			return;
		}
		foreach (RogueResSeasonData rogueResSeasonDatum in rogueResActivityData.RogueResSeasonData)
		{
			RogueSeasonDataMap[rogueResSeasonDatum.SeasonId] = rogueResSeasonDatum;
		}
		InitIllustratedData(rogueResActivityData);
		InitRogueQuest(rogueResActivityData);
		InitEnding((IList<RogueResSeasonData>)rogueResActivityData.RogueResSeasonData);
		InitShopItem((IList<RogueResSeasonData>)rogueResActivityData.RogueResSeasonData);
	}

	public RogueResSeasonData? GetSeasonDataById(int seasonId)
	{
		if (RogueSeasonDataMap.TryGetValue(seasonId, out RogueResSeasonData value))
		{
			return value;
		}
		return null;
	}

	public int GetNewSeasonId()
	{
		int num = -1;
		foreach (KeyValuePair<int, RogueResSeasonData> item in RogueSeasonDataMap)
		{
			if (item.Key > num)
			{
				num = item.Key;
			}
		}
		return num;
	}

	public long GetCycleRemainTime()
	{
		int newSeasonId = GetNewSeasonId();
		return GetSeasonDataById(newSeasonId).EndTime;
	}

	private void InitIllustratedData(RogueResActivityData rogueData)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (IllustratedTokenMap.Count == 0)
		{
			InitIllustratedMap();
		}
		foreach (int key in rogueData.RogueResGlobalInfo.Dict.Keys)
		{
			int num = key;
			IllustratedState[num] = rogueData.RogueResGlobalInfo.Dict[key];
			RogueResCollection value = ConfigRogueResCollectionByIdKey.GetConfig(num, true).Value;
			if (value.Type == 0)
			{
				SetTokenMapInfo(num);
			}
			else if (value.Type == 1)
			{
				SetNormalMapInfo(num);
			}
			else
			{
				SetMapMapInfo(num);
			}
		}
	}

	private void InitIllustratedMap()
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RogueResTheme> configList = ConfigRogueResThemeAll.GetConfigList(true);
		IllustratedTokenMap[0] = new HashSet<int>();
		IllustratedNormalMap[0] = new HashSet<int>();
		IllustratedMapMap[0] = new HashSet<int>();
		if (configList == null)
		{
			return;
		}
		foreach (RogueResTheme item in configList)
		{
			RogueResTheme current = item;
			IllustratedTokenMap[current.Id] = new HashSet<int>();
			IllustratedNormalMap[current.Id] = new HashSet<int>();
			IllustratedMapMap[current.Id] = new HashSet<int>();
		}
	}

	private void SetTokenMapInfo(int tokenIndex)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		IllustratedTokenMap[0].Add(tokenIndex);
		RogueResCollection value = ConfigRogueResCollectionByIdKey.GetConfig(tokenIndex, true).Value;
		Nullable config = ConfigRogueResCollectionRuleById.GetConfig(value.RuleId, true);
		RogueResCollectionRule value2;
		int num;
		if (config.HasValue)
		{
			value2 = config.Value;
			num = ((value2.Type == 2) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool flag = (byte)num != 0;
		foreach (KeyValuePair<int, HashSet<int>> item in IllustratedTokenMap)
		{
			int key = item.Key;
			if (flag)
			{
				bool flag2 = false;
				if (config.HasValue)
				{
					value2 = config.Value;
					foreach (int item2 in value2.SeasonsIter())
					{
						if (item2 == key)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					IllustratedTokenMap[key].Add(tokenIndex);
				}
				continue;
			}
			bool flag3 = false;
			if (config.HasValue)
			{
				value2 = config.Value;
				foreach (int item3 in value2.SeasonsIter())
				{
					if (item3 == key)
					{
						flag3 = true;
						break;
					}
				}
			}
			if (flag3)
			{
				IllustratedTokenMap[key].Add(tokenIndex);
			}
		}
	}

	private void SetNormalMapInfo(int index)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		IllustratedNormalMap[0].Add(index);
		RogueResCollection value = ConfigRogueResCollectionByIdKey.GetConfig(index, true).Value;
		Nullable config = ConfigRogueResCollectionRuleById.GetConfig(value.RuleId, true);
		RogueResCollectionRule value2;
		int num;
		if (config.HasValue)
		{
			value2 = config.Value;
			num = ((value2.Type == 2) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool flag = (byte)num != 0;
		foreach (KeyValuePair<int, HashSet<int>> item in IllustratedNormalMap)
		{
			int key = item.Key;
			if (flag)
			{
				bool flag2 = false;
				if (config.HasValue)
				{
					value2 = config.Value;
					foreach (int item2 in value2.SeasonsIter())
					{
						if (item2 == key)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					IllustratedNormalMap[key].Add(index);
				}
				continue;
			}
			bool flag3 = false;
			if (config.HasValue)
			{
				value2 = config.Value;
				foreach (int item3 in value2.SeasonsIter())
				{
					if (item3 == key)
					{
						flag3 = true;
						break;
					}
				}
			}
			if (flag3)
			{
				IllustratedNormalMap[key].Add(index);
			}
		}
	}

	private void SetMapMapInfo(int index)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ec: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		IllustratedMapMap[0].Add(index);
		RogueResCollection value = ConfigRogueResCollectionByIdKey.GetConfig(index, true).Value;
		Nullable config = ConfigRogueResCollectionRuleById.GetConfig(value.RuleId, true);
		RogueResCollectionRule value2;
		int num;
		if (config.HasValue)
		{
			value2 = config.Value;
			num = ((value2.Type == 2) ? 1 : 0);
		}
		else
		{
			num = 1;
		}
		bool flag = (byte)num != 0;
		foreach (KeyValuePair<int, HashSet<int>> item in IllustratedMapMap)
		{
			int key = item.Key;
			if (flag)
			{
				bool flag2 = false;
				if (config.HasValue)
				{
					value2 = config.Value;
					foreach (int item2 in value2.SeasonsIter())
					{
						if (item2 == key)
						{
							flag2 = true;
							break;
						}
					}
				}
				if (!flag2)
				{
					IllustratedMapMap[key].Add(index);
				}
				continue;
			}
			bool flag3 = false;
			if (config.HasValue)
			{
				value2 = config.Value;
				foreach (int item3 in value2.SeasonsIter())
				{
					if (item3 == key)
					{
						flag3 = true;
						break;
					}
				}
			}
			if (flag3)
			{
				IllustratedMapMap[key].Add(index);
			}
		}
	}

	public void UpdateIllustrateState(RogueResIllustrationUpdateNotify updateData)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		foreach (int key in updateData.Dict.Keys)
		{
			int num = key;
			IllustratedState[num] = updateData.Dict[key];
			Nullable config = ConfigRogueResCollectionByIdKey.GetConfig(num, true);
			RogueResCollection value = config.Value;
			if (value.Type == 0)
			{
				SetTokenMapInfo(num);
				continue;
			}
			value = config.Value;
			if (value.Type == 1)
			{
				SetNormalMapInfo(num);
			}
			else
			{
				SetMapMapInfo(num);
			}
		}
		EventSystem.Instance.Emit(EEventName.PermanentRogueRewardUpdate);
	}

	public HashSet<int> GetTokenIndexSet(int seasonId)
	{
		if (IllustratedTokenMap.TryGetValue(seasonId, out HashSet<int> value))
		{
			return value;
		}
		return new HashSet<int>();
	}

	public List<int> GetTokenInSeason(int token)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, HashSet<int>> item in IllustratedTokenMap)
		{
			if (item.Value.Contains(token))
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public HashSet<int> GetNormalIndexSet(int seasonId)
	{
		if (IllustratedNormalMap.TryGetValue(seasonId, out HashSet<int> value))
		{
			return value;
		}
		return new HashSet<int>();
	}

	public List<int> GetEventNormalInSeason(int id)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, HashSet<int>> item in IllustratedNormalMap)
		{
			if (item.Value.Contains(id))
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public HashSet<int> GetMapIndexSet(int seasonId)
	{
		if (IllustratedMapMap.TryGetValue(seasonId, out HashSet<int> value))
		{
			return value;
		}
		return new HashSet<int>();
	}

	public List<int> GetEventMapInSeason(int id)
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, HashSet<int>> item in IllustratedMapMap)
		{
			if (item.Value.Contains(id))
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public SignState GetCollectItemState(int index)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		if (!IllustratedState.ContainsKey(index))
		{
			return (SignState)0;
		}
		return IllustratedState[index];
	}

	public Dictionary<int, SignState> GetAllIllustratedState()
	{
		return IllustratedState;
	}

	public void SetIllustratedRewardGot(int[] indexList)
	{
		foreach (int key in indexList)
		{
			IllustratedState[key] = (SignState)2;
		}
	}

	private void InitRogueQuest(RogueResActivityData rogueData)
	{
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007b: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_010c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0111: Unknown result type (might be due to invalid IL or missing references)
		//IL_0141: Unknown result type (might be due to invalid IL or missing references)
		//IL_0146: Unknown result type (might be due to invalid IL or missing references)
		RogueResTaskUpdateNotify rogueResTaskUpdateNotify = rogueData.RogueResGlobalInfo.RogueResTaskUpdateNotify;
		if (rogueResTaskUpdateNotify.RogueResBranchTaskTheme == null || rogueResTaskUpdateNotify.RogueResBranchTaskTheme.RogueResTaskThemeId == 0)
		{
			return;
		}
		RogueTaskConfigId = rogueResTaskUpdateNotify.RogueResBranchTaskTheme.RogueResTaskThemeId;
		Nullable config = ConfigRogueResTaskThemeById.GetConfig(RogueTaskConfigId, true);
		if (!config.HasValue)
		{
			return;
		}
		TaskEndTime = rogueResTaskUpdateNotify.RogueResBranchTaskTheme.EndTime;
		TaskDataListMap.Clear();
		TaskDataMap.Clear();
		RogueResTaskTheme value = config.Value;
		foreach (DicIntString item in value.TabNamesIter())
		{
			DicIntString current = item;
			TaskDataListMap[current.Key] = new List<int>();
		}
		foreach (ActivityTask branchActivityTask in rogueResTaskUpdateNotify.RogueResBranchTaskTheme.BranchActivityTasks)
		{
			RogueTaskData rogueTaskData = new RogueTaskData(branchActivityTask.Id);
			rogueTaskData.Current = branchActivityTask.Current;
			rogueTaskData.Target = branchActivityTask.Target;
			rogueTaskData.Status = branchActivityTask.Status;
			TaskDataMap[branchActivityTask.Id] = rogueTaskData;
			Nullable config2 = ConfigRogueResTaskById.GetConfig(branchActivityTask.Id, true);
			Dictionary<int, List<int>> taskDataListMap = TaskDataListMap;
			RogueResTask value2 = config2.Value;
			taskDataListMap[value2.Type].Add(branchActivityTask.Id);
		}
	}

	public List<int> GetTaskListByType(int type)
	{
		if (TaskDataListMap.TryGetValue(type, out List<int> value))
		{
			return value;
		}
		return new List<int>();
	}

	public RogueTaskData GetTaskById(int configId)
	{
		return TaskDataMap[configId];
	}

	public int GetTaskThemeId()
	{
		return RogueTaskConfigId;
	}

	public void SetTaskRewardGot(int configId)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		if (TaskDataMap.ContainsKey(configId))
		{
			TaskDataMap[configId].Status = (ActivityTaskState)2;
		}
	}

	public void UpdateTaskNotify(RogueResTaskUpdateNotify updateData)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		if (updateData.RogueResBranchTaskTheme != null)
		{
			foreach (ActivityTask branchActivityTask in updateData.RogueResBranchTaskTheme.BranchActivityTasks)
			{
				RogueTaskData rogueTaskData = new RogueTaskData(branchActivityTask.Id);
				rogueTaskData.Current = branchActivityTask.Current;
				rogueTaskData.Target = branchActivityTask.Target;
				rogueTaskData.Status = branchActivityTask.Status;
				TaskDataMap[branchActivityTask.Id] = rogueTaskData;
				RogueResTask value = ConfigRogueResTaskById.GetConfig(branchActivityTask.Id, true).Value;
				int type = value.Type;
				if (!TaskDataListMap[type].Contains(branchActivityTask.Id))
				{
					TaskDataListMap[type].Add(branchActivityTask.Id);
				}
			}
			if (updateData.RogueResBranchTaskTheme.RogueResTaskThemeId != 0)
			{
				RogueTaskConfigId = updateData.RogueResBranchTaskTheme.RogueResTaskThemeId;
			}
		}
		EventSystem.Instance.Emit(EEventName.PermanentRogueRewardUpdate);
	}

	private void InitEnding(IList<RogueResSeasonData> seasons)
	{
		foreach (RogueResSeasonData season in seasons)
		{
			if (!EndingSetMap.ContainsKey(season.SeasonId))
			{
				EndingSetMap[season.SeasonId] = new HashSet<int>();
			}
			foreach (int ending in season.Endings)
			{
				EndingSetMap[season.SeasonId].Add(ending);
			}
			if (!EndingMultiReward.ContainsKey(season.SeasonId))
			{
				EndingMultiReward[season.SeasonId] = new List<int>();
			}
			foreach (ActivityTask endingRewardId in season.EndingRewardIds)
			{
				if (!EndingMultiReward[season.SeasonId].Contains(endingRewardId.Id))
				{
					EndingMultiReward[season.SeasonId].Add(endingRewardId.Id);
					UpdateEndingReward(endingRewardId);
				}
			}
		}
	}

	public bool GetEndingReachedById(int seasonId, int endingId)
	{
		if (EndingSetMap.TryGetValue(seasonId, out HashSet<int> value))
		{
			return value.Contains(endingId);
		}
		return false;
	}

	public void UpdateEndingAward(int taskId)
	{
		IActivityRewardData activityRewardData = EndingMultiRewardState[taskId];
		activityRewardData.RewardState = EActivityRewardState.Claimed;
		EndingMultiRewardState[taskId] = activityRewardData;
	}

	public void UpdateEndingNotify(RogueResEndingUpdateNotify message)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int ending in message.Endings)
		{
			RogueResEnd value = ConfigRogueResEndById.GetConfig(ending, true).Value;
			if (!EndingSetMap.ContainsKey(value.SeasonId))
			{
				EndingSetMap[value.SeasonId] = new HashSet<int>();
			}
			EndingSetMap[value.SeasonId].Add(ending);
		}
		foreach (ActivityTask endingRewardId in message.EndingRewardIds)
		{
			RogueResEndAward value2 = ConfigRogueResEndAwardById.GetConfig(endingRewardId.Id, true).Value;
			hashSet.Add(value2.SeasonId);
			if (!EndingMultiReward.ContainsKey(value2.SeasonId))
			{
				EndingMultiReward[value2.SeasonId] = new List<int>();
			}
			if (!EndingMultiReward[value2.SeasonId].Contains(endingRewardId.Id))
			{
				EndingMultiReward[value2.SeasonId].Add(endingRewardId.Id);
			}
			UpdateEndingReward(endingRewardId);
		}
		foreach (int item in hashSet)
		{
			EventSystem.Instance.Emit(EEventName.PermanentRogueSeasonRedDotUpdate, item);
		}
	}

	private void UpdateEndingReward(ActivityTask data)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		EndingMultiRewardState.TryGetValue(data.Id, out IActivityRewardData value);
		string rewardButtonTextId = ((TaskStateToRewardState[data.Status] == EActivityRewardState.Enable) ? "Moonfiesta_AwardGet" : "Moonfiesta_Underway");
		if (value != null)
		{
			value.NameTextArgs = new string[1] { $"{data.Current}/{data.Target}" };
			value.RewardState = TaskStateToRewardState[data.Status];
			value.RewardButtonTextId = rewardButtonTextId;
		}
		else
		{
			RogueResEndAward config = ConfigRogueResEndAwardById.GetConfig(data.Id, true).Value;
			ActivityRewardData activityRewardData = new ActivityRewardData();
			activityRewardData.Id = data.Id;
			activityRewardData.NameText = "";
			activityRewardData.NameTextId = config.Desc;
			activityRewardData.NameTextArgs = new string[1] { $"{data.Current}/{data.Target}" };
			activityRewardData.RewardList = GetPreviewReward(config.Award).ToArray();
			activityRewardData.RewardState = TaskStateToRewardState[data.Status];
			activityRewardData.ClickFunction = () =>
			{
				ActivityPermanentRogueController.Instance.RequestRogueResEndingReward(config.SeasonId, data.Id, config.Index);
			};
			activityRewardData.RewardButtonTextId = rewardButtonTextId;
			value = activityRewardData;
		}
		EndingMultiRewardState[data.Id] = value;
	}

	public List<IActivityRewardData> GetEndingAwardList(int seasonId)
	{
		if (!EndingMultiReward.TryGetValue(seasonId, out List<int> value))
		{
			return new List<IActivityRewardData>();
		}
		List<IActivityRewardData> list = new List<IActivityRewardData>();
		foreach (int item in value)
		{
			list.Add(EndingMultiRewardState[item]);
		}
		return list;
	}

	public void InitShopItem(IList<RogueResSeasonData> data)
	{
		foreach (RogueResSeasonData datum in data)
		{
			UpdateTotalShopItem(datum.SeasonId, datum.TotalShopItem);
		}
	}

	public void UpdateTotalShopItem(int season, int count)
	{
		ShopItemCount[season] = count;
	}

	public int GetTotalShopItem(int season)
	{
		if (ShopItemCount.TryGetValue(season, out var value))
		{
			return value;
		}
		return 0;
	}

	public void UpgradeSkill(int skillId, int level)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		RogueResTalentTree value = ConfigRogueResTalentTreeById.GetConfig(skillId, true).Value;
		GetSeasonDataById(value.SeasonId).TalentSkillDict[skillId] = level;
	}
}
