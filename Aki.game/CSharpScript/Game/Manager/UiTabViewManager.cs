using System;
using Aki.Game.Module.Chronicle.View;
using Aki.Game.Module.MechaSystem.View;
using CSharpScript.Game.Module.Activity.ActivityContent.BossRush;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;
using CSharpScript.Game.Module.AdventureGuide.Views;
using CSharpScript.Game.Module.Inventory.Views;
using CSharpScript.Game.Module.Kurotato.View.HandBook;
using CSharpScript.Game.Module.Kurotato.View.Overview;
using CSharpScript.Game.Module.PayShop.MotorSkinTab;
using CSharpScript.Game.Module.PermanentRogue;
using CSharpScript.Game.Module.PhantomArena.Prepare.Collect;
using CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.RoleUi.TabView;
using CSharpScript.Game.Module.Sheriff.View.Item;
using CSharpScript.Game.Module.Skin.Role.View;
using CSharpScript.Game.Module.Skin.Tab.Mecha;
using CSharpScript.Game.Module.Skin.Tab.Motor;
using CSharpScript.Game.Module.Skin.Tab.Role;
using CSharpScript.Game.Module.Skin.Tab.Weapon;
using CSharpScript.Game.Module.SolarSchool;
using CSharpScript.Game.Ui;

namespace CSharpScript.Game.Manager;

