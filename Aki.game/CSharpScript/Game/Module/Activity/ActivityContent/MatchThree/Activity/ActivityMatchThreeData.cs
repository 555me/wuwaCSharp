using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;

public class ActivityMatchThreeData : ActivityBaseData
{
	private readonly Dictionary<int, MatchThreeLevelInfo> ChallengeState = new Dictionary<int, MatchThreeLevelInfo>();

	private bool BuildingChapterSelectDataList;

	private bool? CachedRegularChaptersComplete;

	protected override void PhraseEx(ActivityData data)
	{
		MatchThreeActivityInfo matchThreeActivityInfo = data.MatchThreeActivityInfo;
		RepeatedField<MatchThreeLevelInfo> val = ((matchThreeActivityInfo != null) ? matchThreeActivityInfo.MatchThreeLevelInfos : null);
		if (val == null)
		{
			return;
		}
		ChallengeState.Clear();
		foreach (MatchThreeLevelInfo item in val)
		{
			ChallengeState[item.Id] = item;
		}
		InvalidateChapterCache();
	}

	private void InvalidateChapterCache()
	{
		CachedRegularChaptersComplete = null;
	}

	public bool CheckChallengeComplete(int challengeId)
	{
		if (!ChallengeState.TryGetValue(challengeId, out MatchThreeLevelInfo value))
		{
			return false;
		}
		return value.FirstPass;
	}

	public bool CheckChallengeIsOpen(int challengeId)
	{
		if (!ChallengeState.TryGetValue(challengeId, out MatchThreeLevelInfo value))
		{
			return false;
		}
		return TimeUtil.Instance.GetServerTime() >= (double)value.UnlockTime;
	}

	public MatchThreeLevelInfo? GetLevelInfo(int challengeId)
	{
		ChallengeState.TryGetValue(challengeId, out MatchThreeLevelInfo value);
		return value;
	}

	public int GetCompleteChallengeCount()
	{
		int num = 0;
		foreach (KeyValuePair<int, MatchThreeLevelInfo> item in ChallengeState)
		{
			if (item.Value.FirstPass && IsChallengeCountedInProgress(item.Key))
			{
				num++;
			}
		}
		return num;
	}

	public int GetDisplayChallengeCount()
	{
		int num = 0;
		foreach (int key in ChallengeState.Keys)
		{
			if (IsChallengeCountedInProgress(key))
			{
				num++;
			}
		}
		return num;
	}

	private bool IsChallengeCountedInProgress(int challengeId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(challengeId);
		if (!levelConfig.HasValue)
		{
			return false;
		}
		MatchThreeLevel value = levelConfig.Value;
		if (!value.EndLess)
		{
			return true;
		}
		return IsEndlessLevelVisible(levelConfig.Value);
	}

	protected override bool GetExDataFinishShowState()
	{
		int displayChallengeCount = GetDisplayChallengeCount();
		if (displayChallengeCount > 0)
		{
			return GetCompleteChallengeCount() == displayChallengeCount;
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!GetPreGuideQuestFinishState())
		{
			return false;
		}
		foreach (MatchThreeChapterSelectData chapterSelectData in GetChapterSelectDataList())
		{
			if (CheckChapterRedPointShow(chapterSelectData))
			{
				return true;
			}
		}
		return false;
	}

	public IReadOnlyList<int> GetAllLevelIds()
	{
		List<int> list = new List<int>(ChallengeState.Keys);
		list.Sort();
		return list;
	}

	public Nullable GetLevelConfig(int levelId)
	{
		return ActivityMatchThreeConfig.Instance.GetLevelConfig(levelId);
	}

