using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class HonamiStoryConfig : ConfigBase
{
	private static HonamiStoryConfig? _Instance;

	public static HonamiStoryConfig Instance => _Instance;

	public Nullable GetHonamiStoryBackPack(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryBackPackById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)59, "HonamiStoryBackPack表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetHonamiStoryItem(int itemId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryItemById.GetConfig(itemId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)59, "HonamiStoryItem表无效itemId", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetHonamiStoryEquip(int itemId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryEquipById.GetConfig(itemId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)59, "HonamiStoryEquip表无效itemId", new ReadOnlySpan<(string, object)>(("itemId", (object)itemId)));
			return null;
		}
		return config.Value;
	}

	public int[] GetHonamiStoryPropLibrary(int id)
	{
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryPropLibraryById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)59, "HonamiStoryPropLibrary表无效Id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return new int[0];
		}
		HonamiStoryPropLibrary value = config.Value;
		int honamiStoryPropIdLength = value.HonamiStoryPropIdLength;
		int[] array = new int[honamiStoryPropIdLength];
		for (int i = 0; i < honamiStoryPropIdLength; i++)
		{
			int num = i;
			value = config.Value;
			array[num] = value.HonamiStoryPropId(i);
		}
		return array;
	}

	public Nullable GetHonamiStoryProp(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryPropById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)59, "HonamiStoryProp表无效Id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public int? GetHonamiStoryBuffTempLibrary(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryBuffTempLibraryById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)59, "HonamiStoryBuffTempLibrary表无效Id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		HonamiStoryBuffTempLibrary value = config.Value;
		return value.BuffTermpId;
	}

	public string? GetHonamiStoryBuffTempDescFromLibrary(int libraryId)
	{
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		int? honamiStoryBuffTempLibrary = GetHonamiStoryBuffTempLibrary(libraryId);
		if (!honamiStoryBuffTempLibrary.HasValue)
		{
			return null;
		}
		Nullable config = ConfigHonamiStoryBuffTempById.GetConfig(honamiStoryBuffTempLibrary.Value, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)59, "HonamiStoryBuffTemp表无效Id", new ReadOnlySpan<(string, object)>(("id", (object)honamiStoryBuffTempLibrary)));
			return null;
		}
		HonamiStoryBuffTemp value = config.Value;
		return value.Desc;
	}

	public Nullable GetHonamiStoryBuffTemp(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryBuffTempById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryBuffTemp表无效Id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetHonamiStoryQuality(int quality)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryItemQualityById.GetConfig(quality, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)59, "HonamiStoryItemQuality表无效Id", new ReadOnlySpan<(string, object)>(("id", (object)quality)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetHonamiStoryActivityConfig(int activityId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryActivityByActivityId.GetConfig(activityId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryActivity表无效activityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return null;
		}
		return config.Value;
	}

	public IReadOnlyList<HonamiStoryActivity> GetAllActivityConfig()
	{
		IReadOnlyList<HonamiStoryActivity> configList = ConfigHonamiStoryActivityAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)78, "HonamiStoryActivity表无效All", default(ReadOnlySpan<(string, object)>));
			return Array.Empty<HonamiStoryActivity>();
		}
		return configList;
	}

	public Nullable GetHonamiStoryMascotConfig(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryMascotById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryMascot表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public IReadOnlyList<HonamiStoryMascot> GetHonamiStoryMascotConfigList(int activityId)
	{
		IReadOnlyList<HonamiStoryMascot> configList = ConfigHonamiStoryMascotByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryMascot表无效activityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<HonamiStoryMascot>();
		}
		return configList;
	}

	public Nullable GetHonamiStoryAreaConfig(int areaId)
	{
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (areaId == 0)
		{
			return null;
		}
		Nullable config = ConfigHonamiStoryAreaById.GetConfig(areaId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryArea表无效areaId", new ReadOnlySpan<(string, object)>(("areaId", (object)areaId)));
			return null;
		}
		return config.Value;
	}

	public IReadOnlyList<HonamiStoryArea> GetHonamiStoryAreaConfigList(int activityId)
	{
		IReadOnlyList<HonamiStoryArea> configList = ConfigHonamiStoryAreaByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryArea表无效activityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<HonamiStoryArea>();
		}
		return configList;
	}

	public IReadOnlyList<HonamiStoryLimitTask> GetHonamiStoryLimitTaskConfigList(int activityId)
	{
		IReadOnlyList<HonamiStoryLimitTask> configList = ConfigHonamiStoryLimitTaskByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryLimitTask表无效activityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<HonamiStoryLimitTask>();
		}
		return configList;
	}

	public IReadOnlyList<HonamiStoryResidentTask> GetHonamiStoryPermanentTaskConfigList(int activityId)
	{
		IReadOnlyList<HonamiStoryResidentTask> configList = ConfigHonamiStoryResidentTaskByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryResidentTask表无效activityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<HonamiStoryResidentTask>();
		}
		return configList;
	}

	public IReadOnlyList<HonamiStoryScoreReward> GetHonamiStoryScoreRewardConfigList(int activityId)
	{
		IReadOnlyList<HonamiStoryScoreReward> configList = ConfigHonamiStoryScoreRewardByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryScoreReward表无效activityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<HonamiStoryScoreReward>();
		}
		return configList;
	}

	public IReadOnlyList<HonamiStoryTalent> GetHonamiStoryTalentConfigList(int activityId)
	{
		IReadOnlyList<HonamiStoryTalent> configList = ConfigHonamiStoryTalentByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryTalent表无效activityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<HonamiStoryTalent>();
		}
		return configList;
	}

	public IReadOnlyList<HonamiStoryItemCollection> GetHonamiStoryItemCollectionConfigList(int activityId)
	{
		IReadOnlyList<HonamiStoryItemCollection> configList = ConfigHonamiStoryItemCollectionByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryItemCollection表无效activityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<HonamiStoryItemCollection>();
		}
		return configList;
	}

	public Nullable GetHonamiStoryAreaTaskById(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryAreaTaskById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryAreaTask表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetHonamiStoryLimitTaskConfig(int configId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryLimitTaskById.GetConfig(configId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryLimitTask表无效id", new ReadOnlySpan<(string, object)>(("id", (object)configId)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetHonamiStoryPermanentTaskConfig(int configId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryResidentTaskById.GetConfig(configId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryResidentTask表无效id", new ReadOnlySpan<(string, object)>(("id", (object)configId)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetHonamiStoryScoreRewardConfig(int configId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryScoreRewardById.GetConfig(configId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryScoreReward表无效id", new ReadOnlySpan<(string, object)>(("id", (object)configId)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetWeaponSuit(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryWeaponSuitById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryWeaponSuit表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetPluginSubType(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryPluginSubTypeById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryPluginSubType表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetPluginTag(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryPluginTagById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryPluginTag表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetLifeSupport(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryLifeSupportById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryLifeSupport表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public IReadOnlyList<HonamiStoryLifeSupport> GetLifeSupportList(int activityId)
	{
		IReadOnlyList<HonamiStoryLifeSupport> configList = ConfigHonamiStoryLifeSupportByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryLifeSupport表无效id", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<HonamiStoryLifeSupport>();
		}
		return configList;
	}

	public Nullable GetWeaponConfig(int id)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (id == 0)
		{
			return null;
		}
		Nullable config = ConfigHonamiStoryWeaponById.GetConfig(id, true);
		if (id > 0 && !config.HasValue)
		{
			return null;
		}
		if (!config.HasValue)
		{
			return null;
		}
		return config.Value;
	}

	public IReadOnlyList<HonamiStoryWeapon> GetHonamiStoryWeaponConfigList(int activityId)
	{
		IReadOnlyList<HonamiStoryWeapon> configList = ConfigHonamiStoryWeaponByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryWeapon表无效activityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<HonamiStoryWeapon>();
		}
		return configList;
	}

	public IReadOnlyList<HonamiStoryOutDialog> GetHonamiStoryOutDialogList(int activityId)
	{
		IReadOnlyList<HonamiStoryOutDialog> configList = ConfigHonamiStoryOutDialogByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryOutDialog表无效id", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<HonamiStoryOutDialog>();
		}
		return configList;
	}

	public Nullable GetEffectConfig(int id)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryEffectById.GetConfig(id, true);
		if (id > 0 && !config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryEffect表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		if (!config.HasValue)
		{
			return null;
		}
		return config.Value;
	}

	public int GetDoubleClickDelay()
	{
		return ConfigCommonParamById.GetIntConfig("HonamiStoryBackpackClickInterval") ?? 300;
	}

	public Nullable GetSlotUnlockConfig(int id)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryPluginSlotById.GetConfig(id, true);
		if (id > 0 && !config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryPluginSlot表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		if (!config.HasValue)
		{
			return null;
		}
		return config.Value;
	}

	public Nullable GetDangerLevelConfig(int id)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryDangerLevelById.GetConfig(id, true);
		if (id > 0 && !config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryEffect表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		if (!config.HasValue)
		{
			return null;
		}
		return config.Value;
	}

	public Nullable GetLoadingPerformConfigById(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryLoadingPerformById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryLoadingPerform表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public Nullable GetLoadingPerformConfigByBtAndTime(int mainBtId, int timing)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryLoadingPerformByBTIdAndTiming.GetConfig(mainBtId, timing, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("BtId", mainBtId);
			buffer[1] = ("Timing", timing);
			instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryLoadingPerform表无效BtId/timing", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return config.Value;
	}

	public IReadOnlyList<HonamiStoryLoadingPerform> GetLoadingPerformConfigListByTiming(int timing)
	{
		IReadOnlyList<HonamiStoryLoadingPerform> configList = ConfigHonamiStoryLoadingPerformByTiming.GetConfigList(timing, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)79, "HonamiStoryLoadingPerform表无效timing", new ReadOnlySpan<(string, object)>(("timing", (object)timing)));
			return new List<HonamiStoryLoadingPerform>();
		}
		return configList;
	}

	public IReadOnlyList<HonamiStoryMapMark> GetHonamiMapMarkList()
	{
		IReadOnlyList<HonamiStoryMapMark> configList = ConfigHonamiStoryMapMarkAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)87, "HonamiStoryMapMark表无效", default(ReadOnlySpan<(string, object)>));
			return new List<HonamiStoryMapMark>();
		}
		return configList;
	}

	public Nullable GetHonamiMapMarkById(int id)
	{
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryMapMarkById.GetConfig(id, true);
		if (id > 0 && !config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)87, "HonamiStoryMapMark表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		if (!config.HasValue)
		{
			return null;
		}
		return config.Value;
	}

	public Nullable GetHonamiScanItemWhiteListConfigByEntityConfigId(int entityConfigId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryMarkWhiteListById.GetConfig(entityConfigId, true);
		if (!config.HasValue)
		{
			return null;
		}
		return config.Value;
	}

	public IReadOnlyList<int> GetHonamiScanItemWhileListIds()
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<HonamiStoryMarkWhiteList> configList = ConfigHonamiStoryMarkWhiteListAll.GetConfigList(true);
		if (configList == null)
		{
			return new List<int>();
		}
		List<int> list = new List<int>();
		foreach (HonamiStoryMarkWhiteList item in configList)
		{
			HonamiStoryMarkWhiteList current = item;
			list.Add(current.Id);
		}
		return list;
	}

	public Nullable GetHonamiStoryPluginBoxItemById(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryPluginBoxItemById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)59, "HonamiStoryPluginBoxItem表无效Id", new ReadOnlySpan<(string, object)>(("Id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public IReadOnlyList<HonamiStoryPluginBoxItem> GetHonamiStoryPluginBoxItemList(int activityId)
	{
		IReadOnlyList<HonamiStoryPluginBoxItem> configList = ConfigHonamiStoryPluginBoxItemByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)59, "HonamiStoryPluginBoxItem表无效ActivityId", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return new List<HonamiStoryPluginBoxItem>();
		}
		return configList;
	}

	public int GetScrollingSpeed()
	{
		return ConfigCommonParamById.GetIntConfig("HonamiStoryScrollMoveSpeed") ?? 10;
	}

	public int GetDragThresholdSpeed()
	{
		return ConfigCommonParamById.GetIntConfig("HonamiStoryDragBeginDistanceThreshold") ?? 9;
	}

	public (int, int) GetDragOffset()
	{
		if (!HonamiStoryUtil.IsMobileView())
		{
			return (0, 0);
		}
		int valueOrDefault = ConfigCommonParamById.GetIntConfig("HonamiStoryMobileDragOffsetX").GetValueOrDefault();
		int item = ConfigCommonParamById.GetIntConfig("HonamiStoryMobileDragOffsetY") ?? 140;
		return (valueOrDefault, item);
	}

	public int GetPickUpRange()
	{
		return ConfigCommonParamById.GetIntConfig("HonamiStoryMobilePickUpRange") ?? 1000;
	}

	public Nullable GetScanMachineById(int id)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigHonamiStoryScanMachineById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)284, (ELogAuthor)87, "HonamiStoryScanMachine表无效id", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config.Value;
	}

	public static HonamiStoryConfig GetOrCreateInstance()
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
		_Instance = new HonamiStoryConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HonamiStoryConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
