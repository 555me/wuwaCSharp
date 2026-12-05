using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.WorldMap;

namespace CSharpScript.Game.Module.Map;

public class MapConfig : ConfigBase
{
	private readonly Dictionary<string, FogTextureConfig> FogTextureConfigMap = new Dictionary<string, FogTextureConfig>();

	private Dictionary<int, bool>? MarkHasFunctionMap;

	private Dictionary<string, bool>? MapFogConfigMap;

	private Dictionary<int, TaskMark>? TaskMarkMap;

	private Dictionary<int, MapMark>? MapMarkMap;

	private Dictionary<int, DynamicMapMark>? DynamicMarkMap;

	private Dictionary<int, MonsterDetection>? MonsterDetectionMap;

	private Dictionary<int, IWorldMapNavigate>? WorldMapNavigateAreaMapInner;

	private Dictionary<int, IWorldMapNavigateCountry>? WorldMapNavigateCountryMapInner;

	private readonly List<IWorldMapNavigateCountryData> WorldMapNavigateCountryListInner = new List<IWorldMapNavigateCountryData>();

	private readonly HashSet<string> SearchLevelEntityConfigFailureLogSet = new HashSet<string>();

	private readonly Dictionary<string, MapBorder> MapBorderMapping = new Dictionary<string, MapBorder>();

	private readonly Dictionary<int, MultiMap> MultiMapConfigMapping = new Dictionary<int, MultiMap>();

	private readonly List<MultiMap> MultiMapConfigArray = new List<MultiMap>();

	private readonly Dictionary<int, int> AreaIdToMultiMapIdMapping = new Dictionary<int, int>();

	private readonly Dictionary<int, HashSet<int>> SubMapAreaSetMapping = new Dictionary<int, HashSet<int>>();

	private readonly HashSet<int> InstanceTeleporterIdList = new HashSet<int>();

	[StaticVariableRuleIgnore]
	public static bool EnableAsyncMiniMap;

	private static MapConfig? _Instance;

	public Dictionary<int, IWorldMapNavigate> WorldMapNavigateAreaMap => WorldMapNavigateAreaMapInner;

	public Dictionary<int, IWorldMapNavigateCountry> WorldMapNavigateCountryMap => WorldMapNavigateCountryMapInner;

	public List<IWorldMapNavigateCountryData> WorldMapNavigateCountryList => WorldMapNavigateCountryListInner;

	public static MapConfig Instance => _Instance;

