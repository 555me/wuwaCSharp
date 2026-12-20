using System;
using CSharpScript.Core.Utils.StaticVariableReset;

namespace CSharpScript.Game.Ui;

[StaticVariablePriority(50)]
public readonly struct EUiViewName : IEquatable<EUiViewName>, IStaticVariableResetter
{
	private readonly string _value;

	public static readonly EUiViewName All = new EUiViewName("All");

	public static readonly EUiViewName BattleView = new EUiViewName("BattleView");

	public static readonly EUiViewName MailBoxView = new EUiViewName("MailBoxView");

	public static readonly EUiViewName MailContentView = new EUiViewName("MailContentView");

	public static readonly EUiViewName WorldMapView = new EUiViewName("WorldMapView");

	public static readonly EUiViewName RoleRootView = new EUiViewName("RoleRootView");

	public static readonly EUiViewName RolePreviewRootView = new EUiViewName("RolePreviewRootView");

	public static readonly EUiViewName RoleNewJoinRootView = new EUiViewName("RoleNewJoinRootView");

	public static readonly EUiViewName RoleBreachView = new EUiViewName("RoleBreachView");

	public static readonly EUiViewName RoleSkillView = new EUiViewName("RoleSkillView");

	public static readonly EUiViewName RoleLevelUpView = new EUiViewName("RoleLevelUpView");

	public static readonly EUiViewName RoleSelectionView = new EUiViewName("RoleSelectionView");

	public static readonly EUiViewName RoleNewJoinView = new EUiViewName("RoleNewJoinView");

	public static readonly EUiViewName RoleNewJoinTipView = new EUiViewName("RoleNewJoinTipView");

	public static readonly EUiViewName TeamRoleSelectView = new EUiViewName("TeamRoleSelectView");

	public static readonly EUiViewName TeamSceneRoleSelectView = new EUiViewName("TeamSceneRoleSelectView");

	public static readonly EUiViewName MultiTeamRoleSelectView = new EUiViewName("MultiTeamRoleSelectView");

	public static readonly EUiViewName QuickRoleSelectView = new EUiViewName("QuickRoleSelectView");

	public static readonly EUiViewName RoleTeachingRoleSelectView = new EUiViewName("RoleTeachingRoleSelectView");

	public static readonly EUiViewName RoleTeachingPopupView = new EUiViewName("RoleTeachingPopupView");

	public static readonly EUiViewName PersonalQuickRoleSelectView = new EUiViewName("PersonalQuickRoleSelectView");

	public static readonly EUiViewName TeamRoleSelectWithModelView = new EUiViewName("TeamRoleSelectWithModelView");

	public static readonly EUiViewName ShopView = new EUiViewName("ShopView");

	public static readonly EUiViewName AreaView = new EUiViewName("AreaView");

	public static readonly EUiViewName SubLevelLoadingView = new EUiViewName("SubLevelLoadingView");

	public static readonly EUiViewName LoginView = new EUiViewName("LoginView");

	public static readonly EUiViewName LoginQueueTipsView = new EUiViewName("LoginQueueTipsView");

	public static readonly EUiViewName LoginDebugView = new EUiViewName("LoginDebugView");

	public static readonly EUiViewName LoginDebugPlayerNameView = new EUiViewName("LoginDebugPlayerNameView");

	public static readonly EUiViewName ItemTipsView = new EUiViewName("ItemTipsView");

	public static readonly EUiViewName QuestView = new EUiViewName("QuestView");

	public static readonly EUiViewName BcView = new EUiViewName("BcView");

	public static readonly EUiViewName QuestHintView = new EUiViewName("QuestHintView");

	public static readonly EUiViewName NewItemTipsView = new EUiViewName("NewItemTipsView");

	public static readonly EUiViewName PhantomTipsView = new EUiViewName("PhantomTipsView");

	public static readonly EUiViewName FunctionView = new EUiViewName("FunctionView");

	public static readonly EUiViewName ItemHintView = new EUiViewName("ItemHintView");

	public static readonly EUiViewName EditSceneFormationView = new EUiViewName("EditSceneFormationView");

	public static readonly EUiViewName Formation2DView = new EUiViewName("Formation2DView");

	public static readonly EUiViewName Formation3DView = new EUiViewName("Formation3DView");

	public static readonly EUiViewName BattleTeam2DView = new EUiViewName("BattleTeam2DView");

	public static readonly EUiViewName FormationEditView = new EUiViewName("FormationEditView");

	public static readonly EUiViewName HelpView = new EUiViewName("HelpView");

	public static readonly EUiViewName InventoryView = new EUiViewName("InventoryView");

	public static readonly EUiViewName PhantomManageView = new EUiViewName("PhantomManageView");

	public static readonly EUiViewName PhantomManageConfigView = new EUiViewName("PhantomManageConfigView");

	public static readonly EUiViewName PhantomManageConfigSelectView = new EUiViewName("PhantomManageConfigSelectView");

	public static readonly EUiViewName PhantomManageConfigRenameInputView = new EUiViewName("PhantomManageConfigRenameInputView");

	public static readonly EUiViewName DestroyPreviewView = new EUiViewName("DestroyPreviewView");

	public static readonly EUiViewName GuideTipsView = new EUiViewName("GuideTipsView");

	public static readonly EUiViewName GuideTutorialView = new EUiViewName("GuideTutorialView");

	public static readonly EUiViewName GuideTutorialPopView = new EUiViewName("GuideTutorialPopView");

	public static readonly EUiViewName HelpGuideView = new EUiViewName("HelpGuideView");

	public static readonly EUiViewName SignalDeviceGuideView = new EUiViewName("SignalDeviceGuideView");

	public static readonly EUiViewName GuideFocusView = new EUiViewName("GuideFocusView");

	public static readonly EUiViewName GuideTutorialTipsView = new EUiViewName("GuideTutorialTipsView");

	public static readonly EUiViewName GmView = new EUiViewName("GmView");

	public static readonly EUiViewName ItemRewardView = new EUiViewName("ItemRewardView");

	public static readonly EUiViewName MView = new EUiViewName("MView");

	public static readonly EUiViewName AchievementRewardItemView = new EUiViewName("AchievementRewardItemView");

	public static readonly EUiViewName CipherView = new EUiViewName("CipherView");

	public static readonly EUiViewName TimeTrackControlView = new EUiViewName("TimeTrackControlView");

	public static readonly EUiViewName PickInteractionView = new EUiViewName("PickInteractionView");

	public static readonly EUiViewName MazeTipsLoseView = new EUiViewName("MazeTipsLoseView");

	public static readonly EUiViewName MazeTipsWinView = new EUiViewName("MazeTipsWinView");

	public static readonly EUiViewName TurntableControlView = new EUiViewName("TurntableControlView");

	public static readonly EUiViewName FoxFailureTipsView = new EUiViewName("FoxFailureTipsView");

	public static readonly EUiViewName SundialControlView = new EUiViewName("SundialControlView");

	public static readonly EUiViewName PlotSubtitleView = new EUiViewName("PlotSubtitleView");

	public static readonly EUiViewName SolarSchoolVisualNovelChoiceView = new EUiViewName("SolarSchoolVisualNovelChoiceView");

	public static readonly EUiViewName SolarSchoolVisualNovelReviewView = new EUiViewName("SolarSchoolVisualNovelReviewView");

	public static readonly EUiViewName SolarSchoolVisualNovelCenterTextView = new EUiViewName("SolarSchoolVisualNovelCenterTextView");

	public static readonly EUiViewName PupuVillageItemView = new EUiViewName("PupuVillageItemView");

	public static readonly EUiViewName PupuVillageItemViewQIQIU = new EUiViewName("PupuVillageItemViewQIQIU");

	public static readonly EUiViewName PlotView = new EUiViewName("PlotView");

	public static readonly EUiViewName PlotViewHUD = new EUiViewName("PlotViewHUD");

	public static readonly EUiViewName PlotGiantSubtitleView = new EUiViewName("PlotGiantSubtitleView");

	public static readonly EUiViewName PlotTransitionView = new EUiViewName("PlotTransitionView");

	public static readonly EUiViewName PlotTransitionViewPop = new EUiViewName("PlotTransitionViewPop");

	public static readonly EUiViewName PlotPhotoView = new EUiViewName("PlotPhotoView");

	public static readonly EUiViewName PlotLogoView = new EUiViewName("PlotLogoView");

	public static readonly EUiViewName PlotTipsView = new EUiViewName("PlotTipsView");

	public static readonly EUiViewName TransitionPopupView = new EUiViewName("TransitionPopupView");

	public static readonly EUiViewName MusicSubtitleView = new EUiViewName("MusicSubtitleView");

	public static readonly EUiViewName PlotHintView = new EUiViewName("PlotHintView");

	public static readonly EUiViewName PlotNameView = new EUiViewName("PlotNameView");

	public static readonly EUiViewName SummaryPopView = new EUiViewName("SummaryPopView");

	public static readonly EUiViewName PlotReviewView = new EUiViewName("PlotReviewView");

	public static readonly EUiViewName AdmissionStudentCardView = new EUiViewName("AdmissionStudentCardView");

	public static readonly EUiViewName VideoPromptView = new EUiViewName("VideoPromptView");

	public static readonly EUiViewName PlotLibertyTipView = new EUiViewName("PlotLibertyTipView");

	public static readonly EUiViewName NetWorkMaskView = new EUiViewName("NetWorkMaskView");

	public static readonly EUiViewName PlayStationNetWorkMaskView = new EUiViewName("PlayStationNetWorkMaskView");

	public static readonly EUiViewName CreateCharacterView = new EUiViewName("CreateCharacterView");

	public static readonly EUiViewName MingSuView = new EUiViewName("MingSuView");

	public static readonly EUiViewName WeaponRootView = new EUiViewName("WeaponRootView");

	public static readonly EUiViewName WeaponReplaceView = new EUiViewName("WeaponReplaceView");

	public static readonly EUiViewName WeaponBreachSuccessView = new EUiViewName("WeaponBreachSuccessView");

	public static readonly EUiViewName WeaponResonanceSuccessView = new EUiViewName("WeaponResonanceSuccessView");

	public static readonly EUiViewName GameplayEnterView = new EUiViewName("GameplayEnterView");

	public static readonly EUiViewName GameplayFirstPassView = new EUiViewName("GameplayFirstPassView");

	public static readonly EUiViewName InstanceDungeonEntranceView = new EUiViewName("InstanceDungeonEntranceView");

	public static readonly EUiViewName TowerDefenseLevelView = new EUiViewName("TowerDefenseLevelView");

	public static readonly EUiViewName InstanceDungeonVictoryView = new EUiViewName("InstanceDungeonVictoryView");

	public static readonly EUiViewName InstanceDungeonFailView = new EUiViewName("InstanceDungeonFailView");

	public static readonly EUiViewName InstanceDungeonReward = new EUiViewName("InstanceDungeonReward");

	public static readonly EUiViewName InstanceDungeonMonsterPreView = new EUiViewName("InstanceDungeonMonsterPreView");

	public static readonly EUiViewName InstanceDungeonAreaView = new EUiViewName("InstanceDungeonAreaView");

	public static readonly EUiViewName InstanceDungeonGuideView = new EUiViewName("InstanceDungeonGuideView");

	public static readonly EUiViewName LordGymEntranceView = new EUiViewName("LordGymEntranceView");

	public static readonly EUiViewName LordGymChallengeRecordView = new EUiViewName("LordGymChallengeRecordView");

	public static readonly EUiViewName LoginStatusView = new EUiViewName("LoginStatusView");

	public static readonly EUiViewName LoginOfficialStatusView = new EUiViewName("LoginOfficialStatusView");

	public static readonly EUiViewName PreDownloadView = new EUiViewName("PreDownloadView");

	public static readonly EUiViewName LordGymDifficultySelectView = new EUiViewName("LordGymDifficultySelectView");

	public static readonly EUiViewName LordGymLordEntranceSelectView = new EUiViewName("LordGymLordEntranceSelectView");

	public static readonly EUiViewName LordGymChallengeFailView = new EUiViewName("LordGymChallengeFailView");

	public static readonly EUiViewName LordGymThirdBossSelectView = new EUiViewName("LordGymThirdBossSelectView");

	public static readonly EUiViewName LordGymThirdDifficultySelectView = new EUiViewName("LordGymThirdDifficultySelectView");

	public static readonly EUiViewName LordGymThird5BossSelectView = new EUiViewName("LordGymThird5BossSelectView");

	public static readonly EUiViewName LordGymThird5DifficultySelectView = new EUiViewName("LordGymThird5DifficultySelectView");

	public static readonly EUiViewName LordGymThird5LittleLoadingView = new EUiViewName("LordGymThird5LittleLoadingView");

	public static readonly EUiViewName LordGymLoadingView = new EUiViewName("LordGymLoadingView");

	public static readonly EUiViewName LordGymThird5LoadingView = new EUiViewName("LordGymThird5LoadingView");

	public static readonly EUiViewName LordGymFourthBossSelectView = new EUiViewName("LordGymFourthBossSelectView");

	public static readonly EUiViewName LordGymFourthDifficultySelectView = new EUiViewName("LordGymFourthDifficultySelectView");

	public static readonly EUiViewName LordGymFourthLittleLoadingView = new EUiViewName("LordGymFourthLittleLoadingView");

	public static readonly EUiViewName LordGymFourthLoadingView = new EUiViewName("LordGymFourthLoadingView");

	public static readonly EUiViewName LordGymFirstBossSelectView = new EUiViewName("LordGymFirstBossSelectView");

	public static readonly EUiViewName LordGymFirstDifficultySelectView = new EUiViewName("LordGymFirstDifficultySelectView");

	public static readonly EUiViewName LordGymSecondBossSelectView = new EUiViewName("LordGymSecondBossSelectView");

	public static readonly EUiViewName LordGymSecondDifficultySelectView = new EUiViewName("LordGymSecondDifficultySelectView");

	public static readonly EUiViewName AdviceCreateView = new EUiViewName("AdviceCreateView");

	public static readonly EUiViewName AdviceMotionView = new EUiViewName("AdviceMotionView");

	public static readonly EUiViewName AdviceRoleView = new EUiViewName("AdviceRoleView");

	public static readonly EUiViewName AdviceView = new EUiViewName("AdviceView");

	public static readonly EUiViewName AdviceSortWordView = new EUiViewName("AdviceSortWordView");

	public static readonly EUiViewName AdviceMutiSentenceSelectView = new EUiViewName("AdviceMutiSentenceSelectView");

	public static readonly EUiViewName AdviceWordView = new EUiViewName("AdviceWordView");

	public static readonly EUiViewName AdviceExpressionView = new EUiViewName("AdviceExpressionView");

	public static readonly EUiViewName AdviceInfoView = new EUiViewName("AdviceInfoView");

	public static readonly EUiViewName PhantomHandBookView = new EUiViewName("PhantomHandBookView");

	public static readonly EUiViewName WeaponHandBookView = new EUiViewName("WeaponHandBookView");

	public static readonly EUiViewName MonsterHandBookView = new EUiViewName("MonsterHandBookView");

	public static readonly EUiViewName ItemHandBookView = new EUiViewName("ItemHandBookView");

	public static readonly EUiViewName AnimalHandBookView = new EUiViewName("AnimalHandBookView");

	public static readonly EUiViewName ChipHandBookView = new EUiViewName("ChipHandBookView");

	public static readonly EUiViewName NounHandBookView = new EUiViewName("NounHandBookView");

	public static readonly EUiViewName GeographyHandBookView = new EUiViewName("GeographyHandBookView");

	public static readonly EUiViewName QuestHandBookView = new EUiViewName("QuestHandBookView");

	public static readonly EUiViewName HandBookRoleView = new EUiViewName("HandBookRoleView");

	public static readonly EUiViewName HandBookQuestPlotView = new EUiViewName("HandBookQuestPlotView");

	public static readonly EUiViewName HandBookPhotoView = new EUiViewName("HandBookPhotoView");

	public static readonly EUiViewName HandBookEntranceView = new EUiViewName("HandBookEntranceView");

	public static readonly EUiViewName TeamTeleportFloatTips = new EUiViewName("TeamTeleportFloatTips");

	public static readonly EUiViewName SceneGameplayItemRewardView = new EUiViewName("SceneGameplayItemRewardView");

	public static readonly EUiViewName AccessPathPcView = new EUiViewName("AccessPathPcView");

	public static readonly EUiViewName TapeRootView = new EUiViewName("TapeRootView");

	public static readonly EUiViewName TapeReplaceView = new EUiViewName("TapeReplaceView");

	public static readonly EUiViewName PhantomExploreView = new EUiViewName("PhantomExploreView");

	public static readonly EUiViewName ConfirmBoxView = new EUiViewName("ConfirmBoxView");

	public static readonly EUiViewName ConfirmBoxMiddleView = new EUiViewName("ConfirmBoxMiddleView");

	public static readonly EUiViewName ConfirmBoxMiddleWithoutItemView = new EUiViewName("ConfirmBoxMiddleWithoutItemView");

	public static readonly EUiViewName PowerMagnificationRewardPopView = new EUiViewName("PowerMagnificationRewardPopView");

	public static readonly EUiViewName VisionLevelUpSettingPopView = new EUiViewName("VisionLevelUpSettingPopView");

	public static readonly EUiViewName ItemRewardWithMouseView = new EUiViewName("ItemRewardWithMouseView");

	public static readonly EUiViewName InteractionHintView = new EUiViewName("InteractionHintView");

	public static readonly EUiViewName VolumeView = new EUiViewName("VolumeView");

	public static readonly EUiViewName RoguePhantomSelectView = new EUiViewName("RoguePhantomSelectView");

	public static readonly EUiViewName RoguePhantomReplaceView = new EUiViewName("RoguePhantomReplaceView");

	public static readonly EUiViewName RoguePhantomSelectResultView = new EUiViewName("RoguePhantomSelectResultView");

	public static readonly EUiViewName RogueCharacterRoomSelectView = new EUiViewName("RogueCharacterRoomSelectView");

	public static readonly EUiViewName RoleBuffSelectView = new EUiViewName("RoleBuffSelectView");

	public static readonly EUiViewName RoleReplaceView = new EUiViewName("RoleReplaceView");

	public static readonly EUiViewName RogueRoleSelectResultView = new EUiViewName("RogueRoleSelectResultView");

	public static readonly EUiViewName RoguelikeSkillOverView = new EUiViewName("RoguelikeSkillOverView");

	public static readonly EUiViewName CommonSelectView = new EUiViewName("CommonSelectView");

	public static readonly EUiViewName CommonSelectResultView = new EUiViewName("CommonSelectResultView");

	public static readonly EUiViewName RogueEventResultViewOneByOne = new EUiViewName("RogueEventResultViewOneByOne");

	public static readonly EUiViewName RogueEventResultViewAll = new EUiViewName("RogueEventResultViewAll");

	public static readonly EUiViewName WeeklyRoguePhantomRewardView = new EUiViewName("WeeklyRoguePhantomRewardView");

	public static readonly EUiViewName WeeklyRogueShop = new EUiViewName("WeeklyRogueShop");

	public static readonly EUiViewName WeeklyRogueActivityView = new EUiViewName("WeeklyRogueActivityView");

	public static readonly EUiViewName WeeklyRogueSettleView = new EUiViewName("WeeklyRogueSettleView");

	public static readonly EUiViewName WeeklyRogueSelectToken = new EUiViewName("WeeklyRogueSelectToken");

	public static readonly EUiViewName WeeklyRogueSelectArtifactView = new EUiViewName("WeeklyRogueSelectArtifactView");

	public static readonly EUiViewName WeeklyRogueInfo = new EUiViewName("WeeklyRogueInfo");

	public static readonly EUiViewName WeeklyRogueRewardPreviewView = new EUiViewName("WeeklyRogueRewardPreviewView");

	public static readonly EUiViewName WeeklyRogueRoleSelectView = new EUiViewName("WeeklyRogueRoleSelectView");

	public static readonly EUiViewName WeeklyRogueExtraRoomConfirmView = new EUiViewName("WeeklyRogueExtraRoomConfirmView");

	public static readonly EUiViewName MapRogueMainView = new EUiViewName("MapRogueMainView");

	public static readonly EUiViewName MapRogueGridTakeView = new EUiViewName("MapRogueGridTakeView");

	public static readonly EUiViewName MapRogueGridEventView = new EUiViewName("MapRogueGridEventView");

	public static readonly EUiViewName MapRogueRewardView = new EUiViewName("MapRogueRewardView");

	public static readonly EUiViewName MapRogueEventStartView = new EUiViewName("MapRogueEventStartView");

	public static readonly EUiViewName MapRogueFloatTipsAView = new EUiViewName("MapRogueFloatTipsAView");

	public static readonly EUiViewName MapRogueFloatTipsBView = new EUiViewName("MapRogueFloatTipsBView");

	public static readonly EUiViewName MapRogueExploreEndView = new EUiViewName("MapRogueExploreEndView");

	public static readonly EUiViewName RogueBattleMapHelpView = new EUiViewName("RogueBattleMapHelpView");

	public static readonly EUiViewName MapRogueExploreView = new EUiViewName("MapRogueExploreView");

	public static readonly EUiViewName RogueBattleTokenSelectResultView = new EUiViewName("RogueBattleTokenSelectResultView");

	public static readonly EUiViewName PowerView = new EUiViewName("PowerView");

	public static readonly EUiViewName LevelUpView = new EUiViewName("LevelUpView");

	public static readonly EUiViewName ResonanceDetailView = new EUiViewName("ResonanceDetailView");

	public static readonly EUiViewName TimeOfDayView = new EUiViewName("TimeOfDayView");

	public static readonly EUiViewName TimeOfDayLoadingView = new EUiViewName("TimeOfDayLoadingView");

	public static readonly EUiViewName ReviveView = new EUiViewName("ReviveView");

	public static readonly EUiViewName MultiReviveView = new EUiViewName("MultiReviveView");

	public static readonly EUiViewName TowerDefenceReviveView = new EUiViewName("TowerDefenceReviveView");

	public static readonly EUiViewName ShareTimesReviveView = new EUiViewName("ShareTimesReviveView");

	public static readonly EUiViewName WorldLevelUpView = new EUiViewName("WorldLevelUpView");

	public static readonly EUiViewName WorldLevelInfoView = new EUiViewName("WorldLevelInfoView");

	public static readonly EUiViewName WorldLevelChangeConfirmView = new EUiViewName("WorldLevelChangeConfirmView");

	public static readonly EUiViewName GenericPromptView = new EUiViewName("GenericPromptView");

	public static readonly EUiViewName PsTipView = new EUiViewName("PsTipView");

	public static readonly EUiViewName JoinTeamView = new EUiViewName("JoinTeamView");

	public static readonly EUiViewName MarqueeView = new EUiViewName("MarqueeView");

	public static readonly EUiViewName BattleSequenceQteView = new EUiViewName("BattleSequenceQteView");

	public static readonly EUiViewName DebugView = new EUiViewName("DebugView");

	public static readonly EUiViewName DebugCommandView = new EUiViewName("DebugCmdView");

	public static readonly EUiViewName RegionalQuestView = new EUiViewName("RegionalQuestView");

	public static readonly EUiViewName RegionalQuestRewardView = new EUiViewName("RegionalQuestRewardView");

	public static readonly EUiViewName UseBuffItemView = new EUiViewName("UseBuffItemView");

	public static readonly EUiViewName MenuView = new EUiViewName("MenuView");

	public static readonly EUiViewName PlotCaptionImageView = new EUiViewName("PlotCaptionImageView");

	public static readonly EUiViewName MenuViewPopView = new EUiViewName("MenuViewPopView");

	public static readonly EUiViewName CommonKeySettingView = new EUiViewName("CommonKeySettingView");

	public static readonly EUiViewName RegionContributionLevelView = new EUiViewName("RegionContributionLevelView");

	public static readonly EUiViewName VideoView = new EUiViewName("VideoView");

	public static readonly EUiViewName LoginAgeTipView = new EUiViewName("LoginAgeTipView");

	public static readonly EUiViewName UidView = new EUiViewName("UidView");

	public static readonly EUiViewName CommonSuccessView = new EUiViewName("CommonSuccessView");

	public static readonly EUiViewName NetWorkConfirmBoxView = new EUiViewName("NetWorkConfirmBoxView");

	public static readonly EUiViewName TextLanguageSettingView = new EUiViewName("TextLanguageSettingView");

	public static readonly EUiViewName VoiceLanguageDownloadView = new EUiViewName("VoiceLanguageDownloadView");

	public static readonly EUiViewName VoiceLanguageSelectView = new EUiViewName("VoiceLanguageSelectView");

	public static readonly EUiViewName FriendView = new EUiViewName("FriendView");

	public static readonly EUiViewName FriendProcessView = new EUiViewName("FriendProcessView");

	public static readonly EUiViewName OnlineProcessView = new EUiViewName("OnlineProcessView");

	public static readonly EUiViewName FriendSearchView = new EUiViewName("FriendSearchView");

	public static readonly EUiViewName FriendBlackListView = new EUiViewName("FriendBlackListView");

	public static readonly EUiViewName FriendApplyView = new EUiViewName("FriendApplyView");

	public static readonly EUiViewName FriendMultipleApplyView = new EUiViewName("FriendMultipleApplyView");

	public static readonly EUiViewName PhantomExploreSetView = new EUiViewName("PhantomExploreSetView");

	public static readonly EUiViewName RouletteAssemblyTipsVehicleSelectInfoView = new EUiViewName("RouletteAssemblyTipsVehicleSelectInfoView");

	public static readonly EUiViewName SelectedFriendChatView = new EUiViewName("SelectedFriendChatView");

	public static readonly EUiViewName ChatView = new EUiViewName("ChatView");

	public static readonly EUiViewName QuickChatView = new EUiViewName("QuickChatView");

	public static readonly EUiViewName ChatOption = new EUiViewName("ChatOption");

	public static readonly EUiViewName ChatExpressionView = new EUiViewName("ChatExpressionView");

	public static readonly EUiViewName TempShopView = new EUiViewName("TempShopView");

	public static readonly EUiViewName OnlineWorldHallView = new EUiViewName("OnlineWorldHallView");

	public static readonly EUiViewName OnlineSettingView = new EUiViewName("OnlineSettingView");

	public static readonly EUiViewName OnlineWorldSearch = new EUiViewName("OnlineWorldSearchView");

	public static readonly EUiViewName OnlineApplyView = new EUiViewName("OnlineApplyView");

	public static readonly EUiViewName OnlineMultipleApplyView = new EUiViewName("OnlineMultipleApplyView");

	public static readonly EUiViewName OnlineChallengeApplyView = new EUiViewName("OnlineChallengeApplyView");

	public static readonly EUiViewName OnlineMatchSuccessView = new EUiViewName("OnlineMatchSuccessView");

	public static readonly EUiViewName OnlineChallengeStateView = new EUiViewName("OnlineChallengeStateView");

	public static readonly EUiViewName OnlineInstanceMatchTips = new EUiViewName("OnlineInstanceMatchTips");

	public static readonly EUiViewName PayShopRootView = new EUiViewName("PayShopRootView");

	public static readonly EUiViewName GiftPackageDetailsView = new EUiViewName("GiftPackageDetailsView");

	public static readonly EUiViewName CommonExchangeView = new EUiViewName("CommonExchangeView");

	public static readonly EUiViewName GachaMainView = new EUiViewName("GachaMainView");

	public static readonly EUiViewName GachaResultView = new EUiViewName("GachaResultView");

	public static readonly EUiViewName GachaScanView = new EUiViewName("GachaScanView");

	public static readonly EUiViewName GachaSelectionView = new EUiViewName("GachaSelectionView");

	public static readonly EUiViewName CalabashRootView = new EUiViewName("CalabashRootView");

	public static readonly EUiViewName VisionDirectionalFusionSelectTargetView = new EUiViewName("VisionDirectionalFusionSelectTargetView");

	public static readonly EUiViewName CalabashUpgradeSuccessView = new EUiViewName("CalabashUpgradeSuccessView");

	public static readonly EUiViewName PhantomBattleFettersView = new EUiViewName("PhantomBattleFettersView");

	public static readonly EUiViewName PhantomBattleEquipView = new EUiViewName("PhantomBattleEquipView");

	public static readonly EUiViewName PhantomManagerConfigSharePopItem = new EUiViewName("PhantomManagerConfigSharePopItem");

	public static readonly EUiViewName PhantomManagerConfigResetPopItem = new EUiViewName("PhantomManagerConfigResetPopItem");

	public static readonly EUiViewName PhantomManagerConfigRemovePopItem = new EUiViewName("PhantomManagerConfigRemovePopItem");

	public static readonly EUiViewName PhantomManagerConfigEditPopItem = new EUiViewName("PhantomManagerConfigEditPopItem");

	public static readonly EUiViewName TimeOfDaySecondView = new EUiViewName("TimeOfDaySecondView");

	public static readonly EUiViewName ExchangePopView = new EUiViewName("ExchangePopView");

	public static readonly EUiViewName GameplayExchangePopView = new EUiViewName("GameplayExchangePopView");

	public static readonly EUiViewName TutorialView = new EUiViewName("TutorialView");

	public static readonly EUiViewName TutorialPopView = new EUiViewName("TutorialPopView");

	public static readonly EUiViewName AdventureGuideView = new EUiViewName("AdventureGuideView");

	public static readonly EUiViewName AcquireView = new EUiViewName("AcquireView");

	public static readonly EUiViewName InventoryGiftView = new EUiViewName("InventoryGiftView");

	public static readonly EUiViewName InfoDisplayImgView = new EUiViewName("InfoDisplayImgView");

	public static readonly EUiViewName InfoDisplayTypeOneView = new EUiViewName("InfoDisplayTypeOneView");

	public static readonly EUiViewName InfoDisplayTypeTwoView = new EUiViewName("InfoDisplayTypeTwoView");

	public static readonly EUiViewName InfoDisplayTypeThreeView = new EUiViewName("InfoDisplayTypeThreeView");

	public static readonly EUiViewName InfoDisplayTypeFourView = new EUiViewName("InfoDisplayTypeFourView");

	public static readonly EUiViewName InfoDisplayTypeFourNewView = new EUiViewName("InfoDisplayTypeFourNewView");

	public static readonly EUiViewName InfoDisplayTypeFiveView = new EUiViewName("InfoDisplayTypeFiveView");

	public static readonly EUiViewName InformationPopView = new EUiViewName("InformationPopView");

	public static readonly EUiViewName InfoDisplayAttachmentBigImgView = new EUiViewName("InfoDisplayAttachmentBigImgView");

	public static readonly EUiViewName WeaponPreviewView = new EUiViewName("WeaponPreviewView");

	public static readonly EUiViewName MonthCardView = new EUiViewName("MonthCardView");

	public static readonly EUiViewName MonthCardRewardView = new EUiViewName("MonthCardRewardView");

	public static readonly EUiViewName AttributeView = new EUiViewName("AttributeView");

	public static readonly EUiViewName RoleAttributeDetailView = new EUiViewName("RoleAttributeDetailView");

	public static readonly EUiViewName SkillLevelUpView = new EUiViewName("SkillLevelUpView");

	public static readonly EUiViewName RoleSkillTreeInfoView = new EUiViewName("RoleSkillTreeInfoView");

	public static readonly EUiViewName RoleSkillInputView = new EUiViewName("RoleSkillInputView");

	public static readonly EUiViewName RoleQuestView = new EUiViewName("RoleQuestView");

	public static readonly EUiViewName ReportView = new EUiViewName("ReportView");

	public static readonly EUiViewName CookRootView = new EUiViewName("CookRootView");

	public static readonly EUiViewName CookLevelView = new EUiViewName("CookLevelView");

	public static readonly EUiViewName CookRoleView = new EUiViewName("CookRoleView");

	public static readonly EUiViewName CookPopView = new EUiViewName("CookPopView");

	public static readonly EUiViewName CookSuccessView = new EUiViewName("CookSuccessView");

	public static readonly EUiViewName RoleFavorInfoView = new EUiViewName("RoleFavorInfoView");

	public static readonly EUiViewName RoleFavorHintView = new EUiViewName("RoleFavorHintView");

	public static readonly EUiViewName RoleLangCustomView = new EUiViewName("RoleLangCustomView");

	public static readonly EUiViewName RoleLangRemoveView = new EUiViewName("RoleLangRemoveView");

	public static readonly EUiViewName RoleLangNetConfirmPop = new EUiViewName("RoleLangNetConfirmPop");

	public static readonly EUiViewName RoleGiftSplashView = new EUiViewName("RoleGiftSplashView");

	public static readonly EUiViewName FunctionOpenView = new EUiViewName("FunctionOpenView");

	public static readonly EUiViewName CookPopFixView = new EUiViewName("CookPopFixView");

	public static readonly EUiViewName SingleTimeTowerView = new EUiViewName("SingleTimeTowerView");

	public static readonly EUiViewName SingleTimeTowerChallengeView = new EUiViewName("SingleTimeTowerChallengeView");

	public static readonly EUiViewName SingleTimeTowerTeamView = new EUiViewName("SingleTimeTowerTeamView");

	public static readonly EUiViewName SingleTimeTowerDetailView = new EUiViewName("SingleTimeTowerDetailView");

	public static readonly EUiViewName SingleTimeTowerVictoryView = new EUiViewName("SingleTimeTowerVictoryView");

	public static readonly EUiViewName SingleTimeTowerFailView = new EUiViewName("SingleTimeTowerFailView");

	public static readonly EUiViewName TowerRewardView = new EUiViewName("TowerRewardView");

	public static readonly EUiViewName TowerApplyFloorDataView = new EUiViewName("TowerApplyFloorDataView");

	public static readonly EUiViewName TowerNormalView = new EUiViewName("TowerNormalView");

	public static readonly EUiViewName TowerFloorView = new EUiViewName("TowerFloorView");

	public static readonly EUiViewName TowerVariationView = new EUiViewName("TowerVariationView");

	public static readonly EUiViewName TowerResetView = new EUiViewName("TowerResetView");

	public static readonly EUiViewName TowerRecommendView = new EUiViewName("TowerRecommendView");

	public static readonly EUiViewName TowerReviewView = new EUiViewName("TowerReviewView");

	public static readonly EUiViewName TowerFloorDetailView = new EUiViewName("TowerFloorDetailView");

	public static readonly EUiViewName TowerGuideView = new EUiViewName("TowerGuideView");

	public static readonly EUiViewName TowerUnlockView = new EUiViewName("TowerUnlockView");

	public static readonly EUiViewName TowerChallengeFormationView = new EUiViewName("TowerChallengeFormationView");

	public static readonly EUiViewName TowerOverLockUnlockView = new EUiViewName("TowerOverLockUnlockView");

	public static readonly EUiViewName EventConditionFloatTips = new EUiViewName("EventConditionFloatTips");

	public static readonly EUiViewName ChallengeAchieveFloatTips = new EUiViewName("ChallengeAchieveFloatTips");

	public static readonly EUiViewName ChallengeWantedAchieveFloatTips = new EUiViewName("ChallengeWantedAchieveFloatTips");

	public static readonly EUiViewName ChallengeSuccessFloatTips = new EUiViewName("ChallengeSuccessFloatTips");

	public static readonly EUiViewName ChallengeFailedFloatTips = new EUiViewName("ChallengeFailedFloatTips");

	public static readonly EUiViewName AdditionalTasksFloatTips = new EUiViewName("AdditionalTasksFloatTips");

	public static readonly EUiViewName DelegateCompletionFloatTips = new EUiViewName("DelegateCompletionFloatTips");

	public static readonly EUiViewName CountDownFloatTips = new EUiViewName("CountDownFloatTips");

	public static readonly EUiViewName CountDownChallenge = new EUiViewName("CountDownChallenge");

	public static readonly EUiViewName UnOpenedAreaCountDownFloatTips = new EUiViewName("UnOpenedAreaCountDownFloatTips");

	public static readonly EUiViewName MechaScorePrepareCountDownFloatTips = new EUiViewName("MechaScorePrepareCountDownFloatTips");

	public static readonly EUiViewName MechaScoreFloatTips = new EUiViewName("MechaScoreFloatTips");

	public static readonly EUiViewName MechaScoreCountDownFloatTips = new EUiViewName("MechaScoreCountDownFloatTips");

	public static readonly EUiViewName MechaScoreFinishFloatTips = new EUiViewName("MechaScoreFinishFloatTips");

	public static readonly EUiViewName LevelGamePlayPrepareCountDown = new EUiViewName("LevelGamePlayPrepareCountDown");

	public static readonly EUiViewName LevelGamePlayMotorPrepareCountDown = new EUiViewName("LevelGamePlayMotorPrepareCountDown");

	public static readonly EUiViewName PunishReportView = new EUiViewName("PunishReportView");

	public static readonly EUiViewName PunishReportSettlementView = new EUiViewName("PunishReportSettlementView");

	public static readonly EUiViewName DungeonClearanceFloatTips = new EUiViewName("DungeonClearanceFloatTips");

	public static readonly EUiViewName DungeonAutoExitFloatTips = new EUiViewName("DungeonAutoExitFloatTips");

	public static readonly EUiViewName ChapterEndFloatTips = new EUiViewName("ChapterEndFloatTips");

	public static readonly EUiViewName FlowChapterStartTips = new EUiViewName("FlowChapterStartTips");

	public static readonly EUiViewName FlowChapterEndTips = new EUiViewName("FlowChapterEndTips");

	public static readonly EUiViewName ChapterBattleDeclarationTipsRed = new EUiViewName("ChapterBattleDeclarationTipsRed");

	public static readonly EUiViewName ChapterBattleDeclarationTipsWhite = new EUiViewName("ChapterBattleDeclarationTipsWhite");

	public static readonly EUiViewName ChapterStartFloatTips = new EUiViewName("ChapterStartFloatTips");

	public static readonly EUiViewName DailyTaskEndTips = new EUiViewName("DailyTaskEndTips");

	public static readonly EUiViewName TaskEndTips = new EUiViewName("TaskEndTips");

	public static readonly EUiViewName PrepareCountdownFloatTips = new EUiViewName("PrepareCountdownFloatTips");

	public static readonly EUiViewName ComboTeachingFloatTips = new EUiViewName("ComboTeachingFloatTips");

	public static readonly EUiViewName TeachingTipsView = new EUiViewName("TeachingTipsView");

	public static readonly EUiViewName InfluenceReputationView = new EUiViewName("InfluenceReputationView");

	public static readonly EUiViewName InfluenceAreaSelectView = new EUiViewName("InfluenceAreaSelectView");

	public static readonly EUiViewName ReputationDetailsView = new EUiViewName("ReputationDetailsView");

	public static readonly EUiViewName ReputationTips = new EUiViewName("ReputationTips");

	public static readonly EUiViewName ReputationRewardsView = new EUiViewName("ReputationRewardsView");

	public static readonly EUiViewName InfluenceSearchView = new EUiViewName("InfluenceSearchView");

	public static readonly EUiViewName CycleTowerView = new EUiViewName("CycleTowerView");

	public static readonly EUiViewName CycleTowerChallengeView = new EUiViewName("CycleTowerChallengeView");

	public static readonly EUiViewName CycleTowerTeamView = new EUiViewName("CycleTowerTeamView");

	public static readonly EUiViewName CycleTowerDetailView = new EUiViewName("CycleTowerDetailView");

	public static readonly EUiViewName CycleTowerRewardView = new EUiViewName("CycleTowerRewardView");

	public static readonly EUiViewName CycleTowerSeasonRewardView = new EUiViewName("CycleTowerSeasonRewardView");

	public static readonly EUiViewName CycleTowerClearInfoView = new EUiViewName("CycleTowerClearInfoView");

	public static readonly EUiViewName CycleTowerSeasonInfoView = new EUiViewName("CycleTowerSeasonInfoView");

	public static readonly EUiViewName TowerDetailView = new EUiViewName("TowerDetailView");

	public static readonly EUiViewName BattlePassMainView = new EUiViewName("BattlePassMainView");

	public static readonly EUiViewName BattlePassBuyLevelView = new EUiViewName("BattlePassBuyLevelView");

	public static readonly EUiViewName BattlePassPayView = new EUiViewName("BattlePassPayView");

	public static readonly EUiViewName BattlePassUnlockView = new EUiViewName("BattlePassUnlockView");

	public static readonly EUiViewName BattlePassUpLevelView = new EUiViewName("BattlePassUpLevelView");

	public static readonly EUiViewName BattlePassFirstOpenView = new EUiViewName("BattlePassFirstOpenView");

	public static readonly EUiViewName DrawMainView = new EUiViewName("DrawMainView");

	public static readonly EUiViewName PhonographView = new EUiViewName("PhonographView");

	public static readonly EUiViewName PhonographNewMusicView = new EUiViewName("PhonographNewMusicView");

	public static readonly EUiViewName RoleHandBookRootView = new EUiViewName("RoleHandBookRootView");

	public static readonly EUiViewName RoleHandBookSelectionView = new EUiViewName("RoleHandBookSelectionView");

	public static readonly EUiViewName ComposeRootView = new EUiViewName("ComposeRootView");

	public static readonly EUiViewName ComposeLevelView = new EUiViewName("ComposeLevelView");

	public static readonly EUiViewName ManufactureHelpRoleView = new EUiViewName("ManufactureHelpRoleView");

	public static readonly EUiViewName ForgingRootView = new EUiViewName("ForgingRootView");

	public static readonly EUiViewName RewardPopView = new EUiViewName("RewardPopView");

	public static readonly EUiViewName ResolutionListView = new EUiViewName("ResolutionListView");

	public static readonly EUiViewName BrightnessView = new EUiViewName("BrightnessView");

	public static readonly EUiViewName LogUploadView = new EUiViewName("LogUploadView");

	public static readonly EUiViewName ToolWindowView = new EUiViewName("ToolWindowView");

	public static readonly EUiViewName VulkanSetView = new EUiViewName("VulkanSetView");

	public static readonly EUiViewName PhotographView = new EUiViewName("PhotographView");

	public static readonly EUiViewName PhotographSetupView = new EUiViewName("PhotographSetupView");

	public static readonly EUiViewName PhotoSaveView = new EUiViewName("PhotoSaveView");

	public static readonly EUiViewName FightPhotographView = new EUiViewName("FightPhotographView");

	public static readonly EUiViewName FightPhotoResultView = new EUiViewName("FightPhotoResultView");

	public static readonly EUiViewName FightPhotoRewardView = new EUiViewName("FightPhotoRewardView");

	public static readonly EUiViewName FightPhotoMainView = new EUiViewName("FightPhotoMainView");

	public static readonly EUiViewName FightPhotoUnlockTipView = new EUiViewName("FightPhotoUnlockTipView");

	public static readonly EUiViewName FightPhotoEventTipView = new EUiViewName("FightPhotoEventTipView");

	public static readonly EUiViewName FightPhotoFocusView = new EUiViewName("FightPhotoFocusView");

	public static readonly EUiViewName FightPhotoLoadingView = new EUiViewName("FightPhotoLoadingView");

	public static readonly EUiViewName FightPhotoSaveView = new EUiViewName("FightPhotoSaveView");

	public static readonly EUiViewName CaptureCollectView = new EUiViewName("CaptureCollectView");

	public static readonly EUiViewName PhotoCameraView = new EUiViewName("PhotoCameraView");

	public static readonly EUiViewName PhotoMainView = new EUiViewName("PhotoMainView");

	public static readonly EUiViewName UseReviveItemView = new EUiViewName("UseReviveItemView");

	public static readonly EUiViewName PhantomBattleSkillInfoView = new EUiViewName("PhantomBattleSkillInfoView");

	public static readonly EUiViewName PhantomBattleFettersObtainView = new EUiViewName("PhantomBattleFettersObtainView");

	public static readonly EUiViewName CalabashUnlockItemView = new EUiViewName("CalabashUnlockItemView");

	public static readonly EUiViewName PhantomDecomposeView = new EUiViewName("PhantomBattleDecomposeView");

	public static readonly EUiViewName BattleUiSetView = new EUiViewName("BattleUiSetView");

	public static readonly EUiViewName AchievementMainView = new EUiViewName("AchievementMainView");

	public static readonly EUiViewName AchievementDetailView = new EUiViewName("AchievementDetailView");

	public static readonly EUiViewName AchievementFinishView = new EUiViewName("AchievementFinishView");

	public static readonly EUiViewName AchievementCompleteTipsView = new EUiViewName("AchievementCompleteTipsView");

	public static readonly EUiViewName ExploreProgressView = new EUiViewName("ExploreProgressView");

	public static readonly EUiViewName RoleBreachSuccessView = new EUiViewName("RoleBreachSuccessView");

	public static readonly EUiViewName LoginServerView = new EUiViewName("LoginServerView");

	public static readonly EUiViewName RoleGenderChangeView = new EUiViewName("RoleGenderChangeView");

	public static readonly EUiViewName RoleElementView = new EUiViewName("RoleElementView");

	public static readonly EUiViewName ComboTeachingView = new EUiViewName("ComboTeachingView");

	public static readonly EUiViewName ComboTimelineReplayView = new EUiViewName("ComboTimelineReplayView");

	public static readonly EUiViewName PersonalRootView = new EUiViewName("PersonalRootView");

	public static readonly EUiViewName PersonalOptionView = new EUiViewName("PersonalOptionView");

	public static readonly EUiViewName PersonalBirthView = new EUiViewName("PersonalBirthView");

	public static readonly EUiViewName PersonalEditView = new EUiViewName("PersonalEditView");

	public static readonly EUiViewName FrozenQteView = new EUiViewName("FrozenQteView");

	public static readonly EUiViewName InteractQteView = new EUiViewName("InteractQteView");

	public static readonly EUiViewName YouHuQteView = new EUiViewName("YouHuQteView");

	public static readonly EUiViewName XiaKongQteView = new EUiViewName("XiaKongQteView");

	public static readonly EUiViewName FreeRunningQteView = new EUiViewName("FreeRunningQteView");

	public static readonly EUiViewName CommonQteView = new EUiViewName("CommonQteView");

	public static readonly EUiViewName CommonQteNoIconView = new EUiViewName("CommonQteNoIconView");

	public static readonly EUiViewName CommonQteContinuousClickView = new EUiViewName("CommonQteContinuousClickView");

	public static readonly EUiViewName CommonQteLongPressView = new EUiViewName("CommonQteLongPressView");

	public static readonly EUiViewName CommonQteNoIconLongPressView = new EUiViewName("CommonQteNoIconLongPressView");

	public static readonly EUiViewName QtaView = new EUiViewName("QtaView");

	public static readonly EUiViewName PersonalRoleShowView = new EUiViewName("PersonalRoleShowView");

	public static readonly EUiViewName PersonalCardView = new EUiViewName("PersonalCardView");

	public static readonly EUiViewName CommonActivityView = new EUiViewName("CommonActivityView");

	public static readonly EUiViewName ActivityRewardPopUpView = new EUiViewName("ActivityRewardPopUpView");

	public static readonly EUiViewName LongShanUnlockView = new EUiViewName("LongShanUnlockView");

	public static readonly EUiViewName ActivityRunView = new EUiViewName("ActivityRunView");

	public static readonly EUiViewName ActivityRunSuccessView = new EUiViewName("ActivityRunSuccessView");

	public static readonly EUiViewName ActivityRunFailView = new EUiViewName("ActivityRunFailView");

	public static readonly EUiViewName BossRushMainView = new EUiViewName("BossRushMainView");

	public static readonly EUiViewName BossRushBuffInGameView = new EUiViewName("BossRushBuffInGameView");

	public static readonly EUiViewName ActivityTurntableRewardView = new EUiViewName("ActivityTurntableRewardView");

	public static readonly EUiViewName ActivityUnlockTipView = new EUiViewName("ActivityUnlockTipView");

	public static readonly EUiViewName TowerDefensePhantomView = new EUiViewName("TowerDefensePhantomView");

	public static readonly EUiViewName ActivityUnlockTipMoonChasingView = new EUiViewName("ActivityUnlockTipMoonChasingView");

	public static readonly EUiViewName CorniceMeetingMainView = new EUiViewName("CorniceMeetingMainView");

	public static readonly EUiViewName ActivityConditionView = new EUiViewName("ActivityConditionView");

	public static readonly EUiViewName CommonConditionView = new EUiViewName("CommonConditionView");

	public static readonly EUiViewName BlackCoastActivityMainView = new EUiViewName("BlackCoastActivityMainView");

	public static readonly EUiViewName BlackCoastActivityTaskView = new EUiViewName("BlackCoastActivityTaskView");

	public static readonly EUiViewName ActivityUnlockTipBlackCoastView = new EUiViewName("ActivityUnlockTipBlackCoastView");

	public static readonly EUiViewName ActivityUnlockTipDreamLinkView = new EUiViewName("ActivityUnlockTipDreamLinkView");

	public static readonly EUiViewName DreamLinkWhiteCatSettleView = new EUiViewName("DreamLinkWhiteCatSettleView");

	public static readonly EUiViewName ActivityInstanceEntranceView = new EUiViewName("ActivityInstanceEntranceView");

	public static readonly EUiViewName CommonRewardView = new EUiViewName("CommonRewardView");

	public static readonly EUiViewName PayRewardView = new EUiViewName("PayRewardView");

	public static readonly EUiViewName RoleIntroductionView = new EUiViewName("RoleIntroductionView");

	public static readonly EUiViewName QuestRewardView = new EUiViewName("QuestRewardView");

	public static readonly EUiViewName CompositeRewardView = new EUiViewName("CompositeRewardView");

	public static readonly EUiViewName ExploreRewardView = new EUiViewName("ExploreRewardView");

	public static readonly EUiViewName ExploreLevelRewardView = new EUiViewName("ExploreLevelRewardView");

	public static readonly EUiViewName BattlePassExtraRewardView = new EUiViewName("BattlePassExtraRewardView");

	public static readonly EUiViewName CommunicateView = new EUiViewName("CommunicateView");

	public static readonly EUiViewName FilterView = new EUiViewName("FilterView");

	public static readonly EUiViewName VisionFilterView = new EUiViewName("VisionFilterView");

	public static readonly EUiViewName SortView = new EUiViewName("SortView");

	public static readonly EUiViewName CommonItemSelectViewLeft = new EUiViewName("CommonItemSelectViewLeft");

	public static readonly EUiViewName CommonItemSelectViewRight = new EUiViewName("CommonItemSelectViewRight");

	public static readonly EUiViewName VisionEquipmentView = new EUiViewName("VisionEquipmentView");

	public static readonly EUiViewName VisionLevelUpView = new EUiViewName("VisionLevelUpView");

	public static readonly EUiViewName VisionSlotView = new EUiViewName("VisionSlotView");

	public static readonly EUiViewName VisionIntensifyView = new EUiViewName("VisionIntensifyView");

	public static readonly EUiViewName VisionSlotSuccessView = new EUiViewName("VisionSlotSuccessView");

	public static readonly EUiViewName VisionLevelUpSuccessView = new EUiViewName("VisionLevelUpSuccessView");

	public static readonly EUiViewName VisionRecommendView = new EUiViewName("VisionRecommendView");

	public static readonly EUiViewName VisionNewRecommendView = new EUiViewName("VisionNewRecommendView");

	public static readonly EUiViewName VisionNewRecommendPreviewView = new EUiViewName("VisionNewRecommendPreviewView");

	public static readonly EUiViewName VisionLookOverView = new EUiViewName("VisionLookOverView");

	public static readonly EUiViewName VisionSkinView = new EUiViewName("VisionSkinView");

	public static readonly EUiViewName VisionAssembleView = new EUiViewName("VisionAssembleView");

	public static readonly EUiViewName SignalDecodeView = new EUiViewName("SignalDecodeView");

	public static readonly EUiViewName SignalDeviceView = new EUiViewName("SignalDeviceView");

	public static readonly EUiViewName SignalDeviceChasingMoonView = new EUiViewName("SignalDeviceChasingMoonView");

	public static readonly EUiViewName QuestFailRangeTipsView = new EUiViewName("QuestFailRangeTipsView");

	public static readonly EUiViewName RoleLevelUpSuccessAttributeView = new EUiViewName("RoleLevelUpSuccessAttributeView");

	public static readonly EUiViewName RoleLevelUpSuccessEffectView = new EUiViewName("RoleLevelUpSuccessEffectView");

	public static readonly EUiViewName CommonSingleInputView = new EUiViewName("CommonSingleInputView");

	public static readonly EUiViewName CommonModifyNameInputView = new EUiViewName("CommonModifyNameInputView");

	public static readonly EUiViewName CommonMultiInputView = new EUiViewName("CommonMultiInputView");

	public static readonly EUiViewName CdKeyInputView = new EUiViewName("CdKeyInputView");

	public static readonly EUiViewName VersionCheckView = new EUiViewName("VersionCheckView");

	public static readonly EUiViewName VisionAssembleInputView = new EUiViewName("VisionAssembleInputView");

	public static readonly EUiViewName PingView = new EUiViewName("PingView");

	public static readonly EUiViewName RogueInfoView = new EUiViewName("RogueInfoView");

	public static readonly EUiViewName RogueShopView = new EUiViewName("RogueShopView");

	public static readonly EUiViewName RogueRoomTip = new EUiViewName("RogueRoomTip");

	public static readonly EUiViewName RoguelikeInstanceView = new EUiViewName("RoguelikeInstanceView");

	public static readonly EUiViewName RoguelikeSelectRoleView = new EUiViewName("RoguelikeSelectRoleView");

	public static readonly EUiViewName RoguelikeBossChallengeView = new EUiViewName("RoguelikeBossChallengeView");

	public static readonly EUiViewName RoguelikeBossChallengeBuffDetailView = new EUiViewName("RoguelikeBossChallengeBuffDetailView");

	public static readonly EUiViewName RoguelikeSettleView = new EUiViewName("RoguelikeSettleView");

	public static readonly EUiViewName RoguelikeExitTips = new EUiViewName("RoguelikeExitTips");

	public static readonly EUiViewName WeeklyRogueExitTips = new EUiViewName("WeeklyRogueExitTips");

	public static readonly EUiViewName WeeklyRogueResultCheckView = new EUiViewName("WeeklyRogueResultCheckView");

	public static readonly EUiViewName RoguelikeRoomFloatTips = new EUiViewName("RoguelikeRoomFloatTips");

	public static readonly EUiViewName BattleFloatTipsView = new EUiViewName("BattleFloatTipsView");

	public static readonly EUiViewName LoadingView = new EUiViewName("LoadingView");

	public static readonly EUiViewName RacingBetsLoadingView = new EUiViewName("RacingBetsLoadingView");

	public static readonly EUiViewName CyberpunkLoadingView = new EUiViewName("CyberpunkLoadingView");

	public static readonly EUiViewName FadeLoadingView = new EUiViewName("FadeLoadingView");

	public static readonly EUiViewName RoleLoadingView = new EUiViewName("RoleLoadingView");

	public static readonly EUiViewName SpecialTransitionView = new EUiViewName("SpecialTransitionView");

	public static readonly EUiViewName BlackScreenTextView = new EUiViewName("BlackScreenTextView");

	public static readonly EUiViewName RoguelikeSkillView = new EUiViewName("RoguelikeSkillView");

	public static readonly EUiViewName RoguelikeActivityView = new EUiViewName("RoguelikeActivityView");

	public static readonly EUiViewName SoundAreaPlayTips = new EUiViewName("SoundAreaPlayTips");

	public static readonly EUiViewName ExploreDetailView = new EUiViewName("ExploreDetailView");

	public static readonly EUiViewName MapAreaShowView = new EUiViewName("MapAreaShowView");

	public static readonly EUiViewName MapExploreDetailView = new EUiViewName("MapExploreDetailView");

	public static readonly EUiViewName MapPlayPointDetailView = new EUiViewName("MapPlayPointDetailView");

	public static readonly EUiViewName MapExploreStoryView = new EUiViewName("MapExploreStoryView");

	public static readonly EUiViewName RoguelikeMemoryPlaceView = new EUiViewName("RoguelikeMemoryPlaceView");

	public static readonly EUiViewName RoguelikeAchievementView = new EUiViewName("RoguelikeAchievementView");

	public static readonly EUiViewName RoguelikeTokenOverView = new EUiViewName("RoguelikeTokenOverView");

	public static readonly EUiViewName ExploreLevelView = new EUiViewName("ExploreLevelView");

	public static readonly EUiViewName ExploreLevelPreviewView = new EUiViewName("ExploreLevelPreviewView");

	public static readonly EUiViewName RoguelikeRandomEventView = new EUiViewName("RoguelikeRandomEventView");

	public static readonly EUiViewName RogueBattleRandomEventView = new EUiViewName("RogueBattleRandomEventView");

	public static readonly EUiViewName RogueBattleSelectTokenView = new EUiViewName("RogueBattleSelectTokenView");

	public static readonly EUiViewName RogueBattlePhantomSelectView = new EUiViewName("RogueBattlePhantomSelectView");

	public static readonly EUiViewName RogueBattleShopView = new EUiViewName("RogueBattleShopView");

	public static readonly EUiViewName RogueBattleSettleView = new EUiViewName("RogueBattleSettleView");

	public static readonly EUiViewName RogueBattleTeamEditView = new EUiViewName("RogueBattleTeamEditView");

	public static readonly EUiViewName RogueBattleBuyRoleView = new EUiViewName("RogueBattleBuyRoleView");

	public static readonly EUiViewName RogueBattleRoleBuffSelectView = new EUiViewName("RogueBattleRoleBuffSelectView");

	public static readonly EUiViewName RogueBattleRoleStarUpView = new EUiViewName("RogueBattleRoleStarUpView");

	public static readonly EUiViewName RogueBattleLinkUnlockView = new EUiViewName("RogueBattleLinkUnlockView");

	public static readonly EUiViewName RogueBattleEnvironmentBuffView = new EUiViewName("RogueBattleEnvironmentBuffView");

	public static readonly EUiViewName RogueAttributeDetailView = new EUiViewName("RogueAttributeDetailView");

	public static readonly EUiViewName WeeklyRogueAttributeDetailView = new EUiViewName("WeeklyRogueAttributeDetailView");

	public static readonly EUiViewName WhiteCatWarningTips = new EUiViewName("WhiteCatWarningTips");

	public static readonly EUiViewName BlackCatWarningTips = new EUiViewName("BlackCatWarningTips");

	public static readonly EUiViewName DreamLinkDungeonView = new EUiViewName("DreamLinkDungeonView");

	public static readonly EUiViewName DreamLinkMainView = new EUiViewName("DreamLinkMainView");

	public static readonly EUiViewName DreamLinkWhiteCatView = new EUiViewName("DreamLinkWhiteCatView");

	public static readonly EUiViewName DreamLinkWorldRunView = new EUiViewName("DreamLinkWorldRunView");

	public static readonly EUiViewName DreamLinkRewardViewEnergy = new EUiViewName("DreamLinkRewardViewEnergy");

	public static readonly EUiViewName DreamLinkRewardViewLimit = new EUiViewName("DreamLinkRewardViewLimit");

	public static readonly EUiViewName LordGymUnlockTipView = new EUiViewName("LordGymUnlockTipView");

	public static readonly EUiViewName LordChallengeResultView = new EUiViewName("LordChallengeResultView");

	public static readonly EUiViewName ItemDeliverView = new EUiViewName("ItemDeliverView");

	public static readonly EUiViewName NewMissionTips = new EUiViewName("NewMissionTips");

	public static readonly EUiViewName QuestLockPreview = new EUiViewName("QuestLockPreview");

	public static readonly EUiViewName CsQuestLockPreview = new EUiViewName("CsQuestLockPreview");

	public static readonly EUiViewName SilentAreaRewardPreviewPopView = new EUiViewName("SilentAreaRewardPreviewPopView");

	public static readonly EUiViewName RoguelikeBlackFlowerPreviewView = new EUiViewName("RoguelikeBlackFlowerPreviewView");

	public static readonly EUiViewName RepeatKeyTipsView = new EUiViewName("RepeatKeyTipsView");

	public static readonly EUiViewName RemainStarWarningTips = new EUiViewName("RemainStarWarningTips");

	public static readonly EUiViewName MemoryFragmentMainView = new EUiViewName("MemoryFragmentMainView");

	public static readonly EUiViewName ObtainFragmentView = new EUiViewName("ObtainFragmentView");

	public static readonly EUiViewName MemoryDetailView = new EUiViewName("MemoryDetailView");

	public static readonly EUiViewName FragmentedCluesView = new EUiViewName("FragmentedCluesView");

	public static readonly EUiViewName RoguelikeUnlockTips = new EUiViewName("RoguelikeUnlockTips");

	public static readonly EUiViewName ChangeActionTipsView = new EUiViewName("ChangeActionTipsView");

	public static readonly EUiViewName ChangeModeTipsView = new EUiViewName("ChangeModeTipsView");

	public static readonly EUiViewName VisionRecoveryResultView = new EUiViewName("VisionRecoveryResultView");

	public static readonly EUiViewName VisionRecoveryBatchResultView = new EUiViewName("VisionRecoveryBatchResultView");

	public static readonly EUiViewName VisionRefineAttributeSelectView = new EUiViewName("VisionRefineAttributeSelectView");

	public static readonly EUiViewName VisionRefineResultView = new EUiViewName("VisionRefineResultView");

	public static readonly EUiViewName VisionRefineSubResultView = new EUiViewName("VisionRefineSubResultView");

	public static readonly EUiViewName RoleTagDetailView = new EUiViewName("RoleTagDetailView");

	public static readonly EUiViewName RoguelikeInstanceEntrySelectView = new EUiViewName("RoguelikeInstanceEntrySelectView");

	public static readonly EUiViewName RoguelikeSpecialDetailView = new EUiViewName("RoguelikeSpecialDetailView");

	public static readonly EUiViewName RoguelikeSelectSpecialView = new EUiViewName("RoguelikeSelectSpecialView");

	public static readonly EUiViewName RoguelikeEntranceView = new EUiViewName("RoguelikeEntranceView");

	public static readonly EUiViewName RoguelikeRoleAffixDetailView = new EUiViewName("RoguelikeRoleAffixDetailView");

	public static readonly EUiViewName RoguelikePhantomNewUnlockView = new EUiViewName("RoguelikePhantomNewUnlockView");

	public static readonly EUiViewName RoguelikeAchieveView = new EUiViewName("RoguelikeAchieveView");

	public static readonly EUiViewName CollectItemView = new EUiViewName("CollectItemView");

	public static readonly EUiViewName DifficultUnlockTipView = new EUiViewName("DifficultUnlockTipView");

	public static readonly EUiViewName LongShanView = new EUiViewName("LongShanView");

	public static readonly EUiViewName ExploreMissionView = new EUiViewName("ExploreMissionView");

	public static readonly EUiViewName RoleBreakPreviewView = new EUiViewName("RoleBreakPreviewView");

	public static readonly EUiViewName TowerDefenseWaveTipView = new EUiViewName("TowerDefenceWaveTipView");

	public static readonly EUiViewName TowerDefenseStrengthenTipsView = new EUiViewName("TowerDefenseStrengthenTipsView");

	public static readonly EUiViewName TowerDefenseInBattleTips = new EUiViewName("TowerDefenceInBattleTips");

	public static readonly EUiViewName TuningStandView = new EUiViewName("TuningStandView");

	public static readonly EUiViewName MoonChasingMainView = new EUiViewName("MoonChasingMainView");

	public static readonly EUiViewName MoonChasingUnlockRoleView = new EUiViewName("MoonChasingUnlockRoleView");

	public static readonly EUiViewName BuildingTipsInfoView = new EUiViewName("BuildingTipsInfoView");

	public static readonly EUiViewName BuildingLevelUpView = new EUiViewName("BuildingLevelUpView");

	public static readonly EUiViewName ScratchTicketMainView = new EUiViewName("ScratchTicketMainView");

	public static readonly EUiViewName BusinessMainView = new EUiViewName("BusinessMainView");

	public static readonly EUiViewName BusinessTipsTravelView = new EUiViewName("BusinessTipsTravelView");

	public static readonly EUiViewName BusinessTipsShopView = new EUiViewName("BusinessTipsShopView");

	public static readonly EUiViewName BusinessTipsBurstView = new EUiViewName("BusinessTipsBurstView");

	public static readonly EUiViewName BusinessTipsResultView = new EUiViewName("BusinessTipsResultView");

	public static readonly EUiViewName BusinessTipsFinishView = new EUiViewName("BusinessTipsFinishView");

	public static readonly EUiViewName BusinessTipsPopularityUpView = new EUiViewName("BusinessTipsPopularityUpView");

	public static readonly EUiViewName BusinessHelperView = new EUiViewName("BusinessHelperView");

	public static readonly EUiViewName SdkMailView = new EUiViewName("SdkMailView");

	public static readonly EUiViewName SdkLoginView = new EUiViewName("SdkLoginView");

	public static readonly EUiViewName SdkTipsPopUpView = new EUiViewName("SdkTipsPopUpView");

	public static readonly EUiViewName SdkEnterTipsView = new EUiViewName("SdkEnterTipsView");

	public static readonly EUiViewName SdkTipsMiddlePopUpView = new EUiViewName("SdkTipsMiddlePopUpView");

	public static readonly EUiViewName SdkLoadPopUpView = new EUiViewName("SdkLoadPopUpView");

	public static readonly EUiViewName MoonChasingTaskView = new EUiViewName("MoonChasingTaskView");

	public static readonly EUiViewName RewardMainView = new EUiViewName("RewardMainView");

	public static readonly EUiViewName MoonChasingHandbookView = new EUiViewName("MoonChasingHandbookView");

	public static readonly EUiViewName MoonChasingMemoryView = new EUiViewName("MoonChasingMemoryView");

	public static readonly EUiViewName MoonChasingMemoryDetailView = new EUiViewName("MoonChasingMemoryDetailView");

	public static readonly EUiViewName RoleGrowingMainView = new EUiViewName("RoleGrowingMainView");

	public static readonly EUiViewName RoleGrowingTaskView = new EUiViewName("RoleGrowingTaskView");

	public static readonly EUiViewName InstanceDungeonEntranceRootView = new EUiViewName("InstanceDungeonEntranceRootView");

	public static readonly EUiViewName MowingBuffView = new EUiViewName("MowingBuffView");

	public static readonly EUiViewName MowingRiskBuffTipView = new EUiViewName("MowingRiskBuffTipView");

	public static readonly EUiViewName MowingBuffNewBuffTipsView = new EUiViewName("MowingBuffNewBuffTipsView");

	public static readonly EUiViewName VersionPreheatQuestDetailView = new EUiViewName("VersionPreheatQuestDetailView");

	public static readonly EUiViewName VersionPreheatVoteView = new EUiViewName("VersionPreheatVoteView");

	public static readonly EUiViewName CookMechanismRootView = new EUiViewName("CookMechanismRootView");

	public static readonly EUiViewName Spring25MainView = new EUiViewName("Spring25MainView");

	public static readonly EUiViewName Spring25DialogueView = new EUiViewName("Spring25DialogueView");

	public static readonly EUiViewName Spring25EnvelopeView = new EUiViewName("Spring25EnvelopeView");

	public static readonly EUiViewName Spring25LetterListView = new EUiViewName("Spring25LetterListView");

	public static readonly EUiViewName Spring25InfoView = new EUiViewName("Spring25InfoView");

	public static readonly EUiViewName MapTravelMainView = new EUiViewName("MapTravelMainView");

	public static readonly EUiViewName ActivityUnlockTipMapTravelView = new EUiViewName("ActivityUnlockTipMapTravelView");

	public static readonly EUiViewName TravelLevelTipsView = new EUiViewName("TravelLevelTipsView");

	public static readonly EUiViewName ActivityRegressStartupView = new EUiViewName("ActivityRegressStartupView");

	public static readonly EUiViewName ActivityRegressNewVersionMainView = new EUiViewName("ActivityRegressNewVersionMainView");

	public static readonly EUiViewName ActivityRegressMainView = new EUiViewName("ActivityRegressMainView");

	public static readonly EUiViewName ActivityRegressQuestionnaireView = new EUiViewName("ActivityRegressQuestionnaireView");

	public static readonly EUiViewName ActivityRegressTaskMainView = new EUiViewName("ActivityRegressTaskMainView");

	public static readonly EUiViewName ActivityRecommendView = new EUiViewName("ActivityRecommendView");

	public static readonly EUiViewName DigitalScreenaView = new EUiViewName("DigitalScreenA");

	public static readonly EUiViewName DigitalScreenbView = new EUiViewName("DigitalScreenB");

	public static readonly EUiViewName GachaPoolDetailView = new EUiViewName("GachaPoolDetailView");

	public static readonly EUiViewName RogueSilentAreaFloatTips = new EUiViewName("RogueSilentAreaFloatTips");

	public static readonly EUiViewName CorniceMeetingSettleView = new EUiViewName("CorniceMeetingSettleView");

	public static readonly EUiViewName MobileSwitchInputView = new EUiViewName("MobileSwitchInputView");

	public static readonly EUiViewName SdkPayProductInformationView = new EUiViewName("SdkPayProductInformationView");

	public static readonly EUiViewName DarkCoastDeliveryMainView = new EUiViewName("DarkCoastDeliveryMainView");

	public static readonly EUiViewName DarkCoastDeliveryLevelUpView = new EUiViewName("DarkCoastDeliveryLevelUpView");

	public static readonly EUiViewName BattleLinkView = new EUiViewName("BattleLinkView");

	public static readonly EUiViewName OperationPreferencesView = new EUiViewName("OperationPreferencesView");

	public static readonly EUiViewName MailBindView = new EUiViewName("MailBindView");

	public static readonly EUiViewName SkinRootView = new EUiViewName("SkinRootView");

	public static readonly EUiViewName RecommendQualityView = new EUiViewName("RecommendQualityView");

	public static readonly EUiViewName MowingTowerMainView = new EUiViewName("MowingTowerMainView");

	public static readonly EUiViewName MowingTowerFloorView = new EUiViewName("MowingTowerFloorView");

	public static readonly EUiViewName MowingTowerBuffView = new EUiViewName("MowingTowerBuffView");

	public static readonly EUiViewName MowingTowerRewardView = new EUiViewName("MowingTowerRewardView");

	public static readonly EUiViewName LifePointView = new EUiViewName("LifePointView");

	public static readonly EUiViewName CheckInteractionView = new EUiViewName("CheckInteractionView");

	public static readonly EUiViewName BigStuffedDollView = new EUiViewName("BigStuffedDollView");

	public static readonly EUiViewName FlySettlementView = new EUiViewName("FlySettlementView");

	public static readonly EUiViewName SkinObtainView = new EUiViewName("SkinObtainView");

	public static readonly EUiViewName FlySkinObtainView = new EUiViewName("FlySkinObtainView");

	public static readonly EUiViewName SkinShowView = new EUiViewName("SkinShowView");

	public static readonly EUiViewName SkinBuyDetailView = new EUiViewName("SkinBuyDetailView");

	public static readonly EUiViewName FlySkinBuyDetailView = new EUiViewName("FlySkinBuyDetailView");

	public static readonly EUiViewName FlySkinShowView = new EUiViewName("FlySkinShowView");

	public static readonly EUiViewName MotorSkinBuyDetailView = new EUiViewName("MotorSkinBuyDetailView");

	public static readonly EUiViewName MechaSkinBuyDetailView = new EUiViewName("MechaSkinBuyDetailView");

	public static readonly EUiViewName EquipBuffItemDetailView = new EUiViewName("EquipBuffItemDetailView");

	public static readonly EUiViewName RoleOrnamentShowView = new EUiViewName("RoleOrnamentShowView");

	public static readonly EUiViewName SpecialItemSummonShowView = new EUiViewName("SpecialItemSummonShowView");

	public static readonly EUiViewName WeaponSkinShowView = new EUiViewName("WeaponSkinShowView");

	public static readonly EUiViewName DockyardView = new EUiViewName("DockyardView");

	public static readonly EUiViewName DockyardWareHouseView = new EUiViewName("DockyardWareHouseView");

	public static readonly EUiViewName DockyardCageView = new EUiViewName("DockyardCageView");

	public static readonly EUiViewName DockyardShopMainView = new EUiViewName("DockyardShopMainView");

	public static readonly EUiViewName DockyardInteractView = new EUiViewName("DockyardInteractView");

	public static readonly EUiViewName FishingDockView = new EUiViewName("FishingDockView");

	public static readonly EUiViewName SailingView = new EUiViewName("SailingView");

	public static readonly EUiViewName ShipSkinView = new EUiViewName("ShipSkinView");

	public static readonly EUiViewName FishingQteView = new EUiViewName("FishingQteView");

	public static readonly EUiViewName FishingQtePauseView = new EUiViewName("FishingQtePauseView");

	public static readonly EUiViewName FishingQteSuccessView = new EUiViewName("FishingQteSuccessView");

	public static readonly EUiViewName DockyardInteractFinishTipsView = new EUiViewName("DockyardInteractFinishTipsView");

	public static readonly EUiViewName FishingTechRootView = new EUiViewName("FishingTechRootView");

	public static readonly EUiViewName FishingLevelUpTips = new EUiViewName("FishingLevelUpTips");

	public static readonly EUiViewName FishingWarningTips = new EUiViewName("FishingWarningTips");

	public static readonly EUiViewName FishingQuestView = new EUiViewName("FishingQuestView");

	public static readonly EUiViewName FishingHandBookView = new EUiViewName("FishingHandBookView");

	public static readonly EUiViewName FishingTimeLimitView = new EUiViewName("FishingTimeLimitView");

	public static readonly EUiViewName FishingActivityUnlockView = new EUiViewName("FishingActivityUnlockView");

	public static readonly EUiViewName FishingHandBookRewardView = new EUiViewName("FishingHandBookRewardView");

	public static readonly EUiViewName FishingLoadingView = new EUiViewName("FishingLoadingView");

	public static readonly EUiViewName FishingTechLevelUpSuccessView = new EUiViewName("FishingTechLevelUpSuccessView");

	public static readonly EUiViewName FishingLevelUpView = new EUiViewName("FishingLevelUpView");

	public static readonly EUiViewName RacingBetsMainView = new EUiViewName("RacingBetsMainView");

	public static readonly EUiViewName RacingBetsBettingView = new EUiViewName("RacingBetsBettingView");

	public static readonly EUiViewName RacingBetsRewardView = new EUiViewName("RacingBetsRewardView");

	public static readonly EUiViewName RacingBetsConfirmBoxView = new EUiViewName("RacingBetsConfirmBoxView");

	public static readonly EUiViewName CyberpunkConfirmBoxView = new EUiViewName("CyberpunkConfirmBoxView");

	public static readonly EUiViewName RacingBetsGamePlayView = new EUiViewName("RacingBetsGamePlayView");

	public static readonly EUiViewName RacingBetsGamePlayPreviewView = new EUiViewName("RacingBetsGamePlayPreviewView");

	public static readonly EUiViewName RacingBetsHistoryView = new EUiViewName("RacingBetsHistoryView");

	public static readonly EUiViewName RacingBetsRankView = new EUiViewName("RacingBetsRankView");

	public static readonly EUiViewName RacingBetsMatchView = new EUiViewName("RacingBetsMatchView");

	public static readonly EUiViewName RacingBetsSuccessTip = new EUiViewName("RacingBetsSuccessTip");

	public static readonly EUiViewName RacingBetsFailTip = new EUiViewName("RacingBetsFailTip");

	public static readonly EUiViewName RacingBetsActivityRewardView = new EUiViewName("RacingBetsActivityRewardView");

	public static readonly EUiViewName RacingBetsDungeonBeginTip = new EUiViewName("RacingBetsDungeonBeginTip");

	public static readonly EUiViewName RacingBetsDangoSkillView = new EUiViewName("RacingBetsDangoSkillView");

	public static readonly EUiViewName RacingBetsDangoTerrainView = new EUiViewName("RacingBetsDangoTerrainView");

	public static readonly EUiViewName RacingBetsDangoSkillTip = new EUiViewName("RacingBetsDangoSkillTip");

	public static readonly EUiViewName RacingBetsTerrainTip = new EUiViewName("RacingBetsTerrainTip");

	public static readonly EUiViewName RacingBetsSpecialTip = new EUiViewName("RacingBetsSpecialTip");

	public static readonly EUiViewName RacingBetsDangoFrameTipView = new EUiViewName("RacingBetsDangoFrameTipView");

	public static readonly EUiViewName RacingBetsDungeonResultView = new EUiViewName("RacingBetsDungeonResultView");

	public static readonly EUiViewName RacingBetsDangoActivityOpenTips = new EUiViewName("RacingBetsDangoActivityOpenTips");

	public static readonly EUiViewName SkipMainQuestWindowView = new EUiViewName("SkipMainQuestWindowView");

	public static readonly EUiViewName DirectTrainProView = new EUiViewName("DirectTrainProView");

	public static readonly EUiViewName DirectTrainDetailView = new EUiViewName("DirectTrainDetailView");

	public static readonly EUiViewName ShipTogetherView = new EUiViewName("ShipTogetherView");

	public static readonly EUiViewName ChapterA = new EUiViewName("ChapterA");

	public static readonly EUiViewName PlotChapterA = new EUiViewName("PlotChapterA");

	public static readonly EUiViewName SolarSpeedRewardView = new EUiViewName("SolarSpeedRewardView");

	public static readonly EUiViewName SolarSpeedResultView = new EUiViewName("SolarSpeedResultView");

	public static readonly EUiViewName HiddenBossWindow = new EUiViewName("HiddenBossWindow");

	public static readonly EUiViewName ComposeCarryOnView = new EUiViewName("ComposeCarryOnView");

	public static readonly EUiViewName LiuLiDaoLingView = new EUiViewName("LiuLiDaoLingView");

	public static readonly EUiViewName GuYingXiongKaiView = new EUiViewName("GuYingXiongKaiView");

	public static readonly EUiViewName ShipTowerView = new EUiViewName("ShipTowerView");

	public static readonly EUiViewName RoleTowerActivityView = new EUiViewName("RoleTowerActivityView");

	public static readonly EUiViewName RoleTowerLoadingView = new EUiViewName("RoleTowerLoadingView");

	public static readonly EUiViewName RoleTowerPrepareView = new EUiViewName("RoleTowerPrepareView");

	public static readonly EUiViewName RoleTowerMonsterDetailView = new EUiViewName("RoleTowerMonsterDetailView");

	public static readonly EUiViewName RoleTowerTokenView = new EUiViewName("RoleTowerTokenView");

	public static readonly EUiViewName RoleTowerRankView = new EUiViewName("RoleTowerRankView");

	public static readonly EUiViewName RoleTowerLevelSelectView = new EUiViewName("RoleTowerLevelSelectView");

	public static readonly EUiViewName RoleTowerRewardView = new EUiViewName("RoleTowerRewardView");

	public static readonly EUiViewName RoleTowerVisionDetailView = new EUiViewName("RoleTowerVisionDetailView");

	public static readonly EUiViewName RoleTowerRolePropertyView = new EUiViewName("RoleTowerRolePropertyView");

	public static readonly EUiViewName RoleTowerAttributeDetailView = new EUiViewName("RoleTowerAttributeDetailView");

	public static readonly EUiViewName RoleTowerMonsterSelectView = new EUiViewName("RoleTowerMonsterSelectView");

	public static readonly EUiViewName RoleTowerCountdownView = new EUiViewName("RoleTowerCountdownView");

	public static readonly EUiViewName RoleTowerWaveView = new EUiViewName("RoleTowerWaveView");

	public static readonly EUiViewName RoleTowerBossTipsView = new EUiViewName("RoleTowerBossTipsView");

	public static readonly EUiViewName RoleTowerBuffDetailView = new EUiViewName("RoleTowerBuffDetailView");

	public static readonly EUiViewName RoleTowerPauseView = new EUiViewName("RoleTowerPauseView");

	public static readonly EUiViewName RoleTowerSaveExitConfirm = new EUiViewName("RoleTowerSaveExitConfirm");

	public static readonly EUiViewName RoleTowerFloorSettleView = new EUiViewName("RoleTowerFloorSettleView");

	public static readonly EUiViewName RoleTowerStarUpView = new EUiViewName("RoleTowerStarUpView");

	public static readonly EUiViewName RoleTowerResultView = new EUiViewName("RoleTowerResultView");

	public static readonly EUiViewName RoleTowerTimeRecordView = new EUiViewName("RoleTowerTimeRecordView");

	public static readonly EUiViewName RoleTowerExitButtonView = new EUiViewName("RoleTowerExitButtonView");

	public static readonly EUiViewName ShipTowerBuffView = new EUiViewName("ShipTowerBuffView");

	public static readonly EUiViewName ShipTowerFightFinishView = new EUiViewName("ShipTowerFightFinishView");

	public static readonly EUiViewName ShipTowerDescView = new EUiViewName("ShipTowerDescView");

	public static readonly EUiViewName ShipTowerResetView = new EUiViewName("ShipTowerResetView");

	public static readonly EUiViewName ShipTowerGetBuffView = new EUiViewName("ShipTowerGetBuffView");

	public static readonly EUiViewName ShipTowerCoverView = new EUiViewName("ShipTowerCoverView");

	public static readonly EUiViewName ShipTowerRewardView = new EUiViewName("ShipTowerRewardView");

	public static readonly EUiViewName ShipTowerPassBuffShowView = new EUiViewName("ShipTowerPassBuffShowView");

	public static readonly EUiViewName ShipTowerTeamRecommendView = new EUiViewName("ShipTowerTeamRecommendView");

	public static readonly EUiViewName ShipTowerMonsterDescView = new EUiViewName("ShipTowerMonsterDescView");

	public static readonly EUiViewName ShipTowerRecordView = new EUiViewName("ShipTowerRecordView");

	public static readonly EUiViewName ShipTowerReviewView = new EUiViewName("ShipTowerReviewView");

	public static readonly EUiViewName ShipTowerCountDownView = new EUiViewName("ShipTowerCountDownView");

	public static readonly EUiViewName ShipTowerShowBuffView = new EUiViewName("ShipTowerShowBuffView");

	public static readonly EUiViewName ShipTowerLoadingView = new EUiViewName("ShipTowerLoadingView");

	public static readonly EUiViewName ShipTowerWelcomeView = new EUiViewName("ShipTowerWelcomeView");

	public static readonly EUiViewName ShipTowerLevelInfoView = new EUiViewName("ShipTowerLevelInfoView");

	public static readonly EUiViewName WeeklyRogueEnvironmentTips = new EUiViewName("WeeklyRogueEnvironmentTips");

	public static readonly EUiViewName NetworkDetectionView = new EUiViewName("NetworkDetectionView");

	public static readonly EUiViewName NetworkDetectionSelectServerView = new EUiViewName("NetworkDetectionSelectServerView");

	public static readonly EUiViewName DangoAbyssInsSelectView = new EUiViewName("DangoAbyssInsSelectView");

	public static readonly EUiViewName DangoAbyssEntranceView = new EUiViewName("DangoAbyssEntranceView");

	public static readonly EUiViewName DangoAbyssRootView = new EUiViewName("DangoAbyssRootView");

	public static readonly EUiViewName DangoAbyssLevelUpView = new EUiViewName("DangoAbyssLevelUpView");

	public static readonly EUiViewName DangoAbyssPluginEquipView = new EUiViewName("DangoAbyssPluginEquipView");

	public static readonly EUiViewName DangoAbyssSelectDangoView = new EUiViewName("DangoAbyssSelectDangoView");

	public static readonly EUiViewName DangoAbyssPluginRecoveryView = new EUiViewName("DangoAbyssPluginRecoveryView");

	public static readonly EUiViewName DangoAbyssPluginRecoveryResultView = new EUiViewName("DangoAbyssPluginRecoveryResultView");

	public static readonly EUiViewName DangoAbyssRankView = new EUiViewName("DangoAbyssRankView");

	public static readonly EUiViewName DangoAbyssWorldView = new EUiViewName("DangoAbyssWorldView");

	public static readonly EUiViewName DangoAbyssWorldLoadingView = new EUiViewName("DangoAbyssWorldLoadingView");

	public static readonly EUiViewName DangoAbyssInfoView = new EUiViewName("DangoAbyssInfoView");

	public static readonly EUiViewName DangoAbyssTimeLimitRewardView = new EUiViewName("DangoAbyssTimeLimitRewardView");

	public static readonly EUiViewName DangoAbyssCommonRewardView = new EUiViewName("DangoAbyssCommonRewardView");

	public static readonly EUiViewName DangoAbyssTimeLimitRewardActivityView = new EUiViewName("DangoAbyssTimeLimitRewardActivityView");

	public static readonly EUiViewName DangoAbyssCommonRewardActivityView = new EUiViewName("DangoAbyssCommonRewardActivityView");

	public static readonly EUiViewName DangoAbyssShopView = new EUiViewName("DangoAbyssShopView");

	public static readonly EUiViewName DangoAbyssGetDangoView = new EUiViewName("DangoAbyssGetDangoView");

	public static readonly EUiViewName DangoAbyssActivityOpen = new EUiViewName("DangoAbyssActivityOpen");

	public static readonly EUiViewName DangoAbyssNpcTips = new EUiViewName("DangoAbyssNpcTips");

	public static readonly EUiViewName DangoAbyssAttributeDetailView = new EUiViewName("DangoAbyssAttributeDetailView");

	public static readonly EUiViewName GravityFlipView = new EUiViewName("GravityFlipView");

	public static readonly EUiViewName BabelTowerMainView = new EUiViewName("BabelTowerMainView");

	public static readonly EUiViewName BabelTowerBuffSelectView = new EUiViewName("BabelTowerBuffSelectView");

	public static readonly EUiViewName BabelTowerNormalLevelChoseView = new EUiViewName("BabelTowerNormalLevelChoseView");

	public static readonly EUiViewName BabelTowerHardLevelChoseView = new EUiViewName("BabelTowerHardLevelChoseView");

	public static readonly EUiViewName BabelTowerDeTermSelectView = new EUiViewName("BabelTowerDeTermSelectView");

	public static readonly EUiViewName BabelTowerDeTermSelectViewNew = new EUiViewName("BabelTowerDeTermSelectViewNew");

	public static readonly EUiViewName BabelTowerLevelInfoView = new EUiViewName("BabelTowerLevelInfoView");

	public static readonly EUiViewName BabelTowerQuestView = new EUiViewName("BabelTowerQuestView");

	public static readonly EUiViewName TowerDefenseRankView = new EUiViewName("TowerDefenseRankView");

	public static readonly EUiViewName TowerDefenseRankViewV2 = new EUiViewName("TowerDefenseRankViewV2");

	public static readonly EUiViewName TowerDefenseRewardView = new EUiViewName("TowerDefenseRewardView");

	public static readonly EUiViewName TowerDefenseSettleView = new EUiViewName("TowerDefenseSettleView");

	public static readonly EUiViewName TowerDefensePopupView = new EUiViewName("TowerDefensePopupView");

	public static readonly EUiViewName BabelTowerItemInfoView = new EUiViewName("BabelTowerItemInfoView");

	public static readonly EUiViewName BabelTowerResetView = new EUiViewName("BabelTowerResetView");

	public static readonly EUiViewName ActivityUnlockTipAvignonView = new EUiViewName("ActivityUnlockTipAvignonView");

	public static readonly EUiViewName AvignonActivityMainView = new EUiViewName("AvignonActivityMainView");

	public static readonly EUiViewName AvignonStageTaskView = new EUiViewName("AvignonStageTaskView");

	public static readonly EUiViewName PlayerTitleInfoTip = new EUiViewName("PlayerTitleInfoTip");

	public static readonly EUiViewName BabelTowerBuffView = new EUiViewName("BabelTowerBuffView");

	public static readonly EUiViewName BabelTowerSettlementView = new EUiViewName("BabelTowerSettlementView");

	public static readonly EUiViewName BabelTowerReviveView = new EUiViewName("BabelTowerReviveView");

	public static readonly EUiViewName BabelTowerNewLevelTipsView = new EUiViewName("BabelTowerNewLevelTipsView");

	public static readonly EUiViewName BabelTowerHardLevelInfoView = new EUiViewName("BabelTowerHardLevelInfoView");

	public static readonly EUiViewName BabelTowerHardLevelInfoViewNew = new EUiViewName("BabelTowerHardLevelInfoViewNew");

	public static readonly EUiViewName BabelTowerRankView = new EUiViewName("BabelTowerRankView");

	public static readonly EUiViewName BasicGraphicSettingView = new EUiViewName("BasicGraphicSettingView");

	public static readonly EUiViewName RogueBattleRoleAffixDetailView = new EUiViewName("RogueBattleRoleAffixDetailView");

	public static readonly EUiViewName RogueBattleSummary = new EUiViewName("RogueBattleSummary");

	public static readonly EUiViewName RogueBattleMapSummaryView = new EUiViewName("RogueBattleMapSummaryView");

	public static readonly EUiViewName RogueTokenIllustratedView = new EUiViewName("RogueTokenIllustratedView");

	public static readonly EUiViewName RogueEventIllustratedView = new EUiViewName("RogueEventIllustratedView");

	public static readonly EUiViewName RogueIllustratedView = new EUiViewName("RogueIllustratedView");

	public static readonly EUiViewName RogueTaskView = new EUiViewName("RogueTaskView");

	public static readonly EUiViewName RogueDungeonEntryView = new EUiViewName("RogueDungeonEntryView");

	public static readonly EUiViewName RogueSeasonEntranceView = new EUiViewName("RogueSeasonEntranceView");

	public static readonly EUiViewName RogueResSkillView = new EUiViewName("RogueResSkillView");

	public static readonly EUiViewName RogueResSkillOverView = new EUiViewName("RogueResSkillOverView");

	public static readonly EUiViewName RogueResEndingView = new EUiViewName("RogueResEndingView");

	public static readonly EUiViewName RogueResEndingSubView = new EUiViewName("RogueResEndingSubView");

	public static readonly EUiViewName RogueResTrialView = new EUiViewName("RogueResTrialView");

	public static readonly EUiViewName RogueResOpenTips = new EUiViewName("RogueResOpenTips");

	public static readonly EUiViewName RogueBattleTeamRoleSelectView = new EUiViewName("RogueBattleTeamRoleSelectView");

	public static readonly EUiViewName CiacconaGalView = new EUiViewName("CiacconaGalView");

	public static readonly EUiViewName CiacconaGalChapterView = new EUiViewName("CiacconaGalChapterView");

	public static readonly EUiViewName CiacconaGalEndingView = new EUiViewName("CiacconaGalEndingView");

	public static readonly EUiViewName CiacconaGalChapterEntryView = new EUiViewName("CiacconaGalChapterEntryView");

	public static readonly EUiViewName CiacconaActivityRewardView = new EUiViewName("CiacconaActivityRewardView");

	public static readonly EUiViewName CiacconaGalEndingDetailView = new EUiViewName("CiacconaGalEndingDetailView");

	public static readonly EUiViewName PhantomArenaBattleView = new EUiViewName("PhantomArenaBattleView");

	public static readonly EUiViewName DeckBuilderCardInfoView = new EUiViewName("DeckBuilderCardInfoView");

	public static readonly EUiViewName PhantomArenaChangeCardView = new EUiViewName("PhantomArenaChangeCardView");

	public static readonly EUiViewName PhantomArenaBattleLoading = new EUiViewName("PhantomArenaBattleLoading");

	public static readonly EUiViewName PhantomArenaBattleVsView = new EUiViewName("PhantomArenaBattleVsView");

	public static readonly EUiViewName PhantomArenaBattleDetailsView = new EUiViewName("PhantomArenaBattleDetailsView");

	public static readonly EUiViewName PhantomArenaCoreCardView = new EUiViewName("PhantomArenaCoreCardView");

	public static readonly EUiViewName PhantomArenaStartView = new EUiViewName("PhantomArenaStartView");

	public static readonly EUiViewName PhantomArenaMainView = new EUiViewName("PhantomArenaMainView");

	public static readonly EUiViewName DeckBuilderCardDeleteView = new EUiViewName("DeckBuilderCardDeleteView");

	public static readonly EUiViewName PhantomArenaCardRewardView = new EUiViewName("PhantomArenaCardRewardView");

	public static readonly EUiViewName PhantomArenaCardsRewardView = new EUiViewName("PhantomArenaCardsRewardView");

	public static readonly EUiViewName PhantomArenaCardOutlookRewardView = new EUiViewName("PhantomArenaCardOutlookRewardView");

	public static readonly EUiViewName PhantomArenaEntranceView = new EUiViewName("PhantomArenaEntranceView");

	public static readonly EUiViewName PhantomArenaMatchView = new EUiViewName("PhantomArenaMatchView");

	public static readonly EUiViewName CollectCardDetailView = new EUiViewName("CollectCardDetailView");

	public static readonly EUiViewName PhantomArenaCollectView = new EUiViewName("PhantomArenaCollectView");

	public static readonly EUiViewName PhantomArenaCollectViewNew = new EUiViewName("PhantomArenaCollectViewNew");

	public static readonly EUiViewName PhantomArenaBattleResultView = new EUiViewName("PhantomArenaBattleResultView");

	public static readonly EUiViewName PhantomArenaBattleResultViewNew = new EUiViewName("PhantomArenaBattleResultViewNew");

	public static readonly EUiViewName PhantomArenaMasterInfoView = new EUiViewName("PhantomArenaMasterInfoView");

	public static readonly EUiViewName PhantomArenaRoleCutInView = new EUiViewName("PhantomArenaRoleCutInView");

	public static readonly EUiViewName PhantomArenaEntranceShopMainView = new EUiViewName("PhantomArenaEntranceShopMainView");

	public static readonly EUiViewName DeckRenameInputView = new EUiViewName("DeckRenameInputView");

	public static readonly EUiViewName DeckBuilderQuicklyBuildView = new EUiViewName("DeckBuilderQuicklyBuildView");

	public static readonly EUiViewName PhantomArenaDeckDetailView = new EUiViewName("PhantomArenaDeckDetailView");

	public static readonly EUiViewName PhantomArenaDeckDetailViewNew = new EUiViewName("PhantomArenaDeckDetailViewNew");

	public static readonly EUiViewName PhantomArenaCardBattleLoadingView = new EUiViewName("PhantomArenaCardBattleLoadingView");

	public static readonly EUiViewName PhantomArenaBattleFloatTips = new EUiViewName("PhantomArenaBattleFloatTips");

	public static readonly EUiViewName PhantomArenaBadgeUnlockView = new EUiViewName("PhantomArenaBadgeUnlockView");

	public static readonly EUiViewName PhantomArenaRoleUnlockView = new EUiViewName("PhantomArenaRoleUnlockView");

	public static readonly EUiViewName PhantomArenaBattleDamageView = new EUiViewName("PhantomArenaBattleDamageView");

	public static readonly EUiViewName PhantomArenaActivityOpen = new EUiViewName("PhantomArenaActivityOpen");

	public static readonly EUiViewName PhantomArenaHelpView = new EUiViewName("PhantomArenaHelpView");

	public static readonly EUiViewName PhantomArenaRewardView = new EUiViewName("PhantomArenaRewardView");

	public static readonly EUiViewName DangoMonopolyMainView = new EUiViewName("DangoMonopolyMainView");

	public static readonly EUiViewName DangoMonopolyTaskView = new EUiViewName("DangoMonopolyTaskView");

	public static readonly EUiViewName DangoMonopolyRoundShowView = new EUiViewName("DangoMonopolyRoundShowView");

	public static readonly EUiViewName DangoMonopolyResultView = new EUiViewName("DangoMonopolyResultView");

	public static readonly EUiViewName DangoMonopolyBuffActiveView = new EUiViewName("DangoMonopolyBuffActiveView");

	public static readonly EUiViewName DangoMonopolyRoundBuffShowView = new EUiViewName("DangoMonopolyRoundBuffShowView");

	public static readonly EUiViewName DangoMonopolyTipsView = new EUiViewName("DangoMonopolyTipsView");

	public static readonly EUiViewName DangoMonopolyRollDiceView = new EUiViewName("DangoMonopolyRollDiceView");

	public static readonly EUiViewName DiceGameMainView = new EUiViewName("DiceGameMainView");

	public static readonly EUiViewName DiceGameRankMainView = new EUiViewName("DiceGameRankMainView");

	public static readonly EUiViewName DiceGameBossListView = new EUiViewName("DiceGameBossListView");

	public static readonly EUiViewName DiceGameRewardView = new EUiViewName("DiceGameRewardView");

	public static readonly EUiViewName DiceGameCollectView = new EUiViewName("DiceGameCollectView");

	public static readonly EUiViewName DiceGameAssemblyView = new EUiViewName("DiceGameAssemblyView");

	public static readonly EUiViewName DiceGameBattleMainView = new EUiViewName("DiceGameBattleMainView");

	public static readonly EUiViewName DiceGameSettlementView = new EUiViewName("DiceGameSettlementView");

	public static readonly EUiViewName DiceGameResultView = new EUiViewName("DiceGameResultView");

	public static readonly EUiViewName DiceGamePrepareWarView = new EUiViewName("DiceGamePrepareWarView");

	public static readonly EUiViewName DiceGameNpcSelectView = new EUiViewName("DiceGameNpcSelectView");

	public static readonly EUiViewName DiceGameLoadoutSelectView = new EUiViewName("DiceGameLoadoutSelectView");

	public static readonly EUiViewName DiceGameBadgeSelectView = new EUiViewName("DiceGameBadgeSelectView");

	public static readonly EUiViewName DiceGameBattleLoadingView = new EUiViewName("DiceGameBattleLoadingView");

	public static readonly EUiViewName DiceGameRewardSettlementView = new EUiViewName("DiceGameRewardSettlementView");

	public static readonly EUiViewName DiceGameBetSettlementView = new EUiViewName("DiceGameBetSettlementView");

	public static readonly EUiViewName DiceGameRankPromotionView = new EUiViewName("DiceGameRankPromotionView");

	public static readonly EUiViewName DiceGameTipsView = new EUiViewName("DiceGameTipsView");

	public static readonly EUiViewName DiceGameBattleTipsView = new EUiViewName("DiceGameBattleTipsView");

	public static readonly EUiViewName DiceGameConfirmView = new EUiViewName("DiceGameConfirmView");

	public static readonly EUiViewName DiceGameWeatherView = new EUiViewName("DiceGameWeatherView");

	public static readonly EUiViewName DiceGameRoundView = new EUiViewName("DiceGameRoundView");

	public static readonly EUiViewName DiceGameRollResultView = new EUiViewName("DiceGameRollResultView");

	public static readonly EUiViewName DiceGameRulesView = new EUiViewName("DiceGameRulesView");

	public static readonly EUiViewName DiceGameEmoteView = new EUiViewName("DiceGameEmoteView");

	public static readonly EUiViewName DiceGameUnlockTipView = new EUiViewName("DiceGameUnlockTipView");

	public static readonly EUiViewName DiceGameLevelUpView = new EUiViewName("DiceGameLevelUpView");

	public static readonly EUiViewName DangoMonopolyTransitionView = new EUiViewName("DangoMonopolyTransitionView");

	public static readonly EUiViewName MoraleBuffView = new EUiViewName("MoraleBuffView");

	public static readonly EUiViewName MoraleRewardView = new EUiViewName("MoraleRewardView");

	public static readonly EUiViewName MoraleAreaInfoView = new EUiViewName("MoraleAreaInfoView");

	public static readonly EUiViewName MoraleAreaSumView = new EUiViewName("MoraleAreaSumView");

	public static readonly EUiViewName MoraleBuffAddTips = new EUiViewName("MoraleBuffAddTips");

	public static readonly EUiViewName MoraleBuffActiveTips = new EUiViewName("MoraleBuffActiveTips");

	public static readonly EUiViewName MoraleAreaProgressTips = new EUiViewName("MoraleAreaProgressTips");

	public static readonly EUiViewName MoralePrompt = new EUiViewName("MoralePrompt");

	public static readonly EUiViewName MoraleAreaBuffActiveTips = new EUiViewName("MoraleAreaBuffActiveTips");

	public static readonly EUiViewName TrapDefenseMainView = new EUiViewName("TrapDefenseMainView");

	public static readonly EUiViewName TrapDefenseBdSumView = new EUiViewName("TrapDefenseBdSumView");

	public static readonly EUiViewName TrapDefenseBdQualityView = new EUiViewName("TrapDefenseBdQualityView");

	public static readonly EUiViewName TrapDefenseBdBuffSelectView = new EUiViewName("TrapDefenseBdBuffSelectView");

	public static readonly EUiViewName TrapDefenseBdBuffGetView = new EUiViewName("TrapDefenseBdBuffGetView");

	public static readonly EUiViewName TrapDefenseBdBuffStrengthenView = new EUiViewName("TrapDefenseBdBuffStrengthenView");

	public static readonly EUiViewName TrapDefenseRoundTips = new EUiViewName("TrapDefenseRoundTips");

	public static readonly EUiViewName TrapDefenseEventTerrainChangeTips = new EUiViewName("TrapDefenseEventTerrainChangeTips");

	public static readonly EUiViewName TrapDefenseEventShopOpenTips = new EUiViewName("TrapDefenseEventShopOpenTips");

	public static readonly EUiViewName TrapDefenseEventBossComingTips = new EUiViewName("TrapDefenseEventBossComingTips");

	public static readonly EUiViewName TrapDefenseRewardView = new EUiViewName("TrapDefenseRewardView");

	public static readonly EUiViewName TrapDefenseBuildingDevelopMainView = new EUiViewName("TrapDefenseBuildingDevelopMainView");

	public static readonly EUiViewName TrapDefenseBuildingDevelopPreviewView = new EUiViewName("TrapDefenseBuildingDevelopPreviewView");

	public static readonly EUiViewName TrapDefenseBuildingDevelopBranchSelectView = new EUiViewName("TrapDefenseBuildingDevelopBranchSelectView");

	public static readonly EUiViewName TrapDefensePauseView = new EUiViewName("TrapDefensePauseView");

	public static readonly EUiViewName TrapDefenseCountDownTips = new EUiViewName("TrapDefenseCountDownTips");

	public static readonly EUiViewName TrapDefenseResultView = new EUiViewName("TrapDefenseResultView");

	public static readonly EUiViewName TrapDefenseBuildingMachineInfoView = new EUiViewName("TrapDefenseBuildingMachineInfoView");

	public static readonly EUiViewName TrapDefenseBuildingGangsInfoView = new EUiViewName("TrapDefenseBuildingGangsInfoView");

	public static readonly EUiViewName TrapDefenseMonsterView = new EUiViewName("TrapDefenseMonsterView");

	public static readonly EUiViewName TrapDefenseTalentTreeView = new EUiViewName("TrapDefenseTalentTreeView");

	public static readonly EUiViewName TrapDefenseFixedRewardView = new EUiViewName("TrapDefenseFixedRewardView");

	public static readonly EUiViewName TrapDefenseMainLevelView = new EUiViewName("TrapDefenseMainLevelView");

	public static readonly EUiViewName TrapDefenseRougeLevelView = new EUiViewName("TrapDefenseRougeLevelView");

	public static readonly EUiViewName TrapDefenseMapView = new EUiViewName("TrapDefenseMapView");

	public static readonly EUiViewName TrapDefenseShopView = new EUiViewName("TrapDefenseShopView");

	public static readonly EUiViewName TrapDefenseTransitionView = new EUiViewName("TrapDefenseTransitionView");

	public static readonly EUiViewName TrapDefenseActivityUnlockView = new EUiViewName("TrapDefenseActivityUnlockView");

	public static readonly EUiViewName TermExplanationCenterView = new EUiViewName("TermExplanationCenterView");

	public static readonly EUiViewName TermExplanationSideView = new EUiViewName("TermExplanationSideView");

	public static readonly EUiViewName FloroRanchTermExplanationCenterView = new EUiViewName("FloroRanchTermExplanationCenterView");

	public static readonly EUiViewName FloroRanchTermExplanationSideView = new EUiViewName("FloroRanchTermExplanationSideView");

	public static readonly EUiViewName BirthdayRoleSelectView = new EUiViewName("BirthdayRoleSelectView");

	public static readonly EUiViewName BirthdaySelectConfirmView = new EUiViewName("BirthdaySelectConfirmView");

	public static readonly EUiViewName BirthdayLetterView = new EUiViewName("BirthdayLetterView");

	public static readonly EUiViewName CumulativeShopTaskView = new EUiViewName("CumulativeShopTaskView");

	public static readonly EUiViewName RogueBattleFallbackView = new EUiViewName("RogueBattleFallbackView");

	public static readonly EUiViewName RailSlideView = new EUiViewName("RailSlideView");

	public static readonly EUiViewName MotorcycleRailMoveView = new EUiViewName("MotorcycleRailMoveView");

	public static readonly EUiViewName ResDownLoadView = new EUiViewName("ResDownLoadView");

	public static readonly EUiViewName ResDownLoadMeOutOfMemoryView = new EUiViewName("ResDownLoadMeOutOfMemoryView");

	public static readonly EUiViewName ResDownLoadLoadingView = new EUiViewName("ResDownLoadLoadingView");

	public static readonly EUiViewName MoraleIndomitableLevelView = new EUiViewName("MoraleIndomitableLevelView");

	public static readonly EUiViewName MoraleOccupiedSuccessView = new EUiViewName("MoraleOccupiedSuccessView");

	public static readonly EUiViewName MoraleLevelDecreaseView = new EUiViewName("MoraleLevelDecreaseView");

	public static readonly EUiViewName PlotArtWord2dView = new EUiViewName("PlotArtWord2dView");

	public static readonly EUiViewName ShowerInviteView = new EUiViewName("ShowerInviteView");

	public static readonly EUiViewName ShowerMainView = new EUiViewName("ShowerMainView");

	public static readonly EUiViewName QuestReviewMainView = new EUiViewName("QuestReviewMainView");

	public static readonly EUiViewName QuestReviewDetailView = new EUiViewName("QuestReviewDetailView");

	public static readonly EUiViewName QuestReviewTipsView = new EUiViewName("QuestReviewTipsView");

	public static readonly EUiViewName FilterSettingView = new EUiViewName("FilterSettingView");

	public static readonly EUiViewName BeginnerCarnivalMainView = new EUiViewName("BeginnerCarnivalMainView");

	public static readonly EUiViewName BeginnerCarnivalRoleTaskView = new EUiViewName("BeginnerCarnivalRoleTaskView");

	public static readonly EUiViewName BeginnerCarnivalChoseRoleView = new EUiViewName("BeginnerCarnivalChoseRoleView");

	public static readonly EUiViewName BeginnerCarnivalTaskView = new EUiViewName("BeginnerCarnivalTaskView");

	public static readonly EUiViewName BeginnerCarnivalUnlockTipView = new EUiViewName("BeginnerCarnivalUnlockTipView");

	public static readonly EUiViewName ActivityUnlockTipSevenHillsView = new EUiViewName("ActivityUnlockTipSevenHillsView");

	public static readonly EUiViewName SevenHillsMainView = new EUiViewName("SevenHillsMainView");

	public static readonly EUiViewName SevenHillsStageTaskView = new EUiViewName("SevenHillsStageTaskView");

	public static readonly EUiViewName FloroRanchActivityView = new EUiViewName("FloroRanchActivityView");

	public static readonly EUiViewName FloroRanchMainView = new EUiViewName("FloroRanchMainView");

	public static readonly EUiViewName FloroRanchCardSelectView = new EUiViewName("FloroRanchCardSelectView");

	public static readonly EUiViewName FloroRanchCardGroupSelectView = new EUiViewName("FloroRanchCardGroupSelectView");

	public static readonly EUiViewName FloroRanchPhaseTargetView = new EUiViewName("FloroRanchPhaseTargetView");

	public static readonly EUiViewName FloroRanchPhaseSettleView = new EUiViewName("FloroRanchPhaseSettleView");

	public static readonly EUiViewName FloroRanchCommonTipsView = new EUiViewName("FloroRanchCommonTipsView");

	public static readonly EUiViewName FloroRanchDailySettleView = new EUiViewName("FloroRanchDailySettleView");

	public static readonly EUiViewName FloroRanchDungeonSelectView = new EUiViewName("FloroRanchDungeonSelectView");

	public static readonly EUiViewName FloroRanchGamePlayExplainView = new EUiViewName("FloroRanchGamePlayExplainView");

	public static readonly EUiViewName FloroRanchGamePlayView = new EUiViewName("FloroRanchGamePlayView");

	public static readonly EUiViewName FloroRanchHandBookView = new EUiViewName("FloroRanchHandBookView");

	public static readonly EUiViewName FloroRanchLimitRewardView = new EUiViewName("FloroRanchLimitRewardView");

	public static readonly EUiViewName FloroRanchPermanentRewardView = new EUiViewName("FloroRanchPermanentRewardView");

	public static readonly EUiViewName FloroRanchRaceSelectView = new EUiViewName("FloroRanchRaceSelectView");

	public static readonly EUiViewName FloroRanchRandomEventView = new EUiViewName("FloroRanchRandomEventView");

	public static readonly EUiViewName FloroRanchShopView = new EUiViewName("FloroRanchShopView");

	public static readonly EUiViewName FloroRanchShopTipView = new EUiViewName("FloroRanchShopTipView");

	public static readonly EUiViewName FloroRanchSkillView = new EUiViewName("FloroRanchSkillView");

	public static readonly EUiViewName FloroRanchTechnologyView = new EUiViewName("FloroRanchTechnologyView");

	public static readonly EUiViewName FloroRanchIncomeDetailView = new EUiViewName("FloroRanchIncomeDetailView");

	public static readonly EUiViewName FloroRanchDungeonFailSettleView = new EUiViewName("FloroRanchDungeonFailSettleView");

	public static readonly EUiViewName FloroRanchDungeonEndlessSettleView = new EUiViewName("FloroRanchDungeonEndlessSettleView");

	public static readonly EUiViewName FloroRanchDungeonSuccessSettleView = new EUiViewName("FloroRanchDungeonSuccessSettleView");

	public static readonly EUiViewName FloroRanchConfirmBoxView = new EUiViewName("FloroRanchConfirmBoxView");

	public static readonly EUiViewName FloroRanchPauseView = new EUiViewName("FloroRanchPauseView");

	public static readonly EUiViewName FloroRanchSkillTipView = new EUiViewName("FloroRanchSkillTipView");

	public static readonly EUiViewName FloroRanchHelpView = new EUiViewName("FloroRanchHelpView");

	public static readonly EUiViewName FloroRanchComicView = new EUiViewName("FloroRanchComicView");

	public static readonly EUiViewName FloroRanchComicView2 = new EUiViewName("FloroRanchComicView2");

	public static readonly EUiViewName FloroRanchComicView3 = new EUiViewName("FloroRanchComicView3");

	public static readonly EUiViewName FloroRanchComicView4 = new EUiViewName("FloroRanchComicView4");

	public static readonly EUiViewName FloroRanchUnlockTipView = new EUiViewName("FloroRanchUnlockTipView");

	public static readonly EUiViewName FloroRanchWeeklyMainView = new EUiViewName("FloroRanchWeeklyMainView");

	public static readonly EUiViewName FloroRanchRecommendTipView = new EUiViewName("FloroRanchRecommendTipView");

	public static readonly EUiViewName KingShipMainView = new EUiViewName("KingShipMainView");

	public static readonly EUiViewName KingShipLoadingView = new EUiViewName("KingShipLoadingView");

	public static readonly EUiViewName KingShipResultView = new EUiViewName("KingShipResultView");

	public static readonly EUiViewName KingShipPlotView = new EUiViewName("KingShipPlotView");

	public static readonly EUiViewName KingShipFailView = new EUiViewName("KingShipFailView");

	public static readonly EUiViewName LifePointDrawDetailView = new EUiViewName("LifePointDrawDetailView");

	public static readonly EUiViewName LifePointDrawEntranceView = new EUiViewName("LifePointDrawEntranceView");

	public static readonly EUiViewName NightmareLordFloatTips = new EUiViewName("NightmareLordFloatTips");

	public static readonly EUiViewName NightmareSpawnPointFloatTips = new EUiViewName("NightmareSpawnPointFloatTips");

	public static readonly EUiViewName HonamiStoryMainLoadingView = new EUiViewName("HonamiStoryMainLoadingView");

	public static readonly EUiViewName HonamiStorySmallLoadingView = new EUiViewName("HonamiStorySmallLoadingView");

	public static readonly EUiViewName HonamiStoryInventoryView = new EUiViewName("HonamiStoryInventoryView");

	public static readonly EUiViewName HonamiStoryBackpackView = new EUiViewName("HonamiStoryBackpackView");

	public static readonly EUiViewName HonamiStoryPickUpBackpackView = new EUiViewName("HonamiStoryPickUpBackpackView");

	public static readonly EUiViewName HonamiStoryPickUpMobileView = new EUiViewName("HonamiStoryPickUpMobileView");

	public static readonly EUiViewName HonamiStorySettleSuccessView = new EUiViewName("HonamiStorySettleSuccessView");

	public static readonly EUiViewName HonamiStorySettleFailView = new EUiViewName("HonamiStorySettleFailView");

	public static readonly EUiViewName HonamiStorySellConfirmBoxView = new EUiViewName("HonamiStorySellConfirmBoxView");

	public static readonly EUiViewName HonamiStoryMascotCollectBookView = new EUiViewName("HonamiStoryMascotCollectBookView");

	public static readonly EUiViewName HonamiStoryQuestView = new EUiViewName("HonamiStoryQuestView");

	public static readonly EUiViewName HonamiStoryQuestFinishView = new EUiViewName("HonamiStoryQuestFinishView");

	public static readonly EUiViewName HonamiStoryShopView = new EUiViewName("HonamiStoryShopView");

	public static readonly EUiViewName HonamiStoryPermanentTaskView = new EUiViewName("HonamiStoryPermanentTaskView");

	public static readonly EUiViewName HonamiStoryLimitTaskView = new EUiViewName("HonamiStoryLimitTaskView");

	public static readonly EUiViewName HonamiStoryScoreRewardView = new EUiViewName("HonamiStoryScoreRewardView");

	public static readonly EUiViewName HonamiStoryTechnologyView = new EUiViewName("HonamiStoryTechnologyView");

	public static readonly EUiViewName HonamiStoryLevelInfoView = new EUiViewName("HonamiStoryLevelInfoView");

	public static readonly EUiViewName HonamiStoryItemCollectView = new EUiViewName("HonamiStoryItemCollectView");

	public static readonly EUiViewName HonamiStoryMainView = new EUiViewName("HonamiStoryMainView");

	public static readonly EUiViewName HonamiStoryWeaponSelectView = new EUiViewName("HonamiStoryWeaponSelectView");

	public static readonly EUiViewName HonamiStoryTechSuccessEffectView = new EUiViewName("HonamiStoryTechSuccessEffectView");

	public static readonly EUiViewName HonamiStoryLeaveTip = new EUiViewName("HonamiStoryLeaveTip");

	public static readonly EUiViewName HonamiStoryPollutionLevelUpdateView = new EUiViewName("HonamiStoryPollutionLevelUpdateView");

	public static readonly EUiViewName HonamiStorySafeLeaveUpdateView = new EUiViewName("HonamiStorySafeLeaveUpdateView");

	public static readonly EUiViewName HonamiStoryUnlockTipView = new EUiViewName("HonamiStoryUnlockTipView");

	public static readonly EUiViewName HonamiStoryNewTipsView = new EUiViewName("HonamiStoryNewTipsView");

	public static readonly EUiViewName HonamiWeaponRewardView = new EUiViewName("HonamiWeaponRewardView");

	public static readonly EUiViewName HonamiStoryLoadingView = new EUiViewName("HonamiStoryLoadingView");

	public static readonly EUiViewName CommonGameMainView = new EUiViewName("CommonGameMainView");

	public static readonly EUiViewName CommonTouchUiEditView = new EUiViewName("CommonTouchUiEditView");

	public static readonly EUiViewName AstrologyItemInspectView = new EUiViewName("AstrologyItemInspectView");

	public static readonly EUiViewName SeekTraceView = new EUiViewName("SeekTraceView");

	public static readonly EUiViewName SeekTraceStartView = new EUiViewName("SeekTraceStartView");

	public static readonly EUiViewName GreatSwordLevelSelectView = new EUiViewName("GreatSwordLevelSelectView");

	public static readonly EUiViewName GreatSwordCountDownView = new EUiViewName("GreatSwordCountDownView");

	public static readonly EUiViewName GreatSwordOpenTipsView = new EUiViewName("GreatSwordOpenTipsView");

	public static readonly EUiViewName AnchorGameplayView = new EUiViewName("AnchorGameplayView");

	public static readonly EUiViewName Theme26UnlockTipView = new EUiViewName("Theme26UnlockTipView");

	public static readonly EUiViewName Theme26MainView = new EUiViewName("Theme26MainView");

	public static readonly EUiViewName Theme26StageTaskView = new EUiViewName("Theme26StageTaskView");

	public static readonly EUiViewName ActivityFunPlayView = new EUiViewName("ActivityFunPlayView");

	public static readonly EUiViewName LineCrossEntranceView = new EUiViewName("LineCrossEntranceView");

	public static readonly EUiViewName LineCrossDetailView = new EUiViewName("LineCrossDetailView");

	public static readonly EUiViewName MoonSignInMainView = new EUiViewName("MoonSignInMainView");

	public static readonly EUiViewName MoonSignInDetailView = new EUiViewName("MoonSignInDetailView");

	public static readonly EUiViewName MoonSignInRewardView = new EUiViewName("MoonSignInRewardView");

	public static readonly EUiViewName SurvivorsTalentTreeView = new EUiViewName("SurvivorsTalentTreeView");

	public static readonly EUiViewName SurvivorsTalentUnlockView = new EUiViewName("SurvivorsTalentUnlockView");

	public static readonly EUiViewName SurvivorsTeamEditView = new EUiViewName("SurvivorsTeamEditView");

	public static readonly EUiViewName SurvivorsHandbookView = new EUiViewName("SurvivorsHandbookView");

	public static readonly EUiViewName SurvivorsRogueEvolveView = new EUiViewName("SurvivorsRogueEvolveView");

	public static readonly EUiViewName SurvivorsRogueGeneralObtainView = new EUiViewName("SurvivorsRogueGeneralObtainView");

	public static readonly EUiViewName SurvivorsRogueShopView = new EUiViewName("SurvivorsRogueShopView");

	public static readonly EUiViewName SurvivorsRogueSettleView = new EUiViewName("SurvivorsRogueSettleView");

	public static readonly EUiViewName SurvivorsRogueSettleExternalView = new EUiViewName("SurvivorsRogueSettleExternalView");

	public static readonly EUiViewName SurvivorsRogueExitView = new EUiViewName("SurvivorsRogueExitView");

	public static readonly EUiViewName SurvivorsRogueRewardView = new EUiViewName("SurvivorsRogueRewardView");

	public static readonly EUiViewName SurvivorsRogueMainView = new EUiViewName("SurvivorsRogueMainView");

	public static readonly EUiViewName SurvivorsRogueActivityUnlockView = new EUiViewName("SurvivorsRogueActivityUnlockView");

	public static readonly EUiViewName SurvivorsLevelDetailView = new EUiViewName("SurvivorsLevelDetailView");

	public static readonly EUiViewName SurvivorsTabMainView = new EUiViewName("SurvivorsTabMainView");

	public static readonly EUiViewName SurvivorsCardTips = new EUiViewName("SurvivorsCardTips");

	public static readonly EUiViewName SurvivorsWeaponUnlockView = new EUiViewName("SurvivorsWeaponUnlockView");

	public static readonly EUiViewName SurvivorsAttributeDetailView = new EUiViewName("SurvivorsAttributeDetailView");

	public static readonly EUiViewName SurvivorsWeaponAttributeView = new EUiViewName("SurvivorsWeaponAttributeView");

	public static readonly EUiViewName RoleDevRootView = new EUiViewName("RoleDevRootView");

	public static readonly EUiViewName RoleSkillMergeView = new EUiViewName("RoleSkillMergeView");

	public static readonly EUiViewName RoleDevelopRootView = new EUiViewName("RoleDevelopRootView");

	public static readonly EUiViewName RoleDevelopSelectTargetView = new EUiViewName("RoleDevelopSelectTargetView");

	public static readonly EUiViewName ItemHintViewNew = new EUiViewName("ItemHintViewNew");

	public static readonly EUiViewName QuestTreeMainView = new EUiViewName("QuestTreeMainView");

	public static readonly EUiViewName QuestTreeChapterView = new EUiViewName("QuestTreeChapterView");

	public static readonly EUiViewName QuestTreeNodeDetailView = new EUiViewName("QuestTreeNodeDetailView");

	public static readonly EUiViewName QuestTreeNodeImageView = new EUiViewName("QuestTreeNodeImageView");

	public static readonly EUiViewName QuestTreeAvailableListView = new EUiViewName("QuestTreeAvailableListView");

	public static readonly EUiViewName PersonalPlayerTitleUnLockTipsView = new EUiViewName("PersonalPlayerTitleUnLockTipsView");

	public static readonly EUiViewName VisionSettlementFloatTips = new EUiViewName("VisionSettlementFloatTips");

	public static readonly EUiViewName EyeProtectView = new EUiViewName("EyeProtectView");

	public static readonly EUiViewName CsViewProxy = new EUiViewName("CsViewProxy");

	public static readonly EUiViewName InfrastructureMainView = new EUiViewName("InfrastructureMainView");

	public static readonly EUiViewName InfrArchiveMainView = new EUiViewName("InfrArchiveMainView");

	public static readonly EUiViewName InfrastructureSettleView = new EUiViewName("InfrastructureSettleView");

	public static readonly EUiViewName InfrLimitTaskMainView = new EUiViewName("InfrLimitTaskMainView");

	public static readonly EUiViewName InfrastructureShopMainView = new EUiViewName("InfrastructureShopMainView");

	public static readonly EUiViewName InfrRoadNetworkMainView = new EUiViewName("InfrRoadNetworkMainView");

	public static readonly EUiViewName InfrMaterialsDeliveryView = new EUiViewName("InfrMaterialsDeliveryView");

	public static readonly EUiViewName InfrRoadNetworkInfoView = new EUiViewName("InfrRoadNetworkInfoView");

	public static readonly EUiViewName InfrOpeningTipsView = new EUiViewName("InfrOpeningTipsView");

	public static readonly EUiViewName RegionalTerminalOverviewView = new EUiViewName("RegionalTerminalOverviewView");

	public static readonly EUiViewName VillageInfrMainView = new EUiViewName("VillageInfrMainView");

	public static readonly EUiViewName VillageInfrTaskMainView = new EUiViewName("VillageInfrTaskMainView");

	public static readonly EUiViewName VillageInfrBuildFinishTipView = new EUiViewName("VillageInfrBuildFinishTipView");

	public static readonly EUiViewName VillageInfrWorldBuildView = new EUiViewName("VillageInfrWorldBuildView");

	public static readonly EUiViewName VillageInfrBuildInfoView = new EUiViewName("VillageInfrBuildInfoView");

	public static readonly EUiViewName VillageInfrNewTipsView = new EUiViewName("VillageInfrNewTipsView");

	public static readonly EUiViewName PrizeDrawingMainView = new EUiViewName("PrizeDrawingMainView");

	public static readonly EUiViewName PrizeDrawingTearView = new EUiViewName("PrizeDrawingTearView");

	public static readonly EUiViewName PilotThrowView = new EUiViewName("PilotThrowView");

	public static readonly EUiViewName DeadEyeModeView = new EUiViewName("DeadEyeJumpRampView");

	public static readonly EUiViewName DeadEyeFloaterShooterView = new EUiViewName("DeadEyeFloaterShooterView");

	public static readonly EUiViewName SynthesisTipsInfoView = new EUiViewName("SynthesisTipsInfoView");

	public static readonly EUiViewName ActivityPreWarmMainView = new EUiViewName("ActivityPreWarmMainView");

	public static readonly EUiViewName AdvanceNoticeRootView = new EUiViewName("AdvanceNoticeRootView");

	public static readonly EUiViewName SubPackageDownLoadView = new EUiViewName("SubPackageDownLoadView");

	public static readonly EUiViewName SubPackageDownLoadFreeSpaceTipsView = new EUiViewName("SubPackageDownLoadFreeSpaceTipsView");

	public static readonly EUiViewName SubPackageDownLoadClearTipsView = new EUiViewName("SubPackageDownLoadClearTipsView");

	public static readonly EUiViewName SubPackageDownLoadMobileClearPopView = new EUiViewName("SubPackageDownLoadMobileClearPopView");

	public static readonly EUiViewName ArtemisActivityRoleChatView = new EUiViewName("ArtemisActivityRoleChatView");

	public static readonly EUiViewName ArtemisActivityCertificationView = new EUiViewName("ArtemisActivityCertificationView");

	public static readonly EUiViewName ArtemisQteView = new EUiViewName("ArtemisQteView");

	public static readonly EUiViewName WeatherCentralMainView = new EUiViewName("WeatherCentralMainView");

	public static readonly EUiViewName WeatherUnlockTips = new EUiViewName("WeatherUnlockTips");

	public static readonly EUiViewName MotorcycleRootView = new EUiViewName("MotorcycleRootView");

	public static readonly EUiViewName MotorcycleRewardPreviewView = new EUiViewName("MotorcycleRewardPreviewView");

	public static readonly EUiViewName MotorcycleTechTreeDetailView = new EUiViewName("MotorcycleTechTreeDetailView");

	public static readonly EUiViewName MotorcycleTechTreeLevelDetailView = new EUiViewName("MotorcycleTechTreeLevelDetailView");

	public static readonly EUiViewName MotorcycleTechTreeLevelUpEffectView = new EUiViewName("MotorcycleTechTreeLevelUpEffectView");

	public static readonly EUiViewName MotorcycleLevelAttrDetailView = new EUiViewName("MotorcycleLevelAttrDetailView");

	public static readonly EUiViewName MotorcycleConditionView = new EUiViewName("MotorcycleConditionView");

	public static readonly EUiViewName MotorcycleLevelUpView = new EUiViewName("MotorcycleLevelUpView");

	public static readonly EUiViewName MotorcycleTechTreeSwitchView = new EUiViewName("MotorcycleTechTreeSwitchView");

	public static readonly EUiViewName MotorcycleDiyRootView = new EUiViewName("MotorcycleDiyRootView");

	public static readonly EUiViewName MotorcycleDiyEditRootView = new EUiViewName("MotorcycleDiyEditRootView");

	public static readonly EUiViewName MotorcycleDiyImportPresetView = new EUiViewName("MotorcycleDiyImportPresetView");

	public static readonly EUiViewName MotorcycleDiyOverviewView = new EUiViewName("MotorcycleDiyOverviewView");

	public static readonly EUiViewName MotorcycleDiyEditOverviewView = new EUiViewName("MotorcycleDiyEditOverviewView");

	public static readonly EUiViewName MotorcycleDiyStickerPreviewView = new EUiViewName("MotorcycleDiyStickerPreviewView");

	public static readonly EUiViewName MotorcycleDiyDecorationPreviewView = new EUiViewName("MotorcycleDiyDecorationPreviewView");

	public static readonly EUiViewName MotorcycleDiyNameInputView = new EUiViewName("MotorcycleDiyNameInputView");

	public static readonly EUiViewName MotorcycleDiySkinView = new EUiViewName("MotorcycleDiySkinView");

	public static readonly EUiViewName MotorcycleScenePopupView = new EUiViewName("MotorcycleScenePopupView");

	public static readonly EUiViewName MotorLinkageRewardView = new EUiViewName("MotoLinkageRewardView");

	public static readonly EUiViewName MotorcycleTogetherView = new EUiViewName("MotorcycleTogetherView");

	public static readonly EUiViewName MotorcycleCountDownView = new EUiViewName("MotorcycleCountDownView");

	public static readonly EUiViewName MotorcycleMusicPlayerView = new EUiViewName("MotorcycleMusicPlayerView");

	public static readonly EUiViewName MotorcycleMusicDetailView = new EUiViewName("MotorcycleMusicDetailView");

	public static readonly EUiViewName MotorcycleMusicSortView = new EUiViewName("MotorcycleMusicSortView");

	public static readonly EUiViewName MotorMusicNewMusicTips = new EUiViewName("MotorMusicNewMusicTips");

	public static readonly EUiViewName PhoneMsgTipViewA = new EUiViewName("PhoneMsgTipViewA");

	public static readonly EUiViewName PhoneMsgTipViewB = new EUiViewName("PhoneMsgTipViewB");

	public static readonly EUiViewName PhoneMsgTipViewC = new EUiViewName("PhoneMsgTipViewC");

	public static readonly EUiViewName PhoneMsgPanelViewBig = new EUiViewName("PhoneMsgPanelViewBig");

	public static readonly EUiViewName PhoneMsgPanelViewSmall = new EUiViewName("PhoneMsgPanelViewSmall");

	public static readonly EUiViewName PhoneMsgSettingView = new EUiViewName("PhoneMsgSettingView");

	public static readonly EUiViewName PhoneMsgLoadingView = new EUiViewName("PhoneMsgLoadingView");

	public static readonly EUiViewName PhoneViewFilterPanel = new EUiViewName("PhoneViewFilterPanel");

	public static readonly EUiViewName ActivityTagInfoHelpView = new EUiViewName("ActivityTagInfoHelpView");

	public static readonly EUiViewName PanoramicPointUnlockTipsView = new EUiViewName("PanoramicPointUnlockTipsView");

	public static readonly EUiViewName LaHaiLuoCollectView = new EUiViewName("LaHaiLuoCollectView");

	public static readonly EUiViewName RiLingCollectView = new EUiViewName("LaHaiLuoCollectView");

	public static readonly EUiViewName CookSchoolMechanismRootView = new EUiViewName("CookSchoolMechanismRootView");

	public static readonly EUiViewName RoadBookMainView = new EUiViewName("RoadBookMainView");

	public static readonly EUiViewName RoadBookTravelTaskView = new EUiViewName("RoadBookTravelTaskView");

	public static readonly EUiViewName RoadBookVehicleTaskView = new EUiViewName("RoadBookVehicleTaskView");

	public static readonly EUiViewName RoadBookPhantomTaskView = new EUiViewName("RoadBookPhantomTaskView");

	public static readonly EUiViewName RoadBookLevelTipsView = new EUiViewName("RoadBookLevelTipsView");

	public static readonly EUiViewName ActivityUnlockTipRoadBookView = new EUiViewName("ActivityUnlockTipRoadBookView");

	public static readonly EUiViewName DeviceInfoView = new EUiViewName("DeviceInfoView");

	public static readonly EUiViewName FeedbackRewardMainView = new EUiViewName("FeedbackRewardMainView");

	public static readonly EUiViewName FeedbackRewardStartView = new EUiViewName("FeedbackRewardStartView");

	public static readonly EUiViewName TotalTopUpPreviewView = new EUiViewName("TotalTopUpPreviewView");

	public static readonly EUiViewName TotalTopUpPickRoleRewardView = new EUiViewName("TotalTopUpPickRoleRewardView");

	public static readonly EUiViewName TotalTopUp37VideoFullScreenView = new EUiViewName("TotalTopUp37VideoFullScreenView");

	public static readonly EUiViewName KurotatoTabMainView = new EUiViewName("KurotatoTabMainView");

	public static readonly EUiViewName KurotatoAttrSelectMainView = new EUiViewName("KurotatoAttrSelectMainView");

	public static readonly EUiViewName KurotatoBoxDropMainView = new EUiViewName("KurotatoBoxDropMainView");

	public static readonly EUiViewName KurotatoContentView = new EUiViewName("KurotatoContentView");

	public static readonly EUiViewName KurotatoShopMainView = new EUiViewName("KurotatoShopMainView");

	public static readonly EUiViewName KurotatoAttributeDetailView = new EUiViewName("KurotatoAttributeDetailView");

	public static readonly EUiViewName KurotatoPopupDetailView = new EUiViewName("KurotatoPopupDetailView");

	public static readonly EUiViewName KurotatoPopupItemDetailView = new EUiViewName("KurotatoPopupItemDetailView");

	public static readonly EUiViewName KurotatoSettleView = new EUiViewName("KurotatoSettleView");

	public static readonly EUiViewName KurotatoPauseView = new EUiViewName("KurotatoPauseView");

	public static readonly EUiViewName KurotatoPopupWeaponDetailView = new EUiViewName("KurotatoPopupWeaponDetailView");

	public static readonly EUiViewName KurotatoPopupUnlockRoleView = new EUiViewName("KurotatoPopupUnlockRoleView");

	public static readonly EUiViewName KurotatoMainView = new EUiViewName("KurotatoMainView");

	public static readonly EUiViewName KurotatoEnemyDetailBookMainView = new EUiViewName("KurotatoEnemyDetailBookMainView");

	public static readonly EUiViewName KurotatoLimitedTimeRewardView = new EUiViewName("KurotatoLimitedTimeRewardView");

	public static readonly EUiViewName KurotatoNormalRewardView = new EUiViewName("KurotatoNormalRewardView");

	public static readonly EUiViewName KurotatoHandBookView = new EUiViewName("KurotatoHandBookView");

	public static readonly EUiViewName KurotatoRoleSelectView = new EUiViewName("KurotatoRoleSelectView");

	public static readonly EUiViewName KurotatoLevelSelectView = new EUiViewName("KurotatoLevelSelectView");

	public static readonly EUiViewName KurotatoActivityOpenView = new EUiViewName("KurotatoActivityOpenView");

	public static readonly EUiViewName KurotatoPopupSaveView = new EUiViewName("KurotatoPopupSaveView");

	public static readonly EUiViewName KurotatoShopOpenTipView = new EUiViewName("KurotatoShopOpenTipView");

	public static readonly EUiViewName ActivityFeiXuePreheatMainView = new EUiViewName("ActivityFeiXuePreheatConfirmView");

	public static readonly EUiViewName FeiXuePreheatMainView = new EUiViewName("FeiXuePreheatMainView");

	public static readonly EUiViewName FeiXuePreheatRewardView = new EUiViewName("FeiXuePreheatRewardView");

	public static readonly EUiViewName DropCatchLevelSelectView = new EUiViewName("DropCatchLevelSelectView");

	public static readonly EUiViewName DropCatchRoleDetailView = new EUiViewName("DropCatchRoleDetailView");

	public static readonly EUiViewName DropCatchDropItemDetailView = new EUiViewName("DropCatchDropItemDetailView");

	public static readonly EUiViewName DropCatchGameplayView = new EUiViewName("DropCatchGameplayView");

	public static readonly EUiViewName DropCatchGameplayPauseView = new EUiViewName("DropCatchGameplayPauseView");

	public static readonly EUiViewName DropCatchGameplayResultView = new EUiViewName("DropCatchGameplayResultView");

	public static readonly EUiViewName DropCatchStartGameView = new EUiViewName("DropCatchStartGameView");

	public static readonly EUiViewName DropCatchChatPopView = new EUiViewName("DropCatchChatPopView");

	public static readonly EUiViewName SpringManorAlbumPropView = new EUiViewName("Spring26AlbumPropView");

	public static readonly EUiViewName SpringManorBrochureView = new EUiViewName("Spring26BrochureView");

	public static readonly EUiViewName SpringManorAlbumView = new EUiViewName("Spring26AlbumView");

	public static readonly EUiViewName SpringManorBrochureDetailView = new EUiViewName("Spring26BrochureDetailView");

	public static readonly EUiViewName SpringManorBrochureCompletedView = new EUiViewName("Spring26BrochureCompletedView");

	public static readonly EUiViewName DrinksSelectRoleView = new EUiViewName("DrinksSelectRoleView");

	public static readonly EUiViewName DrinksGameplayView = new EUiViewName("DrinksGameplayView");

	public static readonly EUiViewName DrinksShowView = new EUiViewName("DrinksShowView");

	public static readonly EUiViewName ActivityGamePlayPlotView = new EUiViewName("ActivityGamePlayPlotView");

	public static readonly EUiViewName GuessJokerGamePlayView = new EUiViewName("GuessJokerGamePlayView");

	public static readonly EUiViewName GuessJokerSelectRoleView = new EUiViewName("GuessJokerSelectRoleView");

	public static readonly EUiViewName GuessJokerSettleWinView = new EUiViewName("GuessJokerSettleWinView");

	public static readonly EUiViewName GuessJokerSettleFailView = new EUiViewName("GuessJokerSettleFailView");

	public static readonly EUiViewName GuessJokerFloatTipsView = new EUiViewName("GuessJokerFloatTipsView");

	public static readonly EUiViewName EncirclePlayView = new EUiViewName("EncirclePlayView");

	public static readonly EUiViewName EncircleLevelDetailView = new EUiViewName("EncircleLevelDetailView");

	public static readonly EUiViewName EncircleSelectLevelView = new EUiViewName("EncircleSelectLevelView");

	public static readonly EUiViewName EncircleResultView = new EUiViewName("EncircleResultView");

	public static readonly EUiViewName RoleSkinRewardView = new EUiViewName("RoleSkinRewardView");

	public static readonly EUiViewName SunSpiritHintView = new EUiViewName("SunSpiritHintView");

	public static readonly EUiViewName SunSpiritLauncherHintView = new EUiViewName("SunSpiritLauncherHintView");

	public static readonly EUiViewName FurnitureDesignView = new EUiViewName("FurnitureDesignView");

	public static readonly EUiViewName FurniturePresetView = new EUiViewName("FurniturePresetView");

	public static readonly EUiViewName FurnitureHandBookView = new EUiViewName("FurnitureHandBookView");

	public static readonly EUiViewName FurnitureGetWayView = new EUiViewName("FurnitureGetWayView");

	public static readonly EUiViewName FurnitureAreaSelectView = new EUiViewName("FurnitureAreaSelectView");

	public static readonly EUiViewName FurnitureShopView = new EUiViewName("FurnitureShopView");

	public static readonly EUiViewName MotorRaceSettlementView = new EUiViewName("MotorRaceSettlementView");

	public static readonly EUiViewName MotorParkourMainView = new EUiViewName("MotorParkourMainView");

	public static readonly EUiViewName MotorParkourRewardView = new EUiViewName("MotorParkourRewardView");

	public static readonly EUiViewName MotorParkourSettleView = new EUiViewName("MotorParkourSettleView");

	public static readonly EUiViewName MotorParkourBattleView = new EUiViewName("MotorParkourBattleView");

	public static readonly EUiViewName MotorParkourTimerView = new EUiViewName("MotorParkourTimerView");

	public static readonly EUiViewName CoopRoleSelectView = new EUiViewName("CoopRoleSelectView");

	public static readonly EUiViewName CoopEntranceView = new EUiViewName("CoopEntranceView");

	public static readonly EUiViewName CoopUpGrateView = new EUiViewName("CoopUpGrateView");

	public static readonly EUiViewName CoopSpRewardView = new EUiViewName("CoopSpRewardView");

	public static readonly EUiViewName CoopPhotoPreviewView = new EUiViewName("CoopPhotoPreviewView");

	public static readonly EUiViewName RollBlockView = new EUiViewName("RollBlockView");

	public static readonly EUiViewName PhantomInteractSummonView = new EUiViewName("PhantomInteractSummonView");

	public static readonly EUiViewName PhantomInteractEditView = new EUiViewName("PhantomInteractEditView");

	public static readonly EUiViewName ActivityNewPlayerSupportTrialRoleView = new EUiViewName("ActivityNewPlayerSupportTrialRoleView");

	public static readonly EUiViewName ActivityNewPlayerSupportRewardView = new EUiViewName("ActivityNewPlayerSupportRewardView");

	public static readonly EUiViewName ActivityNewPlayerSupportStartupView = new EUiViewName("ActivityNewPlayerSupportStartupView");

	public static readonly EUiViewName NewPlayerAdventureV2View = new EUiViewName("NewPlayerAdventureV2View");

	public static readonly EUiViewName MotorcycleArrowCollectionSelectView = new EUiViewName("MotorcycleArrowCollectionSelectView");

	public static readonly EUiViewName MotorFightMainView = new EUiViewName("MotorFightMainView");

	public static readonly EUiViewName MotorcycleArrowCollectionTipsView = new EUiViewName("MotorcycleArrowCollectionTipsView");

	public static readonly EUiViewName MotorFightRewardView = new EUiViewName("MotorFightRewardView");

	public static readonly EUiViewName MotorFightHandBookView = new EUiViewName("MotorFightHandBookView");

	public static readonly EUiViewName MotorFightTalentTreeView = new EUiViewName("MotorFightTalentTreeView");

	public static readonly EUiViewName MotorFightRankView = new EUiViewName("MotorFightRankView");

	public static readonly EUiViewName MotorFightRankDetailView = new EUiViewName("MotorFightRankDetailView");

	public static readonly EUiViewName MotorFightLevelDetailView = new EUiViewName("MotorFightLevelDetailView");

	public static readonly EUiViewName MotorFightRoleSelectView = new EUiViewName("MotorFightRoleSelectView");

	public static readonly EUiViewName MotorFightSuccessView = new EUiViewName("MotorFightSuccessView");

	public static readonly EUiViewName MotorFightFailView = new EUiViewName("MotorFightFailView");

	public static readonly EUiViewName MotorFightPauseView = new EUiViewName("MotorFightPauseView");

	public static readonly EUiViewName MotorFightArchiveTip = new EUiViewName("MotorFightArchiveTip");

	public static readonly EUiViewName MotorFightAttrDetailView = new EUiViewName("MotorFightAttrDetailView");

	public static readonly EUiViewName MotorFightItemTips = new EUiViewName("MotorFightItemTips");

	public static readonly EUiViewName SpringManorAtmosphereLevelView = new EUiViewName("Spring26AtmosphereLevelView");

	public static readonly EUiViewName SpringManorRewardView = new EUiViewName("Spring26RewardView");

	public static readonly EUiViewName SpringManorQuestView = new EUiViewName("Spring26QuestView");

	public static readonly EUiViewName SpringManorLoadingView = new EUiViewName("Spring26LoadingView");

	public static readonly EUiViewName SpringManorHudView = new EUiViewName("Spring26HudView");

	public static readonly EUiViewName SpringManorGameplayEntryView = new EUiViewName("Spring26GameplayEntryView");

	public static readonly EUiViewName SpringManorAtmosphereLevelUpView = new EUiViewName("Spring26AtmosphereLevelUpView");

	public static readonly EUiViewName SpringManorUnlockView = new EUiViewName("Spring26UnlockView");

	public static readonly EUiViewName SpringManorWeaponExhibitView = new EUiViewName("Spring26WeaponExhibitView");

	public static readonly EUiViewName SpringManorPhantomExhibitView = new EUiViewName("Spring26PhantomExhibitView");

	public static readonly EUiViewName SpringManorActivityOpenView = new EUiViewName("Spring26ActivityOpenView");

	public static readonly EUiViewName SpringManorRoleSwitchView = new EUiViewName("Spring26RoleSelectView");

	public static readonly EUiViewName RegressBpMainView = new EUiViewName("RegressBpMainView");

	public static readonly EUiViewName RegressBpBuyLevelView = new EUiViewName("RegressBpBuyLevelView");

	public static readonly EUiViewName RegressBpPayView = new EUiViewName("RegressBpPayView");

	public static readonly EUiViewName RegressBpLevelUpTipsView = new EUiViewName("RegressBpLevelUpTipsView");

	public static readonly EUiViewName FindSunSpiritView = new EUiViewName("FindSunSpiritView");

	public static readonly EUiViewName RhythmShipCalibrationView = new EUiViewName("RhythmShipCalibrationView");

	public static readonly EUiViewName RhythmShipChoseLevelView = new EUiViewName("RhythmShipChoseLevelView");

	public static readonly EUiViewName RhythmShipQuickSelectLevelView = new EUiViewName("RhythmShipQuickSelectLevelView");

	public static readonly EUiViewName RhythmShipChoseRoleView = new EUiViewName("RhythmShipChoseRoleView");

	public static readonly EUiViewName RhythmShipRatingView = new EUiViewName("RhythmShipRatingView");

	public static readonly EUiViewName RhythmShipTaskView = new EUiViewName("RhythmShipTaskView");

	public static readonly EUiViewName RhythmShipLimitTaskView = new EUiViewName("RhythmShipLimitTaskView");

	public static readonly EUiViewName RhythmShipSettlementView = new EUiViewName("RhythmShipSettlementView");

	public static readonly EUiViewName RhythmShipPauseView = new EUiViewName("RhythmShipPauseView");

	public static readonly EUiViewName RhythmShipSetView = new EUiViewName("RhythmShipSetView");

	public static readonly EUiViewName RhythmShipSetTipsView = new EUiViewName("RhythmShipSetTipsView");

	public static readonly EUiViewName RhythmShipGameView = new EUiViewName("RhythmShipGameView");

	public static readonly EUiViewName RhythmShipGameEndTipView = new EUiViewName("RhythmShipGameEndTipView");

	public static readonly EUiViewName TetrisPlayView = new EUiViewName("TetrisPlayView");

	public static readonly EUiViewName TetrisLevelDetailView = new EUiViewName("TetrisLevelDetailView");

	public static readonly EUiViewName TetrisSelectLevelView = new EUiViewName("TetrisSelectLevelView");

	public static readonly EUiViewName TetrisTipsWinView = new EUiViewName("TetrisTipsWinView");

	public static readonly EUiViewName TetrisTipsTargetView = new EUiViewName("TetrisTipsTargetView");

	public static readonly EUiViewName TetrisTipsLoseView = new EUiViewName("TetrisTipsLoseView");

	public static readonly EUiViewName TetrisTipsEndLessEndView = new EUiViewName("TetrisTipsEndLessEndView");

	public static readonly EUiViewName TetrisTipsEndLessStartView = new EUiViewName("TetrisTipsEndLessStartView");

	public static readonly EUiViewName TetrisLoadingView = new EUiViewName("TetrisLoadingView");

	public static readonly EUiViewName ChatPopView = new EUiViewName("ChatPopView");

	public static readonly EUiViewName MenuDetailPopView = new EUiViewName("MenuDetailPopView");

	public static readonly EUiViewName FlagChallengeRewardView = new EUiViewName("FlagChallengeRewardView");

	public static readonly EUiViewName FlagChallengeSelectRoleView = new EUiViewName("FlagChallengeSelectRoleView");

	public static readonly EUiViewName FlagChallengeBuffView = new EUiViewName("FlagChallengeBuffView");

	public static readonly EUiViewName FlagChallengeOccupiedSuccessView = new EUiViewName("FlagChallengeOccupiedSuccessView");

	public static readonly EUiViewName FlagChallengeSettleView = new EUiViewName("FlagChallengeSettleView");

	public static readonly EUiViewName FlagChallengeReviveView = new EUiViewName("FlagChallengeReviveView");

	public static readonly EUiViewName FlagChallengePauseView = new EUiViewName("FlagChallengePauseView");

	public static readonly EUiViewName FlagChallengeMainView = new EUiViewName("FlagChallengeMainView");

	public static readonly EUiViewName FlagChallengeAreaDetailView = new EUiViewName("FlagChallengeAreaDetailView");

	public static readonly EUiViewName FlagChallengeBuffActiveTips = new EUiViewName("FlagChallengeBuffActiveTips");

	public static readonly EUiViewName FlagChallengePrompt = new EUiViewName("FlagChallengePrompt");

	public static readonly EUiViewName PhantomFilterPopupView = new EUiViewName("PhantomFilterPopupView");

	public static readonly EUiViewName PhantomBatchConfirmPopupView = new EUiViewName("PhantomBatchConfirmPopupView");

	public static readonly EUiViewName PhantomMainPropertyPopupView = new EUiViewName("PhantomMainPropertyPopupView");

	public static readonly EUiViewName PhantomSmartDiscardPopupView = new EUiViewName("PhantomSmartDiscardPopupView");

	public static readonly EUiViewName PhantomStackCountPopupView = new EUiViewName("PhantomStackCountPopupView");

	public static readonly EUiViewName WheelTowerRoundSelectView = new EUiViewName("WheelTowerRoundSelectView");

	public static readonly EUiViewName WheelTowerBuffSelectView = new EUiViewName("WheelTowerBuffSelectView");

	public static readonly EUiViewName WheelTowerTeamSelectView = new EUiViewName("WheelTowerTeamSelectView");

	public static readonly EUiViewName WheelTowerModeSelectView = new EUiViewName("WheelTowerModeSelectView");

	public static readonly EUiViewName WheelTowerResultView = new EUiViewName("WheelTowerResultView");

	public static readonly EUiViewName WheelTowerRewardView = new EUiViewName("WheelTowerRewardView");

	public static readonly EUiViewName WheelTowerRecordPopup = new EUiViewName("WheelTowerRecordPopup");

	public static readonly EUiViewName WheelTowerRoundTipsView = new EUiViewName("WheelTowerRoundTipsView");

	public static readonly EUiViewName WheelTowerMainView = new EUiViewName("WheelTowerMainView");

	public static readonly EUiViewName WheelTowerModeDetailView = new EUiViewName("WheelTowerModeDetailView");

	public static readonly EUiViewName WheelTowerPrepareView = new EUiViewName("WheelTowerPrepareView");

	public static readonly EUiViewName WheelTowerEnhanceRoleView = new EUiViewName("WheelTowerEnhanceRoleView");

	public static readonly EUiViewName WheelTowerRecordView = new EUiViewName("WheelTowerRecordView");

	public static readonly EUiViewName WheelTowerScoreLevelRuleView = new EUiViewName("WheelTowerScoreLevelRuleView");

	public static readonly EUiViewName WheelTowerRecommendView = new EUiViewName("WheelTowerRecommendView");

	public static readonly EUiViewName WheelTowerBossBuffTip = new EUiViewName("WheelTowerBossBuffTip");

	public static readonly EUiViewName WheelTowerLoadingView = new EUiViewName("WheelTowerLoadingView");

	public static readonly EUiViewName WheelTowerSettlementView = new EUiViewName("WheelTowerSettlementView");

	public static readonly EUiViewName WheelTowerBossHandBookView = new EUiViewName("WheelTowerBossHandBookView");

	public static readonly EUiViewName WheelTowerLimitRewardView = new EUiViewName("WheelTowerLimitRewardView");

	public static readonly EUiViewName WheelTowerSeasonRewardView = new EUiViewName("WheelTowerSeasonRewardView");

	public static readonly EUiViewName WheelTowerCoverRecordPopupView = new EUiViewName("WheelTowerCoverRecordPopupView");

	public static readonly EUiViewName WheelTowerReviewView = new EUiViewName("WheelTowerReviewView");

	public static readonly EUiViewName RoleSkillBranchPopView = new EUiViewName("RoleSkillBranchPopView");

	public static readonly EUiViewName ProjectorPuzzleView = new EUiViewName("ProjectorPuzzleView");

	public static readonly EUiViewName AdamSmasherSelectView = new EUiViewName("AdamSmasherSelectView");

	public static readonly EUiViewName AdamSmasherFormationView = new EUiViewName("AdamSmasherFormationView");

	public static readonly EUiViewName AdamSmasherChallengeFailView = new EUiViewName("AdamSmasherChallengeFailView");

	public static readonly EUiViewName CyberPunkTrialRoleView = new EUiViewName("CyberPunkTrialRoleView");

	public static readonly EUiViewName CyberPunkTaskView = new EUiViewName("CyberPunkTaskView");

	public static readonly EUiViewName RoleDevelopWorldDropEnoughTips = new EUiViewName("RoleDevelopWorldDropEnoughTips");

	public static readonly EUiViewName TetrisGameView = new EUiViewName("TetrisGameView");

	public static readonly EUiViewName TetrisSettlementView = new EUiViewName("TetrisSettlementView");

	public static readonly EUiViewName TetrisGameLoading = new EUiViewName("TetrisGameLoading");

	public static readonly EUiViewName WuWuLogisticsMissionView = new EUiViewName("WuWuLogisticsMissionView");

	public static readonly EUiViewName CyberpunkCountDownView = new EUiViewName("CyberpunkCountDownView");

	public static readonly EUiViewName CommonComicView = new EUiViewName("CommonComicView");

	public static readonly EUiViewName PinballComicView = new EUiViewName("PinballComicView");

	public static readonly EUiViewName BossPilingMainView = new EUiViewName("BossPilingMainView");

	public static readonly EUiViewName BossPilingLevelView = new EUiViewName("BossPilingLevelView");

	public static readonly EUiViewName BossPilingBuffView = new EUiViewName("BossPilingBuffView");

	public static readonly EUiViewName BossPilingLevelDescView = new EUiViewName("BossPilingLevelDescView");

	public static readonly EUiViewName BossPilingTaskView = new EUiViewName("BossPilingTaskView");

	public static readonly EUiViewName BossPilingSettleView = new EUiViewName("BossPilingSettleView");

	public static readonly EUiViewName BossPilingKeyBuffFloatView = new EUiViewName("BossPilingKeyBuffFloatView");

	public static readonly EUiViewName BossPilingNewBuffTipsView = new EUiViewName("BossPilingNewBuffTipsView");

	public static readonly EUiViewName PinballRoleGainView = new EUiViewName("PinballRoleGainView");

	public static readonly EUiViewName PinballSettleResultView = new EUiViewName("PinballSettleResultView");

	public static readonly EUiViewName PinballPlotView = new EUiViewName("PinballPlotView");

	public static readonly EUiViewName PinballMainRootView = new EUiViewName("PinballMainRootView");

	public static readonly EUiViewName PinballWeaponDecomposeView = new EUiViewName("PinballWeaponDecomposeView");

	public static readonly EUiViewName PinballRevivePopupView = new EUiViewName("PinballRevivePopupView");

	public static readonly EUiViewName PinballRoleView = new EUiViewName("PinballRoleView");

	public static readonly EUiViewName PinballShopView = new EUiViewName("PinballShopView");

	public static readonly EUiViewName PinballLimitedRewardView = new EUiViewName("PinballLimitedRewardView");

	public static readonly EUiViewName PinballPermanentRewardView = new EUiViewName("PinballPermanentRewardView");

	public static readonly EUiViewName PinballRankView = new EUiViewName("PinballRankView");

	public static readonly EUiViewName PinballExchangePopView = new EUiViewName("PinballExchangePopView");

	public static readonly EUiViewName PinballWeaponEquipView = new EUiViewName("PinballWeaponEquipView");

	public static readonly EUiViewName PinballFilterView = new EUiViewName("PinballFilterView");

	public static readonly EUiViewName PinballMainHelpView = new EUiViewName("PinballMainHelpView");

	public static readonly EUiViewName ActivityUnlockTipCatapultStoryView = new EUiViewName("ActivityUnlockTipCatapultStoryView");

	public static readonly EUiViewName PinballBubbleView = new EUiViewName("PinballBubbleView");

	public static readonly EUiViewName PinballBattlePauseView = new EUiViewName("PinballBattlePauseView");

	public static readonly EUiViewName PinballBossComingTipsView = new EUiViewName("PinballBossComingTipsView");

	public static readonly EUiViewName PinballFailureTipsView = new EUiViewName("PinballFailureTipsView");

	public static readonly EUiViewName PinballRoleSkillReleaseTipsView = new EUiViewName("PinballRoleSkillReleaseTipsView");

	public static readonly EUiViewName PinballSuccessTipsView = new EUiViewName("PinballSuccessTipsView");

	public static readonly EUiViewName PinballBossSkillTipsView = new EUiViewName("PinballBossSkillTipsView");

	public static readonly EUiViewName PinballRoleSkillMaxTipsView = new EUiViewName("PinballRoleSkillMaxTipsView");

	public static readonly EUiViewName PinballWaveStartTipsView = new EUiViewName("PinballWaveStartTipsView");

	public static readonly EUiViewName PinballWeaponDecomposeResultView = new EUiViewName("PinballWeaponDecomposeResultView");

	public static readonly EUiViewName PinballRoleSelectView = new EUiViewName("PinballRoleSelectView");

	public static readonly EUiViewName PinballFormationSelectRoleView = new EUiViewName("PinballFormationSelectRoleView");

	public static readonly EUiViewName PinballAttributeDetailView = new EUiViewName("PinballAttributeDetailView");

	public static readonly EUiViewName PinballFormationView = new EUiViewName("PinballFormationView");

	public static readonly EUiViewName PinballMonsterDetailView = new EUiViewName("PinballMonsterDetailView");

	public static readonly EUiViewName PinballLoadingView = new EUiViewName("PinballLoadingView");

	public static readonly EUiViewName SplineConstrainedDrag = new EUiViewName("SplineConstrainedDrag");

	public static readonly EUiViewName DollGrabMachineView = new EUiViewName("DollGrabMachineView");

	public static readonly EUiViewName DollGrabShowcaseInspectView = new EUiViewName("DollGrabShowcaseInspectView");

	public static readonly EUiViewName DollGrabShowcaseFocusView = new EUiViewName("DollGrabShowcaseFocusView");

	public static readonly EUiViewName DollGrabMachineCountDownView = new EUiViewName("DollGrabMachineCountDownView");

	public static readonly EUiViewName DollGrabFloatCountDownView = new EUiViewName("DollGrabFloatCountDownView");

	public static readonly EUiViewName DollGrabMachineTimeUpView = new EUiViewName("DollGrabMachineTimeUpView");

	public static readonly EUiViewName DollGrabMachineGetAllView = new EUiViewName("DollGrabMachineGetAllView");

	public static readonly EUiViewName DollGrabMachineSeltView = new EUiViewName("DollGrabMachineSeltView");

	public static readonly EUiViewName DollGrabMachinePauseView = new EUiViewName("DollGrabMachinePauseView");

	public static readonly EUiViewName DollGrabMachineHelpInfoView = new EUiViewName("DollGrabMachineHelpInfoView");

	public static readonly EUiViewName DollGrabDeliveryView = new EUiViewName("DollGrabDeliveryView");

	public static readonly EUiViewName DollGrabEndlessStartView = new EUiViewName("DollGrabEndlessStartView");

	public static readonly EUiViewName MachineryFactoryTouchMoveView = new EUiViewName("MachineryFactoryTouchMoveView");

	public static readonly EUiViewName MengZhouCollectView = new EUiViewName("MengZhouCollectView");

	public static readonly EUiViewName RealmBetweenMainView = new EUiViewName("RealmBetweenMainView");

	public static readonly EUiViewName RealmBetweenTravelTaskView = new EUiViewName("RealmBetweenTravelTaskView");

	public static readonly EUiViewName RealmBetweenPhantomTaskView = new EUiViewName("RealmBetweenPhantomTaskView");

	public static readonly EUiViewName RealmBetweenVehicleTaskView = new EUiViewName("RealmBetweenVehicleTaskView");

	public static readonly EUiViewName RealmBetweenLevelTipsView = new EUiViewName("RealmBetweenLevelTipsView");

	public static readonly EUiViewName ActivityUnlockTipRealmBetweenView = new EUiViewName("ActivityUnlockTipRealmBetweenView");

	public static readonly EUiViewName ArchipelagoMainView = new EUiViewName("ArchipelagoMainView");

	public static readonly EUiViewName ArchipelagoTravelTaskView = new EUiViewName("ArchipelagoTravelTaskView");

	public static readonly EUiViewName ArchipelagoPhantomTaskView = new EUiViewName("ArchipelagoPhantomTaskView");

	public static readonly EUiViewName ArchipelagoVehicleTaskView = new EUiViewName("ArchipelagoVehicleTaskView");

	public static readonly EUiViewName ArchipelagoLevelTipsView = new EUiViewName("ArchipelagoLevelTipsView");

	public static readonly EUiViewName ActivityUnlockTipArchipelagoView = new EUiViewName("ActivityUnlockTipArchipelagoView");

	public static readonly EUiViewName WriteLetterView = new EUiViewName("WriteLetterView");

	public static readonly EUiViewName LetterBackupDisplayView = new EUiViewName("LetterBackupDisplayView");

	public static readonly EUiViewName ProjectionPhotoView = new EUiViewName("ProjectionPhotoView");

	public static readonly EUiViewName GolemHackingGameView = new EUiViewName("GolemHackingGameView");

	public static readonly EUiViewName GolemHackingGameTipsPopView = new EUiViewName("GolemHackingGameTipsPopView");

	public static readonly EUiViewName GolemHackingResultPop = new EUiViewName("GolemHackingResultPop");

	public static readonly EUiViewName GolemHackingLevelMainView = new EUiViewName("GolemHackingLevelMainView");

	public static readonly EUiViewName GolemHackingLevelDetailView = new EUiViewName("GolemHackingLevelDetailView");

	public static readonly EUiViewName GachaAccumulateBonusView = new EUiViewName("GachaAccumulateBonusView");

	public static readonly EUiViewName ItemRewardSelectView = new EUiViewName("ItemRewardSelectView");

	public static readonly EUiViewName ItemConvertTipsView = new EUiViewName("ItemConvertTipsView");

	public static readonly EUiViewName ItemExpiredAutoConvertTipsView = new EUiViewName("ItemExpiredAutoConvertTipsView");

	public static readonly EUiViewName CommonQuickHackView = new EUiViewName("CommonQuickHackView");

	public static readonly EUiViewName BattleQuickHackView = new EUiViewName("BattleQuickHackView");

	public static readonly EUiViewName QuickHackCameraControlView = new EUiViewName("QuickHackCameraControlView");

	public static readonly EUiViewName MotorDecalLinkRewardView = new EUiViewName("MotorDecalLinkRewardView");

	public static readonly EUiViewName PlotWordArtView = new EUiViewName("PlotWordArtView");

	public static readonly EUiViewName PlotWordArtCaptionView = new EUiViewName("PlotWordArtCaptionView");

	public static readonly EUiViewName MultiMotorMainView = new EUiViewName("MultiMotorMainView");

	public static readonly EUiViewName MultiMotorChoseLevelView = new EUiViewName("MultiMotorChoseLevelView");

	public static readonly EUiViewName MultiMotorSettlementView = new EUiViewName("MultiMotorSettlementView");

	public static readonly EUiViewName MultiMotorRewardView = new EUiViewName("MultiMotorRewardView");

	public static readonly EUiViewName MoonTogetherMainView = new EUiViewName("MoonTogetherMainView");

	public static readonly EUiViewName MoonTogetherInviteView = new EUiViewName("MoonTogetherInviteView");

	public static readonly EUiViewName QteHourglassView = new EUiViewName("QteHourglassView");

	public static readonly EUiViewName QuestMultiLineView = new EUiViewName("QuestMultiLineView");

	public static readonly EUiViewName FirstPersonTurretView = new EUiViewName("FirstPersonTurretView");

	public static readonly EUiViewName QuestMultiLineTipsView = new EUiViewName("QuestMultiLineTipsView");

	public static readonly EUiViewName NewcomerSplashView = new EUiViewName("NewcomerSplashView");

	public static readonly EUiViewName NewcomerJourneyChoseRoleView = new EUiViewName("NewcomerJourneyChoseRoleView");

	public static readonly EUiViewName WuWaGoView = new EUiViewName("WuWaGoView");

	public static readonly EUiViewName WuWaGoPauseView = new EUiViewName("WuWaGoPauseView");

	public static readonly EUiViewName WuWaGoPopupView = new EUiViewName("WuWaGoPopupView");

	public static readonly EUiViewName WheelTowerMedalDetailView = new EUiViewName("WheelTowerMedalDetailView");

	public static readonly EUiViewName WheelTowerSeasonMedalView = new EUiViewName("WheelTowerSeasonMedalView");

	public static readonly EUiViewName WheelTowerSeasonOverviewView = new EUiViewName("WheelTowerSeasonOverviewView");

	public static readonly EUiViewName WheelTowerSeasonReviewView = new EUiViewName("WheelTowerSeasonReviewView");

	public static readonly EUiViewName WheelTowerMedalRuleView = new EUiViewName("WheelTowerMedalRuleView");

	public static readonly EUiViewName SheriffMainView = new EUiViewName("SheriffMainView");

	public static readonly EUiViewName SheriffReportPop = new EUiViewName("SheriffReportPop");

	public static readonly EUiViewName SheriffAnalysisResultPop = new EUiViewName("SheriffAnalysisResultPop");

	public static readonly EUiViewName SheriffShowClueViewPop = new EUiViewName("SheriffShowClueViewPop");

	public static readonly EUiViewName SheriffShopView = new EUiViewName("SheriffShopView");

	public static readonly EUiViewName SheriffStartTrackPopupView = new EUiViewName("SheriffStartTrackPopupView");

	public static readonly EUiViewName SheriffArrestPopupView = new EUiViewName("SheriffArrestPopupView");

	public static readonly EUiViewName SheriffCriminalIdentityConfirmedView = new EUiViewName("SheriffCriminalIdentityConfirmedView");

	public static readonly EUiViewName SheriffErrorView = new EUiViewName("SheriffErrorView");

	public static readonly EUiViewName GuQinActivityMainView = new EUiViewName("GuQinActivityMainView");

	public static readonly EUiViewName ChineseZitherView = new EUiViewName("ChineseZitherView");

	public static readonly EUiViewName RoverlikeMainView = new EUiViewName("RoverlikeMainView");

	public static readonly EUiViewName RoverlikeShopView = new EUiViewName("RoverlikeShopView");

	public static readonly EUiViewName RoverlikeQuestRewardView = new EUiViewName("RoverlikeQuestRewardView");

	public static readonly EUiViewName RoverlikeHandBookView = new EUiViewName("RoverlikeHandBookView");

	public static readonly EUiViewName RoverlikeDetailView = new EUiViewName("RoverlikeDetailView");

	public static readonly EUiViewName RoverlikeRoleUnlockView = new EUiViewName("RoverlikeRoleUnlockView");

	public static readonly EUiViewName RoverlikeLevelSelectView = new EUiViewName("RoverlikeLevelSelectView");

	public static readonly EUiViewName RoverlikeTalentTreeView = new EUiViewName("RoverlikeTalentTreeView");

	public static readonly EUiViewName RoverlikeTalentTreeUnlockView = new EUiViewName("RoverlikeTalentTreeUnlockView");

	public static readonly EUiViewName RoverlikeLootView = new EUiViewName("RoverlikeLootView");

	public static readonly EUiViewName RoverlikeRoleSelectView = new EUiViewName("RoverlikeRoleSelectView");

	public static readonly EUiViewName RoverlikeLootUnlockView = new EUiViewName("RoverlikeLootUnlockView");

	public static readonly EUiViewName RoverlikeGeneralActionView = new EUiViewName("RoverlikeGeneralActionView");

	public static readonly EUiViewName RoverlikeBlessingReplaceView = new EUiViewName("RoverlikeBlessingReplaceView");

	public static readonly EUiViewName RoverlikeGeneralObtainView = new EUiViewName("RoverlikeGeneralObtainView");

	public static readonly EUiViewName RoverlikeGameShopView = new EUiViewName("RoverlikeGameShopView");

	public static readonly EUiViewName RoverlikePauseView = new EUiViewName("RoverlikePauseView");

	public static readonly EUiViewName RoverlikeResultView = new EUiViewName("RoverlikeResultView");

	public static readonly EUiViewName RoverlikeLevelTipsView = new EUiViewName("RoverlikeLevelTipsView");

	public static readonly EUiViewName RoverlikeLootTipsView = new EUiViewName("RoverlikeLootTipsView");

	public static readonly EUiViewName RoverlikeInfoTipsView = new EUiViewName("RoverlikeInfoTipsView");

	public static readonly EUiViewName RoverlikeRoleBlessingTips = new EUiViewName("RoverlikeRoleBlessingTips");

	public static readonly EUiViewName RoverlikeUnlockTipView = new EUiViewName("RoverlikeUnlockTipView");

	public static readonly EUiViewName SwordControlGroundView = new EUiViewName("SwordControlGroundView");

	public static readonly EUiViewName SwordControlFlightView = new EUiViewName("SwordControlFlightView");

	public static readonly EUiViewName RecallFunctionView = new EUiViewName("RecallFunctionView");

	public static readonly EUiViewName RecallLoadingView = new EUiViewName("RecallLoadingView");

	public static readonly EUiViewName GiantSystemCollectView = new EUiViewName("GiantSystemCollectView");

	public static readonly EUiViewName GiantSystemMainView = new EUiViewName("GiantSystemMainView");

	public static readonly EUiViewName GiantSystemQuestView = new EUiViewName("GiantSystemQuestView");

	public static readonly EUiViewName DangoBrawlBackpackView = new EUiViewName("DangoBrawlBackpackView");

	public static readonly EUiViewName DangoBrawlBackpackShopRateView = new EUiViewName("DangoBrawlBackpackShopRateView");

	public static readonly EUiViewName DangoBrawlMainView = new EUiViewName("DangoBrawlMainView");

	public static readonly EUiViewName DangoBrawlShopView = new EUiViewName("DangoBrawlShopView");

	public static readonly EUiViewName DangoBrawlShopExchangePopView = new EUiViewName("DangoBrawlShopExchangePopView");

	public static readonly EUiViewName DangoBrawlConfirmBoxView = new EUiViewName("DangoBrawlConfirmBoxView");

	public static readonly EUiViewName DangoBrawlLevelView = new EUiViewName("DangoBrawlLevelView");

	public static readonly EUiViewName DangoBrawlLevelDetailView = new EUiViewName("DangoBrawlLevelDetailView");

	public static readonly EUiViewName DangoBrawlHandBookView = new EUiViewName("DangoBrawlHandBookView");

	public static readonly EUiViewName DangoBrawlHandBookFilterView = new EUiViewName("DangoBrawlHandBookFilterView");

	public static readonly EUiViewName DangoBrawlRoleView = new EUiViewName("DangoBrawlRoleView");

	public static readonly EUiViewName DangoBrawlRoleUnlockView = new EUiViewName("DangoBrawlRoleUnlockView");

	public static readonly EUiViewName DangoBrawlRoleHandBookView = new EUiViewName("DangoBrawlRoleHandBookView");

	public static readonly EUiViewName DangoBrawlCombineView = new EUiViewName("DangoBrawlCombineView");

	public static readonly EUiViewName DangoBrawlPauseView = new EUiViewName("DangoBrawlPauseView");

	public static readonly EUiViewName DangoBrawlLoadingView = new EUiViewName("DangoBrawlLoadingView");

	public static readonly EUiViewName DangoBrawlSuccessSettleView = new EUiViewName("DangoBrawlSuccessSettleView");

	public static readonly EUiViewName DangoBrawlFailSettleView = new EUiViewName("DangoBrawlFailureSettleView");

	public static readonly EUiViewName DangoBrawlRoundSuccessSettleView = new EUiViewName("DangoBrawlRoundSuccessSettleView");

	public static readonly EUiViewName DangoBrawlRoundFailureSettleView = new EUiViewName("DangoBrawlRoundFailureSettleView");

	public static readonly EUiViewName DangoBrawlSettleRoleBagDetailView = new EUiViewName("DangoBrawlSettleRoleBagDetailView");

	public static readonly EUiViewName DangoBrawlRewardsView = new EUiViewName("DangoBrawlRewardsView");

	public static readonly EUiViewName DangoBrawlChooseCardView = new EUiViewName("DangoBrawlChooseCardView");

	public static readonly EUiViewName DangoBrawlBuffDetailView = new EUiViewName("DangoBrawlBuffDetailView");

	public static readonly EUiViewName ActivityUnlockTipDangoBrawlView = new EUiViewName("ActivityUnlockTipDangoBrawlView");

	public static readonly EUiViewName DangoBrawlShopStateTips = new EUiViewName("DangoBrawlShopStateTips");

	public static readonly EUiViewName FarmGoldInstanceEntranceView = new EUiViewName("FarmGoldInstanceEntranceView");

	public static readonly EUiViewName MatchThreeTargetPopView = new EUiViewName("MatchThreeTargetPopView");

	public static readonly EUiViewName MatchThreeGameplayView = new EUiViewName("MatchThreeGameplayView");

	public static readonly EUiViewName MatchThreeSuccessPopView = new EUiViewName("MatchThreeSuccessPopView");

	public static readonly EUiViewName MatchThreeFailPopView = new EUiViewName("MatchThreeFailPopView");

	public static readonly EUiViewName MatchThreeSelectLevelView = new EUiViewName("MatchThreeSelectLevelView");

	public static readonly EUiViewName MatchThreeLevelDetailView = new EUiViewName("MatchThreeLevelDetailView");

	public static readonly EUiViewName MatchThreeRoleSelectView = new EUiViewName("MatchThreeRoleSelectView");

	public static readonly EUiViewName MatchThreePopupInfoView = new EUiViewName("MatchThreePopupInfoView");

	public static readonly EUiViewName MatchThreeConfirmBoxView = new EUiViewName("MatchThreeConfirmBoxView");

	public static readonly EUiViewName PetalMechanicView = new EUiViewName("PetalMechanicView");

	public static readonly EUiViewName SolarSchoolRootView = new EUiViewName("SolarSchoolRootView");

	public static readonly EUiViewName SolarSchoolScheduleView = new EUiViewName("SolarSchoolScheduleView");

	public static readonly EUiViewName SolarSchoolMapView = new EUiViewName("SolarSchoolMapView");

	public static readonly EUiViewName SolarSchoolEventCheckView = new EUiViewName("SolarSchoolEventCheckView");

	public static readonly EUiViewName SolarSchoolInfoOverviewView = new EUiViewName("SolarSchoolInfoOverviewView");

	public static readonly EUiViewName SolarSchoolBagView = new EUiViewName("SolarSchoolBagView");

	public static readonly EUiViewName SolarSchoolShopView = new EUiViewName("SolarSchoolShopView");

	public static readonly EUiViewName SolarSchoolTipsPopupView = new EUiViewName("SolarSchoolTipsPopupView");

	public static readonly EUiViewName SolarSchoolConfirmPopupView = new EUiViewName("SolarSchoolConfirmPopupView");

	public static readonly EUiViewName SolarSchoolSpecialBehaviorAcceptView = new EUiViewName("SolarSchoolSpecialBehaviorAcceptView");

	public static readonly EUiViewName SolarSchoolBuildPopupView = new EUiViewName("SolarSchoolBuildPopupView");

	public static readonly EUiViewName SolarSchoolFavorLevelUpPopupView = new EUiViewName("SolarSchoolFavorLevelUpPopupView");

	public static readonly EUiViewName SolarSchoolUnlockItemPopupView = new EUiViewName("SolarSchoolUnlockItemPopupView");

	public static readonly EUiViewName SolarSchoolJumpAccessPopupView = new EUiViewName("SolarSchoolJumpAccessPopupView");

	public static readonly EUiViewName SolarSchoolBehaviorDonePopupView = new EUiViewName("SolarSchoolBehaviorDonePopupView");

	public static readonly EUiViewName SolarSchoolSettingView = new EUiViewName("SolarSchoolSettingView");

	public static readonly EUiViewName SolarSchoolVolumeView = new EUiViewName("SolarSchoolVolumeView");

	public static readonly EUiViewName SolarSchoolEventPopupView = new EUiViewName("SolarSchoolEventPopupView");

	public static readonly EUiViewName SolarSchoolExamView = new EUiViewName("SolarSchoolExamView");

	public static readonly EUiViewName SolarSchoolEntranceView = new EUiViewName("SolarSchoolEntranceView");

	public static readonly EUiViewName SolarSchoolChooseEndingView = new EUiViewName("SolarSchoolChooseEndingView");

	public static readonly EUiViewName SolarSchoolEndingSummaryView = new EUiViewName("SolarSchoolEndingSummaryView");

	public static readonly EUiViewName SolarSchoolQuestDetailView = new EUiViewName("SolarSchoolQuestDetailView");

	public static readonly EUiViewName SolarSchoolLetterView = new EUiViewName("SolarSchoolLetterView");

	public static readonly EUiViewName SolarSchoolForumView = new EUiViewName("SolarSchoolForumView");

	public static readonly EUiViewName SolarSchoolAffairsView = new EUiViewName("SolarSchoolAffairsView");

	public static readonly EUiViewName SolarSchoolVisualNovelDialogueView = new EUiViewName("SolarSchoolVisualNovelDialogueView");

	public static readonly EUiViewName SolarSchoolRewardTipView = new EUiViewName("SolarSchoolAcquireListView");

	public static readonly EUiViewName SolarSchoolPrizeDrawingView = new EUiViewName("SolarSchoolPrizeDrawingView");

	public static readonly EUiViewName SolarSchoolPrizeDrawingTearView = new EUiViewName("SolarSchoolPrizeDrawingTearView");

	public static readonly EUiViewName SolarSchoolNormalRewardView = new EUiViewName("SolarSchoolNormalRewardView");

	public static readonly EUiViewName SolarSchoolLimitTimeRewardView = new EUiViewName("SolarSchoolLimitTimeRewardView");

	public static readonly EUiViewName SolarSchoolGalleryView = new EUiViewName("SolarSchoolGalleryView");

	public static readonly EUiViewName SolarSchoolGalleryEndingDetailView = new EUiViewName("SolarSchoolGalleryEndingDetailView");

	public static readonly EUiViewName SolarSchoolGalleryCgDetailView = new EUiViewName("SolarSchoolGalleryCgDetailView");

	public static readonly EUiViewName SolarSchoolGalleryOpDetailView = new EUiViewName("SolarSchoolGalleryOpDetailView");

	public static readonly EUiViewName SolarSchoolScratchTicketView = new EUiViewName("SolarSchoolScratchTicketView");

	public static readonly EUiViewName SolarSchoolSaveView = new EUiViewName("SolarSchoolSaveView");

	public static readonly EUiViewName SolarSchoolLoadingView = new EUiViewName("SolarSchoolLoadingView");

	public static readonly EUiViewName SolarSchoolUpgradePopupView = new EUiViewName("SolarSchoolUpgradePopupView");

	public static readonly EUiViewName SolarSchoolDayChangeLoadingView = new EUiViewName("SolarSchoolDayChangeLoadingView");

	public static readonly EUiViewName SolarSchoolLocationChangeLoadingView = new EUiViewName("SolarSchoolLocationChangeLoadingView");

	public static readonly EUiViewName SolarSchoolMonthSummaryView = new EUiViewName("SolarSchoolMonthSummaryView");

	public static readonly EUiViewName SolarSchoolActivityOpenTipsView = new EUiViewName("SolarSchoolActivityOpenTipsView");

	public static readonly EUiViewName PianoGameplayView = new EUiViewName("PianoGameplayView");

	public static readonly EUiViewName AnimatedScreenTextView = new EUiViewName("AnimatedScreenTextView");

	public static readonly EUiViewName LawlessZoneAlertView = new EUiViewName("LawlessZoneAlertView");

	public static readonly EUiViewName DartsPrepareView = new EUiViewName("DartsPrepareView");

	public static readonly EUiViewName DartsDartSelectView = new EUiViewName("DartsDartSelectView");

	public static readonly EUiViewName DartsMainView = new EUiViewName("DartsMainView");

	public static readonly EUiViewName DartsSkillShowView = new EUiViewName("DartsSkillShowView");

	public static readonly EUiViewName DartsSettlementView = new EUiViewName("DartsSettlementView");

	public static readonly EUiViewName RedNameMonsterBattleHallView = new EUiViewName("RedNameMonsterBattleHallView");

	public static readonly EUiViewName RedNameMonsterEnterTipsView = new EUiViewName("RedNameMonsterEnterTipsView");

	public static readonly EUiViewName RedNameMonsterProgressTipsView = new EUiViewName("RedNameMonsterProgressTipsView");

	public static readonly EUiViewName ActivityMechaSyncMainView = new EUiViewName("ActivityMechaSyncMainView");

	public static readonly EUiViewName ActivityMechaSyncRuleView = new EUiViewName("ActivityMechaSyncRuleView");

	public static readonly EUiViewName ActivityMechaSyncLevelDetailView = new EUiViewName("ActivityMechaSyncLevelDetailView");

	public static readonly EUiViewName ActivityMechaSyncRewardView = new EUiViewName("ActivityMechaSyncRewardView");

	public static readonly EUiViewName ActivityMechaSyncResultView = new EUiViewName("ActivityMechaSyncResultView");

	public static readonly EUiViewName ActivityMechaSyncFailResultView = new EUiViewName("ActivityMechaSyncFailResultView");

	public static readonly EUiViewName MainLineProgressRegionSwitchView = new EUiViewName("MainLineProgressRegionSwitchView");

	public static readonly EUiViewName MainLineProgressNewUnionView = new EUiViewName("MainLineProgressNewUnionView");

	public static readonly EUiViewName MainLineProgressMengZhouView = new EUiViewName("MainLineProgressMengZhouView");

	public static readonly EUiViewName MainLineProgressNewUnionNodeView = new EUiViewName("MainLineProgressNewUnionNodeView");

	public static readonly EUiViewName MainLineProgressMengZhouNodeView = new EUiViewName("MainLineProgressMengZhouNodeView");

	public static readonly EUiViewName MainLineProgressMedalView = new EUiViewName("MainLineProgressMedalView");

	public static readonly EUiViewName MainLineProgressSummaryTipsView = new EUiViewName("MainLineProgressSummaryTipsView");

	public static readonly EUiViewName MainLineProgressMedalTipsView = new EUiViewName("MainLineProgressMedalTipsView");

	public static readonly EUiViewName MainLineProgressPhotoView = new EUiViewName("MainLineProgressPhotoView");

	public static readonly EUiViewName ChronicleMainView = new EUiViewName("ChronicleMainView");

	public static readonly EUiViewName ChronicleQuestView = new EUiViewName("ChronicleQuestView");

	public static readonly EUiViewName ChronicleQuestPopView = new EUiViewName("ChronicleQuestPopView");

	public static readonly EUiViewName ChronicleChangeZoneView = new EUiViewName("ChronicleChangeZoneView");

	public static readonly EUiViewName ChronicleFunFactView = new EUiViewName("ChronicleFunFactView");

	public static readonly EUiViewName ChronicleFunFactPopupView = new EUiViewName("ChronicleFunFactPopupView");

	public static readonly EUiViewName ChronicleFunFactCollectPopupView = new EUiViewName("ChronicleFunFactCollectPopupView");

	public static readonly EUiViewName ChronicleBossChallengeView = new EUiViewName("ChronicleBossChallengeView");

	public static readonly EUiViewName ChronicleBossPopupView = new EUiViewName("ChronicleBossPopupView");

	public static readonly EUiViewName ChronicleExploreView = new EUiViewName("ChronicleExploreView");

	public static readonly EUiViewName ChronicleExploreDetailView = new EUiViewName("ChronicleExploreDetailView");

	public static readonly EUiViewName DarkTideBattleTeamView = new EUiViewName("DarkTideBattleTeamView");

	public static readonly EUiViewName DarkTideBattleSelectRoleView = new EUiViewName("DarkTideBattleSelectRoleView");

	public static readonly EUiViewName DarkTideInventoryView = new EUiViewName("DarkTideInventoryView");

	public static readonly EUiViewName DarkTideRewardSelectView = new EUiViewName("DarkTideRewardSelectView");

	public static readonly EUiViewName DarkTideMarkHintView = new EUiViewName("DarkTideMarkHintView");

	public static readonly EUiViewName DarkTideAttrUpgradeView = new EUiViewName("DarkTideAttrUpgradeView");

	public static readonly EUiViewName DarkTideLoadingView = new EUiViewName("DarkTideLoadingView");

	public static readonly EUiViewName DarkTideMatchingView = new EUiViewName("DarkTideMatchingView");

	public static readonly EUiViewName DarkTideSelectLevelView = new EUiViewName("DarkTideSelectLevelView");

	public static readonly EUiViewName DarkTideLevelScoreView = new EUiViewName("DarkTideLevelScoreView");

	public static readonly EUiViewName DarkTideCurseOverviewView = new EUiViewName("DarkTideCurseOverviewView");

	public static readonly EUiViewName DarkTideFuncMenuView = new EUiViewName("DarkTideFuncMenuView");

	public static readonly EUiViewName DarkTideMatchPopupView = new EUiViewName("DarkTideMatchPopupView");

	public static readonly EUiViewName DarkTideInviteApplyView = new EUiViewName("DarkTideInviteApplyView");

	public static readonly EUiViewName VehicleSwitchView = new EUiViewName("VehicleSwitchView");

	public static readonly EUiViewName MechaRootView = new EUiViewName("MechaRootView");

	public static readonly EUiViewName MechaTestView = new EUiViewName("MechaTestView");

	public static readonly EUiViewName MechaManoeuvreTraitPopupView = new EUiViewName("MechaManoeuvreTraitPopupView");

	public static readonly EUiViewName MechaAttributeDetailView = new EUiViewName("MechaAttributeDetailView");

	public static readonly EUiViewName MechaRewardPreviewView = new EUiViewName("MechaRewardPreviewView");

	public static readonly EUiViewName MechaLevelUpView = new EUiViewName("MechaLevelUpView");

	public static readonly EUiViewName MechaPartRootView = new EUiViewName("MechaPartRootView");

	public static readonly EUiViewName MechaDiyPresetRootView = new EUiViewName("MechaDiyPresetRootView");

	public static readonly EUiViewName MechaDiyPresetEditRootView = new EUiViewName("MechaDiyPresetEditRootView");

	public static readonly EUiViewName MechaDiyPresetNameInputView = new EUiViewName("MechaDiyPresetNameInputView");

	public static readonly EUiViewName MechaDiyRecommendedPresetExpandView = new EUiViewName("MechaDiyRecommendedPresetExpandView");

	public static readonly EUiViewName MechaSkillDescriptionView = new EUiViewName("MechaSkillDescriptionView");

	public static readonly EUiViewName MechaSkillInputView = new EUiViewName("MechaSkillInputView");

	public static readonly EUiViewName MechaScenePopupView = new EUiViewName("MechaScenePopupView");

	public static readonly EUiViewName WheelTowerBurnRoleSelectView = new EUiViewName("WheelTowerBurnRoleSelectView");

	public static readonly EUiViewName ActivityMainLineRewardSubView = new EUiViewName("ActivityMainLineRewardSubView");

	public static readonly EUiViewName GeographMainView = new EUiViewName("GeographMainView");

	public static readonly EUiViewName GeographLevelFirstOpenView = new EUiViewName("GeographLevelFirstOpenView");

	public static readonly EUiViewName GeographResultView = new EUiViewName("GeographResultView");

	public static readonly EUiViewName SpeedingCarView = new EUiViewName("SpeedingCarView");

	public static readonly EUiViewName HuntBulbsView = new EUiViewName("HuntBulbsView");

	private EUiViewName(string value)
	{
		_value = value;
	}

	public override string ToString()
	{
		return _value;
	}

	public bool Equals(EUiViewName other)
	{
		return _value == other._value;
	}

	public override bool Equals(object? obj)
	{
		if (obj is EUiViewName other)
		{
			return Equals(other);
		}
		return false;
	}

	public override int GetHashCode()
	{
		return _value?.GetHashCode() ?? 0;
	}

	public static bool operator ==(EUiViewName left, EUiViewName right)
	{
		return left.Equals(right);
	}

	public static bool operator !=(EUiViewName left, EUiViewName right)
	{
		return !left.Equals(right);
	}

	public static implicit operator string(EUiViewName name)
	{
		return name._value;
	}

	public static explicit operator EUiViewName(string value)
	{
		return new EUiViewName(value);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
	}
}
