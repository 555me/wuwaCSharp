using System;

namespace CSharpScript.Game.Ui;

public readonly struct EUiTabViewName(string value) : IEquatable<EUiTabViewName>, IStaticVariableResetter
{
	private readonly string _value = value;

	public static readonly EUiTabViewName RoleAttributeTabView = new EUiTabViewName("RoleAttributeTabView");

	public static readonly EUiTabViewName RoleSkillTabView = new EUiTabViewName("RoleSkillTabView");

	public static readonly EUiTabViewName RoleResonanceTabView = new EUiTabViewName("RoleResonanceTabView");

	public static readonly EUiTabViewName RoleResonanceTabNewView = new EUiTabViewName("RoleResonanceTabNewView");

	public static readonly EUiTabViewName RolePreviewAttributeTabView = new EUiTabViewName("RolePreviewAttributeTabView");

	public static readonly EUiTabViewName RoleWeaponTabView = new EUiTabViewName("RoleWeaponTabView");

	public static readonly EUiTabViewName RolePhantomTabView = new EUiTabViewName("RolePhantomTabView");

	public static readonly EUiTabViewName RoleFavorTabView = new EUiTabViewName("RoleFavorTabView");

	public static readonly EUiTabViewName WeaponLevelUpView = new EUiTabViewName("WeaponLevelUpView");

	public static readonly EUiTabViewName WeaponBreachView = new EUiTabViewName("WeaponBreachView");

	public static readonly EUiTabViewName WeaponResonanceView = new EUiTabViewName("WeaponResonanceView");

	public static readonly EUiTabViewName PayShopGiftBagView = new EUiTabViewName("PayShopGiftBagView");

	public static readonly EUiTabViewName RogueShopTabView = new EUiTabViewName("RogueShopTabView");

	public static readonly EUiTabViewName PayShopExchangeEntryView = new EUiTabViewName("PayShopExchangeEntryView");

	public static readonly EUiTabViewName PayItemTabView = new EUiTabViewName("PayItemTabView");

	public static readonly EUiTabViewName PayPackageShopView = new EUiTabViewName("PayPackageShopView");

	public static readonly EUiTabViewName PayShopRecommendView = new EUiTabViewName("PayShopRecommendView");

	public static readonly EUiTabViewName PayShopSkinView = new EUiTabViewName("PayShopSkinView");

	public static readonly EUiTabViewName MonthCardView = new EUiTabViewName("MonthCardView");

	public static readonly EUiTabViewName WeekCardView = new EUiTabViewName("WeekCardView");

	public static readonly EUiTabViewName RoleSkinRecommendView = new EUiTabViewName("RoleSkinRecommendView");

	public static readonly EUiTabViewName MotorSkinTabView = new EUiTabViewName("MotorSkinTabView");

	public static readonly EUiTabViewName PayShopNewPlayerView = new EUiTabViewName("PayShopNewPlayerView");

	public static readonly EUiTabViewName NewPlayerWeekCardView = new EUiTabViewName("NewPlayerWeekCardView");

	public static readonly EUiTabViewName MotorSkinRecommendView = new EUiTabViewName("MotorSkinRecommendView");

	public static readonly EUiTabViewName RoleShopSkinTabView = new EUiTabViewName("RoleShopSkinTabView");

	public static readonly EUiTabViewName RoleShopOrnamentTabView = new EUiTabViewName("RoleShopOrnamentTabView");

	public static readonly EUiTabViewName ShopFlySkinTabView = new EUiTabViewName("ShopFlySkinTabView");

	public static readonly EUiTabViewName BabelTowerShopTabView = new EUiTabViewName("BabelTowerShopTabView");

	public static readonly EUiTabViewName MechaSkinTabView = new EUiTabViewName("MechaSkinTabView");

	public static readonly EUiTabViewName MechaSkinRecommendView = new EUiTabViewName("MechaSkinRecommendView");

	public static readonly EUiTabViewName RolePreviewDescribeTabView = new EUiTabViewName("RolePreviewDescribeTabView");

	public static readonly EUiTabViewName RolePreviewSkillTabView = new EUiTabViewName("RolePreviewSkillTabView");

	public static readonly EUiTabViewName RolePreviewResonanceTabView = new EUiTabViewName("RolePreviewResonanceTabView");

	public static readonly EUiTabViewName RoleSkillEmptyTabView = new EUiTabViewName("RoleSkillEmptyTabView");

	public static readonly EUiTabViewName WeaponPreviewLevelUpView = new EUiTabViewName("WeaponPreviewLevelUpView");

	public static readonly EUiTabViewName WeaponPreviewResonanceView = new EUiTabViewName("WeaponPreviewResonanceView");

	public static readonly EUiTabViewName AdventureTargetView = new EUiTabViewName("AdventureTargetView");

	public static readonly EUiTabViewName MonsterDetectView = new EUiTabViewName("MonsterDetectView");

	public static readonly EUiTabViewName DisposableChallengeView = new EUiTabViewName("DisposableChallengeView");

	public static readonly EUiTabViewName RoleTeachingView = new EUiTabViewName("RoleTeachingView");

	public static readonly EUiTabViewName NewSoundAreaView = new EUiTabViewName("NewSoundAreaView");

	public static readonly EUiTabViewName DailyActivityTabView = new EUiTabViewName("DailyActivityTabView");

	public static readonly EUiTabViewName PeriodicityChallengeView = new EUiTabViewName("PeriodicityChallengeView");

	public static readonly EUiTabViewName RoleHandBookPreviewView = new EUiTabViewName("RoleHandBookPreviewView");

	public static readonly EUiTabViewName PersonalInfoTabView = new EUiTabViewName("PersonalInfoTabView");

	public static readonly EUiTabViewName PersonalCardTabView = new EUiTabViewName("PersonalCardTabView");

	public static readonly EUiTabViewName VisionLevelUpView = new EUiTabViewName("VisionLevelUpView");

	public static readonly EUiTabViewName VisionSlotView = new EUiTabViewName("VisionSlotView");

	public static readonly EUiTabViewName VisionIdentifyView = new EUiTabViewName("VisionIdentifyView");

	public static readonly EUiTabViewName CalabashLevelUpTabView = new EUiTabViewName("CalabashLevelUpTabView");

	public static readonly EUiTabViewName CalabashCollectTabView = new EUiTabViewName("CalabashCollectTabView");

	public static readonly EUiTabViewName PhantomBattleFettersTabView = new EUiTabViewName("PhantomBattleFettersTabView");

	public static readonly EUiTabViewName VisionRecoveryTabView = new EUiTabViewName("VisionRecoveryTabView");

	public static readonly EUiTabViewName VisionRefineTabView = new EUiTabViewName("VisionRefineTabView");

	public static readonly EUiTabViewName PhantomManageConfigView = new EUiTabViewName("PhantomManageConfigView");

	public static readonly EUiTabViewName PhantomManageConfigNewView = new EUiTabViewName("PhantomManageConfigNewView");

	public static readonly EUiTabViewName RoleSkinTabView = new EUiTabViewName("RoleSkinTabView");

	public static readonly EUiTabViewName WeaponSkinTabView = new EUiTabViewName("WeaponSkinTabView");

	public static readonly EUiTabViewName FlySkinTabView = new EUiTabViewName("FlySkinTabView");

	public static readonly EUiTabViewName CalabashSkinTabView = new EUiTabViewName("CalabashSkinTabView");

	public static readonly EUiTabViewName RoleOrnamentTabView = new EUiTabViewName("RoleOrnamentTabView");

	public static readonly EUiTabViewName BattlePassRewardView = new EUiTabViewName("BattlePassRewardView");

	public static readonly EUiTabViewName BattlePassTaskView = new EUiTabViewName("BattlePassTaskView");

	public static readonly EUiTabViewName BattlePassWeaponView = new EUiTabViewName("BattlePassWeaponView");

	public static readonly EUiTabViewName BossRushBuffSelectView = new EUiTabViewName("BossRushBuffSelectView");

	public static readonly EUiTabViewName BossRushLevelDetailView = new EUiTabViewName("BossRushLevelDetailView");

	public static readonly EUiTabViewName BossRushSelectView = new EUiTabViewName("BossRushSelectView");

	public static readonly EUiTabViewName BossRushRewardView = new EUiTabViewName("BossRushRewardView");

	public static readonly EUiTabViewName RewardTargetTabView = new EUiTabViewName("RewardTargetTabView");

	public static readonly EUiTabViewName RewardShopTabView = new EUiTabViewName("RewardShopTabView");

	public static readonly EUiTabViewName DockyardSellTabView = new EUiTabViewName("DockyardSellTabView");

	public static readonly EUiTabViewName DockyardBuyTabView = new EUiTabViewName("DockyardBuyTabView");

	public static readonly EUiTabViewName FishingNormalTechView = new EUiTabViewName("FishingNormalTechView");

	public static readonly EUiTabViewName FishingRoleTechView = new EUiTabViewName("FishingRoleTechView");

	public static readonly EUiTabViewName FishingTimeLimitRewardTabView = new EUiTabViewName("FishingTimeLimitRewardTabView");

	public static readonly EUiTabViewName FishingTimeLimitShopTabView = new EUiTabViewName("FishingTimeLimitShopTabView");

	public static readonly EUiTabViewName RogueIllustratedTokenTabView = new EUiTabViewName("RogueIllustratedTokenTabView");

	public static readonly EUiTabViewName RogueIllustratedEventTabView = new EUiTabViewName("RogueIllustratedEventTabView");

	public static readonly EUiTabViewName RogueBattleMapSummaryTeamTabView = new EUiTabViewName("RogueBattleMapSummaryTeamTabView");

	public static readonly EUiTabViewName RogueBattleMapSummaryFettersTabView = new EUiTabViewName("RogueBattleMapSummaryFettersTabView");

	public static readonly EUiTabViewName RogueBattleSummaryTeamTabView = new EUiTabViewName("RogueBattleSummaryTeamTabView");

	public static readonly EUiTabViewName RogueBattleSummaryTokenTabView = new EUiTabViewName("RogueBattleSummaryTokenTabView");

	public static readonly EUiTabViewName RogueBattleMapSummaryGridEffectTabView = new EUiTabViewName("RogueBattleMapSummaryGridEffectTabView");

	public static readonly EUiTabViewName SurvivorsRoleTabView = new EUiTabViewName("SurvivorsRoleTabView");

	public static readonly EUiTabViewName SurvivorsWeaponTabView = new EUiTabViewName("SurvivorsWeaponTabView");

	public static readonly EUiTabViewName SurvivorsItemTabView = new EUiTabViewName("SurvivorsItemTabView");

	public static readonly EUiTabViewName PhantomArenaEntranceGymTabView = new EUiTabViewName("PhantomArenaEntranceLevelTabView");

	public static readonly EUiTabViewName PhantomArenaEntranceRepeatTabView = new EUiTabViewName("PhantomArenaEntranceRepeatTabView");

	public static readonly EUiTabViewName PhantomArenaCollectCardTabView = new EUiTabViewName("PhantomArenaCollectCardTabView");

	public static readonly EUiTabViewName PhantomArenaCollectCardTabViewNew = new EUiTabViewName("PhantomArenaCollectCardTabViewNew");

	public static readonly EUiTabViewName PhantomArenaCollectBadgeTabView = new EUiTabViewName("PhantomArenaCollectBadgeTabView");

	public static readonly EUiTabViewName PhantomArenaEntranceTaskTabView = new EUiTabViewName("PhantomArenaEntranceTaskTabView");

	public static readonly EUiTabViewName PhantomArenaEntranceShopTabView = new EUiTabViewName("PhantomArenaEntranceShopTabView");

	public static readonly EUiTabViewName HonamiStoryEquipTabView = new EUiTabViewName("HonamiStoryEquipTabView");

	public static readonly EUiTabViewName HonamiStoryRefineTabView = new EUiTabViewName("HonamiStoryRefineTabView");

	public static readonly EUiTabViewName AdvanceNoticeNewRoleTabView = new EUiTabViewName("AdvanceNoticeNewRoleTabView");

	public static readonly EUiTabViewName AdvanceNoticeNewJourneyTabView = new EUiTabViewName("AdvanceNoticeNewJourneyTabView");

	public static readonly EUiTabViewName AdvanceNoticeNewAreaTabView = new EUiTabViewName("AdvanceNoticeNewAreaTabView");

	public static readonly EUiTabViewName AdvanceNoticeNewSkinTabView = new EUiTabViewName("AdvanceNoticeNewSkinTabView");

	public static readonly EUiTabViewName AdvanceNoticeNewEnemyTabView = new EUiTabViewName("AdvanceNoticeNewEnemyTabView");

	public static readonly EUiTabViewName AdvanceNoticeNewActivityTabView = new EUiTabViewName("AdvanceNoticeNewActivityTabView");

	public static readonly EUiTabViewName AdvanceNoticeNewSystemOptimizeTabView = new EUiTabViewName("AdvanceNoticeNewSystemOptimizeTabView");

	public static readonly EUiTabViewName MotorcycleLevelInfoTabView = new EUiTabViewName("MotorcycleLevelInfoTabView");

	public static readonly EUiTabViewName MotorcycleTechTreeTabView = new EUiTabViewName("MotorcycleTechTreeTabView");

	public static readonly EUiTabViewName MotorcycleTaskTabView = new EUiTabViewName("MotorcycleTaskTabView");

	public static readonly EUiTabViewName MotorcycleDiyMainView = new EUiTabViewName("MotorcycleDiyMainView");

	public static readonly EUiTabViewName MotorcycleDiyFrameTabView = new EUiTabViewName("MotorcycleDiyFrameTabView");

	public static readonly EUiTabViewName MotorcycleDiyStickerTabView = new EUiTabViewName("MotorcycleDiyStickerTabView");

	public static readonly EUiTabViewName MotorcycleDiyDecorationTabView = new EUiTabViewName("MotorcycleDiyDecorationTabView");

	public static readonly EUiTabViewName MotorcycleDiyEditFrameTabView = new EUiTabViewName("MotorcycleDiyEditFrameTabView");

	public static readonly EUiTabViewName MotorcycleDiyEditStickerTabView = new EUiTabViewName("MotorcycleDiyEditStickerTabView");

	public static readonly EUiTabViewName MotorcycleDiyEditDecorationTabView = new EUiTabViewName("MotorcycleDiyEditDecorationTabView");

	public static readonly EUiTabViewName PinballRoleAttributeTabView = new EUiTabViewName("PinballRoleAttributeTabView");

	public static readonly EUiTabViewName PinballRoleWeaponTabView = new EUiTabViewName("PinballRoleWeaponTabView");

	public static readonly EUiTabViewName RegressBpTaskTabView = new EUiTabViewName("RegressBpTaskTabView");

	public static readonly EUiTabViewName RegressBpRewardTabView = new EUiTabViewName("RegressBpRewardTabView");

	public static readonly EUiTabViewName KurotatoRoleOverviewTabView = new EUiTabViewName("KurotatoRoleOverviewTabView");

	public static readonly EUiTabViewName KurotatoWeaponOverviewTabView = new EUiTabViewName("KurotatoWeaponOverviewTabView");

	public static readonly EUiTabViewName KurotatoHandBookWeaponTabView = new EUiTabViewName("KurotatoHandBookWeaponTabView");

	public static readonly EUiTabViewName KurotatoHandBookRoleTabView = new EUiTabViewName("KurotatoHandBookRoleTabView");

	public static readonly EUiTabViewName RoverlikeDetailRoleTabView = new EUiTabViewName("RoverlikeDetailRoleTabView");

	public static readonly EUiTabViewName RoverlikeDetailBlessTabView = new EUiTabViewName("RoverlikeDetailBlessTabView");

	public static readonly EUiTabViewName RoverlikeDetailEnhanceTabView = new EUiTabViewName("RoverlikeDetailEnhanceTabView");

	public static readonly EUiTabViewName RoverlikeOutsideBlessTabView = new EUiTabViewName("RoverlikeOutsideBlessTabView");

	public static readonly EUiTabViewName RoverlikeOutsideEnhanceTabView = new EUiTabViewName("RoverlikeOutsideEnhanceTabView");

	public static readonly EUiTabViewName RoverlikeOutsidePropTabView = new EUiTabViewName("RoverlikeOutsidePropTabView");

	public static readonly EUiTabViewName SheriffMainAnalysisCluePanel = new EUiTabViewName("SheriffMainAnalysisCluePanel");

	public static readonly EUiTabViewName SheriffMainSelectCluePanel = new EUiTabViewName("SheriffMainSelectCluePanel");

	public static readonly EUiTabViewName SheriffMainClueDetailPanel = new EUiTabViewName("SheriffMainClueDetailPanel");

	public static readonly EUiTabViewName SheriffMainConclusionPanel = new EUiTabViewName("SheriffMainConclusionPanel");

	public static readonly EUiTabViewName SheriffReportDetailItem = new EUiTabViewName("SheriffReportDetailItem");

	public static readonly EUiTabViewName SheriffReportRecordItem = new EUiTabViewName("SheriffReportRecordItem");

	public static readonly EUiTabViewName DangoBrawlHandBookItemTabView = new EUiTabViewName("DangoBrawlHandBookItemTabView");

	public static readonly EUiTabViewName DangoBrawlOccupationTabView = new EUiTabViewName("DangoBrawlOccupationTabView");

	public static readonly EUiTabViewName SolarSchoolInfoFriendTabView = new EUiTabViewName("SolarSchoolInfoFriendTabView");

	public static readonly EUiTabViewName SolarSchoolInfoPlayerTabView = new EUiTabViewName("SolarSchoolInfoPlayerTabView");

	public static readonly EUiTabViewName SolarSchoolGalleryEndingTabView = new EUiTabViewName("SolarSchoolGalleryEndingTabView");

	public static readonly EUiTabViewName SolarSchoolGalleryCgTabView = new EUiTabViewName("SolarSchoolGalleryCgTabView");

	public static readonly EUiTabViewName SolarSchoolGalleryOpTabView = new EUiTabViewName("SolarSchoolGalleryOpTabView");

	public static readonly EUiTabViewName MechaAttributeTabView = new EUiTabViewName("MechaAttributeTabView");

	public static readonly EUiTabViewName MechaDiyTabView = new EUiTabViewName("MechaDiyTabView");

	public static readonly EUiTabViewName MechaSkillTabView = new EUiTabViewName("MechaSkillTabView");

	public static readonly EUiTabViewName MechaStuntTabView = new EUiTabViewName("MechaStuntTabView");

	public static readonly EUiTabViewName DiceGameBpRewardView = new EUiTabViewName("DiceGameBpRewardView");

	public static readonly EUiTabViewName DiceGameTaskRewardView = new EUiTabViewName("DiceGameTaskRewardView");

	public static readonly EUiTabViewName DiceGameDiceCollectView = new EUiTabViewName("DiceGameDiceCollectView");

	public static readonly EUiTabViewName DiceGameCoreBadgeCollectView = new EUiTabViewName("DiceGameCoreBadgeCollectView");

	public static readonly EUiTabViewName DiceGameBadgeCollectView = new EUiTabViewName("DiceGameBadgeCollectView");

	public static readonly EUiTabViewName DiceGameWeatherCollectView = new EUiTabViewName("DiceGameWeatherCollectView");

	public static readonly EUiTabViewName DiceGameRuleCollectView = new EUiTabViewName("DiceGameRuleCollectView");

	public static readonly EUiTabViewName ChronicleFunFactRoleTabView = new EUiTabViewName("ChronicleFunFactRoleTabView");

	public static readonly EUiTabViewName ChronicleFunFactLevelTabView = new EUiTabViewName("ChronicleFunFactLevelTabView");

	public override string ToString()
	{
		return _value;
	}

	public bool Equals(EUiTabViewName other)
	{
		return _value == other._value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is EUiTabViewName other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EUiTabViewName left, EUiTabViewName right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EUiTabViewName left, EUiTabViewName right)
	{
		return !left.Equals(right);
	}

	public static implicit operator string(EUiTabViewName name)
	{
		return name._value;
	}

	public static explicit operator EUiTabViewName(string value)
	{
		return new EUiTabViewName(value);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
	}
}
