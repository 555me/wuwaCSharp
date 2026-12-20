using System.Collections.Generic;
using CSharpScript.Game.Module.Map.MapDefine;
using CSharpScript.Game.Module.WorldMap;

public static class WorldMapSecondaryUiDefine
{
	[StaticVariableRuleIgnore]
	public static readonly Dictionary<EMarkType, ESecondaryPanel> MarkPanelTypeMap = new Dictionary<EMarkType, ESecondaryPanel>
	{
		[EMarkType.Custom] = ESecondaryPanel.CustomMarkPanel,
		[EMarkType.Quest] = ESecondaryPanel.QuestPanel,
		[EMarkType.Parkour] = ESecondaryPanel.ParkourPanel,
		[EMarkType.TemporaryTeleport] = ESecondaryPanel.TemporaryTeleportPanel,
		[EMarkType.TreasureBoxDetector] = ESecondaryPanel.DetectorPanel,
		[EMarkType.SoundBox] = ESecondaryPanel.BoxPanel,
		[EMarkType.TreasureBox] = ESecondaryPanel.BoxPanel,
		[EMarkType.EnrichmentArea] = ESecondaryPanel.EnrichmentAreaPanel,
		[EMarkType.PunishReport] = ESecondaryPanel.PunishReportPanel,
		[EMarkType.CorniceMeeting] = ESecondaryPanel.CorniceMeetingPanel,
		[EMarkType.CaveHole] = ESecondaryPanel.CaveHole,
		[EMarkType.LevelPlayReport] = ESecondaryPanel.PunishReportPanel,
		[EMarkType.GreatSwordChallenge] = ESecondaryPanel.GreatSwordChallengePanel,
		[EMarkType.CommonGamePlay] = ESecondaryPanel.CommonGamePlayPanel,
		[EMarkType.MapTravelQuest] = ESecondaryPanel.MapTravelQuestPanel,
		[EMarkType.FishingPoint] = ESecondaryPanel.FishingPoint,
		[EMarkType.FishingDock] = ESecondaryPanel.FishingDock,
		[EMarkType.FishingCage] = ESecondaryPanel.FishingCage,
		[EMarkType.FishingShip] = ESecondaryPanel.FishingShip,
		[EMarkType.SightSpot] = ESecondaryPanel.TraceExploreEntityPanel,
		[EMarkType.FlyingHunter] = ESecondaryPanel.TraceExploreEntityPanel,
		[EMarkType.Frostbite] = ESecondaryPanel.TraceExploreEntityPanel,
		[EMarkType.HonamiScanItem] = ESecondaryPanel.HonamiScanItemPanel,
		[EMarkType.HonamiScan] = ESecondaryPanel.HonamiScanMachinePanel,
		[EMarkType.InfrRoad] = ESecondaryPanel.InfrRoadPanel,
		[EMarkType.InfrObservatory] = ESecondaryPanel.InfrObservatoryPanel,
		[EMarkType.PhantomArenaNpc] = ESecondaryPanel.PhantomArenaNpcPanel,
		[EMarkType.VillageInfr] = ESecondaryPanel.VillageInfrPanel,
		[EMarkType.VillageInfrTree] = ESecondaryPanel.VillageInfrTreePanel,
		[EMarkType.SheriffQuest] = ESecondaryPanel.SheriffQuestPanel,
		[EMarkType.DollGrabMachine] = ESecondaryPanel.DollGrabMachinePanel,
		[EMarkType.RedNameMonster] = ESecondaryPanel.RedNameMonsterPanel,
		[EMarkType.DartPoint] = ESecondaryPanel.DartsPanel,
		[EMarkType.GeographAnswer] = ESecondaryPanel.GeographAnswerPanel,
		[EMarkType.WantedCriminal] = ESecondaryPanel.WantedCriminalPanel
	};
}
