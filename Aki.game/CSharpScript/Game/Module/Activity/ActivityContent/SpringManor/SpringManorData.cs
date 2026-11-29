using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;

public class SpringManorData : ActivityBaseData
{
	private readonly Dictionary<int, SpringSkipEntry> SkipEntryMap = new Dictionary<int, SpringSkipEntry>();

	private readonly HashSet<int> ScoreRewardClaimedSet = new HashSet<int>();

	private int MilestoneItemId;

	private readonly Dictionary<int, ActivitySpringManorTaskData> RewardTaskMap = new Dictionary<int, ActivitySpringManorTaskData>();

	private int CurrentAtmosphere;

	private int AtmosphereLevel;

	private readonly HashSet<int> ClaimedLevelRewardSet = new HashSet<int>();

	private readonly HashSet<ESpringFunctionType> UnlockedFunctionSet = new HashSet<ESpringFunctionType>();

	private readonly Dictionary<int, IGuessJokerLevelInfo> GuessJokerGameDataMap = new Dictionary<int, IGuessJokerLevelInfo>();

	private readonly Dictionary<int, IDrinksMixRoleInfo> DrinksRoleDataMap = new Dictionary<int, IDrinksMixRoleInfo>();

	private readonly Dictionary<int, BookItemInfo> BookItemMap = new Dictionary<int, BookItemInfo>();

	private readonly List<int>? BrochureUnlockIds = new List<int>();

	protected override void PhraseEx(ActivityData data)
	{
		SpringManorModel.Instance?.SetActivityId(Id);
		SpringFestivalActivityInfo springFestivalActivityInfo = data.SpringFestivalActivityInfo;
		if (springFestivalActivityInfo != null)
		{
			ParseAtmosphere(springFestivalActivityInfo);
			ParseSkipEntryList(springFestivalActivityInfo.SpringSkipEntries);
			ParseUnlockedFunctionIdList(springFestivalActivityInfo.SpringFunctionIds);
			ParseRewardTaskInfo(springFestivalActivityInfo.ConditionTasks);
			ParseRewardScoreIdList(springFestivalActivityInfo.RewardScoreIds);
			ParseGuessJokerGameData(springFestivalActivityInfo.JokerLevelInfos);
			ParseDrinksGameData(springFestivalActivityInfo.DrinkMixData);
			int mapIdByActivityId = SpringManorConfig.Instance.GetMapIdByActivityId(Id);
			FurnitureController.Instance.UpdateData(Id, mapIdByActivityId, NoLinq.ToArray<AreaInfo>((IEnumerable<AreaInfo>)springFestivalActivityInfo.AreaInfos), NoLinq.ToArray<int>((IEnumerable<int>)springFestivalActivityInfo.UnlockFurnitures));
			ParseBrochureInfos(springFestivalActivityInfo.OneBrochureInfos);
		}
	}

	public void ParseSkipEntryList(RepeatedField<SpringSkipEntry> skipEntryList)
	{
		SkipEntryMap.Clear();
		foreach (SpringSkipEntry skipEntry in skipEntryList)
		{
			SkipEntryMap.Add(skipEntry.Id, skipEntry);
		}
	}

	public void OnSkipEntryUpdateNotify(SpringSkipEntry skipEntry)
	{
		if (SkipEntryMap.ContainsKey(skipEntry.Id))
		{
			SkipEntryMap[skipEntry.Id] = skipEntry;
		}
		else
		{
			SkipEntryMap.Add(skipEntry.Id, skipEntry);
		}
	}

	public bool IsSkipEntryUnLock(int skipEntryId)
	{
		if (SkipEntryMap.TryGetValue(skipEntryId, out SpringSkipEntry value))
		{
			if (value == null)
			{
				return true;
			}
			return value.UnLock;
		}
		return true;
	}

	public bool IsSkipEntryFinish(int skipEntryId)
	{
		if (SkipEntryMap.TryGetValue(skipEntryId, out SpringSkipEntry value))
		{
			if (value == null)
			{
				return false;
			}
			return value.Finish;
		}
		return false;
	}

	private void ParseRewardScoreIdList(RepeatedField<int> rewardScoreIds)
	{
		foreach (int rewardScoreId in rewardScoreIds)
		{
			ScoreRewardClaimedSet.Add(rewardScoreId);
		}
	}

