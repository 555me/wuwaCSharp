using System;
using System.Collections.Generic;
using Aki.Game.Module.Activity.ActivityContent.RedNameMonster.Views;
using Aki.Game.Module.WorldMap.SubViews.AberrantWeather;
using CSharpScript.Game.Module.Activity.ActivityContent.Geograph;
using CSharpScript.Game.Module.PermanentRogue;
using CSharpScript.Game.Module.WorldMap.SubViews.ActivityListPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.ActivityPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.BoxPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.CaveHole;
using CSharpScript.Game.Module.WorldMap.SubViews.CommonGamePlay;
using CSharpScript.Game.Module.WorldMap.SubViews.CorniceMeeting;
using CSharpScript.Game.Module.WorldMap.SubViews.CustomMarkPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.Darts;
using CSharpScript.Game.Module.WorldMap.SubViews.DectetorPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.DollGrabMachine;
using CSharpScript.Game.Module.WorldMap.SubViews.Enrichment;
using CSharpScript.Game.Module.WorldMap.SubViews.Fishing;
using CSharpScript.Game.Module.WorldMap.SubViews.GeneralPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.GreatSword;
using CSharpScript.Game.Module.WorldMap.SubViews.HonamiPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.InfrastructurePanel;
using CSharpScript.Game.Module.WorldMap.SubViews.InstanceDungeonEntrancePanel;
using CSharpScript.Game.Module.WorldMap.SubViews.LordGymPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.MapMarkToggle;
using CSharpScript.Game.Module.WorldMap.SubViews.MapTravel;
using CSharpScript.Game.Module.WorldMap.SubViews.MarkMenu;
using CSharpScript.Game.Module.WorldMap.SubViews.PhantomArenaPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.PunishReport;
using CSharpScript.Game.Module.WorldMap.SubViews.QuestPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.SceneGameplayPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.Sheriff;
using CSharpScript.Game.Module.WorldMap.SubViews.TeleportPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.TemporaryTeleportPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.TraceExploreEntityPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.TrackMenu;
using CSharpScript.Game.Module.WorldMap.SubViews.VillageInfrPanel;
using CSharpScript.Game.Module.WorldMap.SubViews.WantedCriminal;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapNote;
using CSharpScript.Game.Module.WorldMap.SubViews.WorldMapQuickNavigate;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Module.WorldMap.ViewComponent;

public static class WorldMapSecondaryPanelCtorMap
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<ESecondaryPanel, Func<UiPanelBase>> Map = new Dictionary<ESecondaryPanel, Func<UiPanelBase>>
	{
		[ESecondaryPanel.CustomMarkPanel] = () => new CustomMarkPanel(),
		[ESecondaryPanel.QuestPanel] = () => new QuestPanel(),
		[ESecondaryPanel.GeneralPanel] = () => new GeneralPanel(),
		[ESecondaryPanel.MarkMenuPanel] = () => new MarkMenu(),
		[ESecondaryPanel.ParkourPanel] = () => new ParkourEntrancePanel(),
		[ESecondaryPanel.LordGymPanel] = () => new LordGymPanel(),
		[ESecondaryPanel.SceneGameplayPanel] = () => new SceneGameplayPanel(),
		[ESecondaryPanel.TemporaryTeleportPanel] = () => new TemporaryTeleportPanel(),
		[ESecondaryPanel.DetectorPanel] = () => new DetectorPanel(),
		[ESecondaryPanel.BoxPanel] = () => new BoxPanel(),
		[ESecondaryPanel.EnrichmentAreaPanel] = () => new EnrichmentAreaPanel(),
		[ESecondaryPanel.PunishReportPanel] = () => new PunishReportPanel(),
		[ESecondaryPanel.TeleportPanel] = () => new TeleportPanel(),
		[ESecondaryPanel.InstanceDungeonEntrancePanel] = () => new InstanceDungeonEntrancePanel(),
		[ESecondaryPanel.TowerEntrancePanel] = () => new TowerEntrancePanel(),
		[ESecondaryPanel.ShipTowerEntrancePanel] = () => new ShipTowerEntrancePanel(),
		[ESecondaryPanel.RoguelikePanel] = () => new RoguelikeEntrancePanel(),
		[ESecondaryPanel.WeeklyRoguePanel] = () => new WeeklyRogueEntrancePanel(),
		[ESecondaryPanel.RogueResPanel] = () => new RogueResMapEntrancePanel(),
		[ESecondaryPanel.CorniceMeetingPanel] = () => new CorniceMeetingEntrancePanel(),
		[ESecondaryPanel.QuickNavigatePanel] = () => new WorldMapQuickNavigatePanel(),
		[ESecondaryPanel.CaveHole] = () => new CaveHoleSecondaryPanel(),
		[ESecondaryPanel.CommonGamePlayPanel] = () => new CommonGamePlayPanel(),
		[ESecondaryPanel.TrackMenuPanel] = () => new TrackMenuPanel(),
		[ESecondaryPanel.WorldMapNotePanel] = () => new WorldMapNotePanel(),
		[ESecondaryPanel.MapMarkTogglePanel] = () => new MapMarkTogglePanel(),
		[ESecondaryPanel.MapTravelQuestPanel] = () => new MapTravelQuestPanel(),
		[ESecondaryPanel.FishingShip] = () => new WorldMapFishingShipSecondaryPanel(),
		[ESecondaryPanel.FishingPoint] = () => new WorldMapFishingPointSecondaryPanel(),
		[ESecondaryPanel.FishingCage] = () => new WorldMapFishingCageSecondaryPanel(),
		[ESecondaryPanel.FishingDock] = () => new WorldMapFishingDockSecondaryPanel(),
		[ESecondaryPanel.TraceExploreEntityPanel] = () => new TraceExploreEntityPanel(),
		[ESecondaryPanel.GreatSwordChallengePanel] = () => new GreatSwordMarkPanel(),
		[ESecondaryPanel.ActivityListPanel] = () => new ActivityListPanel(),
		[ESecondaryPanel.HonamiScanItemPanel] = () => new HonamiScanItemPanel(),
		[ESecondaryPanel.HonamiScanMachinePanel] = () => new HonamiScanMachinePanel(),
		[ESecondaryPanel.InfrRoadPanel] = () => new InfrastructureRoadPanel(),
		[ESecondaryPanel.InfrObservatoryPanel] = () => new InfrastructureObservatoryPanel(),
		[ESecondaryPanel.PhantomArenaNpcPanel] = () => new PhantomArenaNpcPanel(),
		[ESecondaryPanel.WheelTowerEntrancePanel] = () => new WheelTowerEntrancePanel(),
		[ESecondaryPanel.VillageInfrPanel] = () => new VillageInfrPanel(),
		[ESecondaryPanel.VillageInfrTreePanel] = () => new VillageInfrTreePanel(),
		[ESecondaryPanel.SheriffCriminalPanel] = () => new SheriffCriminalPanel(),
		[ESecondaryPanel.SheriffQuestPanel] = () => new SheriffQuestPanel(),
		[ESecondaryPanel.DollGrabMachinePanel] = () => new DollGrabMachinePanel(),
		[ESecondaryPanel.RedNameMonsterPanel] = () => new RedNameMonsterMarkPanel(),
		[ESecondaryPanel.AberrantWeatherPanel] = () => new AberrantWeatherSwitchPanel(),
		[ESecondaryPanel.DartsPanel] = () => new DartsPanel(),
		[ESecondaryPanel.GeographAnswerPanel] = () => new GeographAnswerPanel(),
		[ESecondaryPanel.WantedCriminalPanel] = () => new WantedCriminalPanel()
	};
}
