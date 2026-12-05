using System;
using System.Collections.Generic;
using Aki.Config;

[Config(0)]
public class HandBookConfig : ConfigBase
{
	private Dictionary<int, int>? AnimalMeshIdMap;

	private static HandBookConfig? _Instance;

	public static HandBookConfig Instance => _Instance;

	public IReadOnlyList<PhantomHandBook> GetPhantomHandBookConfig()
	{
		return ConfigPhantomHandBookAll.GetConfigList(true);
	}

	public IReadOnlyList<PhantomFetterHandBook> GetPhantomFetterHandBookConfig()
	{
		return ConfigPhantomFetterHandBookAll.GetConfigList(true);
	}

	public Nullable GetPhantomHandBookConfigById(int id)
	{
		return ConfigPhantomHandBookById.GetConfig(id, true);
	}

	public IReadOnlyList<PhantomHandBookPage> GetPhantomHandBookPageConfig()
	{
		return ConfigPhantomHandBookPageAll.GetConfigList(true);
	}

	public Nullable GetHandBookEntranceConfig(EHandBookTabType type)
	{
		return ConfigHandBookEntranceById.GetConfig((int)type, true);
	}

	public IReadOnlyList<HandBookEntrance> GetHandBookEntranceConfigList()
	{
		return ConfigHandBookEntranceAll.GetConfigList(true);
	}

	public Nullable GetWeaponHandBookConfig(int id)
	{
		return ConfigWeaponHandBookById.GetConfig(id, true);
	}

	public IReadOnlyList<WeaponHandBook> GetWeaponHandBookConfigList()
	{
		return ConfigWeaponHandBookAll.GetConfigList(true);
	}

	public Nullable GetMonsterHandBookConfigById(int id)
	{
		return ConfigMonsterHandBookById.GetConfig(id, true);
	}

	public Nullable GetMonsterHandBookConfigByMonsterId(int monsterId)
	{
		return ConfigMonsterHandBookByMonsterId.GetConfig(monsterId, true);
	}

	public IReadOnlyList<MonsterHandBook> GetMonsterHandBookConfigByType(int type)
	{
		return ConfigMonsterHandBookByType.GetConfigList(type, true);
	}

	public IReadOnlyList<MonsterHandBookType> GetMonsterHandBookTypeConfig()
	{
		return ConfigMonsterHandBookTypeAll.GetConfigList(true);
	}

	public Nullable GetMonsterHandBookTypeConfigById(int id)
	{
		return ConfigMonsterHandBookTypeById.GetConfig(id, true);
	}

	public IReadOnlyList<MonsterHandBook> GetMonsterHandBookConfigList()
	{
		return ConfigMonsterHandBookAll.GetConfigList(true);
	}

	public Nullable GetItemHandBookConfigById(int id)
	{
		return ConfigItemHandBookById.GetConfig(id, true);
	}

	public IReadOnlyList<ItemHandBook> GetItemHandBookConfigList()
	{
		return ConfigItemHandBookAll.GetConfigList(true);
	}

	public IReadOnlyList<ItemHandBook> GetItemHandBookConfigByType(int type)
	{
		return ConfigItemHandBookByType.GetConfigList(type, true);
	}

	public IReadOnlyList<ItemHandBookType> GetItemHandBookTypeConfigList()
	{
		return ConfigItemHandBookTypeAll.GetConfigList(true);
	}

	public Nullable GetItemHandBookTypeConfig(int type)
	{
		return ConfigItemHandBookTypeById.GetConfig(type, true);
	}

	public IReadOnlyList<AnimalHandBook> GetAnimalHandBookConfigList()
	{
		return ConfigAnimalHandBookAll.GetConfigList(true);
	}

	public Nullable GetAnimalHandBookConfigById(int id)
	{
		return ConfigAnimalHandBookById.GetConfig(id, true);
	}

	public Nullable GetAnimalHandBookConfigByMeshId(int meshId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		if (AnimalMeshIdMap == null)
		{
			AnimalMeshIdMap = new Dictionary<int, int>();
			foreach (AnimalHandBook config in ConfigAnimalHandBookAll.GetConfigList(true))
			{
				AnimalHandBook current = config;
				AnimalMeshIdMap[current.MeshId] = current.Id;
			}
		}
		if (AnimalMeshIdMap.TryGetValue(meshId, out var value) && value != 0)
		{
			return ConfigAnimalHandBookByMeshId.GetConfig(meshId, true);
		}
		return null;
	}

