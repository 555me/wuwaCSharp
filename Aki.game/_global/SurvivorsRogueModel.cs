using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using UnrealEngine;

[Model(0)]
public class SurvivorsRogueModel : ModelBase
{
	public enum EWaveTipsState
	{
		Default,
		PopWaveTips,
		ResidentWaveTips,
		WaveCompleteTips
	}

	public const int COMBO_LEVEL_CONFIG_LENGTH = 4;

	public const int PERMYRIAD_RATIO = 10000;

	private int CurLevelIdInternal;

	public Nullable CurComboConfig;

	public int MaxWaveNum;

	public int[] WaveTypeArray = Array.Empty<int>();

	public readonly int[] ComboTimerFreezeTimeCfg = new int[4];

	public readonly int[] ComboDurationAdditionCfg = new int[4];

	private EWaveTipsState WaveTipsStateInternal;

	public bool HasNewSettle;

	private int CurrentActivityIdInternal;

	public SurvivorsActivityDefine.SurvivorsLevelInfo? SelectLevelInfo;

	public bool NotTipsShopPurchaseAvailable;

	public SurvivorsRogueBattleData BattleData = SurvivorsRogueBattleData.Create();

	public SurvivorsRogueGainData GainData = SurvivorsRogueGainData.Create();

	public SurvivorsRogueCommandQueue? CommandQueue;

	private bool DebugMode;

	private Dictionary<int, Dictionary<int, HashSet<int>>>? HandbookClickedMap;

	private static SurvivorsRogueModel? _Instance;

	public int CurLevelId
	{
		get
		{
			return CurLevelIdInternal;
		}
		set
		{
			CurLevelIdInternal = value;
			MaxWaveNum = SurvivorsRogueConfig.Instance.GetMaxWaveNumByLevelId(value);
			WaveTypeArray = new int[MaxWaveNum];
			for (int i = 0; i < MaxWaveNum; i++)
			{
				WaveTypeArray[i] = SurvivorsRogueConfig.Instance.GetWaveType(value, i + 1);
			}
			CurComboConfig = SurvivorsRogueConfig.Instance.GetComboConfig(value);
		}
	}

	public int CurRoleId => GainData.GetRoleGainData()?.ConfigId ?? 0;

	public int CurRoleLevel
	{
		get
		{
			SurvivorsRoleGainData? roleGainData = GainData.GetRoleGainData();
			if (roleGainData == null)
			{
				return 0;
			}
			return roleGainData.Data.Level;
		}
	}

	public int CurWaveRemainTime => SurvivorsRogueConfig.Instance.GetWaveDuration(CurLevelId, CurWaveNum);

	public bool IsEndlessWave
	{
		get
		{
			if (SurvivorsRogueConfig.Instance.GetWaveType(CurLevelId, CurWaveNum) == 2)
			{
				return BattleData.EndlessWaveEnabled;
			}
			return false;
		}
	}

	public bool IsBonusWave => SurvivorsRogueConfig.Instance.IsBonusWave(CurLevelId, CurWaveNum);

	public int CurWaveNum => BattleData.GetBatch();

	public EWaveTipsState WaveTipsState
	{
		get
		{
			return WaveTipsStateInternal;
		}
		set
		{
			if (WaveTipsStateInternal == value)
			{
				Log.Instance.Info((ELogModule)290, (ELogAuthor)80, "重复设置WaveTipsState, 直接跳过", new ReadOnlySpan<(string, object)>(("State", (object)value)));
				return;
			}
			WaveTipsStateInternal = value;
			EventSystem.Instance.Emit(EEventName.SurvivorsRogueSwitchWaveTipsState, (int)value);
		}
	}

	public bool NeedOpenActivityMainView
	{
		get
		{
			bool hasNewSettle = HasNewSettle;
			HasNewSettle = false;
			return hasNewSettle;
		}
	}

