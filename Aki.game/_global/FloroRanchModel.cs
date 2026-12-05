using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.FloroRanch;

[Model(1)]
public class FloroRanchModel : ModelBase
{
	private readonly Dictionary<EFloroRanchActivityDataType, FloroRanchActivityData> ActivityDataMap = new Dictionary<EFloroRanchActivityDataType, FloroRanchActivityData>();

	private readonly Dictionary<int, FloroRanchRarityData> FloroRanchRarityMap = new Dictionary<int, FloroRanchRarityData>();

	private readonly Dictionary<int, FloroRanchTerrainData> FloroRanchTerrainMap = new Dictionary<int, FloroRanchTerrainData>();

	private readonly Dictionary<EFloroRanchCharacterType, Dictionary<EFloroRanchAudioType, List<FloroRanchAudioData>>> FloroRanchAudioMap = new Dictionary<EFloroRanchCharacterType, Dictionary<EFloroRanchAudioType, List<FloroRanchAudioData>>>();

	private readonly Dictionary<int, FloroRanchCardGroupData> FloroRanchCardGroupMap = new Dictionary<int, FloroRanchCardGroupData>();

	private readonly Dictionary<int, FloroRanchCurrencyConfigData> FloroRanchCurrencyMap = new Dictionary<int, FloroRanchCurrencyConfigData>();

	private readonly Dictionary<int, FloroRanchCardData> FloroRanchCardDataMap = new Dictionary<int, FloroRanchCardData>();

	private readonly Dictionary<int, List<FloroRanchCardData>> FloroRanchRaceToCardDataMap = new Dictionary<int, List<FloroRanchCardData>>();

	private readonly Dictionary<int, FloroRanchToyData> FloroRanchToyDataMap = new Dictionary<int, FloroRanchToyData>();

	private readonly Dictionary<int, FloroRanchSkillData> FloroRanchSkillDataMap = new Dictionary<int, FloroRanchSkillData>();

	private readonly Dictionary<int, FloroRanchRaceData> FloroRanchRaceDataMap = new Dictionary<int, FloroRanchRaceData>();

	private List<FloroRanchRaceData>? FloroRanchRaceDataList;

	private List<FloroRanchRaceData>? FloroRanchRaceDataListIncludeCommon;

	private readonly int MaxCoinNum = 100000;

	private static FloroRanchModel? _Instance;

	public static FloroRanchModel Instance => _Instance;

	public void SetActivityData(EFloroRanchActivityDataType activityType, FloroRanchActivityData activityData)
	{
		if (ActivityDataMap.ContainsKey(activityType))
		{
			Log.Instance.Warn((ELogModule)245, (ELogAuthor)79, "ActivityData already exists", new ReadOnlySpan<(string, object)>(("activityType", (object)activityType)));
		}
		else
		{
			ActivityDataMap[activityType] = activityData;
		}
	}