	public void OnScoreRewardClaimed(List<int> scoreRewardIdList)
	{
		foreach (int scoreRewardId in scoreRewardIdList)
		{
			ScoreRewardClaimedSet.Add(scoreRewardId);
		}
	}

	public int GetCurrentMilestone()
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		if (MilestoneItemId == 0)
		{
			SpringFestival activityConfig = SpringManorModel.Instance.GetActivityConfig();
			MilestoneItemId = activityConfig.ScoreItemId;
		}
		return InventoryModel.Instance.GetItemCountByConfigId(MilestoneItemId);
	}

	public bool IsScoreRewardReceived(int scoreRewardId)
	{
		return ScoreRewardClaimedSet.Contains(scoreRewardId);
	}

	public bool IsScoreRewardCanReceived(int scoreRewardId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		if (IsScoreRewardReceived(scoreRewardId))
		{
			return false;
		}
		Nullable scoreRewardConfigById = SpringManorConfig.Instance.GetScoreRewardConfigById(scoreRewardId);
		int currentMilestone = GetCurrentMilestone();
		SpringFestivalScoreReward value = scoreRewardConfigById.Value;
		return currentMilestone >= value.Score;
	}

	public List<int> GetCanClaimedScoreRewardList()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (SpringFestivalScoreReward item in SpringManorConfig.Instance.GetScoreRewardConfigListByActivityId(Id))
		{
			SpringFestivalScoreReward current = item;
			if (IsScoreRewardCanReceived(current.Id))
			{
				list.Add(current.Id);
			}
		}
		return list;
	}

	public bool HasAnyScoreRewardCanClaim()
	{
		return GetCanClaimedScoreRewardList().Count > 0;
	}

	private void ParseRewardTaskInfo(RepeatedField<ConditionTask> rewardTaskInfo)
	{
		RewardTaskMap.Clear();
		foreach (ConditionTask item in rewardTaskInfo)
		{
			ActivitySpringManorTaskData activitySpringManorTaskData = new ActivitySpringManorTaskData();
			activitySpringManorTaskData.Refresh(item);
			if (RewardTaskMap.ContainsKey(activitySpringManorTaskData.Id))
			{
				RewardTaskMap[activitySpringManorTaskData.Id] = activitySpringManorTaskData;
			}
			else
			{
				RewardTaskMap.Add(activitySpringManorTaskData.Id, activitySpringManorTaskData);
			}
		}
	}

	public void OnTaskUpdateNotify(ConditionTask conditionTask)
	{
		ActivitySpringManorTaskData rewardTaskData = GetRewardTaskData(conditionTask.Id);
		if (rewardTaskData != null)
		{
			rewardTaskData.Refresh(conditionTask);
			return;
		}
		ActivitySpringManorTaskData activitySpringManorTaskData = new ActivitySpringManorTaskData();
		activitySpringManorTaskData.Refresh(conditionTask);
		RewardTaskMap.Add(activitySpringManorTaskData.Id, activitySpringManorTaskData);
	}

	public void OnRewardTaskClaimed(List<int> claimedTaskIdList)
	{
		foreach (int claimedTaskId in claimedTaskIdList)
		{
			ActivitySpringManorTaskData rewardTaskData = GetRewardTaskData(claimedTaskId);
			if (rewardTaskData != null)
			{
				rewardTaskData.Status = EActivityTaskState.FinishedAndClaimed;
			}
		}
	}

	public ActivitySpringManorTaskData? GetRewardTaskData(int taskId)
	{
		if (RewardTaskMap.TryGetValue(taskId, out ActivitySpringManorTaskData value))
		{
			return value;
		}
		return null;
	}

	public bool IsTaskCanClaim(int taskId)
	{
		if (!RewardTaskMap.TryGetValue(taskId, out ActivitySpringManorTaskData value))
		{
			return false;
		}
		return value.Status == EActivityTaskState.FinishedAndUnclaimed;
	}

	public List<int> GetTabCanClaimableTaskId(int tabId)
	{
		List<int> rewardTaskListByTabId = GetRewardTaskListByTabId(tabId);
		List<int> list = new List<int>();
		foreach (int item in rewardTaskListByTabId)
		{
			if (IsTaskCanClaim(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public bool IsTabHasAnyClaimable(int tabId)
	{
		foreach (int item in GetRewardTaskListByTabId(tabId))
		{
			if (IsTaskCanClaim(item))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasAnyClaimable()
	{
		foreach (int rewardTaskTab in SpringManorModel.Instance.GetRewardTaskTabList())
		{
			if (IsTabHasAnyClaimable(rewardTaskTab))
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetRewardTaskListByTabId(int tabId)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ActivitySpringManorTaskData> item in RewardTaskMap)
		{
			ActivitySpringManorTaskData value = item.Value;
			Nullable rewardTaskConfigById = SpringManorConfig.Instance.GetRewardTaskConfigById(value.Id);
			if (rewardTaskConfigById.HasValue)
			{
				SpringFestivalReward value2 = rewardTaskConfigById.Value;
				if (value2.TabId == tabId)
				{
					list.Add(value.Id);
				}
			}
		}
		return list;
	}

	public int GetTotalRewardTaskProgress()
	{
		int num = 0;
		foreach (int rewardTaskTab in SpringManorModel.Instance.GetRewardTaskTabList())
		{
			List<int> rewardTaskListByTabId = GetRewardTaskListByTabId(rewardTaskTab);
			num += rewardTaskListByTabId.Count;
		}
		return num;
	}

	public int GetCurrentRewardTaskProgress()
	{
		int num = 0;
		foreach (int rewardTaskTab in SpringManorModel.Instance.GetRewardTaskTabList())
		{
			foreach (int item in GetRewardTaskListByTabId(rewardTaskTab))
			{
				ActivitySpringManorTaskData rewardTaskData = GetRewardTaskData(item);
				if (rewardTaskData != null && rewardTaskData.Status == EActivityTaskState.FinishedAndClaimed)
				{
					num++;
				}
			}
		}
		return num;
	}

	public int GetAtmosphere()
	{
		return CurrentAtmosphere;
	}

	public int GetAtmosphereLevel()
	{
		return AtmosphereLevel;
	}

	public void OnAtmosphereUpdateNotify(int newAtmosphere, int newLevel)
	{
		CurrentAtmosphere = newAtmosphere;
		if (newLevel > AtmosphereLevel)
		{
			AtmosphereLevel = newLevel;
		}
	}

	private void ParseAtmosphere(SpringFestivalActivityInfo activityData)
	{
		foreach (int rewardLevelId in activityData.RewardLevelIds)
		{
			ClaimedLevelRewardSet.Add(rewardLevelId);
		}
		AtmosphereLevel = activityData.AtmosphereLevel;
		CurrentAtmosphere = activityData.Atmosphere;
	}

	public void OnAtmosphereLevelRewardUpdateNotify(List<int> levelIdList)
	{
		foreach (int levelId in levelIdList)
		{
			ClaimedLevelRewardSet.Add(levelId);
		}
	}

	public bool IsLevelRewardClaimed(int level)
	{
		return ClaimedLevelRewardSet.Contains(level);
	}

	public bool IsLevelCanReceive(int level)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		if (IsLevelRewardClaimed(level))
		{
			return false;
		}
		Nullable levelConfig = SpringManorModel.Instance.GetLevelConfig(level);
		int? num;
		if (!levelConfig.HasValue)
		{
			num = null;
		}
		else
		{
			AtmosphereLevel valueOrDefault = levelConfig.GetValueOrDefault();
			num = valueOrDefault.DropId;
		}
		int? num2 = num;
		if (!num2.HasValue || num2 == 0)
		{
			return false;
		}
		return level <= GetAtmosphereLevel();
	}

	public bool HasAnyLevelCanReceive()
	{
		int maxLevel = SpringManorModel.Instance.GetMaxLevel();
		for (int i = 1; i <= maxLevel; i++)
		{
			if (IsLevelCanReceive(i))
			{
				return true;
			}
		}
		return false;
	}

	private void ParseUnlockedFunctionIdList(RepeatedField<int> unlockedFunctionIdList)
	{
		UnlockedFunctionSet.Clear();
		foreach (int unlockedFunctionId in unlockedFunctionIdList)
		{
			UnlockedFunctionSet.Add((ESpringFunctionType)unlockedFunctionId);
		}
	}

	public void OnFunctionUpdateNotify(int functionId)
	{
		UnlockedFunctionSet.Add((ESpringFunctionType)functionId);
	}

	public bool IsFunctionUnlocked(ESpringFunctionType functionType)
	{
		if (functionType == ESpringFunctionType.Gameplay)
		{
			return HasAnyGameUnlocked();
		}
		return UnlockedFunctionSet.Contains(functionType);
	}

	public bool HasAnyGameUnlocked()
	{
		foreach (ESpringFunctionType gameType in SpringManorDefine.gameTypeList)
		{
			if (IsFunctionUnlocked(gameType))
			{
				return true;
			}
		}
		return false;
	}

	public void ParseGuessJokerGameData(RepeatedField<GuessJokerLevelInfo> guessJokerGameData)
	{
		GuessJokerGameDataMap.Clear();
		foreach (GuessJokerLevelInfo guessJokerGameDatum in guessJokerGameData)
		{
			GuessJokerLevelInfo value = new GuessJokerLevelInfo
			{
				LevelId = guessJokerGameDatum.LevelId,
				Unlock = guessJokerGameDatum.UnLock,
				FirstPass = guessJokerGameDatum.LevelPass,
				RewardGet = guessJokerGameDatum.RewardGet,
				PlayerWin = guessJokerGameDatum.PlayerWin
			};
			if (GuessJokerGameDataMap.ContainsKey(guessJokerGameDatum.LevelId))
			{
				GuessJokerGameDataMap[guessJokerGameDatum.LevelId] = value;
			}
			else
			{
				GuessJokerGameDataMap.Add(guessJokerGameDatum.LevelId, value);
			}
		}
		EventSystem.Instance.Emit(EEventName.OnGuessJokerRedDotNotify);
	}

	public void UpdateGuessJokerGameData(RepeatedField<GuessJokerLevelInfo> data)
	{
		bool flag = false;
		bool flag2 = false;
		foreach (GuessJokerLevelInfo datum in data)
		{
			if (GuessJokerGameDataMap.TryGetValue(datum.LevelId, out IGuessJokerLevelInfo value))
			{
				if (!value.Unlock && datum.UnLock)
				{
					flag = true;
				}
				if (!value.FirstPass && datum.LevelPass && !datum.RewardGet)
				{
					flag2 = true;
					HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.GuessJokerFirstFinishAnim) ?? new HashSet<int>();
					hashSet.Add(datum.LevelId);
					LocalStorage.SetPlayer(ELocalStoragePlayerKey.GuessJokerFirstFinishAnim, hashSet);
				}
				value.Unlock = datum.UnLock;
				value.RewardGet = datum.RewardGet;
				value.FirstPass = datum.LevelPass;
				value.PlayerWin = datum.PlayerWin;
			}
			else
			{
				Log.Instance.Error((ELogModule)325, (ELogAuthor)79, $"UpdateGuessJokerGameData.{datum.LevelId}失败，因为：数据不存在", default(ReadOnlySpan<(string, object)>));
			}
		}
		if (flag | flag2)
		{
			EventSystem.Instance.Emit(EEventName.OnGuessJokerRedDotNotify);
		}
	}

	public IGuessJokerLevelInfo? GetGuessJokerGameData(int levelId)
	{
		if (GuessJokerGameDataMap.TryGetValue(levelId, out IGuessJokerLevelInfo value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)325, (ELogAuthor)79, $"GetGuessJokerGameData.{levelId}失败，因为：数据不存在", default(ReadOnlySpan<(string, object)>));
		return null;
	}

	public int GetGuessJokerCurrentProgress()
	{
		int num = 0;
		foreach (KeyValuePair<int, IGuessJokerLevelInfo> item in GuessJokerGameDataMap)
		{
			if (item.Value.RewardGet)
			{
				num++;
			}
		}
		return num;
	}

	public int GetGuessJokerTotalProgress()
	{
		return GuessJokerGameDataMap.Count;
	}

	public void UpdateLevelGetReward(int levelId)
	{
		IGuessJokerLevelInfo guessJokerGameData = GetGuessJokerGameData(levelId);
		if (guessJokerGameData != null)
		{
			guessJokerGameData.RewardGet = true;
			EventSystem.Instance.Emit(EEventName.OnGuessJokerRedDotNotify);
		}
	}

	private void ParseDrinksGameData(DrinkMixData? data)
	{
		if (data == null)
		{
			return;
		}
		foreach (DrinkMixRole item in data.RoleLevelInfo)
		{
			DrinksMixRoleInfo value = new DrinksMixRoleInfo
			{
				RoleId = item.RoleId,
				FirstPass = item.FirstPass,
				MaxLike = item.MaxLike,
				RewardGet = item.RewardGet
			};
			if (DrinksRoleDataMap.ContainsKey(item.RoleId))
			{
				DrinksRoleDataMap[item.RoleId] = value;
			}
			else
			{
				DrinksRoleDataMap.Add(item.RoleId, value);
			}
		}
		EventSystem.Instance.Emit(EEventName.OnDrinksUnlockClickedNotify);
	}

	public int GetDrinksCurrentProgress()
	{
		int num = 0;
		foreach (KeyValuePair<int, IDrinksMixRoleInfo> item in DrinksRoleDataMap)
		{
			if (item.Value.RewardGet)
			{
				num++;
			}
		}
		return num;
	}

	public int GetDrinksTotalProgress()
	{
		return DrinksConfig.Instance.GetAllInvite().Count;
	}

	public Dictionary<int, IDrinksMixRoleInfo> GetDrinksProgressMap()
	{
		return DrinksRoleDataMap;
	}

	public void ParseBrochureInfos(RepeatedField<OneBrochureInfo> data)
	{
		InitTargetTypeBookItemData(EBrochureType.Character);
		InitTargetTypeBookItemData(EBrochureType.EasterEggBook);
		InitTargetTypeBookItemData(EBrochureType.Brochure);
		if (data == null)
		{
			return;
		}
		foreach (OneBrochureInfo datum in data)
		{
			int brochureId = datum.BrochureId;
			BrochureUnlockIds?.Add(brochureId);
			foreach (BookItemInfo bookItemInfo in datum.BookItemInfos)
			{
				if (BookItemMap.ContainsKey(bookItemInfo.BookItemId))
				{
					BookItemMap[bookItemInfo.BookItemId] = bookItemInfo;
				}
				else
				{
					BookItemMap.Add(bookItemInfo.BookItemId, bookItemInfo);
				}
			}
		}
		EventSystem.Instance.Emit(EEventName.OnBrochureBookItemStateUpdate);
	}

	public void InitTargetTypeBookItemData(EBrochureType brochureType)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Expected Obj, but got Unknown
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBrochureByActivityAndType(Id, brochureType);
		if (!val.HasValue)
		{
			return;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			Brochure value = val.Value;
			if (num2 < value.BookItemIdsLength)
			{
				value = val.Value;
				int num3 = value.BookItemIds(num);
				BookItemInfo value2 = new BookItemInfo
				{
					BookItemId = num3,
					BookItemState = (BookItemState)0
				};
				if (BookItemMap.ContainsKey(num3))
				{
					BookItemMap[num3] = value2;
				}
				else
				{
					BookItemMap.Add(num3, value2);
				}
				num++;
				continue;
			}
			break;
		}
	}

	public void AddUnlockBrochureId(int id)
	{
		if (BrochureUnlockIds != null)
		{
			BrochureUnlockIds?.Add(id);
		}
	}

	public void SetBookItemDataById(int id, BookItemInfo info)
	{
		if (info != null)
		{
			if (BookItemMap.ContainsKey(id))
			{
				BookItemMap[id] = info;
			}
			else
			{
				BookItemMap.Add(id, info);
			}
		}
	}

	public BookItemInfo? GetBookItemDataById(int id)
	{
		if (!BookItemMap.ContainsKey(id))
		{
			return null;
		}
		if (BookItemMap.TryGetValue(id, out BookItemInfo value))
		{
			return value;
		}
		return null;
	}

	public void SetTargetBookItemState(int id, BookItemState state)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		BookItemInfo bookItemDataById = GetBookItemDataById(id);
		if (bookItemDataById != null)
		{
			bookItemDataById.BookItemState = state;
		}
	}

	public EBrochureState GetBookItemStateById(int id)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		BookItemInfo bookItemDataById = GetBookItemDataById(id);
		if (bookItemDataById != null)
		{
			return SwitchBookItemState(bookItemDataById.BookItemState);
		}
		return EBrochureState.None;
	}

	public EBrochureState SwitchBookItemState(BookItemState state)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Expected I4, but got Unknown
		return (int)state switch
		{
			0 => EBrochureState.Lock, 
			1 => EBrochureState.Unlock, 
			2 => EBrochureState.Rewarded, 
			_ => EBrochureState.None, 
		};
	}

	public int GetNextLockBookItemId(int currentItemId)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		Nullable val = SpringManorConfig.Instance?.GetSpringManorBrochureByActivityAndType(Id, EBrochureType.Brochure);
		if (!val.HasValue)
		{
			return 0;
		}
		int num = 0;
		Brochure value = val.Value;
		for (int num2 = value.BookItemIdsLength - 1; num2 >= 0; num2--)
		{
			value = val.Value;
			int num3 = value.BookItemIds(num2);
			if (num3 == currentItemId && num > 0)
			{
				break;
			}
			if (GetBookItemStateById(num3) == EBrochureState.Lock)
			{
				num = num3;
			}
		}
		return num;
	}

	public void ReadFirstOpenRedDot()
	{
		ActivityModel.Instance?.SaveActivityData(Id, 0, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool HasActivityRedDot()
	{
		int? num = ActivityModel.Instance?.GetActivityCacheData(Id, 0, 0, 0, 0);
		if (!num.HasValue || num == 0)
		{
			return true;
		}
		if (HasRewardRedDot() || HasAtmosphereRedDot() || HasAnySubQuestRedDot() || DrinksModel.Instance.CheckRedDot() || GuessJokerGamePlayModel.Instance.CheckRedDot() || FurnitureModel.Instance.CheckFurnitureEntranceRedDot() || SpringManorModel.Instance.CheckAnyBookItemRedDot())
		{
			return true;
		}
		return false;
	}

	public bool HasRewardRedDot()
	{
		if (HasAnyClaimable())
		{
			return true;
		}
		return HasAnyScoreRewardCanClaim();
	}

	public bool HasAtmosphereRedDot()
	{
		return HasAnyLevelCanReceive();
	}

	public bool HasAnySubQuestRedDot()
	{
		foreach (int subQuest in SpringManorModel.Instance.GetSubQuestList())
		{
			if (HasSubQuestRedDot(subQuest))
			{
				return true;
			}
		}
		return false;
	}

	public bool HasSubQuestRedDot(int questId)
	{
		if (ActivityModel.Instance?.GetActivityCacheData(Id, 0, 1, questId, 0) == 1)
		{
			return false;
		}
		return true;
	}

	public void ReadSubQuestRedDot(int questId)
	{
		ActivityModel.Instance?.SaveActivityData(Id, 1, questId, 0, 1);
	}

	public override bool GetExDataRedPointShowState()
	{
		return HasActivityRedDot();
	}

	protected override bool GetExDataFinishShowState()
	{
		foreach (ESpringFunctionType gameType in SpringManorDefine.gameTypeList)
		{
			if (SpringManorGameHandleDefine.springManorGameHandleDefine.TryGetValue(gameType, out SpringManorGameHandleBase value) && value.GetCurrentProgress() < value.GetTotalProgress())
			{
				return false;
			}
		}
		foreach (KeyValuePair<int, ActivitySpringManorTaskData> item in RewardTaskMap)
		{
			if (item.Value.Status != EActivityTaskState.FinishedAndClaimed)
			{
				return false;
			}
		}
		if (SpringManorModel.Instance.GetScoreRewardConfigList().Count > ScoreRewardClaimedSet.Count)
		{
			return false;
		}
		int maxLevel = SpringManorModel.Instance.GetMaxLevel();
		if (ClaimedLevelRewardSet.Count < maxLevel)
		{
			return false;
		}
		return true;
	}
}