	public SurvivorsActivityData? ActivityData
	{
		get
		{
			if (CurrentActivityIdInternal == 0)
			{
				return null;
			}
			return ActivityModel.Instance.GetActivityById(CurrentActivityIdInternal) as SurvivorsActivityData;
		}
	}

	public static SurvivorsRogueModel Instance => _Instance;

	public void InitComboEnhanceCfg(IList<ComboParamInfo> params_)
	{
		if (params_ == null || params_.Count != 4)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("合法数量", 4);
			buffer[1] = ("实际数量", params_?.Count ?? 0);
			instance.Error((ELogModule)290, (ELogAuthor)80, "幸存者连杀等级配置数量不匹配", (ReadOnlySpan<(string, object)>)buffer);
		}
		else
		{
			for (int i = 0; i < 4; i++)
			{
				ComboTimerFreezeTimeCfg[i] = params_[i].KeepTime;
				ComboDurationAdditionCfg[i] = params_[i].AddTime;
			}
		}
	}

	public void SetCurrentActivityId(int id)
	{
		CurrentActivityIdInternal = id;
	}

	public bool IsActivityOn()
	{
		return CurrentActivityIdInternal != 0;
	}

	public void InitCommandQueue()
	{
		ClearCommandQueue();
		CommandQueue = new SurvivorsRogueCommandQueue();
	}

	public void ClearCommandQueue()
	{
		if (CommandQueue != null)
		{
			CommandQueue.Clear();
			CommandQueue = null;
		}
	}

	public void ClearGlobal()
	{
		ClearCommandQueue();
		BattleData.Clear();
		GainData.Clear();
		SelectLevelInfo = null;
		CurLevelIdInternal = 0;
		MaxWaveNum = 0;
		WaveTypeArray = Array.Empty<int>();
		WaveTipsStateInternal = EWaveTipsState.Default;
		NotTipsShopPurchaseAvailable = false;
		for (int i = 0; i < 4; i++)
		{
			ComboTimerFreezeTimeCfg[i] = 0;
			ComboDurationAdditionCfg[i] = 0;
		}
	}

	public int GetRogueCurrencyItemId()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		Nullable rogueActivityConfig = GetRogueActivityConfig();
		if (!rogueActivityConfig.HasValue)
		{
			return 0;
		}
		SurvivorsActivityConfig valueOrDefault = rogueActivityConfig.GetValueOrDefault();
		return valueOrDefault.CurrencyItemId;
	}

	public Nullable GetRogueActivityConfig()
	{
		if (!IsActivityOn())
		{
			return null;
		}
		return SurvivorsRogueConfig.Instance.GetSurvivorsActivityConfigByActivityId(CurrentActivityIdInternal);
	}

	public bool GetDebugMode()
	{
		return false;
	}

	public void SetDebugMode(bool bOn)
	{
		DebugMode = bOn;
	}

	public void SaveCacheHandbookClickedMap()
	{
		if (HandbookClickedMap != null)
		{
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.SurvivorsHandbookClicked, HandbookClickedMap);
		}
	}

	public bool GetItemIsNew(ESurvivorsRogueItemType type, int id)
	{
		if (HandbookClickedMap == null)
		{
			HandbookClickedMap = LocalStorage.GetPlayer<Dictionary<int, Dictionary<int, HashSet<int>>>>(ELocalStoragePlayerKey.SurvivorsHandbookClicked);
		}
		if (GetItemIsLock(type, id))
		{
			return false;
		}
		if (HandbookClickedMap == null)
		{
			return true;
		}
		if (!HandbookClickedMap.TryGetValue(CurrentActivityIdInternal, out Dictionary<int, HashSet<int>> value))
		{
			return true;
		}
		if (!value.TryGetValue((int)type, out var value2))
		{
			return true;
		}
		return !value2.Contains(id);
	}

	public void SetItemClicked(ESurvivorsRogueItemType type, int id)
	{
		if (HandbookClickedMap == null)
		{
			HandbookClickedMap = new Dictionary<int, Dictionary<int, HashSet<int>>>();
		}
		if (!GetItemIsLock(type, id))
		{
			int currentActivityIdInternal = CurrentActivityIdInternal;
			if (!HandbookClickedMap.TryGetValue(currentActivityIdInternal, out Dictionary<int, HashSet<int>> value))
			{
				value = new Dictionary<int, HashSet<int>>();
				HandbookClickedMap[currentActivityIdInternal] = value;
			}
			if (!value.TryGetValue((int)type, out var value2))
			{
				value2 = (value[(int)type] = new HashSet<int>());
			}
			value2.Add(id);
		}
	}

	public bool GetItemIsLock(ESurvivorsRogueItemType type, int id)
	{
		IReadOnlyDictionary<int, bool> readOnlyDictionary = null;
		switch (type)
		{
		case ESurvivorsRogueItemType.Normal:
			readOnlyDictionary = ActivityData?.ItemMap;
			break;
		case ESurvivorsRogueItemType.Character:
			readOnlyDictionary = ActivityData?.RoleMap;
			break;
		case ESurvivorsRogueItemType.Weapon:
			readOnlyDictionary = ActivityData?.WeaponMap;
			break;
		}
		if (readOnlyDictionary == null)
		{
			return true;
		}
		if (readOnlyDictionary.TryGetValue(id, out var value))
		{
			return !value;
		}
		return true;
	}

	public List<ISurvivorsAttributeUiData> GetRoleDefaultAttributeList(int roleId, IList<int>? propertyIds)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ac: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c2: Unknown result type (might be due to invalid IL or missing references)
		Nullable survivorsRole = SurvivorsRogueConfig.Instance.GetSurvivorsRole(roleId);
		SurvivorsRole value = survivorsRole.Value;
		int propId = value.PropId;
		value = survivorsRole.Value;
		int[] recommendPropertyArray = value.GetRecommendPropertyArray();
		Dictionary<EKSC_AttrType, float> attrsDataByPropertyConfig = KscUtil.GetAttrsDataByPropertyConfig(ConfigKSCBasePropertyById.GetConfig(propId, true).Value);
		List<ISurvivorsAttributeUiData> list = new List<ISurvivorsAttributeUiData>();
		if (propertyIds == null)
		{
			return list;
		}
		for (int i = 0; i < propertyIds.Count; i++)
		{
			int num = propertyIds[i];
			Nullable propertyConfig = SurvivorsRogueConfig.Instance.GetPropertyConfig(num);
			float num2 = ((attrsDataByPropertyConfig != null && attrsDataByPropertyConfig.TryGetValue((EKSC_AttrType)(byte)num, out var value2)) ? value2 : 0f);
			bool isRecommend = recommendPropertyArray != null && Array.IndexOf(recommendPropertyArray, num) >= 0;
			SurvivorsAttributeUiData survivorsAttributeUiData = new SurvivorsAttributeUiData();
			SurvivorsProperty value3 = propertyConfig.Value;
			survivorsAttributeUiData.AttrId = value3.Id;
			value3 = propertyConfig.Value;
			survivorsAttributeUiData.Value = (value3.IsBasePermyriad ? (num2 / 10000f) : num2);
			survivorsAttributeUiData.IsRecommend = isRecommend;
			SurvivorsAttributeUiData item = survivorsAttributeUiData;
			list.Add(item);
		}
		list.Sort((ISurvivorsAttributeUiData dataA, ISurvivorsAttributeUiData dataB) =>
		{
			bool isRecommend2 = dataA.IsRecommend;
			bool isRecommend3 = dataB.IsRecommend;
			if (isRecommend2 == isRecommend3)
			{
				return dataA.AttrId - dataB.AttrId;
			}
			return (!isRecommend2) ? 1 : (-1);
		});
		return list;
	}

	public static SurvivorsRogueModel GetOrCreateInstance()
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
		_Instance = new SurvivorsRogueModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SurvivorsRogueModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
