using System;
using System.Collections.Generic;
using System.Text.Json;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Core.Common;
using CSharpScript.Core.Extension;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.UnopenedArea;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Mark;
using CSharpScript.Game.Module.Map.Misc;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant;
using CSharpScript.Game.Module.Map.View.BaseMap.Assistant.MapLifeEvent;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.NewWorld.SceneItem.Common.Component;
using Google.Protobuf.Collections;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map;

public class MapModel : ModelBase
{
	private int DynamicMarkId;

	private Dictionary<EMarkType, Dictionary<int, DynamicMarkCreateInfo>>? DynamicMarks;

	private Dictionary<int, Dictionary<int, bool>>? MarkVisibleStateRecord;

	private Dictionary<int, long>? SceneGamePlayRefQuestMap;

	private Dictionary<string, int[]>? OccupationResourceRefPlayMap;

	private Dictionary<int, DynamicMarkCreateInfo>? DynamicMarksSearchMap;

	private Dictionary<int, bool>? UnlockedTeleports;

	private Dictionary<int, bool>? UnlockedFogs;

	private Dictionary<int, bool>? UnlockedAreas;

	private TrackMapMarkParams? CurTrackParams;

	private Dictionary<int, IMarkShowState>? MarkExtraShowStateReference;

	private HashSet<int> CompleteMarks = new HashSet<int>();

	private Dictionary<int, int>? PendingAddEntityList;

	private HashSet<int>? PendingAddTempMapMarkList;

	private Dictionary<int, bool>? ServerUnlockedMarksMap;

	private List<int> UnlockMultiMapIds = new List<int>();

	private Dictionary<(int MapId, int Gravity, string Block), (int Id, int Priority)> UnlockMapBlockSwitchMap = new Dictionary<(int, int, string), (int, int)>();

	public readonly Vector LastSafeLocation = Vector.Create();

	public Circle? CacheEnrichmentAreaWorldMapCircle;

	public int CacheEnrichmentAreaEntityId;

	public Dictionary<int, MarkState> HonamiScanMarkInfo = new Dictionary<int, MarkState>();

	private Dictionary<int, TreasureBoxSlotInfo>? TreasureBoxSlotRawDataMap;

	private Dictionary<int, TemporaryTeleportInfo>? TemporaryTeleportInfoRawDataMap;

	private readonly Dictionary<(TreasureChestCountTargetType, int, TreasureChestStatType), TreasureChestCountData> TreasureChestCountMap = new Dictionary<(TreasureChestCountTargetType, int, TreasureChestStatType), TreasureChestCountData>();

	public Dictionary<EMapLifeEventListenerType, IMapLifeEventTriggerParam>? MapLifeEventListenerTriggerMap;

	private readonly List<MarkDefine.FishingShipMarkCacheInfo> CacheEntityMapMarkInfo = new List<MarkDefine.FishingShipMarkCacheInfo>();

	private readonly HashSet<int> RemoteTrackingMarkSet = new HashSet<int>();

	private Dictionary<string, SystemMarkHideInfoPb> SystemMarkHideInfoMap = new Dictionary<string, SystemMarkHideInfoPb>();

	private Dictionary<int, EMarkType>? EntityIdToMarkType;

	public int? LastHighLevelAreaInner;

	private Dictionary<EMapType, HashSet<EMarkType>>? ExtraMarkTypeMap;

	private Dictionary<EMapType, HashSet<int>>? ExtraMarkIdMap;

	private Dictionary<EMapType, ITileNum>? ExtraUiTileRange;

	private readonly Dictionary<int, HashSet<MapTeleportQueryInfo>> MarkQueryInfoInGrid = new Dictionary<int, HashSet<MapTeleportQueryInfo>>();

	private readonly TrimLru<int, List<(MapTeleportQueryInfo, double)>> MarkQueryInfoCache = new TrimLru<int, List<(MapTeleportQueryInfo, double)>>(3, false);

	private static MapModel? _Instance;

	public int? LastHighLevelArea
	{
		get
		{
			return LastHighLevelAreaInner;
		}
		set
		{
			LastHighLevelAreaInner = value;
		}
	}

