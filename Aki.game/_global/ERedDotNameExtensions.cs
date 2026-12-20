using System;

public static class ERedDotNameExtensions
{
	public static string ToEnumString(this ERedDotName value)
	{
		return value switch
		{
			ERedDotName.Test => "Test", 
			ERedDotName.BattleViewMenu => "BattleViewMenu", 
			ERedDotName.BattleViewResonanceButton => "BattleViewResonanceButton", 
			ERedDotName.BattleViewShopButton => "BattleViewShopButton", 
			ERedDotName.BattleViewGachaButton => "BattleViewGachaButton", 
			ERedDotName.MailFilterAll => "MailFilterAll", 
			ERedDotName.FilterImportant => "FilterImportant", 
			ERedDotName.FilterUnScanned => "FilterUnScanned", 
			ERedDotName.RoleSystemRoleList => "RoleSystemRoleList", 
			ERedDotName.RoleAttributeTab => "RoleAttributeTab", 
			ERedDotName.RoleAttributeTabLevelUp => "RoleAttributeTabLevelUp", 
			ERedDotName.RoleAttributeTabBreakUp => "RoleAttributeTabBreakUp", 
			ERedDotName.RoleSkin => "RoleSkin", 
			ERedDotName.RoleChange => "RoleChange", 
			ERedDotName.FlySkinTab => "FlySkinTab", 
			ERedDotName.FlySkinChildTab => "FlySkinChildTab", 
			ERedDotName.HuluSkinTab => "HuluSkinTab", 
			ERedDotName.RoleOrnamentTab => "RoleOrnamentTab", 
			ERedDotName.RoleWeaponTabBreakUp => "RoleWeaponTabBreakUp", 
			ERedDotName.RoleFavorTab => "RoleFavorTab", 
			ERedDotName.RoleSkillTabPhantomSkill => "RoleSkillTabPhantomSkill", 
			ERedDotName.RoleChipTab => "RoleChipTab", 
			ERedDotName.RoleChipTabHole => "RoleChipTabHole", 
			ERedDotName.RoleResonanceTab => "RoleResonanceTab", 
			ERedDotName.RoleResonanceTabHole => "RoleResonanceTabHole", 
			ERedDotName.RedDotResonanceBtn => "RedDotResonanceBtn", 
			ERedDotName.RoleSelectionList => "RoleSelectionList", 
			ERedDotName.FunctionRole => "FunctionRole", 
			ERedDotName.FunctionPhantom => "FunctionPhantom", 
			ERedDotName.FunctionFriend => "FunctionFriend", 
			ERedDotName.FunctionGacha => "FunctionGacha", 
			ERedDotName.FunctionTutorial => "FunctionTutorial", 
			ERedDotName.FunctionAdventure => "FunctionAdventure", 
			ERedDotName.FunctionCalabash => "FunctionCalabash", 
			ERedDotName.FunctionInventory => "FunctionInventory", 
			ERedDotName.FunctionMail => "FunctionMail", 
			ERedDotName.FunctionNotice => "FunctionNotice", 
			ERedDotName.FunctionPayShop => "FunctionPayShop", 
			ERedDotName.FunctionPhantomExploreSet => "FunctionPhantomExploreSet", 
			ERedDotName.FunctionMailBind => "FunctionMailBind", 
			ERedDotName.FunctionKuroStreet => "FunctionKuroStreet", 
			ERedDotName.FunctionMap => "FunctionMap", 
			ERedDotName.FunctionPhotograph => "FunctionPhotograph", 
			ERedDotName.PreDownload => "PreDownload", 
			ERedDotName.PreDownloadComplete => "PreDownloadComplete", 
			ERedDotName.FunctionSetting => "FunctionSetting", 
			ERedDotName.FunctionPhoneMsg => "FunctionPhoneMsg", 
			ERedDotName.FunctionWeatherCentral => "FunctionWeatherCentral", 
			ERedDotName.FunctionVehicle => "FunctionVehicle", 
			ERedDotName.VehicleSwitch => "VehicleSwitch", 
			ERedDotName.FunctionMotorDevelop => "FunctionMotorDevelop", 
			ERedDotName.FunctionMechaDevelop => "FunctionMechaDevelop", 
			ERedDotName.PhoneMsgChatItemRedDot => "PhoneMsgChatItemRedDot", 
			ERedDotName.PhoneMsgChatPartnerRedDot => "PhoneMsgChatPartnerRedDot", 
			ERedDotName.PhoneMsgChatPartnerRedDotGiftIcon => "PhoneMsgChatPartnerRedDotGiftIcon", 
			ERedDotName.MapAreaExplore => "MapAreaExplore", 
			ERedDotName.MapAreaBoxReward => "MapAreaBoxReward", 
			ERedDotName.MapAreaShowTabCountry => "MapAreaShowTabCountry", 
			ERedDotName.MapAreaShowTabState => "MapAreaShowTabState", 
			ERedDotName.MapAreaShowTabArea => "MapAreaShowTabArea", 
			ERedDotName.ShipTower => "ShipTower", 
			ERedDotName.ShipTowerReward => "ShipTowerReward", 
			ERedDotName.CalabashTab => "CalabashTab", 
			ERedDotName.VisionRecovery => "VisionRecovery", 
			ERedDotName.VisionRefine => "VisionRefine", 
			ERedDotName.FriendNewApplication => "FriendNewApplication", 
			ERedDotName.ChatRoom => "ChatRoom", 
			ERedDotName.ChatView => "ChatView", 
			ERedDotName.TutorialItemNew => "TutorialItemNew", 
			ERedDotName.TutorialTypeNew => "TutorialTypeNew", 
			ERedDotName.AdventureManual => "AdventureManual", 
			ERedDotName.AdventureBattleButton => "AdventureBattleButton", 
			ERedDotName.AdventureFirstAward => "AdventureFirstAward", 
			ERedDotName.AdventureFirstAwardCategory => "AdventureFirstAwardCategory", 
			ERedDotName.AdventureFirstAwardResult => "AdventureFirstAwardResult", 
			ERedDotName.AdventureDailyActivityTab => "AdventureDailyActivityTab", 
			ERedDotName.AdventureDailyActivityTabDaily => "AdventureDailyActivityTabDaily", 
			ERedDotName.AdventureDailyActivityTabWeekly => "AdventureDailyActivityTabWeekly", 
			ERedDotName.AdventureNewSoundAreaTab => "AdventureNewSoundAreaTab", 
			ERedDotName.AdventureNewSoundAreaGeneral => "AdventureNewSoundAreaGeneral", 
			ERedDotName.AdventureChallengeTab => "AdventureChallengeTab", 
			ERedDotName.AdventurePeriodicityTab => "AdventurePeriodicityTab", 
			ERedDotName.InfluenceReputation => "InfluenceReputation", 
			ERedDotName.InfluenceReward => "InfluenceReward", 
			ERedDotName.CookerLevel => "CookerLevel", 
			ERedDotName.CookerLevelMain => "CookerLevelMain", 
			ERedDotName.BattlePass => "BattlePass", 
			ERedDotName.BattlePassTask => "BattlePassTask", 
			ERedDotName.BattlePassReward => "BattlePassReward", 
			ERedDotName.BattlePassAlwaysTaskTab => "BattlePassAlwaysTaskTab", 
			ERedDotName.BattlePassWeekTaskTab => "BattlePassWeekTaskTab", 
			ERedDotName.BattlePassDayTaskTab => "BattlePassDayTaskTab", 
			ERedDotName.RoleHandBook => "RoleHandBook", 
			ERedDotName.RoleHandBookActiveButton => "RoleHandBookActiveButton", 
			ERedDotName.ComposeReagentProduction => "ComposeReagentProduction", 
			ERedDotName.ItemHandBook => "ItemHandBook", 
			ERedDotName.PhantomHandBook => "PhantomHandBook", 
			ERedDotName.Achievement => "Achievement", 
			ERedDotName.AchievementCategory => "AchievementCategory", 
			ERedDotName.ActivityEntrance => "ActivityEntrance", 
			ERedDotName.CommonActivityPage => "CommonActivityPage", 
			ERedDotName.ActivityRun => "ActivityRun", 
			ERedDotName.BattleViewQuestButton => "BattleViewQuestButton", 
			ERedDotName.QuestViewItem => "QuestViewItem", 
			ERedDotName.QuestTab => "QuestTab", 
			ERedDotName.FunctionViewQuestBtn => "FunctionViewQuestBtn", 
			ERedDotName.InventoryVirtual => "InventoryVirtual", 
			ERedDotName.InventoryCommon => "InventoryCommon", 
			ERedDotName.InventoryWeapon => "InventoryWeapon", 
			ERedDotName.InventoryPhantom => "InventoryPhantom", 
			ERedDotName.InventoryCollection => "InventoryCollection", 
			ERedDotName.InventoryMaterial => "InventoryMaterial", 
			ERedDotName.InventoryMission => "InventoryMission", 
			ERedDotName.InventorySpecial => "InventorySpecial", 
			ERedDotName.InventoryCard => "InventoryCard", 
			ERedDotName.TowerReward => "TowerReward", 
			ERedDotName.TowerRewardByDifficulties => "TowerRewardByDifficulties", 
			ERedDotName.VisionIdentifyTab => "IdentifyTab", 
			ERedDotName.VisionOneKeyEquip => "VisionOneKeyEquip", 
			ERedDotName.VisionTabRedDot => "VisionTabRedDot", 
			ERedDotName.VisionGridRedDot => "VisionGridRedDot", 
			ERedDotName.PayShopInstance => "PayShopInstance", 
			ERedDotName.PayShopTab => "PayShopTab", 
			ERedDotName.CustomerService => "CustomerService", 
			ERedDotName.Introduction => "Introduction", 
			ERedDotName.RogueSkillUnlock => "RogueSkillUnlock", 
			ERedDotName.RoguelikeAchievement => "RoguelikeAchievement", 
			ERedDotName.RoguelikeShop => "RoguelikeShop", 
			ERedDotName.RoguelikeAchievementGroup => "RoguelikeAchievementGroup", 
			ERedDotName.RogueResIllustratedTokenTab => "RogueResIllustratedTokenTab", 
			ERedDotName.RogueResIllustratedNormalTab => "RogueResIllustratedNormalTab", 
			ERedDotName.RogueResIllustratedMapTab => "RogueResIllustratedMapTab", 
			ERedDotName.RogueResIllustrated => "RogueResIllustrated", 
			ERedDotName.RogueResTask => "RogueResTask", 
			ERedDotName.RogueResShop => "RogueResShop", 
			ERedDotName.RogueResInst => "RogueResInst", 
			ERedDotName.RogueResSkillTree => "RogueResSkillTree", 
			ERedDotName.RogueResEnding => "RogueResEnding", 
			ERedDotName.BossRushReward => "BossRushReward", 
			ERedDotName.MowingTowerReward => "MowingTowerReward", 
			ERedDotName.TowerDefenseReward => "TowerDefenseReward", 
			ERedDotName.TowerDefenseInstance => "TowerDefenseInstance", 
			ERedDotName.RedDotMowingRiskReward => "RedDotMowingRiskReward", 
			ERedDotName.RedDotMowingRiskBuffAll => "RedDotMowingRiskBuffAll", 
			ERedDotName.FragmentMemoryReward => "FragmentMemoryReward", 
			ERedDotName.FragmentMemoryEntrance => "FragmentMemoryEntrance", 
			ERedDotName.FragmentMemoryTopic => "FragmentMemoryTopic", 
			ERedDotName.FragmentMemoryTopicCollectRedDot => "FragmentMemoryTopicCollectRedDot", 
			ERedDotName.BattlePassPayButton => "BattlePassPayButton", 
			ERedDotName.PersonalizedInfo => "PersonalInfo", 
			ERedDotName.PersonalCard => "PersonalCard", 
			ERedDotName.PersonalTitle => "PersonalTitle", 
			ERedDotName.PersonalBirthday => "PersonalBirthday", 
			ERedDotName.PersonalImageBook => "PersonalImageBook", 
			ERedDotName.ActivityRecallSignEntry => "ActivityRecallSignEntry", 
			ERedDotName.ActivityRecallTaskEntry => "ActivityRecallTask", 
			ERedDotName.ActivityRegressQuestionnaire => "ActivityRegressQuestionnaire", 
			ERedDotName.ActivityRegressShopDiscount => "ActivityRegressShopDiscount", 
			ERedDotName.ActivityRegressDoubleDrop => "ActivityRegressDoubleDrop", 
			ERedDotName.ActivityRegressCultivate => "ActivityRegressCultivate", 
			ERedDotName.ActivityRegressConstantTask => "ActivityRegressConstantTask", 
			ERedDotName.ActivityRegressTrialRole => "ActivityRegressTrialRole", 
			ERedDotName.ActivityRegressBp => "ActivityRegressBp", 
			ERedDotName.ActivityRegressBpTask => "ActivityRegressBpTask", 
			ERedDotName.ActivityRegressBpReward => "ActivityRegressBpReward", 
			ERedDotName.ActivityRegressDisposableReward => "ActivityRegressDisposableReward", 
			ERedDotName.ActivityRegressRecommend => "ActivityRegressRecommend", 
			ERedDotName.ActivityRegressAdventure => "ActivityRegressAdventure", 
			ERedDotName.ActivityRegressRewardBtn => "ActivityRegressRewardBtn", 
			ERedDotName.VisionLevelUpSetting => "VisionLevelUpSetting", 
			ERedDotName.MoonChasingAllQuest => "MoonChasingAllQuest", 
			ERedDotName.MoonChasingMainlineTab => "MoonChasingMainlineTab", 
			ERedDotName.MoonChasingBranchTab => "MoonChasingBranchTab", 
			ERedDotName.MoonChasingHandbook => "MoonChasingHandbook", 
			ERedDotName.MoonChasingReward => "MoonChasingReward", 
			ERedDotName.MoonChasingShop => "MoonChasingShop", 
			ERedDotName.MoonChasingRewardAndShop => "MoonChasingRewardAndShop", 
			ERedDotName.MoonChasingBuilding => "MoonChasingBuilding", 
			ERedDotName.MoonChasingRole => "MoonChasingRole", 
			ERedDotName.MoonChasingDelegation => "MoonChasingDelegation", 
			ERedDotName.ActivityCorniceMeeting => "ActivityCorniceMeeting", 
			ERedDotName.Spring25AllLetter => "Spring25AllLetter", 
			ERedDotName.Spring25Reward => "Spring25Reward", 
			ERedDotName.Spring25Invite => "Spring25Invite", 
			ERedDotName.Spring25Enter => "Spring25Enter", 
			ERedDotName.FarmGoldReward => "FarmGoldReward", 
			ERedDotName.FishingTech => "FishingTech", 
			ERedDotName.FishingRoleTechNode => "FishingRoleTechNode", 
			ERedDotName.FishingRoleToggleTech => "FishingRoleToggleTech", 
			ERedDotName.FishingNormalTechNode => "FishingNormalTechNode", 
			ERedDotName.FishingNormalTech => "FishingNormalTech", 
			ERedDotName.FishingRoleTech => "FishingRoleTech", 
			ERedDotName.InviteNewbie => "InviteNewbie", 
			ERedDotName.BabelTowerQuestRedDot => "BabelTowerQuestRedDot", 
			ERedDotName.BabelTowerNewLevelDifficulty => "BabelTowerNewLevelDifficulty", 
			ERedDotName.BabelTowerNewLevel => "BabelTowerNewLevel", 
			ERedDotName.CiacconaProgressReward => "CiacconaProgressReward", 
			ERedDotName.CiacconaEndingReward => "CiacconaEndingReward", 
			ERedDotName.CiacconaSubEndingReward => "CiacconaSubEndingReward", 
			ERedDotName.DangoMonopoly => "DangoMonopoly", 
			ERedDotName.DangoMonopolyTask => "DangoMonopolyTask", 
			ERedDotName.DangoMonopolyDiceNum => "DangoMonopolyDiceNum", 
			ERedDotName.DangoMonopolyRound => "DangoMonopolyRound", 
			ERedDotName.Morale => "Morale", 
			ERedDotName.MoraleScoreBox => "MoraleScoreBox", 
			ERedDotName.MoraleFlagBox => "MoraleFlagBox", 
			ERedDotName.MoraleBuff => "MoraleBuff", 
			ERedDotName.MoraleAreaBuff => "MoraleAreaBuff", 
			ERedDotName.TrapDefense => "TrapDefense", 
			ERedDotName.TrapDefenseFixedReward => "TrapDefenseFixedReward", 
			ERedDotName.TrapDefenseLimitReward => "TrapDefenseLimitReward", 
			ERedDotName.TrapDefenseMainLevel => "TrapDefenseMainLevel", 
			ERedDotName.TrapDefenseLevelModeLevelReachOpenTime => "TrapDefenseLevelModeLevelReachOpenTime", 
			ERedDotName.TrapDefenseRougeLevel => "TrapDefenseRougeLevel", 
			ERedDotName.TrapDefenseTalentTree => "TrapDefenseTalentTree", 
			ERedDotName.TrapDefenseDevelopBranchAll => "TrapDefenseDevelopBranchAll", 
			ERedDotName.TrapDefenseDevelopBranchAuxiliary => "TrapDefenseDevelopBranchAuxiliary", 
			ERedDotName.TrapDefenseDevelopBranchBuilding => "TrapDefenseDevelopBranchBuilding", 
			ERedDotName.TrapDefenseRougeModeLevelReachOpenTime => "TrapDefenseRougeModeLevelReachOpenTime", 
			ERedDotName.TrapDefenseRougeModeOpen => "TrapDefenseRougeModeOpen", 
			ERedDotName.TrapDefenseBdSum => "TrapDefenseBdSum", 
			ERedDotName.TrapDefenseBdBuffNewUnlock => "TrapDefenseBdBuffNewUnlock", 
			ERedDotName.RedDotVersionCheck => "RedDotVersionCheck", 
			ERedDotName.RedDotDangoCommonReward => "RedDotDangoCommonReward", 
			ERedDotName.RedDotDangoLimitReward => "RedDotDangoLimitReward", 
			ERedDotName.RedDotDangoPayShop => "RedDotDangoPayShop", 
			ERedDotName.RedDotDangoDevelop => "RedDotDangoDevelop", 
			ERedDotName.RedDotDangoRole => "RedDotDangoRole", 
			ERedDotName.RedDotDangoFormation => "RedDotDangoFormation", 
			ERedDotName.RedDotDangoFormationRole => "RedDotDangoFormationRole", 
			ERedDotName.RedDotRacingBetsActivityReward => "RedDotRacingBetsActivityReward", 
			ERedDotName.RedDotRacingBetsActivityInternalReward => "RedDotRacingBetsActivityInternalReward", 
			ERedDotName.RedDotPhantomArenaLimitReward => "RedDotPhantomArenaLimitReward", 
			ERedDotName.RedDotPhantomArenaTaskReward => "RedDotPhantomArenaTaskReward", 
			ERedDotName.RedDotPhantomArenaShopUpdate => "RedDotPhantomArenaShopUpdate", 
			ERedDotName.RedDotPhantomArenaCardReward => "RedDotPhantomArenaCardReward", 
			ERedDotName.RedDotPhantomArenaBadgeReward => "RedDotPhantomArenaBadgeReward", 
			ERedDotName.RedDotPhantomArenaLevelReward => "RedDotPhantomArenaLevelReward", 
			ERedDotName.RedDotPhantomArenaCollect => "RedDotPhantomArenaCollect", 
			ERedDotName.RedDotPhantomArenaRole => "RedDotPhantomArenaRole", 
			ERedDotName.RedDotPhantomArenaGym => "RedDotPhantomArenaGym", 
			ERedDotName.RedDotPhantomArenaActivity => "RedDotPhantomArenaActivity", 
			ERedDotName.RedDotPhantomArenaMapUnlock => "RedDotPhantomArenaMapUnlock", 
			ERedDotName.RedDotPhantomArenaMapUnlockDropDownItem => "RedDotPhantomArenaMapUnlockDropDownItem", 
			ERedDotName.CumulativeShopTaskTabRedDot => "CumulativeShopTaskTabRedDot", 
			ERedDotName.BeginnerCarnivalTaskTabRedDot => "BeginnerCarnivalTaskTabRedDot", 
			ERedDotName.LifePointDrawChallengeRedDot => "LifePointDrawChallengeRedDot", 
			ERedDotName.LifePointDrawGroupRedDot => "LifePointDrawGroupRedDot", 
			ERedDotName.ActivityFunPlay => "ActivityFunPlay", 
			ERedDotName.InfrShop => "InfrShop", 
			ERedDotName.InfrLimitedTask => "InfrLimitedTask", 
			ERedDotName.InfrArchive => "InfrArchive", 
			ERedDotName.Infrastructure => "Infrastructure", 
			ERedDotName.VillageInfrTask => "VillageInfrTask", 
			ERedDotName.VillageInfrTree => "VillageInfrTree", 
			ERedDotName.VillageInfr => "VillageInfr", 
			ERedDotName.RedDotNewPlayerSupportTrialRoleEntrance => "RedDotNewPlayerSupportTrialRoleEntrance", 
			ERedDotName.RedDotNewPlayerSupportAdventure => "RedDotNewPlayerSupportAdventure", 
			ERedDotName.RedDotTrialRoleGroup => "RedDotTrialRoleGroup", 
			ERedDotName.LineCrossChallengeRedDot => "LineCrossChallengeRedDot", 
			ERedDotName.LineCrossGroupRedDot => "LineCrossGroupRedDot", 
			ERedDotName.RedDotWeaponResonanceTab => "RedDotWeaponResonanceTab", 
			ERedDotName.RedDotPhantomInteractUnlock => "RedDotPhantomInteractUnlock", 
			ERedDotName.RedDotPhantomInteractEditEntry => "RedDotPhantomInteractEditEntry", 
			ERedDotName.RedDotPhantomInteractRouletteGrid => "RedDotPhantomInteractRouletteGrid", 
			ERedDotName.MotorcycleLevelTab => "MotorcycleLevelTab", 
			ERedDotName.MotorcycleTechTreeTab => "MotorcycleTechTreeTab", 
			ERedDotName.MotorcycleTreeTypeTechTab => "MotorcycleTreeTypeTechTab", 
			ERedDotName.MotorcycleTreeTypeTechTabNew => "MotorcycleTreeTypeTechTabNew", 
			ERedDotName.MotorcycleTreeTypeTaskTab => "MotorcycleTreeTypeTaskTab", 
			ERedDotName.MotorcycleTaskTab => "MotorcycleTaskTab", 
			ERedDotName.MotorcycleDiyTab => "MotorcycleDiyTab", 
			ERedDotName.MotorcycleSceneButtonRedDot => "MotorcycleSceneButtonRedDot", 
			ERedDotName.MotorcycleDiyFrameTab => "MotorcycleDiyFrameTab", 
			ERedDotName.MotorcycleDiyStickerTab => "MotorcycleDiyStickerTab", 
			ERedDotName.MotorcycleDiyStickerPartTab => "MotorcycleDiyStickerPartTab", 
			ERedDotName.MotorcycleDiyDecorationTab => "MotorcycleDiyDecorationTab", 
			ERedDotName.MotorcycleDiyDecorationPartTab => "MotorcycleDiyDecorationPartTab", 
			ERedDotName.MotorcycleDiyFramePreTab => "MotorcycleDiyFramePreTab", 
			ERedDotName.MotorcycleDiyStickerPreTab => "MotorcycleDiyStickerPreTab", 
			ERedDotName.MotorcycleDiyStickerPrePartTab => "MotorcycleDiyStickerPrePartTab", 
			ERedDotName.MotorcycleDiyDecorationPreTab => "MotorcycleDiyDecorationPreTab", 
			ERedDotName.MotorcycleDiyDecorationPrePartTab => "MotorcycleDiyDecorationPrePartTab", 
			ERedDotName.ActivityDirectTrainProEntry => "ActivityDirectTrainProEntry", 
			ERedDotName.FeedbackReward => "FeedbackReward", 
			ERedDotName.RedDotCyberPunkTask => "RedDotCyberPunkTask", 
			ERedDotName.RedDotCyberPunkTaskTab => "RedDotCyberPunkTaskTab", 
			ERedDotName.RedDotCyberPunkTrialRole => "RedDotCyberPunkTrialRole", 
			ERedDotName.RedDotCyberPunkBoss => "RedDotCyberPunkBoss", 
			ERedDotName.RedDotCyberPunkReward => "RedDotCyberPunkReward", 
			ERedDotName.SpringManorGameEntrance => "SpringManorGameEntrance", 
			ERedDotName.DrinksUnlockLevel => "DrinksUnlockLevel", 
			ERedDotName.GuessJokerUnlockLevel => "GuessJokerUnlockLevel", 
			ERedDotName.SpringManorAlbumReward => "SpringManorAlbumReward", 
			ERedDotName.SpringManorBrochureReward => "SpringManorBrochureReward", 
			ERedDotName.FurnitureEntranceRedDot => "FurnitureEntranceRedDot", 
			ERedDotName.RhythmShipTimeLimitTask => "RhythmShipTimeLimitTask", 
			ERedDotName.RhythmShipTask => "RhythmShipTask", 
			ERedDotName.RhythmShipTaskTab => "RhythmShipTaskTab", 
			ERedDotName.BossPilingReward => "BossPilingReward", 
			ERedDotName.RedDotFlagChallengeActivityReward => "RedDotFlagChallengeActivityReward", 
			ERedDotName.RedDotFlagChallengeActivityLevelNewlyUnlocked => "RedDotFlagChallengeActivityLevelNewlyUnlocked", 
			ERedDotName.RedDotFlagChallengeActivityBuffNewlyUnlocked => "RedDotFlagChallengeActivityBuffNewlyUnlocked", 
			ERedDotName.RedDotFlagChallengeActivityBuffItemNewlyUnlocked => "RedDotFlagChallengeActivityBuffItemNewlyUnlocked", 
			ERedDotName.RedDotFlagChallengeBattleBuffNewlyUnlocked => "RedDotFlagChallengeBattleBuffNewlyUnlocked", 
			ERedDotName.RedDotPinballRole => "RedDotPinballRole", 
			ERedDotName.RedDotPinballRoleFunction => "RedDotPinballRoleFunction", 
			ERedDotName.RedDotKurotatoRole => "RedDotKurotatoRole", 
			ERedDotName.RedDotKurotatoWeaponAndProp => "RedDotKurotatoWeaponAndProp", 
			ERedDotName.RedDotKurotatoWeapon => "RedDotKurotatoWeapon", 
			ERedDotName.RedDotKurotatoProp => "RedDotKurotatoProp", 
			ERedDotName.RedDotKurotatoNormalRewardBtn => "RedDotKurotatoNormalRewardBtn", 
			ERedDotName.RedDotKurotatoLimitRewardBtn => "RedDotKurotatoLimitRewardBtn", 
			ERedDotName.RedDotKurotatoLimitRewardTabItem => "RedDotKurotatoLimitRewardTabItem", 
			ERedDotName.SheriffMap => "SheriffMap", 
			ERedDotName.RedDotRoverlikeQuestRewardBtn => "RedDotRoverlikeQuestRewardBtn", 
			ERedDotName.RedDotRoverlikeShopRewardBtn => "RedDotRoverlikeShopRewardBtn", 
			ERedDotName.GiantMindsetEntry => "GiantMindsetEntry", 
			ERedDotName.GiantDeliverable => "GiantDeliverable", 
			ERedDotName.GiantAccessNew => "GiantAccessNew", 
			ERedDotName.GiantInteract => "GiantInteract", 
			ERedDotName.GiantCommission => "GiantCommission", 
			ERedDotName.RedDotSolarSchoolQuest => "RedDotSolarSchoolQuest", 
			ERedDotName.RedDotSolarSchoolQuestItem => "RedDotSolarSchoolQuestItem", 
			ERedDotName.FunctionChronicle => "FunctionChronicle", 
			ERedDotName.ChronicleFirstOpen => "ChronicleFirstOpen", 
			ERedDotName.ChronicleNewZone => "ChronicleNewZone", 
			ERedDotName.ChronicleNewZoneItem => "ChronicleNewZoneItem", 
			ERedDotName.FunctionMainLineProgress => "FunctionMainLineProgress", 
			ERedDotName.MechaModel => "MechaModel", 
			ERedDotName.MechaAttributeTab => "MechaAttributeTab", 
			ERedDotName.MechaLevelUp => "MechaLevelUp", 
			ERedDotName.MechaDiyTab => "MechaDiyTab", 
			ERedDotName.MechaSkillTab => "MechaSkillTab", 
			ERedDotName.MechaSkillItem => "MechaSkillItem", 
			ERedDotName.MechaStuntTab => "MechaStuntTab", 
			ERedDotName.MechaFreeStunt => "MechaFreeStunt", 
			ERedDotName.MechaFreeStuntItem => "MechaFreeStuntItem", 
			ERedDotName.MechaDynamicStunt => "MechaDynamicStunt", 
			ERedDotName.MechaDynamicStuntItem => "MechaDynamicStuntItem", 
			ERedDotName.MechaSceneButton => "MechaSceneButton", 
			_ => value.ToString(), 
		};
	}