	public FloroRanchActivityData? GetActivityData(EFloroRanchActivityDataType activityType = EFloroRanchActivityDataType.Normal, bool bShowLog = true)
	{
		ActivityDataMap.TryGetValue(activityType, out FloroRanchActivityData value);
		if ((value == null) & bShowLog)
		{
			Log.Instance.Error((ELogModule)245, (ELogAuthor)59, "FloroRanchActivityData is undefined", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		return value;
	}

	private void InitFloroRanchRarity()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchRarityMap.Clear();
		foreach (FloroRanchRarity floroRanchRarityConfig in FloroRanchConfig.Instance.GetFloroRanchRarityConfigList())
		{
			FloroRanchRarity current = floroRanchRarityConfig;
			FloroRanchRarityData value = new FloroRanchRarityData(current);
			FloroRanchRarityMap[current.Id] = value;
		}
	}

	public FloroRanchRarityData? GetFloroRanchRarity(int id)
	{
		if (FloroRanchRarityMap.Count <= 0)
		{
			InitFloroRanchRarity();
		}
		if (FloroRanchRarityMap.TryGetValue(id, out FloroRanchRarityData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)245, (ELogAuthor)59, "Invalid FloroRanchRarity", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		return null;
	}

	private void InitFloroRanchTerrain()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchTerrainMap.Clear();
		foreach (FloroRanchTerrain floroRanchTerrainConfig in FloroRanchConfig.Instance.GetFloroRanchTerrainConfigList())
		{
			FloroRanchTerrain current = floroRanchTerrainConfig;
			FloroRanchTerrainData value = new FloroRanchTerrainData(current);
			FloroRanchTerrainMap[current.Id] = value;
		}
	}

	public FloroRanchTerrainData? GetFloroRanchTerrain(int id)
	{
		if (FloroRanchTerrainMap.Count <= 0)
		{
			InitFloroRanchTerrain();
		}
		if (FloroRanchTerrainMap.TryGetValue(id, out FloroRanchTerrainData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)245, (ELogAuthor)59, "Invalid FloroRanchTerrain", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		return null;
	}

	private void InitFloroRanchAudio()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchAudioMap.Clear();
		foreach (FloroRanchAudio floroRanchAudioConfig in FloroRanchConfig.Instance.GetFloroRanchAudioConfigList())
		{
			FloroRanchAudio current = floroRanchAudioConfig;
			FloroRanchAudioData item = new FloroRanchAudioData(current);
			if (!FloroRanchAudioMap.TryGetValue((EFloroRanchCharacterType)current.CharacterType, out Dictionary<EFloroRanchAudioType, List<FloroRanchAudioData>> value))
			{
				value = new Dictionary<EFloroRanchAudioType, List<FloroRanchAudioData>>();
				FloroRanchAudioMap[(EFloroRanchCharacterType)current.CharacterType] = value;
			}
			if (!value.TryGetValue((EFloroRanchAudioType)current.Type, out var value2))
			{
				value2 = new List<FloroRanchAudioData>();
			}
			value2.Add(item);
			value[(EFloroRanchAudioType)current.Type] = value2;
		}
	}

	private List<FloroRanchAudioData>? GetFloroRanchAudioListForCharacterAndType(EFloroRanchCharacterType characterType, EFloroRanchAudioType type)
	{
		if (FloroRanchAudioMap.Count <= 0)
		{
			InitFloroRanchAudio();
		}
		if (FloroRanchAudioMap.TryGetValue(characterType, out Dictionary<EFloroRanchAudioType, List<FloroRanchAudioData>> value) && value.TryGetValue(type, out var value2))
		{
			return value2;
		}
		return null;
	}

	public FloroRanchAudioData? GetFloroRanchRandomAudioDataByType(EFloroRanchAudioType type, EFloroRanchCharacterType characterType = EFloroRanchCharacterType.Floro)
	{
		List<FloroRanchAudioData> floroRanchAudioListForCharacterAndType = GetFloroRanchAudioListForCharacterAndType(characterType, type);
		if ((floroRanchAudioListForCharacterAndType == null || floroRanchAudioListForCharacterAndType.Count <= 0) && characterType != EFloroRanchCharacterType.Floro)
		{
			floroRanchAudioListForCharacterAndType = GetFloroRanchAudioListForCharacterAndType(EFloroRanchCharacterType.Floro, type);
		}
		if (floroRanchAudioListForCharacterAndType == null || floroRanchAudioListForCharacterAndType.Count <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("type", type);
			buffer[1] = ("characterType", characterType);
			instance.Error((ELogModule)245, (ELogAuthor)79, "Invalid FloroRanchAudio", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return ObjectUtils.GetRandomArrayItem<FloroRanchAudioData>((IList<FloroRanchAudioData>)floroRanchAudioListForCharacterAndType);
	}

	private void InitFloroRanchCardGroup()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCardGroupMap.Clear();
		foreach (FloroRanchCardGroup floroRanchCardGroupConfig in FloroRanchConfig.Instance.GetFloroRanchCardGroupConfigList())
		{
			FloroRanchCardGroup current = floroRanchCardGroupConfig;
			FloroRanchCardGroupData value = new FloroRanchCardGroupData(current);
			FloroRanchCardGroupMap[current.Id] = value;
		}
	}

	public FloroRanchCardGroupData? GetFloroRanchCardGroup(int id)
	{
		if (FloroRanchCardGroupMap.Count <= 0)
		{
			InitFloroRanchCardGroup();
		}
		if (FloroRanchCardGroupMap.TryGetValue(id, out FloroRanchCardGroupData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)245, (ELogAuthor)59, "Invalid FloroRanchCardGroup", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		return null;
	}

	private void InitFloroRanchCurrency()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCurrencyMap.Clear();
		foreach (FloroRanchCurrency floroRanchCurrencyConfig in FloroRanchConfig.Instance.GetFloroRanchCurrencyConfigList())
		{
			FloroRanchCurrency current = floroRanchCurrencyConfig;
			FloroRanchCurrencyConfigData value = new FloroRanchCurrencyConfigData(current);
			FloroRanchCurrencyMap[current.Id] = value;
		}
	}

	public FloroRanchCurrencyConfigData? GetFloroRanchCurrencyConfig(ECurrencyType currencyType)
	{
		if (FloroRanchCurrencyMap.Count <= 0)
		{
			InitFloroRanchCurrency();
		}
		if (FloroRanchCurrencyMap.TryGetValue((int)currencyType, out FloroRanchCurrencyConfigData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)245, (ELogAuthor)79, "Invalid FloroRanchCurrency", new ReadOnlySpan<(string, object)>(("currencyType", (object)currencyType)));
		return null;
	}

	private void InitFloroRanchCardData()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchCardDataMap.Clear();
		FloroRanchRaceToCardDataMap.Clear();
		foreach (FloroRanchCard floroRanchCardConfig in FloroRanchConfig.Instance.GetFloroRanchCardConfigList())
		{
			FloroRanchCard current = floroRanchCardConfig;
			FloroRanchCardData floroRanchCardData = new FloroRanchCardData(current);
			FloroRanchCardDataMap[current.Id] = floroRanchCardData;
			if (floroRanchCardData.IsShowInHandBook)
			{
				int race = current.Race;
				if (!FloroRanchRaceToCardDataMap.ContainsKey(race))
				{
					FloroRanchRaceToCardDataMap[race] = new List<FloroRanchCardData>();
				}
				FloroRanchRaceToCardDataMap[race].Add(floroRanchCardData);
			}
		}
	}

	public FloroRanchCardData? GetFloroRanchCardData(int id)
	{
		if (FloroRanchCardDataMap.Count <= 0)
		{
			InitFloroRanchCardData();
		}
		if (FloroRanchCardDataMap.TryGetValue(id, out FloroRanchCardData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)245, (ELogAuthor)59, "Invalid FloroRanchCardData", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		return null;
	}

	public List<FloroRanchCardData>? GetFloroRanchCardDataListByRace(int race)
	{
		if (FloroRanchCardDataMap.Count <= 0)
		{
			InitFloroRanchCardData();
		}
		FloroRanchRaceToCardDataMap.TryGetValue(race, out List<FloroRanchCardData> value);
		return value;
	}

	public Dictionary<int, FloroRanchCardData> GetFloroRanchCardDataMap()
	{
		if (FloroRanchCardDataMap.Count <= 0)
		{
			InitFloroRanchCardData();
		}
		return FloroRanchCardDataMap;
	}

	private void InitFloroRanchToyData()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchToyDataMap.Clear();
		foreach (FloroRanchToy floroRanchToyConfig in FloroRanchConfig.Instance.GetFloroRanchToyConfigList())
		{
			FloroRanchToy current = floroRanchToyConfig;
			FloroRanchToyData value = new FloroRanchToyData(current);
			FloroRanchToyDataMap[current.Id] = value;
		}
	}

	public FloroRanchToyData? GetFloroRanchToyData(int id)
	{
		if (FloroRanchToyDataMap.Count <= 0)
		{
			InitFloroRanchToyData();
		}
		if (FloroRanchToyDataMap.TryGetValue(id, out FloroRanchToyData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)245, (ELogAuthor)59, "Invalid FloroRanchToyData", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		return null;
	}

	public Dictionary<int, FloroRanchToyData> GetFloroRanchToyDataMap()
	{
		if (FloroRanchToyDataMap.Count <= 0)
		{
			InitFloroRanchToyData();
		}
		return FloroRanchToyDataMap;
	}

	private void InitFloroRanchSkillData()
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchSkillDataMap.Clear();
		foreach (FloroRanchSkill floroRanchSkillConfig in FloroRanchConfig.Instance.GetFloroRanchSkillConfigList())
		{
			FloroRanchSkill current = floroRanchSkillConfig;
			FloroRanchSkillData value = new FloroRanchSkillData(current);
			FloroRanchSkillDataMap[current.Id] = value;
		}
	}

	public FloroRanchSkillData? GetFloroRanchSkillData(int id)
	{
		if (FloroRanchSkillDataMap.Count <= 0)
		{
			InitFloroRanchSkillData();
		}
		if (FloroRanchSkillDataMap.TryGetValue(id, out FloroRanchSkillData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)245, (ELogAuthor)59, "Invalid FloroRanchSkillData", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		return null;
	}

	public List<FloroRanchSkillData> GetFloroRanchSkillDataList()
	{
		if (FloroRanchSkillDataMap.Count <= 0)
		{
			InitFloroRanchSkillData();
		}
		List<FloroRanchSkillData> list = new List<FloroRanchSkillData>(FloroRanchSkillDataMap.Values);
		list.Sort((FloroRanchSkillData a, FloroRanchSkillData b) => a.Id - b.Id);
		return list;
	}

	private void InitFloroRanchRaceData()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		FloroRanchRaceDataMap.Clear();
		FloroRanchRaceDataList = null;
		FloroRanchRaceDataListIncludeCommon = null;
		foreach (FloroRanchRace floroRanchRaceConfig in FloroRanchConfig.Instance.GetFloroRanchRaceConfigList())
		{
			FloroRanchRace current = floroRanchRaceConfig;
			FloroRanchRaceData value = new FloroRanchRaceData(current);
			FloroRanchRaceDataMap[current.Id] = value;
		}
	}

	public FloroRanchRaceData? GetFloroRanchRaceData(int id)
	{
		if (FloroRanchRaceDataMap.Count <= 0)
		{
			InitFloroRanchRaceData();
		}
		if (FloroRanchRaceDataMap.TryGetValue(id, out FloroRanchRaceData value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)245, (ELogAuthor)72, "Invalid FloroRanchRaceData", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		return null;
	}

	public List<FloroRanchRaceData> GetFloroRanchRaceDataList(bool isIncludeCommonRace = false)
	{
		if (FloroRanchRaceDataMap.Count <= 0)
		{
			InitFloroRanchRaceData();
		}
		if (FloroRanchRaceDataList == null || FloroRanchRaceDataListIncludeCommon == null)
		{
			FloroRanchRaceDataList = new List<FloroRanchRaceData>();
			FloroRanchRaceDataListIncludeCommon = new List<FloroRanchRaceData>();
			foreach (FloroRanchRaceData value in FloroRanchRaceDataMap.Values)
			{
				if (!value.IsCommon)
				{
					FloroRanchRaceDataList.Add(value);
				}
				FloroRanchRaceDataListIncludeCommon.Add(value);
			}
			FloroRanchRaceDataList.Sort((FloroRanchRaceData a, FloroRanchRaceData b) => a.Id - b.Id);
			FloroRanchRaceDataListIncludeCommon.Sort((FloroRanchRaceData a, FloroRanchRaceData b) => a.Id - b.Id);
		}
		if (!isIncludeCommonRace)
		{
			return FloroRanchRaceDataList;
		}
		return FloroRanchRaceDataListIncludeCommon;
	}

	public Dictionary<int, FloroRanchRaceData> GetFloroRanchRaceDataMap()
	{
		if (FloroRanchRaceDataMap.Count <= 0)
		{
			InitFloroRanchRaceData();
		}
		return FloroRanchRaceDataMap;
	}

	public List<FloroRanchTaskTab> GetTaskTabList()
	{
		List<FloroRanchTaskTab> list = new List<FloroRanchTaskTab>(FloroRanchConfig.Instance.GetFloroRanchTaskTabConfigList());
		list.Sort((FloroRanchTaskTab a, FloroRanchTaskTab b) => b.Sort - a.Sort);
		return list;
	}

	public string GetCoinText(long coinNum)
	{
		if (coinNum <= MaxCoinNum)
		{
			return coinNum.ToString();
		}
		return coinNum.ToString("0.00e+0");
	}

	public EFloroRanchActivityDataType GetActivityDataType(int activityId)
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0052: Unknown result type (might be due to invalid IL or missing references)
		if (activityId == 0)
		{
			return EFloroRanchActivityDataType.Normal;
		}
		Nullable floroRanchActivityConfig = FloroRanchConfig.Instance.GetFloroRanchActivityConfig(activityId);
		if (!floroRanchActivityConfig.HasValue)
		{
			Log.Instance.Error((ELogModule)245, (ELogAuthor)79, "Invalid FloroRanchActivity", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return EFloroRanchActivityDataType.Normal;
		}
		FloroRanchActivity value = floroRanchActivityConfig.Value;
		return (EFloroRanchActivityDataType)value.ActivityType;
	}

	public ELocalStoragePlayerKey GetSkillStorageKeyByActivityType(EFloroRanchActivityDataType activityType)
	{
		if (activityType == EFloroRanchActivityDataType.Weekly)
		{
			return ELocalStoragePlayerKey.FloroRanchSkillIdWeekly;
		}
		return ELocalStoragePlayerKey.FloroRanchSkillId;
	}

	public static FloroRanchModel GetOrCreateInstance()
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
		_Instance = new FloroRanchModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static FloroRanchModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
