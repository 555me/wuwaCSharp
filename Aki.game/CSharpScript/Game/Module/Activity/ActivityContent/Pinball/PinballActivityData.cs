using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using Aki.TDConfigMgr.Quest;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.PayShop;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Pinball;

public class PinballActivityData : ActivityBaseData
{
	private enum EStorageKey
	{
		ChapterRedDot
	}

	private readonly Dictionary<int, PinballWeaponData> WeaponDataMap = new Dictionary<int, PinballWeaponData>();

	protected Dictionary<int, PinballRoleDataBase> RoleDataMap = new Dictionary<int, PinballRoleDataBase>();

	private readonly Dictionary<int, int> RoleWeaponMaxQualityMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> CommonTypeMaxQualityMap = new Dictionary<int, int>();

	private readonly Dictionary<int, int> PersonTypeMaxQualityMap = new Dictionary<int, int>();

	private readonly Dictionary<int, PinballChapterData> ChapterMap = new Dictionary<int, PinballChapterData>();

	private readonly Dictionary<int, bool> ChapterUnlockRecord = new Dictionary<int, bool>();

	private readonly Dictionary<int, bool> ChapterNewUnlockRecord = new Dictionary<int, bool>();

	private List<int> GmUnlockChapterIdList = new List<int>();

	private readonly Dictionary<int, PinballLevelRecordData> LevelRecordMap = new Dictionary<int, PinballLevelRecordData>();

	private int DailyConfigId;

	private int RandomDailyLevelId;

	private List<int> GmUnlockLevelIdList = new List<int>();

	private readonly Dictionary<int, PinballTaskData> TaskDataMap = new Dictionary<int, PinballTaskData>();

	private readonly Dictionary<int, PinballTaskData> TimeLimitTaskDataMap = new Dictionary<int, PinballTaskData>();

	private readonly Dictionary<int, PinballTaskData> PermanentTaskDataMap = new Dictionary<int, PinballTaskData>();

	public int ShopId;

	private const int DEFAULT_SHOP_ID = 5;

	private readonly List<PinballRankData> RankDataList = new List<PinballRankData>();

	private PinballRankData? MyRankData;

	private List<PinballRankData>? ConfigRankList;

	public Dictionary<int, int[]> LevelFormationMap = new Dictionary<int, int[]>();

	protected override void PhraseEx(ActivityData data)
	{
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		PinballModel.Instance.SetActivityId(Id);
		PinballActivityData pinballActivityData = data.PinballActivityData;
		if (pinballActivityData == null)
		{
			return;
		}
		foreach (PinballChapterData chapter in pinballActivityData.Chapters)
		{
			UpdateChapterData(chapter);
		}
		foreach (PinballLevelData level in pinballActivityData.Levels)
		{
			UpdateLevelData(level);
		}
		CheckChapterUnlocked();
		PinballRoles roles = pinballActivityData.Roles;
		if (roles != null && roles.Roles.Count > 0)
		{
			foreach (PinballRoleData role in roles.Roles)
			{
				UpdateRoleByServerData(role);
			}
		}
		PinballWeapons weapons = pinballActivityData.Weapons;
		if (weapons != null && weapons.PinballWeaponList.Count > 0)
		{
			foreach (PinballWeapon pinballWeapon in weapons.PinballWeaponList)
			{
				UpdateWeaponData(pinballWeapon);
			}
		}
		if (pinballActivityData.ConditionTasks.Count > 0)
		{
			List<ConditionTask> list = new List<ConditionTask>();
			foreach (ConditionTask conditionTask in pinballActivityData.ConditionTasks)
			{
				list.Add(conditionTask);
			}
			InitTaskData(list);
		}
		Nullable config = ConfigPinballActivityByActivityId.GetConfig(Id, true);
		int shopId;
		if (!config.HasValue)
		{
			shopId = 5;
		}
		else
		{
			PinballActivity valueOrDefault = config.GetValueOrDefault();
			shopId = valueOrDefault.ShopId;
		}
		ShopId = shopId;
		if (pinballActivityData.GroupFormations.Count > 0)
		{
			List<GroupFormation> list2 = new List<GroupFormation>();
			foreach (GroupFormation groupFormation in pinballActivityData.GroupFormations)
			{
				list2.Add(groupFormation);
			}
			InitLevelFormationData(list2);
		}
		UpdateRoleWeaponRedDot();
	}

	private PinballRoleData AddRoleData(int configId)
	{
		PinballRoleData pinballRoleData = new PinballRoleData(configId);
		RoleDataMap[configId] = pinballRoleData;
		EventSystem.Instance.Emit(EEventName.RefreshPinballRoleRedDot, configId);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		return pinballRoleData;
	}

	public void UpdateRoleByServerData(PinballRoleData data)
	{
		int configId = data.ConfigId;
		RoleDataMap.TryGetValue(configId, out PinballRoleDataBase value);
		if (value == null)
		{
			value = AddRoleData(configId);
		}
		value.SetLevel(data.RoleLevel);
	}

	public PinballRoleData? GetRoleData(int configId)
	{
		if (RoleDataMap.TryGetValue(configId, out PinballRoleDataBase value))
		{
			return value as PinballRoleData;
		}
		return null;
	}

	public List<int> GetUnlockRoleList()
	{
		List<int> list = new List<int>();
		foreach (int key in RoleDataMap.Keys)
		{
			list.Add(key);
		}
		return list;
	}

	public PinballWeaponData UpdateWeaponData(PinballWeapon data)
	{
		WeaponDataMap.TryGetValue(data.IncrId, out PinballWeaponData value);
		if (value == null)
		{
			value = new PinballWeaponData();
		}
		value.Phrase(data);
		int roleId = value.RoleId;
		if (roleId > 0)
		{
			GetRoleData(roleId)?.SetWeaponData(value);
		}
		WeaponDataMap[data.IncrId] = value;
		return value;
	}

	public void RemoveWeaponData(List<int> incIdList)
	{
		foreach (int incId in incIdList)
		{
			WeaponDataMap.Remove(incId);
		}
	}

