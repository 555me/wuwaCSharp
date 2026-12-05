using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;

namespace CSharpScript.Game.Module.Kurotato.Data;

public class KurotatoActivityData : ActivityBaseData
{
	private int KurotatoConfigIdInternal;

	private readonly Dictionary<int, KurotatoLevelData> LevelMap = new Dictionary<int, KurotatoLevelData>();

	private readonly Dictionary<int, List<KurotatoLevelData>> LevelGroupMap = new Dictionary<int, List<KurotatoLevelData>>();

	private readonly Dictionary<int, KurotatoRoleData> RoleMap = new Dictionary<int, KurotatoRoleData>();

	private readonly List<KurotatoRoleData> RoleList = new List<KurotatoRoleData>();

	private readonly Dictionary<int, KurotatoItemData> ItemDataMap = new Dictionary<int, KurotatoItemData>();

	private readonly List<KurotatoItemData> ItemDataList = new List<KurotatoItemData>();

	private readonly List<IKurotatoMediumItemGridData> ItemGridItemDataList = new List<IKurotatoMediumItemGridData>();

	private readonly Dictionary<int, KurotatoWeaponData> WeaponDataMap = new Dictionary<int, KurotatoWeaponData>();

	private readonly List<KurotatoWeaponData> WeaponDataList = new List<KurotatoWeaponData>();

	private readonly List<IKurotatoMediumItemGridData> WeaponGridItemDataList = new List<IKurotatoMediumItemGridData>();

	private readonly Dictionary<int, KurotatoNormalRewardItemData> NormalRewardDataMap = new Dictionary<int, KurotatoNormalRewardItemData>();

	private readonly Dictionary<int, KurotatoLimitedTimeRewardItemData> LimitRewardDataMap = new Dictionary<int, KurotatoLimitedTimeRewardItemData>();

	private readonly Dictionary<int, List<KurotatoLimitedTimeRewardItemData>> TabIdToLimitRewardDataListMap = new Dictionary<int, List<KurotatoLimitedTimeRewardItemData>>();

	private int MilestoneItemId;

	private readonly HashSet<int> ScoreRewardReceivedIdSet = new HashSet<int>();

	public int KurotatoConfigId => KurotatoConfigIdInternal;

