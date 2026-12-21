using System;

namespace CSharpScript.Game.LevelGamePlay;

public static class ELevelGeneralConditionExtensions
{
	public static string ToEnumString(this ELevelGeneralCondition value)
	{
		return value switch
		{
			ELevelGeneralCondition.DistanceLess => "DistanceLess", 
			ELevelGeneralCondition.SelfTagCheck => "SelfTagCheck", 
			ELevelGeneralCondition.ItemCheck => "ItemCheck", 
			ELevelGeneralCondition.CheckItemWithOperator => "CheckItemWithOperator", 
			ELevelGeneralCondition.CheckDis => "CheckDis", 
			ELevelGeneralCondition.TargetTagCheck => "TargetTagCheck", 
			ELevelGeneralCondition.CheckOnTrap => "CheckOnTrap", 
			ELevelGeneralCondition.CheckDirection => "CheckDirection", 
			ELevelGeneralCondition.QuestState => "QuestState", 
			ELevelGeneralCondition.CheckStrikeInfo => "CheckStrikeInfo", 
			ELevelGeneralCondition.CheckLevel => "CheckLevel", 
			ELevelGeneralCondition.CheckLevelOp => "CheckLevelOp", 
			ELevelGeneralCondition.CheckGuideStatus => "CheckGuideStatus", 
			ELevelGeneralCondition.CheckCharacterTag => "CheckCharacterTag", 
			ELevelGeneralCondition.CheckCharacterTagByEvent => "CheckCharacterTagByEvent", 
			ELevelGeneralCondition.CheckCharacterTagNotByEvent => "CheckCharacterTagNotByEvent", 
			ELevelGeneralCondition.CheckCharacterVehicleTagByEvent => "CheckCharacterVehicleTagByEvent", 
			ELevelGeneralCondition.CheckCharacterVehicleTagNotByEvent => "CheckCharacterVehicleTagNotByEvent", 
			ELevelGeneralCondition.DragonPoolState => "DragonPoolState", 
			ELevelGeneralCondition.SceneStepState => "SceneStepState", 
			ELevelGeneralCondition.CheckTeleportStatus => "CheckTeleportStatus", 
			ELevelGeneralCondition.RoleLevel => "RoleLevel", 
			ELevelGeneralCondition.CheckRoleLevel => "CheckRoleLevel", 
			ELevelGeneralCondition.CheckRoleOwned => "CheckRoleOwned", 
			ELevelGeneralCondition.RoleBreach => "RoleBreach", 
			ELevelGeneralCondition.SelfGameplayTagCheck => "SelfGameplayTagCheck", 
			ELevelGeneralCondition.CheckInTodTimeSpan => "CheckInTodTimeSpan", 
			ELevelGeneralCondition.CheckSceneItemTag => "CheckEntityCommonTag", 
			ELevelGeneralCondition.IsPlayer => "IsPlayer", 
			ELevelGeneralCondition.CheckEntityConfigId => "CheckEntityConfigId", 
			ELevelGeneralCondition.CheckSelfEntityCommonTag => "CheckSelfEntityCommonTag", 
			ELevelGeneralCondition.CheckInstanceEntranceUnlockStatus => "CheckInstanceEntranceUnlockStatus", 
			ELevelGeneralCondition.CheckOriginWorldLevel => "CheckOriginWorldLevel", 
			ELevelGeneralCondition.CheckCurWorldLevel => "CheckCurWorldLevel", 
			ELevelGeneralCondition.CheckCurWorldLevelOp => "CheckCurWorldLevelOp", 
			ELevelGeneralCondition.StartShootTarget => "StartShootTarget", 
			ELevelGeneralCondition.CheckInstanceState => "CheckInstanceState", 
			ELevelGeneralCondition.CheckInstanceMatchAble => "CheckInstanceMatchAble", 
			ELevelGeneralCondition.MoveStateCheck => "MoveStateCheck", 
			ELevelGeneralCondition.CheckBuff => "LevelConditionCheckBuff", 
			ELevelGeneralCondition.CheckUIState => "CheckUIState", 
			ELevelGeneralCondition.CheckUIOpen => "CheckUIOpen", 
			ELevelGeneralCondition.CheckUIOpenDone => "CheckUIOpenDone", 
			ELevelGeneralCondition.CheckUIShowDone => "CheckUIShowDone", 
			ELevelGeneralCondition.CheckInputAction => "CheckInputAction", 
			ELevelGeneralCondition.CheckClientUseSkill => "CheckClientUseSkill", 
			ELevelGeneralCondition.CheckClientUseVisionSkill => "CheckClientUseVisionSkill", 
			ELevelGeneralCondition.CheckBattleRole => "CheckBattleRole", 
			ELevelGeneralCondition.OnQteStart => "OnQteStart", 
			ELevelGeneralCondition.CheckInQte => "CheckInQte", 
			ELevelGeneralCondition.CheckEquippedPhantom => "CheckEquippedPhantom", 
			ELevelGeneralCondition.CheckEnemyBuff => "CheckEnemyBuff", 
			ELevelGeneralCondition.CheckEnemyTag => "CheckEnemyTag", 
			ELevelGeneralCondition.CheckSkillPoint => "CheckSkillPoint", 
			ELevelGeneralCondition.CheckExploreSkill => "CheckExploreSkill", 
			ELevelGeneralCondition.CheckFightEnergyBar => "CheckFightEnergyBar", 
			ELevelGeneralCondition.CheckFightEnergyBall => "CheckFightEnergyBall", 
			ELevelGeneralCondition.FunctionUnlock => "FunctionUnlock", 
			ELevelGeneralCondition.GetNewItem => "GetNewItem", 
			ELevelGeneralCondition.HarmonyQte => "HarmonyQte", 
			ELevelGeneralCondition.GetWhichRole => "GetWhichRole", 
			ELevelGeneralCondition.HpLowerThan => "HpLowerThan", 
			ELevelGeneralCondition.FightWithMonster => "FightWithMonster", 
			ELevelGeneralCondition.PawnInRange => "PawnInRange", 
			ELevelGeneralCondition.SlotOfCurrentRole => "SlotOfCurrentRole", 
			ELevelGeneralCondition.PhantomTargetLevel => "PhantomTargetLevel", 
			ELevelGeneralCondition.CheckClientQuest => "CheckClientQuest", 
			ELevelGeneralCondition.CheckClientQuestNode => "CheckClientQuestNode", 
			ELevelGeneralCondition.PhantomMaxLevel => "PhantomMaxLevel", 
			ELevelGeneralCondition.RoleTargetLevel => "RoleTargetLevel", 
			ELevelGeneralCondition.RoleSkillTargetLevel => "RoleSkillTargetLevel", 
			ELevelGeneralCondition.BattleRoleIsNot => "BattleRoleIsNot", 
			ELevelGeneralCondition.BattleRoleWeaponType => "BattleRoleWeaponType", 
			ELevelGeneralCondition.FormationAnyRoleDead => "FormationAnyRoleDead", 
			ELevelGeneralCondition.ComboTeachingState => "ComboTeachingState", 
			ELevelGeneralCondition.OnViewClose => "OnViewClose", 
			ELevelGeneralCondition.OnPlayerUseSkill => "OnPlayerUseSkill", 
			ELevelGeneralCondition.OnSkillButtonDataRefresh => "OnSkillButtonDataRefresh", 
			ELevelGeneralCondition.FinishGuideStepByEvent => "FinishGuideStepByEvent", 
			ELevelGeneralCondition.PlayerRevive => "PlayerRevive", 
			ELevelGeneralCondition.CheckTeamRoleCouldLevelUp => "CheckTeamRoleCouldLevelUp", 
			ELevelGeneralCondition.CheckTeamWeaponCouldLevelUp => "CheckTeamWeaponCouldLevelUp", 
			ELevelGeneralCondition.ClientCalabashLevel => "ClientCalabashLevel", 
			ELevelGeneralCondition.TeamRoleLevel => "TeamRoleLevel", 
			ELevelGeneralCondition.TeamWeaponLevel => "TeamWeaponLevel", 
			ELevelGeneralCondition.TeamCouldEquipPhantom => "TeamCouldEquipPhantom", 
			ELevelGeneralCondition.CheckAnyPhantomCouldUpdate => "CheckAnyPhantomCouldUpdate", 
			ELevelGeneralCondition.CheckAnyRoleFullPhantom => "CheckAnyRoleFullPhantom", 
			ELevelGeneralCondition.CheckRolePhantomNum => "CheckRolePhantomNum", 
			ELevelGeneralCondition.CheckItemCountByType => "CheckItemCountByType", 
			ELevelGeneralCondition.CheckRouletteEquipItemId => "CheckRouletteEquipItemId", 
			ELevelGeneralCondition.CheckVisionIntensifyTabOpen => "CheckVisionIntensifyTabOpen", 
			ELevelGeneralCondition.CheckAccountSettingOpen => "CheckAccountSettingOpen", 
			ELevelGeneralCondition.CheckOnTreasureBoxOpen => "CheckOnTreasureBoxOpen", 
			ELevelGeneralCondition.CheckWeaponCount => "CheckWeaponCount", 
			ELevelGeneralCondition.CheckOnCostInsufficient => "CheckOnCostInsufficient", 
			ELevelGeneralCondition.CheckRangeByPbDataId => "CheckRangeByPbDataId", 
			ELevelGeneralCondition.CheckDungeonId => "CheckDungeonId", 
			ELevelGeneralCondition.CheckRogueTerm => "CheckRogueTerm", 
			ELevelGeneralCondition.CheckTeleportTypeUnlock => "CheckTeleportTypeUnlock", 
			ELevelGeneralCondition.CheckTypeItemPickUp => "CheckTypeItemPickUp", 
			ELevelGeneralCondition.CheckDungeonFinished => "CheckDungeonFinished", 
			ELevelGeneralCondition.CheckRogueCanUnlockSkill => "CheckRogueCanUnlockSkill", 
			ELevelGeneralCondition.CheckPositionRolePhantomSkillEquip => "CheckPositionRolePhantomSkillEquip", 
			ELevelGeneralCondition.CheckHasFirstPhantomAtPosition => "CheckHasFirstPhantomAtPosition", 
			ELevelGeneralCondition.CheckWorldMapSecondaryUiOpened => "CheckWorldMapSecondaryUiOpened", 
			ELevelGeneralCondition.CheckHasUnlockAffixInBossRush => "CheckHasUnlockAffixInBossRush", 
			ELevelGeneralCondition.OnChangeBossRushBuff => "OnChangeBossRushBuff", 
			ELevelGeneralCondition.RoguelikeHasSelectEntryAndShow => "RoguelikeHasSelectEntryAndShow", 
			ELevelGeneralCondition.CheckActivityOpen => "CheckActivityOpen", 
			ELevelGeneralCondition.CheckHasSkinInRoleSkinSubView => "CheckHasSkinInRoleSkinSubView", 
			ELevelGeneralCondition.OnTakingPhoto => "OnTakingPhoto", 
			ELevelGeneralCondition.HasNotInvitedRoleInSpring25 => "HasNotInvitedRoleInSpring25", 
			ELevelGeneralCondition.CheckMapFocusByQuestId => "CheckMapFocusByQuestId", 
			ELevelGeneralCondition.OnWorldMapGravityBtnShow => "OnWorldMapGravityBtnShow", 
			ELevelGeneralCondition.PickupInTowerDefenceBattle => "PickupInTowerDefenceBattle", 
			ELevelGeneralCondition.CheckOnSelectMenuMainType => "CheckOnSelectMenuMainType", 
			ELevelGeneralCondition.OnShowPhantomInFormation => "OnShowPhantomInFormation", 
			ELevelGeneralCondition.ForMoonChasingCheckTargetBuiltCount => "ForMoonChasingCheckTargetBuiltCount", 
			ELevelGeneralCondition.ForMoonChasingCheckHasCanLevelUpBuilding => "ForMoonChasingCheckHasCanLevelUpBuilding", 
			ELevelGeneralCondition.ForMoonChasingCheckNeedBranch => "ForMoonChasingCheckNeedBranch", 
			ELevelGeneralCondition.ForMoonChasingCheckHasNotFinishedTask => "ForMoonChasingCheckHasNotFinishedTask", 
			ELevelGeneralCondition.ForMoonChasingCheckTaskState => "ForMoonChasingCheckTaskState", 
			ELevelGeneralCondition.ForMoonChasingCheckMainlineTaskDone => "ForMoonChasingCheckMainlineTaskDone", 
			ELevelGeneralCondition.ForMoonChasingOpenInteractive => "ForMoonChasingOpenInteractive", 
			ELevelGeneralCondition.CheckPureModeWhenBattleViewActive => "CheckPureModeWhenBattleViewActive", 
			ELevelGeneralCondition.OnActivitySubViewDone => "OnActivitySubViewDone", 
			ELevelGeneralCondition.CheckLockEnemyMode => "CheckLockEnemyMode", 
			ELevelGeneralCondition.CheckIsShowProgressBarInMapExploreDetailView => "CheckIsShowProgressBarInMapExploreDetailView", 
			ELevelGeneralCondition.CheckIsMulti => "CheckIsMulti", 
			ELevelGeneralCondition.CheckFishingRoleTechViewOpen => "CheckFishingRoleTechViewOpen", 
			ELevelGeneralCondition.CheckFishingDockyardItemTipsShown => "CheckFishingDockyardItemTipsShown", 
			ELevelGeneralCondition.CheckShipTowerTeamOpen => "CheckShipTowerTeamOpen", 
			ELevelGeneralCondition.CheckDockyardWareHouseHasItem => "CheckDockyardWareHouseHasItem", 
			ELevelGeneralCondition.CheckFishingQteBtnHitValidArea => "CheckFishingQteBtnHitValidArea", 
			ELevelGeneralCondition.OnFishingQteScoreReachedMaximum => "OnFishingQteScoreReachedMaximum", 
			ELevelGeneralCondition.CheckFishingTechUnlock => "CheckFishingTechUnlock", 
			ELevelGeneralCondition.OnFishingBackpackBtnStateChange => "OnFishingBackpackBtnStateChange", 
			ELevelGeneralCondition.CheckFishingEntrustState => "CheckFishingEntrustState", 
			ELevelGeneralCondition.CheckFishingWareHouseItemListLength => "CheckFishingWareHouseItemListLength", 
			ELevelGeneralCondition.CheckCurFishingEntrustAvailablePeriod => "CheckCurFishingEntrustAvailablePeriod", 
			ELevelGeneralCondition.OnTreasureCompassUnitShow => "OnTreasureCompassUnitShow", 
			ELevelGeneralCondition.OnFishingBackpackQuickSellToggleShow => "OnFishingBackpackQuickSellToggleShow", 
			ELevelGeneralCondition.HideSettingInCloudGame => "HideSettingInCloudGame", 
			ELevelGeneralCondition.OnPlayerTitleUnlock => "OnPlayerTitleUnlock", 
			ELevelGeneralCondition.CheckDangoMonopolyHasFinishedRound => "CheckDangoMonopolyHasFinishedRound", 
			ELevelGeneralCondition.OnDangoMonopolyMoveStop => "OnDangoMonopolyMoveStop", 
			ELevelGeneralCondition.OnDangoMonopolyViewShowProcessEnd => "OnDangoMonopolyViewShowProcessEnd", 
			ELevelGeneralCondition.OnDangoAbyssPluginRoleSelect => "OnDangoAbyssPluginRoleSelect", 
			ELevelGeneralCondition.CheckDangoMatchState => "CheckDangoMatchState", 
			ELevelGeneralCondition.CheckDangoMatchPlayerNumType => "CheckDangoMatchPlayerNumType", 
			ELevelGeneralCondition.OnEnterDangoMatchView => "OnEnterDangoMatchView", 
			ELevelGeneralCondition.OnDangoMonopolyViewStart => "OnDangoMonopolyViewStart", 
			ELevelGeneralCondition.OnCiacconaAvgInspirationChoiceShow => "OnCiacconaAvgInspirationChoiceShow", 
			ELevelGeneralCondition.OnCiacconaChapterFirstStart => "OnCiacconaChapterFirstStart", 
			ELevelGeneralCondition.OnCiacconaChapterRestart => "OnCiacconaChapterRestart", 
			ELevelGeneralCondition.OnMovieRogueInfoRefreshWithMultipleEnds => "OnMovieRogueInfoRefreshWithMultipleEnds", 
			ELevelGeneralCondition.CheckMovieRogueFinishedEndingCount => "CheckMovieRogueFinishedEndingCount", 
			ELevelGeneralCondition.OnDangoAbyssEnterWithTeamExploreBtn => "OnDangoAbyssEnterWithTeamExploreBtn", 
			ELevelGeneralCondition.OnDangoAbyssEquipPluginWithValidChange => "OnDangoAbyssEquipPluginWithValidChange", 
			ELevelGeneralCondition.OnDangoAbyssEquipPluginWithInvalid => "OnDangoAbyssEquipPluginWithInvalid", 
			ELevelGeneralCondition.OnMovieRogueLinkRefresh => "OnMovieRogueLinkRefresh", 
			ELevelGeneralCondition.OnMovieRogueMapMoveEnd => "OnMovieRogueMapMoveEnd", 
			ELevelGeneralCondition.OnMapRogueEventDetailShow => "OnMapRogueEventDetailShow", 
			ELevelGeneralCondition.CheckMapRogueEventDetailShow => "CheckMapRogueEventDetailShow", 
			ELevelGeneralCondition.OnDangoMonopolyCameraFocusOnMainDango => "OnDangoMonopolyCameraFocusOnMainDango", 
			ELevelGeneralCondition.CheckDangoAbyssProgress => "CheckDangoAbyssProgress", 
			ELevelGeneralCondition.CheckDangoAbyssHasItemByType => "CheckDangoAbyssHasItemByType", 
			ELevelGeneralCondition.CheckDangoMatchFinalEnd => "CheckDangoMatchFinalEnd", 
			ELevelGeneralCondition.CheckGridHasExplored => "CheckGridHasExplored", 
			ELevelGeneralCondition.GolemHackingID => "GolemHackingID", 
			ELevelGeneralCondition.WeeklyChallengeOpen => "WeeklyChallengeOpen", 
			ELevelGeneralCondition.OnUiTabViewShow => "OnUiTabViewShow", 
			ELevelGeneralCondition.OnNewViewCovered => "OnNewViewCovered", 
			ELevelGeneralCondition.OnHandCardsShow => "OnHandCardsShow", 
			ELevelGeneralCondition.OnCardDetailShowWithFactor => "OnCardDetailShowWithFactor", 
			ELevelGeneralCondition.OnMonsterNumReachLimit => "OnMonsterNumReachLimit", 
			ELevelGeneralCondition.OnGetSpCard => "OnGetSpCard", 
			ELevelGeneralCondition.CheckPhantomArenaChallengeId => "CheckPhantomArenaChallengeId", 
			ELevelGeneralCondition.CheckClientQuestNodeStatus => "CheckClientQuestNodeStatus", 
			ELevelGeneralCondition.CheckAnyMoraleAreaFinishWithReward => "CheckAnyMoraleAreaFinishWithReward", 
			ELevelGeneralCondition.OnMoraleTempExpItemShow => "OnMoraleTempExpItemShow", 
			ELevelGeneralCondition.OnPhantomArenaChildViewShow => "OnPhantomArenaChildViewShow", 
			ELevelGeneralCondition.CheckNoMoraleAreaFinished => "CheckNoMoraleAreaFinished", 
			ELevelGeneralCondition.CheckRedNameBossCanChallenge => "CheckRedNameBossCanChallenge", 
			ELevelGeneralCondition.OnDiceGameRollSettled => "OnDiceGameRollSettled", 
			ELevelGeneralCondition.OnDiceGameRoundIntroFinished => "OnDiceGameRoundIntroFinished", 
			ELevelGeneralCondition.CheckDiceGameLevelPassed => "CheckDiceGameLevelPassed", 
			ELevelGeneralCondition.CheckDiceGameNpcSparringUnlocked => "CheckDiceGameNpcSparringUnlocked", 
			ELevelGeneralCondition.CheckInDiceGameLevel => "CheckInDiceGameLevel", 
			ELevelGeneralCondition.CheckDiceGameCoreBadgeEquipped => "CheckDiceGameCoreBadgeEquipped", 
			ELevelGeneralCondition.OnFloroRanchCardCountReachTarget => "OnFloroRanchCardCountReachTarget", 
			ELevelGeneralCondition.CheckFloroRanchRound => "CheckFloroRanchRound", 
			ELevelGeneralCondition.FloroRanchActivityID => "FloroRanchActivityID", 
			ELevelGeneralCondition.CheckFloroRanchHasTechCanUnlock => "CheckFloroRanchHasTechCanUnlock", 
			ELevelGeneralCondition.OnKingShipFirstAttrShow => "OnKingShipFirstAttrShow", 
			ELevelGeneralCondition.OnKingShipAllAttrShown => "OnKingShipAllAttrShown", 
			ELevelGeneralCondition.OnFloroRanchSettleViewOpenWithEndlessMode => "OnFloroRanchSettleViewOpenWithEndlessMode", 
			ELevelGeneralCondition.CheckFloroRanchLevel => "CheckFloroRanchLevel", 
			ELevelGeneralCondition.OnFloroRanchStageStartTaskFinish => "OnFloroRanchStageStartTaskFinish", 
			ELevelGeneralCondition.CheckTrapDefenseTalentCanUnlock => "CheckTrapDefenseTalentCanUnlock", 
			ELevelGeneralCondition.CheckTrapDefenseHasCanUpgradeMachine => "CheckTrapDefenseHasCanUpgradeMachine", 
			ELevelGeneralCondition.OnTrapDefenseAuxiliaryMachineUpgradeToMax => "OnTrapDefenseAuxiliaryMachineUpgradeToMax", 
			ELevelGeneralCondition.OnTrapDefenseMachineCanChooseBranch => "OnTrapDefenseMachineCanChooseBranch", 
			ELevelGeneralCondition.CheckTrapDefenseLevelFinish => "CheckTrapDefenseLevelFinish", 
			ELevelGeneralCondition.CheckTrapDefenseRogueUnlock => "CheckTrapDefenseRogueUnlock", 
			ELevelGeneralCondition.OnTrapDefenseBuffGroupUpgrade => "OnTrapDefenseBuffGroupUpgrade", 
			ELevelGeneralCondition.TrapDefenseTotalStar => "TrapDefenseTotalStar", 
			ELevelGeneralCondition.TrapDefensePassFullStar => "TrapDefensePassFullStar", 
			ELevelGeneralCondition.TrapDefenseChallengeStar => "TrapDefenseChallengeStar", 
			ELevelGeneralCondition.OnTrapDefenseBuildingDevelopPreviewBtnShow => "OnTrapDefenseBuildingDevelopPreviewBtnShow", 
			ELevelGeneralCondition.OnTrapDefenseDeployingBuilding => "OnTrapDefenseDeployingBuilding", 
			ELevelGeneralCondition.OnTrapDefenseBuildingDevelopBottomLayoutShow => "OnTrapDefenseBuildingDevelopBottomLayoutShow", 
			ELevelGeneralCondition.CheckTrapDefenseMachineLevel => "CheckTrapDefenseMachineLevel", 
			ELevelGeneralCondition.CheckTrapDefenseTalentUnlock => "CheckTrapDefenseTalentUnlock", 
			ELevelGeneralCondition.OnTrapDefenseMainLevelViewOpen => "OnTrapDefenseMainLevelViewOpen", 
			ELevelGeneralCondition.OnVisionIntensifyViewShow => "OnVisionIntensifyViewShow", 
			ELevelGeneralCondition.OnSurvivorsRogueEndlessToggleShow => "OnSurvivorsRogueEndlessToggleShow", 
			ELevelGeneralCondition.OnSurvivorsRogueComboBuffShow => "OnSurvivorsRogueComboBuffShow", 
			ELevelGeneralCondition.CheckFightPhotoHasTarget => "CheckFightPhotoHasTarget", 
			ELevelGeneralCondition.CheckFightPhotoLevelFinished => "CheckFightPhotoLevelFinished", 
			ELevelGeneralCondition.CheckCalabashChildFunctionOpen => "CheckCalabashChildFunctionOpen", 
			ELevelGeneralCondition.OnSurvivorsRoguePopViewRefresh => "OnSurvivorsRoguePopViewRefresh", 
			ELevelGeneralCondition.CheckSurvivorRogueTalentCanUnlock => "CheckSurvivorRogueTalentCanUnlock", 
			ELevelGeneralCondition.CheckSurvivorRogueHasWeaponBond => "CheckSurvivorRogueHasWeaponBond", 
			ELevelGeneralCondition.OnSurvivorsRogueWeaponDetailTabViewShow => "OnSurvivorsRogueWeaponDetailTabViewShow", 
			ELevelGeneralCondition.AlwaysFalse => "AlwaysFalse", 
			ELevelGeneralCondition.OnEnterOrExitBattle => "OnEnterOrExitBattle", 
			ELevelGeneralCondition.OnHonamiStoryLifeSupportChange => "OnHonamiStoryLifeSupportChange", 
			ELevelGeneralCondition.OnPickUpHonamiStoryItem => "OnPickUpHonamiStoryItem", 
			ELevelGeneralCondition.OnSceneItemDurabilityEmpty => "OnSceneItemDurabilityEmpty", 
			ELevelGeneralCondition.CheckPickUpHonamiStoryItemType => "CheckPickUpHonamiStoryItemType", 
			ELevelGeneralCondition.IsHasRecommendRecActivity => "IsHasRecommendRecActivity", 
			ELevelGeneralCondition.CheckMotorMovieModeStateChange => "CheckMotorMovieModeStateChange", 
			ELevelGeneralCondition.OnMotorMusicPlayerShow => "OnMotorMusicPlayerShow", 
			ELevelGeneralCondition.OnMapCustomMarkPanelShow => "OnMapCustomMarkPanelShow", 
			ELevelGeneralCondition.OnPhantomArenaChooseCardPanelShow => "OnPhantomArenaChooseCardPanelShow", 
			ELevelGeneralCondition.OnPhantomArenaDiscardCardPanelShow => "OnPhantomArenaDiscardCardPanelShow", 
			ELevelGeneralCondition.OnMotorDiyViewShow => "OnMotorDiyViewShow", 
			ELevelGeneralCondition.OnPhantomArenaPlayFieldEffect => "OnPhantomArenaPlayFieldEffect", 
			ELevelGeneralCondition.OnRollBlockDifficultyChanged => "OnRollBlockDifficultyChanged", 
			ELevelGeneralCondition.CheckDungeonTypes => "CheckDungeonTypes", 
			ELevelGeneralCondition.OnEnterWheelTowerEndlessMode => "OnEnterWheelTowerEndlessMode", 
			ELevelGeneralCondition.CheckWheelTowerEndlessMode => "CheckWheelTowerEndlessMode", 
			ELevelGeneralCondition.OnGuideTriggerEvent => "OnGuideTriggerEvent", 
			ELevelGeneralCondition.CheckUiItemShow => "CheckUiItemShow", 
			ELevelGeneralCondition.CheckExploreSkillFlag => "CheckExploreSkillFlag", 
			ELevelGeneralCondition.CheckGuessJokerRound => "CheckGuessJokerRound", 
			ELevelGeneralCondition.CheckMotorFightLevelFinished => "CheckMotorFightLevelFinished", 
			ELevelGeneralCondition.CheckEncircleChallengeId => "CheckEncircleChallengeId", 
			ELevelGeneralCondition.CheckCommonHeadStateDefenseRefreshOutsideInstance => "CheckCommonHeadStateDefenseRefreshOutsideInstance", 
			ELevelGeneralCondition.CheckFunctionItemInCurrentPage => "CheckFunctionItemInCurrentPage", 
			ELevelGeneralCondition.OnFlagChallengeCalculatedLevelOver => "OnFlagChallengeCalculatedLevelOver", 
			ELevelGeneralCondition.CheckTetrisLevelId => "CheckTetrisLevelId", 
			ELevelGeneralCondition.CheckRhythmShipSubLevelHasRank => "CheckRhythmShipSubLevelHasRank", 
			ELevelGeneralCondition.CheckDropCatchGameplayId => "CheckDropCatchGameplayId", 
			ELevelGeneralCondition.CheckTetrisScore => "CheckTetrisScore", 
			ELevelGeneralCondition.CheckNewPlayerSupportV2 => "CheckNewPlayerSupportV2", 
			ELevelGeneralCondition.CheckPinballLevelPass => "CheckPinballLevelPass", 
			ELevelGeneralCondition.CheckPinballWeaponCount => "CheckPinballWeaponCount", 
			ELevelGeneralCondition.OnNormalTopViewChange => "OnNormalTopViewChange", 
			ELevelGeneralCondition.CheckPopIsTargetOrEmpty => "CheckPopIsTargetOrEmpty", 
			ELevelGeneralCondition.CheckKurotatoLevelWave => "CheckKurotatoLevelWave", 
			ELevelGeneralCondition.CheckKurotatoLevelFinished => "CheckKurotatoLevelFinished", 
			ELevelGeneralCondition.CheckTrialRole => "CheckTrialRole", 
			ELevelGeneralCondition.CheckInteractiveItemsFunctionEnable => "CheckInteractiveItemsFunctionEnable", 
			ELevelGeneralCondition.CheckPhantomTeam => "CheckPhantomTeam", 
			ELevelGeneralCondition.CheckTrialAssist => "CheckTrialAssist", 
			ELevelGeneralCondition.CheckQuestClosedSegment => "CheckQuestClosedSegment", 
			ELevelGeneralCondition.CheckGameplayClosedSegment => "CheckGameplayClosedSegment", 
			ELevelGeneralCondition.CheckOperationRestrict => "CheckOperationRestrict", 
			ELevelGeneralCondition.CheckCameraMode => "CheckCameraMode", 
			ELevelGeneralCondition.CheckCharacterMotionState => "CheckCharacterMotionState", 
			ELevelGeneralCondition.CheckCharacterTagsRestrict => "CheckCharacterTagsRestrict", 
			ELevelGeneralCondition.CheckInteracting => "CheckInteracting", 
			ELevelGeneralCondition.CheckRoverlikeInstPassed => "CheckRoverlikeInstPassed", 
			ELevelGeneralCondition.CheckSubPackageDownLoadBtnShow => "CheckSubPackageDownLoadBtnShow", 
			ELevelGeneralCondition.CheckFightSpecialEnergyFull => "CheckFightSpecialEnergyFull", 
			ELevelGeneralCondition.CheckNewbieGuideV2 => "CheckNewbieGuideV2", 
			ELevelGeneralCondition.CheckFormationViewDimension => "CheckFormationViewDimension", 
			ELevelGeneralCondition.CheckGiantCanChangeMood => "CheckGiantCanChangeMood", 
			ELevelGeneralCondition.CheckInMatchThreeLevel => "CheckInMatchThreeLevel", 
			ELevelGeneralCondition.CheckMatchThreeLevelUnlocked => "CheckMatchThreeLevelUnlocked", 
			ELevelGeneralCondition.CheckMatchThreeSmallSkillCharged => "CheckMatchThreeSmallSkillCharged", 
			ELevelGeneralCondition.CheckMatchThreeBoardHasComponent => "CheckMatchThreeBoardHasComponent", 
			ELevelGeneralCondition.OnDangoBrawlBackpackAddItem => "OnDangoBrawlBackpackAddItem", 
			ELevelGeneralCondition.CheckDangoBrawlLevelRound => "CheckDangoBrawlLevelRound", 
			ELevelGeneralCondition.OnDangoBrawlHasCombinableItem => "OnDangoBrawlHasCombinableItem", 
			ELevelGeneralCondition.CheckDangoBrawlLevelPassed => "CheckDangoBrawlLevelPassed", 
			ELevelGeneralCondition.OnSolarSchoolItemTipsRefreshed => "OnSolarSchoolItemTipsRefreshed", 
			ELevelGeneralCondition.CheckRoleTowerEquippedToken => "CheckRoleTowerEquippedToken", 
			ELevelGeneralCondition.CheckRoleTowerCurrentStage => "CheckRoleTowerCurrentStage", 
			ELevelGeneralCondition.CheckRoleTowerEchoLevel => "CheckRoleTowerEchoLevel", 
			ELevelGeneralCondition.CheckActivityCondition => "CheckActivityCondition", 
			ELevelGeneralCondition.OnCommonChildViewShowDone => "OnCommonChildViewShowDone", 
			ELevelGeneralCondition.CheckPlayerInOpenArea => "CheckPlayerInOpenArea", 
			ELevelGeneralCondition.CheckIsOnMecha => "CheckIsOnMecha", 
			ELevelGeneralCondition.CheckCanUseMechaSkill => "CheckCanUseMechaSkill", 
			_ => value.ToString(), 
		};
	}

