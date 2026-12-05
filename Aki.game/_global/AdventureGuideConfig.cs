using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using CSharpScript.Core.Common;
using CSharpScript.Game.Module.AdventureGuide;

public class AdventureGuideConfig : ConfigBase
{
	private readonly Dictionary<int, List<PreOpenDetection>> PreOpenDetectionMap;

	private readonly Dictionary<int, ILevelPlayNightMareConfigData> LevelPlayNightMareConfigMapping;

	private static AdventureGuideConfig? _Instance;

	public static AdventureGuideConfig Instance => _Instance;

	public AdventureGuideConfig()
	{
		PreOpenDetectionMap = new Dictionary<int, List<PreOpenDetection>>();
		LevelPlayNightMareConfigMapping = new Dictionary<int, ILevelPlayNightMareConfigData>();
	}

	protected override bool OnInit()
	{
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_008c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<PreOpenDetection> preOpenDetectionConfAll = GetPreOpenDetectionConfAll();
		if (preOpenDetectionConfAll != null)
		{
			foreach (PreOpenDetection item in preOpenDetectionConfAll)
			{
				PreOpenDetection current = item;
				if (!PreOpenDetectionMap.ContainsKey(current.DetectionId))
				{
					PreOpenDetectionMap.Add(current.DetectionId, new List<PreOpenDetection>());
				}
				PreOpenDetectionMap[current.DetectionId].Add(current);
			}
		}
		IReadOnlyList<LevelPlayInfoMappingConfig> configList = ConfigLevelPlayInfoMappingConfigAll.GetConfigList(true);
		if (configList != null)
		{
			IReadOnlyList<LevelPlayInfoMappingConfig> readOnlyList = configList;
			for (int i = 0; i < readOnlyList.Count; i++)
			{
				LevelPlayInfoMappingConfig val = readOnlyList[i];
				if (val.Type == 2)
				{
					LevelPlayNightMareConfigData levelPlayNightMareConfigData = Json.Decode<LevelPlayNightMareConfigData>(val.Data, (JsonSerializerOptions)null);
					if (levelPlayNightMareConfigData != null && !LevelPlayNightMareConfigMapping.ContainsKey(levelPlayNightMareConfigData.LevelPlayId))
					{
						LevelPlayNightMareConfigMapping.Add(levelPlayNightMareConfigData.LevelPlayId, levelPlayNightMareConfigData);
					}
				}
			}
		}
		return true;
	}

