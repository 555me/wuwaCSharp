using Google.Protobuf.Reflection;

namespace Aki.Protocol;

public enum EClientStorageSystemIdType
{
	[OriginalName("Default")]
	Default = 0,
	[OriginalName("Activity")]
	Activity = 1,
	[OriginalName("VisionSkin")]
	VisionSkin = 2,
	[OriginalName("LoopTowerIsClickSeason")]
	LoopTowerIsClickSeason = 3,
	[OriginalName("LoopTowerIsClickShop")]
	LoopTowerIsClickShop = 4,
	[OriginalName("TowerOverLockArea")]
	TowerOverLockArea = 5,
	[OriginalName("WeaponSkinRedDot")]
	WeaponSkinRedDot = 6,
	[OriginalName("FlySkinRedDot")]
	FlySkinRedDot = 7,
	[OriginalName("CalabashSkinRedDot")]
	CalabashSkinRedDot = 8,
	[OriginalName("MailBindNextShowRedDotTime")]
	MailBindNextShowRedDotTime = 9,
	[OriginalName("RedDotAdventureNewSoundAreaTabLastUpdateTime")]
	RedDotAdventureNewSoundAreaTabLastUpdateTime = 10,
	[OriginalName("SuitWeaponFirstWearRecord")]
	SuitWeaponFirstWearRecord = 11,
	[OriginalName("RoleSkinRedDot")]
	RoleSkinRedDot = 12,
	[OriginalName("FirstOpenVisionGroup")]
	FirstOpenVisionGroup = 13,
	[OriginalName("ShipTowerSeason")]
	ShipTowerSeason = 14,
	[OriginalName("AdventrueShipTowerSeason")]
	AdventrueShipTowerSeason = 15,
	[OriginalName("AdventrueWeeklyRogue")]
	AdventrueWeeklyRogue = 16,
	[OriginalName("AdventrueTower")]
	AdventrueTower = 17,
	[OriginalName("IntroductionVersion")]
	IntroductionVersion = 18,
	[OriginalName("DetectionRedDotRecord")]
	DetectionRedDotRecord = 19,
	[OriginalName("ExploreActivityFirstUnlock")]
	ExploreActivityFirstUnlock = 20,
	[OriginalName("FilterRedPoint")]
	FilterRedPoint = 21,
	[OriginalName("VisionRecoveryBatchTip")]
	VisionRecoveryBatchTip = 22,
	[OriginalName("VisionRecoveryBatchAimTip")]
	VisionRecoveryBatchAimTip = 23,
	[OriginalName("MotorDiyNewUnlockId")]
	MotorDiyNewUnlockId = 24,
	[OriginalName("MotorDevelopNewUnlockTree")]
	MotorDevelopNewUnlockTree = 25,
	[OriginalName("PhantomBattleConfigApplyPlanWhenSaved")]
	PhantomBattleConfigApplyPlanWhenSaved = 26,
	[OriginalName("FeiXuePreheatSubViewRedDot")]
	FeiXuePreheatSubViewRedDot = 27,
	[OriginalName("DropCatchRoleClickDetail")]
	DropCatchRoleClickDetail = 28,
	[OriginalName("FlagChallengeNewlyUnlockedLevelIds")]
	FlagChallengeNewlyUnlockedLevelIds = 29,
	[OriginalName("FlagChallengeNewlyUnlockedBuff")]
	FlagChallengeNewlyUnlockedBuff = 30,
	[OriginalName("PeriodicActivityRedLogReport")]
	PeriodicActivityRedLogReport = 31,
	[OriginalName("CoopRolePhotoRedDot")]
	CoopRolePhotoRedDot = 32,
	[OriginalName("CoopRoleNewLevelRedDot")]
	CoopRoleNewLevelRedDot = 33,
	[OriginalName("FlagChallengeNewlyUnlockedBuffIds")]
	FlagChallengeNewlyUnlockedBuffIds = 34,
	[OriginalName("RoguelikeNewPhantomUnlock")]
	RoguelikeNewPhantomUnlock = 35,
	[OriginalName("RoguelikeNewCharacterUnlock")]
	RoguelikeNewCharacterUnlock = 36,
	[OriginalName("RoguelikeNewEntriesGroupUnlock")]
	RoguelikeNewEntriesGroupUnlock = 37,
	[OriginalName("AnniversaryActivityFirstClick")]
	AnniversaryActivityFirstClick = 38,
	[OriginalName("VisionRefineTip")]
	VisionRefineTip = 39,
	[OriginalName("Ornament")]
	Ornament = 40,
	[OriginalName("GetOrnament")]
	GetOrnament = 41,
	[OriginalName("ItemBackpackFirstCheck")]
	ItemBackpackFirstCheck = 42,
	[OriginalName("QuestBranchSystem")]
	QuestBranchSystem = 43,
	[OriginalName("GachaAccumulateFirstOpen")]
	GachaAccumulateFirstOpen = 44,
	[OriginalName("Photography")]
	Photography = 45,
	[OriginalName("PhoneMsgChatShowRedDot")]
	PhoneMsgChatShowRedDot = 46,
	[OriginalName("GolemCrack")]
	GolemCrack = 47,
	[OriginalName("FirstSheriffInference")]
	FirstSheriffInference = 48,
	[OriginalName("ThroughTrainFirstCheck")]
	ThroughTrainFirstCheck = 49,
	[OriginalName("FightPhotoTab")]
	FightPhotoTab = 50,
	[OriginalName("VersionPayGiftRedDot")]
	VersionPayGiftRedDot = 51,
	[OriginalName("NormalPayGiftRedDot")]
	NormalPayGiftRedDot = 52,
	[OriginalName("FirstOpenDailyActivityTab")]
	FirstOpenDailyActivityTab = 53,
	[OriginalName("RoleLangCustomRecord")]
	RoleLangCustomRecord = 54,
	[OriginalName("ActivityRecommend")]
	ActivityRecommend = 55,
	[OriginalName("WheelTowerSeasonReview")]
	WheelTowerSeasonReview = 56,
	[OriginalName("MotorSceneHadCheck")]
	MotorSceneHadCheck = 57,
	[OriginalName("RoleLangCustomFuncClicked")]
	RoleLangCustomFuncClicked = 58,
	[OriginalName("ActivityRecommend2")]
	ActivityRecommend2 = 59,
	[OriginalName("ActivityRecallSplashFirstShowTime")]
	ActivityRecallSplashFirstShowTime = 60,
	[OriginalName("ActivityRecallWatchFirstShowTime")]
	ActivityRecallWatchFirstShowTime = 61,
	[OriginalName("ActivityRegressSignLastDailyFirstShowTimeStamp")]
	ActivityRegressSignLastDailyFirstShowTimeStamp = 62,
	[OriginalName("ActivityRegressShopRedDotCheckedInPeriod")]
	ActivityRegressShopRedDotCheckedInPeriod = 63,
	[OriginalName("ActivityRegressQuestionnaireRedDotCheckedInPeriod")]
	ActivityRegressQuestionnaireRedDotCheckedInPeriod = 64,
	[OriginalName("ActivityRegressSecondQuestionnaireRedDotCheckedInPeriod")]
	ActivityRegressSecondQuestionnaireRedDotCheckedInPeriod = 65,
	[OriginalName("ActivityRegressDoubleDropReminderLastShowTime")]
	ActivityRegressDoubleDropReminderLastShowTime = 66,
	[OriginalName("ActivityRegressDoubleDropFirstRedDotCheckedInPeriod")]
	ActivityRegressDoubleDropFirstRedDotCheckedInPeriod = 67,
	[OriginalName("ActivityRegressBpPayButtonRedDotCheckedInPeriod")]
	ActivityRegressBpPayButtonRedDotCheckedInPeriod = 68,
	[OriginalName("ActivityRegressTrialRoleRedDotCheckedInPeriod")]
	ActivityRegressTrialRoleRedDotCheckedInPeriod = 69,
	[OriginalName("ActivityRegressDoubleDropRedDotCheckedInPeriod")]
	ActivityRegressDoubleDropRedDotCheckedInPeriod = 70,
	[OriginalName("ActivityRegressRecommendRedDotCheckedInPeriod")]
	ActivityRegressRecommendRedDotCheckedInPeriod = 71,
	[OriginalName("ActivityRegressAdventureRedDotCheckedInPeriod")]
	ActivityRegressAdventureRedDotCheckedInPeriod = 72,
	[OriginalName("ShowPersonalTip")]
	ShowPersonalTip = 73,
	[OriginalName("FragmentMemoryOpened")]
	FragmentMemoryOpened = 74,
	[OriginalName("PlayerTitleUnlockRedDot")]
	PlayerTitleUnlockRedDot = 76,
	[OriginalName("RogueResDungeonNewest")]
	RogueResDungeonNewest = 77,
	[OriginalName("RogueResSkillTreeOpen")]
	RogueResSkillTreeOpen = 78,
	[OriginalName("RogueResEndingOpen")]
	RogueResEndingOpen = 79,
	[OriginalName("RogueResTaskOpen")]
	RogueResTaskOpen = 80,
	[OriginalName("RogueResTrialOpen")]
	RogueResTrialOpen = 81,
	[OriginalName("RogueResNewRoleFlag")]
	RogueResNewRoleFlag = 82,
	[OriginalName("RogueResDungeonSelected")]
	RogueResDungeonSelected = 83,
	[OriginalName("PhantomArenaEntranceShopRefresh")]
	PhantomArenaEntranceShopRefresh = 84,
	[OriginalName("PhantomArenaEntranceGymCheck")]
	PhantomArenaEntranceGymCheck = 85,
	[OriginalName("PhantomArenaRepeatLastIndex")]
	PhantomArenaRepeatLastIndex = 86,
	[OriginalName("PhantomArenaEntranceGymRedDotCheck")]
	PhantomArenaEntranceGymRedDotCheck = 87,
	[OriginalName("TrapDefenseLevelReachOpenTime")]
	TrapDefenseLevelReachOpenTime = 88,
	[OriginalName("TrapDefenseRougeModeOpen")]
	TrapDefenseRougeModeOpen = 89,
	[OriginalName("TrapDefenseRougeModeOpenSub")]
	TrapDefenseRougeModeOpenSub = 90,
	[OriginalName("TrialRoleGroupUnlock")]
	TrialRoleGroupUnlock = 91,
	[OriginalName("PhantomArenaChallengeUnlockRedDotCheck")]
	PhantomArenaChallengeUnlockRedDotCheck = 92,
	[OriginalName("PhantomArenaMapUnlockRedDotCheck")]
	PhantomArenaMapUnlockRedDotCheck = 93,
	[OriginalName("TrapDefenseBdBuffUnlock")]
	TrapDefenseBdBuffUnlock = 94,
	[OriginalName("TrapDefenseBuildingClicked")]
	TrapDefenseBuildingClicked = 95,
	[OriginalName("TrapDefenseAuxiliaryClicked")]
	TrapDefenseAuxiliaryClicked = 96,
	[OriginalName("DangoMonopolyNewTask")]
	DangoMonopolyNewTask = 97,
	[OriginalName("AbyssDangoRoleNew")]
	AbyssDangoRoleNew = 98,
	[OriginalName("AbyssDangoFormationNew")]
	AbyssDangoFormationNew = 99,
	[OriginalName("AbyssDangoLevelCheck")]
	AbyssDangoLevelCheck = 100,
	[OriginalName("AbyssDangoEnterNew")]
	AbyssDangoEnterNew = 101,
	[OriginalName("InfrRecordObservatoryLevel")]
	InfrRecordObservatoryLevel = 102,
	[OriginalName("InfrRoadMarkUnlockRecord")]
	InfrRoadMarkUnlockRecord = 103,
	[OriginalName("InfrObservatoryLevelUpSeq")]
	InfrObservatoryLevelUpSeq = 104,
	[OriginalName("WeatherCentralClicked")]
	WeatherCentralClicked = 105,
	[OriginalName("RogueResShopRefresh")]
	RogueResShopRefresh = 106,
	[OriginalName("RogueResShopNewGoods")]
	RogueResShopNewGoods = 107,
	[OriginalName("PhoneMsgLastOpenBigPanelTime")]
	PhoneMsgLastOpenBigPanelTime = 108,
	[OriginalName("MechaSystem")]
	MechaSystem = 109,
	[OriginalName("DiceItem")]
	DiceItem = 110,
	[OriginalName("MainLineProgressRedDot")]
	MainLineProgressRedDot = 111,
	[OriginalName("DiceCollectItem")]
	DiceCollectItem = 112,
	[OriginalName("DiceNpc")]
	DiceNpc = 113,
	[OriginalName("DicePreset")]
	DicePreset = 114
}