	public IReadOnlyList<MatchThreeChapterSelectData> GetChapterSelectDataList()
	{
		if (BuildingChapterSelectDataList)
		{
			return Array.Empty<MatchThreeChapterSelectData>();
		}
		BuildingChapterSelectDataList = true;
		try
		{
			IReadOnlyList<MatchThreeChapterSelectData> chapterSelectDataList = ActivityMatchThreeConfig.Instance.GetChapterSelectDataList(GetAllLevelIds());
			if (chapterSelectDataList.Count == 0)
			{
				return chapterSelectDataList;
			}
			List<MatchThreeChapterSelectData> list = new List<MatchThreeChapterSelectData>(chapterSelectDataList.Count);
			foreach (MatchThreeChapterSelectData item in chapterSelectDataList)
			{
				if (!item.IsEndless || IsEndlessChapterVisible(item))
				{
					list.Add(item);
				}
			}
			return list;
		}
		finally
		{
			BuildingChapterSelectDataList = false;
		}
	}

	public bool IsRoleUnlocked(int roleId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = ActivityMatchThreeConfig.Instance.GetRoleConfig(roleId);
		if (!roleConfig.HasValue)
		{
			return false;
		}
		return IsRoleUnlocked(roleConfig.Value);
	}

	public bool IsRoleUnlocked(MatchThreeRole roleConfig)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		if (roleConfig.PreLevel <= 0)
		{
			return true;
		}
		Nullable levelConfig = GetLevelConfig(roleConfig.PreLevel);
		if (!levelConfig.HasValue)
		{
			return false;
		}
		MatchThreeLevel value = levelConfig.Value;
		int chapter = value.Chapter;
		if (chapter <= 0)
		{
			return false;
		}
		return IsChapterUnlocked(chapter);
	}

	public bool IsChapterUnlocked(int chapter)
	{
		if (chapter <= 0)
		{
			return true;
		}
		foreach (MatchThreeChapterSelectData chapterSelectData in ActivityMatchThreeConfig.Instance.GetChapterSelectDataList(GetAllLevelIds()))
		{
			if (chapterSelectData.Chapter == chapter)
			{
				return GetChapterLockReason(chapterSelectData) == EMatchThreeChapterLockReason.None;
			}
		}
		return false;
	}

	public int ResolvePreferredRoleId(int levelId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(levelId);
		int num;
		MatchThreeLevel valueOrDefault;
		if (!levelConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = levelConfig.GetValueOrDefault();
			num = valueOrDefault.Chapter;
		}
		int chapter = num;
		int cachedSelectedRoleId = GetCachedSelectedRoleId(chapter);
		if (cachedSelectedRoleId > 0 && IsRoleUnlocked(cachedSelectedRoleId))
		{
			return cachedSelectedRoleId;
		}
		int num2;
		if (!levelConfig.HasValue)
		{
			num2 = 0;
		}
		else
		{
			valueOrDefault = levelConfig.GetValueOrDefault();
			num2 = valueOrDefault.DefaultRole;
		}
		int num3 = num2;
		if (num3 > 0 && IsRoleUnlocked(num3))
		{
			return num3;
		}
		foreach (MatchThreeRole allRoleConfig in ActivityMatchThreeConfig.Instance.GetAllRoleConfigs())
		{
			MatchThreeRole current = allRoleConfig;
			if (IsRoleUnlocked(current))
			{
				return current.Id;
			}
		}
		return 0;
	}

	public int GetCachedSelectedRoleId(int chapter)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 2, chapter, 0);
	}

	public void SaveSelectedRoleId(int chapter, int roleId)
	{
		if (chapter > 0 && roleId > 0)
		{
			ActivityModel.Instance.SaveActivityData(Id, 2, chapter, 0, roleId);
		}
	}

	public IReadOnlyList<int> GetPendingUnlockTipRoleIds()
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (MatchThreeRole allRoleConfig in ActivityMatchThreeConfig.Instance.GetAllRoleConfigs())
		{
			MatchThreeRole current = allRoleConfig;
			if (current.PreLevel > 0 && IsRoleUnlocked(current) && !HasShownRoleUnlockTip(current.Id))
			{
				list.Add(current.Id);
			}
		}
		return list;
	}

	private bool HasShownRoleUnlockTip(int roleId)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 3, roleId, 0) > 0;
	}

	public void MarkRoleUnlockTipShown(int roleId)
	{
		if (roleId > 0)
		{
			ActivityModel.Instance.SaveActivityData(Id, 3, roleId, 0, 1);
			ActivateSelectRoleBtnRedDot();
			EventSystem.Instance.Emit(EEventName.OnMatchThreeRoleNewRedDotUpdate);
		}
	}

	public bool HasNewRoleRedDot(int roleId)
	{
		if (roleId <= 0 || !IsRoleUnlocked(roleId) || !HasShownRoleUnlockTip(roleId))
		{
			return false;
		}
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 4, roleId, 0) <= 0;
	}

	public bool HasAnyNewRoleRedDot()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (MatchThreeRole allRoleConfig in ActivityMatchThreeConfig.Instance.GetAllRoleConfigs())
		{
			MatchThreeRole current = allRoleConfig;
			if (HasNewRoleRedDot(current.Id))
			{
				return true;
			}
		}
		return false;
	}

	public void MarkNewRoleRedDotClicked(int roleId)
	{
		if (roleId > 0 && HasNewRoleRedDot(roleId))
		{
			ActivityModel.Instance.SaveActivityData(Id, 4, roleId, 0, 1);
			EventSystem.Instance.Emit(EEventName.OnMatchThreeRoleNewRedDotUpdate);
		}
	}

	public bool HasSelectRoleBtnRedDot()
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 5, 0, 0) > 0;
	}

	public void ActivateSelectRoleBtnRedDot()
	{
		ActivityModel.Instance.SaveActivityData(Id, 5, 0, 0, 1);
	}

	public void MarkSelectRoleBtnRedDotClicked()
	{
		if (HasSelectRoleBtnRedDot())
		{
			ActivityModel.Instance.SaveActivityData(Id, 5, 0, 0, 0);
			EventSystem.Instance.Emit(EEventName.OnMatchThreeRoleNewRedDotUpdate);
		}
	}

	public bool IsEndlessChapterVisible(MatchThreeChapterSelectData chapterData)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (!chapterData.IsEndless)
		{
			return true;
		}
		Nullable levelConfig = GetLevelConfig(chapterData.PrimaryLevelId);
		if (levelConfig.HasValue)
		{
			return IsEndlessLevelVisible(levelConfig.Value);
		}
		return false;
	}

	public bool IsEndlessLevelVisible(MatchThreeLevel levelConfig)
	{
		if (!levelConfig.EndLess)
		{
			return true;
		}
		if (AreAllRegularChaptersComplete())
		{
			return CheckChallengeIsOpen(levelConfig.Id);
		}
		return false;
	}

	public bool AreAllRegularChaptersComplete()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (CachedRegularChaptersComplete.HasValue)
		{
			return CachedRegularChaptersComplete.Value;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int key in ChallengeState.Keys)
		{
			Nullable levelConfig = GetLevelConfig(key);
			if (levelConfig.HasValue)
			{
				MatchThreeLevel val = levelConfig.GetValueOrDefault();
				if (!val.EndLess && val.Chapter > 0)
				{
					val = levelConfig.Value;
					hashSet.Add(val.Chapter);
				}
			}
		}
		if (hashSet.Count == 0)
		{
			CachedRegularChaptersComplete = false;
			return false;
		}
		foreach (int item in hashSet)
		{
			if (!CheckChapterNormalComplete(item))
			{
				CachedRegularChaptersComplete = false;
				return false;
			}
		}
		CachedRegularChaptersComplete = true;
		return true;
	}

	public bool CheckChapterNormalComplete(int chapter)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		if (chapter <= 0)
		{
			return true;
		}
		Nullable val = null;
		MatchThreeLevel val2;
		foreach (int key in ChallengeState.Keys)
		{
			Nullable levelConfig = GetLevelConfig(key);
			if (!levelConfig.HasValue)
			{
				continue;
			}
			val2 = levelConfig.GetValueOrDefault();
			int chapter2 = val2.Chapter;
			if (chapter2 != chapter)
			{
				continue;
			}
			val2 = levelConfig.Value;
			if (val2.EndLess)
			{
				continue;
			}
			if (val.HasValue)
			{
				val2 = levelConfig.Value;
				int difficulty = val2.Difficulty;
				val2 = val.Value;
				if (difficulty >= val2.Difficulty)
				{
					continue;
				}
			}
			val = levelConfig;
		}
		if (val.HasValue)
		{
			val2 = val.Value;
			return CheckChallengeComplete(val2.Id);
		}
		return false;
	}

	public bool CheckChapterAllDifficultiesComplete(int chapter)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (chapter <= 0)
		{
			return true;
		}
		bool result = false;
		foreach (int key in ChallengeState.Keys)
		{
			Nullable levelConfig = GetLevelConfig(key);
			if (!levelConfig.HasValue)
			{
				continue;
			}
			MatchThreeLevel val = levelConfig.GetValueOrDefault();
			int chapter2 = val.Chapter;
			if (chapter2 != chapter)
			{
				continue;
			}
			val = levelConfig.Value;
			if (!val.EndLess)
			{
				result = true;
				if (!CheckChallengeComplete(key))
				{
					return false;
				}
			}
		}
		return result;
	}

	public bool CheckChapterTimeUnlocked(MatchThreeChapterSelectData chapterData)
	{
		foreach (int levelId in chapterData.LevelIds)
		{
			if (CheckChallengeIsOpen(levelId))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckChapterPreUnlocked(MatchThreeChapterSelectData chapterData)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(chapterData.PrimaryLevelId);
		int num;
		if (!levelConfig.HasValue)
		{
			num = Math.Max(chapterData.Chapter - 1, 0);
		}
		else
		{
			MatchThreeLevel valueOrDefault = levelConfig.GetValueOrDefault();
			num = valueOrDefault.PreChapter;
		}
		int chapter = num;
		return CheckChapterNormalComplete(chapter);
	}

	public bool CheckPreChallengeComplete(int challengeId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		Nullable levelConfig = GetLevelConfig(challengeId);
		if (!levelConfig.HasValue)
		{
			return false;
		}
		MatchThreeLevel value = levelConfig.Value;
		int num;
		if (value.PreChapter <= 0)
		{
			value = levelConfig.Value;
			num = Math.Max(value.Chapter - 1, 0);
		}
		else
		{
			value = levelConfig.Value;
			num = value.PreChapter;
		}
		int chapter = num;
		if (!CheckChapterNormalComplete(chapter))
		{
			return false;
		}
		value = levelConfig.Value;
		if (value.Difficulty > 0)
		{
			value = levelConfig.Value;
			if (!value.EndLess)
			{
				value = levelConfig.Value;
				return CheckChapterNormalComplete(value.Chapter);
			}
		}
		return true;
	}

	public EMatchThreeChapterLockReason GetChapterLockReason(MatchThreeChapterSelectData chapterData)
	{
		if (!CheckChapterTimeUnlocked(chapterData))
		{
			return EMatchThreeChapterLockReason.Time;
		}
		if (!CheckChapterPreUnlocked(chapterData))
		{
			return EMatchThreeChapterLockReason.PreChapter;
		}
		return EMatchThreeChapterLockReason.None;
	}

	public EMatchThreeChapterState GetChapterState(MatchThreeChapterSelectData chapterData)
	{
		switch (GetChapterLockReason(chapterData))
		{
		default:
			return EMatchThreeChapterState.PreLocked;
		case EMatchThreeChapterLockReason.Time:
			return EMatchThreeChapterState.TimeLocked;
		case EMatchThreeChapterLockReason.None:
			if (!IsChapterFullyComplete(chapterData))
			{
				return EMatchThreeChapterState.InProgress;
			}
			return EMatchThreeChapterState.Completed;
		}
	}

	public bool IsChapterFullyComplete(MatchThreeChapterSelectData chapterData)
	{
		foreach (int levelId in chapterData.LevelIds)
		{
			if (!CheckChallengeComplete(levelId))
			{
				return false;
			}
		}
		return chapterData.LevelIds.Count > 0;
	}

	public (int CompleteCount, int TotalCount) GetChapterProgress(MatchThreeChapterSelectData chapterData)
	{
		int num = 0;
		for (int i = 0; i < chapterData.LevelIds.Count; i++)
		{
			if (CheckChallengeComplete(chapterData.LevelIds[i]))
			{
				num++;
			}
		}
		return (CompleteCount: num, TotalCount: chapterData.LevelIds.Count);
	}

	public int GetEndlessBestScore(MatchThreeChapterSelectData chapterData)
	{
		if (!chapterData.IsEndless)
		{
			return 0;
		}
		foreach (int levelId in chapterData.LevelIds)
		{
			if (ChallengeState.TryGetValue(levelId, out MatchThreeLevelInfo value))
			{
				return value.HasScore ? value.Score : 0;
			}
		}
		return 0;
	}

	public int GetEndlessBestScore(int levelId)
	{
		MatchThreeLevelInfo levelInfo = GetLevelInfo(levelId);
		if (levelInfo == null || !levelInfo.HasScore)
		{
			return 0;
		}
		return levelInfo.Score;
	}

	public string GetUnlockDesc(int challengeId)
	{
		if (!ChallengeState.TryGetValue(challengeId, out MatchThreeLevelInfo value))
		{
			return string.Empty;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		if (serverTime >= (double)value.UnlockTime)
		{
			return string.Empty;
		}
		string countDownText = TimeUtil.Instance.GetRemainTimeDataFormat3((double)value.UnlockTime - serverTime).CountDownText;
		if (string.IsNullOrEmpty(countDownText))
		{
			return string.Empty;
		}
		string localTextNew = ConfigMultiTextLang.GetLocalTextNew("MatchThree_TimeCountdown", (string)null);
		if (string.IsNullOrEmpty(localTextNew))
		{
			return countDownText;
		}
		return StringUtils.Format(localTextNew, new string[1] { countDownText });
	}

	public bool CheckChapterRedPointShow(MatchThreeChapterSelectData chapterData)
	{
		EMatchThreeChapterState chapterState = GetChapterState(chapterData);
		if ((uint)(chapterState - 1) <= 1u)
		{
			return false;
		}
		if (IsChapterFullyComplete(chapterData))
		{
			return false;
		}
		return !CheckChapterClicked(chapterData.Chapter);
	}

	public bool CheckChapterClicked(int chapter)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, 1, chapter, 0) == 1;
	}

	public void MarkChapterClicked(int chapter)
	{
		if (chapter > 0 && !CheckChapterClicked(chapter))
		{
			ActivityModel.Instance.SaveActivityData(Id, 1, chapter, 0, 1);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public int GetAutoFocusChapterIndex(IReadOnlyList<MatchThreeChapterSelectData> chapterList)
	{
		if (chapterList.Count == 0)
		{
			return 0;
		}
		int num = FindEarliestUnlockedIncompleteSimpleIndex(chapterList);
		if (num >= 0)
		{
			return num;
		}
		int num2 = FindUnlockedEndlessIndex(chapterList);
		bool flag = num2 >= 0;
		bool flag2 = flag && CheckChallengeComplete(chapterList[num2].PrimaryLevelId);
		int num3 = FindEarliestUnlockedIncompleteHardIndex(chapterList);
		if (AreAllRegularChaptersComplete())
		{
			if (flag && !flag2)
			{
				return num2;
			}
			if (num3 >= 0)
			{
				return num3;
			}
			if (flag)
			{
				return num2;
			}
			return chapterList.Count - 1;
		}
		if (num3 >= 0)
		{
			return num3;
		}
		int num4 = FindLastUnlockedIndex(chapterList);
		if (num4 < 0)
		{
			return chapterList.Count - 1;
		}
		return num4;
	}

	private int FindEarliestUnlockedIncompleteSimpleIndex(IReadOnlyList<MatchThreeChapterSelectData> chapterList)
	{
		for (int i = 0; i < chapterList.Count; i++)
		{
			MatchThreeChapterSelectData matchThreeChapterSelectData = chapterList[i];
			if (!matchThreeChapterSelectData.IsEndless && GetChapterLockReason(matchThreeChapterSelectData) == EMatchThreeChapterLockReason.None && matchThreeChapterSelectData.NormalLevelId > 0 && !CheckChallengeComplete(matchThreeChapterSelectData.NormalLevelId))
			{
				return i;
			}
		}
		return -1;
	}

	private int FindEarliestUnlockedIncompleteHardIndex(IReadOnlyList<MatchThreeChapterSelectData> chapterList)
	{
		for (int i = 0; i < chapterList.Count; i++)
		{
			MatchThreeChapterSelectData matchThreeChapterSelectData = chapterList[i];
			if (!matchThreeChapterSelectData.IsEndless && GetChapterLockReason(matchThreeChapterSelectData) == EMatchThreeChapterLockReason.None && (matchThreeChapterSelectData.NormalLevelId <= 0 || CheckChallengeComplete(matchThreeChapterSelectData.NormalLevelId)) && matchThreeChapterSelectData.HardLevelId > 0 && !CheckChallengeComplete(matchThreeChapterSelectData.HardLevelId))
			{
				return i;
			}
		}
		return -1;
	}

	private int FindUnlockedEndlessIndex(IReadOnlyList<MatchThreeChapterSelectData> chapterList)
	{
		for (int i = 0; i < chapterList.Count; i++)
		{
			MatchThreeChapterSelectData matchThreeChapterSelectData = chapterList[i];
			if (matchThreeChapterSelectData.IsEndless && GetChapterLockReason(matchThreeChapterSelectData) == EMatchThreeChapterLockReason.None)
			{
				return i;
			}
		}
		return -1;
	}

	private int FindLastUnlockedIndex(IReadOnlyList<MatchThreeChapterSelectData> chapterList)
	{
		for (int num = chapterList.Count - 1; num >= 0; num--)
		{
			if (GetChapterLockReason(chapterList[num]) == EMatchThreeChapterLockReason.None)
			{
				return num;
			}
		}
		return -1;
	}

	public void UpdateChallengeFirstPass(int challengeId, bool firstPass)
	{
		if (ChallengeState.TryGetValue(challengeId, out MatchThreeLevelInfo value))
		{
			value.FirstPass = firstPass;
			InvalidateChapterCache();
			EventSystem.Instance.Emit(EEventName.OnMatchThreeChallengeStateUpdate, challengeId);
		}
	}

	public void UpdateEndlessScore(int challengeId, int score)
	{
		if (ChallengeState.TryGetValue(challengeId, out MatchThreeLevelInfo value))
		{
			value.Score = score;
			EventSystem.Instance.Emit(EEventName.OnMatchThreeChallengeStateUpdate, challengeId);
		}
	}

	public int GmUnlockAllLevels()
	{
		if (ChallengeState.Count == 0)
		{
			return 0;
		}
		foreach (MatchThreeLevelInfo value in ChallengeState.Values)
		{
			value.UnlockTime = 0L;
			value.FirstPass = true;
		}
		InvalidateChapterCache();
		EventSystem.Instance.Emit(EEventName.OnMatchThreeChallengeStateUpdate, 0);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		return ChallengeState.Count;
	}

	public bool GmUnlockLevel(int levelId)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Expected Obj, but got Unknown
		if (levelId <= 0)
		{
			return false;
		}
		if (!ChallengeState.TryGetValue(levelId, out MatchThreeLevelInfo value))
		{
			if (!GetLevelConfig(levelId).HasValue)
			{
				return false;
			}
			value = new MatchThreeLevelInfo
			{
				Id = levelId,
				UnlockTime = 0L,
				FirstPass = true
			};
			ChallengeState[levelId] = value;
		}
		else
		{
			value.UnlockTime = 0L;
			value.FirstPass = true;
		}
		InvalidateChapterCache();
		EventSystem.Instance.Emit(EEventName.OnMatchThreeChallengeStateUpdate, levelId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		return true;
	}
}
