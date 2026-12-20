using System;
using System.Collections.Generic;
using System.Text;
using Aki.Game.RedDot.RedDots.MechaSystem;
using Aki.Game.RedDot.RedDots.VehicleSystem;
using CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;
using CSharpScript.Game.Module.Activity.ActivityContent.LineCross;
using CSharpScript.Game.Module.Sheriff;
using CSharpScript.Game.RedDot.RedDots.ComposeSystem;
using CSharpScript.Game.RedDot.RedDots.CookSystem;

[Model(0)]
public class RedDotModel : ModelBase
{
	private readonly Dictionary<ERedDotName, Tree<RedDotBase>> RedDotTreeMap = new Dictionary<ERedDotName, Tree<RedDotBase>>();

	private static RedDotModel? _Instance;

	public static RedDotModel Instance => _Instance;

	protected override bool OnInit()
	{
		Add(ERedDotName.Test, new RedDotTest());
		Add(ERedDotName.BattleViewMenu, new RedDotBattleViewMenu());
		Add(ERedDotName.BattleViewResonanceButton, new RedDotBattleViewResonanceButton());
		Add(ERedDotName.BattleViewShopButton, new RedDotBattleViewShopButton());
		Add(ERedDotName.BattleViewGachaButton, new RedDotBattleViewGachaButton());
		Add(ERedDotName.MailFilterAll, new RedDotMailBoxFilter());
		Add(ERedDotName.FilterImportant, new RedDotMailBoxImportantFilter());
		Add(ERedDotName.FilterUnScanned, new RedDotMailBoxUnScannedFilter());
		Add(ERedDotName.RoleSystemRoleList, new RedDotRoleSystemRoleList());
		Add(ERedDotName.RoleAttributeTab, new RedDotAttributeTab());
		Add(ERedDotName.RoleAttributeTabLevelUp, new RedDotRoleLevelUp());
		Add(ERedDotName.RoleSkin, new RedDotRoleSkin());
		Add(ERedDotName.RoleChange, new RedDotRoleChange());
		Add(ERedDotName.FlySkinTab, new RedDotFlySkinTab());
		Add(ERedDotName.FlySkinChildTab, new RedDotFlySkinChildTab());
		Add(ERedDotName.HuluSkinTab, new RedDotHuluSkinTab());
		Add(ERedDotName.RoleOrnamentTab, new RedDotRoleOrnamentTab());
		Add(ERedDotName.RoleAttributeTabBreakUp, new RedDotRoleBreakUp());
		Add(ERedDotName.RoleWeaponTabBreakUp, new RedDotRoleWeaponBreakUp());
		Add(ERedDotName.RoleFavorTab, new RedDotRoleFavorTab());
		Add(ERedDotName.RoleResonanceTab, new RedDotResonanceTab());
		Add(ERedDotName.FunctionRole, new RedDotFunctionRole());
		Add(ERedDotName.FunctionPhantom, new RedDotFunctionPhantom());
		Add(ERedDotName.FunctionGacha, new RedDotBattleViewGachaButton());
		Add(ERedDotName.FunctionTutorial, new RedDotFunctionTutorial());
		Add(ERedDotName.FunctionAdventure, new RedDotFunctionAdventureGuide());
		Add(ERedDotName.FunctionInventory, new RedDotFunctionInventory());
		Add(ERedDotName.FunctionMail, new RedDotFunctionMail());
		Add(ERedDotName.FunctionNotice, new RedDotFunctionNotice());
		Add(ERedDotName.FunctionPayShop, new RedDotFunctionPayShop());
		Add(ERedDotName.FunctionPhantomExploreSet, new RedDotFunctionPhantomExploreSet());
		Add(ERedDotName.FunctionPhotograph, new RedDotFunctionPhotograph());
		Add(ERedDotName.FunctionSetting, new RedDotFunctionSetting());
		Add(ERedDotName.AdventureManual, new RedDotAdventureManual());
		Add(ERedDotName.AdventureBattleButton, new RedDotAdventureBattleButtonItem());
		Add(ERedDotName.AdventureFirstAward, new RedDotAdventureFirstAward());
		Add(ERedDotName.AdventureFirstAwardCategory, new RedDotAdventureFirstAwardCategory());
		Add(ERedDotName.AdventureFirstAwardResult, new RedDotAdventureFirstAwardResult());
		Add(ERedDotName.AdventureDailyActivityTab, new RedDotAdventureDailyActivityTab());
		Add(ERedDotName.AdventureDailyActivityTabDaily, new RedDotAdventureDailyActivityTabDaily());
		Add(ERedDotName.AdventureDailyActivityTabWeekly, new RedDotAdventureDailyActivityTabWeekly());
		Add(ERedDotName.AdventureNewSoundAreaTab, new RedDotAdventureNewSoundAreaTab());
		Add(ERedDotName.AdventureChallengeTab, new RedDotAdventureChallengeTab());
		Add(ERedDotName.AdventurePeriodicityTab, new AdventurePeriodicityTab());
		Add(ERedDotName.AdventureNewSoundAreaGeneral, new RedDotAdventureNewSoundAreaGeneral());
		Add(ERedDotName.FunctionCalabash, new RedDotCalabashUpdate());
		Add(ERedDotName.CalabashTab, new RedDotCalabashTab());
		Add(ERedDotName.VisionRecovery, new RedDotVisionRecovery());
		Add(ERedDotName.VisionRefine, new RedDotVisionRefine());
		Add(ERedDotName.FunctionFriend, new RedDotFunctionFriend());
		Add(ERedDotName.FriendNewApplication, new RedDotFriendNewApplication());
		Add(ERedDotName.ChatView, new RedDotChatView());
		Add(ERedDotName.ChatRoom, new RedDotChatRoom());
		Add(ERedDotName.TutorialTypeNew, new RedDotTutorialType());
		Add(ERedDotName.RoleSelectionList, new RedDotRoleSelectionList());
		Add(ERedDotName.InfluenceReputation, new RedDotInfluenceReputation());
		Add(ERedDotName.InfluenceReward, new RedDotInfluenceReward());
		Add(ERedDotName.CookerLevel, new RedDotCookerLevel());
		Add(ERedDotName.CookerLevelMain, new RedDotCookerLevel());
		Add(ERedDotName.BattlePass, new RedDotBattlePass());
		Add(ERedDotName.BattlePassTask, new RedDotBattlePassTask());
		Add(ERedDotName.BattlePassReward, new RedDotBattlePassReward());
		Add(ERedDotName.BattlePassDayTaskTab, new RedDotBattlePassDayTaskTab());
		Add(ERedDotName.BattlePassWeekTaskTab, new RedDotBattlePassWeekTaskTab());
		Add(ERedDotName.BattlePassAlwaysTaskTab, new RedDotBattlePassAlwaysTaskTab());
		Add(ERedDotName.RoleHandBook, new RedDotRoleHandBook());
		Add(ERedDotName.ComposeReagentProduction, new RedDotComposeLevel());
		Add(ERedDotName.ItemHandBook, new RedDotItemHandBook());
		Add(ERedDotName.PhantomHandBook, new RedDotPhantomHandBook());
		Add(ERedDotName.Achievement, new RedDotAchievement());
		Add(ERedDotName.AchievementCategory, new RedDotAchievementCategory());
		Add(ERedDotName.ActivityEntrance, new RedDotActivityEntrance());
		Add(ERedDotName.CommonActivityPage, new RedDotCommonActivityPage());
		Add(ERedDotName.ActivityRun, new RedDotActivityRun());
		Add(ERedDotName.BattleViewQuestButton, new RedDotBattleViewQuestBtn());
		Add(ERedDotName.QuestViewItem, new RedDotQuestViewItem());
		Add(ERedDotName.QuestTab, new RedDotQuestViewTab());
		Add(ERedDotName.FunctionViewQuestBtn, new RedDotFunctionViewQuestBtn());
		Add(ERedDotName.InventoryVirtual, new RedDotInventoryVirtual());
		Add(ERedDotName.InventoryCommon, new RedDotInventoryCommon());
		Add(ERedDotName.InventoryWeapon, new RedDotInventoryWeapon());
		Add(ERedDotName.InventoryPhantom, new RedDotInventoryPhantom());
		Add(ERedDotName.InventoryCollection, new RedDotInventoryCollection());
		Add(ERedDotName.InventoryMaterial, new RedDotInventoryMaterial());
		Add(ERedDotName.InventoryMission, new RedDotInventoryMissionItem());
		Add(ERedDotName.InventorySpecial, new RedDotInventorySpecialItem());
		Add(ERedDotName.InventoryCard, new RedDotInventoryCard());
		Add(ERedDotName.TowerReward, new RedDotTowerReward());
		Add(ERedDotName.TowerRewardByDifficulties, new RedDotTowerRewardByDifficulties());
		Add(ERedDotName.VisionIdentifyTab, new VisionIdentifyRedDot());
		Add(ERedDotName.VisionOneKeyEquip, new VisionOneKeyEquipRedDot());
		Add(ERedDotName.VisionTabRedDot, new VisionTabRedDot());
		Add(ERedDotName.VisionGridRedDot, new VisionGridRedDot());
		Add(ERedDotName.PayShopInstance, new PayShopInstanceRedDot());
		Add(ERedDotName.PayShopTab, new PayShopTabRedDot());
		Add(ERedDotName.RogueSkillUnlock, new RedDotRoguelikeSkillCanUnlock());
		Add(ERedDotName.RoguelikeAchievement, new RedDotRoguelikeAchievement());
		Add(ERedDotName.RoguelikeShop, new RedDotRoguelikeShop());
		Add(ERedDotName.RoguelikeAchievementGroup, new RedDotRoguelikeAchievementGroup());
		Add(ERedDotName.BossRushReward, new BossRushRewardRedDot());
		Add(ERedDotName.MowingTowerReward, new MowingTowerRewardRedDot());
		Add(ERedDotName.TowerDefenseReward, new TowerDefenseRewardRedDot());
		Add(ERedDotName.TowerDefenseInstance, new TowerDefenseInstanceRedDot());
		Add(ERedDotName.RedDotMowingRiskReward, new RedDotMowingRiskReward());
		Add(ERedDotName.RedDotMowingRiskBuffAll, new RedDotMowingRiskBuffAll());
		Add(ERedDotName.CustomerService, new CustomerServerRedDot());
		Add(ERedDotName.Introduction, new IntroductionRedDot());
		Add(ERedDotName.FragmentMemoryReward, new FragmentMemoryCollectRewardRedDot());
		Add(ERedDotName.FragmentMemoryEntrance, new FragmentMemoryEntranceRedDot());
		Add(ERedDotName.FragmentMemoryTopic, new FragmentMemoryTopicRedDot());
		Add(ERedDotName.FragmentMemoryTopicCollectRedDot, new FragmentMemoryTopicCollectRedDot());
		Add(ERedDotName.BattlePassPayButton, new RedDotBattlePassPayButton());
		Add(ERedDotName.PersonalizedInfo, new PersonalizeInfoRedDot());
		Add(ERedDotName.PersonalCard, new PersonalCardRedDot());
		Add(ERedDotName.PersonalTitle, new PersonalTitleRedDot());
		Add(ERedDotName.PersonalBirthday, new PersonalBirthdayRedDot());
		Add(ERedDotName.PersonalImageBook, new PersonalImageBookRedDot());
		Add(ERedDotName.ActivityRecallSignEntry, new RedDotActivityRecallSignEntryButton());
		Add(ERedDotName.ActivityRecallTaskEntry, new RedDotActivityRecallTaskEntryButton());
		Add(ERedDotName.ActivityRegressQuestionnaire, new RedDotActivityRegressQuestionnaire());
		Add(ERedDotName.ActivityRegressShopDiscount, new RedDotActivityRegressShopDiscount());
		Add(ERedDotName.ActivityRegressDoubleDrop, new RedDotActivityRegressDoubleDrop());
		Add(ERedDotName.ActivityRegressDisposableReward, new RedDotActivityRegressDisposableReward());
		Add(ERedDotName.ActivityRegressRecommend, new RedDotActivityRegressRecommend());
		Add(ERedDotName.ActivityRegressAdventure, new RedDotActivityRegressAdventure());
		Add(ERedDotName.ActivityRegressCultivate, new RedDotActivityRegressCultivate());
		Add(ERedDotName.ActivityRegressConstantTask, new RedDotActivityRegressConstantTask());
		Add(ERedDotName.ActivityRegressTrialRole, new RedDotActivityRegressTrialRole());
		Add(ERedDotName.ActivityRegressBp, new RedDotActivityRegressBp());
		Add(ERedDotName.ActivityRegressBpTask, new RedDotActivityRegressBpTask());
		Add(ERedDotName.ActivityRegressBpReward, new RedDotActivityRegressBpReward());
		Add(ERedDotName.ActivityRegressRewardBtn, new RedDotActivityRegressRewardBtn());
		Add(ERedDotName.VisionLevelUpSetting, new VisionLevelUpSettingRedDot());
		Add(ERedDotName.MoonChasingAllQuest, new RedDotMoonChasingAllQuest());
		Add(ERedDotName.MoonChasingBranchTab, new RedDotMoonChasingBranchTab());
		Add(ERedDotName.MoonChasingMainlineTab, new RedDotMoonChasingMainlineTab());
		Add(ERedDotName.MoonChasingHandbook, new RedDotMoonChasingHandbook());
		Add(ERedDotName.MoonChasingReward, new RedDotMoonChasingReward());
		Add(ERedDotName.MoonChasingShop, new RedDotMoonChasingShop());
		Add(ERedDotName.MoonChasingRewardAndShop, new RedDotMoonChasingRewardAndShop());
		Add(ERedDotName.MoonChasingDelegation, new RedDotMoonChasingDelegation());
		Add(ERedDotName.MoonChasingRole, new RedDotMoonChasingRole());
		Add(ERedDotName.MoonChasingBuilding, new RedDotMoonChasingBuilding());
		Add(ERedDotName.Spring25AllLetter, new RedDotSpring25AllLetter());
		Add(ERedDotName.Spring25Reward, new RedDotSpring25Reward());
		Add(ERedDotName.Spring25Invite, new RedDotSpring25Invite());
		Add(ERedDotName.Spring25Enter, new RedDotSpring25Enter());
		Add(ERedDotName.ActivityCorniceMeeting, new RedDotActivityCorniceMeeting());
		Add(ERedDotName.FunctionMailBind, new RedDotFunctionMailBind());
		Add(ERedDotName.FunctionKuroStreet, new RedDotFunctionKuroStreet());
		Add(ERedDotName.ActivityDirectTrainProEntry, new RedDotDirectTrainProEntry());
		Add(ERedDotName.FunctionMap, new RedDotFunctionMap());
		Add(ERedDotName.SheriffMap, new RedDotSheriff());
		Add(ERedDotName.MapAreaExplore, new RedDotMapAreaExplore());
		Add(ERedDotName.MapAreaBoxReward, new RedDotMapAreaBoxReward());
		Add(ERedDotName.FarmGoldReward, new FarmGoldRewardRedDot());
		Add(ERedDotName.FishingTech, new FishingTechRedDot());
		Add(ERedDotName.FishingNormalTechNode, new FishingNormalTechNodeRedDot());
		Add(ERedDotName.FishingRoleTechNode, new FishingRoleTechNodeRedDot());
		Add(ERedDotName.FishingRoleToggleTech, new FishingRoleToggleTechRedDot());
		Add(ERedDotName.FishingRoleTech, new FishingTechRoleRedDot());
		Add(ERedDotName.FishingNormalTech, new FishingTechNormalRedDot());
		Add(ERedDotName.ShipTower, new RedDotShipTower());
		Add(ERedDotName.ShipTowerReward, new RedDotShipTowerReward());
		Add(ERedDotName.PreDownload, new RedDotPreDownload());
		Add(ERedDotName.PreDownloadComplete, new RedDotPreDownloadComplete());
		Add(ERedDotName.InviteNewbie, new RedDotInviteNewbie());
		Add(ERedDotName.BabelTowerQuestRedDot, new BabelTowerQuestRedDot());
		Add(ERedDotName.BabelTowerNewLevelDifficulty, new BabelTowerDifficultyRedDot());
		Add(ERedDotName.BabelTowerNewLevel, new BabelTowerLevelRedDot());
		Add(ERedDotName.CiacconaProgressReward, new RedDotCiacconaProgressReward());
		Add(ERedDotName.CiacconaEndingReward, new RedDotCiacconaEndingReward());
		Add(ERedDotName.CiacconaSubEndingReward, new RedDotCiacconaSubEndingReward());
		Add(ERedDotName.RogueResIllustratedTokenTab, new RedDotRogueResIllustratedTokenTab());
		Add(ERedDotName.RogueResIllustratedNormalTab, new RedDotRogueResIllustratedNormal());
		Add(ERedDotName.RogueResIllustratedMapTab, new RedDotRogueResIllustratedMap());
		Add(ERedDotName.RogueResIllustrated, new RedDotRogueResIllustrated());
		Add(ERedDotName.RogueResTask, new RedDotRogueResTask());
		Add(ERedDotName.RogueResShop, new RedDotRogueResShop());
		Add(ERedDotName.RogueResInst, new RedDotRogueResInst());
		Add(ERedDotName.RogueResSkillTree, new RedDotRogueResSkillTree());
		Add(ERedDotName.RogueResEnding, new RedDotRogueResEnding());
		Add(ERedDotName.DangoMonopoly, new RedDotDangoMonopoly());
		Add(ERedDotName.DangoMonopolyTask, new RedDotDangoMonopolyTask());
		Add(ERedDotName.DangoMonopolyDiceNum, new RedDotDangoMonopolyDiceNum());
		Add(ERedDotName.DangoMonopolyRound, new RedDotDangoMonopolyRound());
		Add(ERedDotName.Morale, new RedDotMorale());
		Add(ERedDotName.MoraleScoreBox, new RedDotMoraleScoreBox());
		Add(ERedDotName.MoraleFlagBox, new RedDotMoraleFlagBox());
		Add(ERedDotName.MoraleBuff, new RedDotMoraleBuff());
		Add(ERedDotName.MoraleAreaBuff, new RedDotMoraleAreaBuff());
		Add(ERedDotName.TrapDefense, new RedDotTrapDefense());
		Add(ERedDotName.TrapDefenseMainLevel, new RedDotTrapDefenseMainLevel());
		Add(ERedDotName.TrapDefenseRougeLevel, new RedDotTrapDefenseRougeLevel());
		Add(ERedDotName.TrapDefenseFixedReward, new RedDotTrapDefenseFixedReward());
		Add(ERedDotName.TrapDefenseLimitReward, new RedDotTrapDefenseLimitReward());
		Add(ERedDotName.TrapDefenseTalentTree, new RedDotTrapDefenseTalentTree());
		Add(ERedDotName.TrapDefenseDevelopBranchAll, new RedDotTrapDefenseDevelopBranchAll());
		Add(ERedDotName.TrapDefenseDevelopBranchAuxiliary, new RedDotTrapDefenseDevelopBranchAuxiliary());
		Add(ERedDotName.TrapDefenseDevelopBranchBuilding, new RedDotTrapDefenseDevelopBranchBuilding());
		Add(ERedDotName.TrapDefenseBdSum, new RedDotTrapDefenseBdSum());
		Add(ERedDotName.TrapDefenseBdBuffNewUnlock, new RedDotTrapDefenseBdBuffNewUnlock());
		Add(ERedDotName.TrapDefenseLevelModeLevelReachOpenTime, new RedDotTrapDefenseLevelModeLevelReachOpenTime());
		Add(ERedDotName.TrapDefenseRougeModeLevelReachOpenTime, new RedDotTrapDefenseRougeModeLevelReachOpenTime());
		Add(ERedDotName.TrapDefenseRougeModeOpen, new RedDotTrapDefenseRougeModeOpen());
		Add(ERedDotName.RedDotDangoCommonReward, new RedDotDangoCommonReward());
		Add(ERedDotName.RedDotDangoLimitReward, new RedDotDangoLimitReward());
		Add(ERedDotName.RedDotDangoPayShop, new RedDotDangoPayShop());
		Add(ERedDotName.RedDotDangoDevelop, new RedDotDangoDevelop());
		Add(ERedDotName.RedDotDangoRole, new RedDotDangoRole());
		Add(ERedDotName.RedDotDangoFormation, new RedDotDangoFormation());
		Add(ERedDotName.RedDotDangoFormationRole, new RedDotDangoFormationRole());
		Add(ERedDotName.RedDotVersionCheck, new RedDotVersionCheck());
		Add(ERedDotName.RedDotRacingBetsActivityReward, new RedDotRacingBetsActivityReward());
		Add(ERedDotName.RedDotRacingBetsActivityInternalReward, new RedDotRacingBetsActivityInternalReward());
		Add(ERedDotName.CumulativeShopTaskTabRedDot, new CumulativeShopTaskTabRedDot());
		Add(ERedDotName.RedDotPhantomArenaLimitReward, new RedDotPhantomArenaLimitReward());
		Add(ERedDotName.RedDotPhantomArenaTaskReward, new RedDotPhantomArenaTaskReward());
		Add(ERedDotName.RedDotPhantomArenaShopUpdate, new RedDotPhantomArenaShopUpdate());
		Add(ERedDotName.RedDotPhantomArenaCardReward, new RedDotPhantomArenaCardReward());
		Add(ERedDotName.RedDotPhantomArenaCollect, new RedDotPhantomArenaCollect());
		Add(ERedDotName.RedDotPhantomArenaRole, new RedDotPhantomArenaRole());
		Add(ERedDotName.RedDotPhantomArenaBadgeReward, new RedDotPhantomArenaBadgeReward());
		Add(ERedDotName.RedDotPhantomArenaLevelReward, new RedDotPhantomArenaLevelReward());
		Add(ERedDotName.RedDotPhantomArenaGym, new RedDotPhantomArenaGym());
		Add(ERedDotName.RedDotPhantomArenaActivity, new RedDotPhantomArenaActivity());
		Add(ERedDotName.BeginnerCarnivalTaskTabRedDot, new BeginnerCarnivalTaskTabRedDot());
		Add(ERedDotName.LifePointDrawChallengeRedDot, new LifePointDrawChallengeRedDot());
		Add(ERedDotName.LifePointDrawGroupRedDot, new LifePointDrawGroupRedDot());
		Add(ERedDotName.ActivityFunPlay, new RedDotActivityFunPlay());
		Add(ERedDotName.LineCrossChallengeRedDot, new LineCrossChallengeRedDot());
		Add(ERedDotName.LineCrossGroupRedDot, new LineCrossGroupRedDot());
		Add(ERedDotName.RedDotWeaponResonanceTab, new RedDotWeaponResonanceTab());
		Add(ERedDotName.FunctionPhoneMsg, new RedDotPhoneMsgEntrance());
		Add(ERedDotName.FunctionWeatherCentral, new RedDotWeatherCentral());
		Add(ERedDotName.FunctionVehicle, new RedDotFunctionVehicle());
		Add(ERedDotName.VehicleSwitch, new RedDotVehicleSwitch());
		Add(ERedDotName.FunctionMotorDevelop, new RedDotMotorcycleDevelop());
		Add(ERedDotName.FunctionMechaDevelop, new RedDotMechaDevelop());
		Add(ERedDotName.InfrShop, new RedDotInfrShop());
		Add(ERedDotName.InfrLimitedTask, new RedDotInfrLimitedTask());
		Add(ERedDotName.InfrArchive, new RedDotInfrArchive());
		Add(ERedDotName.Infrastructure, new RedDotInfrastructure());
		Add(ERedDotName.VillageInfrTask, new RedDotVillageInfrTask());
		Add(ERedDotName.VillageInfr, new RedDotVillageInfr());
		Add(ERedDotName.RedDotTrialRoleGroup, new RedDotTrialRoleGroup());
		Add(ERedDotName.RedDotNewPlayerSupportTrialRoleEntrance, new RedDotNewPlayerSupportTrialRoleEntrance());
		Add(ERedDotName.RedDotNewPlayerSupportAdventure, new RedDotNewPlayerSupportAdventure());
		Add(ERedDotName.PhoneMsgChatItemRedDot, new RedDotPhoneMsgChatItem());
		Add(ERedDotName.PhoneMsgChatPartnerRedDot, new RedDotPhoneMsgChatPartner());
		Add(ERedDotName.PhoneMsgChatPartnerRedDotGiftIcon, new RedDotPhoneMsgChatPartnerGiftIcon());
		Add(ERedDotName.RedDotPhantomInteractUnlock, new RedDotPhantomInteractUnlock());
		Add(ERedDotName.RedDotPhantomInteractEditEntry, new RedDotPhantomInteractEditEntry());
		Add(ERedDotName.RedDotPhantomInteractRouletteGrid, new RedDotPhantomInteractRouletteGrid());
		Add(ERedDotName.MotorcycleLevelTab, new RedDotMotorcycleLevelTab());
		Add(ERedDotName.MotorcycleTechTreeTab, new RedDotMotorcycleTechTreeTab());
		Add(ERedDotName.MotorcycleTreeTypeTechTab, new RedDotMotorcycleTreeTypeTechTab());
		Add(ERedDotName.MotorcycleTreeTypeTechTabNew, new RedDotMotorcycleTreeTypeTechTabNew());
		Add(ERedDotName.MotorcycleTreeTypeTaskTab, new RedDotMotorcycleTreeTypeTaskTab());
		Add(ERedDotName.MotorcycleTaskTab, new RedDotMotorcycleTaskTab());
		Add(ERedDotName.MotorcycleDiyTab, new RedDotMotorcycleDiyTab());
		Add(ERedDotName.MotorcycleDiyFrameTab, new RedDotMotorcycleDiyFrameTab());
		Add(ERedDotName.MotorcycleDiyStickerTab, new RedDotMotorcycleDiyStickerTab());
		Add(ERedDotName.MotorcycleDiyStickerPartTab, new RedDotMotorcycleDiyStickerPartTab());
		Add(ERedDotName.MotorcycleDiyDecorationTab, new RedDotMotorcycleDiyDecorationTab());
		Add(ERedDotName.MotorcycleDiyDecorationPartTab, new RedDotMotorcycleDiyDecorationPartTab());
		Add(ERedDotName.MotorcycleSceneButtonRedDot, new RedDotMotorcycleSceneButtonRedDot());
		Add(ERedDotName.MotorcycleDiyFramePreTab, new RedDotMotorcycleDiyFramePreTab());
		Add(ERedDotName.MotorcycleDiyStickerPreTab, new RedDotMotorcycleDiyStickerPreTab());
		Add(ERedDotName.MotorcycleDiyStickerPrePartTab, new RedDotMotorcycleDiyStickerPrePartTab());
		Add(ERedDotName.MotorcycleDiyDecorationPreTab, new RedDotMotorcycleDiyDecorationPreTab());
		Add(ERedDotName.MotorcycleDiyDecorationPrePartTab, new RedDotMotorcycleDiyDecorationPrePartTab());
		Add(ERedDotName.SpringManorGameEntrance, new RedDotSpringManorGameEntrance());
		Add(ERedDotName.DrinksUnlockLevel, new RedDotDrinksUnlockLevel());
		Add(ERedDotName.GuessJokerUnlockLevel, new RedDotGuessJokerUnlockLevel());
		Add(ERedDotName.SpringManorAlbumReward, new RedDotSpringManorAlbumReward());
		Add(ERedDotName.SpringManorBrochureReward, new RedDotSpringManorBrochureReward());
		Add(ERedDotName.RedDotFlagChallengeActivityReward, new RedDotFlagChallengeActivityReward());
		Add(ERedDotName.RedDotFlagChallengeActivityLevelNewlyUnlocked, new RedDotFlagChallengeActivityLevelNewlyUnlocked());
		Add(ERedDotName.RedDotFlagChallengeActivityBuffNewlyUnlocked, new RedDotFlagChallengeActivityBuffNewlyUnlocked());
		Add(ERedDotName.RedDotFlagChallengeActivityBuffItemNewlyUnlocked, new RedDotFlagChallengeActivityBuffItemNewlyUnlocked());
		Add(ERedDotName.RedDotFlagChallengeBattleBuffNewlyUnlocked, new RedDotFlagChallengeBattleBuffNewlyUnlocked());
		Add(ERedDotName.FurnitureEntranceRedDot, new RedDotFurnitureEntrance());
		Add(ERedDotName.RhythmShipTask, new RedDotRhythmShipTask());
		Add(ERedDotName.RhythmShipTimeLimitTask, new RedDotRhythmShipTimeLimitTask());
		Add(ERedDotName.RhythmShipTaskTab, new RedDotRhythmShipTaskTab());
		Add(ERedDotName.RedDotCyberPunkTask, new RedDotCyberPunkTask());
		Add(ERedDotName.RedDotCyberPunkTaskTab, new RedDotCyberPunkTaskTab());
		Add(ERedDotName.RedDotCyberPunkTrialRole, new RedDotCyberPunkTrialRole());
		Add(ERedDotName.RedDotCyberPunkBoss, new RedDotCyberPunkBoss());
		Add(ERedDotName.RedDotCyberPunkReward, new RedDotCyberPunkReward());
		Add(ERedDotName.BossPilingReward, new RedDotBossPilingReward());
		Add(ERedDotName.FeedbackReward, new FeedbackRedDot());
		Add(ERedDotName.RedDotPinballRole, new RedDotPinballRole());
		Add(ERedDotName.RedDotPinballRoleFunction, new RedDotPinballRoleFunction());
		Add(ERedDotName.RedDotKurotatoRole, new RedDotKurotatoRole());
		Add(ERedDotName.RedDotKurotatoWeaponAndProp, new RedDotKurotatoWeaponAndProp());
		Add(ERedDotName.RedDotKurotatoWeapon, new RedDotKurotatoWeapon());
		Add(ERedDotName.RedDotKurotatoProp, new RedDotKurotatoProp());
		Add(ERedDotName.RedDotKurotatoNormalRewardBtn, new RedDotKurotatoNormalRewardBtn());
		Add(ERedDotName.RedDotKurotatoLimitRewardBtn, new RedDotKurotatoLimitRewardBtn());
		Add(ERedDotName.RedDotKurotatoLimitRewardTabItem, new RedDotKurotatoLimitRewardTabItem());
		Add(ERedDotName.RedDotRoverlikeQuestRewardBtn, new RedDotRoverlikeQuestRewardBtn());
		Add(ERedDotName.RedDotRoverlikeShopRewardBtn, new RedDotRoverlikeShopRewardBtn());
		Add(ERedDotName.GiantMindsetEntry, new RedDotGiantMindsetEntry());
		Add(ERedDotName.GiantDeliverable, new RedDotGiantDeliverable());
		Add(ERedDotName.GiantAccessNew, new RedDotGiantAccessNew());
		Add(ERedDotName.GiantInteract, new RedDotGiantInteract());
		Add(ERedDotName.GiantCommission, new RedDotGiantCommission());
		Add(ERedDotName.RedDotSolarSchoolQuest, new RedDotSolarSchoolQuest());
		Add(ERedDotName.RedDotSolarSchoolQuestItem, new RedDotSolarSchoolQuestItem());
		Add(ERedDotName.FunctionChronicle, new RedDotFunctionChronicle());
		Add(ERedDotName.ChronicleFirstOpen, new RedDotChronicleFirstOpen());
		Add(ERedDotName.ChronicleNewZone, new RedDotChronicleNewZone());
		Add(ERedDotName.ChronicleNewZoneItem, new RedDotChronicleNewZoneItem());
		Add(ERedDotName.FunctionMainLineProgress, new RedDotMainLineProgress());
		Add(ERedDotName.MechaModel, new RedDotMechaModel());
		Add(ERedDotName.MechaAttributeTab, new RedDotMechaAttributeTab());
		Add(ERedDotName.MechaLevelUp, new RedDotMechaLevelUp());
		Add(ERedDotName.MechaDiyTab, new RedDotMechaDiyTab());
		Add(ERedDotName.MechaSkillTab, new RedDotMechaSkillTab());
		Add(ERedDotName.MechaSkillItem, new RedDotMechaSkillItem());
		Add(ERedDotName.MechaStuntTab, new RedDotMechaStuntTab());
		Add(ERedDotName.MechaFreeStunt, new RedDotMechaFreeStunt());
		Add(ERedDotName.MechaFreeStuntItem, new RedDotMechaFreeStuntItem());
		Add(ERedDotName.MechaDynamicStunt, new RedDotMechaDynamicStunt());
		Add(ERedDotName.MechaDynamicStuntItem, new RedDotMechaDynamicStuntItem());
		Add(ERedDotName.MechaSceneButton, new RedDotMechaSceneButton());
		ConstructRelationships();
		return true;
	}

