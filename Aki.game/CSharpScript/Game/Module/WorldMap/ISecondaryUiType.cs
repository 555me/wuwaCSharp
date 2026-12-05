using System;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.Map.Marks.MarkItem;
using CSharpScript.Game.Module.WorldMap.SubViews.CustomMarkPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.TrackMenu;

namespace CSharpScript.Game.Module.WorldMap;

public interface ISecondaryUiType
{
	Action<CustomMarkItem, ECustomMarkPanelMode> CustomMarkPanel { get; set; }

	Action<TeleportMarkItem> TeleportPanel { get; set; }

	Action<ConfigMarkItem> GeneralPanel { get; set; }

	Action<MarkItem[]> MarkMenuPanel { get; set; }

	Action<TaskMarkItem> QuestPanel { get; set; }

	Action<TeleportMarkItem> InstanceDungeonEntrancePanel { get; set; }

	Action<SceneGameplayMarkItem> SceneGameplayPanel { get; set; }

	Action<TeleportMarkItem> TowerEntrancePanel { get; set; }

	Action<TeleportMarkItem> ShipTowerEntrancePanel { get; set; }

	Action<ParkourMarkItem> ParkourPanel { get; set; }

	Action<TemporaryTeleportMarkItem> TemporaryTeleportPanel { get; set; }

	Action<TreasureBoxDetectorMarkItem> DetectorPanel { get; set; }

	Action<IBoxMark> BoxPanel { get; set; }

	Action<SceneGameplayMarkItem> LordGymPanel { get; set; }

	Action<TeleportMarkItem> RoguelikePanel { get; set; }

	Action<ConfigMarkItem> WeeklyRoguePanel { get; set; }

	Action<ConfigMarkItem> RogueResPanel { get; set; }

	Action<EnrichmentAreaItem> EnrichmentAreaPanel { get; set; }

	Action<PunishReportMarkItem> PunishReportPanel { get; set; }

	Action<CorniceMeetingMarkItem> CorniceMeetingPanel { get; set; }

	Action<MarkItem[]> QuickNavigatePanel { get; set; }

	Action<CaveHoleMarkItem> CaveHole { get; set; }

	Action<ConfigMarkItem> CommonGamePlayPanel { get; set; }

	Action<ITrackMenuItemData[]> TrackMenuPanel { get; set; }

	Action<IMapNoteParams[]> WorldMapNotePanel { get; set; }

	Action MapMarkTogglePanel { get; set; }

	Action<TeleportMarkItem> MapTravelQuestPanel { get; set; }

	Action<FishingShipMarkItem> FishingShip { get; set; }

	Action<FishingPointMarkItem> FishingPoint { get; set; }

	Action<ConfigMarkItem> FishingCage { get; set; }

	Action<ConfigMarkItem> FishingDock { get; set; }

	Action<TraceExploreEntityMarkItem> TraceExploreEntityPanel { get; set; }

	Action<GreatSwordChallengeMarkItem> GreatSwordChallengePanel { get; set; }

	Action<HonamiScanItemMarkItem> HonamiScanItemPanel { get; set; }

	Action<HonamiScanMarkItem> HonamiScanMachinePanel { get; set; }

	Action ActivityListPanel { get; set; }

	Action<InfrObservatoryMarkItem> InfrObservatoryPanel { get; set; }

	Action<InfrRoadMarkItem> InfrRoadPanel { get; set; }

	Action<PhantomArenaNpcMarkItem> PhantomArenaNpcPanel { get; set; }

	Action<TeleportMarkItem> WheelTowerEntrancePanel { get; set; }

	Action<VillageInfrMarkItem> VillageInfrPanel { get; set; }

	Action<VillageInfrTreeMarkItem> VillageInfrTreePanel { get; set; }

	Action<int> SheriffCriminalPanel { get; set; }

	Action<SheriffQuestMarkItem> SheriffQuestPanel { get; set; }

	Action<DollGrabMachineMarkItem> DollGrabMachinePanel { get; set; }
}
