using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum MailAddReason
{
	[OriginalName("Gm")]
	Gm = 0,
	[OriginalName("BagFull")]
	BagFull = 1,
	[OriginalName("Public")]
	Public = 2,
	[OriginalName("OfflineEventAdd")]
	OfflineEventAdd = 3,
	[OriginalName("QuestNpcAction")]
	QuestNpcAction = 4,
	[OriginalName("DailyQuestReward")]
	DailyQuestReward = 5,
	[OriginalName("ReportPlayer")]
	ReportPlayer = 6,
	[OriginalName("MonthCardRemind")]
	MonthCardRemind = 7,
	[OriginalName("BattlePassSettle")]
	BattlePassSettle = 8,
	[OriginalName("PayRebate")]
	PayRebate = 9,
	[OriginalName("RemoveTemporaryTeleportBySceneDataLayerChange")]
	RemoveTemporaryTeleportBySceneDataLayerChange = 10,
	[OriginalName("CdKey")]
	CdKey = 11,
	[OriginalName("PayRefund")]
	PayRefund = 12,
	[OriginalName("Replenishment")]
	Replenishment = 13,
	[OriginalName("GatherActivitySettle")]
	GatherActivitySettle = 14,
	[OriginalName("HarvestActivitySettle")]
	HarvestActivitySettle = 15,
	[OriginalName("RoleTrialActivitySettle")]
	RoleTrialActivitySettle = 16,
	[OriginalName("KuroBbsFirstBind")]
	KuroBbsFirstBind = 17,
	[OriginalName("ParkourActivitySettle")]
	ParkourActivitySettle = 18,
	[OriginalName("DailyAdventureActivitySettle")]
	DailyAdventureActivitySettle = 19,
	[OriginalName("LongShanActivitySettle")]
	LongShanActivitySettle = 20,
	[OriginalName("SignActivitySettle")]
	SignActivitySettle = 21,
	[OriginalName("BossRushActivitySettle")]
	BossRushActivitySettle = 22,
	[OriginalName("PromotionActivity")]
	PromotionActivity = 23,
	[OriginalName("RogueActivitySettle")]
	RogueActivitySettle = 24,
	[OriginalName("TowerDefenceActivitySettle")]
	TowerDefenceActivitySettle = 25,
	[OriginalName("ExploreToolUnlock")]
	ExploreToolUnlock = 26,
	[OriginalName("CalabashFixLevelExp")]
	CalabashFixLevelExp = 27,
	[OriginalName("ActivityNotice")]
	ActivityNotice = 28,
	[OriginalName("TrackMoonPhaseSettle")]
	TrackMoonPhaseSettle = 29,
	[OriginalName("TrackMoonSettle")]
	TrackMoonSettle = 30,
	[OriginalName("CircumFluenceSettle")]
	CircumFluenceSettle = 31,
	[OriginalName("CorniceMeetingActivitySettle")]
	CorniceMeetingActivitySettle = 32,
	[OriginalName("RiskHarvestSettle")]
	RiskHarvestSettle = 33,
	[OriginalName("BlackCoastThemeSettle")]
	BlackCoastThemeSettle = 34,
	[OriginalName("PreheatSignSettle")]
	PreheatSignSettle = 35,
	[OriginalName("MowTower")]
	MowTower = 36,
	[OriginalName("RogueWhiteCatLimitRewardReissue")]
	RogueWhiteCatLimitRewardReissue = 37,
	[OriginalName("SpecialItemUnlock")]
	SpecialItemUnlock = 38,
	[OriginalName("SpringSignSettle")]
	SpringSignSettle = 39,
	[OriginalName("RoleSkinTrialActivitySettle")]
	RoleSkinTrialActivitySettle = 40,
	[OriginalName("FishingActivityLimitSettleReward")]
	FishingActivityLimitSettleReward = 41,
	[OriginalName("TeamParkOurSettleReward")]
	TeamParkOurSettleReward = 42,
	[OriginalName("RogueWeeklyCycleAward")]
	RogueWeeklyCycleAward = 43,
	[OriginalName("BabelTowerDailyTaskResetReward")]
	BabelTowerDailyTaskResetReward = 44,
	[OriginalName("BabelTowerCloseReward")]
	BabelTowerCloseReward = 45,
	[OriginalName("ExploreActivitySettle")]
	ExploreActivitySettle = 46,
	[OriginalName("AvignonMailSettle")]
	AvignonMailSettle = 47,
	[OriginalName("CircumFluenceCloseNotice")]
	CircumFluenceCloseNotice = 48,
	[OriginalName("RogueResTaskAwardRecoup")]
	RogueResTaskAwardRecoup = 49,
	[OriginalName("CiacconaActivitySettle")]
	CiacconaActivitySettle = 50,
	[OriginalName("DangoMonopolyGridReward")]
	DangoMonopolyGridReward = 51,
	[OriginalName("DangoMonopolyBoardReward")]
	DangoMonopolyBoardReward = 52,
	[OriginalName("AbyssActivityRewardSettle")]
	AbyssActivityRewardSettle = 53,
	[OriginalName("RacingBetsActivitySettle")]
	RacingBetsActivitySettle = 54,
	[OriginalName("ConsumptiveActivitySettle")]
	ConsumptiveActivitySettle = 55,
	[OriginalName("ConsumptiveShopSettle")]
	ConsumptiveShopSettle = 56,
	[OriginalName("SlashAndTowerSettle")]
	SlashAndTowerSettle = 57,
	[OriginalName("TowerMailSettle")]
	TowerMailSettle = 58,
	[OriginalName("BirthDaySettle")]
	BirthDaySettle = 59,
	[OriginalName("RacingBetsActivityEnd")]
	RacingBetsActivityEnd = 60,
	[OriginalName("NewbieCarnivalReissueAward")]
	NewbieCarnivalReissueAward = 61,
	[OriginalName("PhantomBattleLimitSettleReward")]
	PhantomBattleLimitSettleReward = 62,
	[OriginalName("FloroMailSettle")]
	FloroMailSettle = 63,
	[OriginalName("FixQuestTreasureBox")]
	FixQuestTreasureBox = 64,
	[OriginalName("TrapDefenseActivitySettle")]
	TrapDefenseActivitySettle = 65,
	[OriginalName("FunPlayActivityClose")]
	FunPlayActivityClose = 66,
	[OriginalName("JinZhouFlySend")]
	JinZhouFlySend = 67,
	[OriginalName("PhotoFightActivityClose")]
	PhotoFightActivityClose = 68,
	[OriginalName("SurvivorsTaskReward")]
	SurvivorsTaskReward = 69,
	[OriginalName("SurvivorsScoreReward")]
	SurvivorsScoreReward = 70,
	[OriginalName("HonamiStoryLimitSettleReward")]
	HonamiStoryLimitSettleReward = 71,
	[OriginalName("RegressActivityDelayOpen")]
	RegressActivityDelayOpen = 72,
	[OriginalName("ArtemisActivityReward")]
	ArtemisActivityReward = 73,
	[OriginalName("MotorcycleIpLink")]
	MotorcycleIpLink = 74,
	[OriginalName("InfrThemeActivityClose")]
	InfrThemeActivityClose = 75,
	[OriginalName("NewTowerScoreReward")]
	NewTowerScoreReward = 76,
	[OriginalName("MotorLimitSettleReward")]
	MotorLimitSettleReward = 77,
	[OriginalName("NewPlayerSupportActTaskRewardReissue")]
	NewPlayerSupportActTaskRewardReissue = 78,
	[OriginalName("MotorParkourActivityReward")]
	MotorParkourActivityReward = 79,
	[OriginalName("TotalTopUpSettleReward")]
	TotalTopUpSettleReward = 80,
	[OriginalName("MotorFightActivityClose")]
	MotorFightActivityClose = 81,
	[OriginalName("WeekCardRewardSettle")]
	WeekCardRewardSettle = 82,
	[OriginalName("FarmGoldActivityRewardReissue")]
	FarmGoldActivityRewardReissue = 83,
	[OriginalName("SpringFestival31MailSettle")]
	SpringFestival31MailSettle = 84,
	[OriginalName("MotorDevelopActivitySettle")]
	MotorDevelopActivitySettle = 85,
	[OriginalName("PhantomVicePolishNotice")]
	PhantomVicePolishNotice = 86,
	[OriginalName("FlagChallengeTaskRewardSettle")]
	FlagChallengeTaskRewardSettle = 87,
	[OriginalName("TotalTopUpReplenishment")]
	TotalTopUpReplenishment = 88,
	[OriginalName("FeiXuePreheatRewardSettle")]
	FeiXuePreheatRewardSettle = 89,
	[OriginalName("RhythmLimitTaskReissue")]
	RhythmLimitTaskReissue = 90,
	[OriginalName("DropCatchActivityReward")]
	DropCatchActivityReward = 91,
	[OriginalName("NewTowerSeasonAward")]
	NewTowerSeasonAward = 92,
	[OriginalName("NewTowerSeasonScoreAward")]
	NewTowerSeasonScoreAward = 93,
	[OriginalName("BossPilingTaskRewardSettle")]
	BossPilingTaskRewardSettle = 94,
	[OriginalName("ThemeCelebration")]
	ThemeCelebration = 95,
	[OriginalName("ThemeCelebrationWuWu")]
	ThemeCelebrationWuWu = 96,
	[OriginalName("TotalTopUpCloseReplenishment")]
	TotalTopUpCloseReplenishment = 97,
	[OriginalName("MotorDecalActivity")]
	MotorDecalActivity = 98,
	[OriginalName("PinballMailSettle")]
	PinballMailSettle = 99,
	[OriginalName("LinkageCheckInSettle")]
	LinkageCheckInSettle = 100,
	[OriginalName("RoleGiftSettle")]
	RoleGiftSettle = 101,
	[OriginalName("KurotatoLimitRewardReissue")]
	KurotatoLimitRewardReissue = 102,
	[OriginalName("KurotatoScoreRewardReissue")]
	KurotatoScoreRewardReissue = 103,
	[OriginalName("KurotatoResRewardReissue")]
	KurotatoResRewardReissue = 104,
	[OriginalName("GachaAccumulateRewardSettle")]
	GachaAccumulateRewardSettle = 105,
	[OriginalName("OnlineMotorSettle")]
	OnlineMotorSettle = 106,
	[OriginalName("EdgeRunnerActivityMailSettle")]
	EdgeRunnerActivityMailSettle = 107,
	[OriginalName("WeeklyFrameScoreRewardReissue")]
	WeeklyFrameScoreRewardReissue = 108,
	[OriginalName("XboxGift")]
	XboxGift = 109,
	[OriginalName("DangoBrawlActivityMailSettle")]
	DangoBrawlActivityMailSettle = 110,
	[OriginalName("RoverRogueTaskRewardSettle")]
	RoverRogueTaskRewardSettle = 111,
	[OriginalName("QingXiaoActivityMailSettle")]
	QingXiaoActivityMailSettle = 112,
	[OriginalName("TimePointRewardActivityMailSettle")]
	TimePointRewardActivityMailSettle = 113,
	[OriginalName("SolarSchoolLimitTaskReissue")]
	SolarSchoolLimitTaskReissue = 114,
	[OriginalName("DiceGameBpRewardSettle")]
	DiceGameBpRewardSettle = 115,
	[OriginalName("RoleTowerLimitRewardReissue")]
	RoleTowerLimitRewardReissue = 116,
	[OriginalName("RoleTowerScoreRewardReissue")]
	RoleTowerScoreRewardReissue = 117,
	[OriginalName("MechaSyncTaskRewardSettle")]
	MechaSyncTaskRewardSettle = 118,
	[OriginalName("GeographActivitySettle")]
	GeographActivitySettle = 119,
	[OriginalName("MainlineRewardActivitySettle")]
	MainlineRewardActivitySettle = 123
}