	public List<PreOpenDetection> GetPreOpenDetectionConfListByDetectionId(int detectionId, ESoundAreaDataType soundAreaDataType)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		List<PreOpenDetection> list = new List<PreOpenDetection>();
		if (PreOpenDetectionMap.TryGetValue(detectionId, out List<PreOpenDetection> value))
		{
			foreach (PreOpenDetection item in value)
			{
				PreOpenDetection current = item;
				if (current.SoundAreaType == (int)soundAreaDataType)
				{
					list.Add(current);
				}
			}
		}
		return list;
	}

	public List<PreOpenDetection> GetPreOpenDetectionConfList(int detectionId, ESoundAreaDataType soundAreaDataType, int preOpenDetectionId)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		List<PreOpenDetection> preOpenDetectionConfListByDetectionId = GetPreOpenDetectionConfListByDetectionId(detectionId, soundAreaDataType);
		if (preOpenDetectionConfListByDetectionId.Count == 0 && preOpenDetectionId != 0)
		{
			Nullable preOpenDetectionConfById = GetPreOpenDetectionConfById(preOpenDetectionId);
			if (preOpenDetectionConfById.HasValue)
			{
				preOpenDetectionConfListByDetectionId.Add(preOpenDetectionConfById.Value);
			}
		}
		return preOpenDetectionConfListByDetectionId;
	}

	public Nullable GetAdventureTaskConfig(int taskId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigAdventureTaskById.GetConfig(taskId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<AdventureTask>? GetAllAdventureTaskConfig()
	{
		IReadOnlyList<AdventureTask> configList = ConfigAdventureTaskAll.GetConfigList(true);
		if (configList != null)
		{
			return configList;
		}
		return null;
	}

	public Dictionary<int, int> GetDropShowInfo(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigDropPackageById.GetConfig(id, true);
		if (config.HasValue)
		{
			DropPackage value = config.Value;
			return value.DropPreview();
		}
		return new Dictionary<int, int>();
	}

	public Dictionary<int, int> GetShowReward(Dictionary<int, int> showRewardMap, int? level = null)
	{
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		int curWorldLevel = WorldLevelModel.Instance.CurWorldLevel;
		int value = 0;
		if (level.HasValue)
		{
			if (!showRewardMap.TryGetValue(level.Value, out value))
			{
				int num = level.Value - 1;
				while (num >= 0 && !showRewardMap.TryGetValue(num, out value))
				{
					num--;
				}
			}
		}
		else if (!showRewardMap.TryGetValue(curWorldLevel, out value))
		{
			int num2 = curWorldLevel - 1;
			while (num2 >= 0 && !showRewardMap.TryGetValue(num2, out value))
			{
				num2--;
			}
		}
		DropPackage value2;
		if (value > 0)
		{
			Nullable config = ConfigDropPackageById.GetConfig(value, true);
			if (config.HasValue)
			{
				value2 = config.Value;
				return value2.DropPreview();
			}
		}
		if (showRewardMap.TryGetValue(1, out var value3))
		{
			Nullable config2 = ConfigDropPackageById.GetConfig(value3, true);
			if (config2.HasValue)
			{
				value2 = config2.Value;
				return value2.DropPreview();
			}
		}
		return new Dictionary<int, int>();
	}

	public Dictionary<int, int>? GetNightMareShowReward(Dictionary<int, int>? showRewardMap)
	{
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (showRewardMap == null || showRewardMap.Count <= 0)
		{
			return null;
		}
		int calabashLevel = CalabashModel.Instance.GetCalabashLevel();
		int value = 0;
		if (!showRewardMap.TryGetValue(calabashLevel, out value))
		{
			int num = calabashLevel - 1;
			while (num >= 0 && !showRewardMap.TryGetValue(num, out value))
			{
				num--;
			}
		}
		DropPackage value2;
		if (value > 0)
		{
			Nullable config = ConfigDropPackageById.GetConfig(value, true);
			if (config.HasValue)
			{
				value2 = config.Value;
				return value2.DropPreview();
			}
		}
		if (showRewardMap.TryGetValue(1, out var value3))
		{
			Nullable config2 = ConfigDropPackageById.GetConfig(value3, true);
			if (config2.HasValue)
			{
				value2 = config2.Value;
				return value2.DropPreview();
			}
		}
		return null;
	}

	public Nullable GetChapterAdventureConfig(int chapter)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigAdventureTaskChapterById.GetConfig(chapter, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<MonsterDetection>? GetAllMonsterDetection()
	{
		IReadOnlyList<MonsterDetection> configList = ConfigMonsterDetectionAll.GetConfigList(true);
		if (configList != null)
		{
			return configList;
		}
		return null;
	}

	public IReadOnlyList<DungeonDetection>? GetAllDungeonDetection()
	{
		IReadOnlyList<DungeonDetection> configList = ConfigDungeonDetectionAll.GetConfigList(true);
		if (configList != null)
		{
			return configList;
		}
		return null;
	}

	public IReadOnlyList<SilentAreaDetection>? GetAllSilentAreaDetection()
	{
		IReadOnlyList<SilentAreaDetection> configList = ConfigSilentAreaDetectionAll.GetConfigList(true);
		if (configList != null)
		{
			return configList;
		}
		return null;
	}

	public Nullable GetMonsterDetectionConfById(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigMonsterDetectionById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public Nullable GetDungeonDetectionConfById(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigDungeonDetectionById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public Nullable GetSilentAreaDetectionConfById(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSilentAreaDetectionById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public int GetMaxChapter()
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<AdventureTaskChapter> configList = ConfigAdventureTaskChapterAll.GetConfigList(true);
		if (configList == null)
		{
			return 0;
		}
		List<AdventureTaskChapter> list = new List<AdventureTaskChapter>(configList);
		list.Sort((AdventureTaskChapter a, AdventureTaskChapter b) => b.Id - a.Id);
		AdventureTaskChapter val = list[0];
		return val.Id;
	}

	public int GetMaxDungeonLevel(int enterId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigInstanceDungeonEntranceById.GetConfig(enterId, true);
		if (!config.HasValue)
		{
			return 0;
		}
		int num = 0;
		InstanceDungeonEntrance value = config.Value;
		int[] array = value.InstanceDungeonList();
		for (int i = 0; i < array.Length; i++)
		{
			Nullable config2 = ConfigInstanceDungeonById.GetConfig(array[i], true);
			if (config2.HasValue)
			{
				InstanceDungeon value2 = config2.Value;
				int[] array2 = value2.DifficultyLevel();
				value2 = config2.Value;
				int num2 = array2[value2.DifficultyLevel().Length - 1];
				if (num2 > num)
				{
					num = num2;
				}
			}
		}
		return num;
	}

	public string GetSecondaryGuideDataTextById(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSecondaryGuideDataById.GetConfig(id, true);
		if (config.HasValue)
		{
			SecondaryGuideData value = config.Value;
			return value.Text;
		}
		return "";
	}

	public Nullable GetSecondaryGuideDataConf(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSecondaryGuideDataById.GetConfig(id, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public string GetLocalFilterTextById(int id)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSecondaryGuideDataById.GetConfig(id, true);
		if (config.HasValue)
		{
			SecondaryGuideData value = config.Value;
			return ConfigMultiTextLang.GetLocalTextNew(value.Text, (string)null) ?? "";
		}
		return "";
	}

	public Nullable GetPreOpenDetectionConfById(int detectionId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigPreOpenDetectionById.GetConfig(detectionId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public IReadOnlyList<PreOpenDetection>? GetPreOpenDetectionConfAll()
	{
		IReadOnlyList<PreOpenDetection> configList = ConfigPreOpenDetectionAll.GetConfigList(true);
		if (configList != null)
		{
			return configList;
		}
		return null;
	}

	public Nullable GetDropDownConfig(int type)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigDetectionDropDownTypeById.GetConfig(type, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public ILevelPlayNightMareConfigData? GetLevelPlayNightMareConfig(int levelPlayNightMareId)
	{
		if (LevelPlayNightMareConfigMapping.TryGetValue(levelPlayNightMareId, out ILevelPlayNightMareConfigData value))
		{
			return value;
		}
		return null;
	}

	public Nullable GetDetectionTitlePanelConfig(int detectionTitlePanelId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigDetectionTitlePanelById.GetConfig(detectionTitlePanelId, true);
		if (config.HasValue)
		{
			return config.Value;
		}
		return null;
	}

	public static AdventureGuideConfig GetOrCreateInstance()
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
		_Instance = new AdventureGuideConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static AdventureGuideConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