	public PinballWeaponData? GetWeaponDataByIncId(int incId)
	{
		WeaponDataMap.TryGetValue(incId, out PinballWeaponData value);
		return value;
	}

	public List<PinballWeaponData> GetWeaponDataAll()
	{
		List<PinballWeaponData> list = new List<PinballWeaponData>();
		foreach (PinballWeaponData value in WeaponDataMap.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public int GetWeaponCountByConfigId(int configId)
	{
		int num = 0;
		foreach (PinballWeaponData value in WeaponDataMap.Values)
		{
			if (value.Id == configId)
			{
				num++;
			}
		}
		return num;
	}

	public void AddAllGmUnlockChapterId()
	{
		foreach (int key in ChapterMap.Keys)
		{
			AddGmUnlockChapterId(key);
		}
	}

	public void AddGmUnlockChapterId(int chapterId)
	{
		if (!GmUnlockChapterIdList.Contains(chapterId))
		{
			GmUnlockChapterIdList.Add(chapterId);
		}
	}

	public void RemoveGmUnlockChapterId(int chapterId)
	{
		List<int> list = new List<int>();
		foreach (int gmUnlockChapterId in GmUnlockChapterIdList)
		{
			if (gmUnlockChapterId != chapterId)
			{
				list.Add(gmUnlockChapterId);
			}
		}
		GmUnlockChapterIdList = list;
	}

	public void RemoveAllGmUnlockChapterId()
	{
		GmUnlockChapterIdList = new List<int>();
	}

	public bool IsGmUnlockChapter(int chapterId)
	{
		return GmUnlockChapterIdList.Contains(chapterId);
	}

	public void SetGmPassedChapter(int chapterId, bool isPassed)
	{
		ChapterMap.TryGetValue(chapterId, out PinballChapterData value);
		if (value == null)
		{
			return;
		}
		int[] levelIds = value.LevelIds;
		foreach (int levelId in levelIds)
		{
			PinballLevelRecordData levelData = GetLevelData(levelId);
			if (levelData != null)
			{
				levelData.PassStatus = (isPassed ? EPinballLevelPassStatus.Finished : EPinballLevelPassStatus.Unfinished);
			}
		}
	}

	public void UpdateChapterData(PinballChapterData data)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0099: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0083: Unknown result type (might be due to invalid IL or missing references)
		ChapterMap.TryGetValue(data.ChapterId, out PinballChapterData value);
		if (value == null)
		{
			value = new PinballChapterData();
			value.ChapterId = data.ChapterId;
		}
		long num = MathUtils.Instance.LongToNumber(data.UnLockTime);
		Nullable pinballChapterConfigById = PinballConfig.Instance.GetPinballChapterConfigById(data.ChapterId);
		PinballChapterConfig value2 = pinballChapterConfigById.Value;
		int preChapterId = value2.PreChapterId;
		value2 = pinballChapterConfigById.Value;
		int[] array = new int[value2.LevelListLength];
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			value2 = pinballChapterConfigById.Value;
			if (num3 >= value2.LevelListLength)
			{
				break;
			}
			int num4 = num2;
			value2 = pinballChapterConfigById.Value;
			array[num4] = value2.LevelList(num2);
			num2++;
		}
		value.UnlockTime = (int)num;
		value.LevelIds = array;
		value.PreChapterId = preChapterId;
		ChapterMap[data.ChapterId] = value;
	}