	protected override bool OnInit()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00fb: Unknown result type (might be due to invalid IL or missing references)
		//IL_010a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_015d: Unknown result type (might be due to invalid IL or missing references)
		//IL_019f: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01fa: Unknown result type (might be due to invalid IL or missing references)
		//IL_0209: Unknown result type (might be due to invalid IL or missing references)
		MarkHasFunctionMap = new Dictionary<int, bool>();
		MapFogConfigMap = new Dictionary<string, bool>();
		IReadOnlyList<MapMarkRelativeSubType> configList = ConfigMapMarkRelativeSubTypeAll.GetConfigList(true);
		if (configList != null)
		{
			foreach (MapMarkRelativeSubType item in configList)
			{
				MapMarkRelativeSubType current = item;
				MarkHasFunctionMap[current.FunctionId] = true;
			}
		}
		IReadOnlyList<FogBlock> configList2 = ConfigFogBlockAll.GetConfigList(true);
		if (configList2 != null)
		{
			foreach (FogBlock item2 in configList2)
			{
				FogBlock current2 = item2;
				MapFogConfigMap[$"{current2.Block}_{current2.MapId}"] = true;
			}
		}
		IReadOnlyList<TaskMark> configList3 = ConfigTaskMarkAll.GetConfigList(true);
		if (configList3 != null)
		{
			TaskMarkMap = new Dictionary<int, TaskMark>();
			foreach (TaskMark item3 in configList3)
			{
				TaskMark current3 = item3;
				TaskMarkMap[current3.QuestId] = current3;
			}
		}
		IReadOnlyList<MonsterDetection> configList4 = ConfigMonsterDetectionAll.GetConfigList(true);
		if (configList4 != null)
		{
			MonsterDetectionMap = new Dictionary<int, MonsterDetection>();
			foreach (MonsterDetection item4 in configList4)
			{
				MonsterDetection current4 = item4;
				MonsterDetectionMap[current4.MarkId] = current4;
			}
		}
		IReadOnlyList<MapMark> configList5 = ConfigMapMarkAll.GetConfigList(true);
		if (configList5 != null)
		{
			MapMarkMap = new Dictionary<int, MapMark>();
			foreach (MapMark item5 in configList5)
			{
				MapMark current5 = item5;
				MapMarkMap[current5.MarkId] = current5;
			}
		}
		IReadOnlyList<DynamicMapMark> configList6 = ConfigDynamicMapMarkAll.GetConfigList(true);
		if (configList6 != null)
		{
			DynamicMarkMap = new Dictionary<int, DynamicMapMark>();
			foreach (DynamicMapMark item6 in configList6)
			{
				DynamicMapMark current6 = item6;
				DynamicMarkMap[current6.MarkId] = current6;
			}
		}
		InitWorldMapNavigateMap();
		InitFogTextureConfigMapping();
		InitMapBorderConfigMapping();
		InitMultiMapConfigMapping();
		InitInstanceTeleporterIdList();
		return true;
	}

	protected override bool OnClear()
	{
		MarkHasFunctionMap?.Clear();
		MapFogConfigMap?.Clear();
		TaskMarkMap?.Clear();
		MapMarkMap?.Clear();
		DynamicMarkMap?.Clear();
		WorldMapNavigateAreaMapInner?.Clear();
		WorldMapNavigateCountryMapInner?.Clear();
		MonsterDetectionMap?.Clear();
		SearchLevelEntityConfigFailureLogSet.Clear();
		FogTextureConfigMap?.Clear();
		MarkHasFunctionMap = null;
		MapFogConfigMap = null;
		MapBorderMapping.Clear();
		MultiMapConfigMapping.Clear();
		MultiMapConfigArray.Clear();
		AreaIdToMultiMapIdMapping.Clear();
		SubMapAreaSetMapping.Clear();
		InstanceTeleporterIdList.Clear();
		return true;
	}

	private void InitWorldMapNavigateMap()
	{
		WorldMapNavigateAreaMapInner = new Dictionary<int, IWorldMapNavigate>();
		WorldMapNavigateCountryMapInner = new Dictionary<int, IWorldMapNavigateCountry>();
		IReadOnlyList<Area> worldMapNavigateMap = ConfigAreaByLevel.GetConfigList(2, true) ?? new List<Area>();
		SetWorldMapNavigateMap(worldMapNavigateMap);
	}

	private void InitFogTextureConfigMapping()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<FogTextureConfig> allTileConfig = GetAllTileConfig();
		if (allTileConfig == null)
		{
			return;
		}
		foreach (FogTextureConfig item in allTileConfig)
		{
			FogTextureConfig current = item;
			string tileConfigKey = GetTileConfigKey(current.Block, current.MapId, (EMapGravityDirection)current.GravityFlip);
			FogTextureConfigMap[tileConfigKey] = current;
		}
	}

	private void InitMapBorderConfigMapping()
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MapBorder> mapBorderConfigList = GetMapBorderConfigList();
		if (mapBorderConfigList == null)
		{
			return;
		}
		foreach (MapBorder item in mapBorderConfigList)
		{
			MapBorder current = item;
			string mapBorderConfigKey = GetMapBorderConfigKey(current.BorderId, current.MapId);
			MapBorderMapping[mapBorderConfigKey] = current;
		}
	}

	private void InitMultiMapConfigMapping()
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<MultiMap> configList = ConfigMultiMapAll.GetConfigList(true);
		if (configList == null)
		{
			return;
		}
		foreach (MultiMap item in configList)
		{
			MultiMap current = item;
			MultiMapConfigMapping[current.Id] = current;
			MultiMapConfigArray.Add(current);
			HashSet<int> hashSet = new HashSet<int>();
			Span<int> areaBytes = current.GetAreaBytes();
			for (int i = 0; i < areaBytes.Length; i++)
			{
				int num = areaBytes[i];
				if (!AreaIdToMultiMapIdMapping.ContainsKey(num))
				{
					AreaIdToMultiMapIdMapping[num] = current.Id;
				}
				hashSet.Add(num);
			}
			SubMapAreaSetMapping[current.Id] = hashSet;
		}
	}

	private void InitInstanceTeleporterIdList()
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		foreach (InstEntityTeleporter item in ConfigInstEntityTeleporterAll.GetConfigList(true) ?? Array.Empty<InstEntityTeleporter>())
		{
			InstEntityTeleporter current = item;
			InstanceTeleporterIdList.Add(current.Id);
		}
	}

	private void SetWorldMapNavigateMap(IReadOnlyList<Area> areaList)
	{
		//IL_000d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_017f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0184: Unknown result type (might be due to invalid IL or missing references)
		foreach (Area area in areaList)
		{
			Area current = area;
			WorldMapNavigateImpl worldMapNavigateImpl = new WorldMapNavigateImpl
			{
				AreaId = current.AreaId,
				StateId = current.StateId,
				CountryId = current.CountryId,
				MarkId = current.DeliveryMarkId,
				MarkType = (EMarkType)current.DeliveryMarkType,
				SortIndex = current.SortIndex,
				MapConfigId = current.MapConfigId
			};
			WorldMapNavigateAreaMapInner[current.AreaId] = worldMapNavigateImpl;
			if (!WorldMapNavigateCountryMapInner.TryGetValue(current.CountryId, out IWorldMapNavigateCountry value))
			{
				value = new WorldMapNavigateCountryImpl
				{
					StateMap = null,
					AreaNavigateList = new List<IWorldMapNavigate>()
				};
				WorldMapNavigateCountryMapInner[current.CountryId] = value;
				WorldMapNavigateCountryData item = new WorldMapNavigateCountryData
				{
					CountryId = current.CountryId,
					NavigateCountry = value
				};
				WorldMapNavigateCountryListInner.Add(item);
				WorldMapNavigateCountryListInner.Sort((IWorldMapNavigateCountryData a, IWorldMapNavigateCountryData b) =>
				{
					//IL_001f: Unknown result type (might be due to invalid IL or missing references)
					//IL_0024: Unknown result type (might be due to invalid IL or missing references)
					//IL_004c: Unknown result type (might be due to invalid IL or missing references)
					//IL_0051: Unknown result type (might be due to invalid IL or missing references)
					Nullable countryConfig = InfluenceConfig.Instance.GetCountryConfig(a.CountryId);
					int num;
					Country valueOrDefault2;
					if (!countryConfig.HasValue)
					{
						num = 0;
					}
					else
					{
						valueOrDefault2 = countryConfig.GetValueOrDefault();
						num = valueOrDefault2.SortIndex;
					}
					int num2 = num;
					countryConfig = InfluenceConfig.Instance.GetCountryConfig(b.CountryId);
					int num3;
					if (!countryConfig.HasValue)
					{
						num3 = 0;
					}
					else
					{
						valueOrDefault2 = countryConfig.GetValueOrDefault();
						num3 = valueOrDefault2.SortIndex;
					}
					int value3 = num3;
					return num2.CompareTo(value3);
				});
			}
			int valueOrDefault = worldMapNavigateImpl.StateId.GetValueOrDefault();
			if (valueOrDefault != 0)
			{
				if (value.StateMap == null)
				{
					value.StateMap = new Dictionary<int, IWorldMapNavigateState>();
				}
				if (!value.StateMap.ContainsKey(valueOrDefault))
				{
					Dictionary<int, IWorldMapNavigateState>? stateMap = value.StateMap;
					WorldMapNavigateState worldMapNavigateState = new WorldMapNavigateState
					{
						StateId = valueOrDefault
					};
					State value2 = ExploreProgressConfig.Instance.GetStateConfigByStateId(valueOrDefault).Value;
					worldMapNavigateState.SortIndex = value2.SortIndex;
					worldMapNavigateState.AreaNavigateList = new List<IWorldMapNavigate>();
					stateMap[valueOrDefault] = worldMapNavigateState;
				}
				value.StateMap[valueOrDefault].AreaNavigateList.Add(worldMapNavigateImpl);
			}
			value.AreaNavigateList.Add(worldMapNavigateImpl);
		}
		foreach (IWorldMapNavigateCountry value4 in WorldMapNavigateCountryMapInner.Values)
		{
			value4.AreaNavigateList.Sort(CompareNavigate);
			if (value4.StateMap == null)
			{
				continue;
			}
			foreach (IWorldMapNavigateState value5 in value4.StateMap.Values)
			{
				value5.AreaNavigateList.Sort(CompareNavigate);
			}
		}
	}

	private static int CompareNavigate(IWorldMapNavigate a, IWorldMapNavigate b)
	{
		int sortIndex = a.SortIndex;
		int sortIndex2 = b.SortIndex;
		if (sortIndex != sortIndex2)
		{
			return sortIndex.CompareTo(sortIndex2);
		}
		return a.AreaId.CompareTo(b.AreaId);
	}

	public WorldMapNavigateBundle GetFullNavigateBundle()
	{
		return new WorldMapNavigateBundle
		{
			CountryList = WorldMapNavigateCountryListInner,
			CountryMap = WorldMapNavigateCountryMapInner,
			AreaMap = WorldMapNavigateAreaMapInner
		};
	}

	public WorldMapNavigateBundle BuildRecallFilteredNavigateBundle(HashSet<int> dungeonIds)
	{
		HashSet<int> hashSet = new HashSet<int>();
		foreach (int dungeonId in dungeonIds)
		{
			int? instanceMapConfigId = InstanceDungeonConfig.Instance.GetInstanceMapConfigId(dungeonId);
			if (instanceMapConfigId.HasValue)
			{
				hashSet.Add(instanceMapConfigId.Value);
			}
		}
		WorldMapNavigateBundle worldMapNavigateBundle = new WorldMapNavigateBundle();
		foreach (IWorldMapNavigateCountryData item in WorldMapNavigateCountryListInner)
		{
			IWorldMapNavigateCountry navigateCountry = item.NavigateCountry;
			List<IWorldMapNavigate> list = new List<IWorldMapNavigate>();
			foreach (IWorldMapNavigate areaNavigate in navigateCountry.AreaNavigateList)
			{
				if (hashSet.Contains(areaNavigate.MapConfigId))
				{
					list.Add(areaNavigate);
				}
			}
			if (list.Count == 0)
			{
				continue;
			}
			WorldMapNavigateCountryImpl worldMapNavigateCountryImpl = new WorldMapNavigateCountryImpl
			{
				AreaNavigateList = list,
				StateMap = null
			};
			if (navigateCountry.StateMap != null)
			{
				foreach (KeyValuePair<int, IWorldMapNavigateState> item2 in navigateCountry.StateMap)
				{
					List<IWorldMapNavigate> list2 = new List<IWorldMapNavigate>();
					foreach (IWorldMapNavigate areaNavigate2 in item2.Value.AreaNavigateList)
					{
						if (hashSet.Contains(areaNavigate2.MapConfigId))
						{
							list2.Add(areaNavigate2);
						}
					}
					if (list2.Count != 0)
					{
						WorldMapNavigateCountryImpl worldMapNavigateCountryImpl2 = worldMapNavigateCountryImpl;
						if (worldMapNavigateCountryImpl2.StateMap == null)
						{
							Dictionary<int, IWorldMapNavigateState> dictionary = (worldMapNavigateCountryImpl2.StateMap = new Dictionary<int, IWorldMapNavigateState>());
						}
						worldMapNavigateCountryImpl.StateMap[item2.Key] = new WorldMapNavigateState
						{
							StateId = item2.Value.StateId,
							SortIndex = item2.Value.SortIndex,
							AreaNavigateList = list2
						};
					}
				}
			}
			worldMapNavigateBundle.CountryList.Add(new WorldMapNavigateCountryData
			{
				CountryId = item.CountryId,
				NavigateCountry = worldMapNavigateCountryImpl
			});
			worldMapNavigateBundle.CountryMap[item.CountryId] = worldMapNavigateCountryImpl;
			foreach (IWorldMapNavigate item3 in list)
			{
				worldMapNavigateBundle.AreaMap[item3.AreaId] = item3;
			}
		}
		return worldMapNavigateBundle;
	}

	public Nullable GetTaskMarkConfig(int markId)
	{
		return ConfigTaskMarkByMarkId.GetConfig(markId, true);
	}

	public Nullable GetTaskMarkConfigByQuestId(int questId)
	{
		Dictionary<int, TaskMark>? taskMarkMap = TaskMarkMap;
		if (taskMarkMap == null)
		{
			return null;
		}
		return DictionaryExtension.GetValueOrNull<int, TaskMark>((IReadOnlyDictionary<int, TaskMark>)taskMarkMap, questId);
	}

	public Nullable GetMonsterDetectionConfig(int markId)
	{
		Dictionary<int, MonsterDetection>? monsterDetectionMap = MonsterDetectionMap;
		if (monsterDetectionMap == null)
		{
			return null;
		}
		return DictionaryExtension.GetValueOrNull<int, MonsterDetection>((IReadOnlyDictionary<int, MonsterDetection>)monsterDetectionMap, markId);
	}

	public IReadOnlyList<MapMark>? GetConfigMarks(int mapId)
	{
		IReadOnlyList<MapMark> configList = ConfigMapMarkByMapId.GetConfigList(mapId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)87, "GetConfigMarks-> 找不到MapMark对应MapId的配置", new ReadOnlySpan<(string, object)>(("mapId", (object)mapId)));
		}
		return configList;
	}

	public Nullable GetConfigMark(int markId)
	{
		Dictionary<int, MapMark>? mapMarkMap = MapMarkMap;
		if (mapMarkMap == null)
		{
			return null;
		}
		return DictionaryExtension.GetValueOrNull<int, MapMark>((IReadOnlyDictionary<int, MapMark>)mapMarkMap, markId);
	}

	public Dictionary<int, MapMark> GetConfigMarkMap()
	{
		return MapMarkMap;
	}

	public Nullable GetDynamicConfigMark(int markId)
	{
		Nullable config = ConfigDynamicMapMarkByMarkId.GetConfig(markId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)87, "找不到DynamicMapMark表", new ReadOnlySpan<(string, object)>(("markId", (object)markId)));
		}
		return config;
	}

	public Nullable SearchMarkConfig(int markId)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		if (MapMarkMap != null && MapMarkMap.TryGetValue(markId, out var value))
		{
			return OneOf<MapMark, DynamicMapMark>.op_Implicit(value);
		}
		if (DynamicMarkMap != null && DynamicMarkMap.TryGetValue(markId, out var value2))
		{
			return OneOf<MapMark, DynamicMapMark>.op_Implicit(value2);
		}
		return null;
	}

	public Nullable SearchMapConfigByType(int markId, EMarkType markType)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (MapMarkMap != null && MapMarkMap.TryGetValue(markId, out var value) && value.ObjectType == (int)markType)
		{
			return OneOf<MapMark, DynamicMapMark>.op_Implicit(value);
		}
		if (DynamicMarkMap != null && DynamicMarkMap.TryGetValue(markId, out var value2) && value2.ObjectType == (int)markType)
		{
			return OneOf<MapMark, DynamicMapMark>.op_Implicit(value2);
		}
		return null;
	}

	public int? SearchMarkInstanceDungeonId(int markId, EMarkType markType)
	{
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (markType == EMarkType.Custom)
		{
			return null;
		}
		Nullable val = SearchMapConfigByType(markId, markType);
		if (val.HasValue)
		{
			if (val.Value.IsT1)
			{
				MapMark asT = val.Value.AsT1;
				return asT.RelativeDungeonId;
			}
			if (val.Value.IsT2)
			{
				DynamicMapMark asT2 = val.Value.AsT2;
				return asT2.InstanceDungeonId;
			}
		}
		return null;
	}

	public Nullable GetTeleportConfigById(int teleportId)
	{
		Nullable config = ConfigTeleporterById.GetConfig(teleportId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)87, "找不到Teleporter表的配置,Id = ", new ReadOnlySpan<(string, object)>(("teleportId", (object)teleportId)));
		}
		return config;
	}

	public Nullable GetInstEntityTeleportConfigById(int instEntityTeleportId)
	{
		Nullable config = ConfigInstEntityTeleporterById.GetConfig(instEntityTeleportId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)87, "找不到InstEntityTeleporter表的配置,EntityId = ", new ReadOnlySpan<(string, object)>(("InstEntityTeleportId", (object)instEntityTeleportId)));
		}
		return config;
	}

	public bool GetIsInstanceTeleporterExist(int instEntityTeleportId)
	{
		return InstanceTeleporterIdList.Contains(instEntityTeleportId);
	}

	public Nullable GetTemporaryTeleportMarkConfigById(int markId)
	{
		Nullable config = ConfigTemporaryTeleportMarkByMarkId.GetConfig(markId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)87, "找不到TemporaryTeleportMark表的配置,Id = ", new ReadOnlySpan<(string, object)>(("markId", (object)markId)));
		}
		return config;
	}

	private string GetTileConfigKey(string blockIndex, int mapId, EMapGravityDirection mapGravity)
	{
		return $"{blockIndex}_{mapId}_{mapGravity}";
	}

	public Nullable GetTileConfig(string blockIndex, int mapId, EMapGravityDirection mapGravity)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		string tileConfigKey = GetTileConfigKey(blockIndex, mapId, mapGravity);
		if (FogTextureConfigMap.TryGetValue(tileConfigKey, out var value))
		{
			return value;
		}
		return null;
	}

	public IReadOnlyList<FogTextureConfig>? GetAllTileConfig()
	{
		return ConfigFogTextureConfigAll.GetConfigList(true);
	}

	public IReadOnlyList<FogTextureConfig>? GetAllTileConfigByMapId(int mapId)
	{
		return ConfigFogTextureConfigByMapId.GetConfigList(mapId, true);
	}

	public Nullable GetUnlockMapTileConfigById(int id)
	{
		return ConfigBlockSwitchById.GetConfig(id, true);
	}

	public List<MultiMap> GetSubMapConfigByGroupId(int groupId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		List<MultiMap> list = new List<MultiMap>();
		foreach (MultiMap item in MultiMapConfigArray)
		{
			MultiMap current = item;
			if (current.GroupId == groupId)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public Nullable GetSubMapConfigById(int id)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		if (MultiMapConfigMapping.TryGetValue(id, out var value))
		{
			return value;
		}
		return null;
	}

	public List<MultiMap> GetAllSubMapConfig()
	{
		return MultiMapConfigArray;
	}

	public Nullable GetSubMapConfigByAreaId(int areaId)
	{
		if (areaId == 0)
		{
			return null;
		}
		if (AreaIdToMultiMapIdMapping.TryGetValue(areaId, out var value))
		{
			return GetSubMapConfigById(value);
		}
		return null;
	}

	public bool IsAreaInSubMap(int multiMapId, int areaId)
	{
		if (SubMapAreaSetMapping.TryGetValue(multiMapId, out HashSet<int> value))
		{
			return value.Contains(areaId);
		}
		return false;
	}

	public Nullable GetCustomMarkConfig(int id)
	{
		Nullable config = ConfigCustomMarkByMarkId.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)87, "找不到CustomMark表的配置", new ReadOnlySpan<(string, object)>(("MarkId", (object)id)));
		}
		return config;
	}

	public Nullable GetFogBlockConfig(string blockIndex, int mapId)
	{
		string key = $"{blockIndex}_{mapId}";
		if (MapFogConfigMap != null && MapFogConfigMap.ContainsKey(key))
		{
			return ConfigFogBlockByBlockAndMapId.GetConfig(blockIndex, mapId, true);
		}
		return null;
	}

	public string GetLocalText(string textKey)
	{
		return ConfigMultiTextLang.GetLocalTextNew(textKey, (string)null) ?? "";
	}

	public Nullable GetEntityConfigByMapIdAndEntityId(int mapId, int entityId)
	{
		if (entityId == 0)
		{
			return null;
		}
		if (RecallQuestModel.Instance.IsInRecallInstance())
		{
			mapId = RecallQuestModel.Instance.GetMapId(mapId);
		}
		string item = $"{mapId}-{entityId}";
		if (SearchLevelEntityConfigFailureLogSet.Contains(item))
		{
			return null;
		}
		Nullable config = ConfigLevelEntityConfigByMapIdAndEntityId.GetConfig(mapId, entityId, true);
		if (!config.HasValue)
		{
			SearchLevelEntityConfigFailureLogSet.Add(item);
		}
		return config;
	}

	private string GetMapBorderConfigKey(int borderId, int mapId)
	{
		return $"{borderId}_{mapId}";
	}

	public Nullable GetMapBorderConfig(int borderId, int mapId)
	{
		string mapBorderConfigKey = GetMapBorderConfigKey(borderId, mapId);
		return DictionaryExtension.GetValueOrNull<string, MapBorder>((IReadOnlyDictionary<string, MapBorder>)MapBorderMapping, mapBorderConfigKey);
	}

	public IReadOnlyList<MapBorder>? GetMapBorderConfigList()
	{
		return ConfigMapBorderAll.GetConfigList(true);
	}

	public int? GetMapDissolveTime()
	{
		return ConfigCommonParamById.GetIntConfig("MapDissolveTime");
	}

	public Nullable GetSoundBoxMarkConfig(int markId)
	{
		Nullable config = ConfigSoundBoxMarkByMarkId.GetConfig(markId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)87, "找不到SoundBoxMark表的配置", new ReadOnlySpan<(string, object)>(("MarkId", (object)markId)));
		}
		return config;
	}

	public Nullable GetTreasureBoxMarkConfig(int markId)
	{
		Nullable config = ConfigTreasureBoxMarkByMarkId.GetConfig(markId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)87, "找不到TreasureBoxMark表的配置", new ReadOnlySpan<(string, object)>(("MarkId", (object)markId)));
		}
		return config;
	}

	public Nullable GetTreasureBoxDetectorMarkConfig(int markId)
	{
		Nullable config = ConfigTreasureBoxDetectorMarkByMarkId.GetConfig(markId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)50, "找不到TreasureBoxDetectorMark表的配置", new ReadOnlySpan<(string, object)>(("MarkId", (object)markId)));
		}
		return config;
	}

	public Nullable GetMapMarkFuncTypeConfigByFuncId(int functionType)
	{
		if (MarkHasFunctionMap != null && MarkHasFunctionMap.ContainsKey(functionType))
		{
			return ConfigMapMarkRelativeSubTypeByFunctionId.GetConfig(functionType, true);
		}
		return null;
	}

	public Nullable GetMapMarkFuncTypeConfigById(int id)
	{
		return ConfigMapMarkRelativeSubTypeById.GetConfig(id, true);
	}

	public string GetUiResourcePathById(string key)
	{
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		if (StringUtils.IsEmpty(key))
		{
			return "";
		}
		Nullable config = ConfigUiResourceById.GetConfig(key, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)57, (ELogAuthor)87, "找不到UiResource表的配置", new ReadOnlySpan<(string, object)>(("key", (object)key)));
			return "";
		}
		UiResource value = config.Value;
		return value.Path;
	}

	public IReadOnlyList<MultiMapAreaConfig>? GetMultiMapAreaConfigList()
	{
		return ConfigMultiMapAreaConfigAll.GetConfigList(true);
	}

	public IReadOnlyList<EnrichmentAreaConfig>? GetEnrichmentAreaConfigByItemId(int itemId)
	{
		return ConfigEnrichmentAreaConfigByItemId.GetConfigList(itemId, true);
	}

	public Nullable GetEnrichmentAreaConfigByEnrichmentId(int enrichmentId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<EnrichmentAreaConfig> configList = ConfigEnrichmentAreaConfigByEnrichmentId.GetConfigList(enrichmentId, true);
		if (configList != null && configList.Count > 0)
		{
			return configList[0];
		}
		return null;
	}

	public Nullable GetMapMarkByRelativeId(int relativeId, int instanceDungeonId)
	{
		return ConfigMapMarkByRelativeId.GetConfig(relativeId, instanceDungeonId, true);
	}

	public Nullable GetMapMarkByEntityConfigId(int entityId)
	{
		return ConfigMapMarkByEntityConfigId.GetConfig(entityId, true);
	}

	public IReadOnlyList<MapMark>? GetMapMarkListByInstanceDungeonId(int instanceDungeonId)
	{
		return ConfigMapMarkByInstanceDungeonId.GetConfigList(instanceDungeonId, true);
	}

	public Nullable GetMapPeriodicActivityConfig(EMapPeriodicActivityId id)
	{
		return ConfigMapPeriodicActivityById.GetConfig((int)id, true);
	}

	public IReadOnlyList<MapPeriodicActivity>? GetMapPeriodicActivityListConfigs()
	{
		return ConfigMapPeriodicActivityAll.GetConfigList(true);
	}

	public IReadOnlyList<MapRoadWays>? GetMapRoadWaysByMapId(int mapId)
	{
		return ConfigMapRoadWaysByMapId.GetConfigList(mapId, true);
	}

	public IReadOnlyList<MapFog>? GetMapFogByAreaId(int areaId)
	{
		return ConfigMapFogByAreaId.GetConfigList(areaId, true);
	}

	public static MapConfig GetOrCreateInstance()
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
		_Instance = new MapConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MapConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
