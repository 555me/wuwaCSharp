using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Google.Protobuf.Collections;

public class BabelTowerData : ActivityBaseData
{
	private readonly Dictionary<int, int> OldLevelRankMap = new Dictionary<int, int>();

	private int OldTotalRank;

	public Dictionary<int, BabelActivityLevelInfo> NormalLevelDataMap = new Dictionary<int, BabelActivityLevelInfo>();

	public Dictionary<int, BabelActivityLevelInfo> HardLevelDataMap = new Dictionary<int, BabelActivityLevelInfo>();

	public Dictionary<int, ActivityTask> NormalQuest = new Dictionary<int, ActivityTask>();

	public Dictionary<int, ActivityTask> DailyQuest = new Dictionary<int, ActivityTask>();

	public Dictionary<int, bool> BuffUnlock = new Dictionary<int, bool>();

	public Dictionary<int, bool> DeTermUnlock = new Dictionary<int, bool>();

	public Dictionary<int, List<int>> RoleLockData = new Dictionary<int, List<int>>();

	public int CurrentItemCount;

	private List<PublicBabelTowerInfo> RawFriendData = new List<PublicBabelTowerInfo>();

	private PublicBabelTowerInfo? RawSelfData;

	protected override void PhraseEx(ActivityData data)
	{
		HardLevelDataMap.Clear();
		NormalLevelDataMap.Clear();
		RoleLockData.Clear();
		UpdateLevelInfosAndNotify((IEnumerable<BabelActivityLevelInfo>)data.BabelActivityInfo.BabelActivityLevelInfos);
		NormalQuest.Clear();
		foreach (ActivityTask activityTask in data.BabelActivityInfo.ActivityTasks)
		{
			NormalQuest[activityTask.Id] = activityTask;
		}
		DailyQuest.Clear();
		foreach (ActivityTask item in data.BabelActivityInfo.DailyActivityTask)
		{
			DailyQuest[item.Id] = item;
		}
		BuffUnlock.Clear();
		foreach (BabelActivityBuffInfo babelActivityBuffInfo in data.BabelActivityInfo.BabelActivityBuffInfos)
		{
			BuffUnlock[babelActivityBuffInfo.BabelBuffId] = babelActivityBuffInfo.DifficultUnlock;
		}
		DeTermUnlock.Clear();
		foreach (BabelActivityDeTermInfo babelActivityDeTermInfo in data.BabelActivityInfo.BabelActivityDeTermInfos)
		{
			DeTermUnlock[babelActivityDeTermInfo.DeTermId] = babelActivityDeTermInfo.DifficultUnlock;
		}
		CurrentItemCount = data.BabelActivityInfo.ActivityItemNum;
		if (UiManager.Instance.IsViewOpen(EUiViewName.BabelTowerQuestView))
		{
			UiManager.Instance.CloseView(EUiViewName.BabelTowerQuestView);
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void UpdateLevelInfosAndNotify(IEnumerable<BabelActivityLevelInfo> levelInfos)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		HashSet<EBabelTowerDifficulty> hashSet = new HashSet<EBabelTowerDifficulty>();
		foreach (BabelActivityLevelInfo levelInfo in levelInfos)
		{
			BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(levelInfo.LevelsId);
			if (babelTowerLevelConfig.IsDifficult)
			{
				HardLevelDataMap[levelInfo.LevelsId] = levelInfo;
				hashSet.Add(EBabelTowerDifficulty.Hard);
			}
			else
			{
				NormalLevelDataMap[levelInfo.LevelsId] = levelInfo;
				hashSet.Add(EBabelTowerDifficulty.Normal);
			}
			RoleLockData[levelInfo.LevelsId] = new List<int>((IEnumerable<int>)levelInfo.LimitWeaponTypes);
		}
		UpdateAllLevelRoleIds();
		foreach (BabelActivityLevelInfo levelInfo2 in levelInfos)
		{
			EventSystem.Instance.Emit(EEventName.BabelTowerLevelRedDotUpdate, levelInfo2.LevelsId);
		}
		foreach (EBabelTowerDifficulty item in hashSet)
		{
			EventSystem.Instance.Emit(EEventName.BabelTowerDifficultyRedDotUpdate, (int)item);
		}
	}

	public void UpdateAllLevelRoleIds()
	{
		foreach (KeyValuePair<int, BabelActivityLevelInfo> item in NormalLevelDataMap)
		{
			FixList(item.Value.RoleSelection);
			FixList(item.Value.MaxPassRoleSelection);
		}
		foreach (KeyValuePair<int, BabelActivityLevelInfo> item2 in HardLevelDataMap)
		{
			FixList(item2.Value.RoleSelection);
			FixList(item2.Value.MaxPassRoleSelection);
		}
		void FixList(RepeatedField<int>? list)
		{
			if (list != null)
			{
				for (int i = 0; i < list.Count; i++)
				{
					list[i] = CheckMainCharacterCorrect(list[i]);
				}
			}
		}
	}

	public int CheckMainCharacterCorrect(int roleId)
	{
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		if (roleId <= 0)
		{
			return roleId;
		}
		RoleModel instance = RoleModel.Instance;
		if (roleId < 100000)
		{
			if (!instance.IsMainRole(roleId))
			{
				return roleId;
			}
			return instance.GetCurSelectMainRoleId() ?? roleId;
		}
		Nullable trialRoleConfig = RoleConfig.Instance.GetTrialRoleConfig(roleId);
		int num;
		TrialRoleInfo val;
		if (!trialRoleConfig.HasValue)
		{
			num = 0;
		}
		else
		{
			val = trialRoleConfig.GetValueOrDefault();
			num = val.ParentId;
		}
		int num2 = num;
		if (num2 <= 0 || !instance.IsMainRole(num2))
		{
			return roleId;
		}
		RoleConfig instance2 = RoleConfig.Instance;
		val = trialRoleConfig.Value;
		Nullable trialRoleConfigByGroupId = instance2.GetTrialRoleConfigByGroupId(val.GroupId);
		if (!trialRoleConfigByGroupId.HasValue)
		{
			return 0;
		}
		val = trialRoleConfigByGroupId.GetValueOrDefault();
		return val.Id;
	}

	public string? GetNextLevelOpenTimeText()
	{
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		foreach (KeyValuePair<int, BabelActivityLevelInfo> item in NormalLevelDataMap)
		{
			long num = MathUtils.Instance.LongToNumber(item.Value.UnlockTime);
			if (serverTimeStamp < (double)num)
			{
				return TimeUtil.Instance.GetRemainTimeDataFormat((long)(((double)num - serverTimeStamp) * TimeUtil.Instance.Millisecond)).CountDownText;
			}
		}
		foreach (KeyValuePair<int, BabelActivityLevelInfo> item2 in HardLevelDataMap)
		{
			long num2 = MathUtils.Instance.LongToNumber(item2.Value.UnlockTime);
			if (serverTimeStamp < (double)num2)
			{
				return TimeUtil.Instance.GetRemainTimeDataFormat((long)(((double)num2 - serverTimeStamp) * TimeUtil.Instance.Millisecond)).CountDownText;
			}
		}
		return null;
	}

	public string GetNormalLevelPassText()
	{
		int num = 0;
		foreach (KeyValuePair<int, BabelActivityLevelInfo> item in NormalLevelDataMap)
		{
			if (item.Value.IsFinished)
			{
				num++;
			}
		}
		return num + "/" + NormalLevelDataMap.Count;
	}

	public string GetHardLevelStarText()
	{
		int num = 0;
		foreach (KeyValuePair<int, BabelActivityLevelInfo> item in HardLevelDataMap)
		{
			num += item.Value.PassStar;
		}
		return num.ToString() ?? "";
	}

	public bool GetBuffIsLock(int buffId)
	{
		if (!BuffUnlock.TryGetValue(buffId, out var value) || !value)
		{
			return true;
		}
		return false;
	}

	public int GetBuffIsUse(int buffId)
	{
		foreach (KeyValuePair<int, BabelActivityLevelInfo> item in HardLevelDataMap)
		{
			if (item.Value.MaxPassBuffSelection != null && item.Value.MaxPassBuffSelection.Contains(buffId))
			{
				return item.Key;
			}
		}
		return -1;
	}

	public bool GetDeTermIsLock(int deTerm)
	{
		if (!DeTermUnlock.TryGetValue(deTerm, out var value) || !value)
		{
			return true;
		}
		return false;
	}

	public bool GetDeTermIsUse(int levelId, int deTerm)
	{
		BabelActivityLevelInfo val = null;
		BabelActivityLevelInfo value2;
		if (NormalLevelDataMap.TryGetValue(levelId, out BabelActivityLevelInfo value))
		{
			val = value;
		}
		else if (HardLevelDataMap.TryGetValue(levelId, out value2))
		{
			val = value2;
		}
		if (val == null)
		{
			return false;
		}
		return val.BabelDeTermId.Contains(deTerm);
	}

	public BabelActivityLevelInfo? GetLevelInfo(int levelId)
	{
		if (NormalLevelDataMap.TryGetValue(levelId, out BabelActivityLevelInfo value))
		{
			return value;
		}
		if (HardLevelDataMap.TryGetValue(levelId, out BabelActivityLevelInfo value2))
		{
			return value2;
		}
		return null;
	}

	public bool GetQuestAnyRedDot()
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Invalid comparison between Unknown and I4
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Invalid comparison between Unknown and I4
		foreach (KeyValuePair<int, ActivityTask> item in DailyQuest)
		{
			if ((int)item.Value.Status == 1)
			{
				return true;
			}
		}
		foreach (KeyValuePair<int, ActivityTask> item2 in NormalQuest)
		{
			if ((int)item2.Value.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public bool GetDifficultyNewLevelRedDot(int difficulty)
	{
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		bool value = default;
		foreach (KeyValuePair<int, BabelActivityLevelInfo> item in (difficulty == 0) ? NormalLevelDataMap : HardLevelDataMap)
		{
			if ((double)MathUtils.Instance.LongToNumber(item.Value.UnlockTime) <= serverTimeStamp && !((LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.BabelTowerNewLevelHasClick)?.TryGetValue(item.Key, out value) ?? false) & value))
			{
				return true;
			}
		}
		return false;
	}

	public bool GetNewLevelRedDot(int levelId)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(levelId);
		if (!(babelTowerLevelConfig.IsDifficult ? HardLevelDataMap : NormalLevelDataMap).TryGetValue(levelId, out BabelActivityLevelInfo value))
		{
			return false;
		}
		if (TimeUtil.Instance.GetServerTimeStamp() < (double)MathUtils.Instance.LongToNumber(value.UnlockTime))
		{
			return false;
		}
		bool value2 = default;
		return !((LocalStorage.GetPlayer<Dictionary<int, bool>>(ELocalStoragePlayerKey.BabelTowerNewLevelHasClick)?.TryGetValue(levelId, out value2) ?? false) & value2);
	}

	public int GetNewLevel()
	{
		long num = 0L;
		double serverTimeStamp = TimeUtil.Instance.GetServerTimeStamp();
		int result = 0;
		foreach (KeyValuePair<int, BabelActivityLevelInfo> item in NormalLevelDataMap)
		{
			long num2 = MathUtils.Instance.LongToNumber(item.Value.UnlockTime);
			if ((double)num2 <= serverTimeStamp && num < num2)
			{
				result = item.Key;
				num = num2;
			}
		}
		foreach (KeyValuePair<int, BabelActivityLevelInfo> item2 in HardLevelDataMap)
		{
			long num3 = MathUtils.Instance.LongToNumber(item2.Value.UnlockTime);
			if ((double)num3 <= serverTimeStamp && num < num3)
			{
				result = item2.Key;
				num = num3;
			}
		}
		return result;
	}

	public bool GetQuestTabRedDot(int tabIndex)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Invalid comparison between Unknown and I4
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Invalid comparison between Unknown and I4
		foreach (KeyValuePair<int, ActivityTask> item in NormalQuest)
		{
			BabelTowerTask babelTowerNormalQuest = BabelTowerConfig.Instance.GetBabelTowerNormalQuest(item.Key);
			BabelTowerLevel babelTowerLevelConfig = BabelTowerConfig.Instance.GetBabelTowerLevelConfig(babelTowerNormalQuest.LevelId);
			if (babelTowerLevelConfig.IsDifficult && tabIndex == 1)
			{
				if ((int)item.Value.Status == 1)
				{
					return true;
				}
			}
			else if (!babelTowerLevelConfig.IsDifficult && tabIndex == 0 && (int)item.Value.Status == 1)
			{
				return true;
			}
		}
		return false;
	}