	public List<PinballChapterData> GetMainChapterList()
	{
		List<PinballChapterData> list = new List<PinballChapterData>();
		foreach (PinballChapterData value in ChapterMap.Values)
		{
			int levelId = value.LevelIds[0];
			PinballLevelRecordData levelData = GetLevelData(levelId);
			if (levelData != null && levelData.LevelShowType == EPinballLevelShowType.Normal)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public PinballChapterData? GetTowerChapterData()
	{
		foreach (PinballChapterData value in ChapterMap.Values)
		{
			int levelId = value.LevelIds[0];
			PinballLevelRecordData levelData = GetLevelData(levelId);
			if (levelData != null && levelData.LevelShowType == EPinballLevelShowType.Tower)
			{
				return value;
			}
		}
		return null;
	}

	public PinballChapterData? GetDailyChapterData()
	{
		foreach (PinballChapterData value in ChapterMap.Values)
		{
			int[] levelIds = value.LevelIds;
			for (int i = 0; i < levelIds.Length; i++)
			{
				if (levelIds[i] == DailyConfigId)
				{
					return value;
				}
			}
		}
		return null;
	}

	public PinballChapterData? GetChapterData(int chapterId)
	{
		ChapterMap.TryGetValue(chapterId, out PinballChapterData value);
		return value;
	}

	public int GetChapterIdByLevel(int levelId)
	{
		foreach (PinballChapterData value in ChapterMap.Values)
		{
			int[] levelIds = value.LevelIds;
			for (int i = 0; i < levelIds.Length; i++)
			{
				if (levelIds[i] == levelId)
				{
					return value.ChapterId;
				}
			}
		}
		return 0;
	}

	public EPinballChapterLevelLockStatus GetChapterLockStatus(int chapterId)
	{
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		ChapterMap.TryGetValue(chapterId, out PinballChapterData value);
		if (value == null)
		{
			return EPinballChapterLevelLockStatus.Lock;
		}
		Nullable pinballChapterConfigById = PinballConfig.Instance.GetPinballChapterConfigById(chapterId);
		if (!pinballChapterConfigById.HasValue)
		{
			return EPinballChapterLevelLockStatus.Lock;
		}
		double serverTime = TimeUtil.Instance.GetServerTime();
		int unlockTime = value.UnlockTime;
		if (serverTime >= (double)unlockTime)
		{
			PinballChapterConfig value2 = pinballChapterConfigById.Value;
			int preChapterId = value2.PreChapterId;
			if (!IsChapterPassed(preChapterId))
			{
				return EPinballChapterLevelLockStatus.PreLock;
			}
			return EPinballChapterLevelLockStatus.Activated;
		}
		return EPinballChapterLevelLockStatus.Lock;
	}

	private void CheckChapterUnlocked()
	{
		if (ChapterUnlockRecord.Count != 0)
		{
			return;
		}
		foreach (int key in ChapterMap.Keys)
		{
			bool value = GetChapterLockStatus(key) == EPinballChapterLevelLockStatus.Activated;
			ChapterUnlockRecord[key] = value;
		}
	}

	public bool IsNewChapterUnlocked(int targetChapterId)
	{
		UpdateChapterNewUnlockState(targetChapterId);
		ChapterNewUnlockRecord.TryGetValue(targetChapterId, out var value);
		if (value)
		{
			ChapterNewUnlockRecord[targetChapterId] = false;
		}
		return value;
	}

	private void UpdateChapterNewUnlockState(int chapterId)
	{
		ChapterUnlockRecord.TryGetValue(chapterId, out var value);
		bool flag = GetChapterLockStatus(chapterId) == EPinballChapterLevelLockStatus.Activated;
		if (flag && value != flag)
		{
			ChapterNewUnlockRecord[chapterId] = true;
			if (GetChapterRedDotState(chapterId) == EPinballChapterRedDotState.None)
			{
				SetChapterRedDotState(chapterId, EPinballChapterRedDotState.Unread);
			}
		}
		ChapterUnlockRecord[chapterId] = flag;
	}

	private EPinballChapterRedDotState GetChapterRedDotState(int chapterId)
	{
		return (EPinballChapterRedDotState)ActivityModel.Instance.GetActivityCacheData(Id, 0, 0, chapterId, 0);
	}

	private void SetChapterRedDotState(int chapterId, EPinballChapterRedDotState state)
	{
		ActivityModel.Instance.SaveActivityData(Id, 0, chapterId, 0, (int)state);
	}

	public bool HasNewChapterRedDot(int chapterId)
	{
		UpdateChapterNewUnlockState(chapterId);
		return GetChapterRedDotState(chapterId) == EPinballChapterRedDotState.Unread;
	}

	public bool HasAnyNewChapterRedDot()
	{
		int num = GetDailyChapterData()?.ChapterId ?? 0;
		foreach (int key in ChapterMap.Keys)
		{
			if (key != num && HasNewChapterRedDot(key))
			{
				return true;
			}
		}
		return false;
	}

	public bool CheckToSetChapterRedDotAsRead(int chapterId)
	{
		if (!HasNewChapterRedDot(chapterId))
		{
			return false;
		}
		SetChapterRedDotAsRead(chapterId);
		return true;
	}

	public void SetChapterRedDotAsRead(int chapterId)
	{
		SetChapterRedDotState(chapterId, EPinballChapterRedDotState.Read);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool IsChapterPassed(int chapterId)
	{
		if (chapterId == 0)
		{
			return true;
		}
		ChapterMap.TryGetValue(chapterId, out PinballChapterData value);
		if (value == null)
		{
			return false;
		}
		int[] levelIds = value.LevelIds;
		foreach (int levelId in levelIds)
		{
			if (!IsLevelPassed(levelId))
			{
				return false;
			}
		}
		return true;
	}

	public void AddAllGmUnlockLevelId()
	{
		foreach (int key in LevelRecordMap.Keys)
		{
			AddGmUnlockLevelId(key);
		}
	}

	public void AddGmUnlockLevelId(int levelId)
	{
		if (!GmUnlockLevelIdList.Contains(levelId))
		{
			GmUnlockLevelIdList.Add(levelId);
		}
	}

	public void RemoveAllGmUnlockLevelId()
	{
		GmUnlockLevelIdList = new List<int>();
	}

	public bool IsGmUnlockLevel(int levelId)
	{
		return GmUnlockLevelIdList.Contains(levelId);
	}

	public void UpdateLevelData(PinballLevelData data)
	{
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f8: Unknown result type (might be due to invalid IL or missing references)
		//IL_018d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0192: Unknown result type (might be due to invalid IL or missing references)
		//IL_0117: Unknown result type (might be due to invalid IL or missing references)
		//IL_011c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b6: Unknown result type (might be due to invalid IL or missing references)
		LevelRecordMap.TryGetValue(data.ConfigId, out PinballLevelRecordData value);
		if (value == null)
		{
			value = new PinballLevelRecordData();
			value.LevelId = data.ConfigId;
			value.ChapterId = GetChapterIdByLevel(data.ConfigId);
		}
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(data.ConfigId);
		PinballLevelRecordData pinballLevelRecordData = value;
		PinballLevelConfig value2 = pinballLevelConfigById.Value;
		pinballLevelRecordData.LevelShowType = (EPinballLevelShowType)value2.Type;
		if (value.LevelShowType == EPinballLevelShowType.Daily)
		{
			DailyConfigId = data.ConfigId;
		}
		CowLevel cowLevel = data.CowLevel;
		NormalLevel normalLevel = data.NormalLevel;
		TowerLevel towerLevel = data.TowerLevel;
		DailyLevel dailyLevel = data.DailyLevel;
		if (cowLevel != null)
		{
			int levelMaxScore = GetLevelMaxScore(data.ConfigId);
			if (cowLevel.LevelScore > 0)
			{
				bool flag = cowLevel.LevelScore >= levelMaxScore;
				value.PassStatus = ((!flag) ? EPinballLevelPassStatus.Finished : EPinballLevelPassStatus.Perfect);
			}
			else
			{
				value.PassStatus = EPinballLevelPassStatus.Unfinished;
			}
			value.LevelScore = cowLevel.LevelScore;
		}
		if (normalLevel != null)
		{
			int starByte = normalLevel.StarByte;
			value2 = pinballLevelConfigById.Value;
			int starCondLength = value2.StarCondLength;
			int[] array = new int[starCondLength];
			for (int i = 0; i < starCondLength; i++)
			{
				int num = i;
				value2 = pinballLevelConfigById.Value;
				array[num] = value2.StarCond(i);
			}
			int[] passedConditionIdsByStarByte = GetPassedConditionIdsByStarByte(starByte, array);
			int num2 = passedConditionIdsByStarByte.Length;
			int num3 = starCondLength;
			if (num2 > 0)
			{
				bool flag2 = num2 >= num3;
				value.PassStatus = ((!flag2) ? EPinballLevelPassStatus.Finished : EPinballLevelPassStatus.Perfect);
			}
			else
			{
				value.PassStatus = EPinballLevelPassStatus.Unfinished;
			}
			value.LevelStarConditionIds = passedConditionIdsByStarByte;
		}
		if (towerLevel != null)
		{
			int starByte2 = towerLevel.StarByte;
			value2 = pinballLevelConfigById.Value;
			int starCondLength2 = value2.StarCondLength;
			int[] array2 = new int[starCondLength2];
			for (int j = 0; j < starCondLength2; j++)
			{
				int num4 = j;
				value2 = pinballLevelConfigById.Value;
				array2[num4] = value2.StarCond(j);
			}
			int[] passedConditionIdsByStarByte2 = GetPassedConditionIdsByStarByte(starByte2, array2);
			int num5 = passedConditionIdsByStarByte2.Length;
			int num6 = starCondLength2;
			if (num5 > 0)
			{
				bool flag3 = num5 >= num6;
				value.PassStatus = ((!flag3) ? EPinballLevelPassStatus.Finished : EPinballLevelPassStatus.Perfect);
			}
			else
			{
				value.PassStatus = EPinballLevelPassStatus.Unfinished;
			}
			value.LevelStarConditionIds = passedConditionIdsByStarByte2;
			value.LevelPassedTime = towerLevel.CostTime;
		}
		if (dailyLevel != null)
		{
			RandomDailyLevelId = dailyLevel.RandomLevelId;
		}
		LevelRecordMap[data.ConfigId] = value;
	}

	public int GetDailyConfigId()
	{
		return DailyConfigId;
	}

	public int GetDailyRandomLevelId()
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		if (RandomDailyLevelId == 0)
		{
			Nullable pinballActivityConfigByActivityId = PinballConfig.Instance.GetPinballActivityConfigByActivityId(Id);
			if (pinballActivityConfigByActivityId.HasValue)
			{
				PinballActivity value = pinballActivityConfigByActivityId.Value;
				RandomDailyLevelId = value.DefaultDailyRandomId;
			}
		}
		return RandomDailyLevelId;
	}

	public int GetCurDailyRewardDropId()
	{
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		foreach (PinballLevelRecordData value in LevelRecordMap.Values)
		{
			bool flag = value.LevelShowType != EPinballLevelShowType.Daily;
			bool flag2 = value.PassStatus != EPinballLevelPassStatus.Unfinished;
			if (flag & flag2)
			{
				num++;
			}
		}
		IReadOnlyList<PinballDailyConfig> allPinballDailyConfigList = PinballConfig.Instance.GetAllPinballDailyConfigList();
		PinballDailyConfig val = allPinballDailyConfigList[0];
		int dailyClearDropId = val.DailyClearDropId;
		foreach (PinballDailyConfig item in allPinballDailyConfigList)
		{
			PinballDailyConfig current2 = item;
			if (num >= current2.LevelCompleteNum)
			{
				dailyClearDropId = current2.DailyClearDropId;
			}
		}
		return dailyClearDropId;
	}

	public PinballLevelRecordData? GetLevelData(int levelId)
	{
		LevelRecordMap.TryGetValue(levelId, out PinballLevelRecordData value);
		return value;
	}

	public List<PinballLevelRecordData> GetLevelDataListInChapter(int levelId)
	{
		List<PinballLevelRecordData> list = new List<PinballLevelRecordData>();
		PinballLevelRecordData levelData = GetLevelData(levelId);
		if (levelData == null)
		{
			return new List<PinballLevelRecordData>();
		}
		PinballChapterData chapterData = GetChapterData(levelData.ChapterId);
		if (chapterData == null)
		{
			return new List<PinballLevelRecordData>();
		}
		int[] levelIds = chapterData.LevelIds;
		foreach (int levelId2 in levelIds)
		{
			PinballLevelRecordData levelData2 = GetLevelData(levelId2);
			if (levelData2 != null)
			{
				list.Add(levelData2);
			}
		}
		return list;
	}

	public int GetLevelMaxStarNum(int levelId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(levelId);
		if (!pinballLevelConfigById.HasValue)
		{
			return 0;
		}
		PinballLevelConfig value = pinballLevelConfigById.Value;
		return value.StarCondLength;
	}

	private bool CheckStarConditionPassedByStarByte(int starByte, int conditionId)
	{
		if (conditionId <= 0)
		{
			return false;
		}
		return (starByte & (1 << conditionId)) > 0;
	}

	private int[] GetPassedConditionIdsByStarByte(int starByte, int[] conditionIds)
	{
		List<int> list = new List<int>();
		foreach (int num in conditionIds)
		{
			if (CheckStarConditionPassedByStarByte(starByte, num))
			{
				list.Add(num);
			}
		}
		return list.ToArray();
	}

	public int GetLevelMaxScore(int levelId)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(levelId);
		if (!pinballLevelConfigById.HasValue)
		{
			return 0;
		}
		int num = 0;
		int num2 = 0;
		while (true)
		{
			int num3 = num2;
			PinballLevelConfig value = pinballLevelConfigById.Value;
			if (num3 >= value.ScoreLevelRewardLength)
			{
				break;
			}
			value = pinballLevelConfigById.Value;
			Nullable val = value.ScoreLevelReward(num2);
			if (val.HasValue)
			{
				DicIntInt value2 = val.Value;
				int key = value2.Key;
				if (key > num)
				{
					num = key;
				}
			}
			num2++;
		}
		return num;
	}

	public EPinballChapterLevelLockStatus GetLevelLockStatus(int levelId)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		LevelRecordMap.TryGetValue(levelId, out PinballLevelRecordData value);
		if (value == null)
		{
			return EPinballChapterLevelLockStatus.Lock;
		}
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(levelId);
		if (!pinballLevelConfigById.HasValue)
		{
			return EPinballChapterLevelLockStatus.Lock;
		}
		PinballLevelConfig value2 = pinballLevelConfigById.Value;
		int preLevelIdsLength = value2.PreLevelIdsLength;
		int[] array = new int[preLevelIdsLength];
		for (int i = 0; i < preLevelIdsLength; i++)
		{
			int num = i;
			value2 = pinballLevelConfigById.Value;
			array[num] = value2.PreLevelIds(i);
		}
		if (!IsLevelsPassed(array))
		{
			return EPinballChapterLevelLockStatus.PreLock;
		}
		return EPinballChapterLevelLockStatus.Activated;
	}