	public int CurrentMapConfigId
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0048: Unknown result type (might be due to invalid IL or missing references)
			//IL_004d: Unknown result type (might be due to invalid IL or missing references)
			Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
			InstanceDungeon val;
			if (instanceDungeon.HasValue)
			{
				val = instanceDungeon.GetValueOrDefault();
				if (val.ViewMapId == 0)
				{
					if (!instanceDungeon.HasValue)
					{
						return 0;
					}
					val = instanceDungeon.GetValueOrDefault();
					return val.MapConfigId;
				}
			}
			val = instanceDungeon.Value;
			return val.ViewMapId;
		}
	}

	public int CurrentWorldMapConfigId
	{
		get
		{
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			//IL_001e: Unknown result type (might be due to invalid IL or missing references)
			//IL_003e: Unknown result type (might be due to invalid IL or missing references)
			//IL_0043: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_006c: Unknown result type (might be due to invalid IL or missing references)
			Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
			InstanceDungeon val;
			if (instanceDungeon.HasValue)
			{
				val = instanceDungeon.GetValueOrDefault();
				if (val.ViewMapId == 0)
				{
					val = instanceDungeon.Value;
					int? dungeonLocateWorldMapId = GetDungeonLocateWorldMapId(val.Id);
					if (!dungeonLocateWorldMapId.HasValue)
					{
						if (!instanceDungeon.HasValue)
						{
							return 0;
						}
						val = instanceDungeon.GetValueOrDefault();
						return val.MapConfigId;
					}
					return dungeonLocateWorldMapId.GetValueOrDefault();
				}
			}
			val = instanceDungeon.Value;
			return val.ViewMapId;
		}
	}

	public bool CurrentInWorld
	{
		get
		{
			int instanceId = CreatureModel.Instance.GetInstanceId();
			return WorldMapConfig.Instance.IsDungeonInWorld(instanceId);
		}
	}

	public EMapGravityDirection CurrentPlayerGravity
	{
		get
		{
			if ((Global.BaseCharacter?.CharacterActorComponent)?.MoveComp?.IsStandardGravity != true)
			{
				return EMapGravityDirection.Up;
			}
			return EMapGravityDirection.Down;
		}
	}

	public Vector? CurrentPlayerGravityDirection => (Global.BaseCharacter?.CharacterActorComponent)?.MoveComp?.GravityDirect;

	public bool IsPlayerInStandardGravity => CurrentPlayerGravity == EMapGravityDirection.Down;

	public static MapModel Instance => _Instance;

	protected override bool OnInit()
	{
		DynamicMarks = new Dictionary<EMarkType, Dictionary<int, DynamicMarkCreateInfo>>();
		UnlockedTeleports = new Dictionary<int, bool>();
		UnlockedFogs = new Dictionary<int, bool>();
		UnlockedAreas = new Dictionary<int, bool>();
		PendingAddEntityList = new Dictionary<int, int>();
		PendingAddTempMapMarkList = new HashSet<int>();
		MarkExtraShowStateReference = new Dictionary<int, IMarkShowState>();
		DynamicMarksSearchMap = new Dictionary<int, DynamicMarkCreateInfo>();
		MarkVisibleStateRecord = new Dictionary<int, Dictionary<int, bool>>();
		SceneGamePlayRefQuestMap = new Dictionary<int, long>();
		OccupationResourceRefPlayMap = new Dictionary<string, int[]>();
		ServerUnlockedMarksMap = new Dictionary<int, bool>();
		MapLifeEventListenerTriggerMap = new Dictionary<EMapLifeEventListenerType, IMapLifeEventTriggerParam>();
		TreasureBoxSlotRawDataMap = new Dictionary<int, TreasureBoxSlotInfo>();
		TemporaryTeleportInfoRawDataMap = new Dictionary<int, TemporaryTeleportInfo>();
		UnlockMapBlockSwitchMap = new Dictionary<(int, int, string), (int, int)>();
		SystemMarkHideInfoMap = new Dictionary<string, SystemMarkHideInfoPb>();
		EntityIdToMarkType = new Dictionary<int, EMarkType>();
		ExtraMarkTypeMap = new Dictionary<EMapType, HashSet<EMarkType>>();
		ExtraMarkIdMap = new Dictionary<EMapType, HashSet<int>>();
		ExtraUiTileRange = new Dictionary<EMapType, ITileNum>();
		InitTeleportMarkQueryCache();
		return true;
	}

	protected override bool OnChangeMode()
	{
		TrackModel.Instance.ClearTrackData();
		SetCurTrackMark(null);
		return true;
	}

	protected override bool OnClear()
	{
		DynamicMarks?.Clear();
		UnlockedTeleports?.Clear();
		UnlockedFogs?.Clear();
		UnlockedAreas?.Clear();
		PendingAddEntityList?.Clear();
		PendingAddTempMapMarkList?.Clear();
		MarkVisibleStateRecord?.Clear();
		SceneGamePlayRefQuestMap?.Clear();
		OccupationResourceRefPlayMap?.Clear();
		ServerUnlockedMarksMap?.Clear();
		TreasureBoxSlotRawDataMap?.Clear();
		TemporaryTeleportInfoRawDataMap?.Clear();
		TreasureChestCountMap.Clear();
		SystemMarkHideInfoMap.Clear();
		EntityIdToMarkType?.Clear();
		DynamicMarks = null;
		UnlockedTeleports = null;
		UnlockedFogs = null;
		UnlockedAreas = null;
		PendingAddEntityList = null;
		PendingAddTempMapMarkList = null;
		CurTrackParams = null;
		CacheEnrichmentAreaWorldMapCircle = null;
		CacheEnrichmentAreaEntityId = 0;
		ExtraMarkTypeMap = null;
		ExtraMarkIdMap = null;
		ExtraUiTileRange = null;
		return true;
	}

	public Dictionary<int, bool>? GetUnlockedTeleportMap()
	{
		return UnlockedTeleports;
	}

	public DynamicMarkCreateInfo? GetDynamicMark(int markId)
	{
		return DynamicMarksSearchMap?.GetValueOrDefault(markId);
	}

	public DynamicMarkCreateInfo? GetMark(EMarkType markType, int markId)
	{
		Dictionary<EMarkType, Dictionary<int, DynamicMarkCreateInfo>>? dynamicMarks = DynamicMarks;
		if (dynamicMarks != null && dynamicMarks.TryGetValue(markType, out Dictionary<int, DynamicMarkCreateInfo> value))
		{
			value.TryGetValue(markId, out var value2);
			return value2;
		}
		return null;
	}

	public Dictionary<int, DynamicMarkCreateInfo>? GetMarkByType(EMarkType markType)
	{
		return DynamicMarks.GetValueOrDefault(markType);
	}

	public int GetMarkCountByType(EMarkType markType)
	{
		Dictionary<EMarkType, Dictionary<int, DynamicMarkCreateInfo>>? dynamicMarks = DynamicMarks;
		return ((dynamicMarks == null) ? ((int?)null) : dynamicMarks.GetValueOrDefault(markType)?.Count).GetValueOrDefault();
	}

	public TTrackTarget GetConfigMarkTrackTarget(int markId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0043: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		if (configMark.HasValue)
		{
			MapMark value = configMark.Value;
			if (value.EntityConfigId > 0)
			{
				value = configMark.Value;
				return value.EntityConfigId;
			}
			value = configMark.Value;
			if (value.MarkVector.HasValue)
			{
				value = configMark.Value;
				return Vector.Create(value.MarkVector);
			}
		}
		return 0;
	}

	public QuestMarkCreateInfo? GetMarkByQuestId(int questId)
	{
		Dictionary<int, DynamicMarkCreateInfo> markByType = GetMarkByType(EMarkType.Quest);
		if (markByType != null)
		{
			foreach (QuestMarkCreateInfo value in markByType.Values)
			{
				if (value.NodeId != 0)
				{
					long treeId = value.TreeId;
					BaseBehaviorTree behaviorTree = GeneralLogicTreeModel.Instance.GetBehaviorTree(treeId);
					if (behaviorTree != null && behaviorTree.TreeConfigId == questId)
					{
						return value;
					}
				}
				else if (value.TreeId == questId)
				{
					return value;
				}
			}
		}
		return null;
	}

	public Dictionary<EMarkType, Dictionary<int, DynamicMarkCreateInfo>>? GetAllDynamicMarks()
	{
		return DynamicMarks;
	}

	public DynamicMarkCreateInfo? GetDynamicMarkInfoById(int markId)
	{
		DynamicMarkCreateInfo result = null;
		if (DynamicMarks != null)
		{
			foreach (Dictionary<int, DynamicMarkCreateInfo> value2 in DynamicMarks.Values)
			{
				if (value2.TryGetValue(markId, out var value))
				{
					result = value;
					break;
				}
			}
		}
		return result;
	}

	public void SetCurTrackMark(TrackMapMarkParams? trackMark)
	{
		CurTrackParams = trackMark;
	}

	public bool IsEqualToCurTrack(TrackMapMarkParams? trackMark)
	{
		if (trackMark?.MarkId == CurTrackParams?.MarkId && trackMark?.MarkType == CurTrackParams?.MarkType && trackMark?.Track == CurTrackParams?.Track)
		{
			return true;
		}
		return false;
	}

	public TrackMapMarkParams? GetCurTrackMark()
	{
		return CurTrackParams;
	}

	public void CreateServerSaveMark(DynamicMarkCreateInfo info)
	{
		CreateDynamicMark(info);
	}

	public int CreateDyMarkByEntity(int entityId, EMarkType markType, int configId, int mapId)
	{
		Dictionary<int, DynamicMarkCreateInfo> valueOrDefault = DynamicMarks.GetValueOrDefault(markType);
		if (valueOrDefault != null)
		{
			DynamicMarkCreateInfo dynamicMarkCreateInfo = null;
			foreach (DynamicMarkCreateInfo value in valueOrDefault.Values)
			{
				if ((int)(TTrackTarget_Int)value.TrackTarget == entityId)
				{
					dynamicMarkCreateInfo = value;
					break;
				}
			}
			if (dynamicMarkCreateInfo != null)
			{
				return dynamicMarkCreateInfo.MarkId.Value;
			}
		}
		DynamicMarkCreateInfo info = new DynamicMarkCreateInfo(new DynamicMarkCreateParams
		{
			TrackTarget = entityId,
			MarkConfigId = configId,
			MarkType = markType,
			DestroyOnUnTrack = true,
			MapAndDungeonInfo = new MapAndDungeonInfo
			{
				MapConfigId = mapId
			},
			EntityConfigId = entityId
		});
		return CreateMapMark(info);
	}

	public void CreateTempMapMark(int mapMarkId)
	{
		AddPendingTempMapMarkList(mapMarkId);
		EventSystem.Instance.Emit(EEventName.CreateTempMapMark, mapMarkId);
	}

	public HashSet<int> GetPendingAddTempMapMarkList()
	{
		return PendingAddTempMapMarkList;
	}

	public void ClearPendingAddTempMapMarkList()
	{
		PendingAddTempMapMarkList?.Clear();
	}

	public void AddPendingTempMapMarkList(int mapMarkId)
	{
		PendingAddTempMapMarkList?.Add(mapMarkId);
	}

	public void RemovePendingAddTempMapMark(int mapMarkId)
	{
		PendingAddTempMapMarkList?.Remove(mapMarkId);
	}

	public int CreateMapMark(DynamicMarkCreateInfo info)
	{
		info.MarkId = SpawnDynamicMarkId();
		CreateDynamicMark(info);
		return info.MarkId.Value;
	}

	public void CacheMapFishingShipMark(EntityMapMarkInfoPb[] entityMapMarkInfo)
	{
		CacheEntityMapMarkInfo.Clear();
		foreach (EntityMapMarkInfoPb val in entityMapMarkInfo)
		{
			List<MarkDefine.FishingShipMarkCacheInfo> cacheEntityMapMarkInfo = CacheEntityMapMarkInfo;
			MarkDefine.FishingShipMarkCacheInfo fishingShipMarkCacheInfo = new MarkDefine.FishingShipMarkCacheInfo
			{
				InstanceId = val.InstId,
				TemplateId = val.TemplateId
			};
			Vector location = val.Location;
			fishingShipMarkCacheInfo.PositionX = ((location != null) ? location.X : 0f);
			Vector location2 = val.Location;
			fishingShipMarkCacheInfo.PositionY = ((location2 != null) ? location2.Y : 0f);
			Vector location3 = val.Location;
			fishingShipMarkCacheInfo.PositionZ = ((location3 != null) ? location3.Z : 0f);
			cacheEntityMapMarkInfo.Add(fishingShipMarkCacheInfo);
			MapLogger.Debug((ELogAuthor)87, "标记系统->CacheMapFishingShipMark", ("MarkInfo", (object)val));
		}
		TryRecreateShipMark();
	}

	public void TryRecreateShipMark()
	{
		if (GetMarkCountByType(EMarkType.FishingShip) > 0)
		{
			return;
		}
		foreach (MarkDefine.FishingShipMarkCacheInfo item in CacheEntityMapMarkInfo)
		{
			FishingShipMarkCreateInfo info = new FishingShipMarkCreateInfo(new DynamicMarkCreateParams
			{
				TrackTarget = Vector.Create(item.PositionX, item.PositionY, item.PositionZ),
				MarkConfigId = 8,
				MarkType = EMarkType.FishingShip,
				TrackSource = ETrackSource.MapMark,
				EntityConfigId = item.TemplateId,
				MapAndDungeonInfo = new MapAndDungeonInfo
				{
					DungeonId = item.InstanceId
				}
			});
			CreateMapMark(info);
		}
	}

	public void RemoveFishingShipMarkAndCache()
	{
		CacheEntityMapMarkInfo.Clear();
		RemoveMapMarkByType(EMarkType.FishingShip);
	}

	public void SyncLocalShipLocationToCacheInfo()
	{
		Dictionary<int, DynamicMarkCreateInfo> markByType = GetMarkByType(EMarkType.FishingShip);
		if (markByType == null)
		{
			return;
		}
		foreach (DynamicMarkCreateInfo value in markByType.Values)
		{
			List<MarkDefine.FishingShipMarkCacheInfo> list = new List<MarkDefine.FishingShipMarkCacheInfo>();
			foreach (MarkDefine.FishingShipMarkCacheInfo item in CacheEntityMapMarkInfo)
			{
				if (item.TemplateId == value.EntityConfigId && item.InstanceId == value.InstanceDungeonId)
				{
					list.Add(item);
				}
			}
			Vector trackPositionByTrackTargetConfig = MapUtil.GetTrackPositionByTrackTargetConfig(value.TrackTarget, value.MapId);
			if (list.Count > 0)
			{
				foreach (MarkDefine.FishingShipMarkCacheInfo item2 in list)
				{
					item2.PositionX = trackPositionByTrackTargetConfig.X;
					item2.PositionY = trackPositionByTrackTargetConfig.Y;
					item2.PositionZ = trackPositionByTrackTargetConfig.Z;
				}
			}
			else
			{
				CacheEntityMapMarkInfo.Add(new MarkDefine.FishingShipMarkCacheInfo
				{
					InstanceId = value.InstanceDungeonId.GetValueOrDefault(),
					TemplateId = value.EntityConfigId.GetValueOrDefault(),
					PositionX = trackPositionByTrackTargetConfig.X,
					PositionY = trackPositionByTrackTargetConfig.Y,
					PositionZ = trackPositionByTrackTargetConfig.Z
				});
			}
		}
	}

	private bool IsNeedCheckSamePosition(DynamicMarkCreateInfo markInfo)
	{
		if (markInfo.MarkType != EMarkType.Quest && markInfo.MarkType != EMarkType.TemporaryTeleport && markInfo.MarkType != EMarkType.TreasureBoxDetector)
		{
			return markInfo.MarkType != EMarkType.Custom;
		}
		return false;
	}

	public void ResetDynamicMarkData()
	{
		MarkExtraShowStateReference?.Clear();
		ServerUnlockedMarksMap?.Clear();
		Dictionary<int, DynamicMarkCreateInfo> valueOrDefault = DynamicMarks.GetValueOrDefault(EMarkType.Quest);
		Dictionary<EMarkType, Dictionary<int, DynamicMarkCreateInfo>>? dynamicMarks = DynamicMarks;
		Dictionary<int, DynamicMarkCreateInfo> markCreateInfoList = ((dynamicMarks != null) ? dynamicMarks.GetValueOrDefault(EMarkType.Entity) : null);
		Dictionary<EMarkType, Dictionary<int, DynamicMarkCreateInfo>> exploreEntityDynamicMarks = GetExploreEntityDynamicMarks();
		DynamicMarks?.Clear();
		DynamicMarksSearchMap?.Clear();
		AddDynamicMarkDataList(EMarkType.Quest, valueOrDefault);
		AddDynamicMarkDataList(EMarkType.Entity, markCreateInfoList);
		AddExploreEntityDynamicMarks(exploreEntityDynamicMarks);
	}

	private void AddDynamicMarkDataList(EMarkType markType, Dictionary<int, DynamicMarkCreateInfo>? markCreateInfoList)
	{
		if (markCreateInfoList == null)
		{
			return;
		}
		DynamicMarks[markType] = markCreateInfoList;
		foreach (DynamicMarkCreateInfo value in markCreateInfoList.Values)
		{
			DynamicMarksSearchMap[value.MarkId.Value] = value;
		}
	}

	private void AddExploreEntityDynamicMarks(Dictionary<EMarkType, Dictionary<int, DynamicMarkCreateInfo>> exploreEntityDynamicMarks)
	{
		foreach (KeyValuePair<EMarkType, Dictionary<int, DynamicMarkCreateInfo>> exploreEntityDynamicMark in exploreEntityDynamicMarks)
		{
			DynamicMarks[exploreEntityDynamicMark.Key] = exploreEntityDynamicMark.Value;
			foreach (DynamicMarkCreateInfo value in exploreEntityDynamicMark.Value.Values)
			{
				DynamicMarksSearchMap[value.MarkId.Value] = value;
			}
		}
	}

	private Dictionary<EMarkType, Dictionary<int, DynamicMarkCreateInfo>> GetExploreEntityDynamicMarks()
	{
		Dictionary<EMarkType, Dictionary<int, DynamicMarkCreateInfo>> dictionary = new Dictionary<EMarkType, Dictionary<int, DynamicMarkCreateInfo>>();
		Dictionary<int, DynamicMarkCreateInfo> valueOrDefault = DynamicMarks.GetValueOrDefault(EMarkType.SightSpot);
		if (valueOrDefault != null)
		{
			dictionary[EMarkType.SightSpot] = valueOrDefault;
		}
		valueOrDefault = DynamicMarks.GetValueOrDefault(EMarkType.FlyingHunter);
		if (valueOrDefault != null)
		{
			dictionary[EMarkType.FlyingHunter] = valueOrDefault;
		}
		valueOrDefault = DynamicMarks.GetValueOrDefault(EMarkType.Frostbite);
		if (valueOrDefault != null)
		{
			dictionary[EMarkType.Frostbite] = valueOrDefault;
		}
		return dictionary;
	}

	private void CreateDynamicMark(DynamicMarkCreateInfo info)
	{
		if (DynamicMarks == null)
		{
			return;
		}
		MapLogger.Debug((ELogAuthor)87, "标记系统->CreateDynamicMark", ("DynamicMarkCreateInfo", (object)info));
		if (!DynamicMarks.TryGetValue(info.MarkType, out Dictionary<int, DynamicMarkCreateInfo> value))
		{
			value = new Dictionary<int, DynamicMarkCreateInfo>();
			DynamicMarks[info.MarkType] = value;
		}
		DynamicMarkCreateInfo dynamicMarkCreateInfo = null;
		foreach (DynamicMarkCreateInfo value2 in value.Values)
		{
			if (IsNeedCheckSamePosition(info) && value2.TrackTarget is TTrackTarget_Vector tTrackTarget_Vector && info.TrackTarget is TTrackTarget_Vector tTrackTarget_Vector2 && tTrackTarget_Vector == tTrackTarget_Vector2)
			{
				dynamicMarkCreateInfo = value2;
			}
			if (value2.MarkId == info.MarkId)
			{
				dynamicMarkCreateInfo = value2;
			}
		}
		if (dynamicMarkCreateInfo != null)
		{
			MapLogger.Debug((ELogAuthor)87, "标记系统->existMarkInfo", ("DynamicMarkCreateInfo", (object)info));
			RemoveMapMark(dynamicMarkCreateInfo.MarkType, dynamicMarkCreateInfo.MarkId);
		}
		value[info.MarkId.Value] = info;
		DynamicMarksSearchMap[info.MarkId.Value] = info;
		EventSystem.Instance.Emit(EEventName.CreateMapMark, info);
	}

	public void SetTrackMark(EMarkType markType, int markId, bool value)
	{
		EventSystem.Instance.Emit(EEventName.TrackMapMark, markType, markId, value);
		if (!value && DynamicMarks != null && DynamicMarks.TryGetValue(markType, out Dictionary<int, DynamicMarkCreateInfo> value2) && value2.TryGetValue(markId, out var value3) && value3 != null && value3.DestroyOnUnTrack)
		{
			RemoveMapMark(markType, markId);
		}
	}

	public bool IsMarkIdExist(EMarkType type, int markId)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0081: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		if (DynamicMarks == null || type == EMarkType.None || markId == 0)
		{
			return false;
		}
		if (DynamicMarks.TryGetValue(type, out Dictionary<int, DynamicMarkCreateInfo> value))
		{
			return value.ContainsKey(markId);
		}
		Nullable val = MapConfig.Instance.SearchMarkConfig(markId);
		if (val.HasValue)
		{
			if (val.Value.IsT1)
			{
				MapMark asT = val.Value.AsT1;
				return asT.ObjectType == (int)type;
			}
			if (val.Value.IsT2)
			{
				DynamicMapMark asT2 = val.Value.AsT2;
				return asT2.ObjectType == (int)type;
			}
		}
		return false;
	}

	public EMarkType? GetMarkTypeByMarkId(int markId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		DynamicMarkCreateInfo dynamicMark = GetDynamicMark(markId);
		if (dynamicMark != null)
		{
			return dynamicMark.MarkType;
		}
		Nullable val = MapConfig.Instance.SearchMarkConfig(markId);
		if (val.HasValue)
		{
			if (val.Value.IsT1)
			{
				MapMark asT = val.Value.AsT1;
				return (EMarkType)asT.ObjectType;
			}
			if (val.Value.IsT2)
			{
				DynamicMapMark asT2 = val.Value.AsT2;
				return (EMarkType)asT2.ObjectType;
			}
		}
		return null;
	}

	public (int, EMarkType)? GetSoundBoxDetectMark()
	{
		Dictionary<int, DynamicMarkCreateInfo> markByType = GetMarkByType(EMarkType.SoundBox);
		if (markByType != null && markByType.Count > 0)
		{
			DynamicMarkCreateInfo dynamicMarkCreateInfo = null;
			using (Dictionary<int, DynamicMarkCreateInfo>.ValueCollection.Enumerator enumerator = markByType.Values.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					dynamicMarkCreateInfo = enumerator.Current;
				}
			}
			return (dynamicMarkCreateInfo.MarkId.Value, dynamicMarkCreateInfo.MarkType);
		}
		Dictionary<int, DynamicMarkCreateInfo> markByType2 = GetMarkByType(EMarkType.CalmingWindBell);
		if (markByType2 != null && markByType2.Count > 0)
		{
			DynamicMarkCreateInfo dynamicMarkCreateInfo2 = null;
			using (Dictionary<int, DynamicMarkCreateInfo>.ValueCollection.Enumerator enumerator = markByType2.Values.GetEnumerator())
			{
				if (enumerator.MoveNext())
				{
					dynamicMarkCreateInfo2 = enumerator.Current;
				}
			}
			return (dynamicMarkCreateInfo2.MarkId.Value, dynamicMarkCreateInfo2.MarkType);
		}
		return null;
	}

	public (int, EMarkType)? GetSoundBoxDetectMarkCalc()
	{
		Dictionary<int, DynamicMarkCreateInfo> markByType = GetMarkByType(EMarkType.SoundBox);
		Dictionary<int, DynamicMarkCreateInfo> markByType2 = GetMarkByType(EMarkType.CalmingWindBell);
		if ((markByType == null || markByType.Count == 0) && (markByType2 == null || markByType2.Count == 0))
		{
			return null;
		}
		int currentWorldMapConfigId = CurrentWorldMapConfigId;
		List<DynamicMarkCreateInfo> list = new List<DynamicMarkCreateInfo>();
		if (markByType != null)
		{
			foreach (DynamicMarkCreateInfo value in markByType.Values)
			{
				if (value.MapId == currentWorldMapConfigId)
				{
					list.Add(value);
				}
			}
		}
		if (markByType2 != null)
		{
			foreach (DynamicMarkCreateInfo value2 in markByType2.Values)
			{
				if (value2.MapId == currentWorldMapConfigId)
				{
					list.Add(value2);
				}
			}
		}
		if (list.Count > 0)
		{
			DynamicMarkCreateInfo dynamicMarkCreateInfo = list[0];
			double num = double.MaxValue;
			Vector playerPosition = WorldMapModel.Instance.GetPlayerPosition();
			foreach (DynamicMarkCreateInfo item in list)
			{
				Vector val = Vector.Create((IVector)(object)((TTrackTarget_Vector)item.TrackTarget).Value);
				double num2 = Vector.Dist(playerPosition, val);
				if (num2 < num)
				{
					num = num2;
					dynamicMarkCreateInfo = item;
				}
			}
			return (dynamicMarkCreateInfo.MarkId.Value, dynamicMarkCreateInfo.MarkType);
		}
		return GetSoundBoxDetectMark();
	}

	public bool IsConfigMarkIdUnlock(int markId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		if (!configMark.HasValue)
		{
			return false;
		}
		MapMark value = configMark.Value;
		if (!IsMarkIdExist((EMarkType)value.ObjectType, markId))
		{
			return false;
		}
		bool flag = IsFogUnlock(configMark.Value);
		bool flag2 = IsConditionUnlock(configMark.Value);
		return flag & flag2;
	}

	private bool IsFogUnlock(MapMark markConfig)
	{
		if (markConfig.FogShow == 1)
		{
			return true;
		}
		return CheckFogUnlocked(markConfig.FogHide);
	}

	private bool IsConditionUnlock(MapMark markConfig)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Invalid comparison between Unknown and I4
		int showCondition = markConfig.ShowCondition;
		int markId = markConfig.MarkId;
		if (showCondition < 0)
		{
			return (int)GetMarkExtraShowState(markId).ShowFlag > 0;
		}
		if (showCondition == 0)
		{
			return true;
		}
		return IsMarkUnlockedByServer(markId);
	}

	public void RemoveMapMark(EMarkType? markType, int? markId)
	{
		if (DynamicMarks != null && markType.HasValue && markId.HasValue && DynamicMarks.TryGetValue(markType.Value, out Dictionary<int, DynamicMarkCreateInfo> value) && value != null)
		{
			RemoveTrackMarkId(markId.Value);
			bool flag = value.Remove(markId.Value);
			DynamicMarksSearchMap?.Remove(markId.Value);
			if (flag)
			{
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("markType", markType);
				buffer[1] = ("markId", markId);
				MapLogger.Debug((ELogAuthor)87, "标记系统->RemoveMapMark", buffer);
				EventSystem.Instance.Emit(EEventName.RemoveMapMark, markType.Value, markId.Value);
			}
		}
	}

	public void RemoveMapMarkByType(EMarkType markType)
	{
		Dictionary<int, DynamicMarkCreateInfo> markByType = GetMarkByType(markType);
		if (markByType == null || markByType.Count <= 0)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (DynamicMarkCreateInfo value in markByType.Values)
		{
			if (value.MarkId.HasValue)
			{
				hashSet.Add(value.MarkId.Value);
			}
		}
		foreach (int item in hashSet)
		{
			RemoveMapMark(markType, item);
		}
	}

	public void RemoveMapMarksByConfigId(EMarkType? markType, int? markConfigId)
	{
		if (DynamicMarks == null || !markType.HasValue || !markConfigId.HasValue || !DynamicMarks.TryGetValue(markType.Value, out Dictionary<int, DynamicMarkCreateInfo> value) || value == null)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (KeyValuePair<int, DynamicMarkCreateInfo> item in value)
		{
			if (item.Value.MarkType == markType)
			{
				list.Add(item.Key);
			}
		}
		foreach (int item2 in list)
		{
			RemoveMapMark(markType, item2);
		}
	}

	public void RemoveDynamicMapMark(int? markId)
	{
		if (markId.HasValue)
		{
			Dictionary<int, DynamicMarkCreateInfo>? dynamicMarksSearchMap = DynamicMarksSearchMap;
			if (dynamicMarksSearchMap != null && dynamicMarksSearchMap.TryGetValue(markId.Value, out DynamicMarkCreateInfo value))
			{
				RemoveMapMark(value?.MarkType, value?.MarkId);
				return;
			}
		}
		Log.Instance.Error((ELogModule)59, (ELogAuthor)87, "找不到mark id:", new ReadOnlySpan<(string, object)>(("markId", (object)markId)));
	}

	public void UpdateCustomMarkInfo(int markId, Vector newVector)
	{
		if (DynamicMarks != null)
		{
			DynamicMarkCreateInfo value2;
			if (!DynamicMarks.TryGetValue(EMarkType.Custom, out Dictionary<int, DynamicMarkCreateInfo> value))
			{
				Log.Instance.Error((ELogModule)59, (ELogAuthor)87, "找不到markId", default(ReadOnlySpan<(string, object)>));
			}
			else if (value.TryGetValue(markId, out value2))
			{
				value2.TrackTarget = newVector;
			}
		}
	}

	public void ReplaceCustomMarkIcon(int markId, int newConfigId)
	{
		if (DynamicMarks != null && DynamicMarks.TryGetValue(EMarkType.Custom, out Dictionary<int, DynamicMarkCreateInfo> value) && value.TryGetValue(markId, out var value2))
		{
			value2.MarkConfigId = newConfigId;
			EventSystem.Instance.Emit(EEventName.MapReplaceMarkResponse, EMarkType.Custom, markId, newConfigId);
		}
	}

	public int SpawnDynamicMarkId()
	{
		return --DynamicMarkId;
	}

	public void UnlockTeleports(int[] ids, bool clearCache = false)
	{
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		if (clearCache)
		{
			UnlockedTeleports?.Clear();
		}
		if (ids.Length == 0)
		{
			return;
		}
		List<Teleporter> list = new List<Teleporter>();
		for (int i = 0; i < ids.Length; i++)
		{
			Nullable config = ConfigTeleporterById.GetConfig(ids[i], true);
			if (config.HasValue)
			{
				list.Add(config.Value);
			}
		}
		foreach (Teleporter item in list)
		{
			Teleporter current = item;
			if (current.TeleportEntityConfigId > 0)
			{
				CreatureController.Instance.ChangeLockTagByTeleportPbDataId(current.TeleportEntityConfigId, GameplayTagDefine.EGameplayTagId["物体.物体阶段.已解锁"]);
			}
			UnlockedTeleports[current.Id] = true;
			EventSystem.Instance.Emit(EEventName.UnlockTeleport, current.Id);
		}
	}

	public bool CheckTeleportUnlocked(int id)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Invalid comparison between Unknown and I4
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(id);
		MapMark val;
		if (configMark.HasValue)
		{
			val = configMark.GetValueOrDefault();
			if (val.MarkFuncType == 1)
			{
				return (int)GetMarkExtraShowState(id).ShowFlag == 1;
			}
		}
		if (configMark.HasValue)
		{
			val = configMark.Value;
			if (val.InstanceDungeonId != 0)
			{
				return IsInstanceTeleportUnlock(id);
			}
		}
		return UnlockedTeleports.GetValueOrDefault(id, defaultValue: false);
	}

	public bool IsTeleportLocked(int markId)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_000d: Invalid comparison between Unknown and I4
		if ((int)GetMarkExtraShowState(markId).ShowFlag != 2)
		{
			return !CheckTeleportUnlocked(markId);
		}
		return true;
	}

	public bool IsMarkDisable(int markId, bool isGamePlayHide)
	{
		//IL_000c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0012: Invalid comparison between Unknown and I4
		if (markId == 0)
		{
			return true;
		}
		if ((int)GetMarkExtraShowState(markId).ShowFlag == 2)
		{
			return true;
		}
		return isGamePlayHide;
	}

	public bool IsInstanceTeleportUnlock(int markId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		if (configMark.HasValue)
		{
			MapMark value = configMark.Value;
			if (value.InstanceDungeonId != 0)
			{
				if (!MapConfig.Instance.GetIsInstanceTeleporterExist(markId))
				{
					return false;
				}
				Nullable instEntityTeleportConfigById = MapConfig.Instance.GetInstEntityTeleportConfigById(markId);
				if (!instEntityTeleportConfigById.HasValue)
				{
					return false;
				}
				CreatureModel instance = CreatureModel.Instance;
				InstEntityTeleporter value2 = instEntityTeleportConfigById.Value;
				EntityHandle entityByPbDataId = instance.GetEntityByPbDataId(value2.EntityConfigId);
				if (entityByPbDataId == null)
				{
					return false;
				}
				WorldEntity? entity = entityByPbDataId.Entity;
				return ((entity == null) ? ((int?)null) : ((Entity)entity).GetComponent<SceneItemStateComponent>()?.StateTagId) == GameplayTagDefine.EGameplayTagId["关卡.Common.状态.激活"];
			}
		}
		return false;
	}

	public Dictionary<int, bool>? GetAllUnlockedFogs()
	{
		return UnlockedFogs;
	}

	public bool GetFogIsUnlocked(int fogId)
	{
		return UnlockedFogs?.GetValueOrDefault(fogId) ?? false;
	}

	public Dictionary<int, bool>? GetAllUnlockedAreas()
	{
		return UnlockedAreas;
	}

	public void AddUnlockedFogs(int fogId)
	{
		UnlockedFogs[fogId] = true;
		AddUnlockedAreaByFog(fogId);
		HonamiStoryModel.Instance.CurrentUnlockFogId = fogId;
		EventSystem.Instance.Emit(EEventName.MapOpenFogChange, fogId);
	}

	public void FullUpdateUnlockedFogs(RepeatedField<int> unlockFogIds)
	{
		UnlockedFogs.Clear();
		UnlockedAreas.Clear();
		foreach (int unlockFogId in unlockFogIds)
		{
			UnlockedFogs[unlockFogId] = true;
			AddUnlockedAreaByFog(unlockFogId);
		}
		EventSystem.Instance.Emit(EEventName.MapOpenFogFullUpdate, (IReadOnlyDictionary<int, bool>)UnlockedFogs);
	}

	private void AddUnlockedAreaByFog(int fogId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable mapFogConfig = WorldMapConfig.Instance.GetMapFogConfig(fogId);
		if (mapFogConfig.HasValue)
		{
			Dictionary<int, bool>? unlockedAreas = UnlockedAreas;
			MapFog value = mapFogConfig.Value;
			unlockedAreas[value.AreaId] = true;
		}
	}

	public bool CheckAreasUnlocked(int areaId, bool zeroAsUnlock = true)
	{
		if ((areaId == 0) & zeroAsUnlock)
		{
			return true;
		}
		return UnlockedAreas?.GetValueOrDefault(areaId) ?? false;
	}

	public bool CheckFogUnlocked(int fogId, int? dungeonId = null)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (fogId == 0)
		{
			return true;
		}
		if (dungeonId.HasValue && !WorldMapConfig.Instance.IsMapInWorld(dungeonId.Value))
		{
			Nullable config = InstanceDungeonConfig.Instance.GetConfig(dungeonId.Value);
			if (!config.HasValue)
			{
				return false;
			}
			InstanceDungeon valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.IsFogFullUnlock;
		}
		return UnlockedFogs?.GetValueOrDefault(fogId) ?? false;
	}

	public bool IsMarkFogUnlock(int markId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		if (!configMark.HasValue)
		{
			return false;
		}
		MapMark value = configMark.Value;
		if (value.FogShow == 1)
		{
			return true;
		}
		return CheckFogUnlocked(value.FogHide, value.RelativeDungeonId);
	}

	public void SetUnlockMultiMapIds(List<int> ids)
	{
		UnlockMultiMapIds = ids;
		EventSystem.Instance.Emit(EEventName.MultiMapUnlockChanged);
	}

	public void AddUnlockMultiMapIds(IEnumerable<int> ids)
	{
		UnlockMultiMapIds = NoLinq.UnionToList<int>((IEnumerable<int>)UnlockMultiMapIds, ids, (IEqualityComparer<int>)null);
		EventSystem.Instance.Emit(EEventName.MultiMapUnlockChanged);
	}

	public void SetUnlockMapBlockIds(List<int> ids)
	{
		UnlockMapBlockSwitchMap.Clear();
		AddUnlockMapBlockSwitches(ids);
		EventSystem.Instance.Emit(EEventName.MiniMapForceUpdate);
	}

	public void AddUnlockMapBlockIds(IEnumerable<int> ids)
	{
		AddUnlockMapBlockSwitches(ids);
		EventSystem.Instance.Emit(EEventName.MiniMapForceUpdate);
	}

	public bool CheckUnlockMultiMapIds(int id)
	{
		return UnlockMultiMapIds?.Contains(id) ?? false;
	}

	public int CheckUnlockMapBlockIds(string block, EMapGravityDirection gravity, int mapId)
	{
		if (!UnlockMapBlockSwitchMap.TryGetValue((mapId, (int)gravity, block), out (int, int) value))
		{
			return 0;
		}
		return value.Item1;
	}

	private void AddUnlockMapBlockSwitches(IEnumerable<int> ids)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0069: Unknown result type (might be due to invalid IL or missing references)
		//IL_0098: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		foreach (int id in ids)
		{
			Nullable unlockMapTileConfigById = MapConfig.Instance.GetUnlockMapTileConfigById(id);
			if (unlockMapTileConfigById.HasValue)
			{
				BlockSwitch value = unlockMapTileConfigById.Value;
				int mapConfigId = value.MapConfigId;
				value = unlockMapTileConfigById.Value;
				int gravityFlip = value.GravityFlip;
				value = unlockMapTileConfigById.Value;
				(int, int, string) tuple = (mapConfigId, gravityFlip, value.Block);
				value = unlockMapTileConfigById.Value;
				int priority = value.Priority;
				if (!UnlockMapBlockSwitchMap.TryGetValue(tuple, out (int, int) value2) || priority > value2.Item2)
				{
					Dictionary<(int MapId, int Gravity, string Block), (int Id, int Priority)> unlockMapBlockSwitchMap = UnlockMapBlockSwitchMap;
					(int, int, string) key = tuple;
					value = unlockMapTileConfigById.Value;
					unlockMapBlockSwitchMap[key] = (value.Id, priority);
				}
			}
		}
	}

	public int CheckIsInMultiMapWithAreaId(int areaId)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		int result = 0;
		foreach (MultiMap item in MapConfig.Instance.GetAllSubMapConfig())
		{
			MultiMap current = item;
			if (current.GetAreaBytes().Contains(areaId))
			{
				result = current.Id;
				break;
			}
		}
		return result;
	}

	public void AddEntityIdToPendingList(int entityId, int markId)
	{
		PendingAddEntityList[entityId] = markId;
	}

	public void RemoveEntityIdToPendingList(int entityId)
	{
		PendingAddEntityList.Remove(entityId);
	}

	public Dictionary<int, int>? GetEntityPendingList()
	{
		return PendingAddEntityList;
	}

	public bool IsInMapPolygon(Vector playerPosition)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		if (!CurrentInWorld)
		{
			return true;
		}
		if (LastSafeLocation.IsNearlyZero(9.999999747378752E-05))
		{
			LastSafeLocation.DeepCopy(playerPosition);
		}
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int num;
		InstanceDungeon valueOrDefault;
		if (!instanceDungeon.HasValue)
		{
			num = 0;
		}
		else
		{
			valueOrDefault = instanceDungeon.GetValueOrDefault();
			num = valueOrDefault.MapConfigId;
		}
		int mapId = num;
		instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int num2;
		if (!instanceDungeon.HasValue)
		{
			num2 = 0;
		}
		else
		{
			valueOrDefault = instanceDungeon.GetValueOrDefault();
			num2 = valueOrDefault.Id;
		}
		int dungeonId = num2;
		bool flag = UnopenedAreaController.Instance.OnCheckUnopenedArea(playerPosition, mapId, dungeonId);
		if (flag)
		{
			LastSafeLocation.DeepCopy(playerPosition);
		}
		return flag;
	}

	public Vector GetLastSafeLocation()
	{
		return LastSafeLocation;
	}

	public bool IsInUnopenedAreaPullback()
	{
		if (!GameModeModel.Instance.WorldDone)
		{
			return false;
		}
		if (GameModeModel.Instance.IsTeleport)
		{
			return false;
		}
		if (CurrentInWorld)
		{
			return UnopenedAreaController.Instance.CheckInPullback();
		}
		return false;
	}

	public void SetMarkExtraShowState(int markId, bool needFocus, MapMarkShowFlag showFlag)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		MarkExtraShowStateReference[markId] = new MarkShowState
		{
			Id = markId,
			NeedFocus = needFocus,
			ShowFlag = showFlag
		};
		EventSystem.Instance.Emit(EEventName.OnMarkItemShowStateChange, markId);
	}

	public IMarkShowState GetMarkExtraShowState(int markId)
	{
		IMarkShowState markShowState = MarkExtraShowStateReference?.GetValueOrDefault(markId);
		if (markShowState == null)
		{
			markShowState = new MarkShowState
			{
				Id = markId,
				NeedFocus = false,
				ShowFlag = (MapMarkShowFlag)0
			};
		}
		EMarkType? markTypeByMarkId = GetMarkTypeByMarkId(markId);
		if (markTypeByMarkId.HasValue && IsMarkForbidGravityTeleport(markId, markTypeByMarkId.Value))
		{
			markShowState.ShowFlag = (MapMarkShowFlag)2;
		}
		return markShowState;
	}

	public void UpdateCompleteMarks(int[] markIdList)
	{
		CompleteMarks.Clear();
		foreach (int item in markIdList)
		{
			CompleteMarks.Add(item);
		}
	}

	public void SetCompleteMarkState(int[] markIdList)
	{
		foreach (int item in markIdList)
		{
			CompleteMarks.Add(item);
		}
	}

	public bool IsCompleteMark(int markId)
	{
		return CompleteMarks.Contains(markId);
	}

	public bool IsMarkForbidGravityTeleport(int markId, EMarkType markType)
	{
		if (!OnlineModel.Instance.GetIsTeamModel())
		{
			return false;
		}
		if (GetMarkMapGravity(markId, markType) != EMapGravityDirection.Up)
		{
			return false;
		}
		if (WorldMapModel.Instance.IsGravityMap(GetMarkMapConfigId(markId, markType)))
		{
			return MapMarkConfigIsCanTeleport(markId);
		}
		return false;
	}

	public bool MapMarkConfigIsCanTeleport(int markId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
		if (!configMark.HasValue)
		{
			return false;
		}
		MapMark value = configMark.Value;
		if (value.ObjectType == 6 || value.ObjectType == 5)
		{
			return true;
		}
		return value.EnableQuickTransfer == 1;
	}

	public bool MapMarkIsCanTeleport(int markId)
	{
		if (!MapMarkConfigIsCanTeleport(markId))
		{
			return false;
		}
		return !IsTeleportLocked(markId);
	}

	public Nullable GetCurMapBorderConfig(int mapId, int instanceDungeonId, EMapType mapType, EMapGravityDirection gravity)
	{
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		Nullable curMapBorderByFilterFunc = GetCurMapBorderByFilterFunc((MapBorder config) =>
		{
			bool flag = config.InstanceDungeonId == instanceDungeonId && config.GravityFlip == (int)gravity;
			return (config.InstanceDungeonIdMapType != 0) ? (flag && config.InstanceDungeonIdMapType == (int)mapType) : flag;
		});
		if (curMapBorderByFilterFunc.HasValue)
		{
			return curMapBorderByFilterFunc.Value;
		}
		return GetCurMapBorderByFilterFunc((MapBorder config) => config.MapId == mapId && config.GravityFlip == (int)gravity && config.InstanceDungeonId == 0) ?? MapConfig.Instance.GetMapBorderConfig(1, mapId);
	}

	public Nullable GetCurMapBorderByFilterFunc(Func<MapBorder, bool> filterFunc)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		Nullable result = null;
		IReadOnlyList<MapBorder> mapBorderConfigList = MapConfig.Instance.GetMapBorderConfigList();
		if (mapBorderConfigList != null)
		{
			foreach (MapBorder item in mapBorderConfigList)
			{
				MapBorder current = item;
				int conditionId = current.ConditionId;
				if (filterFunc(current))
				{
					if (conditionId != 0 && !LevelGeneralController.Instance.CheckCondition(conditionId.ToString(), null, false))
					{
						break;
					}
					result = current;
				}
			}
		}
		return result;
	}

	public void ForceSetMarkVisible(EMarkType markType, int markId, bool visible)
	{
		if (!MarkVisibleStateRecord.TryGetValue((int)markType, out Dictionary<int, bool> value))
		{
			value = new Dictionary<int, bool>();
			MarkVisibleStateRecord[(int)markType] = value;
		}
		value[markId] = visible;
	}

	public bool GetMarkForceVisible(EMarkType markType, int markId)
	{
		bool result = true;
		if (MarkVisibleStateRecord.TryGetValue((int)markType, out Dictionary<int, bool> value) && value.TryGetValue(markId, out var value2))
		{
			result = value2;
		}
		return result;
	}

	public void AddOccupationInfo(OccupationPbInfo info)
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		Nullable newOccupationConfig = QuestNewConfig.Instance.GetNewOccupationConfig(info.ResourceName);
		if (!newOccupationConfig.HasValue)
		{
			return;
		}
		NewOccupationConfig value = newOccupationConfig.Value;
		if (string.IsNullOrEmpty(value.OccupationData))
		{
			return;
		}
		value = newOccupationConfig.Value;
		if (value.OccupationData == "Empty")
		{
			return;
		}
		value = newOccupationConfig.Value;
		OccupationData occupationData = Json.Parse<OccupationData>(value.OccupationData, (JsonSerializerOptions)null);
		if (occupationData != null)
		{
			int[] levelPlayIds = occupationData.LevelPlayIds;
			int[] array = levelPlayIds;
			foreach (int key in array)
			{
				SceneGamePlayRefQuestMap[key] = info.IncId;
			}
			OccupationResourceRefPlayMap[info.ResourceName] = levelPlayIds;
		}
	}

	public void RemoveOccupationInfo(string resource)
	{
		Dictionary<string, int[]>? occupationResourceRefPlayMap = OccupationResourceRefPlayMap;
		if (occupationResourceRefPlayMap != null && occupationResourceRefPlayMap.ContainsKey(resource))
		{
			int[] array = OccupationResourceRefPlayMap[resource];
			OccupationResourceRefPlayMap?.Remove(resource);
			int[] array2 = array;
			foreach (int key in array2)
			{
				SceneGamePlayRefQuestMap?.Remove(key);
			}
		}
	}

	public WorldLevelPlayOccupationResult IsLevelPlayOccupied(int levelPlayId)
	{
		Dictionary<int, long>? sceneGamePlayRefQuestMap = SceneGamePlayRefQuestMap;
		long? questId = ((sceneGamePlayRefQuestMap != null) ? DictionaryExtension.GetValueOrNull<int, long>((IReadOnlyDictionary<int, long>)sceneGamePlayRefQuestMap, levelPlayId) : ((long?)null));
		return new WorldLevelPlayOccupationResult
		{
			IsOccupied = (questId.HasValue && questId.Value != 0),
			QuestId = questId
		};
	}

	public bool IsMarkUnlockedByServer(int markId)
	{
		return ServerUnlockedMarksMap?.GetValueOrDefault(markId) ?? false;
	}

	public void SetMarkServerOpenState(int markId, bool state)
	{
		ServerUnlockedMarksMap[markId] = state;
	}

	public string GetMarkAreaText(int mapId, int entityId)
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		Nullable entityConfigByMapIdAndEntityId = MapConfig.Instance.GetEntityConfigByMapIdAndEntityId(mapId, entityId);
		int num;
		if (!entityConfigByMapIdAndEntityId.HasValue)
		{
			num = 0;
		}
		else
		{
			LevelEntityConfig valueOrDefault = entityConfigByMapIdAndEntityId.GetValueOrDefault();
			num = valueOrDefault.AreaId;
		}
		int areaId = num;
		return GetMarkAreaTextByAreaId(areaId);
	}

	public string GetMarkAreaTextByAreaId(int areaId)
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		int parentAreaId = AreaConfig.Instance.GetParentAreaId(areaId);
		Nullable areaInfo = AreaConfig.Instance.GetAreaInfo(areaId);
		string text;
		Area val;
		if (!areaInfo.HasValue)
		{
			text = "";
		}
		else
		{
			AreaConfig instance = AreaConfig.Instance;
			val = areaInfo.Value;
			text = instance.GetAreaLocalName(val.Title);
		}
		string text2 = text;
		Nullable areaInfo2 = AreaConfig.Instance.GetAreaInfo(parentAreaId);
		string text3;
		if (!areaInfo2.HasValue)
		{
			text3 = "";
		}
		else
		{
			AreaConfig instance2 = AreaConfig.Instance;
			val = areaInfo2.Value;
			text3 = instance2.GetAreaLocalName(val.Title);
		}
		string value = text3;
		string text4;
		if (!areaInfo.HasValue)
		{
			text4 = "";
		}
		else
		{
			InfluenceConfig instance3 = InfluenceConfig.Instance;
			val = areaInfo.Value;
			text4 = instance3.GetCountryTitle(val.CountryId);
		}
		string text5 = text4;
		int num;
		if (!areaInfo2.HasValue)
		{
			num = 0;
		}
		else
		{
			val = areaInfo2.GetValueOrDefault();
			num = val.Level;
		}
		int num2 = num;
		if (areaInfo2.HasValue)
		{
			val = areaInfo2.GetValueOrDefault();
			if (val.Father == 0)
			{
				goto IL_00eb;
			}
		}
		if (num2 > 0)
		{
			return $"{text5}-{value}-{text2}";
		}
		goto IL_00eb;
		IL_00eb:
		return text5 + "-" + text2;
	}

	public void UpdateBoxSlotInfo(TreasureBoxSlotInfo treasureBoxSlotInfo)
	{
		TreasureBoxSlotRawDataMap[treasureBoxSlotInfo.MarkId] = treasureBoxSlotInfo;
	}

	public void RemoveBoxSlotInfo(long slotId)
	{
		if (TreasureBoxSlotRawDataMap == null)
		{
			return;
		}
		foreach (TreasureBoxSlotInfo value in TreasureBoxSlotRawDataMap.Values)
		{
			if (value.DetectionSlotId == slotId)
			{
				TreasureBoxSlotRawDataMap.Remove(value.MarkId);
				break;
			}
		}
	}

	public void FullUpdateBoxSlotInfo(RepeatedField<TreasureBoxSlotInfo> allTreasureBoxSlotInfo)
	{
		TreasureBoxSlotRawDataMap.Clear();
		foreach (TreasureBoxSlotInfo item in allTreasureBoxSlotInfo)
		{
			UpdateBoxSlotInfo(item);
		}
	}

	public TreasureBoxSlotInfo? GetBoxSlotInfoByMarkId(int markId)
	{
		if (TreasureBoxSlotRawDataMap == null)
		{
			return null;
		}
		TreasureBoxSlotInfo result = null;
		foreach (TreasureBoxSlotInfo value in TreasureBoxSlotRawDataMap.Values)
		{
			if (value.MarkId == markId)
			{
				result = value;
				break;
			}
		}
		return result;
	}

	public void FullUpdateTreasureChestCount(IEnumerable<TreasureChestCountData> infoList)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		TreasureChestCountMap.Clear();
		foreach (TreasureChestCountData info in infoList)
		{
			TreasureChestCountMap[(info.TargetType, info.TargetId, info.StatType)] = info;
		}
		EventSystem.Instance.Emit<Nullable>(EEventName.OnTreasureChestCountChanged, null);
	}

	public void IncrementTreasureChestCount(TreasureChestStatType statType, IEnumerable<int> instanceIds, IEnumerable<int> areaIds)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00db: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0130: Unknown result type (might be due to invalid IL or missing references)
		HashSet<(TreasureChestCountTargetType, int, TreasureChestStatType)> hashSet = new HashSet<(TreasureChestCountTargetType, int, TreasureChestStatType)>();
		foreach (int instanceId in instanceIds)
		{
			hashSet.Add(((TreasureChestCountTargetType)0, instanceId, statType));
		}
		foreach (int areaId in areaIds)
		{
			hashSet.Add(((TreasureChestCountTargetType)1, areaId, statType));
		}
		foreach (var item in hashSet)
		{
			if (TreasureChestCountMap.TryGetValue(item, out TreasureChestCountData value))
			{
				TreasureChestCountData val = value;
				int currentCount = val.CurrentCount;
				val.CurrentCount = currentCount + 1;
			}
		}
		bool flag = false;
		foreach (TreasureChestCountData curTreasureChestCount in GetCurTreasureChestCountList())
		{
			if (hashSet.Contains((curTreasureChestCount.TargetType, curTreasureChestCount.TargetId, curTreasureChestCount.StatType)))
			{
				flag = true;
				break;
			}
		}
		EventSystem.Instance.Emit(EEventName.OnTreasureChestCountChanged, flag ? new Nullable(statType) : ((Nullable)null));
	}

	public TreasureChestCountData? GetTreasureChestCount(TreasureChestCountTargetType targetType, int targetId, TreasureChestStatType statType)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return TreasureChestCountMap.GetValueOrDefault((targetType, targetId, statType));
	}

	public List<TreasureChestCountData> GetTreasureChestCountList(TreasureChestCountTargetType targetType, int targetId)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		List<TreasureChestCountData> list = new List<TreasureChestCountData>();
		foreach (TreasureChestStatType item in CSharpScript.Game.Module.Map.MapDefine.MapDefine.TreasureChestStatTypeDisplayOrder)
		{
			TreasureChestCountData treasureChestCount = GetTreasureChestCount(targetType, targetId, item);
			if (treasureChestCount != null)
			{
				list.Add(treasureChestCount);
			}
		}
		return list;
	}

	public List<TreasureChestCountData> GetCurTreasureChestCountList()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Expected I4, but got Unknown
		if (!TryGetCurTreasureChestTarget(out TreasureChestCountTargetType targetType, out int targetId, out int[] statTypes))
		{
			return new List<TreasureChestCountData>();
		}
		List<TreasureChestCountData> list = new List<TreasureChestCountData>();
		foreach (TreasureChestCountData treasureChestCount in GetTreasureChestCountList(targetType, targetId))
		{
			if (Array.IndexOf(statTypes, (int)treasureChestCount.StatType) >= 0)
			{
				list.Add(treasureChestCount);
			}
		}
		return list;
	}

	private bool TryGetCurTreasureChestTarget(out TreasureChestCountTargetType targetType, out int targetId, out int[] statTypes)
	{
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cb: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		if (WorldMapModel.Instance.IsPlayerInInstanceDungeon())
		{
			Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
			targetType = (TreasureChestCountTargetType)0;
			int num;
			InstanceDungeon valueOrDefault;
			if (!instanceDungeon.HasValue)
			{
				num = 0;
			}
			else
			{
				valueOrDefault = instanceDungeon.GetValueOrDefault();
				num = valueOrDefault.Id;
			}
			targetId = num;
			object obj;
			if (!instanceDungeon.HasValue)
			{
				obj = null;
			}
			else
			{
				valueOrDefault = instanceDungeon.GetValueOrDefault();
				obj = valueOrDefault.GetTreasureChestStatTypesArray();
			}
			if (obj == null)
			{
				obj = Array.Empty<int>();
			}
			statTypes = (int[])obj;
			if (targetId != 0)
			{
				return statTypes.Length != 0;
			}
			return false;
		}
		targetType = (TreasureChestCountTargetType)1;
		targetId = 0;
		statTypes = Array.Empty<int>();
		Nullable areaInfo = AreaModel.Instance.AreaInfo;
		if (!areaInfo.HasValue)
		{
			return false;
		}
		foreach (int item in AreaModel.Instance.GetAllAreaIdInheritable(areaInfo.Value))
		{
			Nullable areaInfo2 = AreaConfig.Instance.GetAreaInfo(item);
			object obj2;
			if (!areaInfo2.HasValue)
			{
				obj2 = null;
			}
			else
			{
				Area valueOrDefault2 = areaInfo2.GetValueOrDefault();
				obj2 = valueOrDefault2.GetTreasureChestStatTypesArray();
			}
			if (obj2 == null)
			{
				obj2 = Array.Empty<int>();
			}
			int[] array = (int[])obj2;
			if (array.Length != 0)
			{
				targetId = item;
				statTypes = array;
				return true;
			}
		}
		return false;
	}

	public void UpdateTemporaryTeleportInfo(TemporaryTeleportInfo temporaryTeleportInfo)
	{
		TemporaryTeleportInfoRawDataMap[temporaryTeleportInfo.MarkId] = temporaryTeleportInfo;
		DynamicMarkCreateInfo dynamicMark = GetDynamicMark(temporaryTeleportInfo.MarkId);
		if (dynamicMark != null)
		{
			dynamicMark.TeleportId = (int)temporaryTeleportInfo.TemporaryTeleportId;
			if (temporaryTeleportInfo.Area > 0)
			{
				dynamicMark.AreaId = temporaryTeleportInfo.Area;
			}
		}
	}

	public void RemoveTemporaryTeleportInfo(int markId)
	{
		if (TemporaryTeleportInfoRawDataMap == null)
		{
			return;
		}
		foreach (TemporaryTeleportInfo value in TemporaryTeleportInfoRawDataMap.Values)
		{
			if (value.MarkId == markId)
			{
				TemporaryTeleportInfoRawDataMap.Remove(value.MarkId);
				break;
			}
		}
	}

	public void FullUpdateTemporaryTeleportInfo(RepeatedField<TemporaryTeleportInfo> allTemporaryTeleportInfo)
	{
		TemporaryTeleportInfoRawDataMap?.Clear();
		foreach (TemporaryTeleportInfo item in allTemporaryTeleportInfo)
		{
			UpdateTemporaryTeleportInfo(item);
		}
	}

	public int GetDungeonMapConfigId(int dungeonId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		if (dungeonId == 0)
		{
			return dungeonId;
		}
		Nullable dungeonConfig = WorldMapConfig.Instance.GetDungeonConfig(dungeonId);
		if (!dungeonConfig.HasValue)
		{
			return dungeonId;
		}
		InstanceDungeon value = dungeonConfig.Value;
		return value.MapConfigId;
	}

	public int? GetDungeonLocateWorldMapId(int dungeonId)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (dungeonId == 0)
		{
			return null;
		}
		Nullable dungeonConfig = WorldMapConfig.Instance.GetDungeonConfig(dungeonId);
		if (!dungeonConfig.HasValue)
		{
			return null;
		}
		InstanceDungeon value = dungeonConfig.Value;
		if (value.InstSubType == 12)
		{
			Nullable dungeonEntranceConfig = GetDungeonEntranceConfig(dungeonConfig.Value);
			if (dungeonEntranceConfig.HasValue)
			{
				value = dungeonEntranceConfig.Value;
				return value.MapConfigId;
			}
		}
		value = dungeonConfig.Value;
		return value.MapConfigId;
	}

	public Vector? GetDungeonLocateWorldMapLocation(int dungeonId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		if (dungeonId == 0)
		{
			return null;
		}
		Nullable dungeonConfig = WorldMapConfig.Instance.GetDungeonConfig(dungeonId);
		if (!dungeonConfig.HasValue)
		{
			return null;
		}
		InstanceDungeon value = dungeonConfig.Value;
		if (value.InstSubType != 12)
		{
			return null;
		}
		Nullable dungeonEntranceConfig = GetDungeonEntranceConfig(dungeonConfig.Value);
		if (dungeonEntranceConfig.HasValue)
		{
			value = dungeonConfig.Value;
			DungeonEntrance value2 = value.EntranceEntities(0).Value;
			int entranceEntityId = value2.EntranceEntityId;
			WorldMapModel instance = WorldMapModel.Instance;
			value = dungeonEntranceConfig.Value;
			return instance.GetEntityPosition(entranceEntityId, value.MapConfigId);
		}
		return null;
	}

	public Vector? GetDungeonExitLocation(int dungeonId)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		if (dungeonId == 0)
		{
			return null;
		}
		Nullable dungeonConfig = WorldMapConfig.Instance.GetDungeonConfig(dungeonId);
		if (!dungeonConfig.HasValue)
		{
			return null;
		}
		InstanceDungeon value = dungeonConfig.Value;
		if (value.InstSubType != 12)
		{
			return null;
		}
		value = dungeonConfig.Value;
		int pbDataId = value.ExitEntities(0);
		WorldMapModel instance = WorldMapModel.Instance;
		value = dungeonConfig.Value;
		return instance.GetEntityPosition(pbDataId, value.MapConfigId);
	}

	public Nullable GetDungeonEntranceConfig(InstanceDungeon config)
	{
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		if (config.EntranceEntitiesLength < 1)
		{
			MapLogger.ErrorOnce(config.Id, (ELogAuthor)87, "世界副本查找入口实体失败->实体列表为空", ("副本Id", (object)config.Id));
			return null;
		}
		DungeonEntrance value = config.EntranceEntities(0).Value;
		int dungeonId = value.DungeonId;
		Nullable dungeonConfig = WorldMapConfig.Instance.GetDungeonConfig(dungeonId);
		if (!dungeonConfig.HasValue)
		{
			object key = config.Id;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("副本Id", config.Id);
			buffer[1] = ("entranceDungeonId", dungeonId);
			MapLogger.ErrorOnce(key, (ELogAuthor)87, "世界副本查找入口实体失败->入口副本配置为空", buffer);
		}
		return dungeonConfig;
	}

	public int GetMarkMapConfigId(int markId, EMarkType markType)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		DynamicMarkCreateInfo mark = GetMark(markType, markId);
		if (mark == null)
		{
			Nullable val = MapConfig.Instance.SearchMarkConfig(markId);
			if (val.HasValue && val.GetValueOrDefault().IsT1)
			{
				MapMark asT = val.Value.AsT1;
				return asT.MapId;
			}
			if (val.HasValue && val.GetValueOrDefault().IsT2)
			{
				DynamicMapMark asT2 = val.Value.AsT2;
				return asT2.MapId;
			}
			return 8;
		}
		return mark.MapId;
	}

	public EMapGravityDirection GetMarkMapGravity(int markId, EMarkType markType)
	{
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		DynamicMarkCreateInfo mark = GetMark(markType, markId);
		if (mark == null)
		{
			Nullable configMark = MapConfig.Instance.GetConfigMark(markId);
			int? num;
			if (!configMark.HasValue)
			{
				num = null;
			}
			else
			{
				MapMark valueOrDefault = configMark.GetValueOrDefault();
				num = valueOrDefault.GravityFlip;
			}
			int? num2 = num;
			if (num2.HasValue)
			{
				return (EMapGravityDirection)num2.Value;
			}
			return EMapGravityDirection.Down;
		}
		return mark.MapGravity;
	}

	public int GetMarkAreaId(int markId, EMarkType markType)
	{
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00da: Unknown result type (might be due to invalid IL or missing references)
		DynamicMarkCreateInfo mark = GetMark(markType, markId);
		if (mark != null)
		{
			int valueOrDefault = mark.AreaId.GetValueOrDefault();
			if (valueOrDefault != 0)
			{
				return valueOrDefault;
			}
			return GetEntityConfigAreaId(mark.MapId, mark.EntityConfigId.GetValueOrDefault()).GetValueOrDefault();
		}
		Nullable val = MapConfig.Instance.SearchMarkConfig(markId);
		if (!val.HasValue)
		{
			goto IL_00eb;
		}
		OneOf<MapMark, DynamicMapMark> valueOrDefault2 = val.GetValueOrDefault();
		int? num;
		if (!valueOrDefault2.IsT1)
		{
			if (!valueOrDefault2.IsT2)
			{
				goto IL_00eb;
			}
			DynamicMapMark asT = val.Value.AsT2;
			int mapId = asT.MapId;
			asT = val.Value.AsT2;
			num = GetEntityConfigAreaId(mapId, asT.EntityConfigId);
		}
		else
		{
			MapMark asT2 = val.Value.AsT1;
			int mapId2 = asT2.MapId;
			asT2 = val.Value.AsT1;
			num = GetEntityConfigAreaId(mapId2, asT2.EntityConfigId);
		}
		goto IL_00f2;
		IL_00eb:
		num = 0;
		goto IL_00f2;
		IL_00f2:
		return num.GetValueOrDefault();
	}

	public int ResolveWorldMapMarkAreaId(int mapId, int areaId, TTrackTarget? trackTarget)
	{
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e1: Unknown result type (might be due to invalid IL or missing references)
		if (areaId != 0)
		{
			return areaId;
		}
		if (mapId != 912)
		{
			return 0;
		}
		Vector val;
		if (trackTarget is TTrackTarget_Vector tTrackTarget_Vector)
		{
			val = tTrackTarget_Vector.Value;
		}
		else
		{
			val = ((!(trackTarget is TTrackTarget_Vector2D tTrackTarget_Vector2D)) ? null : Vector.Create(tTrackTarget_Vector2D.Value.X, tTrackTarget_Vector2D.Value.Y, 0.0));
		}
		Vector val2 = val;
		if (val2 == null)
		{
			return 0;
		}
		ITilePosition tilePosition = MapUtil.GetTilePosition(val2);
		Nullable tileConfig = MapConfig.Instance.GetTileConfig($"{tilePosition.X}_{tilePosition.Y}", mapId, EMapGravityDirection.Down);
		if (tileConfig.HasValue)
		{
			FogTextureConfig value = tileConfig.Value;
			if (!string.IsNullOrEmpty(value.MapTilePath))
			{
				value = tileConfig.Value;
				int[] tileLoadFilterByAreaArray = value.GetTileLoadFilterByAreaArray();
				if (tileLoadFilterByAreaArray == null || tileLoadFilterByAreaArray.Length <= 0)
				{
					return 0;
				}
				return tileLoadFilterByAreaArray[0];
			}
		}
		return 0;
	}

	public int? GetPlayerMarkAreaId(int playerId)
	{
		ScenePlayerData? scenePlayerData = CreatureModel.Instance.GetScenePlayerData(playerId);
		if (scenePlayerData == null)
		{
			return OnlineModel.Instance.GetOtherScenePlayerDataByPlayerId(playerId)?.Area;
		}
		return scenePlayerData.GetAreaId();
	}

	public int GetWorldMapMarkAreaId(int markId, EMarkType markType)
	{
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_0101: Unknown result type (might be due to invalid IL or missing references)
		//IL_0106: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bd: Unknown result type (might be due to invalid IL or missing references)
		//IL_0125: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		if (markType == EMarkType.OtherPlayers)
		{
			return GetPlayerMarkAreaId(markId).GetValueOrDefault();
		}
		int markAreaId = GetMarkAreaId(markId, markType);
		if (markAreaId != 0)
		{
			return markAreaId;
		}
		int markMapConfigId = GetMarkMapConfigId(markId, markType);
		if (markMapConfigId != 912)
		{
			return 0;
		}
		DynamicMarkCreateInfo? mark = GetMark(markType, markId);
		TTrackTarget trackTarget = mark?.TrackTarget;
		if (mark != null)
		{
			return ResolveWorldMapMarkAreaId(markMapConfigId, 0, trackTarget);
		}
		Nullable val = MapConfig.Instance.SearchMarkConfig(markId);
		if (val.HasValue && val.GetValueOrDefault().IsT1)
		{
			MapMark asT = val.Value.AsT1;
			if (asT.EntityConfigId == 0)
			{
				Nullable markVector = asT.MarkVector;
				if (markVector.HasValue)
				{
					IntVector valueOrDefault = markVector.GetValueOrDefault();
					trackTarget = Vector.Create((double)valueOrDefault.X, (double)valueOrDefault.Y, (double)valueOrDefault.Z);
				}
			}
		}
		else if (val.HasValue)
		{
			OneOf<MapMark, DynamicMapMark> valueOrDefault2 = val.GetValueOrDefault();
			if (valueOrDefault2.IsT2)
			{
				DynamicMapMark asT2 = valueOrDefault2.AsT2;
				if (asT2.EntityConfigId == 0)
				{
					Nullable markVector = asT2.MarkVector;
					if (markVector.HasValue)
					{
						IntVector valueOrDefault3 = markVector.GetValueOrDefault();
						trackTarget = Vector.Create((double)valueOrDefault3.X, (double)valueOrDefault3.Y, (double)valueOrDefault3.Z);
					}
				}
			}
		}
		return ResolveWorldMapMarkAreaId(markMapConfigId, 0, trackTarget);
	}

	public static int? GetEntityConfigAreaId(int mapId, int entityId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		Nullable entityConfigByMapIdAndEntityId = MapConfig.Instance.GetEntityConfigByMapIdAndEntityId(mapId, entityId);
		if (!entityConfigByMapIdAndEntityId.HasValue)
		{
			return null;
		}
		LevelEntityConfig valueOrDefault = entityConfigByMapIdAndEntityId.GetValueOrDefault();
		return valueOrDefault.AreaId;
	}

	public int GetDungeonWorldMapConfigId(int instanceDungeonId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		Nullable dungeonConfig = WorldMapConfig.Instance.GetDungeonConfig(instanceDungeonId);
		InstanceDungeon val;
		if (dungeonConfig.HasValue)
		{
			val = dungeonConfig.Value;
			if (val.ViewMapId != 0)
			{
				val = dungeonConfig.Value;
				return val.ViewMapId;
			}
		}
		int? dungeonLocateWorldMapId = GetDungeonLocateWorldMapId(instanceDungeonId);
		if (!dungeonLocateWorldMapId.HasValue)
		{
			if (!dungeonConfig.HasValue)
			{
				return 0;
			}
			val = dungeonConfig.GetValueOrDefault();
			return val.MapConfigId;
		}
		return dungeonLocateWorldMapId.GetValueOrDefault();
	}

	public int GetInstanceIdByWorldMapId(int worldMapInstanceId)
	{
		if (worldMapInstanceId == CurrentWorldMapConfigId || !WorldMapConfig.Instance.IsMapInWorld(worldMapInstanceId))
		{
			return CreatureModel.Instance.GetInstanceId();
		}
		return worldMapInstanceId;
	}

	public void AddTrackMarkId(int markId)
	{
		RemoteTrackingMarkSet.Add(markId);
	}

	public void RemoveTrackMarkId(int markId)
	{
		RemoteTrackingMarkSet.Remove(markId);
	}

	public void ClearTrackMarkId()
	{
		RemoteTrackingMarkSet.Clear();
	}

	public bool IsMarkTracking(int markId)
	{
		return RemoteTrackingMarkSet.Contains(markId);
	}

	public void UpdateMarkHideInfo(SystemMarkHideInfoPb hideInfo)
	{
		string markHideInfoKey = GetMarkHideInfoKey(hideInfo.MapId, hideInfo.EntityConfigId);
		if (string.IsNullOrEmpty(hideInfo.HideInfo))
		{
			SystemMarkHideInfoMap.Remove(markHideInfoKey);
		}
		else
		{
			SystemMarkHideInfoMap[markHideInfoKey] = hideInfo;
		}
		EventSystem.Instance.Emit(EEventName.OnMarkItemUpdateMarkHideInfo);
	}

	public void ClearMarkHideInfo()
	{
		SystemMarkHideInfoMap.Clear();
	}

	public string GetMarkHideInfoKey(int mapId, int entityId)
	{
		return $"{mapId}_{entityId}";
	}

	public bool IsMarkHideByServer(int mapId, int entityId)
	{
		string markHideInfoKey = GetMarkHideInfoKey(mapId, entityId);
		return SystemMarkHideInfoMap.ContainsKey(markHideInfoKey);
	}

	public string? GetMarkHideReason(int mapId, int entityId)
	{
		string markHideInfoKey = GetMarkHideInfoKey(mapId, entityId);
		if (SystemMarkHideInfoMap.TryGetValue(markHideInfoKey, out SystemMarkHideInfoPb value) && value.HideInfo != null)
		{
			return ParseHideReason(value.HideInfo);
		}
		return null;
	}

	public string? ParseHideReason(string hideInfo)
	{
		if (hideInfo.ToLower() == "d")
		{
			return TextConfig.Instance.GetMultiText("Mark_Occupied_Not_Refresh_Text");
		}
		string[] array = hideInfo.Split('_');
		if (array.Length < 2)
		{
			return null;
		}
		string text = array[0].ToLower();
		int num = int.Parse(array[1]);
		if (text == "q")
		{
			string questName = QuestNewModel.Instance.GetQuestName(num);
			return TextConfig.Instance.GetMultiText("Mark_Quest_Occupied_Text", questName);
		}
		if (text == "l")
		{
			LevelPlayInfo levelPlayInfo = LevelPlayModel.Instance.GetLevelPlayInfo(num);
			if (levelPlayInfo != null)
			{
				string multiText = TextConfig.Instance.GetMultiText(levelPlayInfo.NameKey);
				return TextConfig.Instance.GetMultiText("Mark_Play_Occupied_Text", multiText);
			}
		}
		return null;
	}

	public void InitTeleportMarkQueryCache()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		foreach (MapMark value3 in MapConfig.Instance.GetConfigMarkMap().Values)
		{
			MapMark current = value3;
			if (current.ObjectType == 15 || current.ObjectType == 5 || current.ObjectType == 6 || current.ObjectType == 10 || current.ObjectType == 19 || current.EnableQuickTransfer == 1)
			{
				Vector val = Vector.Create();
				MapUtil.GetConfigPosition(current.EntityConfigId, val, current.RelativeDungeonId, useJsonInLocalVisualizationMode: false);
				MapTeleportQueryInfo item = new MapTeleportQueryInfo
				{
					MarkId = current.MarkId,
					MarkType = (EMarkType)current.ObjectType,
					MapId = current.MapId,
					InstanceDungeonId = current.RelativeDungeonId,
					Gravity = (EMapGravityDirection)current.GravityFlip,
					MultiMapId = current.MultiMapFloorId,
					ConnectMultiMapIds = (current.GetConnetMultiMapFloorIdArray() ?? Array.Empty<int>()),
					WorldPosition = val
				};
				int key = MapUtil.ConvertWorldPositionToIndex(val);
				if (!MarkQueryInfoInGrid.TryGetValue(key, out HashSet<MapTeleportQueryInfo> value))
				{
					HashSet<MapTeleportQueryInfo> value2 = new HashSet<MapTeleportQueryInfo> { item };
					MarkQueryInfoInGrid[key] = value2;
				}
				else
				{
					value.Add(item);
				}
			}
		}
	}

	public QueryNearestTeleporterResult QueryNearestTeleporter(int targetMarkId, EMarkType targetMarkType, Vector playerPosition)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		int? num = GetMark(targetMarkType, targetMarkId)?.InstanceDungeonId;
		int num2;
		MapMark valueOrDefault;
		if (!num.HasValue)
		{
			Nullable configMark = MapConfig.Instance.GetConfigMark(targetMarkId);
			if (!configMark.HasValue)
			{
				num2 = 0;
			}
			else
			{
				valueOrDefault = configMark.GetValueOrDefault();
				num2 = valueOrDefault.RelativeDungeonId;
			}
		}
		else
		{
			num2 = num.GetValueOrDefault();
		}
		int targetDungeonId = num2;
		DynamicMarkCreateInfo? mark = GetMark(targetMarkType, targetMarkId);
		EMapGravityDirection eMapGravityDirection;
		if (mark == null)
		{
			Nullable configMark = MapConfig.Instance.GetConfigMark(targetMarkId);
			if (configMark.HasValue)
			{
				valueOrDefault = configMark.GetValueOrDefault();
				_ = valueOrDefault.GravityFlip;
			}
			eMapGravityDirection = ((EMapGravityDirection?)null).GetValueOrDefault();
		}
		else
		{
			eMapGravityDirection = mark.MapGravity;
		}
		EMapGravityDirection targetGravity = eMapGravityDirection;
		return QueryNearestTeleporterInternal(targetMarkId, targetMarkType, playerPosition, (MapTeleportQueryInfo queryInfo) =>
		{
			//IL_0090: Unknown result type (might be due to invalid IL or missing references)
			//IL_0095: Unknown result type (might be due to invalid IL or missing references)
			if (targetMarkId == queryInfo.MarkId)
			{
				return false;
			}
			if (MapHelper.IsRecallContextMismatched(queryInfo.MarkId))
			{
				return false;
			}
			Nullable configMark2 = MapConfig.Instance.GetConfigMark(queryInfo.MarkId);
			if (targetDungeonId != queryInfo.InstanceDungeonId)
			{
				return false;
			}
			bool flag = IsTeleportLocked(queryInfo.MarkId);
			bool flag2 = IsMarkFogUnlock(queryInfo.MarkId);
			if (flag || !flag2)
			{
				return false;
			}
			if ((queryInfo.MarkType == EMarkType.SceneGameplay || queryInfo.MarkType == EMarkType.FixedSceneGameplay) && configMark2.HasValue)
			{
				LevelPlayModel instance = LevelPlayModel.Instance;
				MapMark value = configMark2.Value;
				LevelPlayInfo levelPlayInfo = instance.GetLevelPlayInfo(value.RelativeId);
				if (levelPlayInfo == null || levelPlayInfo.IsClose)
				{
					return false;
				}
				if (IsLevelPlayOccupied(levelPlayInfo.Id).IsOccupied)
				{
					return false;
				}
			}
			if (queryInfo.MarkType != EMarkType.TemporaryTeleport && queryInfo.MarkType != EMarkType.BigTeleport && queryInfo.MarkType != EMarkType.SmallTeleport && queryInfo.MarkType != EMarkType.SceneGameplay && queryInfo.MarkType != EMarkType.FixedSceneGameplay)
			{
				return false;
			}
			return targetGravity == EMapGravityDirection.All || queryInfo.Gravity == EMapGravityDirection.All || queryInfo.Gravity == targetGravity;
		});
	}

	private TTrackTarget GetMarkTrackTarget(int targetMarkId, EMarkType targetMarkType)
	{
		//IL_008b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bf: Unknown result type (might be due to invalid IL or missing references)
		//IL_009e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a3: Unknown result type (might be due to invalid IL or missing references)
		DynamicMarkCreateInfo mark = GetMark(targetMarkType, targetMarkId);
		TTrackTarget result = 0;
		if (mark == null)
		{
			Nullable configMark = MapConfig.Instance.GetConfigMark(targetMarkId);
			if (!configMark.HasValue)
			{
				object key = targetMarkId;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("trackTargetMarkId", targetMarkId);
				buffer[1] = ("targetMarkType", targetMarkType);
				MapLogger.ErrorOnce(key, (ELogAuthor)87, "查询标记追踪目标->目标的标记配置和数据都为空", buffer);
				return result;
			}
			MapMark value = configMark.Value;
			object result2;
			if (value.EntityConfigId <= 0)
			{
				value = configMark.Value;
				result2 = new TTrackTarget_Vector(Vector.Create(value.MarkVector));
			}
			else
			{
				value = configMark.Value;
				result2 = new TTrackTarget_Int(value.EntityConfigId);
			}
			return (TTrackTarget)result2;
		}
		return mark.TrackTarget;
	}

	private QueryNearestTeleporterResult QueryNearestTeleporterInternal(int targetMarkId, EMarkType targetMarkType, Vector playerPosition, Func<MapTeleportQueryInfo, bool>? filterFunction = null)
	{
		//IL_014b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0150: Unknown result type (might be due to invalid IL or missing references)
		//IL_015b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0160: Unknown result type (might be due to invalid IL or missing references)
		TTrackTarget markTrackTarget = GetMarkTrackTarget(targetMarkId, targetMarkType);
		if ((int)(markTrackTarget as TTrackTarget_Int) == 0)
		{
			return new QueryNearestTeleporterResult
			{
				TargetMarkId = targetMarkId,
				TargetMarkType = targetMarkType,
				FailedReason = EQueryNearestTeleporterFailedReason.NotFound
			};
		}
		int markMapConfigId = GetMarkMapConfigId(targetMarkId, targetMarkType);
		Vector trackPositionByTrackTargetConfig = MapUtil.GetTrackPositionByTrackTargetConfig(markTrackTarget, markMapConfigId);
		List<(MapTeleportQueryInfo, double)> list = MarkQueryInfoCache.Get(targetMarkId);
		if (list == null)
		{
			list = new List<(MapTeleportQueryInfo, double)>();
			int num = ConfigCommonParamById.GetIntConfig("QuickTransferRange").Value * 100;
			HashSet<int> queryNearestIndexSet = MapUtil.GetQueryNearestIndexSet(trackPositionByTrackTargetConfig, num);
			float num2 = num * num;
			foreach (int item2 in queryNearestIndexSet)
			{
				if (!MarkQueryInfoInGrid.TryGetValue(item2, out HashSet<MapTeleportQueryInfo> value))
				{
					continue;
				}
				foreach (MapTeleportQueryInfo item3 in value)
				{
					double num3 = Vector.DistSquared(item3.WorldPosition, trackPositionByTrackTargetConfig);
					if (num3 <= (double)num2)
					{
						list.Add((item3, num3));
					}
				}
			}
			MarkQueryInfoCache.Put(targetMarkId, list, 1);
			Nullable configMark = MapConfig.Instance.GetConfigMark(targetMarkId);
			int num4;
			if (!configMark.HasValue)
			{
				num4 = 0;
			}
			else
			{
				MapMark value2 = configMark.Value;
				int multiMapFloorId = value2.MultiMapFloorId;
				value2 = configMark.Value;
				num4 = GetEffectiveMultiMapId(multiMapFloorId, value2.GetConnetMultiMapFloorIdArray() ?? Array.Empty<int>());
			}
			int targetMultiMapId = num4;
			bool isLayered = targetMultiMapId != 0;
			float num5 = ConfigCommonParamById.GetIntConfig("SameLayerQuickTransferRange").GetValueOrDefault() * 100;
			double sameLayerRangeSquared = num5 * num5;
			list.Sort(((MapTeleportQueryInfo, double) a, (MapTeleportQueryInfo, double) b) =>
			{
				if (isLayered)
				{
					int num8 = ((!(a.Item2 <= sameLayerRangeSquared) || GetEffectiveMultiMapId(a.Item1.MultiMapId, a.Item1.ConnectMultiMapIds) != targetMultiMapId) ? 1 : 0);
					int num9 = ((!(b.Item2 <= sameLayerRangeSquared) || GetEffectiveMultiMapId(b.Item1.MultiMapId, b.Item1.ConnectMultiMapIds) != targetMultiMapId) ? 1 : 0);
					if (num8 != num9)
					{
						return num8 - num9;
					}
				}
				return a.Item2.CompareTo(b.Item2);
			});
		}
		foreach (var item4 in list)
		{
			MapTeleportQueryInfo item = item4.Item1;
			if (filterFunction == null || filterFunction(item))
			{
				double num6 = Vector.DistSquared(playerPosition, trackPositionByTrackTargetConfig);
				double num7 = Vector.DistSquared(item.WorldPosition, trackPositionByTrackTargetConfig);
				if (num6 <= num7)
				{
					return new QueryNearestTeleporterResult
					{
						TargetMarkId = targetMarkId,
						TargetMarkType = targetMarkType,
						FailedReason = EQueryNearestTeleporterFailedReason.PlayerCloserToTarget
					};
				}
				return new QueryNearestTeleporterResult
				{
					TargetMarkId = targetMarkId,
					TargetMarkType = targetMarkType,
					Info = item
				};
			}
		}
		return new QueryNearestTeleporterResult
		{
			TargetMarkId = targetMarkId,
			TargetMarkType = targetMarkType,
			FailedReason = EQueryNearestTeleporterFailedReason.NotFound
		};
	}

	private static int GetEffectiveMultiMapId(int multiMapId, int[] connectMultiMapIds)
	{
		if (multiMapId == 0 && connectMultiMapIds.Length != 0)
		{
			return connectMultiMapIds[0];
		}
		return multiMapId;
	}

	public EMarkType? GetEntityIdToMarkType(int entityId)
	{
		return EntityIdToMarkType?.GetValueOrDefault(entityId);
	}

	public void AddEntityIdToMarkType(int entityId, EMarkType markType)
	{
		EntityIdToMarkType[entityId] = markType;
	}

	public void RemoveEntityIdToMarkType(int entityId)
	{
		EntityIdToMarkType?.Remove(entityId);
	}

	public void UpdateHonamiScanMarkInfo(int markId, MarkState state)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		HonamiScanMarkInfo[markId] = state;
		EventSystem.Instance.Emit(EEventName.OnHonamiScanMarkInfoUpdate, markId);
	}

	public MarkState GetHonamiScanMarkInfo(int markId)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		return HonamiScanMarkInfo.GetValueOrDefault(markId, (MarkState)1);
	}

	public void ClearHonamiScanMarkInfo()
	{
		HonamiScanMarkInfo.Clear();
	}

	public void InitExtraUiMarkType(EMapType mapType)
	{
		if (ExtraMarkTypeMap != null)
		{
			ExtraMarkTypeMap[mapType] = new HashSet<EMarkType>();
		}
	}

	public void AddExtraUiMarkType(EMapType mapType, EMarkType markType)
	{
		if (ExtraMarkTypeMap != null && !ExtraMarkTypeMap.ContainsKey(mapType))
		{
			InitExtraUiMarkType(mapType);
		}
		ExtraMarkTypeMap?.GetValueOrDefault(mapType)?.Add(markType);
	}

	public bool HasExtraUiMarkType(EMapType mapType)
	{
		return ExtraMarkTypeMap?.GetValueOrDefault(mapType) != null;
	}

	public bool IsExtraUiMarkType(EMapType mapType, EMarkType markType)
	{
		return ExtraMarkTypeMap?.GetValueOrDefault(mapType)?.Contains(markType) == true;
	}

	public void ClearExtraUiMarkType(EMapType mapType)
	{
		ExtraMarkTypeMap?.Remove(mapType);
	}

	public void InitExtraUiMarkId(EMapType mapType)
	{
		if (ExtraMarkIdMap != null)
		{
			ExtraMarkIdMap[mapType] = new HashSet<int>();
		}
	}

	public void AddExtraUiMarkId(EMapType mapType, int markId)
	{
		if (ExtraMarkIdMap != null && !ExtraMarkIdMap.ContainsKey(mapType))
		{
			InitExtraUiMarkId(mapType);
		}
		ExtraMarkIdMap?.GetValueOrDefault(mapType)?.Add(markId);
	}

	public bool HasExtraUiMarkId(EMapType mapType)
	{
		return ExtraMarkIdMap?.GetValueOrDefault(mapType) != null;
	}

	public bool IsExtraUiMarkId(EMapType mapType, int markId)
	{
		return ExtraMarkIdMap?.GetValueOrDefault(mapType)?.Contains(markId) == true;
	}

	public void ClearExtraUiMarkId(EMapType mapType)
	{
		ExtraMarkIdMap?.Remove(mapType);
	}

	public void SetExtraUiTileRange(EMapType mapType, ITileNum tileRange)
	{
		if (ExtraUiTileRange != null)
		{
			ExtraUiTileRange[mapType] = tileRange;
		}
	}

	public void ClearExtraUiTileRange(EMapType mapType)
	{
		ExtraUiTileRange?.Remove(mapType);
	}

	public bool HasExtraUiTileRange(EMapType mapType)
	{
		return ExtraUiTileRange?.ContainsKey(mapType) ?? false;
	}

	public bool IsInExtraUiTileRange(EMapType mapType, Vector uiPosition)
	{
		if (ExtraUiTileRange == null || !ExtraUiTileRange.TryGetValue(mapType, out ITileNum value))
		{
			return true;
		}
		int num = (int)Math.Ceiling(uiPosition.X / 850.0);
		int num2 = (int)Math.Ceiling(uiPosition.Y / 850.0);
		if (num >= value.MinX && num <= value.MaxX && num2 >= value.MinY)
		{
			return num2 <= value.MaxY;
		}
		return false;
	}

	public static MapModel GetOrCreateInstance()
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
		_Instance = new MapModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static MapModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
