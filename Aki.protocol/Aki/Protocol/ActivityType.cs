using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum ActivityType
{
	[OriginalName("Parkour")]
	Parkour = 0,
	[OriginalName("GatherActivity")]
	GatherActivity = 1,
	[OriginalName("Sign")]
	Sign = 2,
	[OriginalName("TowerGuide")]
	TowerGuide = 3,
	[OriginalName("NewBieCourse")]
	NewBieCourse = 4,
	[OriginalName("WorldNewJourney")]
	WorldNewJourney = 5,
	[OriginalName("RougeActivity")]
	RougeActivity = 6,
	[OriginalName("DoubleInstanceRewardActivity")]
	DoubleInstanceRewardActivity = 7,
	[OriginalName("RoleTrialActivity")]
	RoleTrialActivity = 8,
	[OriginalName("Harvest")]
	Harvest = 9,
	[OriginalName("NewRoleGuideActivity")]
	NewRoleGuideActivity = 10,
	[OriginalName("PhantomCollect")]
	PhantomCollect = 11,
	[OriginalName("DailyAdventureActivity")]
	DailyAdventureActivity = 12,
	[OriginalName("LongShanMainActivity")]
	LongShanMainActivity = 13,
	[OriginalName("BossRushActivity")]
	BossRushActivity = 14,
	[OriginalName("TurnTableActivity")]
	TurnTableActivity = 15,
	[OriginalName("PhotoMemoryActivity")]
	PhotoMemoryActivity = 16,
	[OriginalName("TrackMoonActivity")]
	TrackMoonActivity = 17,
	[OriginalName("CircumFluence")]
	CircumFluence = 18,
	[OriginalName("TowerDefenceActivity")]
	TowerDefenceActivity = 19,
	[OriginalName("TimePointRewardActivity")]
	TimePointRewardActivity = 20,
	[OriginalName("TowerGuideNew")]
	TowerGuideNew = 21,
	[OriginalName("TrackMoonPhase")]
	TrackMoonPhase = 22,
	[OriginalName("RiskHarvest")]
	RiskHarvest = 23,
	[OriginalName("CorniceMeeting")]
	CorniceMeeting = 24,
	[OriginalName("BlackCoastTheme")]
	BlackCoastTheme = 25,
	[OriginalName("RogueWhiteCat")]
	RogueWhiteCat = 26,
	[OriginalName("ScratchCard")]
	ScratchCard = 27,
	[OriginalName("PreheatSign")]
	PreheatSign = 28,
	[OriginalName("MowTower")]
	MowTower = 29,
	[OriginalName("ThroughTrain")]
	ThroughTrain = 30,
	[OriginalName("SprintSign")]
	SprintSign = 31,
	[OriginalName("MapTravelActivity")]
	MapTravelActivity = 32,
	[OriginalName("FarmGold")]
	FarmGold = 33,
	[OriginalName("NewLordGym")]
	NewLordGym = 34,
	[OriginalName("RoleSkinTrialActivity")]
	RoleSkinTrialActivity = 35,
	[OriginalName("RogueWeekly")]
	RogueWeekly = 36,
	[OriginalName("FishingActivity")]
	FishingActivity = 37,
	[OriginalName("TeamParkOurActivity")]
	TeamParkOurActivity = 38,
	[OriginalName("SlashAndTowerLevelPlay")]
	SlashAndTowerLevelPlay = 39,
	[OriginalName("BabelTower")]
	BabelTower = 40,
	[OriginalName("Avignon")]
	Avignon = 41,
	[OriginalName("BetHorses")]
	BetHorses = 42,
	[OriginalName("Explore")]
	Explore = 43,
	[OriginalName("Abyss")]
	Abyss = 44,
	[OriginalName("RogueRes")]
	RogueRes = 45,
	[OriginalName("H5CircumFluence")]
	H5CircumFluence = 46,
	[OriginalName("DangoMonopoly")]
	DangoMonopoly = 47,
	[OriginalName("CiacconaActivity")]
	CiacconaActivity = 48,
	[OriginalName("ActivityLinkage")]
	ActivityLinkage = 49,
	[OriginalName("RegressActivity")]
	RegressActivity = 50,
	[OriginalName("ConsumptiveActivity")]
	ConsumptiveActivity = 51,
	[OriginalName("PhantomBattle")]
	PhantomBattle = 52,
	[OriginalName("NewbieCarnival")]
	NewbieCarnival = 53,
	[OriginalName("MoraleActivity")]
	MoraleActivity = 54,
	[OriginalName("FloroRanchActivity")]
	FloroRanchActivity = 55,
	[OriginalName("LifePointChallenge")]
	LifePointChallenge = 56,
	[OriginalName("TrapDefense")]
	TrapDefense = 57,
	[OriginalName("JinzhouFlyActivity")]
	JinzhouFlyActivity = 58,
	[OriginalName("FunPlay")]
	FunPlay = 59,
	[OriginalName("MoonPhase")]
	MoonPhase = 60,
	[OriginalName("LineCross")]
	LineCross = 61,
	[OriginalName("HonamiStory")]
	HonamiStory = 62,
	[OriginalName("Survivors")]
	Survivors = 63,
	[OriginalName("PhotoFight")]
	PhotoFight = 64,
	[OriginalName("WuWuKuji")]
	WuWuKuji = 65,
	[OriginalName("FirstPersonParkour")]
	FirstPersonParkour = 66,
	[OriginalName("PreHeatTaskActivity")]
	PreHeatTaskActivity = 67,
	[OriginalName("InfrTheme")]
	InfrTheme = 68,
	[OriginalName("AdvanceNoticeActivity")]
	AdvanceNoticeActivity = 69,
	[OriginalName("PhantomBattleRecord")]
	PhantomBattleRecord = 70,
	[OriginalName("CoopActivity")]
	CoopActivity = 71,
	[OriginalName("PhantomBattleRecordGuide")]
	PhantomBattleRecordGuide = 72,
	[OriginalName("ArtemisActivity")]
	ArtemisActivity = 73,
	[OriginalName("MotorcycleIpLink")]
	MotorcycleIpLink = 74,
	[OriginalName("SkinRewardActivity")]
	SkinRewardActivity = 75,
	[OriginalName("RoadBookActivity")]
	RoadBookActivity = 76,
	[OriginalName("NewTowerClimbing")]
	NewTowerClimbing = 77,
	[OriginalName("MotorFight")]
	MotorFight = 78,
	[OriginalName("Encircle")]
	Encircle = 79,
	[OriginalName("NewPlayerSupportActivity")]
	NewPlayerSupportActivity = 80,
	[OriginalName("SpringFestivalActivity")]
	SpringFestivalActivity = 81,
	[OriginalName("MotorParkourActivity")]
	MotorParkourActivity = 82,
	[OriginalName("TotalTopUp")]
	TotalTopUp = 83,
	[OriginalName("H5View")]
	H5View = 84,
	[OriginalName("MotorDevelop")]
	MotorDevelop = 85,
	[OriginalName("FlagChallenge")]
	FlagChallenge = 86,
	[OriginalName("Rhythm")]
	Rhythm = 87,
	[OriginalName("FeiXue")]
	FeiXue = 89,
	[OriginalName("DropCatchActivity")]
	DropCatchActivity = 90,
	[OriginalName("TetrisActivity")]
	TetrisActivity = 91,
	[OriginalName("InfrThemeV2")]
	InfrThemeV2 = 92,
	[OriginalName("Kurotato")]
	Kurotato = 93,
	[OriginalName("PinballActivity")]
	PinballActivity = 94,
	[OriginalName("WuWuWeekSign")]
	WuWuWeekSign = 96,
	[OriginalName("AnniversaryTheme")]
	AnniversaryTheme = 97,
	[OriginalName("BossPiling")]
	BossPiling = 98,
	[OriginalName("GolemCrackActivity")]
	GolemCrackActivity = 99,
	[OriginalName("EdgeRunnerActivity")]
	EdgeRunnerActivity = 100,
	[OriginalName("MotorDecalActivity")]
	MotorDecalActivity = 101,
	[OriginalName("MotorParkour")]
	MotorParkour = 102,
	[OriginalName("LinkageCheckIn")]
	LinkageCheckIn = 103,
	[OriginalName("RoleGiftActivity")]
	RoleGiftActivity = 104,
	[OriginalName("RealmBetween")]
	RealmBetween = 105,
	[OriginalName("SheriffActivity")]
	SheriffActivity = 106,
	[OriginalName("ThroughTrainSummary")]
	ThroughTrainSummary = 107,
	[OriginalName("NewPlayerSupportActivityV2")]
	NewPlayerSupportActivityV2 = 108,
	[OriginalName("NewbieAdventureV2")]
	NewbieAdventureV2 = 109,
	[OriginalName("NewbieCourseV2")]
	NewbieCourseV2 = 110,
	[OriginalName("NewbieMain")]
	NewbieMain = 111,
	[OriginalName("RoverRogue")]
	RoverRogue = 112,
	[OriginalName("DangoBrawl")]
	DangoBrawl = 113,
	[OriginalName("QingXiaoPlayThePiano")]
	QingXiaoPlayThePiano = 114,
	[OriginalName("PurePreviewActivity")]
	PurePreviewActivity = 115,
	[OriginalName("MatchThreeActivity")]
	MatchThreeActivity = 116,
	[OriginalName("SolarSchool")]
	SolarSchool = 117,
	[OriginalName("GiantSystemActivity")]
	GiantSystemActivity = 118,
	[OriginalName("DarkTide")]
	DarkTide = 119,
	[OriginalName("RoleTower")]
	RoleTower = 120,
	[OriginalName("DiceGame")]
	DiceGame = 121,
	[OriginalName("Archipelago")]
	Archipelago = 122,
	[OriginalName("RedNameMonster")]
	RedNameMonster = 123,
	[OriginalName("MechaSync")]
	MechaSync = 125,
	[OriginalName("Geograph")]
	Geograph = 126,
	[OriginalName("MainlineRewardActivity")]
	MainlineRewardActivity = 130,
	[OriginalName("PureUIActivity")]
	PureUiactivity = 200
}