	public string GetLevelPreConditionLockTexts(int levelId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(levelId);
		if (!pinballLevelConfigById.HasValue)
		{
			return "";
		}
		List<string> list = new List<string>();
		int num = 0;
		PinballLevelConfig value = pinballLevelConfigById.Value;
		int preLevelIdsLength = value.PreLevelIdsLength;
		for (int i = 0; i < preLevelIdsLength; i++)
		{
			value = pinballLevelConfigById.Value;
			int num2 = value.PreLevelIds(i);
			LevelRecordMap.TryGetValue(num2, out PinballLevelRecordData value2);
			if (value2 == null)
			{
				continue;
			}
			Nullable pinballLevelConfigById2 = PinballConfig.Instance.GetPinballLevelConfigById(num2);
			if (pinballLevelConfigById2.HasValue)
			{
				value = pinballLevelConfigById2.Value;
				string localTextNew = ConfigMultiTextLang.GetLocalTextNew(value.Name, (string)null);
				if (value2.PassStatus == EPinballLevelPassStatus.Unfinished && localTextNew != null)
				{
					list.Add(localTextNew);
					num++;
				}
			}
		}
		string text;
		switch (num)
		{
		case 0:
			return "";
		default:
			text = "Pinball_Level_UnlockInfo_01";
			break;
		case 1:
			text = "Pinball_Level_UnlockInfo";
			break;
		}
		return StringUtils.Format(ConfigMultiTextLang.GetLocalTextNew(text, (string)null), list.ToArray());
	}