	public IReadOnlyList<ChipHandBook> GetAllChipHandBookConfig()
	{
		return ConfigChipHandBookAll.GetConfigList(true);
	}

	public IReadOnlyList<ChipHandBook> GetChipHandBookConfigList(int type)
	{
		return ConfigChipHandBookByType.GetConfigList(type, true);
	}

	public Nullable GetChipHandBookConfig(int id)
	{
		return ConfigChipHandBookById.GetConfig(id, true);
	}

	public IReadOnlyList<ChipType> GetChipTypeConfigList()
	{
		return ConfigChipTypeAll.GetConfigList(true);
	}

	public Nullable GetChipTypeConfig(int id)
	{
		return ConfigChipTypeById.GetConfig(id, true);
	}

	public Nullable GetNounHandBookConfig(int id)
	{
		return ConfigNounHandBookById.GetConfig(id, true);
	}

	public IReadOnlyList<NounHandBook> GetNounHandBookConfigList(int type)
	{
		return ConfigNounHandBookByType.GetConfigList(type, true);
	}

	public IReadOnlyList<NounType> GetNounTypeConfigList()
	{
		return ConfigNounTypeAll.GetConfigList(true);
	}

	public Nullable GetNounTypeConfig(int id)
	{
		return ConfigNounTypeById.GetConfig(id, true);
	}

	public IReadOnlyList<NounHandBook> GetNounTypeConfigAll()
	{
		return ConfigNounHandBookAll.GetConfigList(true);
	}

	public Nullable GetGeographyHandBookConfig(int id)
	{
		return ConfigGeographyHandBookById.GetConfig(id, true);
	}

	public IReadOnlyList<GeographyHandBook> GetAllGeographyHandBookConfig()
	{
		return ConfigGeographyHandBookAll.GetConfigList(true);
	}

	public IReadOnlyList<GeographyHandBook> GetGeographyHandBookConfigByType(int type)
	{
		return ConfigGeographyHandBookByType.GetConfigList(type, true);
	}

	public IReadOnlyList<GeographyHandBook> GetGeographyHandBookConfigByTabType(int tabType)
	{
		return ConfigGeographyHandBookByTabType.GetConfigList(tabType, true);
	}

	public IReadOnlyList<GeographyHandBook> GetGeographyHandBookConfigByTabTypeAndType(int tabType, int type)
	{
		return ConfigGeographyHandBookByTabTypeAndType.GetConfigList(tabType, type, true);
	}

	public Nullable GetGeographyTypeConfig(int id)
	{
		return ConfigGeographyTypeById.GetConfig(id, true);
	}

	public IReadOnlyList<GeographyType> GetGeographyTypeConfigList()
	{
		return ConfigGeographyTypeAll.GetConfigList(true);
	}

	public IReadOnlyList<GeographyTabType> GetGeographyTabList()
	{
		return ConfigGeographyTabTypeAll.GetConfigList(true);
	}

	public Nullable GetGeographyTabTypeById(int id)
	{
		return ConfigGeographyTabTypeById.GetConfig(id, true);
	}

	public IReadOnlyList<PhotographHandBook> GetAllPlotHandBookConfig()
	{
		return ConfigPhotographHandBookAll.GetConfigList(true);
	}

	public Nullable GetPlotHandBookConfig(int id)
	{
		return ConfigPhotographHandBookById.GetConfig(id, true);
	}

	public IReadOnlyList<PhotographHandBook> GetPlotHandBookConfigByType(int type)
	{
		return ConfigPhotographHandBookByType.GetConfigList(type, true);
	}

	public Nullable GetPlotTypeConfig(int id)
	{
		return ConfigPlotTypeById.GetConfig(id, true);
	}

	public IReadOnlyList<PlotType> GetPlotTypeConfigList()
	{
		return ConfigPlotTypeAll.GetConfigList(true);
	}

	public IReadOnlyList<HandBookQuestTab> GetQuestTabList()
	{
		return ConfigHandBookQuestTabAll.GetConfigList(true);
	}

	public Nullable GetQuestTab(int type)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (HandBookQuestTab config in ConfigHandBookQuestTabAll.GetConfigList(true))
		{
			HandBookQuestTab current = config;
			if (current.Type == type)
			{
				return current;
			}
		}
		return null;
	}

	public Nullable GetQuestPlotConfig(int questId)
	{
		return ConfigPlotHandBookConfigByQuestId.GetConfig(questId, true);
	}

	public static HandBookConfig GetOrCreateInstance()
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
		_Instance = new HandBookConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static HandBookConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