public class UiTabViewManager : Singleton
{
	private readonly (EUiTabViewName, Type, string)[] Cache = new (EUiTabViewName, Type, string)[143]
	{
		(EUiTabViewName.RoleAttributeTabView, typeof(RoleAttributeTabView), "UiTabView_RoleAttribute_Prefab"),
		(EUiTabViewName.RoleSkillTabView, typeof(RoleSkillTreeView), "UiTabView_RoleSkillTree_Prefab"),
		(EUiTabViewName.RoleWeaponTabView, typeof(RoleWeaponTabView), "UiTabView_RoleWeapon_Prefab"),
		(EUiTabViewName.RoleFavorTabView, typeof(RoleFavorTabView), "UiView_Tab_RoleDangan_Prefab"),
		(EUiTabViewName.RolePreviewAttributeTabView, typeof(RolePreviewAttributeTabView), "UiTabView_RoleAttributePreview_Prefab"),
		(EUiTabViewName.WeaponLevelUpView, typeof(WeaponLevelUpView), "UiTabView_WeaponLevelUp_Prefab"),
		(EUiTabViewName.WeaponBreachView, typeof(WeaponBreachView), "UiTabView_WeaponBreach_Prefab"),
		(EUiTabViewName.WeaponResonanceView, typeof(WeaponResonanceView), "UiTabView_WeaponResonance_Prefab"),
		(EUiTabViewName.RolePhantomTabView, typeof(RoleVisionTabView), "UiItem_VisionIMain_New"),
		(EUiTabViewName.PayShopGiftBagView, typeof(DiscountShopView), "UiItem_Exchange1"),
		(EUiTabViewName.RogueShopTabView, typeof(RogueShopTabView), "UiItem_Exchange1"),
		(EUiTabViewName.BabelTowerShopTabView, typeof(BabelTowerShopTabView), "UiItem_Exchange1"),
		(EUiTabViewName.PayItemTabView, typeof(PayShopRechargeView), "UiItem_Exchange1"),
		(EUiTabViewName.PayShopRecommendView, typeof(PayShopRecommendView), "UiItem_ExchangeSkin"),
		(EUiTabViewName.PayShopExchangeEntryView, typeof(DiscountShopView), "UiItem_Exchange1"),
		(EUiTabViewName.PayPackageShopView, typeof(PayPackageShopView), "UiItem_Exchange1"),
		(EUiTabViewName.PayShopSkinView, typeof(PayShopSkinView), "UiItem_Exchange1"),
		(EUiTabViewName.RoleShopSkinTabView, typeof(RoleShopSkinTabView), "UiItem_ShopSkinList"),
		(EUiTabViewName.RoleShopOrnamentTabView, typeof(RoleShopOrnamentTabView), "UiItem_ShopSkinList"),
		(EUiTabViewName.ShopFlySkinTabView, typeof(ShopFlySkinTabView), "UiItem_ShopSkinList"),
		(EUiTabViewName.PayShopNewPlayerView, typeof(PayShopNewPlayerView), "UiItem_Exchange1"),
		(EUiTabViewName.MechaSkinTabView, typeof(MechaSkinTabView), "UiItem_ShopMechaSkinList"),
		(EUiTabViewName.RolePreviewDescribeTabView, typeof(RolePreviewDescribeTabView), "UiTabView_RoleDescribe_Prefab"),
		(EUiTabViewName.RolePreviewSkillTabView, typeof(RolePreviewSkillTabView), "UiTabView_RoleSkill_Prefab"),
		(EUiTabViewName.RolePreviewResonanceTabView, typeof(RolePreviewResonanceTabView), "UiTabView_RoleResonance_Prefab"),
		(EUiTabViewName.MonthCardView, typeof(MonthCardView), "UiItem_MonthlyCard_Prefab"),
		(EUiTabViewName.WeekCardView, typeof(WeekCardView), "UiItem_WeeklyCardStore"),
		(EUiTabViewName.NewPlayerWeekCardView, typeof(WeekCardView), "UiItem_WeeklyCardStore"),
		(EUiTabViewName.RoleSkinRecommendView, typeof(RoleSkinRecommendView), "UiItem_ShopSkin"),
		(EUiTabViewName.MotorSkinRecommendView, typeof(MotorSkinRecommendView), "UiItem_ShopSkin"),
		(EUiTabViewName.RoleResonanceTabNewView, typeof(ResonanceChainView), "UiTabView_RoleResonance_New_Prefab"),
		(EUiTabViewName.MechaSkinRecommendView, typeof(MechaSkinRecommendView), "UiItem_ShopSkin"),
		(EUiTabViewName.RoleHandBookPreviewView, typeof(RoleHandBookPreviewView), "UiTabView_RoleDescribe_Prefab"),
		(EUiTabViewName.AdventureTargetView, typeof(AdventureTargetView), "UiView_Completion"),
		(EUiTabViewName.MonsterDetectView, typeof(MonsterDetectView), "UiView_Survey"),
		(EUiTabViewName.DisposableChallengeView, typeof(NewSoundAreaView), "UiView_NewSoundArea"),
		(EUiTabViewName.RoleTeachingView, typeof(RoleTeachingView), "UiItem_RoleTeaching"),
		(EUiTabViewName.NewSoundAreaView, typeof(NewSoundAreaView), "UiView_NewSoundArea"),
		(EUiTabViewName.DailyActivityTabView, typeof(DailyActivityView), "UiItem_Active"),
		(EUiTabViewName.PeriodicityChallengeView, typeof(PeriodicityChallengeView), "UiItem_DevelopmentPeriodPage"),
		(EUiTabViewName.VisionLevelUpView, typeof(VisionLevelUpView), "UiView_VisionLevelUp"),
		(EUiTabViewName.VisionIdentifyView, typeof(VisionIdentifyView), "UiView_VisionIdentify"),
		(EUiTabViewName.CalabashLevelUpTabView, typeof(CalabashLevelUpTabView), "UiItem_VisionUpgrade"),
		(EUiTabViewName.CalabashCollectTabView, typeof(CalabashCollectTabView), "UiItem_VisionlMap"),
		(EUiTabViewName.PhantomBattleFettersTabView, typeof(PhantomBattleFettersTabView), "UiItem_VisionFetter"),
		(EUiTabViewName.VisionRecoveryTabView, typeof(VisionRecoveryTabView), "UiView_VisionRecovery"),
		(EUiTabViewName.VisionRefineTabView, typeof(VisionRefineTabView), "UiView_VisionRefining"),
		(EUiTabViewName.PhantomManageConfigView, typeof(PhantomManageConfigView), "UiView_Inventory_EchoPlanSet_Prefab"),
		(EUiTabViewName.PhantomManageConfigNewView, typeof(PhantomManagerConfigNewView), "UiView_Inventory_EchoPlanSet_CostSet"),
		(EUiTabViewName.WeaponSkinTabView, typeof(WeaponSkinTabView), "UiItem_RoleWeaponSkin"),
		(EUiTabViewName.RoleSkinTabView, typeof(RoleSkinTabView), "UiItem_RoleSkin"),
		(EUiTabViewName.FlySkinTabView, typeof(FlySkinTabView), "UiItem_FlySkin"),
		(EUiTabViewName.CalabashSkinTabView, typeof(CalabashSkinTabView), "UiItem_RoleDataDockSkin"),
		(EUiTabViewName.RoleOrnamentTabView, typeof(RoleOrnamentTabView), "UiItem_RoleAccessoriesSkin"),
		(EUiTabViewName.BattlePassRewardView, typeof(BattlePassRewardView), "UiItem_BattlePassReward"),
		(EUiTabViewName.BattlePassTaskView, typeof(BattlePassTaskView), "UiItem_BattlePassMission"),
		(EUiTabViewName.BattlePassWeaponView, typeof(BattlePassWeaponView), "UiItem_WeaponPreview"),
		(EUiTabViewName.DiceGameBpRewardView, typeof(DiceGameBpRewardView), "UiItem_DiceReward"),
		(EUiTabViewName.DiceGameTaskRewardView, typeof(DiceGameTaskRewardView), "UiItem_DiceMissionReward"),
		(EUiTabViewName.DiceGameDiceCollectView, typeof(DiceGameDiceCollectView), "UiItem_DiceItemCollect"),
		(EUiTabViewName.DiceGameCoreBadgeCollectView, typeof(DiceGameCoreBadgeCollectView), "UiItem_DiceBadgeCollect"),
		(EUiTabViewName.DiceGameBadgeCollectView, typeof(DiceGameBadgeCollectView), "UiItem_DiceItemCollect"),
		(EUiTabViewName.DiceGameWeatherCollectView, typeof(DiceGameWeatherCollectView), "UiItem_DiceWeatherCollect"),
		(EUiTabViewName.DiceGameRuleCollectView, typeof(DiceGameRuleCollectView), "UiItem_DiceRule"),
		(EUiTabViewName.BossRushBuffSelectView, typeof(BossRushBuffSelectView), "UiItem_BossRushEntryCard"),
		(EUiTabViewName.BossRushLevelDetailView, typeof(BossRushLevelDetailView), "UiItem_BossrushLevelInfo"),
		(EUiTabViewName.BossRushSelectView, typeof(BossRushSelectView), "UiItem_BossrushSleLevel"),
		(EUiTabViewName.BossRushRewardView, typeof(BossRushRewardView), "UiItem_BossrushReward"),
		(EUiTabViewName.RewardTargetTabView, typeof(RewardTargetTabView), "UiItem_ShopMission"),
		(EUiTabViewName.RewardShopTabView, typeof(RewardShopTabView), "MoonChasing_UiItem_ShopItem"),
		(EUiTabViewName.DockyardSellTabView, typeof(DockyardSellTabView), "UiItem_ShopSell"),
		(EUiTabViewName.DockyardBuyTabView, typeof(DockyardBuyTabView), "UiItem_ShopList"),
		(EUiTabViewName.FishingNormalTechView, typeof(FishingNormalTechView), "UiItem_NavigationUpgradeSkill"),
		(EUiTabViewName.FishingRoleTechView, typeof(FishingRoleTechView), "UiItem_RoleUpgrade"),
		(EUiTabViewName.FishingTimeLimitRewardTabView, typeof(FishingTimeLimitRewardTabView), "UiItem_LimitTimeReward"),
		(EUiTabViewName.FishingTimeLimitShopTabView, typeof(FishingTimeLimitShopTabView), "UiItem_LimitTimeShop"),
		(EUiTabViewName.RogueIllustratedTokenTabView, typeof(RogueIllustratedTokenTabView), "UiItem_IllustratedTokenItem"),
		(EUiTabViewName.RogueIllustratedEventTabView, typeof(RogueIllustratedEventTabView), "UiItem_RogueHandbook"),
		(EUiTabViewName.RogueBattleMapSummaryTeamTabView, typeof(RogueBattleMapSummaryTeamTabView), "UiItem_RogueTeamView"),
		(EUiTabViewName.RogueBattleMapSummaryFettersTabView, typeof(RogueBattleMapSummaryFettersTabView), "UiItem_RogueFettersBuff"),
		(EUiTabViewName.RogueBattleSummaryTeamTabView, typeof(RogueBattleSummaryTeamTabView), "UiItem_RogueRoleInfo"),
		(EUiTabViewName.RogueBattleMapSummaryGridEffectTabView, typeof(RogueBattleMapSummaryGridEffectTabView), "UiItem_BattleAddtionView"),
		(EUiTabViewName.RogueBattleSummaryTokenTabView, typeof(RogueBattleSummaryTokenTabView), "UiItem_RogueTokenInfo"),
		(EUiTabViewName.SurvivorsRoleTabView, typeof(SurvivorsRoleTabView), "UiView_SurvivorsHandbookRole"),
		(EUiTabViewName.SurvivorsItemTabView, typeof(SurvivorsItemTabView), "UiView_SurvivorsHandbookItem"),
		(EUiTabViewName.SurvivorsWeaponTabView, typeof(SurvivorsWeaponTabView), "UiView_SurvivorsHandbookWeapon"),
		(EUiTabViewName.PhantomArenaCollectCardTabView, typeof(PhantomArenaCollectCardTabView), "UiItem_SoundRemnantArenaCollectCard"),
		(EUiTabViewName.PhantomArenaCollectCardTabViewNew, typeof(PhantomArenaCollectCardTabView), "UiItem_SoundRemnantArenaCollectCardNew"),
		(EUiTabViewName.PhantomArenaCollectBadgeTabView, typeof(PhantomArenaCollectBadgeTabView), "UiItem_SoundRemnantArenaCollectBadge"),
		(EUiTabViewName.PhantomArenaEntranceTaskTabView, typeof(PhantomArenaEntranceTaskTabView), "UiItem_SoundRemnantArenaMission"),
		(EUiTabViewName.PhantomArenaEntranceShopTabView, typeof(PhantomArenaEntranceShopTabView), "UiItem_SoundRemnantArenaShop"),
		(EUiTabViewName.HonamiStoryEquipTabView, typeof(HonamiStoryEquipTabView), "UiItem_HonamiStoryBackpack"),
		(EUiTabViewName.AdvanceNoticeNewRoleTabView, typeof(AdvanceNoticeNewRoleTabView), "UiItem_RolePreview"),
		(EUiTabViewName.AdvanceNoticeNewJourneyTabView, typeof(AdvanceNoticeNewJourneyTabView), "UiItem_JourneyPreview"),
		(EUiTabViewName.AdvanceNoticeNewAreaTabView, typeof(AdvanceNoticeNewAreaTabView), "UiItem_MapPreview"),
		(EUiTabViewName.AdvanceNoticeNewSkinTabView, typeof(AdvanceNoticeNewSkinTabView), "UiItem_BusinessPreview"),
		(EUiTabViewName.AdvanceNoticeNewEnemyTabView, typeof(AdvanceNoticeNewEnemyTabView), "UiItem_MonsterPreview"),
		(EUiTabViewName.AdvanceNoticeNewActivityTabView, typeof(AdvanceNoticeNewActivityTabView), "UiItem_ActivityPreview"),
		(EUiTabViewName.AdvanceNoticeNewSystemOptimizeTabView, typeof(AdvanceNoticeNewSystemOptimizeTabView), "UiItem_OptimizePreview"),
		(EUiTabViewName.MotorcycleLevelInfoTabView, typeof(MotorcycleLevelInfoTabView), "UiView_MotorcycleDevelopment"),
		(EUiTabViewName.MotorcycleTechTreeTabView, typeof(MotorcycleTechTreeTabView), "UiView_MotorcycleTechTree"),
		(EUiTabViewName.MotorcycleTaskTabView, typeof(MotorcycleTaskTabView), "UiView_MotorcycleTask"),
		(EUiTabViewName.MotorcycleDiyMainView, typeof(MotorcycleDiyMainView), "UiView_MotorcycleDiy"),
		(EUiTabViewName.MotorcycleDiyFrameTabView, typeof(MotorcycleDiyFrameTabView), "UiView_MotorcycleDiyFrame"),
		(EUiTabViewName.MotorcycleDiyStickerTabView, typeof(MotorcycleDiyStickerTabView), "UiView_MotorcycleDiySticker"),
		(EUiTabViewName.MotorcycleDiyDecorationTabView, typeof(MotorcycleDiyDecorationTabView), "UiView_MotorcycleDiySticker"),
		(EUiTabViewName.MotorcycleDiyEditFrameTabView, typeof(MotorcycleDiyEditFrameTabView), "UiView_MotorcycleDiyFrame"),
		(EUiTabViewName.MotorcycleDiyEditStickerTabView, typeof(MotorcycleDiyEditStickerTabView), "UiView_MotorcycleDiySticker"),
		(EUiTabViewName.MotorcycleDiyEditDecorationTabView, typeof(MotorcycleDiyEditDecorationTabView), "UiView_MotorcycleDiySticker"),
		(EUiTabViewName.MotorSkinTabView, typeof(MotorSkinTabView), "UiItem_ShopMotoList"),
		(EUiTabViewName.PinballRoleAttributeTabView, typeof(PinballRoleAttributeTabView), "UiItem_RoleAttribute"),
		(EUiTabViewName.PinballRoleWeaponTabView, typeof(PinballRoleWeaponTabView), "UiItem_WeaponAttribute"),
		(EUiTabViewName.KurotatoRoleOverviewTabView, typeof(KurotatoRoleOverviewTabView), "UiItem_KurotatoRoleOverview"),
		(EUiTabViewName.KurotatoWeaponOverviewTabView, typeof(KurotatoWeaponOverviewTabView), "UiItem_KurotatoWeaponOverview"),
		(EUiTabViewName.KurotatoHandBookRoleTabView, typeof(KurotatoHandBookRoleTabView), "UiItem_SurvivorSelectRoleOffset"),
		(EUiTabViewName.KurotatoHandBookWeaponTabView, typeof(KurotatoHandBookWeaponTabView), "UiItem_SurvivorPageProp"),
		(EUiTabViewName.RegressBpTaskTabView, typeof(RegressBpTaskTabView), "UiItem_CircumfluenceMissionList"),
		(EUiTabViewName.RegressBpRewardTabView, typeof(RegressBpRewardTabView), "UiItem_CircumfluenceCertificate"),
		(EUiTabViewName.SheriffMainAnalysisCluePanel, typeof(SheriffMainAnalysisCluePanel), "UiItem_AnalysisClue"),
		(EUiTabViewName.SheriffMainSelectCluePanel, typeof(SheriffMainSelectCluePanel), "UiItem_SelectClue"),
		(EUiTabViewName.SheriffMainClueDetailPanel, typeof(SheriffMainClueDetailPanel), "UiItem_ClueItemDetail"),
		(EUiTabViewName.SheriffMainConclusionPanel, typeof(SheriffMainConclusionPanel), "UiItem_SkyEyeConclusion"),
		(EUiTabViewName.SheriffReportDetailItem, typeof(SheriffReportDetailItem), "UiItem_SkyEyeEventDetail"),
		(EUiTabViewName.SheriffReportRecordItem, typeof(SheriffReportRecordItem), "UiItem_SkyEyeRecord"),
		(EUiTabViewName.RoverlikeDetailRoleTabView, typeof(RoverlikeDetailRoleTabView), "UiItem_Rogue36RoleInfo"),
		(EUiTabViewName.RoverlikeDetailBlessTabView, typeof(RoverlikeDetailBlessTabView), "UiItem_RugueCollect"),
		(EUiTabViewName.RoverlikeDetailEnhanceTabView, typeof(RoverlikeDetailEnhanceTabView), "UiItem_RugueCollect"),
		(EUiTabViewName.RoverlikeOutsideBlessTabView, typeof(RoverlikeOutsideBlessTabView), "UiItem_RugueOutSideCollect"),
		(EUiTabViewName.RoverlikeOutsideEnhanceTabView, typeof(RoverlikeOutsideEnhanceTabView), "UiItem_RugueOutSideCollect1"),
		(EUiTabViewName.RoverlikeOutsidePropTabView, typeof(RoverlikeOutsidePropTabView), "UiItem_RugueOutSideCollect1"),
		(EUiTabViewName.DangoBrawlHandBookItemTabView, typeof(DangoBrawlHandBookItemTabView), "UiItem_DangoBrawlItemHandBook"),
		(EUiTabViewName.DangoBrawlOccupationTabView, typeof(DangoBrawlOccupationTabView), "UiItem_DangoBrawlOccupation"),
		(EUiTabViewName.SolarSchoolInfoPlayerTabView, typeof(SolarSchoolInfoPlayerTabView), "UiItem_SolarSchoolInfoStudentID"),
		(EUiTabViewName.SolarSchoolInfoFriendTabView, typeof(SolarSchoolInfoFriendTabView), "UiItem_SolarSchoolInfoFriend"),
		(EUiTabViewName.SolarSchoolGalleryEndingTabView, typeof(SolarSchoolGalleryEndingTabView), "UiItem_SolarSchoolTujianA"),
		(EUiTabViewName.SolarSchoolGalleryCgTabView, typeof(SolarSchoolGalleryCgTabView), "UiItem_SolarSchoolTujianB"),
		(EUiTabViewName.SolarSchoolGalleryOpTabView, typeof(SolarSchoolGalleryOpTabView), "UiItem_SolarSchoolTujianC"),
		(EUiTabViewName.MechaAttributeTabView, typeof(MechaAttributeTabView), "UiItem_MechaDevelopment"),
		(EUiTabViewName.MechaDiyTabView, typeof(MechaDiyTabView), "UiItem_MechaDIY"),
		(EUiTabViewName.MechaSkillTabView, typeof(MechaSkillMainView), "UiItem_MechaDevelopmentSkillTree"),
		(EUiTabViewName.MechaStuntTabView, typeof(MechaStuntTabView), "UiItem_MechaDevelopmentStunt"),
		(EUiTabViewName.ChronicleFunFactRoleTabView, typeof(ChronicleFunFactRoleTabView), "UiItem_RecordEcology"),
		(EUiTabViewName.ChronicleFunFactLevelTabView, typeof(ChronicleFunFactLevelTabView), "UiItem_RecordEasteregg")
	};

	private static UiTabViewManager? _instance;

	public static UiTabViewManager Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new UiTabViewManager();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init()
	{
		UiTabViewStorage.Instance.AddUiTabViewBase(Cache);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		UiTabViewManager? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static UiTabViewManager()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}