	public bool IsLevelsPassed(int[] levelIdList)
	{
		foreach (int levelId in levelIdList)
		{
			if (!IsLevelPassed(levelId))
			{
				return false;
			}
		}
		return true;
	}

	public bool IsLevelPassed(int levelId)
	{
		if (levelId == 0)
		{
			return true;
		}
		LevelRecordMap.TryGetValue(levelId, out PinballLevelRecordData value);
		if (value == null)
		{
			return false;
		}
		return value.PassStatus != EPinballLevelPassStatus.Unfinished;
	}

	public int GetTitleTipId()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPinballActivityByActivityId.GetConfig(Id, true);
		if (!config.HasValue)
		{
			return 0;
		}
		PinballActivity valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.TitleTipId;
	}

	public bool IsRoleFunctionOpen()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPinballActivityByActivityId.GetConfig(Id, true);
		int num;
		if (!config.HasValue)
		{
			num = 0;
		}
		else
		{
			PinballActivity valueOrDefault = config.GetValueOrDefault();
			num = valueOrDefault.RoleFuncId;
		}
		int num2 = num;
		if (num2 == 0)
		{
			return true;
		}
		return FunctionModel.Instance.IsOpen(num2);
	}

	public void InitTaskData(List<ConditionTask> taskInfos)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ad: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (taskInfos == null)
		{
			return;
		}
		TaskDataMap.Clear();
		TimeLimitTaskDataMap.Clear();
		PermanentTaskDataMap.Clear();
		foreach (ConditionTask taskInfo in taskInfos)
		{
			PinballTaskData pinballTaskData = new PinballTaskData(taskInfo);
			Nullable pinballTaskConfigById = PinballConfig.Instance.GetPinballTaskConfigById(taskInfo.Id);
			if (pinballTaskConfigById.HasValue)
			{
				PinballTask value = pinballTaskConfigById.Value;
				string text = (pinballTaskData.QuestNameTextKey = value.TaskName ?? "");
				pinballTaskData.QuestName = ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? text;
				value = pinballTaskConfigById.Value;
				pinballTaskData.SetRewardList(value.DropId);
				value = pinballTaskConfigById.Value;
				pinballTaskData.TaskTab = (EPinballTaskTab)value.TaskTab;
				value = pinballTaskConfigById.Value;
				if (value.TaskType == 1)
				{
					TimeLimitTaskDataMap[taskInfo.Id] = pinballTaskData;
				}
				else
				{
					PermanentTaskDataMap[taskInfo.Id] = pinballTaskData;
				}
			}
			else
			{
				PermanentTaskDataMap[taskInfo.Id] = pinballTaskData;
			}
			TaskDataMap[taskInfo.Id] = pinballTaskData;
		}
	}

	public void UpdateTaskData(ConditionTask taskInfo)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		TaskDataMap.TryGetValue(taskInfo.Id, out PinballTaskData value);
		if (value != null)
		{
			value.UpdateTaskData(taskInfo);
			return;
		}
		PinballTaskData pinballTaskData = new PinballTaskData(taskInfo);
		Nullable pinballTaskConfigById = PinballConfig.Instance.GetPinballTaskConfigById(taskInfo.Id);
		if (pinballTaskConfigById.HasValue)
		{
			PinballTask value2 = pinballTaskConfigById.Value;
			string text = (pinballTaskData.QuestNameTextKey = value2.TaskName ?? "");
			pinballTaskData.QuestName = ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? text;
			value2 = pinballTaskConfigById.Value;
			pinballTaskData.SetRewardList(value2.DropId);
			value2 = pinballTaskConfigById.Value;
			pinballTaskData.TaskTab = (EPinballTaskTab)value2.TaskTab;
			value2 = pinballTaskConfigById.Value;
			if (value2.TaskType == 1)
			{
				TimeLimitTaskDataMap[taskInfo.Id] = pinballTaskData;
			}
			else
			{
				PermanentTaskDataMap[taskInfo.Id] = pinballTaskData;
			}
		}
		else
		{
			PermanentTaskDataMap[taskInfo.Id] = pinballTaskData;
		}
		TaskDataMap[taskInfo.Id] = pinballTaskData;
	}

	public List<PinballTaskData> GetTaskDataList()
	{
		List<PinballTaskData> list = new List<PinballTaskData>();
		foreach (PinballTaskData value in TaskDataMap.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public PinballTaskData? GetTaskDataById(int taskId)
	{
		TaskDataMap.TryGetValue(taskId, out PinballTaskData value);
		return value;
	}

	public List<PinballTaskData> GetTaskDataSortList()
	{
		List<PinballTaskData> list = new List<PinballTaskData>();
		foreach (PinballTaskData value in TaskDataMap.Values)
		{
			list.Add(value);
		}
		list.Sort((PinballTaskData a, PinballTaskData b) => TaskPriority(a) - TaskPriority(b));
		return list;
	}

	public List<PinballTaskData> GetTimeLimitTaskList()
	{
		List<PinballTaskData> list = new List<PinballTaskData>();
		foreach (PinballTaskData value in TimeLimitTaskDataMap.Values)
		{
			list.Add(value);
		}
		list.Sort((PinballTaskData a, PinballTaskData b) => TaskPriority(a) - TaskPriority(b));
		return list;
	}

	public List<PinballTaskData> GetPermanentTaskList()
	{
		List<PinballTaskData> list = new List<PinballTaskData>();
		foreach (PinballTaskData value in PermanentTaskDataMap.Values)
		{
			list.Add(value);
		}
		list.Sort((PinballTaskData a, PinballTaskData b) => TaskPriority(a) - TaskPriority(b));
		return list;
	}

	private int TaskPriority(PinballTaskData task)
	{
		if (task.IsUnclaimed)
		{
			return 0;
		}
		if (task.IsDoing)
		{
			return 1;
		}
		return 2;
	}

	public bool IsExistClaimableTask()
	{
		foreach (PinballTaskData value in TaskDataMap.Values)
		{
			if (value.IsUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public override bool GetExDataRedPointShowState()
	{
		return IsMainHubEntranceHasRedDot();
	}

	public List<int> GetClaimableTaskIdList()
	{
		List<int> list = new List<int>();
		foreach (PinballTaskData value in TaskDataMap.Values)
		{
			if (value.IsUnclaimed)
			{
				list.Add(value.Data.Id);
			}
		}
		return list;
	}

	public List<int> GetClaimablePermanentTaskIdList()
	{
		List<int> list = new List<int>();
		foreach (PinballTaskData value in PermanentTaskDataMap.Values)
		{
			if (value.IsUnclaimed && value.Data != null)
			{
				list.Add(value.Data.Id);
			}
		}
		return list;
	}

	public List<int> GetClaimableTimeLimitTaskIdListWithoutBigReward()
	{
		List<int> list = new List<int>();
		foreach (PinballTaskData value in TimeLimitTaskDataMap.Values)
		{
			if (value.IsUnclaimed && value.Data != null && value.TaskTab != EPinballTaskTab.BigReward)
			{
				list.Add(value.Data.Id);
			}
		}
		return list;
	}

	public (int claimed, int total) GetPermanentTaskProgress()
	{
		List<PinballTaskData> permanentTaskList = GetPermanentTaskList();
		int count = permanentTaskList.Count;
		int num = 0;
		foreach (PinballTaskData item in permanentTaskList)
		{
			if (item.IsFinished)
			{
				num++;
			}
		}
		return (claimed: num, total: count);
	}

	public (int claimed, int total) GetTimeLimitTaskProgress()
	{
		List<PinballTaskData> timeLimitTaskList = GetTimeLimitTaskList();
		int count = timeLimitTaskList.Count;
		int num = 0;
		foreach (PinballTaskData item in timeLimitTaskList)
		{
			if (item.IsFinished)
			{
				num++;
			}
		}
		return (claimed: num, total: count);
	}

	public bool IsTimeLimitTaskHasRedDot()
	{
		if (!CheckIfInRewardTime())
		{
			return false;
		}
		foreach (PinballTaskData value in TimeLimitTaskDataMap.Values)
		{
			if (value.IsUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPermanentTaskHasRedDot()
	{
		foreach (PinballTaskData value in PermanentTaskDataMap.Values)
		{
			if (value.IsUnclaimed)
			{
				return true;
			}
		}
		return false;
	}

	public bool IsShopEntranceHasRedDot()
	{
		if (ShopId <= 0)
		{
			return false;
		}
		foreach (PayShopGoods payShopTabDatum in PayShopModel.Instance.GetPayShopTabData((PayShopDefine.EPayShopTabType)ShopId, 1, isSort: false))
		{
			int goodsId = payShopTabDatum.GetGoodsId();
			if (goodsId > 0 && !NewFlagModel.Instance.HasNewFlag(ELocalStoragePlayerKey.PayShopTabItemChecked, goodsId))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsMainHubEntranceHasRedDot()
	{
		if (HasAnyNewChapterRedDot())
		{
			return true;
		}
		if (IsPreGuideQuestTaskRedDotActive())
		{
			return true;
		}
		if (IsPermanentTaskHasRedDot())
		{
			return true;
		}
		if (IsTimeLimitTaskHasRedDot())
		{
			return true;
		}
		if (FunctionModel.Instance.IsOpen(10153) && IsShopEntranceHasRedDot())
		{
			return true;
		}
		if (!IsRoleFunctionOpen())
		{
			return false;
		}
		foreach (int unlockRole in GetUnlockRoleList())
		{
			if (PinballModel.Instance.GetRoleRedDot(Id, unlockRole))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsPreGuideQuestTaskRedDotActive()
	{
		List<int> preGuideQuestIds = GetPreGuideQuestIds();
		if (preGuideQuestIds == null || preGuideQuestIds.Count == 0)
		{
			return false;
		}
		QuestNewModel instance = QuestNewModel.Instance;
		foreach (int item in preGuideQuestIds)
		{
			if (instance.CheckQuestRedDotDataState(item) == true)
			{
				return true;
			}
		}
		return false;
	}

	protected override bool GetExDataFinishShowState()
	{
		Dictionary<int, PinballTaskData> dictionary = (CheckIfInRewardTime() ? TaskDataMap : PermanentTaskDataMap);
		if (dictionary.Count <= 0)
		{
			return false;
		}
		foreach (PinballTaskData value in dictionary.Values)
		{
			if (!value.IsFinished)
			{
				return false;
			}
		}
		return true;
	}

	private void SortAndUpdateRank(List<PinballRankData> rankDataList)
	{
		rankDataList.Sort((PinballRankData a, PinballRankData b) => (a.TowerLevel != b.TowerLevel) ? (b.TowerLevel - a.TowerLevel) : (a.CostTime - b.CostTime));
		for (int num = 0; num < rankDataList.Count; num++)
		{
			rankDataList[num].Ranking = num + 1;
		}
	}

	private void SortAndUpdateInternalRank()
	{
		SortAndUpdateRank(RankDataList);
	}

	public void SetRankDataList(List<PinballRankData> rankDataList)
	{
		RankDataList.Clear();
		if (rankDataList != null)
		{
			foreach (PinballRankData rankData in rankDataList)
			{
				if (PinballRankData.IsValidServerRankData(rankData))
				{
					PinballRankData pinballRankData = new PinballRankData(isMyRank: false);
					pinballRankData.SetDataByServerInfo(rankData);
					RankDataList.Add(pinballRankData);
				}
			}
			SortAndUpdateInternalRank();
		}
		ConfigRankList = null;
	}

	public List<PinballRankData> GetRankList()
	{
		List<PinballRankData> list = new List<PinballRankData>();
		foreach (PinballRankData rankData in RankDataList)
		{
			list.Add(rankData);
		}
		if (MyRankData != null && MyRankData.HasData)
		{
			list.Add(MyRankData);
		}
		int count = list.Count;
		foreach (PinballRankData configRank in GetConfigRankList())
		{
			if (configRank.HasData && count < configRank.DisplayThreshold)
			{
				list.Add(configRank);
			}
		}
		SortAndUpdateRank(list);
		return list;
	}

	private List<PinballRankData> GetConfigRankList()
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (ConfigRankList != null)
		{
			return ConfigRankList;
		}
		ConfigRankList = new List<PinballRankData>();
		IReadOnlyList<PinballRank> allPinballRankConfigList = PinballConfig.Instance.GetAllPinballRankConfigList();
		if (allPinballRankConfigList != null)
		{
			foreach (PinballRank item in allPinballRankConfigList)
			{
				PinballRank current = item;
				int tower = current.Tower;
				PinballRankData pinballRankData = new PinballRankData(isMyRank: false);
				pinballRankData.SetDataByConfig(tower);
				if (pinballRankData.HasData)
				{
					ConfigRankList.Add(pinballRankData);
				}
			}
		}
		return ConfigRankList;
	}

	public void SetMyRankData(PinballRankData? rankData)
	{
		MyRankData = new PinballRankData(isMyRank: true);
		MyRankData.SetMyRankData(rankData);
	}

	public PinballRankData? GetMyRankData()
	{
		return MyRankData;
	}

	private (int LevelId, int TowerNum, int CostTime)? GetBestPassedTowerLevelContext()
	{
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		int num2 = 0;
		int item = 0;
		foreach (PinballLevelRecordData value in LevelRecordMap.Values)
		{
			if (value.LevelShowType == EPinballLevelShowType.Tower && value.PassStatus == EPinballLevelPassStatus.Perfect)
			{
				Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(value.LevelId);
				int num3;
				if (!pinballLevelConfigById.HasValue)
				{
					num3 = 0;
				}
				else
				{
					PinballLevelConfig valueOrDefault = pinballLevelConfigById.GetValueOrDefault();
					num3 = valueOrDefault.TowerNum;
				}
				int num4 = num3;
				if (num4 > num || (num4 == num && value.LevelId > num2))
				{
					num = num4;
					num2 = value.LevelId;
					item = value.LevelPassedTime;
				}
			}
		}
		if (num <= 0 || num2 <= 0)
		{
			return null;
		}
		return (num2, num, item);
	}

	private List<(int RoleId, int Level)> BuildRankFormationFromRoleIds(int[] roleIds)
	{
		List<(int, int)> list = new List<(int, int)>();
		foreach (int num in roleIds)
		{
			if (num != 0)
			{
				list.Add((num, GetRoleData(num)?.GetLevel() ?? 0));
			}
		}
		return list;
	}

	private int GetFormationGroupFromTowerLevelRecord(int towerLevel)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		PinballLevelConfig val;
		foreach (PinballLevelRecordData value in LevelRecordMap.Values)
		{
			if (value.LevelShowType != EPinballLevelShowType.Tower || value.PassStatus != EPinballLevelPassStatus.Perfect)
			{
				continue;
			}
			Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(value.LevelId);
			if (pinballLevelConfigById.HasValue)
			{
				val = pinballLevelConfigById.Value;
				if (val.TowerNum == towerLevel && (num == 0 || value.LevelId > num))
				{
					num = value.LevelId;
				}
			}
		}
		if (num <= 0)
		{
			return 0;
		}
		Nullable pinballLevelConfigById2 = PinballConfig.Instance.GetPinballLevelConfigById(num);
		if (!pinballLevelConfigById2.HasValue)
		{
			return 0;
		}
		val = pinballLevelConfigById2.GetValueOrDefault();
		return val.FormationGroup;
	}

	private int[] ResolveFormationRoleIdsForRank(int formationGroup)
	{
		LevelFormationMap.TryGetValue(formationGroup, out int[] value);
		if (value != null && value.Length != 0)
		{
			return value;
		}
		foreach (int[] value2 in LevelFormationMap.Values)
		{
			if (value2 != null && value2.Length != 0)
			{
				return value2;
			}
		}
		return Array.Empty<int>();
	}

	public void TryFillMyRankFormationFromLocal(PinballRankData rankData)
	{
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (!rankData.IsMyRank || rankData.Formation.Count > 0)
		{
			return;
		}
		int num = ((rankData.TowerLevel > 0) ? GetFormationGroupFromTowerLevelRecord(rankData.TowerLevel) : 0);
		if (num <= 0)
		{
			(int, int, int)? bestPassedTowerLevelContext = GetBestPassedTowerLevelContext();
			if (!bestPassedTowerLevelContext.HasValue)
			{
				return;
			}
			Nullable pinballLevelConfigById = PinballConfig.Instance.GetPinballLevelConfigById(bestPassedTowerLevelContext.Value.Item1);
			int num2;
			if (!pinballLevelConfigById.HasValue)
			{
				num2 = 0;
			}
			else
			{
				PinballLevelConfig valueOrDefault = pinballLevelConfigById.GetValueOrDefault();
				num2 = valueOrDefault.FormationGroup;
			}
			num = num2;
		}
		int[] roleIds = ResolveFormationRoleIdsForRank(num);
		rankData.Formation = BuildRankFormationFromRoleIds(roleIds);
	}

	public void ApplyLocalTowerRankFallbackToMyRank(PinballRankData rankData)
	{
		if (!rankData.HasData)
		{
			(int, int, int)? bestPassedTowerLevelContext = GetBestPassedTowerLevelContext();
			if (bestPassedTowerLevelContext.HasValue)
			{
				rankData.Name = FunctionModel.Instance.GetPlayerName() ?? "";
				rankData.TowerLevel = bestPassedTowerLevelContext.Value.Item2;
				rankData.CostTime = bestPassedTowerLevelContext.Value.Item3;
				rankData.HasData = true;
			}
		}
	}

	private void InitLevelFormationData(List<GroupFormation> dataList)
	{
		LevelFormationMap.Clear();
		foreach (GroupFormation data in dataList)
		{
			int[] array = new int[data.RoleIds.Count];
			for (int i = 0; i < data.RoleIds.Count; i++)
			{
				array[i] = data.RoleIds[i];
			}
			LevelFormationMap[data.LevelGroup] = array;
		}
	}

	public void UpDateLevelFormationData(GroupFormation data)
	{
		int[] array = new int[data.RoleIds.Count];
		for (int i = 0; i < data.RoleIds.Count; i++)
		{
			array[i] = data.RoleIds[i];
		}
		LevelFormationMap[data.LevelGroup] = array;
	}

	public string GetRecommendTaskTips()
	{
		return "Pinball_Activity_RecommendTaskTips";
	}

	public int GetRecommendTaskId()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPinballActivityByActivityId.GetConfig(Id, true);
		if (!config.HasValue)
		{
			return 0;
		}
		PinballActivity valueOrDefault = config.GetValueOrDefault();
		return valueOrDefault.RecommendTaskId;
	}

	public bool IsRecommendTaskFinished()
	{
		int recommendTaskId = GetRecommendTaskId();
		if (recommendTaskId == 0)
		{
			return true;
		}
		return QuestNewModel.Instance.CheckQuestFinished(recommendTaskId);
	}

	public string GetRecommendTaskDisplayName()
	{
		int recommendTaskId = GetRecommendTaskId();
		if (recommendTaskId == 0)
		{
			return "";
		}
		string questName = QuestNewModel.Instance.GetQuestName(recommendTaskId);
		if (questName != null)
		{
			return questName;
		}
		IQuest? questConfig = QuestNewModel.Instance.GetQuestConfig(recommendTaskId);
		string text = ((questConfig != null) ? questConfig.TidName : null);
		if (text != null)
		{
			return PublicUtil.Instance.GetConfigTextByKey(text) ?? "";
		}
		return "";
	}

	public void UpdateRoleWeaponRedDot()
	{
		RebuildWeaponMaxIndex();
		RoleWeaponMaxQualityMap.Clear();
		foreach (PinballRoleDataBase value in RoleDataMap.Values)
		{
			int id = value.GetId();
			RoleWeaponMaxQualityMap[id] = CalRoleWeaponMaxQuality(id);
			EventSystem.Instance.Emit(EEventName.RefreshPinballWeaponRedDot, id);
		}
	}

	private void RebuildWeaponMaxIndex()
	{
		CommonTypeMaxQualityMap.Clear();
		PersonTypeMaxQualityMap.Clear();
		foreach (PinballWeaponData value2 in WeaponDataMap.Values)
		{
			if (value2.RoleId != 0)
			{
				continue;
			}
			if (!value2.GetIsPersonWeapon())
			{
				CommonTypeMaxQualityMap.TryGetValue(value2.Type, out var value);
				if (value2.Quality > value)
				{
					CommonTypeMaxQualityMap[value2.Type] = value2.Quality;
				}
			}
			else
			{
				PersonTypeMaxQualityMap[value2.PersonType] = value2.Quality;
			}
		}
	}

	private int CalRoleWeaponMaxQuality(int roleId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		PinballRoleData roleData = GetRoleData(roleId);
		if (roleData == null || roleData.IsLocked())
		{
			return 0;
		}
		PinballRoleConfig config = roleData.GetConfig();
		int num = roleData.GetWeaponData()?.Quality ?? 0;
		PersonTypeMaxQualityMap.TryGetValue(config.PersonWeaponType, out var value);
		CommonTypeMaxQualityMap.TryGetValue(config.WeaponType, out var value2);
		int num2 = Math.Max(value, value2);
		if (num2 <= num)
		{
			return 0;
		}
		return num2;
	}

	public int GetRoleWeaponMaxQuality(int roleId)
	{
		RoleWeaponMaxQualityMap.TryGetValue(roleId, out var value);
		return value;
	}

	public bool GetRoleWeaponRedDot(int roleId)
	{
		return GetRoleWeaponMaxQuality(roleId) > 0;
	}
}