	public static ELevelGeneralCondition FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELevelGeneralCondition 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELevelGeneralCondition value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELevelGeneralCondition.DistanceLess;
			return false;
		}
		switch (name)
		{
		case "DistanceLess":
			value = ELevelGeneralCondition.DistanceLess;
			return true;
		case "SelfTagCheck":
			value = ELevelGeneralCondition.SelfTagCheck;
			return true;
		case "ItemCheck":
			value = ELevelGeneralCondition.ItemCheck;
			return true;
		case "CheckItemWithOperator":
			value = ELevelGeneralCondition.CheckItemWithOperator;
			return true;
		case "CheckDis":
			value = ELevelGeneralCondition.CheckDis;
			return true;
		case "TargetTagCheck":
			value = ELevelGeneralCondition.TargetTagCheck;
			return true;
		case "CheckOnTrap":
			value = ELevelGeneralCondition.CheckOnTrap;
			return true;
		case "CheckDirection":
			value = ELevelGeneralCondition.CheckDirection;
			return true;
		case "QuestState":
			value = ELevelGeneralCondition.QuestState;
			return true;
		case "CheckStrikeInfo":
			value = ELevelGeneralCondition.CheckStrikeInfo;
			return true;
		case "CheckLevel":
			value = ELevelGeneralCondition.CheckLevel;
			return true;
		case "CheckLevelOp":
			value = ELevelGeneralCondition.CheckLevelOp;
			return true;
		case "CheckGuideStatus":
			value = ELevelGeneralCondition.CheckGuideStatus;
			return true;
		case "CheckCharacterTag":
			value = ELevelGeneralCondition.CheckCharacterTag;
			return true;
		case "CheckCharacterTagByEvent":
			value = ELevelGeneralCondition.CheckCharacterTagByEvent;
			return true;
		case "CheckCharacterTagNotByEvent":
			value = ELevelGeneralCondition.CheckCharacterTagNotByEvent;
			return true;
		case "CheckCharacterVehicleTagByEvent":
			value = ELevelGeneralCondition.CheckCharacterVehicleTagByEvent;
			return true;
		case "CheckCharacterVehicleTagNotByEvent":
			value = ELevelGeneralCondition.CheckCharacterVehicleTagNotByEvent;
			return true;
		case "DragonPoolState":
			value = ELevelGeneralCondition.DragonPoolState;
			return true;
		case "SceneStepState":
			value = ELevelGeneralCondition.SceneStepState;
			return true;
		case "CheckTeleportStatus":
			value = ELevelGeneralCondition.CheckTeleportStatus;
			return true;
		case "RoleLevel":
			value = ELevelGeneralCondition.RoleLevel;
			return true;
		case "CheckRoleLevel":
			value = ELevelGeneralCondition.CheckRoleLevel;
			return true;
		case "CheckRoleOwned":
			value = ELevelGeneralCondition.CheckRoleOwned;
			return true;
		case "RoleBreach":
			value = ELevelGeneralCondition.RoleBreach;
			return true;
		case "SelfGameplayTagCheck":
			value = ELevelGeneralCondition.SelfGameplayTagCheck;
			return true;
		case "CheckInTodTimeSpan":
			value = ELevelGeneralCondition.CheckInTodTimeSpan;
			return true;
		case "CheckEntityCommonTag":
			value = ELevelGeneralCondition.CheckSceneItemTag;
			return true;
		case "IsPlayer":
			value = ELevelGeneralCondition.IsPlayer;
			return true;
		case "CheckEntityConfigId":
			value = ELevelGeneralCondition.CheckEntityConfigId;
			return true;
		case "CheckSelfEntityCommonTag":
			value = ELevelGeneralCondition.CheckSelfEntityCommonTag;
			return true;
		case "CheckInstanceEntranceUnlockStatus":
			value = ELevelGeneralCondition.CheckInstanceEntranceUnlockStatus;
			return true;
		case "CheckOriginWorldLevel":
			value = ELevelGeneralCondition.CheckOriginWorldLevel;
			return true;
		case "CheckCurWorldLevel":
			value = ELevelGeneralCondition.CheckCurWorldLevel;
			return true;
		case "CheckCurWorldLevelOp":
			value = ELevelGeneralCondition.CheckCurWorldLevelOp;
			return true;
		case "StartShootTarget":
			value = ELevelGeneralCondition.StartShootTarget;
			return true;
		case "CheckInstanceState":
			value = ELevelGeneralCondition.CheckInstanceState;
			return true;
		case "CheckInstanceMatchAble":
			value = ELevelGeneralCondition.CheckInstanceMatchAble;
			return true;
		case "MoveStateCheck":
			value = ELevelGeneralCondition.MoveStateCheck;
			return true;
		case "LevelConditionCheckBuff":
			value = ELevelGeneralCondition.CheckBuff;
			return true;
		case "CheckUIState":
			value = ELevelGeneralCondition.CheckUIState;
			return true;
		case "CheckUIOpen":
			value = ELevelGeneralCondition.CheckUIOpen;
			return true;
		case "CheckUIOpenDone":
			value = ELevelGeneralCondition.CheckUIOpenDone;
			return true;
		case "CheckUIShowDone":
			value = ELevelGeneralCondition.CheckUIShowDone;
			return true;
		case "CheckInputAction":
			value = ELevelGeneralCondition.CheckInputAction;
			return true;
		case "CheckClientUseSkill":
			value = ELevelGeneralCondition.CheckClientUseSkill;
			return true;
		case "CheckClientUseVisionSkill":
			value = ELevelGeneralCondition.CheckClientUseVisionSkill;
			return true;
		case "CheckBattleRole":
			value = ELevelGeneralCondition.CheckBattleRole;
			return true;
		case "OnQteStart":
			value = ELevelGeneralCondition.OnQteStart;
			return true;
		case "CheckInQte":
			value = ELevelGeneralCondition.CheckInQte;
			return true;
		case "CheckEquippedPhantom":
			value = ELevelGeneralCondition.CheckEquippedPhantom;
			return true;
		case "CheckEnemyBuff":
			value = ELevelGeneralCondition.CheckEnemyBuff;
			return true;
		case "CheckEnemyTag":
			value = ELevelGeneralCondition.CheckEnemyTag;
			return true;
		case "CheckSkillPoint":
			value = ELevelGeneralCondition.CheckSkillPoint;
			return true;
		case "CheckExploreSkill":
			value = ELevelGeneralCondition.CheckExploreSkill;
			return true;
		case "CheckFightEnergyBar":
			value = ELevelGeneralCondition.CheckFightEnergyBar;
			return true;
		case "CheckFightEnergyBall":
			value = ELevelGeneralCondition.CheckFightEnergyBall;
			return true;
		case "FunctionUnlock":
			value = ELevelGeneralCondition.FunctionUnlock;
			return true;
		case "GetNewItem":
			value = ELevelGeneralCondition.GetNewItem;
			return true;
		case "HarmonyQte":
			value = ELevelGeneralCondition.HarmonyQte;
			return true;
		case "GetWhichRole":
			value = ELevelGeneralCondition.GetWhichRole;
			return true;
		case "HpLowerThan":
			value = ELevelGeneralCondition.HpLowerThan;
			return true;
		case "FightWithMonster":
			value = ELevelGeneralCondition.FightWithMonster;
			return true;
		case "PawnInRange":
			value = ELevelGeneralCondition.PawnInRange;
			return true;
		case "SlotOfCurrentRole":
			value = ELevelGeneralCondition.SlotOfCurrentRole;
			return true;
		case "PhantomTargetLevel":
			value = ELevelGeneralCondition.PhantomTargetLevel;
			return true;
		case "CheckClientQuest":
			value = ELevelGeneralCondition.CheckClientQuest;
			return true;
		case "CheckClientQuestNode":
			value = ELevelGeneralCondition.CheckClientQuestNode;
			return true;
		case "PhantomMaxLevel":
			value = ELevelGeneralCondition.PhantomMaxLevel;
			return true;
		case "RoleTargetLevel":
			value = ELevelGeneralCondition.RoleTargetLevel;
			return true;
		case "RoleSkillTargetLevel":
			value = ELevelGeneralCondition.RoleSkillTargetLevel;
			return true;
		case "BattleRoleIsNot":
			value = ELevelGeneralCondition.BattleRoleIsNot;
			return true;
		case "BattleRoleWeaponType":
			value = ELevelGeneralCondition.BattleRoleWeaponType;
			return true;
		case "FormationAnyRoleDead":
			value = ELevelGeneralCondition.FormationAnyRoleDead;
			return true;
		case "ComboTeachingState":
			value = ELevelGeneralCondition.ComboTeachingState;
			return true;
		case "OnViewClose":
			value = ELevelGeneralCondition.OnViewClose;
			return true;
		case "OnPlayerUseSkill":
			value = ELevelGeneralCondition.OnPlayerUseSkill;
			return true;
		case "OnSkillButtonDataRefresh":
			value = ELevelGeneralCondition.OnSkillButtonDataRefresh;
			return true;
		case "FinishGuideStepByEvent":
			value = ELevelGeneralCondition.FinishGuideStepByEvent;
			return true;
		case "PlayerRevive":
			value = ELevelGeneralCondition.PlayerRevive;
			return true;
		case "CheckTeamRoleCouldLevelUp":
			value = ELevelGeneralCondition.CheckTeamRoleCouldLevelUp;
			return true;
		case "CheckTeamWeaponCouldLevelUp":
			value = ELevelGeneralCondition.CheckTeamWeaponCouldLevelUp;
			return true;
		case "ClientCalabashLevel":
			value = ELevelGeneralCondition.ClientCalabashLevel;
			return true;
		case "TeamRoleLevel":
			value = ELevelGeneralCondition.TeamRoleLevel;
			return true;
		case "TeamWeaponLevel":
			value = ELevelGeneralCondition.TeamWeaponLevel;
			return true;
		case "TeamCouldEquipPhantom":
			value = ELevelGeneralCondition.TeamCouldEquipPhantom;
			return true;
		case "CheckAnyPhantomCouldUpdate":
			value = ELevelGeneralCondition.CheckAnyPhantomCouldUpdate;
			return true;
		case "CheckAnyRoleFullPhantom":
			value = ELevelGeneralCondition.CheckAnyRoleFullPhantom;
			return true;
		case "CheckRolePhantomNum":
			value = ELevelGeneralCondition.CheckRolePhantomNum;
			return true;
		case "CheckItemCountByType":
			value = ELevelGeneralCondition.CheckItemCountByType;
			return true;
		case "CheckRouletteEquipItemId":
			value = ELevelGeneralCondition.CheckRouletteEquipItemId;
			return true;
		case "CheckVisionIntensifyTabOpen":
			value = ELevelGeneralCondition.CheckVisionIntensifyTabOpen;
			return true;
		case "CheckAccountSettingOpen":
			value = ELevelGeneralCondition.CheckAccountSettingOpen;
			return true;
		case "CheckOnTreasureBoxOpen":
			value = ELevelGeneralCondition.CheckOnTreasureBoxOpen;
			return true;
		case "CheckWeaponCount":
			value = ELevelGeneralCondition.CheckWeaponCount;
			return true;
		case "CheckOnCostInsufficient":
			value = ELevelGeneralCondition.CheckOnCostInsufficient;
			return true;
		case "CheckRangeByPbDataId":
			value = ELevelGeneralCondition.CheckRangeByPbDataId;
			return true;
		case "CheckDungeonId":
			value = ELevelGeneralCondition.CheckDungeonId;
			return true;
		case "CheckRogueTerm":
			value = ELevelGeneralCondition.CheckRogueTerm;
			return true;
		case "CheckTeleportTypeUnlock":
			value = ELevelGeneralCondition.CheckTeleportTypeUnlock;
			return true;
		case "CheckTypeItemPickUp":
			value = ELevelGeneralCondition.CheckTypeItemPickUp;
			return true;
		case "CheckDungeonFinished":
			value = ELevelGeneralCondition.CheckDungeonFinished;
			return true;
		case "CheckRogueCanUnlockSkill":
			value = ELevelGeneralCondition.CheckRogueCanUnlockSkill;
			return true;
		case "CheckPositionRolePhantomSkillEquip":
			value = ELevelGeneralCondition.CheckPositionRolePhantomSkillEquip;
			return true;
		case "CheckHasFirstPhantomAtPosition":
			value = ELevelGeneralCondition.CheckHasFirstPhantomAtPosition;
			return true;
		case "CheckWorldMapSecondaryUiOpened":
			value = ELevelGeneralCondition.CheckWorldMapSecondaryUiOpened;
			return true;
		case "CheckHasUnlockAffixInBossRush":
			value = ELevelGeneralCondition.CheckHasUnlockAffixInBossRush;
			return true;
		case "OnChangeBossRushBuff":
			value = ELevelGeneralCondition.OnChangeBossRushBuff;
			return true;
		case "RoguelikeHasSelectEntryAndShow":
			value = ELevelGeneralCondition.RoguelikeHasSelectEntryAndShow;
			return true;
		case "CheckActivityOpen":
			value = ELevelGeneralCondition.CheckActivityOpen;
			return true;
		case "CheckHasSkinInRoleSkinSubView":
			value = ELevelGeneralCondition.CheckHasSkinInRoleSkinSubView;
			return true;
		case "OnTakingPhoto":
			value = ELevelGeneralCondition.OnTakingPhoto;
			return true;
		case "HasNotInvitedRoleInSpring25":
			value = ELevelGeneralCondition.HasNotInvitedRoleInSpring25;
			return true;
		case "CheckMapFocusByQuestId":
			value = ELevelGeneralCondition.CheckMapFocusByQuestId;
			return true;
		case "OnWorldMapGravityBtnShow":
			value = ELevelGeneralCondition.OnWorldMapGravityBtnShow;
			return true;
		case "PickupInTowerDefenceBattle":
			value = ELevelGeneralCondition.PickupInTowerDefenceBattle;
			return true;
		case "CheckOnSelectMenuMainType":
			value = ELevelGeneralCondition.CheckOnSelectMenuMainType;
			return true;
		case "OnShowPhantomInFormation":
			value = ELevelGeneralCondition.OnShowPhantomInFormation;
			return true;
		case "ForMoonChasingCheckTargetBuiltCount":
			value = ELevelGeneralCondition.ForMoonChasingCheckTargetBuiltCount;
			return true;
		case "ForMoonChasingCheckHasCanLevelUpBuilding":
			value = ELevelGeneralCondition.ForMoonChasingCheckHasCanLevelUpBuilding;
			return true;
		case "ForMoonChasingCheckNeedBranch":
			value = ELevelGeneralCondition.ForMoonChasingCheckNeedBranch;
			return true;
		case "ForMoonChasingCheckHasNotFinishedTask":
			value = ELevelGeneralCondition.ForMoonChasingCheckHasNotFinishedTask;
			return true;
		case "ForMoonChasingCheckTaskState":
			value = ELevelGeneralCondition.ForMoonChasingCheckTaskState;
			return true;
		case "ForMoonChasingCheckMainlineTaskDone":
			value = ELevelGeneralCondition.ForMoonChasingCheckMainlineTaskDone;
			return true;
		case "ForMoonChasingOpenInteractive":
			value = ELevelGeneralCondition.ForMoonChasingOpenInteractive;
			return true;
		case "CheckPureModeWhenBattleViewActive":
			value = ELevelGeneralCondition.CheckPureModeWhenBattleViewActive;
			return true;
		case "OnActivitySubViewDone":
			value = ELevelGeneralCondition.OnActivitySubViewDone;
			return true;
		case "CheckLockEnemyMode":
			value = ELevelGeneralCondition.CheckLockEnemyMode;
			return true;
		case "CheckIsShowProgressBarInMapExploreDetailView":
			value = ELevelGeneralCondition.CheckIsShowProgressBarInMapExploreDetailView;
			return true;
		case "CheckIsMulti":
			value = ELevelGeneralCondition.CheckIsMulti;
			return true;
		case "CheckFishingRoleTechViewOpen":
			value = ELevelGeneralCondition.CheckFishingRoleTechViewOpen;
			return true;
		case "CheckFishingDockyardItemTipsShown":
			value = ELevelGeneralCondition.CheckFishingDockyardItemTipsShown;
			return true;
		case "CheckShipTowerTeamOpen":
			value = ELevelGeneralCondition.CheckShipTowerTeamOpen;
			return true;
		case "CheckDockyardWareHouseHasItem":
			value = ELevelGeneralCondition.CheckDockyardWareHouseHasItem;
			return true;
		case "CheckFishingQteBtnHitValidArea":
			value = ELevelGeneralCondition.CheckFishingQteBtnHitValidArea;
			return true;
		case "OnFishingQteScoreReachedMaximum":
			value = ELevelGeneralCondition.OnFishingQteScoreReachedMaximum;
			return true;
		case "CheckFishingTechUnlock":
			value = ELevelGeneralCondition.CheckFishingTechUnlock;
			return true;
		case "OnFishingBackpackBtnStateChange":
			value = ELevelGeneralCondition.OnFishingBackpackBtnStateChange;
			return true;
		case "CheckFishingEntrustState":
			value = ELevelGeneralCondition.CheckFishingEntrustState;
			return true;
		case "CheckFishingWareHouseItemListLength":
			value = ELevelGeneralCondition.CheckFishingWareHouseItemListLength;
			return true;
		case "CheckCurFishingEntrustAvailablePeriod":
			value = ELevelGeneralCondition.CheckCurFishingEntrustAvailablePeriod;
			return true;
		case "OnTreasureCompassUnitShow":
			value = ELevelGeneralCondition.OnTreasureCompassUnitShow;
			return true;
		case "OnFishingBackpackQuickSellToggleShow":
			value = ELevelGeneralCondition.OnFishingBackpackQuickSellToggleShow;
			return true;
		case "HideSettingInCloudGame":
			value = ELevelGeneralCondition.HideSettingInCloudGame;
			return true;
		case "OnPlayerTitleUnlock":
			value = ELevelGeneralCondition.OnPlayerTitleUnlock;
			return true;
		case "CheckDangoMonopolyHasFinishedRound":
			value = ELevelGeneralCondition.CheckDangoMonopolyHasFinishedRound;
			return true;
		case "OnDangoMonopolyMoveStop":
			value = ELevelGeneralCondition.OnDangoMonopolyMoveStop;
			return true;
		case "OnDangoMonopolyViewShowProcessEnd":
			value = ELevelGeneralCondition.OnDangoMonopolyViewShowProcessEnd;
			return true;
		case "OnDangoAbyssPluginRoleSelect":
			value = ELevelGeneralCondition.OnDangoAbyssPluginRoleSelect;
			return true;
		case "CheckDangoMatchState":
			value = ELevelGeneralCondition.CheckDangoMatchState;
			return true;
		case "CheckDangoMatchPlayerNumType":
			value = ELevelGeneralCondition.CheckDangoMatchPlayerNumType;
			return true;
		case "OnEnterDangoMatchView":
			value = ELevelGeneralCondition.OnEnterDangoMatchView;
			return true;
		case "OnDangoMonopolyViewStart":
			value = ELevelGeneralCondition.OnDangoMonopolyViewStart;
			return true;
		case "OnCiacconaAvgInspirationChoiceShow":
			value = ELevelGeneralCondition.OnCiacconaAvgInspirationChoiceShow;
			return true;
		case "OnCiacconaChapterFirstStart":
			value = ELevelGeneralCondition.OnCiacconaChapterFirstStart;
			return true;
		case "OnCiacconaChapterRestart":
			value = ELevelGeneralCondition.OnCiacconaChapterRestart;
			return true;
		case "OnMovieRogueInfoRefreshWithMultipleEnds":
			value = ELevelGeneralCondition.OnMovieRogueInfoRefreshWithMultipleEnds;
			return true;
		case "CheckMovieRogueFinishedEndingCount":
			value = ELevelGeneralCondition.CheckMovieRogueFinishedEndingCount;
			return true;
		case "OnDangoAbyssEnterWithTeamExploreBtn":
			value = ELevelGeneralCondition.OnDangoAbyssEnterWithTeamExploreBtn;
			return true;
		case "OnDangoAbyssEquipPluginWithValidChange":
			value = ELevelGeneralCondition.OnDangoAbyssEquipPluginWithValidChange;
			return true;
		case "OnDangoAbyssEquipPluginWithInvalid":
			value = ELevelGeneralCondition.OnDangoAbyssEquipPluginWithInvalid;
			return true;
		case "OnMovieRogueLinkRefresh":
			value = ELevelGeneralCondition.OnMovieRogueLinkRefresh;
			return true;
		case "OnMovieRogueMapMoveEnd":
			value = ELevelGeneralCondition.OnMovieRogueMapMoveEnd;
			return true;
		case "OnMapRogueEventDetailShow":
			value = ELevelGeneralCondition.OnMapRogueEventDetailShow;
			return true;
		case "CheckMapRogueEventDetailShow":
			value = ELevelGeneralCondition.CheckMapRogueEventDetailShow;
			return true;
		case "OnDangoMonopolyCameraFocusOnMainDango":
			value = ELevelGeneralCondition.OnDangoMonopolyCameraFocusOnMainDango;
			return true;
		case "CheckDangoAbyssProgress":
			value = ELevelGeneralCondition.CheckDangoAbyssProgress;
			return true;
		case "CheckDangoAbyssHasItemByType":
			value = ELevelGeneralCondition.CheckDangoAbyssHasItemByType;
			return true;
		case "CheckDangoMatchFinalEnd":
			value = ELevelGeneralCondition.CheckDangoMatchFinalEnd;
			return true;
		case "CheckGridHasExplored":
			value = ELevelGeneralCondition.CheckGridHasExplored;
			return true;
		case "GolemHackingID":
			value = ELevelGeneralCondition.GolemHackingID;
			return true;
		case "WeeklyChallengeOpen":
			value = ELevelGeneralCondition.WeeklyChallengeOpen;
			return true;
		case "OnUiTabViewShow":
			value = ELevelGeneralCondition.OnUiTabViewShow;
			return true;
		case "OnNewViewCovered":
			value = ELevelGeneralCondition.OnNewViewCovered;
			return true;
		case "OnHandCardsShow":
			value = ELevelGeneralCondition.OnHandCardsShow;
			return true;
		case "OnCardDetailShowWithFactor":
			value = ELevelGeneralCondition.OnCardDetailShowWithFactor;
			return true;
		case "OnMonsterNumReachLimit":
			value = ELevelGeneralCondition.OnMonsterNumReachLimit;
			return true;
		case "OnGetSpCard":
			value = ELevelGeneralCondition.OnGetSpCard;
			return true;
		case "CheckPhantomArenaChallengeId":
			value = ELevelGeneralCondition.CheckPhantomArenaChallengeId;
			return true;
		case "CheckClientQuestNodeStatus":
			value = ELevelGeneralCondition.CheckClientQuestNodeStatus;
			return true;
		case "CheckAnyMoraleAreaFinishWithReward":
			value = ELevelGeneralCondition.CheckAnyMoraleAreaFinishWithReward;
			return true;
		case "OnMoraleTempExpItemShow":
			value = ELevelGeneralCondition.OnMoraleTempExpItemShow;
			return true;
		case "OnPhantomArenaChildViewShow":
			value = ELevelGeneralCondition.OnPhantomArenaChildViewShow;
			return true;
		case "CheckNoMoraleAreaFinished":
			value = ELevelGeneralCondition.CheckNoMoraleAreaFinished;
			return true;
		case "CheckRedNameBossCanChallenge":
			value = ELevelGeneralCondition.CheckRedNameBossCanChallenge;
			return true;
		case "OnDiceGameRollSettled":
			value = ELevelGeneralCondition.OnDiceGameRollSettled;
			return true;
		case "OnDiceGameRoundIntroFinished":
			value = ELevelGeneralCondition.OnDiceGameRoundIntroFinished;
			return true;
		case "CheckDiceGameLevelPassed":
			value = ELevelGeneralCondition.CheckDiceGameLevelPassed;
			return true;
		case "CheckDiceGameNpcSparringUnlocked":
			value = ELevelGeneralCondition.CheckDiceGameNpcSparringUnlocked;
			return true;
		case "CheckInDiceGameLevel":
			value = ELevelGeneralCondition.CheckInDiceGameLevel;
			return true;
		case "CheckDiceGameCoreBadgeEquipped":
			value = ELevelGeneralCondition.CheckDiceGameCoreBadgeEquipped;
			return true;
		case "OnFloroRanchCardCountReachTarget":
			value = ELevelGeneralCondition.OnFloroRanchCardCountReachTarget;
			return true;
		case "CheckFloroRanchRound":
			value = ELevelGeneralCondition.CheckFloroRanchRound;
			return true;
		case "FloroRanchActivityID":
			value = ELevelGeneralCondition.FloroRanchActivityID;
			return true;
		case "CheckFloroRanchHasTechCanUnlock":
			value = ELevelGeneralCondition.CheckFloroRanchHasTechCanUnlock;
			return true;
		case "OnKingShipFirstAttrShow":
			value = ELevelGeneralCondition.OnKingShipFirstAttrShow;
			return true;
		case "OnKingShipAllAttrShown":
			value = ELevelGeneralCondition.OnKingShipAllAttrShown;
			return true;
		case "OnFloroRanchSettleViewOpenWithEndlessMode":
			value = ELevelGeneralCondition.OnFloroRanchSettleViewOpenWithEndlessMode;
			return true;
		case "CheckFloroRanchLevel":
			value = ELevelGeneralCondition.CheckFloroRanchLevel;
			return true;
		case "OnFloroRanchStageStartTaskFinish":
			value = ELevelGeneralCondition.OnFloroRanchStageStartTaskFinish;
			return true;
		case "CheckTrapDefenseTalentCanUnlock":
			value = ELevelGeneralCondition.CheckTrapDefenseTalentCanUnlock;
			return true;
		case "CheckTrapDefenseHasCanUpgradeMachine":
			value = ELevelGeneralCondition.CheckTrapDefenseHasCanUpgradeMachine;
			return true;
		case "OnTrapDefenseAuxiliaryMachineUpgradeToMax":
			value = ELevelGeneralCondition.OnTrapDefenseAuxiliaryMachineUpgradeToMax;
			return true;
		case "OnTrapDefenseMachineCanChooseBranch":
			value = ELevelGeneralCondition.OnTrapDefenseMachineCanChooseBranch;
			return true;
		case "CheckTrapDefenseLevelFinish":
			value = ELevelGeneralCondition.CheckTrapDefenseLevelFinish;
			return true;
		case "CheckTrapDefenseRogueUnlock":
			value = ELevelGeneralCondition.CheckTrapDefenseRogueUnlock;
			return true;
		case "OnTrapDefenseBuffGroupUpgrade":
			value = ELevelGeneralCondition.OnTrapDefenseBuffGroupUpgrade;
			return true;
		case "TrapDefenseTotalStar":
			value = ELevelGeneralCondition.TrapDefenseTotalStar;
			return true;
		case "TrapDefensePassFullStar":
			value = ELevelGeneralCondition.TrapDefensePassFullStar;
			return true;
		case "TrapDefenseChallengeStar":
			value = ELevelGeneralCondition.TrapDefenseChallengeStar;
			return true;
		case "OnTrapDefenseBuildingDevelopPreviewBtnShow":
			value = ELevelGeneralCondition.OnTrapDefenseBuildingDevelopPreviewBtnShow;
			return true;
		case "OnTrapDefenseDeployingBuilding":
			value = ELevelGeneralCondition.OnTrapDefenseDeployingBuilding;
			return true;
		case "OnTrapDefenseBuildingDevelopBottomLayoutShow":
			value = ELevelGeneralCondition.OnTrapDefenseBuildingDevelopBottomLayoutShow;
			return true;
		case "CheckTrapDefenseMachineLevel":
			value = ELevelGeneralCondition.CheckTrapDefenseMachineLevel;
			return true;
		case "CheckTrapDefenseTalentUnlock":
			value = ELevelGeneralCondition.CheckTrapDefenseTalentUnlock;
			return true;
		case "OnTrapDefenseMainLevelViewOpen":
			value = ELevelGeneralCondition.OnTrapDefenseMainLevelViewOpen;
			return true;
		case "OnVisionIntensifyViewShow":
			value = ELevelGeneralCondition.OnVisionIntensifyViewShow;
			return true;
		case "OnSurvivorsRogueEndlessToggleShow":
			value = ELevelGeneralCondition.OnSurvivorsRogueEndlessToggleShow;
			return true;
		case "OnSurvivorsRogueComboBuffShow":
			value = ELevelGeneralCondition.OnSurvivorsRogueComboBuffShow;
			return true;
		case "CheckFightPhotoHasTarget":
			value = ELevelGeneralCondition.CheckFightPhotoHasTarget;
			return true;
		case "CheckFightPhotoLevelFinished":
			value = ELevelGeneralCondition.CheckFightPhotoLevelFinished;
			return true;
		case "CheckCalabashChildFunctionOpen":
			value = ELevelGeneralCondition.CheckCalabashChildFunctionOpen;
			return true;
		case "OnSurvivorsRoguePopViewRefresh":
			value = ELevelGeneralCondition.OnSurvivorsRoguePopViewRefresh;
			return true;
		case "CheckSurvivorRogueTalentCanUnlock":
			value = ELevelGeneralCondition.CheckSurvivorRogueTalentCanUnlock;
			return true;
		case "CheckSurvivorRogueHasWeaponBond":
			value = ELevelGeneralCondition.CheckSurvivorRogueHasWeaponBond;
			return true;
		case "OnSurvivorsRogueWeaponDetailTabViewShow":
			value = ELevelGeneralCondition.OnSurvivorsRogueWeaponDetailTabViewShow;
			return true;
		case "AlwaysFalse":
			value = ELevelGeneralCondition.AlwaysFalse;
			return true;
		case "OnEnterOrExitBattle":
			value = ELevelGeneralCondition.OnEnterOrExitBattle;
			return true;
		case "OnHonamiStoryLifeSupportChange":
			value = ELevelGeneralCondition.OnHonamiStoryLifeSupportChange;
			return true;
		case "OnPickUpHonamiStoryItem":
			value = ELevelGeneralCondition.OnPickUpHonamiStoryItem;
			return true;
		case "OnSceneItemDurabilityEmpty":
			value = ELevelGeneralCondition.OnSceneItemDurabilityEmpty;
			return true;
		case "CheckPickUpHonamiStoryItemType":
			value = ELevelGeneralCondition.CheckPickUpHonamiStoryItemType;
			return true;
		case "IsHasRecommendRecActivity":
			value = ELevelGeneralCondition.IsHasRecommendRecActivity;
			return true;
		case "CheckMotorMovieModeStateChange":
			value = ELevelGeneralCondition.CheckMotorMovieModeStateChange;
			return true;
		case "OnMotorMusicPlayerShow":
			value = ELevelGeneralCondition.OnMotorMusicPlayerShow;
			return true;
		case "OnMapCustomMarkPanelShow":
			value = ELevelGeneralCondition.OnMapCustomMarkPanelShow;
			return true;
		case "OnPhantomArenaChooseCardPanelShow":
			value = ELevelGeneralCondition.OnPhantomArenaChooseCardPanelShow;
			return true;
		case "OnPhantomArenaDiscardCardPanelShow":
			value = ELevelGeneralCondition.OnPhantomArenaDiscardCardPanelShow;
			return true;
		case "OnMotorDiyViewShow":
			value = ELevelGeneralCondition.OnMotorDiyViewShow;
			return true;
		case "OnPhantomArenaPlayFieldEffect":
			value = ELevelGeneralCondition.OnPhantomArenaPlayFieldEffect;
			return true;
		case "OnRollBlockDifficultyChanged":
			value = ELevelGeneralCondition.OnRollBlockDifficultyChanged;
			return true;
		case "CheckDungeonTypes":
			value = ELevelGeneralCondition.CheckDungeonTypes;
			return true;
		case "OnEnterWheelTowerEndlessMode":
			value = ELevelGeneralCondition.OnEnterWheelTowerEndlessMode;
			return true;
		case "CheckWheelTowerEndlessMode":
			value = ELevelGeneralCondition.CheckWheelTowerEndlessMode;
			return true;
		case "OnGuideTriggerEvent":
			value = ELevelGeneralCondition.OnGuideTriggerEvent;
			return true;
		case "CheckUiItemShow":
			value = ELevelGeneralCondition.CheckUiItemShow;
			return true;
		case "CheckExploreSkillFlag":
			value = ELevelGeneralCondition.CheckExploreSkillFlag;
			return true;
		case "CheckGuessJokerRound":
			value = ELevelGeneralCondition.CheckGuessJokerRound;
			return true;
		case "CheckMotorFightLevelFinished":
			value = ELevelGeneralCondition.CheckMotorFightLevelFinished;
			return true;
		case "CheckEncircleChallengeId":
			value = ELevelGeneralCondition.CheckEncircleChallengeId;
			return true;
		case "CheckCommonHeadStateDefenseRefreshOutsideInstance":
			value = ELevelGeneralCondition.CheckCommonHeadStateDefenseRefreshOutsideInstance;
			return true;
		case "CheckFunctionItemInCurrentPage":
			value = ELevelGeneralCondition.CheckFunctionItemInCurrentPage;
			return true;
		case "OnFlagChallengeCalculatedLevelOver":
			value = ELevelGeneralCondition.OnFlagChallengeCalculatedLevelOver;
			return true;
		case "CheckTetrisLevelId":
			value = ELevelGeneralCondition.CheckTetrisLevelId;
			return true;
		case "CheckRhythmShipSubLevelHasRank":
			value = ELevelGeneralCondition.CheckRhythmShipSubLevelHasRank;
			return true;
		case "CheckDropCatchGameplayId":
			value = ELevelGeneralCondition.CheckDropCatchGameplayId;
			return true;
		case "CheckTetrisScore":
			value = ELevelGeneralCondition.CheckTetrisScore;
			return true;
		case "CheckNewPlayerSupportV2":
			value = ELevelGeneralCondition.CheckNewPlayerSupportV2;
			return true;
		case "CheckPinballLevelPass":
			value = ELevelGeneralCondition.CheckPinballLevelPass;
			return true;
		case "CheckPinballWeaponCount":
			value = ELevelGeneralCondition.CheckPinballWeaponCount;
			return true;
		case "OnNormalTopViewChange":
			value = ELevelGeneralCondition.OnNormalTopViewChange;
			return true;
		case "CheckPopIsTargetOrEmpty":
			value = ELevelGeneralCondition.CheckPopIsTargetOrEmpty;
			return true;
		case "CheckKurotatoLevelWave":
			value = ELevelGeneralCondition.CheckKurotatoLevelWave;
			return true;
		case "CheckKurotatoLevelFinished":
			value = ELevelGeneralCondition.CheckKurotatoLevelFinished;
			return true;
		case "CheckTrialRole":
			value = ELevelGeneralCondition.CheckTrialRole;
			return true;
		case "CheckInteractiveItemsFunctionEnable":
			value = ELevelGeneralCondition.CheckInteractiveItemsFunctionEnable;
			return true;
		case "CheckPhantomTeam":
			value = ELevelGeneralCondition.CheckPhantomTeam;
			return true;
		case "CheckTrialAssist":
			value = ELevelGeneralCondition.CheckTrialAssist;
			return true;
		case "CheckQuestClosedSegment":
			value = ELevelGeneralCondition.CheckQuestClosedSegment;
			return true;
		case "CheckGameplayClosedSegment":
			value = ELevelGeneralCondition.CheckGameplayClosedSegment;
			return true;
		case "CheckOperationRestrict":
			value = ELevelGeneralCondition.CheckOperationRestrict;
			return true;
		case "CheckCameraMode":
			value = ELevelGeneralCondition.CheckCameraMode;
			return true;
		case "CheckCharacterMotionState":
			value = ELevelGeneralCondition.CheckCharacterMotionState;
			return true;
		case "CheckCharacterTagsRestrict":
			value = ELevelGeneralCondition.CheckCharacterTagsRestrict;
			return true;
		case "CheckInteracting":
			value = ELevelGeneralCondition.CheckInteracting;
			return true;
		case "CheckRoverlikeInstPassed":
			value = ELevelGeneralCondition.CheckRoverlikeInstPassed;
			return true;
		case "CheckSubPackageDownLoadBtnShow":
			value = ELevelGeneralCondition.CheckSubPackageDownLoadBtnShow;
			return true;
		case "CheckFightSpecialEnergyFull":
			value = ELevelGeneralCondition.CheckFightSpecialEnergyFull;
			return true;
		case "CheckNewbieGuideV2":
			value = ELevelGeneralCondition.CheckNewbieGuideV2;
			return true;
		case "CheckFormationViewDimension":
			value = ELevelGeneralCondition.CheckFormationViewDimension;
			return true;
		case "CheckGiantCanChangeMood":
			value = ELevelGeneralCondition.CheckGiantCanChangeMood;
			return true;
		case "CheckInMatchThreeLevel":
			value = ELevelGeneralCondition.CheckInMatchThreeLevel;
			return true;
		case "CheckMatchThreeLevelUnlocked":
			value = ELevelGeneralCondition.CheckMatchThreeLevelUnlocked;
			return true;
		case "CheckMatchThreeSmallSkillCharged":
			value = ELevelGeneralCondition.CheckMatchThreeSmallSkillCharged;
			return true;
		case "CheckMatchThreeBoardHasComponent":
			value = ELevelGeneralCondition.CheckMatchThreeBoardHasComponent;
			return true;
		case "OnDangoBrawlBackpackAddItem":
			value = ELevelGeneralCondition.OnDangoBrawlBackpackAddItem;
			return true;
		case "CheckDangoBrawlLevelRound":
			value = ELevelGeneralCondition.CheckDangoBrawlLevelRound;
			return true;
		case "OnDangoBrawlHasCombinableItem":
			value = ELevelGeneralCondition.OnDangoBrawlHasCombinableItem;
			return true;
		case "CheckDangoBrawlLevelPassed":
			value = ELevelGeneralCondition.CheckDangoBrawlLevelPassed;
			return true;
		case "OnSolarSchoolItemTipsRefreshed":
			value = ELevelGeneralCondition.OnSolarSchoolItemTipsRefreshed;
			return true;
		case "CheckRoleTowerEquippedToken":
			value = ELevelGeneralCondition.CheckRoleTowerEquippedToken;
			return true;
		case "CheckRoleTowerCurrentStage":
			value = ELevelGeneralCondition.CheckRoleTowerCurrentStage;
			return true;
		case "CheckRoleTowerEchoLevel":
			value = ELevelGeneralCondition.CheckRoleTowerEchoLevel;
			return true;
		case "CheckActivityCondition":
			value = ELevelGeneralCondition.CheckActivityCondition;
			return true;
		case "OnCommonChildViewShowDone":
			value = ELevelGeneralCondition.OnCommonChildViewShowDone;
			return true;
		case "CheckPlayerInOpenArea":
			value = ELevelGeneralCondition.CheckPlayerInOpenArea;
			return true;
		case "CheckIsOnMecha":
			value = ELevelGeneralCondition.CheckIsOnMecha;
			return true;
		case "CheckCanUseMechaSkill":
			value = ELevelGeneralCondition.CheckCanUseMechaSkill;
			return true;
		default:
			value = ELevelGeneralCondition.DistanceLess;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[298]
		{
			"DistanceLess", "SelfTagCheck", "ItemCheck", "CheckItemWithOperator", "CheckDis", "TargetTagCheck", "CheckOnTrap", "CheckDirection", "QuestState", "CheckStrikeInfo",
			"CheckLevel", "CheckLevelOp", "CheckGuideStatus", "CheckCharacterTag", "CheckCharacterTagByEvent", "CheckCharacterTagNotByEvent", "CheckCharacterVehicleTagByEvent", "CheckCharacterVehicleTagNotByEvent", "DragonPoolState", "SceneStepState",
			"CheckTeleportStatus", "RoleLevel", "CheckRoleLevel", "CheckRoleOwned", "RoleBreach", "SelfGameplayTagCheck", "CheckInTodTimeSpan", "CheckEntityCommonTag", "IsPlayer", "CheckEntityConfigId",
			"CheckSelfEntityCommonTag", "CheckInstanceEntranceUnlockStatus", "CheckOriginWorldLevel", "CheckCurWorldLevel", "CheckCurWorldLevelOp", "StartShootTarget", "CheckInstanceState", "CheckInstanceMatchAble", "MoveStateCheck", "LevelConditionCheckBuff",
			"CheckUIState", "CheckUIOpen", "CheckUIOpenDone", "CheckUIShowDone", "CheckInputAction", "CheckClientUseSkill", "CheckClientUseVisionSkill", "CheckBattleRole", "OnQteStart", "CheckInQte",
			"CheckEquippedPhantom", "CheckEnemyBuff", "CheckEnemyTag", "CheckSkillPoint", "CheckExploreSkill", "CheckFightEnergyBar", "CheckFightEnergyBall", "FunctionUnlock", "GetNewItem", "HarmonyQte",
			"GetWhichRole", "HpLowerThan", "FightWithMonster", "PawnInRange", "SlotOfCurrentRole", "PhantomTargetLevel", "CheckClientQuest", "CheckClientQuestNode", "PhantomMaxLevel", "RoleTargetLevel",
			"RoleSkillTargetLevel", "BattleRoleIsNot", "BattleRoleWeaponType", "FormationAnyRoleDead", "ComboTeachingState", "OnViewClose", "OnPlayerUseSkill", "OnSkillButtonDataRefresh", "FinishGuideStepByEvent", "PlayerRevive",
			"CheckTeamRoleCouldLevelUp", "CheckTeamWeaponCouldLevelUp", "ClientCalabashLevel", "TeamRoleLevel", "TeamWeaponLevel", "TeamCouldEquipPhantom", "CheckAnyPhantomCouldUpdate", "CheckAnyRoleFullPhantom", "CheckRolePhantomNum", "CheckItemCountByType",
			"CheckRouletteEquipItemId", "CheckVisionIntensifyTabOpen", "CheckAccountSettingOpen", "CheckOnTreasureBoxOpen", "CheckWeaponCount", "CheckOnCostInsufficient", "CheckRangeByPbDataId", "CheckDungeonId", "CheckRogueTerm", "CheckTeleportTypeUnlock",
			"CheckTypeItemPickUp", "CheckDungeonFinished", "CheckRogueCanUnlockSkill", "CheckPositionRolePhantomSkillEquip", "CheckHasFirstPhantomAtPosition", "CheckWorldMapSecondaryUiOpened", "CheckHasUnlockAffixInBossRush", "OnChangeBossRushBuff", "RoguelikeHasSelectEntryAndShow", "CheckActivityOpen",
			"CheckHasSkinInRoleSkinSubView", "OnTakingPhoto", "HasNotInvitedRoleInSpring25", "CheckMapFocusByQuestId", "OnWorldMapGravityBtnShow", "PickupInTowerDefenceBattle", "CheckOnSelectMenuMainType", "OnShowPhantomInFormation", "ForMoonChasingCheckTargetBuiltCount", "ForMoonChasingCheckHasCanLevelUpBuilding",
			"ForMoonChasingCheckNeedBranch", "ForMoonChasingCheckHasNotFinishedTask", "ForMoonChasingCheckTaskState", "ForMoonChasingCheckMainlineTaskDone", "ForMoonChasingOpenInteractive", "CheckPureModeWhenBattleViewActive", "OnActivitySubViewDone", "CheckLockEnemyMode", "CheckIsShowProgressBarInMapExploreDetailView", "CheckIsMulti",
			"CheckFishingRoleTechViewOpen", "CheckFishingDockyardItemTipsShown", "CheckShipTowerTeamOpen", "CheckDockyardWareHouseHasItem", "CheckFishingQteBtnHitValidArea", "OnFishingQteScoreReachedMaximum", "CheckFishingTechUnlock", "OnFishingBackpackBtnStateChange", "CheckFishingEntrustState", "CheckFishingWareHouseItemListLength",
			"CheckCurFishingEntrustAvailablePeriod", "OnTreasureCompassUnitShow", "OnFishingBackpackQuickSellToggleShow", "HideSettingInCloudGame", "OnPlayerTitleUnlock", "CheckDangoMonopolyHasFinishedRound", "OnDangoMonopolyMoveStop", "OnDangoMonopolyViewShowProcessEnd", "OnDangoAbyssPluginRoleSelect", "CheckDangoMatchState",
			"CheckDangoMatchPlayerNumType", "OnEnterDangoMatchView", "OnDangoMonopolyViewStart", "OnCiacconaAvgInspirationChoiceShow", "OnCiacconaChapterFirstStart", "OnCiacconaChapterRestart", "OnMovieRogueInfoRefreshWithMultipleEnds", "CheckMovieRogueFinishedEndingCount", "OnDangoAbyssEnterWithTeamExploreBtn", "OnDangoAbyssEquipPluginWithValidChange",
			"OnDangoAbyssEquipPluginWithInvalid", "OnMovieRogueLinkRefresh", "OnMovieRogueMapMoveEnd", "OnMapRogueEventDetailShow", "CheckMapRogueEventDetailShow", "OnDangoMonopolyCameraFocusOnMainDango", "CheckDangoAbyssProgress", "CheckDangoAbyssHasItemByType", "CheckDangoMatchFinalEnd", "CheckGridHasExplored",
			"GolemHackingID", "WeeklyChallengeOpen", "OnUiTabViewShow", "OnNewViewCovered", "OnHandCardsShow", "OnCardDetailShowWithFactor", "OnMonsterNumReachLimit", "OnGetSpCard", "CheckPhantomArenaChallengeId", "CheckClientQuestNodeStatus",
			"CheckAnyMoraleAreaFinishWithReward", "OnMoraleTempExpItemShow", "OnPhantomArenaChildViewShow", "CheckNoMoraleAreaFinished", "CheckRedNameBossCanChallenge", "OnDiceGameRollSettled", "OnDiceGameRoundIntroFinished", "CheckDiceGameLevelPassed", "CheckDiceGameNpcSparringUnlocked", "CheckInDiceGameLevel",
			"CheckDiceGameCoreBadgeEquipped", "OnFloroRanchCardCountReachTarget", "CheckFloroRanchRound", "FloroRanchActivityID", "CheckFloroRanchHasTechCanUnlock", "OnKingShipFirstAttrShow", "OnKingShipAllAttrShown", "OnFloroRanchSettleViewOpenWithEndlessMode", "CheckFloroRanchLevel", "OnFloroRanchStageStartTaskFinish",
			"CheckTrapDefenseTalentCanUnlock", "CheckTrapDefenseHasCanUpgradeMachine", "OnTrapDefenseAuxiliaryMachineUpgradeToMax", "OnTrapDefenseMachineCanChooseBranch", "CheckTrapDefenseLevelFinish", "CheckTrapDefenseRogueUnlock", "OnTrapDefenseBuffGroupUpgrade", "TrapDefenseTotalStar", "TrapDefensePassFullStar", "TrapDefenseChallengeStar",
			"OnTrapDefenseBuildingDevelopPreviewBtnShow", "OnTrapDefenseDeployingBuilding", "OnTrapDefenseBuildingDevelopBottomLayoutShow", "CheckTrapDefenseMachineLevel", "CheckTrapDefenseTalentUnlock", "OnTrapDefenseMainLevelViewOpen", "OnVisionIntensifyViewShow", "OnSurvivorsRogueEndlessToggleShow", "OnSurvivorsRogueComboBuffShow", "CheckFightPhotoHasTarget",
			"CheckFightPhotoLevelFinished", "CheckCalabashChildFunctionOpen", "OnSurvivorsRoguePopViewRefresh", "CheckSurvivorRogueTalentCanUnlock", "CheckSurvivorRogueHasWeaponBond", "OnSurvivorsRogueWeaponDetailTabViewShow", "AlwaysFalse", "OnEnterOrExitBattle", "OnHonamiStoryLifeSupportChange", "OnPickUpHonamiStoryItem",
			"OnSceneItemDurabilityEmpty", "CheckPickUpHonamiStoryItemType", "IsHasRecommendRecActivity", "CheckMotorMovieModeStateChange", "OnMotorMusicPlayerShow", "OnMapCustomMarkPanelShow", "OnPhantomArenaChooseCardPanelShow", "OnPhantomArenaDiscardCardPanelShow", "OnMotorDiyViewShow", "OnPhantomArenaPlayFieldEffect",
			"OnRollBlockDifficultyChanged", "CheckDungeonTypes", "OnEnterWheelTowerEndlessMode", "CheckWheelTowerEndlessMode", "OnGuideTriggerEvent", "CheckUiItemShow", "CheckExploreSkillFlag", "CheckGuessJokerRound", "CheckMotorFightLevelFinished", "CheckEncircleChallengeId",
			"CheckCommonHeadStateDefenseRefreshOutsideInstance", "CheckFunctionItemInCurrentPage", "OnFlagChallengeCalculatedLevelOver", "CheckTetrisLevelId", "CheckRhythmShipSubLevelHasRank", "CheckDropCatchGameplayId", "CheckTetrisScore", "CheckNewPlayerSupportV2", "CheckPinballLevelPass", "CheckPinballWeaponCount",
			"OnNormalTopViewChange", "CheckPopIsTargetOrEmpty", "CheckKurotatoLevelWave", "CheckKurotatoLevelFinished", "CheckTrialRole", "CheckInteractiveItemsFunctionEnable", "CheckPhantomTeam", "CheckTrialAssist", "CheckQuestClosedSegment", "CheckGameplayClosedSegment",
			"CheckOperationRestrict", "CheckCameraMode", "CheckCharacterMotionState", "CheckCharacterTagsRestrict", "CheckInteracting", "CheckRoverlikeInstPassed", "CheckSubPackageDownLoadBtnShow", "CheckFightSpecialEnergyFull", "CheckNewbieGuideV2", "CheckFormationViewDimension",
			"CheckGiantCanChangeMood", "CheckInMatchThreeLevel", "CheckMatchThreeLevelUnlocked", "CheckMatchThreeSmallSkillCharged", "CheckMatchThreeBoardHasComponent", "OnDangoBrawlBackpackAddItem", "CheckDangoBrawlLevelRound", "OnDangoBrawlHasCombinableItem", "CheckDangoBrawlLevelPassed", "OnSolarSchoolItemTipsRefreshed",
			"CheckRoleTowerEquippedToken", "CheckRoleTowerCurrentStage", "CheckRoleTowerEchoLevel", "CheckActivityCondition", "OnCommonChildViewShowDone", "CheckPlayerInOpenArea", "CheckIsOnMecha", "CheckCanUseMechaSkill"
		};
	}

	public static ELevelGeneralCondition[] GetValues()
	{
		return new ELevelGeneralCondition[298]
		{
			ELevelGeneralCondition.DistanceLess,
			ELevelGeneralCondition.SelfTagCheck,
			ELevelGeneralCondition.ItemCheck,
			ELevelGeneralCondition.CheckItemWithOperator,
			ELevelGeneralCondition.CheckDis,
			ELevelGeneralCondition.TargetTagCheck,
			ELevelGeneralCondition.CheckOnTrap,
			ELevelGeneralCondition.CheckDirection,
			ELevelGeneralCondition.QuestState,
			ELevelGeneralCondition.CheckStrikeInfo,
			ELevelGeneralCondition.CheckLevel,
			ELevelGeneralCondition.CheckLevelOp,
			ELevelGeneralCondition.CheckGuideStatus,
			ELevelGeneralCondition.CheckCharacterTag,
			ELevelGeneralCondition.CheckCharacterTagByEvent,
			ELevelGeneralCondition.CheckCharacterTagNotByEvent,
			ELevelGeneralCondition.CheckCharacterVehicleTagByEvent,
			ELevelGeneralCondition.CheckCharacterVehicleTagNotByEvent,
			ELevelGeneralCondition.DragonPoolState,
			ELevelGeneralCondition.SceneStepState,
			ELevelGeneralCondition.CheckTeleportStatus,
			ELevelGeneralCondition.RoleLevel,
			ELevelGeneralCondition.CheckRoleLevel,
			ELevelGeneralCondition.CheckRoleOwned,
			ELevelGeneralCondition.RoleBreach,
			ELevelGeneralCondition.SelfGameplayTagCheck,
			ELevelGeneralCondition.CheckInTodTimeSpan,
			ELevelGeneralCondition.CheckSceneItemTag,
			ELevelGeneralCondition.IsPlayer,
			ELevelGeneralCondition.CheckEntityConfigId,
			ELevelGeneralCondition.CheckSelfEntityCommonTag,
			ELevelGeneralCondition.CheckInstanceEntranceUnlockStatus,
			ELevelGeneralCondition.CheckOriginWorldLevel,
			ELevelGeneralCondition.CheckCurWorldLevel,
			ELevelGeneralCondition.CheckCurWorldLevelOp,
			ELevelGeneralCondition.StartShootTarget,
			ELevelGeneralCondition.CheckInstanceState,
			ELevelGeneralCondition.CheckInstanceMatchAble,
			ELevelGeneralCondition.MoveStateCheck,
			ELevelGeneralCondition.CheckBuff,
			ELevelGeneralCondition.CheckUIState,
			ELevelGeneralCondition.CheckUIOpen,
			ELevelGeneralCondition.CheckUIOpenDone,
			ELevelGeneralCondition.CheckUIShowDone,
			ELevelGeneralCondition.CheckInputAction,
			ELevelGeneralCondition.CheckClientUseSkill,
			ELevelGeneralCondition.CheckClientUseVisionSkill,
			ELevelGeneralCondition.CheckBattleRole,
			ELevelGeneralCondition.OnQteStart,
			ELevelGeneralCondition.CheckInQte,
			ELevelGeneralCondition.CheckEquippedPhantom,
			ELevelGeneralCondition.CheckEnemyBuff,
			ELevelGeneralCondition.CheckEnemyTag,
			ELevelGeneralCondition.CheckSkillPoint,
			ELevelGeneralCondition.CheckExploreSkill,
			ELevelGeneralCondition.CheckFightEnergyBar,
			ELevelGeneralCondition.CheckFightEnergyBall,
			ELevelGeneralCondition.FunctionUnlock,
			ELevelGeneralCondition.GetNewItem,
			ELevelGeneralCondition.HarmonyQte,
			ELevelGeneralCondition.GetWhichRole,
			ELevelGeneralCondition.HpLowerThan,
			ELevelGeneralCondition.FightWithMonster,
			ELevelGeneralCondition.PawnInRange,
			ELevelGeneralCondition.SlotOfCurrentRole,
			ELevelGeneralCondition.PhantomTargetLevel,
			ELevelGeneralCondition.CheckClientQuest,
			ELevelGeneralCondition.CheckClientQuestNode,
			ELevelGeneralCondition.PhantomMaxLevel,
			ELevelGeneralCondition.RoleTargetLevel,
			ELevelGeneralCondition.RoleSkillTargetLevel,
			ELevelGeneralCondition.BattleRoleIsNot,
			ELevelGeneralCondition.BattleRoleWeaponType,
			ELevelGeneralCondition.FormationAnyRoleDead,
			ELevelGeneralCondition.ComboTeachingState,
			ELevelGeneralCondition.OnViewClose,
			ELevelGeneralCondition.OnPlayerUseSkill,
			ELevelGeneralCondition.OnSkillButtonDataRefresh,
			ELevelGeneralCondition.FinishGuideStepByEvent,
			ELevelGeneralCondition.PlayerRevive,
			ELevelGeneralCondition.CheckTeamRoleCouldLevelUp,
			ELevelGeneralCondition.CheckTeamWeaponCouldLevelUp,
			ELevelGeneralCondition.ClientCalabashLevel,
			ELevelGeneralCondition.TeamRoleLevel,
			ELevelGeneralCondition.TeamWeaponLevel,
			ELevelGeneralCondition.TeamCouldEquipPhantom,
			ELevelGeneralCondition.CheckAnyPhantomCouldUpdate,
			ELevelGeneralCondition.CheckAnyRoleFullPhantom,
			ELevelGeneralCondition.CheckRolePhantomNum,
			ELevelGeneralCondition.CheckItemCountByType,
			ELevelGeneralCondition.CheckRouletteEquipItemId,
			ELevelGeneralCondition.CheckVisionIntensifyTabOpen,
			ELevelGeneralCondition.CheckAccountSettingOpen,
			ELevelGeneralCondition.CheckOnTreasureBoxOpen,
			ELevelGeneralCondition.CheckWeaponCount,
			ELevelGeneralCondition.CheckOnCostInsufficient,
			ELevelGeneralCondition.CheckRangeByPbDataId,
			ELevelGeneralCondition.CheckDungeonId,
			ELevelGeneralCondition.CheckRogueTerm,
			ELevelGeneralCondition.CheckTeleportTypeUnlock,
			ELevelGeneralCondition.CheckTypeItemPickUp,
			ELevelGeneralCondition.CheckDungeonFinished,
			ELevelGeneralCondition.CheckRogueCanUnlockSkill,
			ELevelGeneralCondition.CheckPositionRolePhantomSkillEquip,
			ELevelGeneralCondition.CheckHasFirstPhantomAtPosition,
			ELevelGeneralCondition.CheckWorldMapSecondaryUiOpened,
			ELevelGeneralCondition.CheckHasUnlockAffixInBossRush,
			ELevelGeneralCondition.OnChangeBossRushBuff,
			ELevelGeneralCondition.RoguelikeHasSelectEntryAndShow,
			ELevelGeneralCondition.CheckActivityOpen,
			ELevelGeneralCondition.CheckHasSkinInRoleSkinSubView,
			ELevelGeneralCondition.OnTakingPhoto,
			ELevelGeneralCondition.HasNotInvitedRoleInSpring25,
			ELevelGeneralCondition.CheckMapFocusByQuestId,
			ELevelGeneralCondition.OnWorldMapGravityBtnShow,
			ELevelGeneralCondition.PickupInTowerDefenceBattle,
			ELevelGeneralCondition.CheckOnSelectMenuMainType,
			ELevelGeneralCondition.OnShowPhantomInFormation,
			ELevelGeneralCondition.ForMoonChasingCheckTargetBuiltCount,
			ELevelGeneralCondition.ForMoonChasingCheckHasCanLevelUpBuilding,
			ELevelGeneralCondition.ForMoonChasingCheckNeedBranch,
			ELevelGeneralCondition.ForMoonChasingCheckHasNotFinishedTask,
			ELevelGeneralCondition.ForMoonChasingCheckTaskState,
			ELevelGeneralCondition.ForMoonChasingCheckMainlineTaskDone,
			ELevelGeneralCondition.ForMoonChasingOpenInteractive,
			ELevelGeneralCondition.CheckPureModeWhenBattleViewActive,
			ELevelGeneralCondition.OnActivitySubViewDone,
			ELevelGeneralCondition.CheckLockEnemyMode,
			ELevelGeneralCondition.CheckIsShowProgressBarInMapExploreDetailView,
			ELevelGeneralCondition.CheckIsMulti,
			ELevelGeneralCondition.CheckFishingRoleTechViewOpen,
			ELevelGeneralCondition.CheckFishingDockyardItemTipsShown,
			ELevelGeneralCondition.CheckShipTowerTeamOpen,
			ELevelGeneralCondition.CheckDockyardWareHouseHasItem,
			ELevelGeneralCondition.CheckFishingQteBtnHitValidArea,
			ELevelGeneralCondition.OnFishingQteScoreReachedMaximum,
			ELevelGeneralCondition.CheckFishingTechUnlock,
			ELevelGeneralCondition.OnFishingBackpackBtnStateChange,
			ELevelGeneralCondition.CheckFishingEntrustState,
			ELevelGeneralCondition.CheckFishingWareHouseItemListLength,
			ELevelGeneralCondition.CheckCurFishingEntrustAvailablePeriod,
			ELevelGeneralCondition.OnTreasureCompassUnitShow,
			ELevelGeneralCondition.OnFishingBackpackQuickSellToggleShow,
			ELevelGeneralCondition.HideSettingInCloudGame,
			ELevelGeneralCondition.OnPlayerTitleUnlock,
			ELevelGeneralCondition.CheckDangoMonopolyHasFinishedRound,
			ELevelGeneralCondition.OnDangoMonopolyMoveStop,
			ELevelGeneralCondition.OnDangoMonopolyViewShowProcessEnd,
			ELevelGeneralCondition.OnDangoAbyssPluginRoleSelect,
			ELevelGeneralCondition.CheckDangoMatchState,
			ELevelGeneralCondition.CheckDangoMatchPlayerNumType,
			ELevelGeneralCondition.OnEnterDangoMatchView,
			ELevelGeneralCondition.OnDangoMonopolyViewStart,
			ELevelGeneralCondition.OnCiacconaAvgInspirationChoiceShow,
			ELevelGeneralCondition.OnCiacconaChapterFirstStart,
			ELevelGeneralCondition.OnCiacconaChapterRestart,
			ELevelGeneralCondition.OnMovieRogueInfoRefreshWithMultipleEnds,
			ELevelGeneralCondition.CheckMovieRogueFinishedEndingCount,
			ELevelGeneralCondition.OnDangoAbyssEnterWithTeamExploreBtn,
			ELevelGeneralCondition.OnDangoAbyssEquipPluginWithValidChange,
			ELevelGeneralCondition.OnDangoAbyssEquipPluginWithInvalid,
			ELevelGeneralCondition.OnMovieRogueLinkRefresh,
			ELevelGeneralCondition.OnMovieRogueMapMoveEnd,
			ELevelGeneralCondition.OnMapRogueEventDetailShow,
			ELevelGeneralCondition.CheckMapRogueEventDetailShow,
			ELevelGeneralCondition.OnDangoMonopolyCameraFocusOnMainDango,
			ELevelGeneralCondition.CheckDangoAbyssProgress,
			ELevelGeneralCondition.CheckDangoAbyssHasItemByType,
			ELevelGeneralCondition.CheckDangoMatchFinalEnd,
			ELevelGeneralCondition.CheckGridHasExplored,
			ELevelGeneralCondition.GolemHackingID,
			ELevelGeneralCondition.WeeklyChallengeOpen,
			ELevelGeneralCondition.OnUiTabViewShow,
			ELevelGeneralCondition.OnNewViewCovered,
			ELevelGeneralCondition.OnHandCardsShow,
			ELevelGeneralCondition.OnCardDetailShowWithFactor,
			ELevelGeneralCondition.OnMonsterNumReachLimit,
			ELevelGeneralCondition.OnGetSpCard,
			ELevelGeneralCondition.CheckPhantomArenaChallengeId,
			ELevelGeneralCondition.CheckClientQuestNodeStatus,
			ELevelGeneralCondition.CheckAnyMoraleAreaFinishWithReward,
			ELevelGeneralCondition.OnMoraleTempExpItemShow,
			ELevelGeneralCondition.OnPhantomArenaChildViewShow,
			ELevelGeneralCondition.CheckNoMoraleAreaFinished,
			ELevelGeneralCondition.CheckRedNameBossCanChallenge,
			ELevelGeneralCondition.OnDiceGameRollSettled,
			ELevelGeneralCondition.OnDiceGameRoundIntroFinished,
			ELevelGeneralCondition.CheckDiceGameLevelPassed,
			ELevelGeneralCondition.CheckDiceGameNpcSparringUnlocked,
			ELevelGeneralCondition.CheckInDiceGameLevel,
			ELevelGeneralCondition.CheckDiceGameCoreBadgeEquipped,
			ELevelGeneralCondition.OnFloroRanchCardCountReachTarget,
			ELevelGeneralCondition.CheckFloroRanchRound,
			ELevelGeneralCondition.FloroRanchActivityID,
			ELevelGeneralCondition.CheckFloroRanchHasTechCanUnlock,
			ELevelGeneralCondition.OnKingShipFirstAttrShow,
			ELevelGeneralCondition.OnKingShipAllAttrShown,
			ELevelGeneralCondition.OnFloroRanchSettleViewOpenWithEndlessMode,
			ELevelGeneralCondition.CheckFloroRanchLevel,
			ELevelGeneralCondition.OnFloroRanchStageStartTaskFinish,
			ELevelGeneralCondition.CheckTrapDefenseTalentCanUnlock,
			ELevelGeneralCondition.CheckTrapDefenseHasCanUpgradeMachine,
			ELevelGeneralCondition.OnTrapDefenseAuxiliaryMachineUpgradeToMax,
			ELevelGeneralCondition.OnTrapDefenseMachineCanChooseBranch,
			ELevelGeneralCondition.CheckTrapDefenseLevelFinish,
			ELevelGeneralCondition.CheckTrapDefenseRogueUnlock,
			ELevelGeneralCondition.OnTrapDefenseBuffGroupUpgrade,
			ELevelGeneralCondition.TrapDefenseTotalStar,
			ELevelGeneralCondition.TrapDefensePassFullStar,
			ELevelGeneralCondition.TrapDefenseChallengeStar,
			ELevelGeneralCondition.OnTrapDefenseBuildingDevelopPreviewBtnShow,
			ELevelGeneralCondition.OnTrapDefenseDeployingBuilding,
			ELevelGeneralCondition.OnTrapDefenseBuildingDevelopBottomLayoutShow,
			ELevelGeneralCondition.CheckTrapDefenseMachineLevel,
			ELevelGeneralCondition.CheckTrapDefenseTalentUnlock,
			ELevelGeneralCondition.OnTrapDefenseMainLevelViewOpen,
			ELevelGeneralCondition.OnVisionIntensifyViewShow,
			ELevelGeneralCondition.OnSurvivorsRogueEndlessToggleShow,
			ELevelGeneralCondition.OnSurvivorsRogueComboBuffShow,
			ELevelGeneralCondition.CheckFightPhotoHasTarget,
			ELevelGeneralCondition.CheckFightPhotoLevelFinished,
			ELevelGeneralCondition.CheckCalabashChildFunctionOpen,
			ELevelGeneralCondition.OnSurvivorsRoguePopViewRefresh,
			ELevelGeneralCondition.CheckSurvivorRogueTalentCanUnlock,
			ELevelGeneralCondition.CheckSurvivorRogueHasWeaponBond,
			ELevelGeneralCondition.OnSurvivorsRogueWeaponDetailTabViewShow,
			ELevelGeneralCondition.AlwaysFalse,
			ELevelGeneralCondition.OnEnterOrExitBattle,
			ELevelGeneralCondition.OnHonamiStoryLifeSupportChange,
			ELevelGeneralCondition.OnPickUpHonamiStoryItem,
			ELevelGeneralCondition.OnSceneItemDurabilityEmpty,
			ELevelGeneralCondition.CheckPickUpHonamiStoryItemType,
			ELevelGeneralCondition.IsHasRecommendRecActivity,
			ELevelGeneralCondition.CheckMotorMovieModeStateChange,
			ELevelGeneralCondition.OnMotorMusicPlayerShow,
			ELevelGeneralCondition.OnMapCustomMarkPanelShow,
			ELevelGeneralCondition.OnPhantomArenaChooseCardPanelShow,
			ELevelGeneralCondition.OnPhantomArenaDiscardCardPanelShow,
			ELevelGeneralCondition.OnMotorDiyViewShow,
			ELevelGeneralCondition.OnPhantomArenaPlayFieldEffect,
			ELevelGeneralCondition.OnRollBlockDifficultyChanged,
			ELevelGeneralCondition.CheckDungeonTypes,
			ELevelGeneralCondition.OnEnterWheelTowerEndlessMode,
			ELevelGeneralCondition.CheckWheelTowerEndlessMode,
			ELevelGeneralCondition.OnGuideTriggerEvent,
			ELevelGeneralCondition.CheckUiItemShow,
			ELevelGeneralCondition.CheckExploreSkillFlag,
			ELevelGeneralCondition.CheckGuessJokerRound,
			ELevelGeneralCondition.CheckMotorFightLevelFinished,
			ELevelGeneralCondition.CheckEncircleChallengeId,
			ELevelGeneralCondition.CheckCommonHeadStateDefenseRefreshOutsideInstance,
			ELevelGeneralCondition.CheckFunctionItemInCurrentPage,
			ELevelGeneralCondition.OnFlagChallengeCalculatedLevelOver,
			ELevelGeneralCondition.CheckTetrisLevelId,
			ELevelGeneralCondition.CheckRhythmShipSubLevelHasRank,
			ELevelGeneralCondition.CheckDropCatchGameplayId,
			ELevelGeneralCondition.CheckTetrisScore,
			ELevelGeneralCondition.CheckNewPlayerSupportV2,
			ELevelGeneralCondition.CheckPinballLevelPass,
			ELevelGeneralCondition.CheckPinballWeaponCount,
			ELevelGeneralCondition.OnNormalTopViewChange,
			ELevelGeneralCondition.CheckPopIsTargetOrEmpty,
			ELevelGeneralCondition.CheckKurotatoLevelWave,
			ELevelGeneralCondition.CheckKurotatoLevelFinished,
			ELevelGeneralCondition.CheckTrialRole,
			ELevelGeneralCondition.CheckInteractiveItemsFunctionEnable,
			ELevelGeneralCondition.CheckPhantomTeam,
			ELevelGeneralCondition.CheckTrialAssist,
			ELevelGeneralCondition.CheckQuestClosedSegment,
			ELevelGeneralCondition.CheckGameplayClosedSegment,
			ELevelGeneralCondition.CheckOperationRestrict,
			ELevelGeneralCondition.CheckCameraMode,
			ELevelGeneralCondition.CheckCharacterMotionState,
			ELevelGeneralCondition.CheckCharacterTagsRestrict,
			ELevelGeneralCondition.CheckInteracting,
			ELevelGeneralCondition.CheckRoverlikeInstPassed,
			ELevelGeneralCondition.CheckSubPackageDownLoadBtnShow,
			ELevelGeneralCondition.CheckFightSpecialEnergyFull,
			ELevelGeneralCondition.CheckNewbieGuideV2,
			ELevelGeneralCondition.CheckFormationViewDimension,
			ELevelGeneralCondition.CheckGiantCanChangeMood,
			ELevelGeneralCondition.CheckInMatchThreeLevel,
			ELevelGeneralCondition.CheckMatchThreeLevelUnlocked,
			ELevelGeneralCondition.CheckMatchThreeSmallSkillCharged,
			ELevelGeneralCondition.CheckMatchThreeBoardHasComponent,
			ELevelGeneralCondition.OnDangoBrawlBackpackAddItem,
			ELevelGeneralCondition.CheckDangoBrawlLevelRound,
			ELevelGeneralCondition.OnDangoBrawlHasCombinableItem,
			ELevelGeneralCondition.CheckDangoBrawlLevelPassed,
			ELevelGeneralCondition.OnSolarSchoolItemTipsRefreshed,
			ELevelGeneralCondition.CheckRoleTowerEquippedToken,
			ELevelGeneralCondition.CheckRoleTowerCurrentStage,
			ELevelGeneralCondition.CheckRoleTowerEchoLevel,
			ELevelGeneralCondition.CheckActivityCondition,
			ELevelGeneralCondition.OnCommonChildViewShowDone,
			ELevelGeneralCondition.CheckPlayerInOpenArea,
			ELevelGeneralCondition.CheckIsOnMecha,
			ELevelGeneralCondition.CheckCanUseMechaSkill
		};
	}

	public static string[] GetNames()
	{
		return new string[298]
		{
			"DistanceLess", "SelfTagCheck", "ItemCheck", "CheckItemWithOperator", "CheckDis", "TargetTagCheck", "CheckOnTrap", "CheckDirection", "QuestState", "CheckStrikeInfo",
			"CheckLevel", "CheckLevelOp", "CheckGuideStatus", "CheckCharacterTag", "CheckCharacterTagByEvent", "CheckCharacterTagNotByEvent", "CheckCharacterVehicleTagByEvent", "CheckCharacterVehicleTagNotByEvent", "DragonPoolState", "SceneStepState",
			"CheckTeleportStatus", "RoleLevel", "CheckRoleLevel", "CheckRoleOwned", "RoleBreach", "SelfGameplayTagCheck", "CheckInTodTimeSpan", "CheckSceneItemTag", "IsPlayer", "CheckEntityConfigId",
			"CheckSelfEntityCommonTag", "CheckInstanceEntranceUnlockStatus", "CheckOriginWorldLevel", "CheckCurWorldLevel", "CheckCurWorldLevelOp", "StartShootTarget", "CheckInstanceState", "CheckInstanceMatchAble", "MoveStateCheck", "CheckBuff",
			"CheckUIState", "CheckUIOpen", "CheckUIOpenDone", "CheckUIShowDone", "CheckInputAction", "CheckClientUseSkill", "CheckClientUseVisionSkill", "CheckBattleRole", "OnQteStart", "CheckInQte",
			"CheckEquippedPhantom", "CheckEnemyBuff", "CheckEnemyTag", "CheckSkillPoint", "CheckExploreSkill", "CheckFightEnergyBar", "CheckFightEnergyBall", "FunctionUnlock", "GetNewItem", "HarmonyQte",
			"GetWhichRole", "HpLowerThan", "FightWithMonster", "PawnInRange", "SlotOfCurrentRole", "PhantomTargetLevel", "CheckClientQuest", "CheckClientQuestNode", "PhantomMaxLevel", "RoleTargetLevel",
			"RoleSkillTargetLevel", "BattleRoleIsNot", "BattleRoleWeaponType", "FormationAnyRoleDead", "ComboTeachingState", "OnViewClose", "OnPlayerUseSkill", "OnSkillButtonDataRefresh", "FinishGuideStepByEvent", "PlayerRevive",
			"CheckTeamRoleCouldLevelUp", "CheckTeamWeaponCouldLevelUp", "ClientCalabashLevel", "TeamRoleLevel", "TeamWeaponLevel", "TeamCouldEquipPhantom", "CheckAnyPhantomCouldUpdate", "CheckAnyRoleFullPhantom", "CheckRolePhantomNum", "CheckItemCountByType",
			"CheckRouletteEquipItemId", "CheckVisionIntensifyTabOpen", "CheckAccountSettingOpen", "CheckOnTreasureBoxOpen", "CheckWeaponCount", "CheckOnCostInsufficient", "CheckRangeByPbDataId", "CheckDungeonId", "CheckRogueTerm", "CheckTeleportTypeUnlock",
			"CheckTypeItemPickUp", "CheckDungeonFinished", "CheckRogueCanUnlockSkill", "CheckPositionRolePhantomSkillEquip", "CheckHasFirstPhantomAtPosition", "CheckWorldMapSecondaryUiOpened", "CheckHasUnlockAffixInBossRush", "OnChangeBossRushBuff", "RoguelikeHasSelectEntryAndShow", "CheckActivityOpen",
			"CheckHasSkinInRoleSkinSubView", "OnTakingPhoto", "HasNotInvitedRoleInSpring25", "CheckMapFocusByQuestId", "OnWorldMapGravityBtnShow", "PickupInTowerDefenceBattle", "CheckOnSelectMenuMainType", "OnShowPhantomInFormation", "ForMoonChasingCheckTargetBuiltCount", "ForMoonChasingCheckHasCanLevelUpBuilding",
			"ForMoonChasingCheckNeedBranch", "ForMoonChasingCheckHasNotFinishedTask", "ForMoonChasingCheckTaskState", "ForMoonChasingCheckMainlineTaskDone", "ForMoonChasingOpenInteractive", "CheckPureModeWhenBattleViewActive", "OnActivitySubViewDone", "CheckLockEnemyMode", "CheckIsShowProgressBarInMapExploreDetailView", "CheckIsMulti",
			"CheckFishingRoleTechViewOpen", "CheckFishingDockyardItemTipsShown", "CheckShipTowerTeamOpen", "CheckDockyardWareHouseHasItem", "CheckFishingQteBtnHitValidArea", "OnFishingQteScoreReachedMaximum", "CheckFishingTechUnlock", "OnFishingBackpackBtnStateChange", "CheckFishingEntrustState", "CheckFishingWareHouseItemListLength",
			"CheckCurFishingEntrustAvailablePeriod", "OnTreasureCompassUnitShow", "OnFishingBackpackQuickSellToggleShow", "HideSettingInCloudGame", "OnPlayerTitleUnlock", "CheckDangoMonopolyHasFinishedRound", "OnDangoMonopolyMoveStop", "OnDangoMonopolyViewShowProcessEnd", "OnDangoAbyssPluginRoleSelect", "CheckDangoMatchState",
			"CheckDangoMatchPlayerNumType", "OnEnterDangoMatchView", "OnDangoMonopolyViewStart", "OnCiacconaAvgInspirationChoiceShow", "OnCiacconaChapterFirstStart", "OnCiacconaChapterRestart", "OnMovieRogueInfoRefreshWithMultipleEnds", "CheckMovieRogueFinishedEndingCount", "OnDangoAbyssEnterWithTeamExploreBtn", "OnDangoAbyssEquipPluginWithValidChange",
			"OnDangoAbyssEquipPluginWithInvalid", "OnMovieRogueLinkRefresh", "OnMovieRogueMapMoveEnd", "OnMapRogueEventDetailShow", "CheckMapRogueEventDetailShow", "OnDangoMonopolyCameraFocusOnMainDango", "CheckDangoAbyssProgress", "CheckDangoAbyssHasItemByType", "CheckDangoMatchFinalEnd", "CheckGridHasExplored",
			"GolemHackingID", "WeeklyChallengeOpen", "OnUiTabViewShow", "OnNewViewCovered", "OnHandCardsShow", "OnCardDetailShowWithFactor", "OnMonsterNumReachLimit", "OnGetSpCard", "CheckPhantomArenaChallengeId", "CheckClientQuestNodeStatus",
			"CheckAnyMoraleAreaFinishWithReward", "OnMoraleTempExpItemShow", "OnPhantomArenaChildViewShow", "CheckNoMoraleAreaFinished", "CheckRedNameBossCanChallenge", "OnDiceGameRollSettled", "OnDiceGameRoundIntroFinished", "CheckDiceGameLevelPassed", "CheckDiceGameNpcSparringUnlocked", "CheckInDiceGameLevel",
			"CheckDiceGameCoreBadgeEquipped", "OnFloroRanchCardCountReachTarget", "CheckFloroRanchRound", "FloroRanchActivityID", "CheckFloroRanchHasTechCanUnlock", "OnKingShipFirstAttrShow", "OnKingShipAllAttrShown", "OnFloroRanchSettleViewOpenWithEndlessMode", "CheckFloroRanchLevel", "OnFloroRanchStageStartTaskFinish",
			"CheckTrapDefenseTalentCanUnlock", "CheckTrapDefenseHasCanUpgradeMachine", "OnTrapDefenseAuxiliaryMachineUpgradeToMax", "OnTrapDefenseMachineCanChooseBranch", "CheckTrapDefenseLevelFinish", "CheckTrapDefenseRogueUnlock", "OnTrapDefenseBuffGroupUpgrade", "TrapDefenseTotalStar", "TrapDefensePassFullStar", "TrapDefenseChallengeStar",
			"OnTrapDefenseBuildingDevelopPreviewBtnShow", "OnTrapDefenseDeployingBuilding", "OnTrapDefenseBuildingDevelopBottomLayoutShow", "CheckTrapDefenseMachineLevel", "CheckTrapDefenseTalentUnlock", "OnTrapDefenseMainLevelViewOpen", "OnVisionIntensifyViewShow", "OnSurvivorsRogueEndlessToggleShow", "OnSurvivorsRogueComboBuffShow", "CheckFightPhotoHasTarget",
			"CheckFightPhotoLevelFinished", "CheckCalabashChildFunctionOpen", "OnSurvivorsRoguePopViewRefresh", "CheckSurvivorRogueTalentCanUnlock", "CheckSurvivorRogueHasWeaponBond", "OnSurvivorsRogueWeaponDetailTabViewShow", "AlwaysFalse", "OnEnterOrExitBattle", "OnHonamiStoryLifeSupportChange", "OnPickUpHonamiStoryItem",
			"OnSceneItemDurabilityEmpty", "CheckPickUpHonamiStoryItemType", "IsHasRecommendRecActivity", "CheckMotorMovieModeStateChange", "OnMotorMusicPlayerShow", "OnMapCustomMarkPanelShow", "OnPhantomArenaChooseCardPanelShow", "OnPhantomArenaDiscardCardPanelShow", "OnMotorDiyViewShow", "OnPhantomArenaPlayFieldEffect",
			"OnRollBlockDifficultyChanged", "CheckDungeonTypes", "OnEnterWheelTowerEndlessMode", "CheckWheelTowerEndlessMode", "OnGuideTriggerEvent", "CheckUiItemShow", "CheckExploreSkillFlag", "CheckGuessJokerRound", "CheckMotorFightLevelFinished", "CheckEncircleChallengeId",
			"CheckCommonHeadStateDefenseRefreshOutsideInstance", "CheckFunctionItemInCurrentPage", "OnFlagChallengeCalculatedLevelOver", "CheckTetrisLevelId", "CheckRhythmShipSubLevelHasRank", "CheckDropCatchGameplayId", "CheckTetrisScore", "CheckNewPlayerSupportV2", "CheckPinballLevelPass", "CheckPinballWeaponCount",
			"OnNormalTopViewChange", "CheckPopIsTargetOrEmpty", "CheckKurotatoLevelWave", "CheckKurotatoLevelFinished", "CheckTrialRole", "CheckInteractiveItemsFunctionEnable", "CheckPhantomTeam", "CheckTrialAssist", "CheckQuestClosedSegment", "CheckGameplayClosedSegment",
			"CheckOperationRestrict", "CheckCameraMode", "CheckCharacterMotionState", "CheckCharacterTagsRestrict", "CheckInteracting", "CheckRoverlikeInstPassed", "CheckSubPackageDownLoadBtnShow", "CheckFightSpecialEnergyFull", "CheckNewbieGuideV2", "CheckFormationViewDimension",
			"CheckGiantCanChangeMood", "CheckInMatchThreeLevel", "CheckMatchThreeLevelUnlocked", "CheckMatchThreeSmallSkillCharged", "CheckMatchThreeBoardHasComponent", "OnDangoBrawlBackpackAddItem", "CheckDangoBrawlLevelRound", "OnDangoBrawlHasCombinableItem", "CheckDangoBrawlLevelPassed", "OnSolarSchoolItemTipsRefreshed",
			"CheckRoleTowerEquippedToken", "CheckRoleTowerCurrentStage", "CheckRoleTowerEchoLevel", "CheckActivityCondition", "OnCommonChildViewShowDone", "CheckPlayerInOpenArea", "CheckIsOnMecha", "CheckCanUseMechaSkill"
		};
	}
}
