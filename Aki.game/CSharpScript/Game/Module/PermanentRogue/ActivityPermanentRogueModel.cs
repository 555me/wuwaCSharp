using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.PayShop;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using CSharpScript.Module.InstanceDungeon;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.PermanentRogue;

public class ActivityPermanentRogueModel : ModelBase
{
	private enum ESortPriority
	{
		First,
		Second,
		Third
	}

	private static readonly int ALL_SEASON_ID;

	public int SelectSkillId;

	private readonly Dictionary<int, int> CurrencyMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> SkillCurrencySet = new Dictionary<int, int>();

	private readonly Dictionary<int, HashSet<int>> InstEndingMap = new Dictionary<int, HashSet<int>>();

	private readonly Dictionary<int, RogueResGainData> DetailDataMap = new Dictionary<int, RogueResGainData>();

	private int CurEndingSelectedIndex;

	private bool HasOverrideTrialOpenServerStorage;

	private static ActivityPermanentRogueModel? _Instance;

	public static ActivityPermanentRogueModel Instance => _Instance;

	protected override bool OnInit()
	{
		UiManager.Instance.AddOpenViewCheckFunction(EUiViewName.RogueTaskView, CanOpenTaskView, "ActivityPermanentRogueModel.CanOpenTaskView");
		return true;
	}

	protected override bool OnClear()
	{
		UiManager.Instance.RemoveOpenViewCheckFunction(EUiViewName.RogueTaskView, CanOpenTaskView);
		return true;
	}

	public ActivityPermanentRogueData GetActivityData()
	{
		return ActivityModel.Instance.GetActivityById(ActivityPermanentRogueController.Instance.ActivityId) as ActivityPermanentRogueData;
	}

	public int GetNewSeasonId()
	{
		return GetActivityData().GetNewSeasonId();
	}

	public void InitCurrency(IDictionary<int, int> currencyDict)
	{
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		CurrencyMap.Clear();
		foreach (int key in currencyDict.Keys)
		{
			int num = key;
			_ = currencyDict[key];
			CurrencyMap[num] = currencyDict[key];
			EventSystem.Instance.Emit(EEventName.OnPlayerCurrencyChange, num);
		}
		SkillCurrencySet.Clear();
		foreach (RogueResTheme config in ConfigRogueResThemeAll.GetConfigList(true))
		{
			RogueResTheme current2 = config;
			SkillCurrencySet[current2.SkillItem] = current2.Id;
		}
	}