	private void Add(ERedDotName name, RedDotBase redDot)
	{
		redDot.Init(name);
		TryGetRedDotTree(name, redDot);
	}

	private void ConstructRelationships()
	{
		Dictionary<ERedDotName, ERedDotName?> relativeNameMap = RedDotConfig.GetRelativeNameMap();
		foreach (var (key, val2) in RedDotTreeMap)
		{
			ERedDotName? eRedDotName2 = val2.Element.GetParentName() ?? relativeNameMap.GetValueOrDefault(key, null);
			if (eRedDotName2.HasValue && RedDotTreeMap.TryGetValue(eRedDotName2.Value, out Tree<RedDotBase> value))
			{
				value.AddChild(val2);
			}
		}
	}

	private Tree<RedDotBase> TryGetRedDotTree(ERedDotName name, RedDotBase redDot)
	{
		if (!RedDotTreeMap.TryGetValue(name, out Tree<RedDotBase> value))
		{
			value = new Tree<RedDotBase>(redDot, (Tree<RedDotBase>)null);
			RedDotTreeMap[name] = value;
		}
		return value;
	}

	public Tree<RedDotBase>? GetRedDotTree(ERedDotName name)
	{
		if (RedDotTreeMap.TryGetValue(name, out Tree<RedDotBase> value))
		{
			return value;
		}
		Log.Instance.Error((ELogModule)119, (ELogAuthor)16, "获取红点树失败，当前红点未注册！", new ReadOnlySpan<(string, object)>(("红点名称", (object)name)));
		return null;
	}

