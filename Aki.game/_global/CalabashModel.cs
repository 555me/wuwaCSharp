using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Ui;

[Model(0)]
public class CalabashModel : ModelBase
{
	public bool OnlyShowBattleFettersTab;

	public int? OnlyMonsterCostShowMaxLevel;

	public int[]? OnlyShowPhantomFetterGroupIdList;

	private CalabashInstance? CalabashInstanceInternal;

	private Dictionary<int, CalabashDevelopRewardData>? CalabashDevelopRewardDataMap;

	private HashSet<int>? MonsterIdRecordSet;

	private List<int>? MonsterIdRecordList;

	public bool HideVisionRecoveryConfirmBox;

	public bool IsNeedRefineSubConfirmBox;

	public int DirectionalFusionTime;

	public int DirectionalFusionTimeMax;

	public int DirectionalFusionTargetFetterGroup;

	private readonly List<VisionUnlockQualityData> UnlockTipsList;

	private static CalabashModel? _Instance;

	public CalabashInstance CalabashInstance
	{
		get
		{
			return CalabashInstanceInternal;
		}
		set
		{
			CalabashInstanceInternal = value;
		}
	}

	public List<VisionUnlockQualityData> CalabashUnlockTipsList => UnlockTipsList;

	public static CalabashModel Instance => _Instance;

	public CalabashModel()
	{
		UnlockTipsList = new List<VisionUnlockQualityData>();
	}

	protected override bool OnInit()
	{
		DirectionalFusionTimeMax = ConfigCommonParamById.GetIntConfig("PhantomDirectRefiningWeekTimes").Value;
		DirectionalFusionTargetFetterGroup = 1;
		return true;
	}

	private void InitCalabashInstance()
	{
		CalabashInstance = new CalabashInstance();
		InitCalabashDevelopRewardData();
		InitMonsterIdRecord();
	}