	public List<int> GetDailyDeTerm()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ActivityTask> item in DailyQuest)
		{
			if ((int)item.Value.Status == 0)
			{
				BabelTowerDailyTask babelTowerDailyQuest = BabelTowerConfig.Instance.GetBabelTowerDailyQuest(item.Key);
				int[] showDeTermArray = babelTowerDailyQuest.GetShowDeTermArray();
				if (showDeTermArray != null)
				{
					list.AddRange(showDeTermArray);
				}
			}
		}
		return list;
	}

	public List<int> GetDailyLevel()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ActivityTask> item in DailyQuest)
		{
			if ((int)item.Value.Status == 0)
			{
				BabelTowerDailyTask babelTowerDailyQuest = BabelTowerConfig.Instance.GetBabelTowerDailyQuest(item.Key);
				list.Add(babelTowerDailyQuest.JumpToLevelId);
			}
		}
		return list;
	}

	public override bool GetExDataRedPointShowState()
	{
		if (!GetQuestAnyRedDot() && !GetDifficultyNewLevelRedDot(0))
		{
			return GetDifficultyNewLevelRedDot(1);
		}
		return true;
	}

	protected override bool GetExDataFinishShowState()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Invalid comparison between Unknown and I4
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007d: Invalid comparison between Unknown and I4
		if (NormalQuest.Count <= 0 && DailyQuest.Count <= 0)
		{
			return false;
		}
		foreach (ActivityTask value in NormalQuest.Values)
		{
			if ((int)value.Status != 2)
			{
				return false;
			}
		}
		foreach (ActivityTask value2 in DailyQuest.Values)
		{
			if ((int)value2.Status != 2)
			{
				return false;
			}
		}
		return true;
	}

	public (int Finished, int Total) GetNormalQuestCount()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Invalid comparison between Unknown and I4
		int num = 0;
		foreach (KeyValuePair<int, ActivityTask> item in NormalQuest)
		{
			if ((int)item.Value.Status == 2)
			{
				num++;
			}
		}
		return (Finished: num, Total: NormalQuest.Count);
	}

	public List<int> GetFinishedTaskIds()
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Invalid comparison between Unknown and I4
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, ActivityTask> item in NormalQuest)
		{
			if ((int)item.Value.Status == 1)
			{
				list.Add(item.Key);
			}
		}
		return list;
	}

	public void SetRawFriendData(List<PublicBabelTowerInfo> data)
	{
		RawFriendData = data;
	}

	public List<PublicBabelTowerInfo> GetRawFriendData()
	{
		return RawFriendData;
	}

	public void SetRawSelfData(PublicBabelTowerInfo? data)
	{
		RawSelfData = data;
	}

	public PublicBabelTowerInfo? GetRawSelfData()
	{
		return RawSelfData;
	}

	public bool GetSelfShowName()
	{
		PublicBabelTowerInfo? rawSelfData = RawSelfData;
		if (rawSelfData == null)
		{
			return true;
		}
		return rawSelfData.ShowName;
	}

	public void SetSelfShowName(bool showName)
	{
		if (RawSelfData != null)
		{
			RawSelfData.ShowName = showName;
		}
	}

	public List<int> GetAllRankLevelIds()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int> { -1 };
		foreach (BabelTowerLevel item in BabelTowerConfig.Instance.GetAllBabelTowerDifficultLevel(Id))
		{
			BabelTowerLevel current = item;
			list.Add(current.Id);
		}
		list.Sort((int a, int b) => a - b);
		return list;
	}

	public int GetLevelPassTime(int levelId)
	{
		PublicBabelTowerInfo rawSelfData = RawSelfData;
		if (((rawSelfData != null) ? rawSelfData.ChallengeInfo : null) == null)
		{
			return 0;
		}
		RepeatedField<PublicBabelTowerChallengeInfo> challengeInfo = rawSelfData.ChallengeInfo;
		for (int i = 0; i < challengeInfo.Count; i++)
		{
			if (challengeInfo[i].ChallengeId == levelId)
			{
				return challengeInfo[i].UseTime;
			}
		}
		return 0;
	}

	public void ClearMyRankData()
	{
		RawSelfData = null;
	}

	public void SaveOldRankData(int levelId, int levelRank, int totalRank)
	{
		OldLevelRankMap[levelId] = levelRank;
		OldTotalRank = totalRank;
	}

	public void CacheAllOldRanks()
	{
		foreach (int key in HardLevelDataMap.Keys)
		{
			OldLevelRankMap[key] = CalcMyRankFromRawData(isLevelRank: true, key);
		}
		OldTotalRank = CalcMyRankFromRawData(isLevelRank: false, -1);
	}

	public int GetOldLevelRank(int levelId)
	{
		if (!OldLevelRankMap.TryGetValue(levelId, out var value))
		{
			return -1;
		}
		return value;
	}

	public int GetOldTotalRank()
	{
		return OldTotalRank;
	}

	public int CalcMyRankFromRawData(bool isLevelRank, int levelId)
	{
		if (RawSelfData == null)
		{
			return -1;
		}
		(int, int) tuple = GetScore(RawSelfData);
		if (tuple.Item2 <= 0)
		{
			return -1;
		}
		int playerId = RawSelfData.PlayerId;
		int num = 0;
		foreach (PublicBabelTowerInfo rawFriendDatum in RawFriendData)
		{
			(int, int) tuple2 = GetScore(rawFriendDatum);
			if (tuple2.Item2 > 0 && ((tuple2.Item1 != tuple.Item1) ? (tuple2.Item1 > tuple.Item1) : ((tuple2.Item2 == tuple.Item2) ? (rawFriendDatum.PlayerId < playerId) : (tuple2.Item2 < tuple.Item2))))
			{
				num++;
			}
		}
		return num + 1;
		(int Star, int Time) GetScore(PublicBabelTowerInfo proto)
		{
			RepeatedField<PublicBabelTowerChallengeInfo> challengeInfo = proto.ChallengeInfo;
			if (isLevelRank)
			{
				for (int i = 0; i < challengeInfo.Count; i++)
				{
					PublicBabelTowerChallengeInfo val = challengeInfo[i];
					if (val.ChallengeId == levelId)
					{
						return (Star: val.Star, Time: val.UseTime);
					}
				}
				return (Star: 0, Time: 0);
			}
			int num2 = 0;
			int num3 = 0;
			foreach (PublicBabelTowerChallengeInfo item in challengeInfo)
			{
				num2 += item.Star;
				num3 += item.UseTime;
			}
			return (Star: num2, Time: num3);
		}
	}

	public int GetSelfHeadId()
	{
		return PersonalModel.Instance.GetHeadPhotoId();
	}

	public (int TitleId, int TitleStarLevel) GetSelfTitleInfo()
	{
		PersonalModel instance = PersonalModel.Instance;
		int dressedPlayerTitleId = instance.GetDressedPlayerTitleId();
		if (dressedPlayerTitleId > 0)
		{
			return (TitleId: dressedPlayerTitleId, TitleStarLevel: instance.GetDressedPlayerTitleLevel());
		}
		PublicBabelTowerInfo? rawSelfData = RawSelfData;
		int item = ((rawSelfData != null) ? rawSelfData.TitleId : 0);
		PublicBabelTowerInfo? rawSelfData2 = RawSelfData;
		return (TitleId: item, TitleStarLevel: (rawSelfData2 != null) ? rawSelfData2.TitleExtraParam : 0);
	}
}