	public RedDotBase? GetRedDot(ERedDotName name)
	{
		if (RedDotTreeMap.TryGetValue(name, out Tree<RedDotBase> value))
		{
			return value.Element;
		}
		Log.Instance.Error((ELogModule)119, (ELogAuthor)16, "获取红点失败，当前红点未注册！", new ReadOnlySpan<(string, object)>(("红点名称", (object)name)));
		return null;
	}

	private void GetAllRedDot(RedDotBase redDot, HashSet<RedDotBase> outSet)
	{
		outSet.Add(redDot);
		Tree<RedDotBase> redDotTree = GetRedDotTree(redDot.Name.Value);
		if (redDotTree == null)
		{
			return;
		}
		foreach (var (redDot2, _) in redDotTree.ChildMap)
		{
			GetAllRedDot(redDot2, outSet);
		}
	}

	public void LogAllRedDotTree(ERedDotName name)
	{
		RedDotBase redDot = GetRedDot(name);
		if (redDot == null)
		{
			return;
		}
		HashSet<RedDotBase> hashSet = new HashSet<RedDotBase>();
		GetAllRedDot(redDot, hashSet);
		StringBuilder stringBuilder = new StringBuilder();
		foreach (RedDotBase item in hashSet)
		{
			stringBuilder.Append(item.ToRedDotString());
		}
		Log.Instance.Info((ELogModule)119, (ELogAuthor)10, stringBuilder.ToString(), default(ReadOnlySpan<(string, object)>));
	}