	public static ERedDotName FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ERedDotName 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ERedDotName value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ERedDotName.Test;
			return false;
		}
		switch (name)
		{
		case "Test":
			value = ERedDotName.Test;
			return true;
		case "BattleViewMenu":
			value = ERedDotName.BattleViewMenu;
			return true;
		case "BattleViewResonanceButton":
			value = ERedDotName.BattleViewResonanceButton;
			return true;
		case "BattleViewShopButton":
			value = ERedDotName.BattleViewShopButton;
			return true;
		case "BattleViewGachaButton":
			value = ERedDotName.BattleViewGachaButton;
			return true;
		case "MailFilterAll":
			value = ERedDotName.MailFilterAll;
			return true;
		case "FilterImportant":
			value = ERedDotName.FilterImportant;
			return true;
		case "FilterUnScanned":
			value = ERedDotName.FilterUnScanned;
			return true;
		case "RoleSystemRoleList":
			value = ERedDotName.RoleSystemRoleList;
			return true;
		case "RoleAttributeTab":
			value = ERedDotName.RoleAttributeTab;
			return true;
		case "RoleAttributeTabLevelUp":
			value = ERedDotName.RoleAttributeTabLevelUp;
			return true;
		case "RoleAttributeTabBreakUp":
			value = ERedDotName.RoleAttributeTabBreakUp;
			return true;
		case "RoleSkin":
			value = ERedDotName.RoleSkin;
			return true;
		case "RoleChange":
			value = ERedDotName.RoleChange;
			return true;
		case "FlySkinTab":
			value = ERedDotName.FlySkinTab;
			return true;
		case "FlySkinChildTab":
			value = ERedDotName.FlySkinChildTab;
			return true;
		case "HuluSkinTab":
			value = ERedDotName.HuluSkinTab;
			return true;
		case "RoleOrnamentTab":
			value = ERedDotName.RoleOrnamentTab;
			return true;
		case "RoleWeaponTabBreakUp":
			value = ERedDotName.RoleWeaponTabBreakUp;
			return true;
		case "RoleFavorTab":
			value = ERedDotName.RoleFavorTab;
			return true;
		case "RoleSkillTabPhantomSkill":
			value = ERedDotName.RoleSkillTabPhantomSkill;
			return true;
		case "RoleChipTab":
			value = ERedDotName.RoleChipTab;
			return true;
		case "RoleChipTabHole":
			value = ERedDotName.RoleChipTabHole;
			return true;
		case "RoleResonanceTab":
			value = ERedDotName.RoleResonanceTab;
			return true;
		case "RoleResonanceTabHole":
			value = ERedDotName.RoleResonanceTabHole;
			return true;
		case "RedDotResonanceBtn":
			value = ERedDotName.RedDotResonanceBtn;
			return true;
		case "RoleSelectionList":
			value = ERedDotName.RoleSelectionList;
			return true;
		case "FunctionRole":
			value = ERedDotName.FunctionRole;
			return true;
		case "FunctionPhantom":
			value = ERedDotName.FunctionPhantom;
			return true;
		case "FunctionFriend":
			value = ERedDotName.FunctionFriend;
			return true;
		case "FunctionGacha":
			value = ERedDotName.FunctionGacha;
			return true;
		case "FunctionTutorial":
			value = ERedDotName.FunctionTutorial;
			return true;
		case "FunctionAdventure":
			value = ERedDotName.FunctionAdventure;
			return true;
		case "FunctionCalabash":
			value = ERedDotName.FunctionCalabash;
			return true;
		case "FunctionInventory":
			value = ERedDotName.FunctionInventory;
			return true;
		case "FunctionMail":
			value = ERedDotName.FunctionMail;
			return true;
		case "FunctionNotice":
			value = ERedDotName.FunctionNotice;
			return true;
		case "FunctionPayShop":
			value = ERedDotName.FunctionPayShop;
			return true;
		case "FunctionPhantomExploreSet":
			value = ERedDotName.FunctionPhantomExploreSet;
			return true;
		case "FunctionMailBind":
			value = ERedDotName.FunctionMailBind;
			return true;
		case "FunctionKuroStreet":
			value = ERedDotName.FunctionKuroStreet;
			return true;
		case "FunctionMap":
			value = ERedDotName.FunctionMap;
			return true;
		case "FunctionPhotograph":
			value = ERedDotName.FunctionPhotograph;
			return true;
		case "PreDownload":
			value = ERedDotName.PreDownload;
			return true;
		case "PreDownloadComplete":
			value = ERedDotName.PreDownloadComplete;
			return true;
		case "FunctionSetting":
			value = ERedDotName.FunctionSetting;
			return true;
		case "FunctionPhoneMsg":
			value = ERedDotName.FunctionPhoneMsg;
			return true;
		case "FunctionWeatherCentral":
			value = ERedDotName.FunctionWeatherCentral;
			return true;
		case "FunctionVehicle":
			value = ERedDotName.FunctionVehicle;
			return true;
		case "VehicleSwitch":
			value = ERedDotName.VehicleSwitch;
			return true;
		case "FunctionMotorDevelop":
			value = ERedDotName.FunctionMotorDevelop;
			return true;
		case "FunctionMechaDevelop":
			value = ERedDotName.FunctionMechaDevelop;
			return true;
		case "PhoneMsgChatItemRedDot":
			value = ERedDotName.PhoneMsgChatItemRedDot;
			return true;
		case "PhoneMsgChatPartnerRedDot":
			value = ERedDotName.PhoneMsgChatPartnerRedDot;
			return true;
		case "PhoneMsgChatPartnerRedDotGiftIcon":
			value = ERedDotName.PhoneMsgChatPartnerRedDotGiftIcon;
			return true;
		case "MapAreaExplore":
			value = ERedDotName.MapAreaExplore;
			return true;
		case "MapAreaBoxReward":
			value = ERedDotName.MapAreaBoxReward;
			return true;
		case "MapAreaShowTabCountry":
			value = ERedDotName.MapAreaShowTabCountry;
			return true;
		case "MapAreaShowTabState":
			value = ERedDotName.MapAreaShowTabState;
			return true;
		case "MapAreaShowTabArea":
			value = ERedDotName.MapAreaShowTabArea;
			return true;
		case "ShipTower":
			value = ERedDotName.ShipTower;
			return true;
		case "ShipTowerReward":
			value = ERedDotName.ShipTowerReward;
			return true;
		case "CalabashTab":
			value = ERedDotName.CalabashTab;
			return true;
		case "VisionRecovery":
			value = ERedDotName.VisionRecovery;
			return true;
		case "VisionRefine":
			value = ERedDotName.VisionRefine;
			return true;
		case "FriendNewApplication":
			value = ERedDotName.FriendNewApplication;
			return true;
		case "ChatRoom":
			value = ERedDotName.ChatRoom;
			return true;
		case "ChatView":
			value = ERedDotName.ChatView;
			return true;
		case "TutorialItemNew":
			value = ERedDotName.TutorialItemNew;
			return true;
		case "TutorialTypeNew":
			value = ERedDotName.TutorialTypeNew;
			return true;
		case "AdventureManual":
			value = ERedDotName.AdventureManual;
			return true;
		case "AdventureBattleButton":
			value = ERedDotName.AdventureBattleButton;
			return true;
		case "AdventureFirstAward":
			value = ERedDotName.AdventureFirstAward;
			return true;
		case "AdventureFirstAwardCategory":
			value = ERedDotName.AdventureFirstAwardCategory;
			return true;
		case "AdventureFirstAwardResult":
			value = ERedDotName.AdventureFirstAwardResult;
			return true;
		case "AdventureDailyActivityTab":
			value = ERedDotName.AdventureDailyActivityTab;
			return true;
		case "AdventureDailyActivityTabDaily":
			value = ERedDotName.AdventureDailyActivityTabDaily;
			return true;
		case "AdventureDailyActivityTabWeekly":
			value = ERedDotName.AdventureDailyActivityTabWeekly;
			return true;
		case "AdventureNewSoundAreaTab":
			value = ERedDotName.AdventureNewSoundAreaTab;
			return true;
		case "AdventureNewSoundAreaGeneral":
			value = ERedDotName.AdventureNewSoundAreaGeneral;
			return true;
		case "AdventureChallengeTab":
			value = ERedDotName.AdventureChallengeTab;
			return true;
		case "AdventurePeriodicityTab":
			value = ERedDotName.AdventurePeriodicityTab;
			return true;
		case "InfluenceReputation":
			value = ERedDotName.InfluenceReputation;
			return true;
		case "InfluenceReward":
			value = ERedDotName.InfluenceReward;
			return true;
		case "CookerLevel":
			value = ERedDotName.CookerLevel;
			return true;
		case "CookerLevelMain":
			value = ERedDotName.CookerLevelMain;
			return true;
		case "BattlePass":
			value = ERedDotName.BattlePass;
			return true;
		case "BattlePassTask":
			value = ERedDotName.BattlePassTask;
			return true;
		case "BattlePassReward":
			value = ERedDotName.BattlePassReward;
			return true;
		case "BattlePassAlwaysTaskTab":
			value = ERedDotName.BattlePassAlwaysTaskTab;
			return true;
		case "BattlePassWeekTaskTab":
			value = ERedDotName.BattlePassWeekTaskTab;
			return true;
		case "BattlePassDayTaskTab":
			value = ERedDotName.BattlePassDayTaskTab;
			return true;
		case "RoleHandBook":
			value = ERedDotName.RoleHandBook;
			return true;
		case "RoleHandBookActiveButton":
			value = ERedDotName.RoleHandBookActiveButton;
			return true;
		case "ComposeReagentProduction":
			value = ERedDotName.ComposeReagentProduction;
			return true;
		case "ItemHandBook":
			value = ERedDotName.ItemHandBook;
			return true;
		case "PhantomHandBook":
			value = ERedDotName.PhantomHandBook;
			return true;
		case "Achievement":
			value = ERedDotName.Achievement;
			return true;
		case "AchievementCategory":
			value = ERedDotName.AchievementCategory;
			return true;
		case "ActivityEntrance":
			value = ERedDotName.ActivityEntrance;
			return true;
		case "CommonActivityPage":
			value = ERedDotName.CommonActivityPage;
			return true;
		case "ActivityRun":
			value = ERedDotName.ActivityRun;
			return true;
		case "BattleViewQuestButton":
			value = ERedDotName.BattleViewQuestButton;
			return true;
		case "QuestViewItem":
			value = ERedDotName.QuestViewItem;
			return true;
		case "QuestTab":
			value = ERedDotName.QuestTab;
			return true;
		case "FunctionViewQuestBtn":
			value = ERedDotName.FunctionViewQuestBtn;
			return true;
		case "InventoryVirtual":
			value = ERedDotName.InventoryVirtual;
			return true;
		case "InventoryCommon":
			value = ERedDotName.InventoryCommon;
			return true;
		case "InventoryWeapon":
			value = ERedDotName.InventoryWeapon;
			return true;
		case "InventoryPhantom":
			value = ERedDotName.InventoryPhantom;
			return true;
		case "InventoryCollection":
			value = ERedDotName.InventoryCollection;
			return true;
		case "InventoryMaterial":
			value = ERedDotName.InventoryMaterial;
			return true;
		case "InventoryMission":
			value = ERedDotName.InventoryMission;
			return true;
		case "InventorySpecial":
			value = ERedDotName.InventorySpecial;
			return true;
		case "InventoryCard":
			value = ERedDotName.InventoryCard;
			return true;
		case "TowerReward":
			value = ERedDotName.TowerReward;
			return true;
		case "TowerRewardByDifficulties":
			value = ERedDotName.TowerRewardByDifficulties;
			return true;
		case "IdentifyTab":
			value = ERedDotName.VisionIdentifyTab;
			return true;
		case "VisionOneKeyEquip":
			value = ERedDotName.VisionOneKeyEquip;
			return true;
		case "VisionTabRedDot":
			value = ERedDotName.VisionTabRedDot;
			return true;
		case "VisionGridRedDot":
			value = ERedDotName.VisionGridRedDot;
			return true;
		case "PayShopInstance":
			value = ERedDotName.PayShopInstance;
			return true;
		case "PayShopTab":
			value = ERedDotName.PayShopTab;
			return true;
		case "CustomerService":
			value = ERedDotName.CustomerService;
			return true;
		case "Introduction":
			value = ERedDotName.Introduction;
			return true;
		case "RogueSkillUnlock":
			value = ERedDotName.RogueSkillUnlock;
			return true;
		case "RoguelikeAchievement":
			value = ERedDotName.RoguelikeAchievement;
			return true;
		case "RoguelikeShop":
			value = ERedDotName.RoguelikeShop;
			return true;
		case "RoguelikeAchievementGroup":
			value = ERedDotName.RoguelikeAchievementGroup;
			return true;
		case "RogueResIllustratedTokenTab":
			value = ERedDotName.RogueResIllustratedTokenTab;
			return true;
		case "RogueResIllustratedNormalTab":
			value = ERedDotName.RogueResIllustratedNormalTab;
			return true;
		case "RogueResIllustratedMapTab":
			value = ERedDotName.RogueResIllustratedMapTab;
			return true;
		case "RogueResIllustrated":
			value = ERedDotName.RogueResIllustrated;
			return true;
		case "RogueResTask":
			value = ERedDotName.RogueResTask;
			return true;
		case "RogueResShop":
			value = ERedDotName.RogueResShop;
			return true;
		case "RogueResInst":
			value = ERedDotName.RogueResInst;
			return true;
		case "RogueResSkillTree":
			value = ERedDotName.RogueResSkillTree;
			return true;
		case "RogueResEnding":
			value = ERedDotName.RogueResEnding;
			return true;
		case "BossRushReward":
			value = ERedDotName.BossRushReward;
			return true;
		case "MowingTowerReward":
			value = ERedDotName.MowingTowerReward;
			return true;
		case "TowerDefenseReward":
			value = ERedDotName.TowerDefenseReward;
			return true;
		case "TowerDefenseInstance":
			value = ERedDotName.TowerDefenseInstance;
			return true;
		case "RedDotMowingRiskReward":
			value = ERedDotName.RedDotMowingRiskReward;
			return true;
		case "RedDotMowingRiskBuffAll":
			value = ERedDotName.RedDotMowingRiskBuffAll;
			return true;
		case "FragmentMemoryReward":
			value = ERedDotName.FragmentMemoryReward;
			return true;
		case "FragmentMemoryEntrance":
			value = ERedDotName.FragmentMemoryEntrance;
			return true;
		case "FragmentMemoryTopic":
			value = ERedDotName.FragmentMemoryTopic;
			return true;
		case "FragmentMemoryTopicCollectRedDot":
			value = ERedDotName.FragmentMemoryTopicCollectRedDot;
			return true;
		case "BattlePassPayButton":
			value = ERedDotName.BattlePassPayButton;
			return true;
		case "PersonalInfo":
			value = ERedDotName.PersonalizedInfo;
			return true;
		case "PersonalCard":
			value = ERedDotName.PersonalCard;
			return true;
		case "PersonalTitle":
			value = ERedDotName.PersonalTitle;
			return true;
		case "PersonalBirthday":
			value = ERedDotName.PersonalBirthday;
			return true;
		case "PersonalImageBook":
			value = ERedDotName.PersonalImageBook;
			return true;
		case "ActivityRecallSignEntry":
			value = ERedDotName.ActivityRecallSignEntry;
			return true;
		case "ActivityRecallTask":
			value = ERedDotName.ActivityRecallTaskEntry;
			return true;
		case "ActivityRegressQuestionnaire":
			value = ERedDotName.ActivityRegressQuestionnaire;
			return true;
		case "ActivityRegressShopDiscount":
			value = ERedDotName.ActivityRegressShopDiscount;
			return true;
		case "ActivityRegressDoubleDrop":
			value = ERedDotName.ActivityRegressDoubleDrop;
			return true;
		case "ActivityRegressCultivate":
			value = ERedDotName.ActivityRegressCultivate;
			return true;
		case "ActivityRegressConstantTask":
			value = ERedDotName.ActivityRegressConstantTask;
			return true;
		case "ActivityRegressTrialRole":
			value = ERedDotName.ActivityRegressTrialRole;
			return true;
		case "ActivityRegressBp":
			value = ERedDotName.ActivityRegressBp;
			return true;
		case "ActivityRegressBpTask":
			value = ERedDotName.ActivityRegressBpTask;
			return true;
		case "ActivityRegressBpReward":
			value = ERedDotName.ActivityRegressBpReward;
			return true;
		case "ActivityRegressDisposableReward":
			value = ERedDotName.ActivityRegressDisposableReward;
			return true;
		case "ActivityRegressRecommend":
			value = ERedDotName.ActivityRegressRecommend;
			return true;
		case "ActivityRegressAdventure":
			value = ERedDotName.ActivityRegressAdventure;
			return true;
		case "ActivityRegressRewardBtn":
			value = ERedDotName.ActivityRegressRewardBtn;
			return true;
		case "VisionLevelUpSetting":
			value = ERedDotName.VisionLevelUpSetting;
			return true;
		case "MoonChasingAllQuest":
			value = ERedDotName.MoonChasingAllQuest;
			return true;
		case "MoonChasingMainlineTab":
			value = ERedDotName.MoonChasingMainlineTab;
			return true;
		case "MoonChasingBranchTab":
			value = ERedDotName.MoonChasingBranchTab;
			return true;
		case "MoonChasingHandbook":
			value = ERedDotName.MoonChasingHandbook;
			return true;
		case "MoonChasingReward":
			value = ERedDotName.MoonChasingReward;
			return true;
		case "MoonChasingShop":
			value = ERedDotName.MoonChasingShop;
			return true;
		case "MoonChasingRewardAndShop":
			value = ERedDotName.MoonChasingRewardAndShop;
			return true;
		case "MoonChasingBuilding":
			value = ERedDotName.MoonChasingBuilding;
			return true;
		case "MoonChasingRole":
			value = ERedDotName.MoonChasingRole;
			return true;
		case "MoonChasingDelegation":
			value = ERedDotName.MoonChasingDelegation;
			return true;
		case "ActivityCorniceMeeting":
			value = ERedDotName.ActivityCorniceMeeting;
			return true;
		case "Spring25AllLetter":
			value = ERedDotName.Spring25AllLetter;
			return true;
		case "Spring25Reward":
			value = ERedDotName.Spring25Reward;
			return true;
		case "Spring25Invite":
			value = ERedDotName.Spring25Invite;
			return true;
		case "Spring25Enter":
			value = ERedDotName.Spring25Enter;
			return true;
		case "FarmGoldReward":
			value = ERedDotName.FarmGoldReward;
			return true;
		case "FishingTech":
			value = ERedDotName.FishingTech;
			return true;
		case "FishingRoleTechNode":
			value = ERedDotName.FishingRoleTechNode;
			return true;
		case "FishingRoleToggleTech":
			value = ERedDotName.FishingRoleToggleTech;
			return true;
		case "FishingNormalTechNode":
			value = ERedDotName.FishingNormalTechNode;
			return true;
		case "FishingNormalTech":
			value = ERedDotName.FishingNormalTech;
			return true;
		case "FishingRoleTech":
			value = ERedDotName.FishingRoleTech;
			return true;
		case "InviteNewbie":
			value = ERedDotName.InviteNewbie;
			return true;
		case "BabelTowerQuestRedDot":
			value = ERedDotName.BabelTowerQuestRedDot;
			return true;
		case "BabelTowerNewLevelDifficulty":
			value = ERedDotName.BabelTowerNewLevelDifficulty;
			return true;
		case "BabelTowerNewLevel":
			value = ERedDotName.BabelTowerNewLevel;
			return true;
		case "CiacconaProgressReward":
			value = ERedDotName.CiacconaProgressReward;
			return true;
		case "CiacconaEndingReward":
			value = ERedDotName.CiacconaEndingReward;
			return true;
		case "CiacconaSubEndingReward":
			value = ERedDotName.CiacconaSubEndingReward;
			return true;
		case "DangoMonopoly":
			value = ERedDotName.DangoMonopoly;
			return true;
		case "DangoMonopolyTask":
			value = ERedDotName.DangoMonopolyTask;
			return true;
		case "DangoMonopolyDiceNum":
			value = ERedDotName.DangoMonopolyDiceNum;
			return true;
		case "DangoMonopolyRound":
			value = ERedDotName.DangoMonopolyRound;
			return true;
		case "Morale":
			value = ERedDotName.Morale;
			return true;
		case "MoraleScoreBox":
			value = ERedDotName.MoraleScoreBox;
			return true;
		case "MoraleFlagBox":
			value = ERedDotName.MoraleFlagBox;
			return true;
		case "MoraleBuff":
			value = ERedDotName.MoraleBuff;
			return true;
		case "MoraleAreaBuff":
			value = ERedDotName.MoraleAreaBuff;
			return true;
		case "TrapDefense":
			value = ERedDotName.TrapDefense;
			return true;
		case "TrapDefenseFixedReward":
			value = ERedDotName.TrapDefenseFixedReward;
			return true;
		case "TrapDefenseLimitReward":
			value = ERedDotName.TrapDefenseLimitReward;
			return true;
		case "TrapDefenseMainLevel":
			value = ERedDotName.TrapDefenseMainLevel;
			return true;
		case "TrapDefenseLevelModeLevelReachOpenTime":
			value = ERedDotName.TrapDefenseLevelModeLevelReachOpenTime;
			return true;
		case "TrapDefenseRougeLevel":
			value = ERedDotName.TrapDefenseRougeLevel;
			return true;
		case "TrapDefenseTalentTree":
			value = ERedDotName.TrapDefenseTalentTree;
			return true;
		case "TrapDefenseDevelopBranchAll":
			value = ERedDotName.TrapDefenseDevelopBranchAll;
			return true;
		case "TrapDefenseDevelopBranchAuxiliary":
			value = ERedDotName.TrapDefenseDevelopBranchAuxiliary;
			return true;
		case "TrapDefenseDevelopBranchBuilding":
			value = ERedDotName.TrapDefenseDevelopBranchBuilding;
			return true;
		case "TrapDefenseRougeModeLevelReachOpenTime":
			value = ERedDotName.TrapDefenseRougeModeLevelReachOpenTime;
			return true;
		case "TrapDefenseRougeModeOpen":
			value = ERedDotName.TrapDefenseRougeModeOpen;
			return true;
		case "TrapDefenseBdSum":
			value = ERedDotName.TrapDefenseBdSum;
			return true;
		case "TrapDefenseBdBuffNewUnlock":
			value = ERedDotName.TrapDefenseBdBuffNewUnlock;
			return true;
		case "RedDotVersionCheck":
			value = ERedDotName.RedDotVersionCheck;
			return true;
		case "RedDotDangoCommonReward":
			value = ERedDotName.RedDotDangoCommonReward;
			return true;
		case "RedDotDangoLimitReward":
			value = ERedDotName.RedDotDangoLimitReward;
			return true;
		case "RedDotDangoPayShop":
			value = ERedDotName.RedDotDangoPayShop;
			return true;
		case "RedDotDangoDevelop":
			value = ERedDotName.RedDotDangoDevelop;
			return true;
		case "RedDotDangoRole":
			value = ERedDotName.RedDotDangoRole;
			return true;
		case "RedDotDangoFormation":
			value = ERedDotName.RedDotDangoFormation;
			return true;
		case "RedDotDangoFormationRole":
			value = ERedDotName.RedDotDangoFormationRole;
			return true;
		case "RedDotRacingBetsActivityReward":
			value = ERedDotName.RedDotRacingBetsActivityReward;
			return true;
		case "RedDotRacingBetsActivityInternalReward":
			value = ERedDotName.RedDotRacingBetsActivityInternalReward;
			return true;
		case "RedDotPhantomArenaLimitReward":
			value = ERedDotName.RedDotPhantomArenaLimitReward;
			return true;
		case "RedDotPhantomArenaTaskReward":
			value = ERedDotName.RedDotPhantomArenaTaskReward;
			return true;
		case "RedDotPhantomArenaShopUpdate":
			value = ERedDotName.RedDotPhantomArenaShopUpdate;
			return true;
		case "RedDotPhantomArenaCardReward":
			value = ERedDotName.RedDotPhantomArenaCardReward;
			return true;
		case "RedDotPhantomArenaBadgeReward":
			value = ERedDotName.RedDotPhantomArenaBadgeReward;
			return true;
		case "RedDotPhantomArenaLevelReward":
			value = ERedDotName.RedDotPhantomArenaLevelReward;
			return true;
		case "RedDotPhantomArenaCollect":
			value = ERedDotName.RedDotPhantomArenaCollect;
			return true;
		case "RedDotPhantomArenaRole":
			value = ERedDotName.RedDotPhantomArenaRole;
			return true;
		case "RedDotPhantomArenaGym":
			value = ERedDotName.RedDotPhantomArenaGym;
			return true;
		case "RedDotPhantomArenaActivity":
			value = ERedDotName.RedDotPhantomArenaActivity;
			return true;
		case "RedDotPhantomArenaMapUnlock":
			value = ERedDotName.RedDotPhantomArenaMapUnlock;
			return true;
		case "RedDotPhantomArenaMapUnlockDropDownItem":
			value = ERedDotName.RedDotPhantomArenaMapUnlockDropDownItem;
			return true;
		case "CumulativeShopTaskTabRedDot":
			value = ERedDotName.CumulativeShopTaskTabRedDot;
			return true;
		case "BeginnerCarnivalTaskTabRedDot":
			value = ERedDotName.BeginnerCarnivalTaskTabRedDot;
			return true;
		case "LifePointDrawChallengeRedDot":
			value = ERedDotName.LifePointDrawChallengeRedDot;
			return true;
		case "LifePointDrawGroupRedDot":
			value = ERedDotName.LifePointDrawGroupRedDot;
			return true;
		case "ActivityFunPlay":
			value = ERedDotName.ActivityFunPlay;
			return true;
		case "InfrShop":
			value = ERedDotName.InfrShop;
			return true;
		case "InfrLimitedTask":
			value = ERedDotName.InfrLimitedTask;
			return true;
		case "InfrArchive":
			value = ERedDotName.InfrArchive;
			return true;
		case "Infrastructure":
			value = ERedDotName.Infrastructure;
			return true;
		case "VillageInfrTask":
			value = ERedDotName.VillageInfrTask;
			return true;
		case "VillageInfrTree":
			value = ERedDotName.VillageInfrTree;
			return true;
		case "VillageInfr":
			value = ERedDotName.VillageInfr;
			return true;
		case "RedDotNewPlayerSupportTrialRoleEntrance":
			value = ERedDotName.RedDotNewPlayerSupportTrialRoleEntrance;
			return true;
		case "RedDotNewPlayerSupportAdventure":
			value = ERedDotName.RedDotNewPlayerSupportAdventure;
			return true;
		case "RedDotTrialRoleGroup":
			value = ERedDotName.RedDotTrialRoleGroup;
			return true;
		case "LineCrossChallengeRedDot":
			value = ERedDotName.LineCrossChallengeRedDot;
			return true;
		case "LineCrossGroupRedDot":
			value = ERedDotName.LineCrossGroupRedDot;
			return true;
		case "RedDotWeaponResonanceTab":
			value = ERedDotName.RedDotWeaponResonanceTab;
			return true;
		case "RedDotPhantomInteractUnlock":
			value = ERedDotName.RedDotPhantomInteractUnlock;
			return true;
		case "RedDotPhantomInteractEditEntry":
			value = ERedDotName.RedDotPhantomInteractEditEntry;
			return true;
		case "RedDotPhantomInteractRouletteGrid":
			value = ERedDotName.RedDotPhantomInteractRouletteGrid;
			return true;
		case "MotorcycleLevelTab":
			value = ERedDotName.MotorcycleLevelTab;
			return true;
		case "MotorcycleTechTreeTab":
			value = ERedDotName.MotorcycleTechTreeTab;
			return true;
		case "MotorcycleTreeTypeTechTab":
			value = ERedDotName.MotorcycleTreeTypeTechTab;
			return true;
		case "MotorcycleTreeTypeTechTabNew":
			value = ERedDotName.MotorcycleTreeTypeTechTabNew;
			return true;
		case "MotorcycleTreeTypeTaskTab":
			value = ERedDotName.MotorcycleTreeTypeTaskTab;
			return true;
		case "MotorcycleTaskTab":
			value = ERedDotName.MotorcycleTaskTab;
			return true;
		case "MotorcycleDiyTab":
			value = ERedDotName.MotorcycleDiyTab;
			return true;
		case "MotorcycleSceneButtonRedDot":
			value = ERedDotName.MotorcycleSceneButtonRedDot;
			return true;
		case "MotorcycleDiyFrameTab":
			value = ERedDotName.MotorcycleDiyFrameTab;
			return true;
		case "MotorcycleDiyStickerTab":
			value = ERedDotName.MotorcycleDiyStickerTab;
			return true;
		case "MotorcycleDiyStickerPartTab":
			value = ERedDotName.MotorcycleDiyStickerPartTab;
			return true;
		case "MotorcycleDiyDecorationTab":
			value = ERedDotName.MotorcycleDiyDecorationTab;
			return true;
		case "MotorcycleDiyDecorationPartTab":
			value = ERedDotName.MotorcycleDiyDecorationPartTab;
			return true;
		case "MotorcycleDiyFramePreTab":
			value = ERedDotName.MotorcycleDiyFramePreTab;
			return true;
		case "MotorcycleDiyStickerPreTab":
			value = ERedDotName.MotorcycleDiyStickerPreTab;
			return true;
		case "MotorcycleDiyStickerPrePartTab":
			value = ERedDotName.MotorcycleDiyStickerPrePartTab;
			return true;
		case "MotorcycleDiyDecorationPreTab":
			value = ERedDotName.MotorcycleDiyDecorationPreTab;
			return true;
		case "MotorcycleDiyDecorationPrePartTab":
			value = ERedDotName.MotorcycleDiyDecorationPrePartTab;
			return true;
		case "ActivityDirectTrainProEntry":
			value = ERedDotName.ActivityDirectTrainProEntry;
			return true;
		case "FeedbackReward":
			value = ERedDotName.FeedbackReward;
			return true;
		case "RedDotCyberPunkTask":
			value = ERedDotName.RedDotCyberPunkTask;
			return true;
		case "RedDotCyberPunkTaskTab":
			value = ERedDotName.RedDotCyberPunkTaskTab;
			return true;
		case "RedDotCyberPunkTrialRole":
			value = ERedDotName.RedDotCyberPunkTrialRole;
			return true;
		case "RedDotCyberPunkBoss":
			value = ERedDotName.RedDotCyberPunkBoss;
			return true;
		case "RedDotCyberPunkReward":
			value = ERedDotName.RedDotCyberPunkReward;
			return true;
		case "SpringManorGameEntrance":
			value = ERedDotName.SpringManorGameEntrance;
			return true;
		case "DrinksUnlockLevel":
			value = ERedDotName.DrinksUnlockLevel;
			return true;
		case "GuessJokerUnlockLevel":
			value = ERedDotName.GuessJokerUnlockLevel;
			return true;
		case "SpringManorAlbumReward":
			value = ERedDotName.SpringManorAlbumReward;
			return true;
		case "SpringManorBrochureReward":
			value = ERedDotName.SpringManorBrochureReward;
			return true;
		case "FurnitureEntranceRedDot":
			value = ERedDotName.FurnitureEntranceRedDot;
			return true;
		case "RhythmShipTimeLimitTask":
			value = ERedDotName.RhythmShipTimeLimitTask;
			return true;
		case "RhythmShipTask":
			value = ERedDotName.RhythmShipTask;
			return true;
		case "RhythmShipTaskTab":
			value = ERedDotName.RhythmShipTaskTab;
			return true;
		case "BossPilingReward":
			value = ERedDotName.BossPilingReward;
			return true;
		case "RedDotFlagChallengeActivityReward":
			value = ERedDotName.RedDotFlagChallengeActivityReward;
			return true;
		case "RedDotFlagChallengeActivityLevelNewlyUnlocked":
			value = ERedDotName.RedDotFlagChallengeActivityLevelNewlyUnlocked;
			return true;
		case "RedDotFlagChallengeActivityBuffNewlyUnlocked":
			value = ERedDotName.RedDotFlagChallengeActivityBuffNewlyUnlocked;
			return true;
		case "RedDotFlagChallengeActivityBuffItemNewlyUnlocked":
			value = ERedDotName.RedDotFlagChallengeActivityBuffItemNewlyUnlocked;
			return true;
		case "RedDotFlagChallengeBattleBuffNewlyUnlocked":
			value = ERedDotName.RedDotFlagChallengeBattleBuffNewlyUnlocked;
			return true;
		case "RedDotPinballRole":
			value = ERedDotName.RedDotPinballRole;
			return true;
		case "RedDotPinballRoleFunction":
			value = ERedDotName.RedDotPinballRoleFunction;
			return true;
		case "RedDotKurotatoRole":
			value = ERedDotName.RedDotKurotatoRole;
			return true;
		case "RedDotKurotatoWeaponAndProp":
			value = ERedDotName.RedDotKurotatoWeaponAndProp;
			return true;
		case "RedDotKurotatoWeapon":
			value = ERedDotName.RedDotKurotatoWeapon;
			return true;
		case "RedDotKurotatoProp":
			value = ERedDotName.RedDotKurotatoProp;
			return true;
		case "RedDotKurotatoNormalRewardBtn":
			value = ERedDotName.RedDotKurotatoNormalRewardBtn;
			return true;
		case "RedDotKurotatoLimitRewardBtn":
			value = ERedDotName.RedDotKurotatoLimitRewardBtn;
			return true;
		case "RedDotKurotatoLimitRewardTabItem":
			value = ERedDotName.RedDotKurotatoLimitRewardTabItem;
			return true;
		case "SheriffMap":
			value = ERedDotName.SheriffMap;
			return true;
		case "RedDotRoverlikeQuestRewardBtn":
			value = ERedDotName.RedDotRoverlikeQuestRewardBtn;
			return true;
		case "RedDotRoverlikeShopRewardBtn":
			value = ERedDotName.RedDotRoverlikeShopRewardBtn;
			return true;
		case "GiantMindsetEntry":
			value = ERedDotName.GiantMindsetEntry;
			return true;
		case "GiantDeliverable":
			value = ERedDotName.GiantDeliverable;
			return true;
		case "GiantAccessNew":
			value = ERedDotName.GiantAccessNew;
			return true;
		case "GiantInteract":
			value = ERedDotName.GiantInteract;
			return true;
		case "GiantCommission":
			value = ERedDotName.GiantCommission;
			return true;
		case "RedDotSolarSchoolQuest":
			value = ERedDotName.RedDotSolarSchoolQuest;
			return true;
		case "RedDotSolarSchoolQuestItem":
			value = ERedDotName.RedDotSolarSchoolQuestItem;
			return true;
		case "FunctionChronicle":
			value = ERedDotName.FunctionChronicle;
			return true;
		case "ChronicleFirstOpen":
			value = ERedDotName.ChronicleFirstOpen;
			return true;
		case "ChronicleNewZone":
			value = ERedDotName.ChronicleNewZone;
			return true;
		case "ChronicleNewZoneItem":
			value = ERedDotName.ChronicleNewZoneItem;
			return true;
		case "FunctionMainLineProgress":
			value = ERedDotName.FunctionMainLineProgress;
			return true;
		case "MechaModel":
			value = ERedDotName.MechaModel;
			return true;
		case "MechaAttributeTab":
			value = ERedDotName.MechaAttributeTab;
			return true;
		case "MechaLevelUp":
			value = ERedDotName.MechaLevelUp;
			return true;
		case "MechaDiyTab":
			value = ERedDotName.MechaDiyTab;
			return true;
		case "MechaSkillTab":
			value = ERedDotName.MechaSkillTab;
			return true;
		case "MechaSkillItem":
			value = ERedDotName.MechaSkillItem;
			return true;
		case "MechaStuntTab":
			value = ERedDotName.MechaStuntTab;
			return true;
		case "MechaFreeStunt":
			value = ERedDotName.MechaFreeStunt;
			return true;
		case "MechaFreeStuntItem":
			value = ERedDotName.MechaFreeStuntItem;
			return true;
		case "MechaDynamicStunt":
			value = ERedDotName.MechaDynamicStunt;
			return true;
		case "MechaDynamicStuntItem":
			value = ERedDotName.MechaDynamicStuntItem;
			return true;
		case "MechaSceneButton":
			value = ERedDotName.MechaSceneButton;
			return true;
		default:
			value = ERedDotName.Test;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[341]
		{
			"Test", "BattleViewMenu", "BattleViewResonanceButton", "BattleViewShopButton", "BattleViewGachaButton", "MailFilterAll", "FilterImportant", "FilterUnScanned", "RoleSystemRoleList", "RoleAttributeTab",
			"RoleAttributeTabLevelUp", "RoleAttributeTabBreakUp", "RoleSkin", "RoleChange", "FlySkinTab", "FlySkinChildTab", "HuluSkinTab", "RoleOrnamentTab", "RoleWeaponTabBreakUp", "RoleFavorTab",
			"RoleSkillTabPhantomSkill", "RoleChipTab", "RoleChipTabHole", "RoleResonanceTab", "RoleResonanceTabHole", "RedDotResonanceBtn", "RoleSelectionList", "FunctionRole", "FunctionPhantom", "FunctionFriend",
			"FunctionGacha", "FunctionTutorial", "FunctionAdventure", "FunctionCalabash", "FunctionInventory", "FunctionMail", "FunctionNotice", "FunctionPayShop", "FunctionPhantomExploreSet", "FunctionMailBind",
			"FunctionKuroStreet", "FunctionMap", "FunctionPhotograph", "PreDownload", "PreDownloadComplete", "FunctionSetting", "FunctionPhoneMsg", "FunctionWeatherCentral", "FunctionVehicle", "VehicleSwitch",
			"FunctionMotorDevelop", "FunctionMechaDevelop", "PhoneMsgChatItemRedDot", "PhoneMsgChatPartnerRedDot", "PhoneMsgChatPartnerRedDotGiftIcon", "MapAreaExplore", "MapAreaBoxReward", "MapAreaShowTabCountry", "MapAreaShowTabState", "MapAreaShowTabArea",
			"ShipTower", "ShipTowerReward", "CalabashTab", "VisionRecovery", "VisionRefine", "FriendNewApplication", "ChatRoom", "ChatView", "TutorialItemNew", "TutorialTypeNew",
			"AdventureManual", "AdventureBattleButton", "AdventureFirstAward", "AdventureFirstAwardCategory", "AdventureFirstAwardResult", "AdventureDailyActivityTab", "AdventureDailyActivityTabDaily", "AdventureDailyActivityTabWeekly", "AdventureNewSoundAreaTab", "AdventureNewSoundAreaGeneral",
			"AdventureChallengeTab", "AdventurePeriodicityTab", "InfluenceReputation", "InfluenceReward", "CookerLevel", "CookerLevelMain", "BattlePass", "BattlePassTask", "BattlePassReward", "BattlePassAlwaysTaskTab",
			"BattlePassWeekTaskTab", "BattlePassDayTaskTab", "RoleHandBook", "RoleHandBookActiveButton", "ComposeReagentProduction", "ItemHandBook", "PhantomHandBook", "Achievement", "AchievementCategory", "ActivityEntrance",
			"CommonActivityPage", "ActivityRun", "BattleViewQuestButton", "QuestViewItem", "QuestTab", "FunctionViewQuestBtn", "InventoryVirtual", "InventoryCommon", "InventoryWeapon", "InventoryPhantom",
			"InventoryCollection", "InventoryMaterial", "InventoryMission", "InventorySpecial", "InventoryCard", "TowerReward", "TowerRewardByDifficulties", "IdentifyTab", "VisionOneKeyEquip", "VisionTabRedDot",
			"VisionGridRedDot", "PayShopInstance", "PayShopTab", "CustomerService", "Introduction", "RogueSkillUnlock", "RoguelikeAchievement", "RoguelikeShop", "RoguelikeAchievementGroup", "RogueResIllustratedTokenTab",
			"RogueResIllustratedNormalTab", "RogueResIllustratedMapTab", "RogueResIllustrated", "RogueResTask", "RogueResShop", "RogueResInst", "RogueResSkillTree", "RogueResEnding", "BossRushReward", "MowingTowerReward",
			"TowerDefenseReward", "TowerDefenseInstance", "RedDotMowingRiskReward", "RedDotMowingRiskBuffAll", "FragmentMemoryReward", "FragmentMemoryEntrance", "FragmentMemoryTopic", "FragmentMemoryTopicCollectRedDot", "BattlePassPayButton", "PersonalInfo",
			"PersonalCard", "PersonalTitle", "PersonalBirthday", "PersonalImageBook", "ActivityRecallSignEntry", "ActivityRecallTask", "ActivityRegressQuestionnaire", "ActivityRegressShopDiscount", "ActivityRegressDoubleDrop", "ActivityRegressCultivate",
			"ActivityRegressConstantTask", "ActivityRegressTrialRole", "ActivityRegressBp", "ActivityRegressBpTask", "ActivityRegressBpReward", "ActivityRegressDisposableReward", "ActivityRegressRecommend", "ActivityRegressAdventure", "ActivityRegressRewardBtn", "VisionLevelUpSetting",
			"MoonChasingAllQuest", "MoonChasingMainlineTab", "MoonChasingBranchTab", "MoonChasingHandbook", "MoonChasingReward", "MoonChasingShop", "MoonChasingRewardAndShop", "MoonChasingBuilding", "MoonChasingRole", "MoonChasingDelegation",
			"ActivityCorniceMeeting", "Spring25AllLetter", "Spring25Reward", "Spring25Invite", "Spring25Enter", "FarmGoldReward", "FishingTech", "FishingRoleTechNode", "FishingRoleToggleTech", "FishingNormalTechNode",
			"FishingNormalTech", "FishingRoleTech", "InviteNewbie", "BabelTowerQuestRedDot", "BabelTowerNewLevelDifficulty", "BabelTowerNewLevel", "CiacconaProgressReward", "CiacconaEndingReward", "CiacconaSubEndingReward", "DangoMonopoly",
			"DangoMonopolyTask", "DangoMonopolyDiceNum", "DangoMonopolyRound", "Morale", "MoraleScoreBox", "MoraleFlagBox", "MoraleBuff", "MoraleAreaBuff", "TrapDefense", "TrapDefenseFixedReward",
			"TrapDefenseLimitReward", "TrapDefenseMainLevel", "TrapDefenseLevelModeLevelReachOpenTime", "TrapDefenseRougeLevel", "TrapDefenseTalentTree", "TrapDefenseDevelopBranchAll", "TrapDefenseDevelopBranchAuxiliary", "TrapDefenseDevelopBranchBuilding", "TrapDefenseRougeModeLevelReachOpenTime", "TrapDefenseRougeModeOpen",
			"TrapDefenseBdSum", "TrapDefenseBdBuffNewUnlock", "RedDotVersionCheck", "RedDotDangoCommonReward", "RedDotDangoLimitReward", "RedDotDangoPayShop", "RedDotDangoDevelop", "RedDotDangoRole", "RedDotDangoFormation", "RedDotDangoFormationRole",
			"RedDotRacingBetsActivityReward", "RedDotRacingBetsActivityInternalReward", "RedDotPhantomArenaLimitReward", "RedDotPhantomArenaTaskReward", "RedDotPhantomArenaShopUpdate", "RedDotPhantomArenaCardReward", "RedDotPhantomArenaBadgeReward", "RedDotPhantomArenaLevelReward", "RedDotPhantomArenaCollect", "RedDotPhantomArenaRole",
			"RedDotPhantomArenaGym", "RedDotPhantomArenaActivity", "RedDotPhantomArenaMapUnlock", "RedDotPhantomArenaMapUnlockDropDownItem", "CumulativeShopTaskTabRedDot", "BeginnerCarnivalTaskTabRedDot", "LifePointDrawChallengeRedDot", "LifePointDrawGroupRedDot", "ActivityFunPlay", "InfrShop",
			"InfrLimitedTask", "InfrArchive", "Infrastructure", "VillageInfrTask", "VillageInfrTree", "VillageInfr", "RedDotNewPlayerSupportTrialRoleEntrance", "RedDotNewPlayerSupportAdventure", "RedDotTrialRoleGroup", "LineCrossChallengeRedDot",
			"LineCrossGroupRedDot", "RedDotWeaponResonanceTab", "RedDotPhantomInteractUnlock", "RedDotPhantomInteractEditEntry", "RedDotPhantomInteractRouletteGrid", "MotorcycleLevelTab", "MotorcycleTechTreeTab", "MotorcycleTreeTypeTechTab", "MotorcycleTreeTypeTechTabNew", "MotorcycleTreeTypeTaskTab",
			"MotorcycleTaskTab", "MotorcycleDiyTab", "MotorcycleSceneButtonRedDot", "MotorcycleDiyFrameTab", "MotorcycleDiyStickerTab", "MotorcycleDiyStickerPartTab", "MotorcycleDiyDecorationTab", "MotorcycleDiyDecorationPartTab", "MotorcycleDiyFramePreTab", "MotorcycleDiyStickerPreTab",
			"MotorcycleDiyStickerPrePartTab", "MotorcycleDiyDecorationPreTab", "MotorcycleDiyDecorationPrePartTab", "ActivityDirectTrainProEntry", "FeedbackReward", "RedDotCyberPunkTask", "RedDotCyberPunkTaskTab", "RedDotCyberPunkTrialRole", "RedDotCyberPunkBoss", "RedDotCyberPunkReward",
			"SpringManorGameEntrance", "DrinksUnlockLevel", "GuessJokerUnlockLevel", "SpringManorAlbumReward", "SpringManorBrochureReward", "FurnitureEntranceRedDot", "RhythmShipTimeLimitTask", "RhythmShipTask", "RhythmShipTaskTab", "BossPilingReward",
			"RedDotFlagChallengeActivityReward", "RedDotFlagChallengeActivityLevelNewlyUnlocked", "RedDotFlagChallengeActivityBuffNewlyUnlocked", "RedDotFlagChallengeActivityBuffItemNewlyUnlocked", "RedDotFlagChallengeBattleBuffNewlyUnlocked", "RedDotPinballRole", "RedDotPinballRoleFunction", "RedDotKurotatoRole", "RedDotKurotatoWeaponAndProp", "RedDotKurotatoWeapon",
			"RedDotKurotatoProp", "RedDotKurotatoNormalRewardBtn", "RedDotKurotatoLimitRewardBtn", "RedDotKurotatoLimitRewardTabItem", "SheriffMap", "RedDotRoverlikeQuestRewardBtn", "RedDotRoverlikeShopRewardBtn", "GiantMindsetEntry", "GiantDeliverable", "GiantAccessNew",
			"GiantInteract", "GiantCommission", "RedDotSolarSchoolQuest", "RedDotSolarSchoolQuestItem", "FunctionChronicle", "ChronicleFirstOpen", "ChronicleNewZone", "ChronicleNewZoneItem", "FunctionMainLineProgress", "MechaModel",
			"MechaAttributeTab", "MechaLevelUp", "MechaDiyTab", "MechaSkillTab", "MechaSkillItem", "MechaStuntTab", "MechaFreeStunt", "MechaFreeStuntItem", "MechaDynamicStunt", "MechaDynamicStuntItem",
			"MechaSceneButton"
		};
	}

	public static ERedDotName[] GetValues()
	{
		return new ERedDotName[341]
		{
			ERedDotName.Test,
			ERedDotName.BattleViewMenu,
			ERedDotName.BattleViewResonanceButton,
			ERedDotName.BattleViewShopButton,
			ERedDotName.BattleViewGachaButton,
			ERedDotName.MailFilterAll,
			ERedDotName.FilterImportant,
			ERedDotName.FilterUnScanned,
			ERedDotName.RoleSystemRoleList,
			ERedDotName.RoleAttributeTab,
			ERedDotName.RoleAttributeTabLevelUp,
			ERedDotName.RoleAttributeTabBreakUp,
			ERedDotName.RoleSkin,
			ERedDotName.RoleChange,
			ERedDotName.FlySkinTab,
			ERedDotName.FlySkinChildTab,
			ERedDotName.HuluSkinTab,
			ERedDotName.RoleOrnamentTab,
			ERedDotName.RoleWeaponTabBreakUp,
			ERedDotName.RoleFavorTab,
			ERedDotName.RoleSkillTabPhantomSkill,
			ERedDotName.RoleChipTab,
			ERedDotName.RoleChipTabHole,
			ERedDotName.RoleResonanceTab,
			ERedDotName.RoleResonanceTabHole,
			ERedDotName.RedDotResonanceBtn,
			ERedDotName.RoleSelectionList,
			ERedDotName.FunctionRole,
			ERedDotName.FunctionPhantom,
			ERedDotName.FunctionFriend,
			ERedDotName.FunctionGacha,
			ERedDotName.FunctionTutorial,
			ERedDotName.FunctionAdventure,
			ERedDotName.FunctionCalabash,
			ERedDotName.FunctionInventory,
			ERedDotName.FunctionMail,
			ERedDotName.FunctionNotice,
			ERedDotName.FunctionPayShop,
			ERedDotName.FunctionPhantomExploreSet,
			ERedDotName.FunctionMailBind,
			ERedDotName.FunctionKuroStreet,
			ERedDotName.FunctionMap,
			ERedDotName.FunctionPhotograph,
			ERedDotName.PreDownload,
			ERedDotName.PreDownloadComplete,
			ERedDotName.FunctionSetting,
			ERedDotName.FunctionPhoneMsg,
			ERedDotName.FunctionWeatherCentral,
			ERedDotName.FunctionVehicle,
			ERedDotName.VehicleSwitch,
			ERedDotName.FunctionMotorDevelop,
			ERedDotName.FunctionMechaDevelop,
			ERedDotName.PhoneMsgChatItemRedDot,
			ERedDotName.PhoneMsgChatPartnerRedDot,
			ERedDotName.PhoneMsgChatPartnerRedDotGiftIcon,
			ERedDotName.MapAreaExplore,
			ERedDotName.MapAreaBoxReward,
			ERedDotName.MapAreaShowTabCountry,
			ERedDotName.MapAreaShowTabState,
			ERedDotName.MapAreaShowTabArea,
			ERedDotName.ShipTower,
			ERedDotName.ShipTowerReward,
			ERedDotName.CalabashTab,
			ERedDotName.VisionRecovery,
			ERedDotName.VisionRefine,
			ERedDotName.FriendNewApplication,
			ERedDotName.ChatRoom,
			ERedDotName.ChatView,
			ERedDotName.TutorialItemNew,
			ERedDotName.TutorialTypeNew,
			ERedDotName.AdventureManual,
			ERedDotName.AdventureBattleButton,
			ERedDotName.AdventureFirstAward,
			ERedDotName.AdventureFirstAwardCategory,
			ERedDotName.AdventureFirstAwardResult,
			ERedDotName.AdventureDailyActivityTab,
			ERedDotName.AdventureDailyActivityTabDaily,
			ERedDotName.AdventureDailyActivityTabWeekly,
			ERedDotName.AdventureNewSoundAreaTab,
			ERedDotName.AdventureNewSoundAreaGeneral,
			ERedDotName.AdventureChallengeTab,
			ERedDotName.AdventurePeriodicityTab,
			ERedDotName.InfluenceReputation,
			ERedDotName.InfluenceReward,
			ERedDotName.CookerLevel,
			ERedDotName.CookerLevelMain,
			ERedDotName.BattlePass,
			ERedDotName.BattlePassTask,
			ERedDotName.BattlePassReward,
			ERedDotName.BattlePassAlwaysTaskTab,
			ERedDotName.BattlePassWeekTaskTab,
			ERedDotName.BattlePassDayTaskTab,
			ERedDotName.RoleHandBook,
			ERedDotName.RoleHandBookActiveButton,
			ERedDotName.ComposeReagentProduction,
			ERedDotName.ItemHandBook,
			ERedDotName.PhantomHandBook,
			ERedDotName.Achievement,
			ERedDotName.AchievementCategory,
			ERedDotName.ActivityEntrance,
			ERedDotName.CommonActivityPage,
			ERedDotName.ActivityRun,
			ERedDotName.BattleViewQuestButton,
			ERedDotName.QuestViewItem,
			ERedDotName.QuestTab,
			ERedDotName.FunctionViewQuestBtn,
			ERedDotName.InventoryVirtual,
			ERedDotName.InventoryCommon,
			ERedDotName.InventoryWeapon,
			ERedDotName.InventoryPhantom,
			ERedDotName.InventoryCollection,
			ERedDotName.InventoryMaterial,
			ERedDotName.InventoryMission,
			ERedDotName.InventorySpecial,
			ERedDotName.InventoryCard,
			ERedDotName.TowerReward,
			ERedDotName.TowerRewardByDifficulties,
			ERedDotName.VisionIdentifyTab,
			ERedDotName.VisionOneKeyEquip,
			ERedDotName.VisionTabRedDot,
			ERedDotName.VisionGridRedDot,
			ERedDotName.PayShopInstance,
			ERedDotName.PayShopTab,
			ERedDotName.CustomerService,
			ERedDotName.Introduction,
			ERedDotName.RogueSkillUnlock,
			ERedDotName.RoguelikeAchievement,
			ERedDotName.RoguelikeShop,
			ERedDotName.RoguelikeAchievementGroup,
			ERedDotName.RogueResIllustratedTokenTab,
			ERedDotName.RogueResIllustratedNormalTab,
			ERedDotName.RogueResIllustratedMapTab,
			ERedDotName.RogueResIllustrated,
			ERedDotName.RogueResTask,
			ERedDotName.RogueResShop,
			ERedDotName.RogueResInst,
			ERedDotName.RogueResSkillTree,
			ERedDotName.RogueResEnding,
			ERedDotName.BossRushReward,
			ERedDotName.MowingTowerReward,
			ERedDotName.TowerDefenseReward,
			ERedDotName.TowerDefenseInstance,
			ERedDotName.RedDotMowingRiskReward,
			ERedDotName.RedDotMowingRiskBuffAll,
			ERedDotName.FragmentMemoryReward,
			ERedDotName.FragmentMemoryEntrance,
			ERedDotName.FragmentMemoryTopic,
			ERedDotName.FragmentMemoryTopicCollectRedDot,
			ERedDotName.BattlePassPayButton,
			ERedDotName.PersonalizedInfo,
			ERedDotName.PersonalCard,
			ERedDotName.PersonalTitle,
			ERedDotName.PersonalBirthday,
			ERedDotName.PersonalImageBook,
			ERedDotName.ActivityRecallSignEntry,
			ERedDotName.ActivityRecallTaskEntry,
			ERedDotName.ActivityRegressQuestionnaire,
			ERedDotName.ActivityRegressShopDiscount,
			ERedDotName.ActivityRegressDoubleDrop,
			ERedDotName.ActivityRegressCultivate,
			ERedDotName.ActivityRegressConstantTask,
			ERedDotName.ActivityRegressTrialRole,
			ERedDotName.ActivityRegressBp,
			ERedDotName.ActivityRegressBpTask,
			ERedDotName.ActivityRegressBpReward,
			ERedDotName.ActivityRegressDisposableReward,
			ERedDotName.ActivityRegressRecommend,
			ERedDotName.ActivityRegressAdventure,
			ERedDotName.ActivityRegressRewardBtn,
			ERedDotName.VisionLevelUpSetting,
			ERedDotName.MoonChasingAllQuest,
			ERedDotName.MoonChasingMainlineTab,
			ERedDotName.MoonChasingBranchTab,
			ERedDotName.MoonChasingHandbook,
			ERedDotName.MoonChasingReward,
			ERedDotName.MoonChasingShop,
			ERedDotName.MoonChasingRewardAndShop,
			ERedDotName.MoonChasingBuilding,
			ERedDotName.MoonChasingRole,
			ERedDotName.MoonChasingDelegation,
			ERedDotName.ActivityCorniceMeeting,
			ERedDotName.Spring25AllLetter,
			ERedDotName.Spring25Reward,
			ERedDotName.Spring25Invite,
			ERedDotName.Spring25Enter,
			ERedDotName.FarmGoldReward,
			ERedDotName.FishingTech,
			ERedDotName.FishingRoleTechNode,
			ERedDotName.FishingRoleToggleTech,
			ERedDotName.FishingNormalTechNode,
			ERedDotName.FishingNormalTech,
			ERedDotName.FishingRoleTech,
			ERedDotName.InviteNewbie,
			ERedDotName.BabelTowerQuestRedDot,
			ERedDotName.BabelTowerNewLevelDifficulty,
			ERedDotName.BabelTowerNewLevel,
			ERedDotName.CiacconaProgressReward,
			ERedDotName.CiacconaEndingReward,
			ERedDotName.CiacconaSubEndingReward,
			ERedDotName.DangoMonopoly,
			ERedDotName.DangoMonopolyTask,
			ERedDotName.DangoMonopolyDiceNum,
			ERedDotName.DangoMonopolyRound,
			ERedDotName.Morale,
			ERedDotName.MoraleScoreBox,
			ERedDotName.MoraleFlagBox,
			ERedDotName.MoraleBuff,
			ERedDotName.MoraleAreaBuff,
			ERedDotName.TrapDefense,
			ERedDotName.TrapDefenseFixedReward,
			ERedDotName.TrapDefenseLimitReward,
			ERedDotName.TrapDefenseMainLevel,
			ERedDotName.TrapDefenseLevelModeLevelReachOpenTime,
			ERedDotName.TrapDefenseRougeLevel,
			ERedDotName.TrapDefenseTalentTree,
			ERedDotName.TrapDefenseDevelopBranchAll,
			ERedDotName.TrapDefenseDevelopBranchAuxiliary,
			ERedDotName.TrapDefenseDevelopBranchBuilding,
			ERedDotName.TrapDefenseRougeModeLevelReachOpenTime,
			ERedDotName.TrapDefenseRougeModeOpen,
			ERedDotName.TrapDefenseBdSum,
			ERedDotName.TrapDefenseBdBuffNewUnlock,
			ERedDotName.RedDotVersionCheck,
			ERedDotName.RedDotDangoCommonReward,
			ERedDotName.RedDotDangoLimitReward,
			ERedDotName.RedDotDangoPayShop,
			ERedDotName.RedDotDangoDevelop,
			ERedDotName.RedDotDangoRole,
			ERedDotName.RedDotDangoFormation,
			ERedDotName.RedDotDangoFormationRole,
			ERedDotName.RedDotRacingBetsActivityReward,
			ERedDotName.RedDotRacingBetsActivityInternalReward,
			ERedDotName.RedDotPhantomArenaLimitReward,
			ERedDotName.RedDotPhantomArenaTaskReward,
			ERedDotName.RedDotPhantomArenaShopUpdate,
			ERedDotName.RedDotPhantomArenaCardReward,
			ERedDotName.RedDotPhantomArenaBadgeReward,
			ERedDotName.RedDotPhantomArenaLevelReward,
			ERedDotName.RedDotPhantomArenaCollect,
			ERedDotName.RedDotPhantomArenaRole,
			ERedDotName.RedDotPhantomArenaGym,
			ERedDotName.RedDotPhantomArenaActivity,
			ERedDotName.RedDotPhantomArenaMapUnlock,
			ERedDotName.RedDotPhantomArenaMapUnlockDropDownItem,
			ERedDotName.CumulativeShopTaskTabRedDot,
			ERedDotName.BeginnerCarnivalTaskTabRedDot,
			ERedDotName.LifePointDrawChallengeRedDot,
			ERedDotName.LifePointDrawGroupRedDot,
			ERedDotName.ActivityFunPlay,
			ERedDotName.InfrShop,
			ERedDotName.InfrLimitedTask,
			ERedDotName.InfrArchive,
			ERedDotName.Infrastructure,
			ERedDotName.VillageInfrTask,
			ERedDotName.VillageInfrTree,
			ERedDotName.VillageInfr,
			ERedDotName.RedDotNewPlayerSupportTrialRoleEntrance,
			ERedDotName.RedDotNewPlayerSupportAdventure,
			ERedDotName.RedDotTrialRoleGroup,
			ERedDotName.LineCrossChallengeRedDot,
			ERedDotName.LineCrossGroupRedDot,
			ERedDotName.RedDotWeaponResonanceTab,
			ERedDotName.RedDotPhantomInteractUnlock,
			ERedDotName.RedDotPhantomInteractEditEntry,
			ERedDotName.RedDotPhantomInteractRouletteGrid,
			ERedDotName.MotorcycleLevelTab,
			ERedDotName.MotorcycleTechTreeTab,
			ERedDotName.MotorcycleTreeTypeTechTab,
			ERedDotName.MotorcycleTreeTypeTechTabNew,
			ERedDotName.MotorcycleTreeTypeTaskTab,
			ERedDotName.MotorcycleTaskTab,
			ERedDotName.MotorcycleDiyTab,
			ERedDotName.MotorcycleSceneButtonRedDot,
			ERedDotName.MotorcycleDiyFrameTab,
			ERedDotName.MotorcycleDiyStickerTab,
			ERedDotName.MotorcycleDiyStickerPartTab,
			ERedDotName.MotorcycleDiyDecorationTab,
			ERedDotName.MotorcycleDiyDecorationPartTab,
			ERedDotName.MotorcycleDiyFramePreTab,
			ERedDotName.MotorcycleDiyStickerPreTab,
			ERedDotName.MotorcycleDiyStickerPrePartTab,
			ERedDotName.MotorcycleDiyDecorationPreTab,
			ERedDotName.MotorcycleDiyDecorationPrePartTab,
			ERedDotName.ActivityDirectTrainProEntry,
			ERedDotName.FeedbackReward,
			ERedDotName.RedDotCyberPunkTask,
			ERedDotName.RedDotCyberPunkTaskTab,
			ERedDotName.RedDotCyberPunkTrialRole,
			ERedDotName.RedDotCyberPunkBoss,
			ERedDotName.RedDotCyberPunkReward,
			ERedDotName.SpringManorGameEntrance,
			ERedDotName.DrinksUnlockLevel,
			ERedDotName.GuessJokerUnlockLevel,
			ERedDotName.SpringManorAlbumReward,
			ERedDotName.SpringManorBrochureReward,
			ERedDotName.FurnitureEntranceRedDot,
			ERedDotName.RhythmShipTimeLimitTask,
			ERedDotName.RhythmShipTask,
			ERedDotName.RhythmShipTaskTab,
			ERedDotName.BossPilingReward,
			ERedDotName.RedDotFlagChallengeActivityReward,
			ERedDotName.RedDotFlagChallengeActivityLevelNewlyUnlocked,
			ERedDotName.RedDotFlagChallengeActivityBuffNewlyUnlocked,
			ERedDotName.RedDotFlagChallengeActivityBuffItemNewlyUnlocked,
			ERedDotName.RedDotFlagChallengeBattleBuffNewlyUnlocked,
			ERedDotName.RedDotPinballRole,
			ERedDotName.RedDotPinballRoleFunction,
			ERedDotName.RedDotKurotatoRole,
			ERedDotName.RedDotKurotatoWeaponAndProp,
			ERedDotName.RedDotKurotatoWeapon,
			ERedDotName.RedDotKurotatoProp,
			ERedDotName.RedDotKurotatoNormalRewardBtn,
			ERedDotName.RedDotKurotatoLimitRewardBtn,
			ERedDotName.RedDotKurotatoLimitRewardTabItem,
			ERedDotName.SheriffMap,
			ERedDotName.RedDotRoverlikeQuestRewardBtn,
			ERedDotName.RedDotRoverlikeShopRewardBtn,
			ERedDotName.GiantMindsetEntry,
			ERedDotName.GiantDeliverable,
			ERedDotName.GiantAccessNew,
			ERedDotName.GiantInteract,
			ERedDotName.GiantCommission,
			ERedDotName.RedDotSolarSchoolQuest,
			ERedDotName.RedDotSolarSchoolQuestItem,
			ERedDotName.FunctionChronicle,
			ERedDotName.ChronicleFirstOpen,
			ERedDotName.ChronicleNewZone,
			ERedDotName.ChronicleNewZoneItem,
			ERedDotName.FunctionMainLineProgress,
			ERedDotName.MechaModel,
			ERedDotName.MechaAttributeTab,
			ERedDotName.MechaLevelUp,
			ERedDotName.MechaDiyTab,
			ERedDotName.MechaSkillTab,
			ERedDotName.MechaSkillItem,
			ERedDotName.MechaStuntTab,
			ERedDotName.MechaFreeStunt,
			ERedDotName.MechaFreeStuntItem,
			ERedDotName.MechaDynamicStunt,
			ERedDotName.MechaDynamicStuntItem,
			ERedDotName.MechaSceneButton
		};
	}

	public static string[] GetNames()
	{
		return new string[341]
		{
			"Test", "BattleViewMenu", "BattleViewResonanceButton", "BattleViewShopButton", "BattleViewGachaButton", "MailFilterAll", "FilterImportant", "FilterUnScanned", "RoleSystemRoleList", "RoleAttributeTab",
			"RoleAttributeTabLevelUp", "RoleAttributeTabBreakUp", "RoleSkin", "RoleChange", "FlySkinTab", "FlySkinChildTab", "HuluSkinTab", "RoleOrnamentTab", "RoleWeaponTabBreakUp", "RoleFavorTab",
			"RoleSkillTabPhantomSkill", "RoleChipTab", "RoleChipTabHole", "RoleResonanceTab", "RoleResonanceTabHole", "RedDotResonanceBtn", "RoleSelectionList", "FunctionRole", "FunctionPhantom", "FunctionFriend",
			"FunctionGacha", "FunctionTutorial", "FunctionAdventure", "FunctionCalabash", "FunctionInventory", "FunctionMail", "FunctionNotice", "FunctionPayShop", "FunctionPhantomExploreSet", "FunctionMailBind",
			"FunctionKuroStreet", "FunctionMap", "FunctionPhotograph", "PreDownload", "PreDownloadComplete", "FunctionSetting", "FunctionPhoneMsg", "FunctionWeatherCentral", "FunctionVehicle", "VehicleSwitch",
			"FunctionMotorDevelop", "FunctionMechaDevelop", "PhoneMsgChatItemRedDot", "PhoneMsgChatPartnerRedDot", "PhoneMsgChatPartnerRedDotGiftIcon", "MapAreaExplore", "MapAreaBoxReward", "MapAreaShowTabCountry", "MapAreaShowTabState", "MapAreaShowTabArea",
			"ShipTower", "ShipTowerReward", "CalabashTab", "VisionRecovery", "VisionRefine", "FriendNewApplication", "ChatRoom", "ChatView", "TutorialItemNew", "TutorialTypeNew",
			"AdventureManual", "AdventureBattleButton", "AdventureFirstAward", "AdventureFirstAwardCategory", "AdventureFirstAwardResult", "AdventureDailyActivityTab", "AdventureDailyActivityTabDaily", "AdventureDailyActivityTabWeekly", "AdventureNewSoundAreaTab", "AdventureNewSoundAreaGeneral",
			"AdventureChallengeTab", "AdventurePeriodicityTab", "InfluenceReputation", "InfluenceReward", "CookerLevel", "CookerLevelMain", "BattlePass", "BattlePassTask", "BattlePassReward", "BattlePassAlwaysTaskTab",
			"BattlePassWeekTaskTab", "BattlePassDayTaskTab", "RoleHandBook", "RoleHandBookActiveButton", "ComposeReagentProduction", "ItemHandBook", "PhantomHandBook", "Achievement", "AchievementCategory", "ActivityEntrance",
			"CommonActivityPage", "ActivityRun", "BattleViewQuestButton", "QuestViewItem", "QuestTab", "FunctionViewQuestBtn", "InventoryVirtual", "InventoryCommon", "InventoryWeapon", "InventoryPhantom",
			"InventoryCollection", "InventoryMaterial", "InventoryMission", "InventorySpecial", "InventoryCard", "TowerReward", "TowerRewardByDifficulties", "VisionIdentifyTab", "VisionOneKeyEquip", "VisionTabRedDot",
			"VisionGridRedDot", "PayShopInstance", "PayShopTab", "CustomerService", "Introduction", "RogueSkillUnlock", "RoguelikeAchievement", "RoguelikeShop", "RoguelikeAchievementGroup", "RogueResIllustratedTokenTab",
			"RogueResIllustratedNormalTab", "RogueResIllustratedMapTab", "RogueResIllustrated", "RogueResTask", "RogueResShop", "RogueResInst", "RogueResSkillTree", "RogueResEnding", "BossRushReward", "MowingTowerReward",
			"TowerDefenseReward", "TowerDefenseInstance", "RedDotMowingRiskReward", "RedDotMowingRiskBuffAll", "FragmentMemoryReward", "FragmentMemoryEntrance", "FragmentMemoryTopic", "FragmentMemoryTopicCollectRedDot", "BattlePassPayButton", "PersonalizedInfo",
			"PersonalCard", "PersonalTitle", "PersonalBirthday", "PersonalImageBook", "ActivityRecallSignEntry", "ActivityRecallTaskEntry", "ActivityRegressQuestionnaire", "ActivityRegressShopDiscount", "ActivityRegressDoubleDrop", "ActivityRegressCultivate",
			"ActivityRegressConstantTask", "ActivityRegressTrialRole", "ActivityRegressBp", "ActivityRegressBpTask", "ActivityRegressBpReward", "ActivityRegressDisposableReward", "ActivityRegressRecommend", "ActivityRegressAdventure", "ActivityRegressRewardBtn", "VisionLevelUpSetting",
			"MoonChasingAllQuest", "MoonChasingMainlineTab", "MoonChasingBranchTab", "MoonChasingHandbook", "MoonChasingReward", "MoonChasingShop", "MoonChasingRewardAndShop", "MoonChasingBuilding", "MoonChasingRole", "MoonChasingDelegation",
			"ActivityCorniceMeeting", "Spring25AllLetter", "Spring25Reward", "Spring25Invite", "Spring25Enter", "FarmGoldReward", "FishingTech", "FishingRoleTechNode", "FishingRoleToggleTech", "FishingNormalTechNode",
			"FishingNormalTech", "FishingRoleTech", "InviteNewbie", "BabelTowerQuestRedDot", "BabelTowerNewLevelDifficulty", "BabelTowerNewLevel", "CiacconaProgressReward", "CiacconaEndingReward", "CiacconaSubEndingReward", "DangoMonopoly",
			"DangoMonopolyTask", "DangoMonopolyDiceNum", "DangoMonopolyRound", "Morale", "MoraleScoreBox", "MoraleFlagBox", "MoraleBuff", "MoraleAreaBuff", "TrapDefense", "TrapDefenseFixedReward",
			"TrapDefenseLimitReward", "TrapDefenseMainLevel", "TrapDefenseLevelModeLevelReachOpenTime", "TrapDefenseRougeLevel", "TrapDefenseTalentTree", "TrapDefenseDevelopBranchAll", "TrapDefenseDevelopBranchAuxiliary", "TrapDefenseDevelopBranchBuilding", "TrapDefenseRougeModeLevelReachOpenTime", "TrapDefenseRougeModeOpen",
			"TrapDefenseBdSum", "TrapDefenseBdBuffNewUnlock", "RedDotVersionCheck", "RedDotDangoCommonReward", "RedDotDangoLimitReward", "RedDotDangoPayShop", "RedDotDangoDevelop", "RedDotDangoRole", "RedDotDangoFormation", "RedDotDangoFormationRole",
			"RedDotRacingBetsActivityReward", "RedDotRacingBetsActivityInternalReward", "RedDotPhantomArenaLimitReward", "RedDotPhantomArenaTaskReward", "RedDotPhantomArenaShopUpdate", "RedDotPhantomArenaCardReward", "RedDotPhantomArenaBadgeReward", "RedDotPhantomArenaLevelReward", "RedDotPhantomArenaCollect", "RedDotPhantomArenaRole",
			"RedDotPhantomArenaGym", "RedDotPhantomArenaActivity", "RedDotPhantomArenaMapUnlock", "RedDotPhantomArenaMapUnlockDropDownItem", "CumulativeShopTaskTabRedDot", "BeginnerCarnivalTaskTabRedDot", "LifePointDrawChallengeRedDot", "LifePointDrawGroupRedDot", "ActivityFunPlay", "InfrShop",
			"InfrLimitedTask", "InfrArchive", "Infrastructure", "VillageInfrTask", "VillageInfrTree", "VillageInfr", "RedDotNewPlayerSupportTrialRoleEntrance", "RedDotNewPlayerSupportAdventure", "RedDotTrialRoleGroup", "LineCrossChallengeRedDot",
			"LineCrossGroupRedDot", "RedDotWeaponResonanceTab", "RedDotPhantomInteractUnlock", "RedDotPhantomInteractEditEntry", "RedDotPhantomInteractRouletteGrid", "MotorcycleLevelTab", "MotorcycleTechTreeTab", "MotorcycleTreeTypeTechTab", "MotorcycleTreeTypeTechTabNew", "MotorcycleTreeTypeTaskTab",
			"MotorcycleTaskTab", "MotorcycleDiyTab", "MotorcycleSceneButtonRedDot", "MotorcycleDiyFrameTab", "MotorcycleDiyStickerTab", "MotorcycleDiyStickerPartTab", "MotorcycleDiyDecorationTab", "MotorcycleDiyDecorationPartTab", "MotorcycleDiyFramePreTab", "MotorcycleDiyStickerPreTab",
			"MotorcycleDiyStickerPrePartTab", "MotorcycleDiyDecorationPreTab", "MotorcycleDiyDecorationPrePartTab", "ActivityDirectTrainProEntry", "FeedbackReward", "RedDotCyberPunkTask", "RedDotCyberPunkTaskTab", "RedDotCyberPunkTrialRole", "RedDotCyberPunkBoss", "RedDotCyberPunkReward",
			"SpringManorGameEntrance", "DrinksUnlockLevel", "GuessJokerUnlockLevel", "SpringManorAlbumReward", "SpringManorBrochureReward", "FurnitureEntranceRedDot", "RhythmShipTimeLimitTask", "RhythmShipTask", "RhythmShipTaskTab", "BossPilingReward",
			"RedDotFlagChallengeActivityReward", "RedDotFlagChallengeActivityLevelNewlyUnlocked", "RedDotFlagChallengeActivityBuffNewlyUnlocked", "RedDotFlagChallengeActivityBuffItemNewlyUnlocked", "RedDotFlagChallengeBattleBuffNewlyUnlocked", "RedDotPinballRole", "RedDotPinballRoleFunction", "RedDotKurotatoRole", "RedDotKurotatoWeaponAndProp", "RedDotKurotatoWeapon",
			"RedDotKurotatoProp", "RedDotKurotatoNormalRewardBtn", "RedDotKurotatoLimitRewardBtn", "RedDotKurotatoLimitRewardTabItem", "SheriffMap", "RedDotRoverlikeQuestRewardBtn", "RedDotRoverlikeShopRewardBtn", "GiantMindsetEntry", "GiantDeliverable", "GiantAccessNew",
			"GiantInteract", "GiantCommission", "RedDotSolarSchoolQuest", "RedDotSolarSchoolQuestItem", "FunctionChronicle", "ChronicleFirstOpen", "ChronicleNewZone", "ChronicleNewZoneItem", "FunctionMainLineProgress", "MechaModel",
			"MechaAttributeTab", "MechaLevelUp", "MechaDiyTab", "MechaSkillTab", "MechaSkillItem", "MechaStuntTab", "MechaFreeStunt", "MechaFreeStuntItem", "MechaDynamicStunt", "MechaDynamicStuntItem",
			"MechaSceneButton"
		};
	}
}
