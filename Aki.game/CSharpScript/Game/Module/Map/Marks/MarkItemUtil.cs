using System;
using Aki.Config;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using UnrealEngine;

namespace CSharpScript.Game.Module.Map.Marks;

public static class MarkItemUtil
{
	public static CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? Create(OneOf<ConfigMarkCreateInfo, DynamicMarkCreateInfo, PlayerMarkCreateInfo> config, EMapType mapType, float markScale, UUIItem parent)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem result = null;
		if (config.IsT1)
		{
			return CreateConfigMark(config.AsT1.MarkId, config.AsT1.MarkConfig, mapType, markScale, parent);
		}
		if (config.IsT2)
		{
			return CreateDynamicMark(config.AsT2, mapType, markScale, parent);
		}
		if (config.IsT3)
		{
			result = new PlayerMarkItem(parent, config.AsT3, mapType, markScale);
			InitializeMarkItem(result);
			return result;
		}
		return result;
	}

	public static ConfigMarkItem? CreateConfigMark(int markId, MapMark markConfig, EMapType mapType, float markScale, UUIItem parent)
	{
		//IL_00fe: Unknown result type (might be due to invalid IL or missing references)
		//IL_037b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0118: Unknown result type (might be due to invalid IL or missing references)
		//IL_013c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_014e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0162: Unknown result type (might be due to invalid IL or missing references)
		//IL_0167: Unknown result type (might be due to invalid IL or missing references)
		//IL_017b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0180: Unknown result type (might be due to invalid IL or missing references)
		//IL_012a: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_0213: Unknown result type (might be due to invalid IL or missing references)
		//IL_0201: Unknown result type (might be due to invalid IL or missing references)
		//IL_022d: Unknown result type (might be due to invalid IL or missing references)
		//IL_023f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0259: Unknown result type (might be due to invalid IL or missing references)
		//IL_027d: Unknown result type (might be due to invalid IL or missing references)
		//IL_026b: Unknown result type (might be due to invalid IL or missing references)
		//IL_028f: Unknown result type (might be due to invalid IL or missing references)
		//IL_02a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_02b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_02e9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0303: Unknown result type (might be due to invalid IL or missing references)
		//IL_0312: Unknown result type (might be due to invalid IL or missing references)
		//IL_0321: Unknown result type (might be due to invalid IL or missing references)
		//IL_0330: Unknown result type (might be due to invalid IL or missing references)
		//IL_033f: Unknown result type (might be due to invalid IL or missing references)
		//IL_035d: Unknown result type (might be due to invalid IL or missing references)
		//IL_034e: Unknown result type (might be due to invalid IL or missing references)
		//IL_02c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d7: Unknown result type (might be due to invalid IL or missing references)
		//IL_036c: Unknown result type (might be due to invalid IL or missing references)
		ConfigMarkItem configMarkItem;
		switch ((EMarkType)markConfig.ObjectType)
		{
		case EMarkType.AreaMark:
			configMarkItem = new AreaMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.BigTeleport:
		case EMarkType.SmallTeleport:
			configMarkItem = new TeleportMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.NPC:
			configMarkItem = new MingSuNpcMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.Entity:
		{
			MapMark markConfig2 = markConfig;
			IntVector value = markConfig.MarkVector.Value;
			double num = value.X;
			value = markConfig.MarkVector.Value;
			double num2 = value.Y;
			value = markConfig.MarkVector.Value;
			configMarkItem = new EntityMarkItem(markId, markConfig2, parent, Vector.Create(num, num2, (double)value.Z), mapType, markScale);
			break;
		}
		case EMarkType.Custom:
			configMarkItem = null;
			break;
		case EMarkType.SceneGameplay:
			configMarkItem = new SceneGameplayMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.Parkour:
			configMarkItem = new ParkourMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.FixedSceneGameplay:
			configMarkItem = new FixedSceneGameplayMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.LandscapeMark:
			configMarkItem = new LandscapeMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.PunishReport:
			configMarkItem = new PunishReportMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.CorniceMeeting:
			configMarkItem = new CorniceMeetingMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.CaveHole:
			configMarkItem = new CaveHoleMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.DreamLinkRun:
			configMarkItem = new DreamLinkRunMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.LevelPlayReport:
			configMarkItem = new LevelPlayReportMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.GreatSwordChallenge:
			configMarkItem = new GreatSwordChallengeMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.HonamiScan:
			configMarkItem = new HonamiScanMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.InfrRoad:
			configMarkItem = new InfrRoadMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.InfrObservatory:
			configMarkItem = new InfrObservatoryMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.PhantomArenaNpc:
			configMarkItem = new PhantomArenaNpcMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.GeographAnswer:
			configMarkItem = new GeographAnswerMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.DiceGameNpc:
			configMarkItem = new DiceGameNpcMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.FloatLightForest:
			configMarkItem = new FloatLightForestMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.VillageInfr:
			configMarkItem = new VillageInfrMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.VillageInfrTree:
			configMarkItem = new VillageInfrTreeMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.SheriffAnomaly:
			configMarkItem = new SheriffAnomalyMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.SheriffQuest:
			configMarkItem = new SheriffQuestMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.DollGrabMachine:
			configMarkItem = new DollGrabMachineMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.RedNameMonster:
			configMarkItem = new RedNameMonsterMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.DartPoint:
			configMarkItem = new DartsMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		case EMarkType.WantedCriminal:
			configMarkItem = new WantedCriminalMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		default:
			configMarkItem = new ConfigMarkItem(markId, markConfig, parent, mapType, markScale);
			break;
		}
		if (configMarkItem != null)
		{
			InitializeConfigMarkItem(configMarkItem);
		}
		return configMarkItem;
	}

	public static CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem? CreateDynamicMark(DynamicMarkCreateInfo config, EMapType mapType, float markScale, UUIItem parent)
	{
		ServerMarkItem serverMarkItem;
		switch (config.MarkType)
		{
		case EMarkType.Custom:
			serverMarkItem = new CustomMarkItem(config, parent, mapType, markScale);
			break;
		case EMarkType.Quest:
			serverMarkItem = new TaskMarkItem((QuestMarkCreateInfo)config, parent, mapType, markScale);
			break;
		case EMarkType.Entity:
		case EMarkType.MoraleExploreBox:
			return CreateDynamicEntityMark(config.MarkId.Value, config.MarkConfigId, parent, config.TrackTarget, mapType, markScale);
		case EMarkType.TemporaryTeleport:
			serverMarkItem = new TemporaryTeleportMarkItem(config, parent, mapType, markScale);
			break;
		case EMarkType.SoundBox:
		case EMarkType.CalmingWindBell:
			serverMarkItem = new SoundBoxMarkItem(config, parent, mapType, markScale);
			break;
		case EMarkType.TreasureBox:
			serverMarkItem = new TreasureBoxMarkItem(config, parent, mapType, markScale);
			break;
		case EMarkType.TreasureBoxDetector:
			serverMarkItem = new TreasureBoxDetectorMarkItem(config, parent, mapType, markScale);
			break;
		case EMarkType.EnrichmentArea:
			serverMarkItem = new EnrichmentAreaItem(config, parent, mapType, markScale);
			break;
		case EMarkType.EnrichmentCollectProduct:
			serverMarkItem = new EnrichmentCollectProductItem(config, parent, mapType, markScale);
			break;
		case EMarkType.FishingShip:
			serverMarkItem = new FishingShipMarkItem((FishingShipMarkCreateInfo)config, parent, mapType, markScale);
			break;
		case EMarkType.FishingPoint:
			serverMarkItem = new FishingPointMarkItem((FishingPointMarkCreateInfo)config, parent, mapType, markScale);
			break;
		case EMarkType.SightSpot:
		case EMarkType.FlyingHunter:
		case EMarkType.Frostbite:
			serverMarkItem = new TraceExploreEntityMarkItem(config, parent, mapType, markScale);
			break;
		case EMarkType.HonamiScanItem:
			serverMarkItem = new HonamiScanItemMarkItem(config, parent, mapType, markScale);
			break;
		default:
			serverMarkItem = new ServerMarkItem(config, parent, mapType, markScale);
			break;
		}
		InitializeServerMarkItem(serverMarkItem);
		return serverMarkItem;
	}

	public static EntityMarkItem? CreateEntityMark(int markId, int markConfigId, UUIItem parent, TTrackTarget trackTarget, EMapType mapType, float markScale)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable configMark = MapConfig.Instance.GetConfigMark(markConfigId);
		if (!configMark.HasValue)
		{
			return null;
		}
		EntityMarkItem entityMarkItem = new EntityMarkItem(markId, configMark.Value, parent, trackTarget, mapType, markScale);
		InitializeMarkItem(entityMarkItem);
		return entityMarkItem;
	}

	public static DynamicEntityMarkItem? CreateDynamicEntityMark(int markId, int markConfigId, UUIItem parent, TTrackTarget trackTarget, EMapType mapType, float markScale)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		Nullable dynamicConfigMark = MapConfig.Instance.GetDynamicConfigMark(markConfigId);
		if (!dynamicConfigMark.HasValue)
		{
			return null;
		}
		DynamicEntityMarkItem dynamicEntityMarkItem = new DynamicEntityMarkItem(markId, dynamicConfigMark.Value, parent, trackTarget, mapType, markScale);
		MapModel instance = MapModel.Instance;
		DynamicMapMark value = dynamicConfigMark.Value;
		DynamicMarkCreateInfo mark = instance.GetMark((EMarkType)value.ObjectType, markId);
		if (mark != null)
		{
			dynamicEntityMarkItem.OverrideMapId = mark.MapId;
		}
		InitializeDynamicMarkItem(dynamicEntityMarkItem, mark?.MapGravity ?? EMapGravityDirection.All, trackTarget);
		return dynamicEntityMarkItem;
	}

	public static bool IsTrackPointedMarkInCurrentDungeon(ITrackData trackData, bool fallbackReturn = false)
	{
		return trackData.TrackSource switch
		{
			ETrackSource.MapMark => IsTrackPointedMarkInCurrentDungeonByMapMark(trackData, fallbackReturn), 
			ETrackSource.Instance => IsTrackPointedMarkInCurrentDungeonByInstance(trackData), 
			_ => true, 
		};
	}

	private static bool IsTrackPointedMarkInCurrentDungeonByMapMark(ITrackData trackData, bool fallbackReturn)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f9: Unknown result type (might be due to invalid IL or missing references)
		//IL_0109: Unknown result type (might be due to invalid IL or missing references)
		//IL_010e: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int? num;
		if (!instanceDungeon.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
			num = valueOrDefault.MapConfigId;
		}
		int? num2 = num;
		if (trackData.Id <= 0)
		{
			DynamicMarkCreateInfo dynamicMarkInfoById = MapModel.Instance.GetDynamicMarkInfoById(trackData.Id);
			if (dynamicMarkInfoById != null && dynamicMarkInfoById.MapId > 0)
			{
				if (dynamicMarkInfoById.MarkType == EMarkType.Quest)
				{
					return true;
				}
				return num2 == dynamicMarkInfoById.MapId;
			}
			return fallbackReturn;
		}
		DynamicMarkCreateInfo dynamicMarkInfoById2 = MapModel.Instance.GetDynamicMarkInfoById(trackData.Id);
		if (dynamicMarkInfoById2 != null && dynamicMarkInfoById2.MapId > 0)
		{
			if (dynamicMarkInfoById2.MarkType == EMarkType.Quest)
			{
				return true;
			}
			return num2 == dynamicMarkInfoById2.MapId;
		}
		Nullable configMark = MapConfig.Instance.GetConfigMark(trackData.Id);
		if (configMark.HasValue)
		{
			MapMark value = configMark.Value;
			if (value.MapId > 0)
			{
				int? num3 = num2;
				value = configMark.Value;
				return num3 == value.MapId;
			}
		}
		return fallbackReturn;
	}

	private static bool IsTrackPointedMarkInCurrentDungeonByInstance(ITrackData trackData)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		Nullable instanceDungeon = GameModeModel.Instance.InstanceDungeon;
		int? num;
		if (!instanceDungeon.HasValue)
		{
			num = null;
		}
		else
		{
			InstanceDungeon valueOrDefault = instanceDungeon.GetValueOrDefault();
			num = valueOrDefault.Id;
		}
		int? num2 = num;
		if (!num2.HasValue || !trackData.TrackInstanceId.HasValue)
		{
			return true;
		}
		DynamicMarkCreateInfo dynamicMarkInfoById = MapModel.Instance.GetDynamicMarkInfoById(trackData.Id);
		if (dynamicMarkInfoById != null && dynamicMarkInfoById.InstanceDungeonId.HasValue && dynamicMarkInfoById.MarkType == EMarkType.Quest)
		{
			return true;
		}
		return num2 == trackData.TrackInstanceId;
	}

	public static bool IsHideTrackInView(ITrackData trackData)
	{
		if (trackData.MarkType == EMarkType.Quest)
		{
			return false;
		}
		if (trackData.TrackHudEnable.HasValue)
		{
			return !trackData.TrackHudEnable.Value;
		}
		return trackData.TrackSource == ETrackSource.MapMark;
	}

	public static bool CanShowTrackMark(ITrackData? trackData)
	{
		if (trackData != null && IsTrackPointedMarkInCurrentDungeon(trackData, fallbackReturn: true))
		{
			return !IsHideTrackInView(trackData);
		}
		return false;
	}

	private static void InitializeMarkItem(CSharpScript.Game.Module.Map.Marks.MarkItem.MarkItem markItem)
	{
		markItem.Initialize();
	}

	private static void InitializeConfigMarkItem(ConfigMarkItem markItem)
	{
		//IL_000a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		markItem.Config = new MapMarkConfig(markItem.MarkConfig.Value);
		MapMark value = markItem.MarkConfig.Value;
		markItem.EntityId = value.EntityConfigId;
		markItem.Initialize();
	}

	private static void InitializeServerMarkItem(ServerMarkItem markItem)
	{
		markItem.EntityId = markItem.EntityConfigId;
		markItem.Initialize();
	}

	private static void InitializeDynamicMarkItem(DynamicConfigMarkItem markItem, EMapGravityDirection gravity, TTrackTarget trackTarget)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		markItem.Config = new DynamicMapMarkConfig(markItem.MarkConfig.Value);
		markItem.OverrideGravity = gravity;
		markItem.Initialize();
		if (trackTarget is TTrackTarget_Int tTrackTarget_Int)
		{
			markItem.EntityId = tTrackTarget_Int.Value;
		}
	}
}