	protected override void OnInit(ActivityData data)
	{
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (data.KurotatoActivityData == null)
		{
			Log.Instance.Error((ELogModule)350, (ELogAuthor)72, "Kurotato活动数据不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		Nullable activityConfig = KurotatoConfig.Instance.GetActivityConfig(Id);
		int kurotatoConfigIdInternal;
		if (!activityConfig.HasValue)
		{
			kurotatoConfigIdInternal = 0;
		}
		else
		{
			KurotatoActivityConfig valueOrDefault = activityConfig.GetValueOrDefault();
			kurotatoConfigIdInternal = valueOrDefault.Id;
		}
		KurotatoConfigIdInternal = kurotatoConfigIdInternal;
		InitLevelData();
		InitRoleData();
		InitKurotatoItemData();
		InitKurotatoWeaponData();
	}

	protected override void PhraseEx(ActivityData data)
	{
		KurotatoActivityData kurotatoActivityData = data.KurotatoActivityData;
		if (kurotatoActivityData == null)
		{
			Log.Instance.Error((ELogModule)350, (ELogAuthor)72, "Kurotato活动数据不存在", default(ReadOnlySpan<(string, object)>));
			return;
		}
		UpdateLevelData((IList<KurotatoLevelInfo>)kurotatoActivityData.KurotatoLevelInfos);
		UpdateRoleData((IList<KurotatoRoleInfo>)kurotatoActivityData.KurotatoRoleInfos);
		UpdateKurotatoItemDataList((IList<int>)kurotatoActivityData.UnlockItems);
		UpdateKurotatoWeaponDataList((IList<int>)kurotatoActivityData.UnlockWeapons);
		InitKurotatoNormalRewardData((IList<ConditionTask>)kurotatoActivityData.ResTasks);
		InitKurotatoLimitRewardData((IList<ConditionTask>)kurotatoActivityData.LimitTasks);
		InitScoreRewardReceivedData((IList<int>)kurotatoActivityData.ScoreTasks);
	}

	protected override bool GetExDataFinishShowState()
	{
		if (!IsUnLock())
		{
			return false;
		}
		var (num, num2) = GetNormalRewardProgress();
		return num >= num2;
	}

	public override bool GetExDataRedPointShowState()
	{
		return IsActHaveRedDot();
	}

	public bool IsActHaveRedDot()
	{
		if (!IsNormalRewardViewHasRedDot() && !IsLimitTimeRewardViewHasRedDot() && !IsRoleHasRedDot() && !IsKurotatoItemHasRedDot() && !IsKurotatoWeaponHasRedDot() && !IsStageEntranceRedDot(EKurotatoLevelMode.Teach) && !IsStageEntranceRedDot(EKurotatoLevelMode.Endless))
		{
			return IsScoreRewardHasRedDot();
		}
		return true;
	}

	private void InitLevelData()
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		foreach (KurotatoLevel level in KurotatoConfig.Instance.GetLevelList())
		{
			KurotatoLevel current = level;
			KurotatoLevelData kurotatoLevelData = new KurotatoLevelData(current, Id);
			LevelMap[current.Id] = kurotatoLevelData;
			int levelGroup = current.LevelGroup;
			if (!LevelGroupMap.ContainsKey(levelGroup))
			{
				LevelGroupMap[levelGroup] = new List<KurotatoLevelData>();
			}
			LevelGroupMap[levelGroup].Add(kurotatoLevelData);
		}
		foreach (List<KurotatoLevelData> value in LevelGroupMap.Values)
		{
			value.Sort((KurotatoLevelData a, KurotatoLevelData b) => a.SortId - b.SortId);
		}
	}

	public KurotatoLevelData? GetKurotatoLevelData(int id)
	{
		if (!LevelMap.TryGetValue(id, out KurotatoLevelData value))
		{
			Log.Instance.Error((ELogModule)350, (ELogAuthor)72, "获取KurotatoLevelData失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return value;
	}

	public bool IsLevelUnLock(int id)
	{
		return GetKurotatoLevelData(id)?.IsUnLock ?? false;
	}

	public bool IsLevelFinished(int id)
	{
		return GetKurotatoLevelData(id)?.IsFinished ?? false;
	}

	public void UpdateLevelData(IList<KurotatoLevelInfo> levelInfoList, bool needEmit = false)
	{
		foreach (KurotatoLevelInfo levelInfo in levelInfoList)
		{
			KurotatoLevelData kurotatoLevelData = GetKurotatoLevelData(levelInfo.LevelId);
			if (kurotatoLevelData != null)
			{
				kurotatoLevelData.IsUnLock = levelInfo.IsUnlock;
				kurotatoLevelData.IsFinished = levelInfo.IsFinished;
				kurotatoLevelData.UnlockTime = MathUtils.Instance.LongToNumber(levelInfo.UnlockTime);
				if (levelInfo.EndlessLevelInfo != null && levelInfo.EndlessLevelInfo.PassRoleIds.Count > 0)
				{
					kurotatoLevelData.HistoryWave = levelInfo.EndlessLevelInfo.FinishWave;
					kurotatoLevelData.HistoryRoleId = levelInfo.EndlessLevelInfo.PassRoleIds[0];
					kurotatoLevelData.HistoryKillNum = levelInfo.EndlessLevelInfo.TotalKillCount;
				}
				KurotatoInstInfo instData = levelInfo.InstData;
				kurotatoLevelData.ArchivedData = ((instData != null && instData.RoleId != 0) ? instData : null);
			}
		}
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public (int, int) GetLevelProgress()
	{
		int num = 0;
		foreach (KurotatoLevelData value in LevelMap.Values)
		{
			if (value.IsFinished)
			{
				num++;
			}
		}
		return (num, LevelMap.Count);
	}

	public (int, int) GetLevelProgressByLevelGroup(int levelGroup)
	{
		int num = 0;
		if (!LevelGroupMap.TryGetValue(levelGroup, out List<KurotatoLevelData> value))
		{
			Log.Instance.Error((ELogModule)350, (ELogAuthor)72, "获取KurotatoLevelData列表失败,LevelGroup下不存在关卡", new ReadOnlySpan<(string, object)>(("LevelGroupId", (object)levelGroup)));
			return (0, 0);
		}
		foreach (KurotatoLevelData item in value)
		{
			if (item.IsFinished)
			{
				num++;
			}
		}
		return (num, value.Count);
	}

	public int GetLatestUnfinishedLevelId(int levelGroupId)
	{
		if (!LevelGroupMap.TryGetValue(levelGroupId, out List<KurotatoLevelData> value) || value.Count == 0)
		{
			Log.Instance.Error((ELogModule)350, (ELogAuthor)72, "获取KurotatoLevelData列表失败,LevelGroup下不存在关卡", new ReadOnlySpan<(string, object)>(("LevelGroupId", (object)levelGroupId)));
			return 0;
		}
		foreach (KurotatoLevelData item in value)
		{
			if (!item.IsFinished)
			{
				return item.Id;
			}
		}
		return value[value.Count - 1].Id;
	}

	public bool IsStageEntranceUnLock(EKurotatoLevelMode mode)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		if (mode == EKurotatoLevelMode.Teach)
		{
			return true;
		}
		Nullable levelGroupConfig = KurotatoConfig.Instance.GetLevelGroupConfig((int)mode);
		if (!levelGroupConfig.HasValue)
		{
			return false;
		}
		KurotatoLevelGroup value = levelGroupConfig.Value;
		KurotatoLevelData kurotatoLevelData = GetKurotatoLevelData(value.LevelId);
		if (kurotatoLevelData == null || !kurotatoLevelData.IsUnLock)
		{
			return false;
		}
		return true;
	}

	public bool IsStageEntranceRedDot(EKurotatoLevelMode mode)
	{
		if (!LevelGroupMap.TryGetValue((int)mode, out List<KurotatoLevelData> value) || value.Count == 0)
		{
			return false;
		}
		foreach (KurotatoLevelData item in value)
		{
			if (item.HasRedDot)
			{
				return true;
			}
		}
		return false;
	}

	public int GetCurrentEndlessModeWave()
	{
		if (!LevelGroupMap.TryGetValue(3, out List<KurotatoLevelData> value) || value.Count == 0)
		{
			return 0;
		}
		return value[0].HistoryWave;
	}

	public long GetEndlessLevelUnlockTime()
	{
		if (!LevelGroupMap.TryGetValue(3, out List<KurotatoLevelData> value) || value.Count == 0)
		{
			return 0L;
		}
		return value[0].UnlockTime;
	}

	public string GetCurrentScoreLevelIcon(int maxWave)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		foreach (KurotatoWaveLevel waveLevelConfig in KurotatoConfig.Instance.GetWaveLevelConfigList())
		{
			KurotatoWaveLevel current = waveLevelConfig;
			if (current.WaveRange(0) <= maxWave && maxWave <= current.WaveRange(1))
			{
				return current.Icon;
			}
		}
		return "";
	}

	public int GetNextLevelId(int currentLevelId)
	{
		KurotatoLevelData kurotatoLevelData = GetKurotatoLevelData(currentLevelId);
		if (kurotatoLevelData == null)
		{
			return 0;
		}
		if (!LevelGroupMap.TryGetValue(kurotatoLevelData.LevelGroup, out List<KurotatoLevelData> value))
		{
			return 0;
		}
		int num = value.FindIndex((KurotatoLevelData level) => level.Id == currentLevelId);
		if (num < 0 || num >= value.Count - 1)
		{
			return 0;
		}
		return value[num + 1].Id;
	}

	private void InitRoleData()
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		EPlayerGender playerGender = PlayerInfoModel.Instance.GetPlayerGender();
		foreach (KurotatoCharacter item in KurotatoConfig.Instance.GetCharacterListByActivityId(KurotatoConfigId))
		{
			KurotatoCharacter current = item;
			KurotatoRoleData kurotatoRoleData = new KurotatoRoleData(current, Id);
			RoleMap[current.Id] = kurotatoRoleData;
			if (CheckRoleIsValid((EKurotatoRoleType)current.Type, playerGender))
			{
				RoleList.Add(kurotatoRoleData);
			}
		}
		RoleList.Sort((KurotatoRoleData a, KurotatoRoleData b) => a.SortId - b.SortId);
	}

	private bool CheckRoleIsValid(EKurotatoRoleType type, EPlayerGender gender)
	{
		if (type == EKurotatoRoleType.Normal || (type == EKurotatoRoleType.MainRoleMale && gender == EPlayerGender.Male) || (type == EKurotatoRoleType.MainRoleFemale && gender == EPlayerGender.Female))
		{
			return true;
		}
		return false;
	}

	public KurotatoRoleData? GetKurotatoRoleData(int id)
	{
		if (!RoleMap.TryGetValue(id, out KurotatoRoleData value))
		{
			Log.Instance.Error((ELogModule)350, (ELogAuthor)72, "获取KurotatoRoleData失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return value;
	}

	public void UpdateRoleData(IList<KurotatoRoleInfo> roleInfoList, bool needEmit = false)
	{
		foreach (KurotatoRoleInfo roleInfo in roleInfoList)
		{
			KurotatoRoleData kurotatoRoleData = GetKurotatoRoleData(roleInfo.RoleId);
			if (kurotatoRoleData != null)
			{
				kurotatoRoleData.IsUnLock = roleInfo.IsUnlock;
				kurotatoRoleData.HistoryWave = roleInfo.MaxFinishWave;
				kurotatoRoleData.HistoryKillNum = roleInfo.KillCount;
				KurotatoInstInfo instData = roleInfo.InstData;
				kurotatoRoleData.ArchivedData = ((instData != null && instData.RoleId != 0) ? instData : null);
			}
		}
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
			EventSystem.Instance.Emit(EEventName.OnRefreshKurotatoRoleRedDot);
		}
	}

	public List<KurotatoRoleData> GetKurotatoRoleList()
	{
		return RoleList;
	}

	public List<int> GetKurotatoRoleListInLevel(List<int> limitRoleList, List<int> recommendRoleList)
	{
		List<int> list = new List<int>(RoleList.Count);
		foreach (KurotatoRoleData role in RoleList)
		{
			list.Add(role.Id);
		}
		list.Sort((int a, int b) =>
		{
			bool flag = limitRoleList.Contains(a);
			bool flag2 = limitRoleList.Contains(b);
			if (flag != flag2)
			{
				if (!flag)
				{
					return 1;
				}
				return -1;
			}
			bool flag3 = recommendRoleList.Contains(a);
			bool flag4 = recommendRoleList.Contains(b);
			if (flag3 != flag4)
			{
				if (!flag3)
				{
					return 1;
				}
				return -1;
			}
			KurotatoRoleData kurotatoRoleData = GetKurotatoRoleData(a);
			KurotatoRoleData kurotatoRoleData2 = GetKurotatoRoleData(b);
			if (kurotatoRoleData.HasRoleSelectRedDot != kurotatoRoleData2.HasRoleSelectRedDot)
			{
				if (!kurotatoRoleData.HasRoleSelectRedDot)
				{
					return 1;
				}
				return -1;
			}
			return (kurotatoRoleData.IsUnLock != kurotatoRoleData2.IsUnLock) ? ((!kurotatoRoleData.IsUnLock) ? 1 : (-1)) : (kurotatoRoleData.SortId - kurotatoRoleData2.SortId);
		});
		return list;
	}

	public bool IsRoleHasRedDot()
	{
		foreach (KurotatoRoleData value in RoleMap.Values)
		{
			if (value.HasHandBookRedDot)
			{
				return true;
			}
		}
		return false;
	}

	public void ReadRoleRedDot()
	{
		if (!IsRoleHasRedDot())
		{
			return;
		}
		foreach (KurotatoRoleData value in RoleMap.Values)
		{
			if (value.HasHandBookRedDot)
			{
				value.ReadHandBookRedDot(emitEvent: false);
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		EventSystem.Instance.Emit(EEventName.OnRefreshKurotatoRoleRedDot);
	}

	public (int, int) GetRoleUnlockNum()
	{
		int num = 0;
		foreach (KurotatoRoleData role in RoleList)
		{
			if (role.IsUnLock)
			{
				num++;
			}
		}
		return (num, RoleList.Count);
	}

	private void InitKurotatoItemData()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KurotatoHandbook> kurotatoHandBookListByActivityIdAndType = KurotatoConfig.Instance.GetKurotatoHandBookListByActivityIdAndType(KurotatoConfigId, EKurotatoHandBookType.Item);
		if (kurotatoHandBookListByActivityIdAndType == null)
		{
			Log.Instance.Error((ELogModule)350, (ELogAuthor)72, "获取KurotatoHandbook道具列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)Id)));
			return;
		}
		foreach (KurotatoHandbook item in kurotatoHandBookListByActivityIdAndType)
		{
			KurotatoHandbook current = item;
			Nullable itemConfigByItemId = KurotatoConfig.Instance.GetItemConfigByItemId(current.Index);
			if (!itemConfigByItemId.HasValue)
			{
				Log.Instance.Error((ELogModule)350, (ELogAuthor)72, "获取KurotatoItem配置失败", new ReadOnlySpan<(string, object)>(("index", (object)current.Index)));
				continue;
			}
			KurotatoItemData kurotatoItemData = new KurotatoItemData(itemConfigByItemId.Value, Id);
			Dictionary<int, KurotatoItemData> itemDataMap = ItemDataMap;
			KurotatoItem value = itemConfigByItemId.Value;
			itemDataMap[value.Id] = kurotatoItemData;
			ItemDataList.Add(kurotatoItemData);
		}
	}

	public void UpdateKurotatoItemDataList(IList<int> itemIdList, bool needEmit = false)
	{
		foreach (int itemId in itemIdList)
		{
			UpdateKurotatoItemData(itemId);
		}
		SortItemDataList();
		ItemGridItemDataList.Clear();
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
			EventSystem.Instance.Emit(EEventName.OnRefreshKurotatoWeaponAndPropRedDot);
		}
	}

	public void UpdateKurotatoItemData(int itemId)
	{
		KurotatoItemData kurotatoItemData = GetKurotatoItemData(itemId);
		if (kurotatoItemData != null)
		{
			kurotatoItemData.IsUnLock = true;
		}
	}

	private void SortItemDataList()
	{
		ItemDataList.Sort((KurotatoItemData a, KurotatoItemData b) =>
		{
			if (a.IsUnLock != b.IsUnLock)
			{
				if (!a.IsUnLock)
				{
					return 1;
				}
				return -1;
			}
			return (a.Quality != b.Quality) ? (b.Quality - a.Quality) : (a.Id - b.Id);
		});
	}

	public KurotatoItemData? GetKurotatoItemData(int id)
	{
		if (!ItemDataMap.TryGetValue(id, out KurotatoItemData value))
		{
			return null;
		}
		return value;
	}

	public (int, int) GetItemUnlockNum()
	{
		int num = 0;
		foreach (KurotatoItemData itemData in ItemDataList)
		{
			if (itemData.IsUnLock)
			{
				num++;
			}
		}
		return (num, ItemDataList.Count);
	}

	public bool IsKurotatoItemHasRedDot()
	{
		foreach (KurotatoItemData value in ItemDataMap.Values)
		{
			if (value.HasRedDot)
			{
				return true;
			}
		}
		return false;
	}

	public void ReadKurotatoItemRedDot()
	{
		if (!IsKurotatoItemHasRedDot())
		{
			return;
		}
		foreach (KurotatoItemData value in ItemDataMap.Values)
		{
			value.ReadRedDot(emitEvent: false);
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		EventSystem.Instance.Emit(EEventName.OnRefreshKurotatoWeaponAndPropRedDot);
	}

	public List<IKurotatoMediumItemGridData> GetKurotatoItemList()
	{
		if (ItemGridItemDataList.Count > 0)
		{
			return ItemGridItemDataList;
		}
		foreach (KurotatoItemData itemData in ItemDataList)
		{
			KurotatoMediumItemGridData item = new KurotatoMediumItemGridData
			{
				Id = itemData.Id,
				Type = EKurotatoCardType.Item,
				IncId = 0,
				Count = 0
			};
			ItemGridItemDataList.Add(item);
		}
		return ItemGridItemDataList;
	}

	private void InitKurotatoWeaponData()
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<KurotatoHandbook> kurotatoHandBookListByActivityIdAndType = KurotatoConfig.Instance.GetKurotatoHandBookListByActivityIdAndType(KurotatoConfigId, EKurotatoHandBookType.Weapon);
		if (kurotatoHandBookListByActivityIdAndType == null)
		{
			Log.Instance.Error((ELogModule)350, (ELogAuthor)72, "获取KurotatoHandbook武器列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)Id)));
			return;
		}
		foreach (KurotatoHandbook item in kurotatoHandBookListByActivityIdAndType)
		{
			KurotatoHandbook current = item;
			Nullable weaponConfigByWeaponId = KurotatoConfig.Instance.GetWeaponConfigByWeaponId(current.Index);
			if (!weaponConfigByWeaponId.HasValue)
			{
				Log.Instance.Error((ELogModule)350, (ELogAuthor)72, "获取KurotatoWeapon配置失败", new ReadOnlySpan<(string, object)>(("index", (object)current.Index)));
				continue;
			}
			KurotatoWeaponData kurotatoWeaponData = new KurotatoWeaponData(weaponConfigByWeaponId.Value, Id);
			Dictionary<int, KurotatoWeaponData> weaponDataMap = WeaponDataMap;
			KurotatoWeapon value = weaponConfigByWeaponId.Value;
			weaponDataMap[value.Id] = kurotatoWeaponData;
			WeaponDataList.Add(kurotatoWeaponData);
		}
	}

	private void SortWeaponDataList()
	{
		WeaponDataList.Sort((KurotatoWeaponData a, KurotatoWeaponData b) =>
		{
			if (a.IsUnLock != b.IsUnLock)
			{
				if (!a.IsUnLock)
				{
					return 1;
				}
				return -1;
			}
			return (a.Quality != b.Quality) ? (b.Quality - a.Quality) : (a.Id - b.Id);
		});
	}

	public void UpdateKurotatoWeaponDataList(IList<int> itemIdList, bool needEmit = false)
	{
		foreach (int itemId in itemIdList)
		{
			UpdateKurotatoWeaponData(itemId);
		}
		SortWeaponDataList();
		WeaponGridItemDataList.Clear();
		if (needEmit)
		{
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
			EventSystem.Instance.Emit(EEventName.OnRefreshKurotatoWeaponAndPropRedDot);
		}
	}

	public void UpdateKurotatoWeaponData(int itemId)
	{
		KurotatoWeaponData kurotatoWeaponData = GetKurotatoWeaponData(itemId);
		if (kurotatoWeaponData != null)
		{
			kurotatoWeaponData.IsUnLock = true;
		}
	}

	public KurotatoWeaponData? GetKurotatoWeaponData(int id)
	{
		if (!WeaponDataMap.TryGetValue(id, out KurotatoWeaponData value))
		{
			return null;
		}
		return value;
	}

	public (int, int) GetWeaponUnlockNum()
	{
		int num = 0;
		foreach (KurotatoWeaponData weaponData in WeaponDataList)
		{
			if (weaponData.IsUnLock)
			{
				num++;
			}
		}
		return (num, WeaponDataList.Count);
	}

	public bool IsKurotatoWeaponHasRedDot()
	{
		foreach (KurotatoWeaponData value in WeaponDataMap.Values)
		{
			if (value.HasRedDot)
			{
				return true;
			}
		}
		return false;
	}

	public void ReadKurotatoWeaponRedDot()
	{
		if (!IsKurotatoWeaponHasRedDot())
		{
			return;
		}
		foreach (KurotatoWeaponData value in WeaponDataMap.Values)
		{
			value.ReadRedDot(emitEvent: false);
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		EventSystem.Instance.Emit(EEventName.OnRefreshKurotatoWeaponAndPropRedDot);
	}

	public List<IKurotatoMediumItemGridData> GetKurotatoWeaponList()
	{
		if (WeaponGridItemDataList.Count > 0)
		{
			return WeaponGridItemDataList;
		}
		foreach (KurotatoWeaponData weaponData in WeaponDataList)
		{
			KurotatoMediumItemGridData item = new KurotatoMediumItemGridData
			{
				Id = weaponData.Id,
				Type = EKurotatoCardType.Weapon,
				IncId = 0,
				Count = 0
			};
			WeaponGridItemDataList.Add(item);
		}
		return WeaponGridItemDataList;
	}

	private void InitKurotatoNormalRewardData(IList<ConditionTask> taskList)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Expected I4, but got Unknown
		NormalRewardDataMap.Clear();
		foreach (ConditionTask task in taskList)
		{
			KurotatoNormalRewardItemData value = new KurotatoNormalRewardItemData(task.Id, task.Current, task.Target, (int)task.Status);
			NormalRewardDataMap[task.Id] = value;
		}
	}

	private void InitKurotatoLimitRewardData(IList<ConditionTask> taskList)
	{
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Expected I4, but got Unknown
		LimitRewardDataMap.Clear();
		TabIdToLimitRewardDataListMap.Clear();
		foreach (ConditionTask task in taskList)
		{
			KurotatoLimitedTimeRewardItemData kurotatoLimitedTimeRewardItemData = new KurotatoLimitedTimeRewardItemData(task.Id, task.Current, task.Target, (int)task.Status);
			LimitRewardDataMap[task.Id] = kurotatoLimitedTimeRewardItemData;
			int tabId = kurotatoLimitedTimeRewardItemData.GetTabId();
			if (!TabIdToLimitRewardDataListMap.ContainsKey(tabId))
			{
				TabIdToLimitRewardDataListMap[tabId] = new List<KurotatoLimitedTimeRewardItemData>();
			}
			TabIdToLimitRewardDataListMap[tabId].Add(kurotatoLimitedTimeRewardItemData);
		}
	}

	public void UpdateNormalRewardData(IList<ConditionTask> taskList)
	{
		foreach (ConditionTask task in taskList)
		{
			if (NormalRewardDataMap.TryGetValue(task.Id, out KurotatoNormalRewardItemData value))
			{
				value.Refresh(task);
			}
		}
		EventSystem.Instance.Emit(EEventName.OnRefreshKurotatoNormalRewardData);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void UpdateLimitTimeRewardData(IList<ConditionTask> taskList)
	{
		foreach (ConditionTask task in taskList)
		{
			if (LimitRewardDataMap.TryGetValue(task.Id, out KurotatoLimitedTimeRewardItemData value))
			{
				value.Refresh(task);
			}
		}
		EventSystem.Instance.Emit(EEventName.OnRefreshKurotatoLimitRewardData);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void SetNormalRewardReceived(List<int> idList)
	{
		foreach (int id in idList)
		{
			if (NormalRewardDataMap.TryGetValue(id, out KurotatoNormalRewardItemData value))
			{
				value.Status = EKurotatoRewardStatus.Taken;
			}
		}
		EventSystem.Instance.Emit(EEventName.OnRefreshKurotatoNormalRewardData);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void SetLimitTimeRewardReceived(List<int> idList)
	{
		foreach (int id in idList)
		{
			if (LimitRewardDataMap.TryGetValue(id, out KurotatoLimitedTimeRewardItemData value))
			{
				value.Status = EKurotatoRewardStatus.Taken;
			}
		}
		EventSystem.Instance.Emit(EEventName.OnRefreshKurotatoLimitRewardData);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool IsNormalRewardViewHasRedDot()
	{
		foreach (KurotatoNormalRewardItemData value in NormalRewardDataMap.Values)
		{
			if (value.Status == EKurotatoRewardStatus.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	public KurotatoNormalRewardItemData? GetNormalRewardData(int id)
	{
		if (!NormalRewardDataMap.TryGetValue(id, out KurotatoNormalRewardItemData value))
		{
			return null;
		}
		return value;
	}

	public List<KurotatoNormalRewardItemData> GetNormalRewardDataList()
	{
		return new List<KurotatoNormalRewardItemData>(NormalRewardDataMap.Values);
	}

	public List<int> GetNormalRewardCanClaimableIdList()
	{
		List<int> list = new List<int>();
		foreach (KurotatoNormalRewardItemData value in NormalRewardDataMap.Values)
		{
			if (value.Status == EKurotatoRewardStatus.CanReceive)
			{
				list.Add(value.Id);
			}
		}
		return list;
	}

	public (int, int) GetNormalRewardProgress()
	{
		int num = 0;
		int count = NormalRewardDataMap.Count;
		foreach (KurotatoNormalRewardItemData value in NormalRewardDataMap.Values)
		{
			if (value.Status == EKurotatoRewardStatus.Taken)
			{
				num++;
			}
		}
		return (num, count);
	}

	public int GetCurrentMilestone()
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (MilestoneItemId == 0)
		{
			Nullable activityConfig = KurotatoModel.Instance.GetActivityConfig();
			int milestoneItemId;
			if (!activityConfig.HasValue)
			{
				milestoneItemId = 0;
			}
			else
			{
				KurotatoActivityConfig valueOrDefault = activityConfig.GetValueOrDefault();
				milestoneItemId = valueOrDefault.ScoreItem;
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
		EventSystem.Instance.Emit(EEventName.OnRefreshKurotatoLimitRewardData);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public bool IsScoreRewardCanReceived(int id)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable kurotatoScoreAwardConfigById = KurotatoConfig.Instance.GetKurotatoScoreAwardConfigById(id);
		if (!kurotatoScoreAwardConfigById.HasValue)
		{
			return false;
		}
		int currentMilestone = GetCurrentMilestone();
		KurotatoScoreAward value = kurotatoScoreAwardConfigById.Value;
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
		IReadOnlyList<KurotatoScoreAward> allKurotatoScoreAwardConfig = KurotatoConfig.Instance.GetAllKurotatoScoreAwardConfig();
		for (int num = allKurotatoScoreAwardConfig.Count - 1; num >= 0; num--)
		{
			KurotatoScoreAward val = allKurotatoScoreAwardConfig[num];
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
		foreach (KurotatoScoreAward item in KurotatoConfig.Instance.GetAllKurotatoScoreAwardConfig())
		{
			KurotatoScoreAward current = item;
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
		foreach (KurotatoScoreAward item in KurotatoConfig.Instance.GetAllKurotatoScoreAwardConfig())
		{
			KurotatoScoreAward current = item;
			if (IsScoreRewardCanReceived(current.Id))
			{
				return true;
			}
		}
		return false;
	}

	public bool IsLimitTimeRewardViewHasRedDot()
	{
		foreach (KurotatoLimitedTimeRewardItemData value in LimitRewardDataMap.Values)
		{
			if (value.Status == EKurotatoRewardStatus.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	public List<KurotatoLimitedTimeRewardItemData> GetLimitedTimeTaskListByTabId(int tabId)
	{
		if (!TabIdToLimitRewardDataListMap.TryGetValue(tabId, out List<KurotatoLimitedTimeRewardItemData> value))
		{
			return new List<KurotatoLimitedTimeRewardItemData>();
		}
		return new List<KurotatoLimitedTimeRewardItemData>(value);
	}

	public List<int> GetLimitedTimeTaskCanClaimableIdListByTabId(int tabId)
	{
		if (!TabIdToLimitRewardDataListMap.TryGetValue(tabId, out List<KurotatoLimitedTimeRewardItemData> value))
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (KurotatoLimitedTimeRewardItemData item in value)
		{
			if (item.Status == EKurotatoRewardStatus.CanReceive)
			{
				list.Add(item.Id);
			}
		}
		return list;
	}

	public bool IsLimitedTimeTaskTabHasAnyClaimable(int tabId)
	{
		if (!TabIdToLimitRewardDataListMap.TryGetValue(tabId, out List<KurotatoLimitedTimeRewardItemData> value) || value.Count <= 0)
		{
			return false;
		}
		foreach (KurotatoLimitedTimeRewardItemData item in value)
		{
			if (item.Status == EKurotatoRewardStatus.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	public KurotatoLimitedTimeRewardItemData? GetLimitedTimeTaskRewardTaskData(int id)
	{
		if (!LimitRewardDataMap.TryGetValue(id, out KurotatoLimitedTimeRewardItemData value))
		{
			return null;
		}
		return value;
	}

	public (int, int) GetLimitedTimeRewardProgress()
	{
		int num = 0;
		int count = LimitRewardDataMap.Count;
		foreach (KurotatoLimitedTimeRewardItemData value in LimitRewardDataMap.Values)
		{
			if (value.Status == EKurotatoRewardStatus.Taken)
			{
				num++;
			}
		}
		return (num, count);
	}

	public (int, int) GetLimitedTimeTabRewardProgress(int tabId)
	{
		if (!TabIdToLimitRewardDataListMap.TryGetValue(tabId, out List<KurotatoLimitedTimeRewardItemData> value))
		{
			return (0, 0);
		}
		int num = 0;
		int count = value.Count;
		foreach (KurotatoLimitedTimeRewardItemData item in value)
		{
			if (item.Status == EKurotatoRewardStatus.Taken)
			{
				num++;
			}
		}
		return (num, count);
	}
}