	public void LogAllRedDotState(ERedDotName name)
	{
		RedDotBase redDot = GetRedDot(name);
		if (redDot == null)
		{
			return;
		}
		HashSet<RedDotBase> hashSet = new HashSet<RedDotBase>();
		GetAllRedDot(redDot, hashSet);
		Log.Instance.Info((ELogModule)119, (ELogAuthor)70, "===========开始打印红点状态===========", new ReadOnlySpan<(string, object)>(("Name", (object)name)));
		foreach (RedDotBase item in hashSet)
		{
			item.PrintStateDebugString();
		}
		Log.Instance.Info((ELogModule)119, (ELogAuthor)70, "===========结束打印红点状态===========", new ReadOnlySpan<(string, object)>(("Name", (object)name)));
	}

	public void SwitchAllRedDot(bool bShow)
	{
		RedDotData.StateByGm = bShow;
		HashSet<RedDotBase> hashSet = new HashSet<RedDotBase>();
		foreach (Tree<RedDotBase> value in RedDotTreeMap.Values)
		{
			RedDotBase element = value.Element;
			hashSet.Add(element);
		}
		foreach (RedDotBase item in hashSet)
		{
			item.SetRedDotActiveByGm(bShow);
		}
	}

	public static RedDotModel GetOrCreateInstance()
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
		_Instance = new RedDotModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RedDotModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