	public void UpdateCurrency(IDictionary<int, int> currencyDict, int? eventType = null)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_0103: Unknown result type (might be due to invalid IL or missing references)
		foreach (int key in currencyDict.Keys)
		{
			int num = key;
			int num2 = currencyDict[key];
			int? num3 = null;
			if (CurrencyMap.TryGetValue(num, out var value))
			{
				num3 = value;
			}
			if (SkillCurrencySet.ContainsKey(num))
			{
				EventSystem.Instance.Emit(EEventName.PermanentRogueSkillCurrencyRedDotUpdate, SkillCurrencySet[num]);
				EventSystem.Instance.Emit(EEventName.PermanentRogueSeasonRedDotUpdate, SkillCurrencySet[num]);
			}
			if (num3.HasValue)
			{
				CurrencyMap[num] = num3.Value + num2;
			}
			else
			{
				CurrencyMap[num] = num2;
			}
			MapRogueGameInfo gameInfo = MapRogueModel.Instance.GameInfo;
			if (gameInfo != null)
			{
				if (gameInfo.InBattle)
				{
					if (num2 > 0)
					{
						ItemHintController.Instance.AddRoguelikeItemList(num, num2);
					}
				}
				else if (eventType.HasValue)
				{
					RogueResGlobalParam value2 = MapRogueConfig.Instance.GetGlobalParamConfig().Value;
					IEnumerable<int> enumerable = value2.ShowCurrencyChangeEventTypeIter();
					bool flag = false;
					foreach (int item in enumerable)
					{
						if (item == eventType.Value)
						{
							flag = true;
							break;
						}
					}
					if (flag)
					{
						MapRogueModel.Instance.GameInfo?.PushGetItemData(num, num2);
					}
				}
			}
			EventSystem.Instance.Emit(EEventName.OnPlayerCurrencyChange, num);
		}
	}

	public int GetCurrency(int id)
	{
		if (CurrencyMap.TryGetValue(id, out var value))
		{
			return value;
		}
		return 0;
	}

	public int? GetSeasonHelpId(int seasonId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRogueResThemeById.GetConfig(seasonId, true);
		if (!config.HasValue)
		{
			return null;
		}
		RogueResTheme value = config.Value;
		return value.HelpId;
	}

	public bool GetMapNoteShowState()
	{
		ActivityRogueData currentActivityData = ActivityPermanentRogueController.Instance.GetCurrentActivityData();
		if (currentActivityData == null || !currentActivityData.IsUnLock())
		{
			return false;
		}
		if (!currentActivityData.GetPreGuideQuestFinishState())
		{
			return false;
		}
		int newSeasonId = GetNewSeasonId();
		int latestDungeon = GetLatestDungeon(newSeasonId);
		return !(ExchangeRewardModel.Instance?.IsFinishInstance(latestDungeon) ?? false);
	}

	public int GetCurrentSelectedInst(int seasonId)
	{
		ServerStorageUtil.OverrideLocalMapToServerMap(ELocalStoragePlayerKey.RogueResDungeonSelected, (EClientStorageSystemIdType)83);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)83) as ServerStorageMap).Get(seasonId).GetValueOrDefault();
	}

	public void SetCurrentSelectedInst(int inst)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRogueResDungeonConfigById.GetConfig(inst, true);
		if (config.HasValue)
		{
			ServerStorageMap obj = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)83) as ServerStorageMap;
			RogueResDungeonConfig value = config.Value;
			obj.Set(value.SeasonId, inst);
		}
	}

	public int[] GetTokenCount(int season)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		ActivityPermanentRogueData activityData = GetActivityData();
		int[] array = new int[2];
		Dictionary<int, SignState> allIllustratedState = activityData.GetAllIllustratedState();
		HashSet<int> tokenIndexSet = activityData.GetTokenIndexSet(season);
		array[1] = tokenIndexSet.Count;
		foreach (int item in tokenIndexSet)
		{
			array[0] += ((allIllustratedState.ContainsKey(item) && (int)allIllustratedState[item] != 0) ? 1 : 0);
		}
		return array;
	}

	public int[] GetEventCount(int season, bool isNormal)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		ActivityPermanentRogueData activityData = GetActivityData();
		int[] array = new int[2];
		Dictionary<int, SignState> allIllustratedState = activityData.GetAllIllustratedState();
		HashSet<int> hashSet = (isNormal ? activityData.GetNormalIndexSet(season) : activityData.GetMapIndexSet(season));
		array[1] = hashSet.Count;
		foreach (int item in hashSet)
		{
			array[0] += ((allIllustratedState.ContainsKey(item) && (int)allIllustratedState[item] != 0) ? 1 : 0);
		}
		return array;
	}

	public Dictionary<int, int[]> GetTypeIllustratedCountInfo()
	{
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Invalid comparison between Unknown and I4
		Dictionary<int, int[]> dictionary = new Dictionary<int, int[]>();
		foreach (KeyValuePair<int, SignState> item in GetActivityData().GetAllIllustratedState())
		{
			Nullable config = ConfigRogueResCollectionByIdKey.GetConfig(item.Key, true);
			if (!config.HasValue)
			{
				Log.Instance.Error((ELogModule)202, (ELogAuthor)78, "未找到肉鸽图鉴配置", new ReadOnlySpan<(string, object)>(("collectId", (object)item.Key)));
				continue;
			}
			RogueResCollection value = config.Value;
			int type = value.Type;
			if (!dictionary.ContainsKey(type))
			{
				dictionary[type] = new int[2];
			}
			dictionary[type][1]++;
			dictionary[type][0] += (((int)item.Value > 0) ? 1 : 0);
		}
		return dictionary;
	}

	public RogueResGainData GetTokenTipsData(int tokenId)
	{
		if (DetailDataMap.TryGetValue(tokenId, out RogueResGainData value))
		{
			return value;
		}
		RogueResGainData val = RogueResGainData.Create();
		val.RogueResToken = RogueResToken.Create();
		val.RogueResToken.IsNew = false;
		val.RogueResToken.ConfigId = tokenId;
		DetailDataMap[tokenId] = val;
		return val;
	}

	public bool CheckIllustratedRedDot()
	{
		return GetActivityData().IsIllustratedReward();
	}

	public HashSet<int> GetTokenIndexSet(Nullable config)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		ActivityPermanentRogueData activityData = GetActivityData();
		if (!config.HasValue)
		{
			return activityData.GetTokenIndexSet(ALL_SEASON_ID);
		}
		RogueResTheme value = config.Value;
		return activityData.GetTokenIndexSet(value.Id);
	}

	public HashSet<int> GetNormalIndexSet(Nullable config)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		ActivityPermanentRogueData activityData = GetActivityData();
		if (!config.HasValue)
		{
			return activityData.GetNormalIndexSet(ALL_SEASON_ID);
		}
		RogueResTheme value = config.Value;
		return activityData.GetNormalIndexSet(value.Id);
	}

	public HashSet<int> GetMapIndexSet(Nullable config)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		ActivityPermanentRogueData activityData = GetActivityData();
		if (!config.HasValue)
		{
			return activityData.GetMapIndexSet(ALL_SEASON_ID);
		}
		RogueResTheme value = config.Value;
		return activityData.GetMapIndexSet(value.Id);
	}

	public SignState GetCollectItemState(int index)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		return GetActivityData().GetCollectItemState(index);
	}

	public bool GetHaveTokenAward(int seasonId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		ActivityPermanentRogueData activityData = GetActivityData();
		HashSet<int> tokenIndexSet = activityData.GetTokenIndexSet(seasonId);
		Dictionary<int, SignState> allIllustratedState = activityData.GetAllIllustratedState();
		foreach (int item in tokenIndexSet)
		{
			if (allIllustratedState.ContainsKey(item) && (int)allIllustratedState[item] == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetHaveNormalAward(int seasonId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		ActivityPermanentRogueData activityData = GetActivityData();
		HashSet<int> normalIndexSet = activityData.GetNormalIndexSet(seasonId);
		Dictionary<int, SignState> allIllustratedState = activityData.GetAllIllustratedState();
		foreach (int item in normalIndexSet)
		{
			if (allIllustratedState.ContainsKey(item) && (int)allIllustratedState[item] == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetHaveMapAward(int seasonId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Invalid comparison between Unknown and I4
		ActivityPermanentRogueData activityData = GetActivityData();
		HashSet<int> mapIndexSet = activityData.GetMapIndexSet(seasonId);
		Dictionary<int, SignState> allIllustratedState = activityData.GetAllIllustratedState();
		foreach (int item in mapIndexSet)
		{
			if (allIllustratedState.ContainsKey(item) && (int)allIllustratedState[item] == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetTaskIsEnd()
	{
		return (double)GetTaskEndTime() < TimeUtil.Instance.GetServerTime();
	}

	public long GetTaskEndTime()
	{
		return GetActivityData().TaskEndTime;
	}

	public int[] GetTaskCount()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Invalid comparison between Unknown and I4
		int[] array = new int[2];
		ActivityPermanentRogueData activityData = GetActivityData();
		if (activityData.GetTaskThemeId() == 0)
		{
			return array;
		}
		Nullable config = ConfigRogueResTaskThemeById.GetConfig(activityData.GetTaskThemeId(), true);
		if (!config.HasValue)
		{
			return array;
		}
		RogueResTaskTheme value = config.Value;
		foreach (DicIntString item in value.TabNamesIter())
		{
			DicIntString current = item;
			List<int> taskListByType = activityData.GetTaskListByType(current.Key);
			array[1] += taskListByType.Count;
			foreach (int item2 in taskListByType)
			{
				array[0] += (((int)activityData.GetTaskById(item2).Status > 0) ? 1 : 0);
			}
		}
		return array;
	}

	public int GetTaskProgressByType(int type)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Invalid comparison between Unknown and I4
		int num = 0;
		List<int> taskListById = GetTaskListById(type);
		if (taskListById.Count == 0)
		{
			return 0;
		}
		ActivityPermanentRogueData activityData = GetActivityData();
		foreach (int item in taskListById)
		{
			ActivityTaskState status = activityData.GetTaskById(item).Status;
			num += (((int)status > 0) ? 1 : 0);
		}
		return num / taskListById.Count * 100;
	}

	public List<int> GetTaskListById(int id)
	{
		return GetActivityData().GetTaskListByType(id);
	}

	public RogueTaskData GetTaskById(int id)
	{
		return GetActivityData().GetTaskById(id);
	}

	public List<RogueTaskData> GetTaskDataListById(int id)
	{
		List<int> taskListById = GetTaskListById(id);
		List<RogueTaskData> list = new List<RogueTaskData>();
		foreach (int item in taskListById)
		{
			RogueTaskData taskById = GetTaskById(item);
			list.Add(taskById);
		}
		return list;
	}

	public bool CheckAllTaskRedDot()
	{
		if (GetTaskIsEnd())
		{
			return false;
		}
		long cacheTaskOpen = GetCacheTaskOpen();
		if (TimeUtil.Instance.GetServerTime() >= (double)cacheTaskOpen)
		{
			return true;
		}
		return GetActivityData().IsTaskReward();
	}

	public bool CheckTaskRedDot(int taskTabIndex)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Invalid comparison between Unknown and I4
		if (CheckTaskExtraRedDot(taskTabIndex))
		{
			return true;
		}
		foreach (int item in GetTaskListById(taskTabIndex))
		{
			if ((int)GetTaskById(item).Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	private bool CheckTaskExtraRedDot(int taskTabIndex)
	{
		if (taskTabIndex == 4)
		{
			return GetActivityData()?.GetFirstCheckRedDotState(EPermanentRogueSaveFlag.NewTaskCheck) ?? false;
		}
		return false;
	}

	private int TaskStateSwitch(ActivityTaskState a)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0002: Invalid comparison between Unknown and I4
		//IL_0004: Unknown result type (might be due to invalid IL or missing references)
		//IL_0006: Invalid comparison between Unknown and I4
		if ((int)a != 1)
		{
			if ((int)a == 2)
			{
				return 2;
			}
			return 1;
		}
		return 0;
	}

	public int SortTaskData(RogueTaskData a, RogueTaskData b)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (a.Status == b.Status)
		{
			return a.Id - b.Id;
		}
		return TaskStateSwitch(a.Status) - TaskStateSwitch(b.Status);
	}

	public List<int> GetTaskRoleList()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRogueResTaskThemeById.GetConfig(GetActivityData().GetTaskThemeId(), true);
		if (!config.HasValue)
		{
			return new List<int>();
		}
		RogueResTaskTheme value = config.Value;
		return new List<int>(value.RoleImageIter());
	}

	public long GetCacheTaskOpen()
	{
		ServerStorageUtil.OverrideLocalNumberToServerLong(ELocalStoragePlayerKey.RogueResTaskOpen, (EClientStorageSystemIdType)80);
		long valueOrDefault = (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)80) as ServerStorageLong).Get().GetValueOrDefault();
		if (valueOrDefault == 0L)
		{
			return -1L;
		}
		return valueOrDefault;
	}

	public void SetCacheTaskOpen()
	{
		long value = MathUtils.Instance.LongToNumber(GetTaskEndTime());
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)80) as ServerStorageLong).Set(value);
	}

	private bool CanOpenTaskView(EUiViewName viewName, object param)
	{
		return !Instance.GetTaskIsEnd();
	}

	public int? GetCacheDungeonNewest(int seasonId)
	{
		ServerStorageUtil.OverrideLocalMapToServerMap(ELocalStoragePlayerKey.RogueResDungeonNewest, (EClientStorageSystemIdType)77);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)77) as ServerStorageMap).Get(seasonId);
	}

	public void SetCacheDungeonNewest(int seasonId)
	{
		ServerStorageMap obj = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)77) as ServerStorageMap;
		int latestDungeon = GetLatestDungeon(seasonId);
		obj.Set(seasonId, latestDungeon);
	}

	public bool CheckDungeonRedDot(int seasonId)
	{
		int? cacheDungeonNewest = GetCacheDungeonNewest(seasonId);
		if (!cacheDungeonNewest.HasValue)
		{
			return true;
		}
		int latestDungeon = GetLatestDungeon(seasonId);
		return cacheDungeonNewest != latestDungeon;
	}

	public int GetLatestDungeon(int seasonId)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRogueResThemeById.GetConfig(seasonId, true);
		int result = 0;
		RogueResTheme value = config.Value;
		int[] instsArray = value.GetInstsArray();
		foreach (int num in instsArray)
		{
			if (InstanceDungeonEntranceModel.Instance.CheckInstanceUnlock(num))
			{
				result = num;
				if (!ExchangeRewardModel.Instance.IsFinishInstance(num))
				{
					return num;
				}
			}
		}
		return result;
	}

	public ERogueResInstState GetInstDungeonState(int instId)
	{
		int instDungeonEndingReachedCount = GetInstDungeonEndingReachedCount(instId);
		int num = 0;
		if (InstEndingMap.TryGetValue(instId, out HashSet<int> value))
		{
			num = value.Count;
		}
		if (num == 0)
		{
			Log.Instance.Error((ELogModule)221, (ELogAuthor)78, "副本未配置结局数据！", new ReadOnlySpan<(string, object)>(("instId", (object)instId)));
			return ERogueResInstState.Lock;
		}
		if (instDungeonEndingReachedCount == num)
		{
			return ERogueResInstState.Finished;
		}
		if (!InstanceDungeonEntranceModel.Instance.CheckInstanceUnlock(instId))
		{
			return ERogueResInstState.Lock;
		}
		return ERogueResInstState.Unlock;
	}

	public int GetInstDungeonEndingTotalCount(int instId)
	{
		return InstEndingMap[instId].Count;
	}

	public int GetInstDungeonEndingReachedCount(int instId)
	{
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (!InstEndingMap.ContainsKey(instId))
		{
			foreach (RogueResEnd config in ConfigRogueResEndAll.GetConfigList(true))
			{
				RogueResEnd current = config;
				int instId2 = current.InstId;
				if (!InstEndingMap.ContainsKey(instId2))
				{
					InstEndingMap[instId2] = new HashSet<int>();
				}
				InstEndingMap[instId2].Add(current.Id);
			}
		}
		int num = 0;
		ActivityPermanentRogueData activityData = GetActivityData();
		RogueResDungeonConfig value = ConfigRogueResDungeonConfigById.GetConfig(instId, true).Value;
		int seasonId = value.SeasonId;
		if (!InstEndingMap.ContainsKey(instId))
		{
			Log.Instance.Error((ELogModule)221, (ELogAuthor)78, "未找到副本相关结局", new ReadOnlySpan<(string, object)>(("InstId", (object)instId)));
			return 0;
		}
		foreach (int item in InstEndingMap[instId])
		{
			num += (activityData.GetEndingReachedById(seasonId, item) ? 1 : 0);
		}
		return num;
	}

	public int GetLatestDungeonIndex(int seasonId)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		RogueResTheme value = ConfigRogueResThemeById.GetConfig(seasonId, true).Value;
		List<int> list = new List<int>(value.GetInstsArray());
		int latestDungeon = GetLatestDungeon(seasonId);
		return list.IndexOf(latestDungeon);
	}

	public int GetSkillTreeLevel(int seasonId)
	{
		MapField<int, int> talentSkillDict = GetActivityData().GetSeasonDataById(seasonId).TalentSkillDict;
		int num = 0;
		foreach (int key in talentSkillDict.Keys)
		{
			num += ((talentSkillDict[key] > 0) ? talentSkillDict[key] : 0);
		}
		return num;
	}

	public IDictionary<int, int> GetSkillDict(int seasonId)
	{
		return new Dictionary<int, int>((IDictionary<int, int>)GetActivityData().GetSeasonDataById(seasonId).TalentSkillDict);
	}

	public int GetSkillLevelById(int talentId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		ActivityPermanentRogueData activityData = GetActivityData();
		RogueResTalentTree value = ConfigRogueResTalentTreeById.GetConfig(talentId, true).Value;
		return activityData.GetSeasonDataById(value.SeasonId).TalentSkillDict[talentId];
	}

	public int GetNextCanUnlockSkillId(int seasonId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		MapField<int, int> talentSkillDict = GetActivityData().GetSeasonDataById(seasonId).TalentSkillDict;
		Nullable config = ConfigRogueResThemeById.GetConfig(seasonId, true);
		RogueResTheme value = config.Value;
		int currency = GetCurrency(value.SkillItem);
		foreach (int key in talentSkillDict.Keys)
		{
			if (talentSkillDict[key] == 0)
			{
				num = key;
				RogueResTalentTree value2 = ConfigRogueResTalentTreeById.GetConfig(num, true).Value;
				if (value2.Consule(0) <= currency)
				{
					return num;
				}
			}
			if (num == 0)
			{
				num = key;
			}
		}
		return num;
	}

	public bool GetCacheSkillTreeOpen(int seasonId)
	{
		ServerStorageUtil.OverrideLocalSetToServerSet(ELocalStoragePlayerKey.RogueResSkillTreeOpen, (EClientStorageSystemIdType)78);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)78) as ServerStorageSet).Has(seasonId);
	}

	public void SetCacheSkillTreeOpen(int seasonId)
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)78) as ServerStorageSet).Add(seasonId);
	}

	public bool CheckSkillTreeRedDot(int seasonId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		if (seasonId == 0)
		{
			return false;
		}
		if (!GetCacheSkillTreeOpen(seasonId))
		{
			return true;
		}
		Nullable config = ConfigRogueResThemeById.GetConfig(seasonId, true);
		if (!config.HasValue)
		{
			return false;
		}
		RogueResTheme value = config.Value;
		int currency = GetCurrency(value.SkillItem);
		MapField<int, int> talentSkillDict = GetActivityData().GetSeasonDataById(seasonId).TalentSkillDict;
		foreach (int key in talentSkillDict.Keys)
		{
			int num = talentSkillDict[key];
			if (num == 0)
			{
				RogueResTalentTree value2 = ConfigRogueResTalentTreeById.GetConfig(key, true).Value;
				if (value2.Consule(num) <= currency)
				{
					return true;
				}
			}
		}
		return false;
	}

	public void UpdateSkillTreeUnlockState(int skillId)
	{
		GetActivityData().UpgradeSkill(skillId, 0);
		EventSystem.Instance.Emit(EEventName.RogueResTalentLevelUp, skillId);
	}

	public int[] GetShopCount(int seasonId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		int[] array = new int[2]
		{
			GetTotalShopItem(seasonId),
			0
		};
		Nullable config = ConfigRogueResThemeById.GetConfig(seasonId, true);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			RogueResTheme valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.PointItemMax;
		}
		array[1] = num;
		return array;
	}

	public bool HasShopGoodsSoldOut(int seasonId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRogueResThemeById.GetConfig(seasonId, true);
		if (!config.HasValue)
		{
			return true;
		}
		PayShopModel instance = PayShopModel.Instance;
		RogueResTheme value = config.Value;
		foreach (PayShopGoods payShopTabDatum in instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)value.ShopId))
		{
			PayShopGoodsData goodsData = payShopTabDatum.GetGoodsData();
			if (goodsData != null && goodsData.HasBuyLimit() && goodsData.GetRemainingCount() != 0)
			{
				return false;
			}
		}
		return true;
	}

	public bool CheckShopRedDot(int seasonId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (seasonId == 0)
		{
			return false;
		}
		Nullable config = ConfigRogueResThemeById.GetConfig(seasonId, true);
		if (!config.HasValue)
		{
			return false;
		}
		PayShopModel instance = PayShopModel.Instance;
		RogueResTheme value = config.Value;
		List<PayShopGoods> payShopTabData = instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)value.ShopId);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (PayShopGoods item in payShopTabData)
		{
			PayShopGoodsData goodsData = item.GetGoodsData();
			if (goodsData.GetIfCanBuy())
			{
				list2.Add(goodsData.Id);
			}
			list.Add(goodsData.Id);
		}
		list.Sort((int a, int b) => a - b);
		if (!GetCacheShopNewGoods(seasonId, string.Join(",", list)))
		{
			return true;
		}
		list2.Sort((int a, int b) => a - b);
		return !GetCacheShopOpen(seasonId, string.Join(",", list2));
	}

	public void RefreshShopRedDot(int seasonId)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigRogueResThemeById.GetConfig(seasonId, true);
		PayShopModel instance = PayShopModel.Instance;
		RogueResTheme value = config.Value;
		List<PayShopGoods> payShopTabData = instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)value.ShopId);
		List<int> list = new List<int>();
		List<int> list2 = new List<int>();
		foreach (PayShopGoods item in payShopTabData)
		{
			PayShopGoodsData goodsData = item.GetGoodsData();
			if (goodsData.GetIfCanBuy())
			{
				list2.Add(goodsData.Id);
			}
			list.Add(goodsData.Id);
		}
		list.Sort((int a, int b) => a - b);
		list2.Sort((int a, int b) => a - b);
		SetCacheShopOpen(seasonId, string.Join(",", list2));
		SetCacheShopNewGoods(seasonId, string.Join(",", list));
		EventSystem.Instance.Emit(EEventName.PermanentRogueSeasonRedDotUpdate, seasonId);
	}

	public void UpdateTotalShopItem(int season, int count)
	{
		GetActivityData().UpdateTotalShopItem(season, count);
	}

	public int GetTotalShopItem(int season)
	{
		return GetActivityData().GetTotalShopItem(season);
	}

	public bool GetCacheShopOpen(int season, string shopData)
	{
		ServerStorageUtil.OverrideLocalStringMapToServerHashMap(ELocalStoragePlayerKey.RogueResShopRefresh, (EClientStorageSystemIdType)106);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)106) as ServerStorageMap).Get(season).GetValueOrDefault() == UGASBPLibrary.FnvHash(shopData);
	}

	public void SetCacheShopOpen(int season, string shopData)
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)106) as ServerStorageMap).Set(season, UGASBPLibrary.FnvHash(shopData));
	}

	public bool GetCacheShopNewGoods(int season, string shopData)
	{
		ServerStorageUtil.OverrideLocalStringMapToServerHashMap(ELocalStoragePlayerKey.RogueResShopNewGoods, (EClientStorageSystemIdType)107);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)107) as ServerStorageMap).Get(season).GetValueOrDefault() == UGASBPLibrary.FnvHash(shopData);
	}

	public void SetCacheShopNewGoods(int season, string shopData)
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)107) as ServerStorageMap).Set(season, UGASBPLibrary.FnvHash(shopData));
	}

	public void SetEndingAwardData(int taskId)
	{
		GetActivityData().UpdateEndingAward(taskId);
	}

	public IActivityRewardViewData GetEndingAwardViewData(int seasonId)
	{
		List<IActivityRewardData> list = new List<IActivityRewardData>(GetEndingAwardList(seasonId));
		list.Sort((IActivityRewardData a, IActivityRewardData b) =>
		{
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_002a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			//IL_0047: Unknown result type (might be due to invalid IL or missing references)
			if (a.RewardState == b.RewardState)
			{
				RogueResEndAward value = ConfigRogueResEndAwardById.GetConfig(a.Id.Value, true).Value;
				RogueResEndAward value2 = ConfigRogueResEndAwardById.GetConfig(b.Id.Value, true).Value;
				return value.Index - value2.Index;
			}
			return stateSwitch(a.RewardState) - stateSwitch(b.RewardState);
		});
		ActivityRewardDataPage item = new ActivityRewardDataPage
		{
			DataList = list,
			TabName = ConfigMultiTextLang.GetLocalTextNew("Rogue_End_S1_Task_Title", (string)null),
			TabTips = " "
		};
		return new ActivityRewardViewData
		{
			DataPageList = new List<IActivityRewardDataPage> { item },
			Source = EActivityRewardSource.Collection
		};
		static int stateSwitch(EActivityRewardState a)
		{
			return a switch
			{
				EActivityRewardState.Claimed => 2, 
				EActivityRewardState.Enable => 0, 
				_ => 1, 
			};
		}
	}

	public List<IActivityRewardData> GetEndingAwardList(int seasonId)
	{
		return GetActivityData().GetEndingAwardList(seasonId);
	}

	public int[] GetEndingAwardCount(int seasonId)
	{
		List<IActivityRewardData> endingAwardList = GetEndingAwardList(seasonId);
		int[] array = new int[2]
		{
			0,
			endingAwardList?.Count ?? 0
		};
		if (endingAwardList != null)
		{
			foreach (IActivityRewardData item in endingAwardList)
			{
				array[0] += ((item.RewardState != EActivityRewardState.Disabled) ? 1 : 0);
			}
		}
		return array;
	}

	public bool CheckEndingAwardRedDot(int seasonId)
	{
		List<IActivityRewardData> endingAwardList = GetEndingAwardList(seasonId);
		if (endingAwardList != null)
		{
			foreach (IActivityRewardData item in endingAwardList)
			{
				if (item.RewardState == EActivityRewardState.Enable)
				{
					return true;
				}
			}
		}
		return false;
	}

	public int[] GetEndingCount(int seasonId)
	{
		ActivityPermanentRogueData activityData = GetActivityData();
		int[] array = new int[2];
		List<int> endingListBySeasonId = GetEndingListBySeasonId(seasonId);
		array[1] = endingListBySeasonId.Count;
		foreach (int item in endingListBySeasonId)
		{
			array[0] += (activityData.GetEndingReachedById(seasonId, item) ? 1 : 0);
		}
		return array;
	}

	public void SetEndingMainSelectedIndex(int id)
	{
		CurEndingSelectedIndex = id;
	}

	public int GetEndingMainSelectedIndex()
	{
		return CurEndingSelectedIndex;
	}

	public List<int> GetEndingListBySeasonId(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RogueResEnd> configList = ConfigRogueResEndAll.GetConfigList(true);
		List<int> list = new List<int>();
		foreach (RogueResEnd item in configList)
		{
			RogueResEnd current = item;
			if (current.SeasonId == id)
			{
				list.Add(current.Id);
			}
		}
		return list;
	}

	public bool GetEndingIsUnlock(int id)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		RogueResEnd value = ConfigRogueResEndById.GetConfig(id, true).Value;
		int seasonId = value.SeasonId;
		return GetActivityData().GetEndingReachedById(seasonId, id);
	}

	public bool GetCacheEndingOpen(int ending)
	{
		ServerStorageUtil.OverrideLocalSetToServerSet(ELocalStoragePlayerKey.RogueResEndingOpen, (EClientStorageSystemIdType)79);
		return (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)79) as ServerStorageSet).Has(ending);
	}

	public void SetCacheEndingOpen(int ending)
	{
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)79) as ServerStorageSet).Add(ending);
		EventSystem.Instance.Emit(EEventName.RogueResEndingRedDotUpdate);
	}

	public List<int> GetTrailRole(int season, ERogueResTrialType type)
	{
		RogueResSeasonData seasonDataById = GetActivityData().GetSeasonDataById(season);
		if (type == ERogueResTrialType.Static)
		{
			if (((seasonDataById != null) ? seasonDataById.StaticTrialRoles : null) == null)
			{
				return new List<int>();
			}
			return new List<int>((IEnumerable<int>)seasonDataById.StaticTrialRoles);
		}
		if (((seasonDataById != null) ? seasonDataById.DynamicTrialRoles : null) == null)
		{
			return new List<int>();
		}
		return new List<int>((IEnumerable<int>)seasonDataById.DynamicTrialRoles);
	}

	public string GetTrailRemainTime(int season)
	{
		RogueResSeasonData seasonDataById = GetActivityData().GetSeasonDataById(season);
		long endTime = MathUtils.Instance.LongToNumber(seasonDataById.EndTime);
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("ActivityRemainingTime", (string)null);
		return ActivityModel.Instance.GetRemainTimeText(endTime, localTextNew);
	}

	public long GetTrailEndTime(int season)
	{
		return GetActivityData().GetSeasonDataById(season).EndTime;
	}

	public long GetCacheTrailOpen(int season)
	{
		TryOverrideTrialOpenToServerStorage();
		int? num = (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)81) as ServerStorageMap).Get(season);
		if (!num.HasValue)
		{
			return -1L;
		}
		return (long)num.Value * (long)TimeUtil.Instance.InverseMillisecond;
	}

	private void TryOverrideTrialOpenToServerStorage()
	{
		if (HasOverrideTrialOpenServerStorage)
		{
			return;
		}
		HasOverrideTrialOpenServerStorage = true;
		Dictionary<int, long> player = LocalStorage.GetPlayer<Dictionary<int, long>>(ELocalStoragePlayerKey.RogueResTrialOpen);
		if (player == null)
		{
			return;
		}
		ServerStorageMap serverStorageMap = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)81) as ServerStorageMap;
		foreach (var (key, num3) in player)
		{
			if (!serverStorageMap.Has(key))
			{
				serverStorageMap.Set(key, (int)(num3 / TimeUtil.Instance.InverseMillisecond));
			}
		}
	}

	public void SetCacheTrailOpen(int season)
	{
		int value = (int)(GetActivityData().GetSeasonDataById(season).EndTime / TimeUtil.Instance.InverseMillisecond);
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)81) as ServerStorageMap).Set(season, value);
	}

	public bool CheckTrialRedDot(int season)
	{
		double serverTime = TimeUtil.Instance.GetServerTime();
		long cacheTrailOpen = GetCacheTrailOpen(season);
		return serverTime >= (double)cacheTrailOpen;
	}

	public static ActivityPermanentRogueModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new ActivityPermanentRogueModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityPermanentRogueModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