	private void InitCalabashDevelopRewardData()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<CalabashDevelopReward>? calabashDevelopList = CalabashConfig.Instance.GetCalabashDevelopList();
		if (CalabashDevelopRewardDataMap == null)
		{
			CalabashDevelopRewardDataMap = new Dictionary<int, CalabashDevelopRewardData>();
		}
		foreach (CalabashDevelopReward item in calabashDevelopList)
		{
			CalabashDevelopReward current = item;
			Nullable monsterInfoConfig = MonsterInfoConfig.Instance.GetMonsterInfoConfig(current.MonsterInfoId);
			CalabashDevelopReward developReward = current;
			MonsterInfo value = monsterInfoConfig.Value;
			CalabashDevelopRewardData value2 = new CalabashDevelopRewardData(developReward, value.Name);
			if (current.IsShow)
			{
				CalabashDevelopRewardDataMap[current.MonsterId] = value2;
			}
		}
	}

	public void UpdateCalabashDevelopRewardData()
	{
		foreach (KeyValuePair<int, List<ICalabashDevelopConditionState>> unlockCalabashDevelopReward in GetUnlockCalabashDevelopRewards())
		{
			CalabashDevelopRewardData calabashDevelopRewardData = CalabashDevelopRewardDataMap[unlockCalabashDevelopReward.Key];
			calabashDevelopRewardData.UnlockData = true;
			calabashDevelopRewardData.SetUnlockConditionMap(unlockCalabashDevelopReward.Value);
			calabashDevelopRewardData.RewardNumData = unlockCalabashDevelopReward.Value.Count;
		}
		EventSystem.Instance.Emit(EEventName.HasCalabashExp);
	}

	public CalabashDevelopRewardData[] GetCalabashDevelopRewardSortData()
	{
		List<CalabashDevelopRewardData> list = new List<CalabashDevelopRewardData>();
		foreach (CalabashDevelopRewardData value in CalabashDevelopRewardDataMap.Values)
		{
			list.Add(value);
		}
		list.Sort(SortByDevelopRewardSortId);
		return list.ToArray();
	}

	private int SortByDevelopRewardSortId(CalabashDevelopRewardData a, CalabashDevelopRewardData b)
	{
		return a.DevelopReward.SortId - b.DevelopReward.SortId;
	}

	public void SetCalabashInstanceBaseInfo(CalabashMsg baseInfo)
	{
		if (CalabashInstance == null)
		{
			InitCalabashInstance();
		}
		CalabashInstance.SetBaseInfo(baseInfo);
	}

	public void SetCalabashInstanceConfigInfo(CalabashCfg configInfo)
	{
		if (CalabashInstance == null)
		{
			InitCalabashInstance();
		}
		CalabashInstance.SetConfigInfo(configInfo);
	}

	public void InitMonsterIdRecord()
	{
		MonsterIdRecordList = LocalStorage.GetPlayer<List<int>>(ELocalStoragePlayerKey.CalabashCollect) ?? new List<int>();
		MonsterIdRecordSet = new HashSet<int>();
		foreach (int monsterIdRecord in MonsterIdRecordList)
		{
			MonsterIdRecordSet.Add(monsterIdRecord);
		}
	}

	public void SetCalabashLevel(int level)
	{
		CalabashInstance.CalabashCurrentLevel = level;
		EventSystem.Instance.Emit(EEventName.CalabashLevelUpdate);
	}

	public int GetCalabashLevel()
	{
		return CalabashInstance.CalabashCurrentLevel;
	}

	public int GetCalabashMaxLevel()
	{
		return CalabashInstance.CalabashMaxLevel;
	}

	public int GetIdentifyGuaranteeCount()
	{
		return CalabashInstance.IdentifyGuaranteeCount;
	}

	public int GetLowCostIdentifyGuaranteeCount()
	{
		return CalabashInstance.LowCostIdentifyGuaranteeCount;
	}

	public int GetLeftIntensifyCaptureGuarantee()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int calabashCurrentLevel = CalabashInstance.CalabashCurrentLevel;
		Nullable calabashConfigByLevel = CalabashConfig.Instance.GetCalabashConfigByLevel(calabashCurrentLevel);
		int num;
		if (!calabashConfigByLevel.HasValue)
		{
			num = 0;
		}
		else
		{
			CalabashLevel valueOrDefault = calabashConfigByLevel.GetValueOrDefault();
			num = valueOrDefault.IntensifyCaptureGuarantee;
		}
		int identifyGuaranteeCount = GetIdentifyGuaranteeCount();
		return Math.Max(num - identifyGuaranteeCount, 0);
	}

	public int GetLeftLowCostIntensifyCaptureGuarantee()
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		int calabashCurrentLevel = CalabashInstance.CalabashCurrentLevel;
		Nullable calabashConfigByLevel = CalabashConfig.Instance.GetCalabashConfigByLevel(calabashCurrentLevel);
		int num;
		if (!calabashConfigByLevel.HasValue)
		{
			num = 0;
		}
		else
		{
			CalabashLevel valueOrDefault = calabashConfigByLevel.GetValueOrDefault();
			num = valueOrDefault.LowCostIntensifyCaptureGuarantee;
		}
		int lowCostIdentifyGuaranteeCount = GetLowCostIdentifyGuaranteeCount();
		return Math.Max(num - lowCostIdentifyGuaranteeCount, 0);
	}

	public void SetCurrentExp(int curExp)
	{
		CalabashInstance.CalabashCurrentExp = curExp;
	}

	public int GetCurrentExp()
	{
		return CalabashInstance.CalabashCurrentExp;
	}

	public void SetUnlockCalabashDevelopReward(CalabashDevelopInfo developReward)
	{
		CalabashInstance.SetUnlockCalabashDevelopReward(developReward);
	}

	public Dictionary<int, List<ICalabashDevelopConditionState>> GetUnlockCalabashDevelopRewards()
	{
		return CalabashInstance.GetUnlockCalabashDevelopRewards();
	}

	public bool CheckCalabashMonsterUnlocked(int monsterId)
	{
		if (!CalabashDevelopRewardDataMap.TryGetValue(monsterId, out CalabashDevelopRewardData value))
		{
			return false;
		}
		return value.UnlockData;
	}

	public string GetMonsterName(string id)
	{
		return "CalabashCatchGain_" + id;
	}

	public ICalabashDevelopRewardInfoData[]? GetCalabashDevelopRewardInfoData(int id)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		if (!CalabashDevelopRewardDataMap.TryGetValue(id, out CalabashDevelopRewardData value))
		{
			return null;
		}
		List<ICalabashDevelopRewardInfoData> list = new List<ICalabashDevelopRewardInfoData>();
		int[] array = value.DevelopReward.DevelopCondition();
		foreach (int id2 in array)
		{
			CalabashDevelopCondition calabashConditionById = CalabashConfig.Instance.GetCalabashConditionById(id2);
			bool isUnlock = value.GetUnlockConditionMap().TryGetValue(calabashConditionById.Id, out var _);
			CalabashDevelopRewardInfoData item = new CalabashDevelopRewardInfoData
			{
				IsUnlock = isUnlock,
				Info = calabashConditionById.Description,
				Num = CalabashConfig.Instance.GetCalabashConditionRewardExp(calabashConditionById)
			};
			list.Add(item);
		}
		return list.ToArray();
	}

	public int GetCalabashDevelopRewardExpByMonsterId(int monsterId)
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		int num = 0;
		if (!CalabashDevelopRewardDataMap.TryGetValue(monsterId, out CalabashDevelopRewardData value))
		{
			return num;
		}
		Span<int> developConditionBytes = value.DevelopReward.GetDevelopConditionBytes();
		for (int i = 0; i < developConditionBytes.Length; i++)
		{
			int id = developConditionBytes[i];
			CalabashDevelopCondition calabashConditionById = CalabashConfig.Instance.GetCalabashConditionById(id);
			if (value.GetUnlockConditionMap().TryGetValue(calabashConditionById.Id, out var value2) && value2)
			{
				num += CalabashConfig.Instance.GetCalabashConditionRewardExp(calabashConditionById);
			}
		}
		return num;
	}

	public int GetCalabashAllSchedule()
	{
		int num = 0;
		foreach (CalabashDevelopRewardData value in CalabashDevelopRewardDataMap.Values)
		{
			num += value.RewardSumNumData;
		}
		return num;
	}

	public int GetCalabashOwnSchedule()
	{
		int num = 0;
		foreach (CalabashDevelopRewardData value in CalabashDevelopRewardDataMap.Values)
		{
			num += value.UnlockSize;
		}
		return num;
	}

	public void AddCalabashUnlockTipsList(int monsterItemId, int unlockQuality)
	{
		VisionUnlockQualityData visionUnlockQualityData = new VisionUnlockQualityData();
		visionUnlockQualityData.MonsterItemId = monsterItemId;
		visionUnlockQualityData.UnlockQuality = unlockQuality;
		UnlockTipsList.Add(visionUnlockQualityData);
	}

	public void SetCalabashLevelsReward(List<int> levelList)
	{
		CalabashInstance.SetRewardedLevelsSet(levelList);
		EventSystem.Instance.Emit(EEventName.GetCalabashReward);
	}

	public int GetCurrentExpByLevel(int level)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (level < CalabashInstance.CalabashCurrentLevel)
		{
			CalabashLevel value = CalabashConfig.Instance.GetCalabashConfigByLevel(level).Value;
			return value.LevelUpExp;
		}
		if (level == CalabashInstance.CalabashCurrentLevel)
		{
			return CalabashInstance.CalabashCurrentExp;
		}
		return 0;
	}

	public int GetMaxExpByLevel(int level)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		CalabashLevel value = CalabashConfig.Instance.GetCalabashConfigByLevel(level).Value;
		return value.LevelUpExp;
	}

	public ECalabashRewardState GetReceiveRewardStateByLevel(int level)
	{
		if (level == 0)
		{
			return ECalabashRewardState.None;
		}
		if (CalabashInstance.IsRewardedByLevel(level))
		{
			return ECalabashRewardState.HasReceived;
		}
		if (level > CalabashInstance.CalabashCurrentLevel)
		{
			return ECalabashRewardState.CantReceive;
		}
		return ECalabashRewardState.CanReceive;
	}

	public bool IsLimitToLevelUp(int level)
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		if (level != CalabashInstance.CalabashCurrentLevel)
		{
			return false;
		}
		Nullable calabashConfigByLevel = CalabashConfig.Instance.GetCalabashConfigByLevel(level);
		int calabashCurrentExp = CalabashInstance.CalabashCurrentExp;
		CalabashLevel value = calabashConfigByLevel.Value;
		return calabashCurrentExp >= value.LevelUpExp;
	}

	public int GetCatchGainByLevel(int level)
	{
		return CalabashInstance.GetCatchGainByLevel(level).GetValueOrDefault();
	}

	public bool CheckCanReceiveReward()
	{
		if (CalabashInstance == null)
		{
			return false;
		}
		for (int i = 1; i <= CalabashInstance.CalabashCurrentLevel; i++)
		{
			if (GetReceiveRewardStateByLevel(i) == ECalabashRewardState.CanReceive)
			{
				return true;
			}
		}
		return false;
	}

	public bool RecordMonsterId(int monsterId)
	{
		HashSet<int>? monsterIdRecordSet = MonsterIdRecordSet;
		if (monsterIdRecordSet != null && monsterIdRecordSet.Add(monsterId))
		{
			MonsterIdRecordList?.Add(monsterId);
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.CalabashCollect, MonsterIdRecordList);
			return true;
		}
		return false;
	}

	public bool CheckMonsterIdInRecord(int monsterId)
	{
		return MonsterIdRecordSet.Contains(monsterId);
	}

	public void CheckSimpleStateSave()
	{
		if (!LocalStorage.GetPlayer<bool?>(ELocalStoragePlayerKey.CalabashCollectIsSimpleDetail).HasValue)
		{
			SaveIfSimpleState(state: true);
		}
	}

	public bool GetIfSimpleState()
	{
		return LocalStorage.GetPlayer<bool?>(ELocalStoragePlayerKey.CalabashCollectIsSimpleDetail) == true;
	}

	public void SaveIfSimpleState(bool state)
	{
		bool? player = LocalStorage.GetPlayer<bool?>(ELocalStoragePlayerKey.CalabashCollectIsSimpleDetail);
		if (!player.HasValue || player != state)
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.CalabashCollectIsSimpleDetail, state);
			EventSystem.Instance.Emit(EEventName.ChangeCalabashCollectSimplyState);
		}
	}

	public UiDynamicTab[] GetViewTabList()
	{
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		List<UiDynamicTab> viewTabList = DynamicTabConfig.Instance.GetViewTabList(EUiViewName.CalabashRootView);
		if (OnlyShowBattleFettersTab)
		{
			List<UiDynamicTab> list = new List<UiDynamicTab>();
			foreach (UiDynamicTab item in viewTabList)
			{
				UiDynamicTab current = item;
				if (current.ChildViewName == EUiTabViewName.PhantomBattleFettersTabView.ToString())
				{
					list.Add(current);
				}
			}
			return list.ToArray();
		}
		List<UiDynamicTab> list2 = new List<UiDynamicTab>();
		foreach (UiDynamicTab item2 in viewTabList)
		{
			UiDynamicTab current2 = item2;
			if (FunctionModel.Instance.IsOpen(current2.FunctionId))
			{
				list2.Add(current2);
			}
		}
		return list2.ToArray();
	}

	public PhantomFetterGroup[] GetPhantomFetterGroupList()
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		if (!OnlyShowBattleFettersTab)
		{
			return ConfigCommon.ToList<PhantomFetterGroup>(PhantomBattleConfig.Instance.GetPhantomFetterGroupList()).ToArray();
		}
		List<PhantomFetterGroup> list = new List<PhantomFetterGroup>();
		int[] array = OnlyShowPhantomFetterGroupIdList ?? new int[0];
		for (int i = 0; i < array.Length; i++)
		{
			Nullable config = ConfigPhantomFetterGroupById.GetConfig(array[i], true);
			if (config.HasValue)
			{
				list.Add(config.Value);
			}
		}
		return list.ToArray();
	}

	public void GmClearData()
	{
		UnlockTipsList.Clear();
	}

	public int[] GetVisionRefineRecommendAttributes(int cost, int fetter)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<RefineRecommend> configList = ConfigRefineRecommendByCost.GetConfigList(cost, true);
		if (configList.Count == 0)
		{
			Log.Instance.Error((ELogModule)161, (ELogAuthor)76, "获取洗炼推荐配置失败, 请检查配置表", new ReadOnlySpan<(string, object)>(("cost", (object)cost)));
			return new int[0];
		}
		foreach (RefineRecommend item in configList)
		{
			RefineRecommend current = item;
			if (Array.IndexOf(current.FetterArray(), fetter) >= 0)
			{
				int[] array = current.PropertyArray();
				int[] array2 = new int[array.Length];
				for (int i = 0; i < array2.Length; i++)
				{
					array2[i] = array[i];
				}
				return array2;
			}
		}
		return new int[0];
	}

	public void ClearOnlyShowData()
	{
		OnlyShowBattleFettersTab = false;
		OnlyMonsterCostShowMaxLevel = null;
	}

	public void SetDirectionalFusionTargetFetter(int fetterId)
	{
		DirectionalFusionTargetFetterGroup = fetterId;
		EventSystem.Instance.Emit(EEventName.SelectDirectionalFusionTarget);
	}

	public static CalabashModel GetOrCreateInstance()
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
		_Instance = new CalabashModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static CalabashModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
