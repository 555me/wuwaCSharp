using System;
using System.Runtime.CompilerServices;
using Aki.Game.Module.Activity.ActivityContent.Encircle.View;
using Aki.Game.Module.Activity.ActivityContent.Tetris.View;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.LevelGamePlay.AnchorGameplay;
using CSharpScript.Game.LevelGamePlay.BigStuffedDoll;
using CSharpScript.Game.LevelGamePlay.Cipher;
using CSharpScript.Game.LevelGamePlay.CountDown;
using CSharpScript.Game.LevelGamePlay.DigitalScreen;
using CSharpScript.Game.LevelGamePlay.DollGrabMachine.ShowCase;
using CSharpScript.Game.LevelGamePlay.DollGrabMachine.View;
using CSharpScript.Game.LevelGamePlay.FindSunSprite;
using CSharpScript.Game.LevelGamePlay.FishingQte;
using CSharpScript.Game.LevelGamePlay.FoxGamePlay;
using CSharpScript.Game.LevelGamePlay.GravityFlip;
using CSharpScript.Game.LevelGamePlay.Hourglass;
using CSharpScript.Game.LevelGamePlay.ItemInspect.View.Astrology;
using CSharpScript.Game.LevelGamePlay.LevelPickControl;
using CSharpScript.Game.LevelGamePlay.LifePoint;
using CSharpScript.Game.LevelGamePlay.MachineryFactory;
using CSharpScript.Game.LevelGamePlay.PianoGameplay;
using CSharpScript.Game.LevelGamePlay.ProjectPuzzle;
using CSharpScript.Game.LevelGamePlay.RollBlock.View;
using CSharpScript.Game.LevelGamePlay.SceneInspection;
using CSharpScript.Game.LevelGamePlay.SeekTrace.View;
using CSharpScript.Game.LevelGamePlay.SignalDeviceControl;
using CSharpScript.Game.LevelGamePlay.SundialControl;
using CSharpScript.Game.LevelGamePlay.TimeTrackControl;
using CSharpScript.Game.LevelGamePlay.TuningStand;
using CSharpScript.Game.LevelGamePlay.TurntableControl;
using CSharpScript.Game.LevelGameplay.SplineConstrainedDrag.View;
using CSharpScript.Game.Module.Activity;
using CSharpScript.Game.Module.Activity.ActivityContent.BossRush;
using CSharpScript.Game.Module.Activity.ActivityContent.Coop;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Backpack;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Rewards;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.SubView;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views;
using CSharpScript.Game.Module.Activity.ActivityContent.FeiXue;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;
using CSharpScript.Game.Module.Activity.ActivityContent.LineCross;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;
using CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;
using CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;
using CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Battle;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Main;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Monster;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Plot;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Settlement;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Shop;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.WeaponDecompose;
using CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;
using CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing;
using CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;
using CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View;
using CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;
using CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;
using CSharpScript.Game.Module.Activity.ActivityContent.Spring25;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Activity.ActivityContent.UniversalComponents;
using CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season;
using CSharpScript.Game.Module.Activity.View.InstanceEntrance;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.BattleUiSet.View;
using CSharpScript.Game.Module.Birthday.View;
using CSharpScript.Game.Module.BossPiling.View;
using CSharpScript.Game.Module.CiacconaGal;
using CSharpScript.Game.Module.Comic.View;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Common.InputView.View;
using CSharpScript.Game.Module.Cook.View;
using CSharpScript.Game.Module.Dango;
using CSharpScript.Game.Module.Dango.DangoAbyssGetDangoView;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.DreamLink;
using CSharpScript.Game.Module.FeedbackReward;
using CSharpScript.Game.Module.FirstPersonTurret.View;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Module.GameMainView.DangoBrawl;
using CSharpScript.Game.Module.GeneralLogicTree.View.CountDown;
using CSharpScript.Game.Module.GeneralLogicTree.View.PunishReport;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.GenericPrompt.View;
using CSharpScript.Game.Module.Giant;
using CSharpScript.Game.Module.HiddenBoss;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Inventory.Views;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Item.Views;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.JoinTeam.View;
using CSharpScript.Game.Module.Kurotato.View.Activity;
using CSharpScript.Game.Module.Kurotato.View.AttrSelect;
using CSharpScript.Game.Module.Kurotato.View.AttributeDetail;
using CSharpScript.Game.Module.Kurotato.View.BoxDrop;
using CSharpScript.Game.Module.Kurotato.View.EnemyDetailBook;
using CSharpScript.Game.Module.Kurotato.View.HandBook;
using CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect;
using CSharpScript.Game.Module.Kurotato.View.Overview;
using CSharpScript.Game.Module.Kurotato.View.Pause;
using CSharpScript.Game.Module.Kurotato.View.PopupDetail;
using CSharpScript.Game.Module.Kurotato.View.PopupItemDetail;
using CSharpScript.Game.Module.Kurotato.View.RoleSelect;
using CSharpScript.Game.Module.Kurotato.View.Settlement;
using CSharpScript.Game.Module.Kurotato.View.Shop;
using CSharpScript.Game.Module.Letter.View;
using CSharpScript.Game.Module.Login;
using CSharpScript.Game.Module.MailBind.Views;
using CSharpScript.Game.Module.Manufacture.Common;
using CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;
using CSharpScript.Game.Module.Manufacture.Compose.View;
using CSharpScript.Game.Module.Manufacture.Forging.View;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.Menu.KeySettingsView;
using CSharpScript.Game.Module.Menu.SubViews;
using CSharpScript.Game.Module.Menu.SubViews.BasicGraphicSetting;
using CSharpScript.Game.Module.Menu.SubViews.EyeProtect;
using CSharpScript.Game.Module.Menu.SubViews.FilterSetting;
using CSharpScript.Game.Module.MingSu.View;
using CSharpScript.Game.Module.Morale;
using CSharpScript.Game.Module.MusicalInstrument;
using CSharpScript.Game.Module.NetworkDetection;
using CSharpScript.Game.Module.PermanentRogue;
using CSharpScript.Game.Module.PhantomArena.Battle.View;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb;
using CSharpScript.Game.Module.PhantomArena.Battle.View.CoreCard;
using CSharpScript.Game.Module.PhantomArena.Battle.View.RoleCutIn;
using CSharpScript.Game.Module.PhantomArena.Battle.View.Start;
using CSharpScript.Game.Module.PhantomArena.Common.BadgeUnlock;
using CSharpScript.Game.Module.PhantomArena.Common.CardReward;
using CSharpScript.Game.Module.PhantomArena.Common.RoleUnlock;
using CSharpScript.Game.Module.PhantomArena.Prepare;
using CSharpScript.Game.Module.PhantomArena.Prepare.Collect;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder;
using CSharpScript.Game.Module.PhantomArena.Prepare.DeckDetail;
using CSharpScript.Game.Module.PhantomArena.Prepare.Entrance;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.Plot.PlotView;
using CSharpScript.Game.Module.QuestMultiLine.View;
using CSharpScript.Game.Module.QuickHack;
using CSharpScript.Game.Module.QuickHack.View;
using CSharpScript.Game.Module.RecallQuest.Views;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.Roguelike.View;
using CSharpScript.Game.Module.RoleLangCustomModel.View;
using CSharpScript.Game.Module.RoleMorph.View;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.RoleDevelopWorldDropEnoughTips;
using CSharpScript.Game.Module.RoleUi.RoleDevelop.View;
using CSharpScript.Game.Module.RoleUi.RoleFavor;
using CSharpScript.Game.Module.Roulette.View;
using CSharpScript.Game.Module.Sheriff.View;
using CSharpScript.Game.Module.Sheriff.View.Map;
using CSharpScript.Game.Module.Sheriff.View.Shop;
using CSharpScript.Game.Module.SlidingBlocks.View;
using CSharpScript.Game.Module.SolarSchool;
using CSharpScript.Game.Module.SolarSchool.View.VisualNovel;
using CSharpScript.Game.Module.SurvivorsRogue.RogueFlow.View;
using CSharpScript.Game.Module.TowerDefence;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Module.UidShow;
using CSharpScript.Game.Module.VillageInfr;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.RegionalTerminal.View;
using CSharpScript.Game.Module.WorldMap.SubViews;
using CSharpScript.Game.Module.WorldMap.SubViews.Popup;
using CSharpScript.Game.Module.WuwaGo.View;

namespace CSharpScript.Game.Ui;

internal static class UiViewFactory
{
	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static UiViewBase Create(UiViewInfo info)
	{
		return CreateById(info.Name, info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateById(string id, UiViewInfo info)
	{
		if (string.CompareOrdinal(id, "ActivityUnlockTipMapTravelView") <= 0)
		{
			return CreateRange0(id, info);
		}
		if (string.CompareOrdinal(id, "BabelTowerBuffView") <= 0)
		{
			return CreateRange1(id, info);
		}
		if (string.CompareOrdinal(id, "BeginnerCarnivalChoseRoleView") <= 0)
		{
			return CreateRange2(id, info);
		}
		if (string.CompareOrdinal(id, "BusinessTipsShopView") <= 0)
		{
			return CreateRange3(id, info);
		}
		if (string.CompareOrdinal(id, "CollectCardDetailView") <= 0)
		{
			return CreateRange4(id, info);
		}
		if (string.CompareOrdinal(id, "ConfirmBoxMiddleWithoutItemView") <= 0)
		{
			return CreateRange5(id, info);
		}
		if (string.CompareOrdinal(id, "DangoAbyssEntranceView") <= 0)
		{
			return CreateRange6(id, info);
		}
		if (string.CompareOrdinal(id, "DangoBrawlRoleHandBookView") <= 0)
		{
			return CreateRange7(id, info);
		}
		if (string.CompareOrdinal(id, "DigitalScreenB") <= 0)
		{
			return CreateRange8(id, info);
		}
		if (string.CompareOrdinal(id, "DropCatchChatPopView") <= 0)
		{
			return CreateRange9(id, info);
		}
		if (string.CompareOrdinal(id, "FightPhotoFocusView") <= 0)
		{
			return CreateRange10(id, info);
		}
		if (string.CompareOrdinal(id, "FlagChallengePauseView") <= 0)
		{
			return CreateRange11(id, info);
		}
		if (string.CompareOrdinal(id, "FloroRanchShopTipView") <= 0)
		{
			return CreateRange12(id, info);
		}
		if (string.CompareOrdinal(id, "FurnitureDesignView") <= 0)
		{
			return CreateRange13(id, info);
		}
		if (string.CompareOrdinal(id, "GuessJokerGamePlayView") <= 0)
		{
			return CreateRange14(id, info);
		}
		if (string.CompareOrdinal(id, "HonamiStoryQuestView") <= 0)
		{
			return CreateRange15(id, info);
		}
		if (string.CompareOrdinal(id, "InstanceDungeonFailView") <= 0)
		{
			return CreateRange16(id, info);
		}
		if (string.CompareOrdinal(id, "KurotatoLimitedTimeRewardView") <= 0)
		{
			return CreateRange17(id, info);
		}
		if (string.CompareOrdinal(id, "LoginServerView") <= 0)
		{
			return CreateRange18(id, info);
		}
		if (string.CompareOrdinal(id, "MapRogueEventStartView") <= 0)
		{
			return CreateRange19(id, info);
		}
		if (string.CompareOrdinal(id, "MoonChasingHandbookView") <= 0)
		{
			return CreateRange20(id, info);
		}
		if (string.CompareOrdinal(id, "MotorFightRankDetailView") <= 0)
		{
			return CreateRange21(id, info);
		}
		if (string.CompareOrdinal(id, "MotorcycleRailMoveView") <= 0)
		{
			return CreateRange22(id, info);
		}
		if (string.CompareOrdinal(id, "NounHandBookView") <= 0)
		{
			return CreateRange23(id, info);
		}
		if (string.CompareOrdinal(id, "PhantomArenaBattleResultViewNew") <= 0)
		{
			return CreateRange24(id, info);
		}
		if (string.CompareOrdinal(id, "PhantomManageConfigRenameInputView") <= 0)
		{
			return CreateRange25(id, info);
		}
		if (string.CompareOrdinal(id, "PinballFailureTipsView") <= 0)
		{
			return CreateRange26(id, info);
		}
		if (string.CompareOrdinal(id, "PlotLogoView") <= 0)
		{
			return CreateRange27(id, info);
		}
		if (string.CompareOrdinal(id, "QuestRewardView") <= 0)
		{
			return CreateRange28(id, info);
		}
		if (string.CompareOrdinal(id, "RealmBetweenMainView") <= 0)
		{
			return CreateRange29(id, info);
		}
		if (string.CompareOrdinal(id, "RhythmShipSettlementView") <= 0)
		{
			return CreateRange30(id, info);
		}
		if (string.CompareOrdinal(id, "RogueInfoView") <= 0)
		{
			return CreateRange31(id, info);
		}
		if (string.CompareOrdinal(id, "RoguelikeSettleView") <= 0)
		{
			return CreateRange32(id, info);
		}
		if (string.CompareOrdinal(id, "RoleNewJoinView") <= 0)
		{
			return CreateRange33(id, info);
		}
		if (string.CompareOrdinal(id, "RoleTowerWaveView") <= 0)
		{
			return CreateRange34(id, info);
		}
		if (string.CompareOrdinal(id, "SdkPayProductInformationView") <= 0)
		{
			return CreateRange35(id, info);
		}
		if (string.CompareOrdinal(id, "ShipTowerReviewView") <= 0)
		{
			return CreateRange36(id, info);
		}
		if (string.CompareOrdinal(id, "SolarSchoolExamView") <= 0)
		{
			return CreateRange37(id, info);
		}
		if (string.CompareOrdinal(id, "SolarSchoolVolumeView") <= 0)
		{
			return CreateRange38(id, info);
		}
		if (string.CompareOrdinal(id, "SubPackageDownLoadView") <= 0)
		{
			return CreateRange39(id, info);
		}
		if (string.CompareOrdinal(id, "TetrisGameView") <= 0)
		{
			return CreateRange40(id, info);
		}
		if (string.CompareOrdinal(id, "TowerDefenseRankViewV2") <= 0)
		{
			return CreateRange41(id, info);
		}
		if (string.CompareOrdinal(id, "TrapDefenseFixedRewardView") <= 0)
		{
			return CreateRange42(id, info);
		}
		if (string.CompareOrdinal(id, "VisionAssembleInputView") <= 0)
		{
			return CreateRange43(id, info);
		}
		if (string.CompareOrdinal(id, "WeeklyRogueEnvironmentTips") <= 0)
		{
			return CreateRange44(id, info);
		}
		if (string.CompareOrdinal(id, "WheelTowerRoundTipsView") <= 0)
		{
			return CreateRange45(id, info);
		}
		if (string.CompareOrdinal(id, "YouHuQteView") <= 0)
		{
			return CreateRange46(id, info);
		}
		throw new InvalidOperationException("Unknown UI factory id: " + id);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange0(string id, UiViewInfo info)
	{
		return id switch
		{
			"AccessPathPcView" => CreateLeaf118(info), 
			"AchievementCompleteTipsView" => CreateLeaf340(info), 
			"AchievementDetailView" => CreateLeaf339(info), 
			"AchievementFinishView" => CreateLeaf341(info), 
			"AchievementMainView" => CreateLeaf338(info), 
			"AchievementRewardItemView" => CreateLeaf52(info), 
			"AcquireView" => CreateLeaf219(info), 
			"ActivityConditionView" => CreateLeaf381(info), 
			"ActivityFunPlayView" => CreateLeaf880(info), 
			"ActivityGamePlayPlotView" => CreateLeaf1006(info), 
			"ActivityInstanceEntranceView" => CreateLeaf422(info), 
			"ActivityNewPlayerSupportRewardView" => CreateLeaf1109(info), 
			"ActivityNewPlayerSupportStartupView" => CreateLeaf1110(info), 
			"ActivityNewPlayerSupportTrialRoleView" => CreateLeaf1108(info), 
			"ActivityPreWarmMainView" => CreateLeaf997(info), 
			"ActivityRecommendView" => CreateLeaf547(info), 
			"ActivityRegressMainView" => CreateLeaf546(info), 
			"ActivityRegressNewVersionMainView" => CreateLeaf914(info), 
			"ActivityRegressQuestionnaireView" => CreateLeaf548(info), 
			"ActivityRegressStartupView" => CreateLeaf545(info), 
			"ActivityRegressTaskMainView" => CreateLeaf549(info), 
			"ActivityRewardPopUpView" => CreateLeaf370(info), 
			"ActivityRunFailView" => CreateLeaf375(info), 
			"ActivityRunSuccessView" => CreateLeaf374(info), 
			"ActivityRunView" => CreateLeaf373(info), 
			"ActivityTagInfoHelpView" => CreateLeaf1058(info), 
			"ActivityTurntableRewardView" => CreateLeaf378(info), 
			"ActivityUnlockTipBlackCoastView" => CreateLeaf531(info), 
			"ActivityUnlockTipCatapultStoryView" => CreateLeaf416(info), 
			"ActivityUnlockTipDangoBrawlView" => CreateLeaf416(info), 
			"ActivityUnlockTipDreamLinkView" => CreateLeaf416(info), 
			"ActivityUnlockTipMapTravelView" => CreateLeaf416(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange1(string id, UiViewInfo info)
	{
		return id switch
		{
			"ActivityUnlockTipMoonChasingView" => CreateLeaf507(info), 
			"ActivityUnlockTipRealmBetweenView" => CreateLeaf416(info), 
			"ActivityUnlockTipRoadBookView" => CreateLeaf416(info), 
			"ActivityUnlockTipSevenHillsView" => CreateLeaf828(info), 
			"ActivityUnlockTipView" => CreateLeaf694(info), 
			"AdamSmasherChallengeFailView" => CreateLeaf1226(info), 
			"AdamSmasherFormationView" => CreateLeaf1225(info), 
			"AdamSmasherSelectView" => CreateLeaf1224(info), 
			"AdditionalTasksFloatTips" => CreateLeaf258(info), 
			"AdmissionStudentCardView" => CreateLeaf76(info), 
			"AdvanceNoticeRootView" => CreateLeaf998(info), 
			"AdventureGuideView" => CreateLeaf218(info), 
			"AdviceCreateView" => CreateLeaf300(info), 
			"AdviceExpressionView" => CreateLeaf305(info), 
			"AdviceInfoView" => CreateLeaf306(info), 
			"AdviceMutiSentenceSelectView" => CreateLeaf303(info), 
			"AdviceSortWordView" => CreateLeaf302(info), 
			"AdviceView" => CreateLeaf301(info), 
			"AdviceWordView" => CreateLeaf304(info), 
			"AnchorGameplayView" => CreateLeaf876(info), 
			"AnimalHandBookView" => CreateLeaf311(info), 
			"AnimatedScreenTextView" => CreateLeaf1436(info), 
			"AreaView" => CreateLeaf16(info), 
			"ArtemisActivityCertificationView" => CreateLeaf1056(info), 
			"ArtemisActivityRoleChatView" => CreateLeaf1055(info), 
			"ArtemisQteView" => CreateLeaf1057(info), 
			"AstrologyItemInspectView" => CreateLeaf873(info), 
			"AttributeView" => CreateLeaf230(info), 
			"AvignonActivityMainView" => CreateLeaf692(info), 
			"AvignonStageTaskView" => CreateLeaf693(info), 
			"BabelTowerBuffSelectView" => CreateLeaf670(info), 
			"BabelTowerBuffView" => CreateLeaf674(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange2(string id, UiViewInfo info)
	{
		return id switch
		{
			"BabelTowerDeTermSelectView" => CreateLeaf668(info), 
			"BabelTowerDeTermSelectViewNew" => CreateLeaf679(info), 
			"BabelTowerHardLevelChoseView" => CreateLeaf667(info), 
			"BabelTowerHardLevelInfoView" => CreateLeaf678(info), 
			"BabelTowerHardLevelInfoViewNew" => CreateLeaf680(info), 
			"BabelTowerItemInfoView" => CreateLeaf672(info), 
			"BabelTowerLevelInfoView" => CreateLeaf669(info), 
			"BabelTowerMainView" => CreateLeaf665(info), 
			"BabelTowerNewLevelTipsView" => CreateLeaf677(info), 
			"BabelTowerNormalLevelChoseView" => CreateLeaf666(info), 
			"BabelTowerQuestView" => CreateLeaf671(info), 
			"BabelTowerRankView" => CreateLeaf681(info), 
			"BabelTowerResetView" => CreateLeaf673(info), 
			"BabelTowerReviveView" => CreateLeaf676(info), 
			"BabelTowerSettlementView" => CreateLeaf675(info), 
			"BasicGraphicSettingView" => CreateLeaf690(info), 
			"BattleFloatTipsView" => CreateLeaf462(info), 
			"BattleLinkView" => CreateLeaf554(info), 
			"BattlePassBuyLevelView" => CreateLeaf277(info), 
			"BattlePassExtraRewardView" => CreateLeaf387(info), 
			"BattlePassFirstOpenView" => CreateLeaf281(info), 
			"BattlePassMainView" => CreateLeaf276(info), 
			"BattlePassPayView" => CreateLeaf278(info), 
			"BattlePassUnlockView" => CreateLeaf279(info), 
			"BattlePassUpLevelView" => CreateLeaf280(info), 
			"BattleQuickHackView" => CreateLeaf1259(info), 
			"BattleSequenceQteView" => CreateLeaf153(info), 
			"BattleTeam2DView" => CreateLeaf37(info), 
			"BattleUiSetView" => CreateLeaf336(info), 
			"BattleView" => CreateLeaf0(info), 
			"BcView" => CreateLeaf17(info), 
			"BeginnerCarnivalChoseRoleView" => CreateLeaf827(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange3(string id, UiViewInfo info)
	{
		return id switch
		{
			"BeginnerCarnivalMainView" => CreateLeaf824(info), 
			"BeginnerCarnivalRoleTaskView" => CreateLeaf825(info), 
			"BeginnerCarnivalTaskView" => CreateLeaf826(info), 
			"BeginnerCarnivalUnlockTipView" => CreateLeaf416(info), 
			"BigStuffedDollView" => CreateLeaf564(info), 
			"BirthdayLetterView" => CreateLeaf746(info), 
			"BirthdayRoleSelectView" => CreateLeaf744(info), 
			"BirthdaySelectConfirmView" => CreateLeaf745(info), 
			"BlackCatWarningTips" => CreateLeaf553(info), 
			"BlackCoastActivityMainView" => CreateLeaf529(info), 
			"BlackCoastActivityTaskView" => CreateLeaf530(info), 
			"BlackScreenTextView" => CreateLeaf912(info), 
			"BossPilingBuffView" => CreateLeaf1234(info), 
			"BossPilingKeyBuffFloatView" => CreateLeaf1238(info), 
			"BossPilingLevelDescView" => CreateLeaf1235(info), 
			"BossPilingLevelView" => CreateLeaf1233(info), 
			"BossPilingMainView" => CreateLeaf1232(info), 
			"BossPilingNewBuffTipsView" => CreateLeaf1239(info), 
			"BossPilingSettleView" => CreateLeaf1237(info), 
			"BossPilingTaskView" => CreateLeaf1236(info), 
			"BossRushBuffInGameView" => CreateLeaf377(info), 
			"BossRushMainView" => CreateLeaf376(info), 
			"BrightnessView" => CreateLeaf296(info), 
			"BuildingLevelUpView" => CreateLeaf510(info), 
			"BuildingTipsInfoView" => CreateLeaf509(info), 
			"BusinessHelperView" => CreateLeaf519(info), 
			"BusinessMainView" => CreateLeaf512(info), 
			"BusinessTipsBurstView" => CreateLeaf515(info), 
			"BusinessTipsFinishView" => CreateLeaf517(info), 
			"BusinessTipsPopularityUpView" => CreateLeaf518(info), 
			"BusinessTipsResultView" => CreateLeaf516(info), 
			"BusinessTipsShopView" => CreateLeaf514(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange4(string id, UiViewInfo info)
	{
		return id switch
		{
			"BusinessTipsTravelView" => CreateLeaf513(info), 
			"CalabashRootView" => CreateLeaf432(info), 
			"CalabashUnlockItemView" => CreateLeaf335(info), 
			"CalabashUpgradeSuccessView" => CreateLeaf196(info), 
			"CaptureCollectView" => CreateLeaf330(info), 
			"CdKeyInputView" => CreateLeaf438(info), 
			"ChallengeAchieveFloatTips" => CreateLeaf254(info), 
			"ChallengeFailedFloatTips" => CreateLeaf257(info), 
			"ChallengeSuccessFloatTips" => CreateLeaf256(info), 
			"ChallengeWantedAchieveFloatTips" => CreateLeaf255(info), 
			"ChangeActionTipsView" => CreateLeaf489(info), 
			"ChangeModeTipsView" => CreateLeaf490(info), 
			"ChapterA" => CreateLeaf268(info), 
			"ChapterBattleDeclarationTipsRed" => CreateLeaf269(info), 
			"ChapterBattleDeclarationTipsWhite" => CreateLeaf269(info), 
			"ChapterEndFloatTips" => CreateLeaf268(info), 
			"ChapterStartFloatTips" => CreateLeaf268(info), 
			"ChatExpressionView" => CreateLeaf177(info), 
			"ChatOption" => CreateLeaf176(info), 
			"ChatPopView" => CreateLeaf1162(info), 
			"ChatView" => CreateLeaf174(info), 
			"CheckInteractionView" => CreateLeaf559(info), 
			"ChineseZitherView" => CreateLeaf1319(info), 
			"ChipHandBookView" => CreateLeaf312(info), 
			"CiacconaActivityRewardView" => CreateLeaf740(info), 
			"CiacconaGalChapterEntryView" => CreateLeaf739(info), 
			"CiacconaGalChapterView" => CreateLeaf737(info), 
			"CiacconaGalEndingDetailView" => CreateLeaf741(info), 
			"CiacconaGalEndingView" => CreateLeaf738(info), 
			"CiacconaGalView" => CreateLeaf736(info), 
			"CipherView" => CreateLeaf53(info), 
			"CollectCardDetailView" => CreateLeaf766(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange5(string id, UiViewInfo info)
	{
		return id switch
		{
			"CollectItemView" => CreateLeaf497(info), 
			"ComboTeachingFloatTips" => CreateLeaf271(info), 
			"ComboTeachingView" => CreateLeaf350(info), 
			"CommonActivityView" => CreateLeaf367(info), 
			"CommonComicView" => CreateLeaf1223(info), 
			"CommonConditionView" => CreateLeaf382(info), 
			"CommonExchangeView" => CreateLeaf189(info), 
			"CommonGameMainView" => CreateLeaf869(info), 
			"CommonItemSelectViewLeft" => CreateLeaf427(info), 
			"CommonItemSelectViewRight" => CreateLeaf427(info), 
			"CommonKeySettingView" => CreateLeaf156(info), 
			"CommonModifyNameInputView" => CreateLeaf436(info), 
			"CommonMultiInputView" => CreateLeaf437(info), 
			"CommonQteContinuousClickView" => CreateLeaf364(info), 
			"CommonQteLongPressView" => CreateLeaf365(info), 
			"CommonQteNoIconLongPressView" => CreateLeaf366(info), 
			"CommonQteNoIconView" => CreateLeaf363(info), 
			"CommonQteView" => CreateLeaf362(info), 
			"CommonQuickHackView" => CreateLeaf1258(info), 
			"CommonRewardView" => CreateLeaf383(info), 
			"CommonSelectResultView" => CreateLeaf406(info), 
			"CommonSelectView" => CreateLeaf405(info), 
			"CommonSingleInputView" => CreateLeaf435(info), 
			"CommonSuccessView" => CreateLeaf161(info), 
			"CommonTouchUiEditView" => CreateLeaf337(info), 
			"CommunicateView" => CreateLeaf423(info), 
			"ComposeCarryOnView" => CreateLeaf595(info), 
			"ComposeLevelView" => CreateLeaf288(info), 
			"ComposeRootView" => CreateLeaf287(info), 
			"CompositeRewardView" => CreateLeaf388(info), 
			"ConfirmBoxMiddleView" => CreateLeaf120(info), 
			"ConfirmBoxMiddleWithoutItemView" => CreateLeaf120(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange6(string id, UiViewInfo info)
	{
		return id switch
		{
			"ConfirmBoxView" => CreateLeaf120(info), 
			"CookLevelView" => CreateLeaf283(info), 
			"CookMechanismRootView" => CreateLeaf282(info), 
			"CookPopFixView" => CreateLeaf285(info), 
			"CookPopView" => CreateLeaf285(info), 
			"CookRoleView" => CreateLeaf284(info), 
			"CookRootView" => CreateLeaf282(info), 
			"CookSchoolMechanismRootView" => CreateLeaf282(info), 
			"CookSuccessView" => CreateLeaf286(info), 
			"CoopEntranceView" => CreateLeaf1068(info), 
			"CoopPhotoPreviewView" => CreateLeaf1070(info), 
			"CoopRoleSelectView" => CreateLeaf1067(info), 
			"CoopSpRewardView" => CreateLeaf1069(info), 
			"CoopUpGrateView" => CreateLeaf1071(info), 
			"CorniceMeetingMainView" => CreateLeaf385(info), 
			"CorniceMeetingSettleView" => CreateLeaf348(info), 
			"CountDownChallenge" => CreateLeaf263(info), 
			"CountDownFloatTips" => CreateLeaf260(info), 
			"CreateCharacterView" => CreateLeaf80(info), 
			"CsQuestLockPreview" => CreateLeaf485(info), 
			"CumulativeShopTaskView" => CreateLeaf743(info), 
			"CyberPunkTaskView" => CreateLeaf1228(info), 
			"CyberPunkTrialRoleView" => CreateLeaf1227(info), 
			"CyberpunkConfirmBoxView" => CreateLeaf1229(info), 
			"CyberpunkCountDownView" => CreateLeaf1250(info), 
			"CyberpunkLoadingView" => CreateLeaf1230(info), 
			"DailyTaskEndTips" => CreateLeaf272(info), 
			"DangoAbyssActivityOpen" => CreateLeaf711(info), 
			"DangoAbyssAttributeDetailView" => CreateLeaf231(info), 
			"DangoAbyssCommonRewardActivityView" => CreateLeaf708(info), 
			"DangoAbyssCommonRewardView" => CreateLeaf708(info), 
			"DangoAbyssEntranceView" => CreateLeaf696(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange7(string id, UiViewInfo info)
	{
		return id switch
		{
			"DangoAbyssGetDangoView" => CreateLeaf710(info), 
			"DangoAbyssInfoView" => CreateLeaf706(info), 
			"DangoAbyssInsSelectView" => CreateLeaf695(info), 
			"DangoAbyssLevelUpView" => CreateLeaf698(info), 
			"DangoAbyssNpcTips" => CreateLeaf712(info), 
			"DangoAbyssPluginEquipView" => CreateLeaf699(info), 
			"DangoAbyssPluginRecoveryResultView" => CreateLeaf702(info), 
			"DangoAbyssPluginRecoveryView" => CreateLeaf701(info), 
			"DangoAbyssRankView" => CreateLeaf703(info), 
			"DangoAbyssRootView" => CreateLeaf697(info), 
			"DangoAbyssSelectDangoView" => CreateLeaf700(info), 
			"DangoAbyssShopView" => CreateLeaf709(info), 
			"DangoAbyssTimeLimitRewardActivityView" => CreateLeaf707(info), 
			"DangoAbyssTimeLimitRewardView" => CreateLeaf707(info), 
			"DangoAbyssWorldLoadingView" => CreateLeaf705(info), 
			"DangoAbyssWorldView" => CreateLeaf704(info), 
			"DangoBrawlBackpackShopRateView" => CreateLeaf1360(info), 
			"DangoBrawlBackpackView" => CreateLeaf1359(info), 
			"DangoBrawlBuffDetailView" => CreateLeaf1378(info), 
			"DangoBrawlChooseCardView" => CreateLeaf1377(info), 
			"DangoBrawlCombineView" => CreateLeaf1369(info), 
			"DangoBrawlConfirmBoxView" => CreateLeaf1381(info), 
			"DangoBrawlFailureSettleView" => CreateLeaf1374(info), 
			"DangoBrawlHandBookFilterView" => CreateLeaf1368(info), 
			"DangoBrawlHandBookView" => CreateLeaf1367(info), 
			"DangoBrawlLevelDetailView" => CreateLeaf1363(info), 
			"DangoBrawlLevelView" => CreateLeaf1362(info), 
			"DangoBrawlLoadingView" => CreateLeaf1371(info), 
			"DangoBrawlMainView" => CreateLeaf1361(info), 
			"DangoBrawlPauseView" => CreateLeaf1370(info), 
			"DangoBrawlRewardsView" => CreateLeaf1372(info), 
			"DangoBrawlRoleHandBookView" => CreateLeaf1366(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange8(string id, UiViewInfo info)
	{
		return id switch
		{
			"DangoBrawlRoleUnlockView" => CreateLeaf1365(info), 
			"DangoBrawlRoleView" => CreateLeaf1364(info), 
			"DangoBrawlRoundFailureSettleView" => CreateLeaf1375(info), 
			"DangoBrawlRoundSuccessSettleView" => CreateLeaf1375(info), 
			"DangoBrawlSettleRoleBagDetailView" => CreateLeaf1376(info), 
			"DangoBrawlShopExchangePopView" => CreateLeaf1380(info), 
			"DangoBrawlShopStateTips" => CreateLeaf1382(info), 
			"DangoBrawlShopView" => CreateLeaf1379(info), 
			"DangoBrawlSuccessSettleView" => CreateLeaf1373(info), 
			"DangoMonopolyBuffActiveView" => CreateLeaf660(info), 
			"DangoMonopolyMainView" => CreateLeaf656(info), 
			"DangoMonopolyResultView" => CreateLeaf659(info), 
			"DangoMonopolyRollDiceView" => CreateLeaf663(info), 
			"DangoMonopolyRoundBuffShowView" => CreateLeaf661(info), 
			"DangoMonopolyRoundShowView" => CreateLeaf658(info), 
			"DangoMonopolyTaskView" => CreateLeaf657(info), 
			"DangoMonopolyTipsView" => CreateLeaf662(info), 
			"DangoMonopolyTransitionView" => CreateLeaf664(info), 
			"DarkCoastDeliveryLevelUpView" => CreateLeaf499(info), 
			"DarkCoastDeliveryMainView" => CreateLeaf498(info), 
			"DeadEyeFloaterShooterView" => CreateLeaf995(info), 
			"DeadEyeJumpRampView" => CreateLeaf994(info), 
			"DeckBuilderCardDeleteView" => CreateLeaf761(info), 
			"DeckBuilderCardInfoView" => CreateLeaf759(info), 
			"DeckBuilderQuicklyBuildView" => CreateLeaf773(info), 
			"DeckRenameInputView" => CreateLeaf772(info), 
			"DelegateCompletionFloatTips" => CreateLeaf259(info), 
			"DestroyPreviewView" => CreateLeaf44(info), 
			"DeviceInfoView" => CreateLeaf1115(info), 
			"DifficultUnlockTipView" => CreateLeaf481(info), 
			"DigitalScreenA" => CreateLeaf550(info), 
			"DigitalScreenB" => CreateLeaf551(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange9(string id, UiViewInfo info)
	{
		return id switch
		{
			"DirectTrainDetailView" => CreateLeaf369(info), 
			"DirectTrainProView" => CreateLeaf368(info), 
			"DockyardCageView" => CreateLeaf572(info), 
			"DockyardInteractFinishTipsView" => CreateLeaf581(info), 
			"DockyardInteractView" => CreateLeaf574(info), 
			"DockyardShopMainView" => CreateLeaf573(info), 
			"DockyardView" => CreateLeaf571(info), 
			"DockyardWareHouseView" => CreateLeaf572(info), 
			"DollGrabDeliveryView" => CreateLeaf1278(info), 
			"DollGrabEndlessStartView" => CreateLeaf1279(info), 
			"DollGrabFloatCountDownView" => CreateLeaf1273(info), 
			"DollGrabMachineCountDownView" => CreateLeaf1272(info), 
			"DollGrabMachineGetAllView" => CreateLeaf1274(info), 
			"DollGrabMachineHelpInfoView" => CreateLeaf1277(info), 
			"DollGrabMachinePauseView" => CreateLeaf1276(info), 
			"DollGrabMachineSeltView" => CreateLeaf1275(info), 
			"DollGrabMachineTimeUpView" => CreateLeaf1274(info), 
			"DollGrabMachineView" => CreateLeaf1269(info), 
			"DollGrabShowcaseFocusView" => CreateLeaf1271(info), 
			"DollGrabShowcaseInspectView" => CreateLeaf1270(info), 
			"DrawMainView" => CreateLeaf195(info), 
			"DreamLinkDungeonView" => CreateLeaf410(info), 
			"DreamLinkMainView" => CreateLeaf411(info), 
			"DreamLinkRewardViewEnergy" => CreateLeaf414(info), 
			"DreamLinkRewardViewLimit" => CreateLeaf415(info), 
			"DreamLinkWhiteCatSettleView" => CreateLeaf418(info), 
			"DreamLinkWhiteCatView" => CreateLeaf412(info), 
			"DreamLinkWorldRunView" => CreateLeaf413(info), 
			"DrinksGameplayView" => CreateLeaf1004(info), 
			"DrinksSelectRoleView" => CreateLeaf1003(info), 
			"DrinksShowView" => CreateLeaf1005(info), 
			"DropCatchChatPopView" => CreateLeaf1162(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange10(string id, UiViewInfo info)
	{
		return id switch
		{
			"DropCatchDropItemDetailView" => CreateLeaf1165(info), 
			"DropCatchGameplayPauseView" => CreateLeaf1167(info), 
			"DropCatchGameplayResultView" => CreateLeaf1168(info), 
			"DropCatchGameplayView" => CreateLeaf1166(info), 
			"DropCatchLevelSelectView" => CreateLeaf1163(info), 
			"DropCatchRoleDetailView" => CreateLeaf1164(info), 
			"DropCatchStartGameView" => CreateLeaf1169(info), 
			"DungeonAutoExitFloatTips" => CreateLeaf267(info), 
			"DungeonClearanceFloatTips" => CreateLeaf266(info), 
			"EncircleLevelDetailView" => CreateLeaf1019(info), 
			"EncirclePlayView" => CreateLeaf1017(info), 
			"EncircleResultView" => CreateLeaf1020(info), 
			"EncircleSelectLevelView" => CreateLeaf1018(info), 
			"EquipBuffItemDetailView" => CreateLeaf917(info), 
			"EventConditionFloatTips" => CreateLeaf253(info), 
			"ExchangePopView" => CreateLeaf213(info), 
			"ExploreDetailView" => CreateLeaf473(info), 
			"ExploreLevelPreviewView" => CreateLeaf479(info), 
			"ExploreLevelRewardView" => CreateLeaf386(info), 
			"ExploreLevelView" => CreateLeaf478(info), 
			"ExploreMissionView" => CreateLeaf543(info), 
			"ExploreProgressView" => CreateLeaf342(info), 
			"ExploreRewardView" => CreateLeaf417(info), 
			"EyeProtectView" => CreateLeaf975(info), 
			"FadeLoadingView" => CreateLeaf66(info), 
			"FarmGoldInstanceEntranceView" => CreateLeaf1358(info), 
			"FeedbackRewardMainView" => CreateLeaf1127(info), 
			"FeedbackRewardStartView" => CreateLeaf1128(info), 
			"FeiXuePreheatMainView" => CreateLeaf1152(info), 
			"FeiXuePreheatRewardView" => CreateLeaf1151(info), 
			"FightPhotoEventTipView" => CreateLeaf326(info), 
			"FightPhotoFocusView" => CreateLeaf327(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange11(string id, UiViewInfo info)
	{
		return id switch
		{
			"FightPhotoLoadingView" => CreateLeaf328(info), 
			"FightPhotoMainView" => CreateLeaf322(info), 
			"FightPhotoResultView" => CreateLeaf324(info), 
			"FightPhotoRewardView" => CreateLeaf323(info), 
			"FightPhotoSaveView" => CreateLeaf329(info), 
			"FightPhotoUnlockTipView" => CreateLeaf325(info), 
			"FightPhotographView" => CreateLeaf321(info), 
			"FilterSettingView" => CreateLeaf823(info), 
			"FilterView" => CreateLeaf424(info), 
			"FindSunSpiritView" => CreateLeaf1147(info), 
			"FirstPersonTurretView" => CreateLeaf1321(info), 
			"FishingActivityUnlockView" => CreateLeaf416(info), 
			"FishingDockView" => CreateLeaf575(info), 
			"FishingHandBookRewardView" => CreateLeaf588(info), 
			"FishingHandBookView" => CreateLeaf586(info), 
			"FishingLevelUpTips" => CreateLeaf583(info), 
			"FishingLevelUpView" => CreateLeaf591(info), 
			"FishingLoadingView" => CreateLeaf589(info), 
			"FishingQtePauseView" => CreateLeaf579(info), 
			"FishingQteSuccessView" => CreateLeaf580(info), 
			"FishingQteView" => CreateLeaf578(info), 
			"FishingQuestView" => CreateLeaf585(info), 
			"FishingTechLevelUpSuccessView" => CreateLeaf590(info), 
			"FishingTechRootView" => CreateLeaf582(info), 
			"FishingTimeLimitView" => CreateLeaf587(info), 
			"FishingWarningTips" => CreateLeaf584(info), 
			"FlagChallengeAreaDetailView" => CreateLeaf1178(info), 
			"FlagChallengeBuffActiveTips" => CreateLeaf1179(info), 
			"FlagChallengeBuffView" => CreateLeaf1172(info), 
			"FlagChallengeMainView" => CreateLeaf1177(info), 
			"FlagChallengeOccupiedSuccessView" => CreateLeaf1173(info), 
			"FlagChallengePauseView" => CreateLeaf1176(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange12(string id, UiViewInfo info)
	{
		return id switch
		{
			"FlagChallengePrompt" => CreateLeaf1180(info), 
			"FlagChallengeReviveView" => CreateLeaf1175(info), 
			"FlagChallengeRewardView" => CreateLeaf1170(info), 
			"FlagChallengeSelectRoleView" => CreateLeaf1171(info), 
			"FlagChallengeSettleView" => CreateLeaf1174(info), 
			"FloroRanchCardGroupSelectView" => CreateLeaf833(info), 
			"FloroRanchCardSelectView" => CreateLeaf832(info), 
			"FloroRanchComicView" => CreateLeaf857(info), 
			"FloroRanchComicView2" => CreateLeaf857(info), 
			"FloroRanchComicView3" => CreateLeaf857(info), 
			"FloroRanchComicView4" => CreateLeaf857(info), 
			"FloroRanchCommonTipsView" => CreateLeaf836(info), 
			"FloroRanchConfirmBoxView" => CreateLeaf853(info), 
			"FloroRanchDungeonEndlessSettleView" => CreateLeaf842(info), 
			"FloroRanchDungeonFailSettleView" => CreateLeaf840(info), 
			"FloroRanchDungeonSelectView" => CreateLeaf837(info), 
			"FloroRanchDungeonSuccessSettleView" => CreateLeaf841(info), 
			"FloroRanchGamePlayExplainView" => CreateLeaf838(info), 
			"FloroRanchGamePlayView" => CreateLeaf839(info), 
			"FloroRanchHandBookView" => CreateLeaf843(info), 
			"FloroRanchHelpView" => CreateLeaf856(info), 
			"FloroRanchIncomeDetailView" => CreateLeaf852(info), 
			"FloroRanchLimitRewardView" => CreateLeaf844(info), 
			"FloroRanchMainView" => CreateLeaf831(info), 
			"FloroRanchPauseView" => CreateLeaf854(info), 
			"FloroRanchPermanentRewardView" => CreateLeaf845(info), 
			"FloroRanchPhaseSettleView" => CreateLeaf835(info), 
			"FloroRanchPhaseTargetView" => CreateLeaf834(info), 
			"FloroRanchRaceSelectView" => CreateLeaf846(info), 
			"FloroRanchRandomEventView" => CreateLeaf847(info), 
			"FloroRanchRecommendTipView" => CreateLeaf860(info), 
			"FloroRanchShopTipView" => CreateLeaf849(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange13(string id, UiViewInfo info)
	{
		return id switch
		{
			"FloroRanchShopView" => CreateLeaf848(info), 
			"FloroRanchSkillTipView" => CreateLeaf855(info), 
			"FloroRanchSkillView" => CreateLeaf850(info), 
			"FloroRanchTechnologyView" => CreateLeaf851(info), 
			"FloroRanchTermExplanationCenterView" => CreateLeaf742(info), 
			"FloroRanchTermExplanationSideView" => CreateLeaf742(info), 
			"FloroRanchUnlockTipView" => CreateLeaf858(info), 
			"FloroRanchWeeklyMainView" => CreateLeaf859(info), 
			"FlowChapterEndTips" => CreateLeaf268(info), 
			"FlowChapterStartTips" => CreateLeaf268(info), 
			"FlySettlementView" => CreateLeaf565(info), 
			"FlySkinBuyDetailView" => CreateLeaf570(info), 
			"FlySkinObtainView" => CreateLeaf567(info), 
			"FlySkinShowView" => CreateLeaf915(info), 
			"ForgingRootView" => CreateLeaf290(info), 
			"Formation2DView" => CreateLeaf35(info), 
			"Formation3DView" => CreateLeaf36(info), 
			"FormationEditView" => CreateLeaf38(info), 
			"FoxFailureTipsView" => CreateLeaf93(info), 
			"FragmentedCluesView" => CreateLeaf469(info), 
			"FreeRunningQteView" => CreateLeaf361(info), 
			"FriendApplyView" => CreateLeaf170(info), 
			"FriendBlackListView" => CreateLeaf169(info), 
			"FriendMultipleApplyView" => CreateLeaf171(info), 
			"FriendProcessView" => CreateLeaf166(info), 
			"FriendSearchView" => CreateLeaf168(info), 
			"FriendView" => CreateLeaf165(info), 
			"FrozenQteView" => CreateLeaf357(info), 
			"FunctionOpenView" => CreateLeaf239(info), 
			"FunctionView" => CreateLeaf33(info), 
			"FurnitureAreaSelectView" => CreateLeaf1076(info), 
			"FurnitureDesignView" => CreateLeaf1072(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange14(string id, UiViewInfo info)
	{
		return id switch
		{
			"FurnitureGetWayView" => CreateLeaf1075(info), 
			"FurnitureHandBookView" => CreateLeaf1074(info), 
			"FurniturePresetView" => CreateLeaf1073(info), 
			"FurnitureShopView" => CreateLeaf1077(info), 
			"GachaAccumulateBonusView" => CreateLeaf1245(info), 
			"GachaMainView" => CreateLeaf190(info), 
			"GachaPoolDetailView" => CreateLeaf194(info), 
			"GachaResultView" => CreateLeaf191(info), 
			"GachaScanView" => CreateLeaf192(info), 
			"GachaSelectionView" => CreateLeaf193(info), 
			"GameplayEnterView" => CreateLeaf114(info), 
			"GameplayExchangePopView" => CreateLeaf214(info), 
			"GameplayFirstPassView" => CreateLeaf115(info), 
			"GenericPromptView" => CreateLeaf150(info), 
			"GeographyHandBookView" => CreateLeaf315(info), 
			"GiantSystemCollectView" => CreateLeaf1355(info), 
			"GiantSystemMainView" => CreateLeaf1356(info), 
			"GiantSystemQuestView" => CreateLeaf1357(info), 
			"GiftPackageDetailsView" => CreateLeaf188(info), 
			"GolemHackingGameTipsPopView" => CreateLeaf1241(info), 
			"GolemHackingGameView" => CreateLeaf1240(info), 
			"GolemHackingLevelDetailView" => CreateLeaf1244(info), 
			"GolemHackingLevelMainView" => CreateLeaf1243(info), 
			"GolemHackingResultPop" => CreateLeaf1242(info), 
			"GravityFlipView" => CreateLeaf640(info), 
			"GreatSwordCountDownView" => CreateLeaf871(info), 
			"GreatSwordLevelSelectView" => CreateLeaf870(info), 
			"GreatSwordOpenTipsView" => CreateLeaf872(info), 
			"GuQinActivityMainView" => CreateLeaf1318(info), 
			"GuYingXiongKaiView" => CreateLeaf597(info), 
			"GuessJokerFloatTipsView" => CreateLeaf1016(info), 
			"GuessJokerGamePlayView" => CreateLeaf1012(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange15(string id, UiViewInfo info)
	{
		return id switch
		{
			"GuessJokerSelectRoleView" => CreateLeaf1013(info), 
			"GuessJokerSettleFailView" => CreateLeaf1015(info), 
			"GuessJokerSettleWinView" => CreateLeaf1014(info), 
			"GuideFocusView" => CreateLeaf49(info), 
			"GuideTipsView" => CreateLeaf45(info), 
			"GuideTutorialPopView" => CreateLeaf46(info), 
			"GuideTutorialTipsView" => CreateLeaf50(info), 
			"GuideTutorialView" => CreateLeaf46(info), 
			"HandBookEntranceView" => CreateLeaf317(info), 
			"HandBookPhotoView" => CreateLeaf314(info), 
			"HandBookQuestPlotView" => CreateLeaf294(info), 
			"HandBookRoleView" => CreateLeaf293(info), 
			"HelpGuideView" => CreateLeaf47(info), 
			"HelpView" => CreateLeaf39(info), 
			"HiddenBossWindow" => CreateLeaf594(info), 
			"HonamiStoryBackpackView" => CreateLeaf927(info), 
			"HonamiStoryInventoryView" => CreateLeaf926(info), 
			"HonamiStoryItemCollectView" => CreateLeaf944(info), 
			"HonamiStoryLeaveTip" => CreateLeaf948(info), 
			"HonamiStoryLevelInfoView" => CreateLeaf943(info), 
			"HonamiStoryLimitTaskView" => CreateLeaf941(info), 
			"HonamiStoryLoadingView" => CreateLeaf939(info), 
			"HonamiStoryMainLoadingView" => CreateLeaf937(info), 
			"HonamiStoryMainView" => CreateLeaf945(info), 
			"HonamiStoryMascotCollectBookView" => CreateLeaf936(info), 
			"HonamiStoryNewTipsView" => CreateLeaf953(info), 
			"HonamiStoryPermanentTaskView" => CreateLeaf940(info), 
			"HonamiStoryPickUpBackpackView" => CreateLeaf928(info), 
			"HonamiStoryPickUpMobileView" => CreateLeaf929(info), 
			"HonamiStoryPollutionLevelUpdateView" => CreateLeaf949(info), 
			"HonamiStoryQuestFinishView" => CreateLeaf934(info), 
			"HonamiStoryQuestView" => CreateLeaf933(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange16(string id, UiViewInfo info)
	{
		return id switch
		{
			"HonamiStorySafeLeaveUpdateView" => CreateLeaf950(info), 
			"HonamiStorySellConfirmBoxView" => CreateLeaf932(info), 
			"HonamiStorySettleFailView" => CreateLeaf931(info), 
			"HonamiStorySettleSuccessView" => CreateLeaf930(info), 
			"HonamiStoryShopView" => CreateLeaf935(info), 
			"HonamiStorySmallLoadingView" => CreateLeaf938(info), 
			"HonamiStoryTechSuccessEffectView" => CreateLeaf947(info), 
			"HonamiStoryTechnologyView" => CreateLeaf942(info), 
			"HonamiStoryUnlockTipView" => CreateLeaf952(info), 
			"HonamiStoryWeaponSelectView" => CreateLeaf946(info), 
			"HonamiWeaponRewardView" => CreateLeaf951(info), 
			"InfoDisplayAttachmentBigImgView" => CreateLeaf222(info), 
			"InfoDisplayImgView" => CreateLeaf221(info), 
			"InfoDisplayTypeFiveView" => CreateLeaf228(info), 
			"InfoDisplayTypeFourNewView" => CreateLeaf227(info), 
			"InfoDisplayTypeFourView" => CreateLeaf226(info), 
			"InfoDisplayTypeOneView" => CreateLeaf223(info), 
			"InfoDisplayTypeThreeView" => CreateLeaf225(info), 
			"InfoDisplayTypeTwoView" => CreateLeaf224(info), 
			"InfrArchiveMainView" => CreateLeaf979(info), 
			"InfrLimitTaskMainView" => CreateLeaf981(info), 
			"InfrMaterialsDeliveryView" => CreateLeaf984(info), 
			"InfrOpeningTipsView" => CreateLeaf416(info), 
			"InfrRoadNetworkInfoView" => CreateLeaf985(info), 
			"InfrRoadNetworkMainView" => CreateLeaf983(info), 
			"InfrastructureMainView" => CreateLeaf978(info), 
			"InfrastructureSettleView" => CreateLeaf980(info), 
			"InfrastructureShopMainView" => CreateLeaf982(info), 
			"InstanceDungeonAreaView" => CreateLeaf96(info), 
			"InstanceDungeonEntranceRootView" => CreateLeaf525(info), 
			"InstanceDungeonEntranceView" => CreateLeaf89(info), 
			"InstanceDungeonFailView" => CreateLeaf92(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange17(string id, UiViewInfo info)
	{
		return id switch
		{
			"InstanceDungeonGuideView" => CreateLeaf97(info), 
			"InstanceDungeonMonsterPreView" => CreateLeaf95(info), 
			"InstanceDungeonReward" => CreateLeaf94(info), 
			"InstanceDungeonVictoryView" => CreateLeaf91(info), 
			"InteractQteView" => CreateLeaf358(info), 
			"InteractionHintView" => CreateLeaf122(info), 
			"InventoryGiftView" => CreateLeaf220(info), 
			"InventoryView" => CreateLeaf40(info), 
			"ItemConvertTipsView" => CreateLeaf1247(info), 
			"ItemDeliverView" => CreateLeaf483(info), 
			"ItemExpiredAutoConvertTipsView" => CreateLeaf1248(info), 
			"ItemHandBookView" => CreateLeaf310(info), 
			"ItemHintView" => CreateLeaf34(info), 
			"ItemHintViewNew" => CreateLeaf973(info), 
			"ItemRewardSelectView" => CreateLeaf1246(info), 
			"ItemRewardView" => CreateLeaf51(info), 
			"ItemTipsView" => CreateLeaf27(info), 
			"JoinTeamView" => CreateLeaf151(info), 
			"KingShipFailView" => CreateLeaf865(info), 
			"KingShipLoadingView" => CreateLeaf863(info), 
			"KingShipMainView" => CreateLeaf861(info), 
			"KingShipPlotView" => CreateLeaf864(info), 
			"KingShipResultView" => CreateLeaf862(info), 
			"KurotatoActivityOpenView" => CreateLeaf1297(info), 
			"KurotatoAttrSelectMainView" => CreateLeaf1285(info), 
			"KurotatoAttributeDetailView" => CreateLeaf1289(info), 
			"KurotatoBoxDropMainView" => CreateLeaf1286(info), 
			"KurotatoContentView" => CreateLeaf1287(info), 
			"KurotatoEnemyDetailBookMainView" => CreateLeaf1293(info), 
			"KurotatoHandBookView" => CreateLeaf1295(info), 
			"KurotatoLevelSelectView" => CreateLeaf1296(info), 
			"KurotatoLimitedTimeRewardView" => CreateLeaf1299(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange18(string id, UiViewInfo info)
	{
		return id switch
		{
			"KurotatoMainView" => CreateLeaf1298(info), 
			"KurotatoNormalRewardView" => CreateLeaf1300(info), 
			"KurotatoPauseView" => CreateLeaf1301(info), 
			"KurotatoPopupDetailView" => CreateLeaf1290(info), 
			"KurotatoPopupItemDetailView" => CreateLeaf1291(info), 
			"KurotatoPopupSaveView" => CreateLeaf1304(info), 
			"KurotatoPopupUnlockRoleView" => CreateLeaf1303(info), 
			"KurotatoPopupWeaponDetailView" => CreateLeaf1302(info), 
			"KurotatoRoleSelectView" => CreateLeaf1294(info), 
			"KurotatoSettleView" => CreateLeaf1292(info), 
			"KurotatoShopMainView" => CreateLeaf1288(info), 
			"KurotatoShopOpenTipView" => CreateLeaf1305(info), 
			"KurotatoTabMainView" => CreateLeaf1284(info), 
			"LaHaiLuoCollectView" => CreateLeaf1059(info), 
			"LetterBackupDisplayView" => CreateLeaf1282(info), 
			"LevelGamePlayMotorPrepareCountDown" => CreateLeaf265(info), 
			"LevelGamePlayPrepareCountDown" => CreateLeaf264(info), 
			"LevelUpView" => CreateLeaf125(info), 
			"LifePointDrawDetailView" => CreateLeaf867(info), 
			"LifePointDrawEntranceView" => CreateLeaf866(info), 
			"LifePointView" => CreateLeaf558(info), 
			"LineCrossDetailView" => CreateLeaf882(info), 
			"LineCrossEntranceView" => CreateLeaf881(info), 
			"LiuLiDaoLingView" => CreateLeaf596(info), 
			"LoadingView" => CreateLeaf470(info), 
			"LogUploadView" => CreateLeaf297(info), 
			"LoginAgeTipView" => CreateLeaf158(info), 
			"LoginDebugPlayerNameView" => CreateLeaf26(info), 
			"LoginDebugView" => CreateLeaf461(info), 
			"LoginOfficialStatusView" => CreateLeaf88(info), 
			"LoginQueueTipsView" => CreateLeaf5(info), 
			"LoginServerView" => CreateLeaf344(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange19(string id, UiViewInfo info)
	{
		return id switch
		{
			"LoginStatusView" => CreateLeaf87(info), 
			"LoginView" => CreateLeaf18(info), 
			"LongShanUnlockView" => CreateLeaf372(info), 
			"LongShanView" => CreateLeaf371(info), 
			"LordChallengeResultView" => CreateLeaf482(info), 
			"LordGymChallengeFailView" => CreateLeaf101(info), 
			"LordGymChallengeRecordView" => CreateLeaf102(info), 
			"LordGymDifficultySelectView" => CreateLeaf99(info), 
			"LordGymEntranceView" => CreateLeaf98(info), 
			"LordGymFirstBossSelectView" => CreateLeaf105(info), 
			"LordGymFirstDifficultySelectView" => CreateLeaf106(info), 
			"LordGymLoadingView" => CreateLeaf112(info), 
			"LordGymLordEntranceSelectView" => CreateLeaf100(info), 
			"LordGymSecondBossSelectView" => CreateLeaf107(info), 
			"LordGymSecondDifficultySelectView" => CreateLeaf108(info), 
			"LordGymThird5BossSelectView" => CreateLeaf109(info), 
			"LordGymThird5DifficultySelectView" => CreateLeaf110(info), 
			"LordGymThird5LittleLoadingView" => CreateLeaf111(info), 
			"LordGymThird5LoadingView" => CreateLeaf113(info), 
			"LordGymThirdBossSelectView" => CreateLeaf103(info), 
			"LordGymThirdDifficultySelectView" => CreateLeaf104(info), 
			"LordGymUnlockTipView" => CreateLeaf480(info), 
			"MView" => CreateLeaf56(info), 
			"MachineryFactoryTouchMoveView" => CreateLeaf1280(info), 
			"MailBindView" => CreateLeaf556(info), 
			"MailBoxView" => CreateLeaf1(info), 
			"ManufactureHelpRoleView" => CreateLeaf289(info), 
			"MapAreaShowView" => CreateLeaf474(info), 
			"MapExploreDetailView" => CreateLeaf475(info), 
			"MapExploreStoryView" => CreateLeaf477(info), 
			"MapPlayPointDetailView" => CreateLeaf476(info), 
			"MapRogueEventStartView" => CreateLeaf729(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange20(string id, UiViewInfo info)
	{
		return id switch
		{
			"MapRogueExploreEndView" => CreateLeaf731(info), 
			"MapRogueExploreView" => CreateLeaf732(info), 
			"MapRogueFloatTipsAView" => CreateLeaf730(info), 
			"MapRogueFloatTipsBView" => CreateLeaf730(info), 
			"MapRogueGridEventView" => CreateLeaf725(info), 
			"MapRogueGridTakeView" => CreateLeaf724(info), 
			"MapRogueMainView" => CreateLeaf715(info), 
			"MapRogueRewardView" => CreateLeaf728(info), 
			"MapTravelMainView" => CreateLeaf541(info), 
			"MarqueeView" => CreateLeaf152(info), 
			"MatchThreeConfirmBoxView" => CreateLeaf1391(info), 
			"MatchThreeFailPopView" => CreateLeaf1390(info), 
			"MatchThreeGameplayView" => CreateLeaf1387(info), 
			"MatchThreeLevelDetailView" => CreateLeaf1384(info), 
			"MatchThreePopupInfoView" => CreateLeaf1386(info), 
			"MatchThreeRoleSelectView" => CreateLeaf1385(info), 
			"MatchThreeSelectLevelView" => CreateLeaf1383(info), 
			"MatchThreeSuccessPopView" => CreateLeaf1389(info), 
			"MatchThreeTargetPopView" => CreateLeaf1388(info), 
			"MazeTipsLoseView" => CreateLeaf57(info), 
			"MazeTipsWinView" => CreateLeaf58(info), 
			"MemoryDetailView" => CreateLeaf468(info), 
			"MemoryFragmentMainView" => CreateLeaf466(info), 
			"MengZhouCollectView" => CreateLeaf1263(info), 
			"MenuDetailPopView" => CreateLeaf1194(info), 
			"MenuView" => CreateLeaf155(info), 
			"MenuViewPopView" => CreateLeaf155(info), 
			"MingSuView" => CreateLeaf81(info), 
			"MobileSwitchInputView" => CreateLeaf544(info), 
			"MonsterHandBookView" => CreateLeaf309(info), 
			"MonthCardRewardView" => CreateLeaf229(info), 
			"MoonChasingHandbookView" => CreateLeaf522(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange21(string id, UiViewInfo info)
	{
		return id switch
		{
			"MoonChasingMainView" => CreateLeaf506(info), 
			"MoonChasingMemoryDetailView" => CreateLeaf524(info), 
			"MoonChasingMemoryView" => CreateLeaf523(info), 
			"MoonChasingTaskView" => CreateLeaf520(info), 
			"MoonChasingUnlockRoleView" => CreateLeaf508(info), 
			"MoonSignInDetailView" => CreateLeaf884(info), 
			"MoonSignInMainView" => CreateLeaf883(info), 
			"MoonSignInRewardView" => CreateLeaf885(info), 
			"MoonTogetherInviteView" => CreateLeaf1257(info), 
			"MoonTogetherMainView" => CreateLeaf1256(info), 
			"MoraleAreaBuffActiveTips" => CreateLeaf790(info), 
			"MoraleAreaInfoView" => CreateLeaf786(info), 
			"MoraleAreaProgressTips" => CreateLeaf791(info), 
			"MoraleAreaSumView" => CreateLeaf785(info), 
			"MoraleBuffActiveTips" => CreateLeaf789(info), 
			"MoraleBuffAddTips" => CreateLeaf788(info), 
			"MoraleBuffView" => CreateLeaf787(info), 
			"MoraleIndomitableLevelView" => CreateLeaf782(info), 
			"MoraleLevelDecreaseView" => CreateLeaf784(info), 
			"MoraleOccupiedSuccessView" => CreateLeaf783(info), 
			"MoralePrompt" => CreateLeaf792(info), 
			"MotoLinkageRewardView" => CreateLeaf1044(info), 
			"MotorDecalLinkRewardView" => CreateLeaf1231(info), 
			"MotorFightArchiveTip" => CreateLeaf1139(info), 
			"MotorFightAttrDetailView" => CreateLeaf1141(info), 
			"MotorFightFailView" => CreateLeaf1138(info), 
			"MotorFightHandBookView" => CreateLeaf1135(info), 
			"MotorFightItemTips" => CreateLeaf1142(info), 
			"MotorFightLevelDetailView" => CreateLeaf1133(info), 
			"MotorFightMainView" => CreateLeaf1130(info), 
			"MotorFightPauseView" => CreateLeaf1140(info), 
			"MotorFightRankDetailView" => CreateLeaf1144(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange22(string id, UiViewInfo info)
	{
		return id switch
		{
			"MotorFightRankView" => CreateLeaf1143(info), 
			"MotorFightRewardView" => CreateLeaf1132(info), 
			"MotorFightRoleSelectView" => CreateLeaf1134(info), 
			"MotorFightSuccessView" => CreateLeaf1137(info), 
			"MotorFightTalentTreeView" => CreateLeaf1136(info), 
			"MotorMusicNewMusicTips" => CreateLeaf1048(info), 
			"MotorParkourBattleView" => CreateLeaf1052(info), 
			"MotorParkourMainView" => CreateLeaf1049(info), 
			"MotorParkourRewardView" => CreateLeaf1050(info), 
			"MotorParkourSettleView" => CreateLeaf1051(info), 
			"MotorParkourTimerView" => CreateLeaf1053(info), 
			"MotorRaceSettlementView" => CreateLeaf1054(info), 
			"MotorSkinBuyDetailView" => CreateLeaf1041(info), 
			"MotorcycleArrowCollectionSelectView" => CreateLeaf1129(info), 
			"MotorcycleArrowCollectionTipsView" => CreateLeaf1131(info), 
			"MotorcycleConditionView" => CreateLeaf1029(info), 
			"MotorcycleCountDownView" => CreateLeaf1043(info), 
			"MotorcycleDiyDecorationPreviewView" => CreateLeaf1037(info), 
			"MotorcycleDiyEditOverviewView" => CreateLeaf1035(info), 
			"MotorcycleDiyEditRootView" => CreateLeaf1032(info), 
			"MotorcycleDiyImportPresetView" => CreateLeaf1033(info), 
			"MotorcycleDiyNameInputView" => CreateLeaf1038(info), 
			"MotorcycleDiyOverviewView" => CreateLeaf1034(info), 
			"MotorcycleDiyRootView" => CreateLeaf1031(info), 
			"MotorcycleDiySkinView" => CreateLeaf1039(info), 
			"MotorcycleDiyStickerPreviewView" => CreateLeaf1036(info), 
			"MotorcycleLevelAttrDetailView" => CreateLeaf1028(info), 
			"MotorcycleLevelUpView" => CreateLeaf1030(info), 
			"MotorcycleMusicDetailView" => CreateLeaf1046(info), 
			"MotorcycleMusicPlayerView" => CreateLeaf1045(info), 
			"MotorcycleMusicSortView" => CreateLeaf1047(info), 
			"MotorcycleRailMoveView" => CreateLeaf748(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange23(string id, UiViewInfo info)
	{
		return id switch
		{
			"MotorcycleRewardPreviewView" => CreateLeaf1024(info), 
			"MotorcycleRootView" => CreateLeaf1023(info), 
			"MotorcycleScenePopupView" => CreateLeaf1040(info), 
			"MotorcycleTechTreeDetailView" => CreateLeaf1025(info), 
			"MotorcycleTechTreeLevelDetailView" => CreateLeaf1026(info), 
			"MotorcycleTechTreeSwitchView" => CreateLeaf1027(info), 
			"MotorcycleTogetherView" => CreateLeaf1042(info), 
			"MowingBuffNewBuffTipsView" => CreateLeaf528(info), 
			"MowingBuffView" => CreateLeaf526(info), 
			"MowingRiskBuffTipView" => CreateLeaf527(info), 
			"MowingTowerBuffView" => CreateLeaf562(info), 
			"MowingTowerMainView" => CreateLeaf561(info), 
			"MowingTowerRewardView" => CreateLeaf563(info), 
			"MultiMotorChoseLevelView" => CreateLeaf1253(info), 
			"MultiMotorMainView" => CreateLeaf1252(info), 
			"MultiMotorRewardView" => CreateLeaf1255(info), 
			"MultiMotorSettlementView" => CreateLeaf1254(info), 
			"MultiReviveView" => CreateLeaf129(info), 
			"MultiTeamRoleSelectView" => CreateLeaf12(info), 
			"MusicSubtitleView" => CreateLeaf71(info), 
			"NetWorkConfirmBoxView" => CreateLeaf160(info), 
			"NetWorkMaskView" => CreateLeaf78(info), 
			"NetworkDetectionSelectServerView" => CreateLeaf688(info), 
			"NetworkDetectionView" => CreateLeaf687(info), 
			"NewItemTipsView" => CreateLeaf29(info), 
			"NewMissionTips" => CreateLeaf484(info), 
			"NewPlayerAdventureV2View" => CreateLeaf1111(info), 
			"NewcomerJourneyChoseRoleView" => CreateLeaf1323(info), 
			"NewcomerSplashView" => CreateLeaf1324(info), 
			"NightmareLordFloatTips" => CreateLeaf868(info), 
			"NightmareSpawnPointFloatTips" => CreateLeaf868(info), 
			"NounHandBookView" => CreateLeaf313(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange24(string id, UiViewInfo info)
	{
		return id switch
		{
			"ObtainFragmentView" => CreateLeaf467(info), 
			"OnlineApplyView" => CreateLeaf181(info), 
			"OnlineChallengeApplyView" => CreateLeaf183(info), 
			"OnlineChallengeStateView" => CreateLeaf185(info), 
			"OnlineInstanceMatchTips" => CreateLeaf186(info), 
			"OnlineMatchSuccessView" => CreateLeaf184(info), 
			"OnlineMultipleApplyView" => CreateLeaf182(info), 
			"OnlineProcessView" => CreateLeaf167(info), 
			"OnlineSettingView" => CreateLeaf179(info), 
			"OnlineWorldHallView" => CreateLeaf178(info), 
			"OnlineWorldSearchView" => CreateLeaf180(info), 
			"OperationPreferencesView" => CreateLeaf555(info), 
			"PanoramicPointUnlockTipsView" => CreateLeaf1107(info), 
			"PayRewardView" => CreateLeaf904(info), 
			"PayShopRootView" => CreateLeaf187(info), 
			"PersonalBirthView" => CreateLeaf353(info), 
			"PersonalCardView" => CreateLeaf356(info), 
			"PersonalEditView" => CreateLeaf354(info), 
			"PersonalOptionView" => CreateLeaf351(info), 
			"PersonalPlayerTitleUnLockTipsView" => CreateLeaf974(info), 
			"PersonalQuickRoleSelectView" => CreateLeaf14(info), 
			"PersonalRoleShowView" => CreateLeaf355(info), 
			"PersonalRootView" => CreateLeaf352(info), 
			"PetalMechanicView" => CreateLeaf1392(info), 
			"PhantomArenaActivityOpen" => CreateLeaf780(info), 
			"PhantomArenaBadgeUnlockView" => CreateLeaf778(info), 
			"PhantomArenaBattleDamageView" => CreateLeaf779(info), 
			"PhantomArenaBattleDetailsView" => CreateLeaf755(info), 
			"PhantomArenaBattleFloatTips" => CreateLeaf776(info), 
			"PhantomArenaBattleLoading" => CreateLeaf754(info), 
			"PhantomArenaBattleResultView" => CreateLeaf768(info), 
			"PhantomArenaBattleResultViewNew" => CreateLeaf768(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange25(string id, UiViewInfo info)
	{
		return id switch
		{
			"PhantomArenaBattleView" => CreateLeaf752(info), 
			"PhantomArenaBattleVsView" => CreateLeaf756(info), 
			"PhantomArenaCardBattleLoadingView" => CreateLeaf775(info), 
			"PhantomArenaCardOutlookRewardView" => CreateLeaf763(info), 
			"PhantomArenaCardsRewardView" => CreateLeaf762(info), 
			"PhantomArenaChangeCardView" => CreateLeaf753(info), 
			"PhantomArenaCollectView" => CreateLeaf767(info), 
			"PhantomArenaCollectViewNew" => CreateLeaf767(info), 
			"PhantomArenaCoreCardView" => CreateLeaf757(info), 
			"PhantomArenaDeckDetailView" => CreateLeaf774(info), 
			"PhantomArenaDeckDetailViewNew" => CreateLeaf774(info), 
			"PhantomArenaEntranceShopMainView" => CreateLeaf771(info), 
			"PhantomArenaEntranceView" => CreateLeaf764(info), 
			"PhantomArenaHelpView" => CreateLeaf781(info), 
			"PhantomArenaMainView" => CreateLeaf760(info), 
			"PhantomArenaMasterInfoView" => CreateLeaf769(info), 
			"PhantomArenaMatchView" => CreateLeaf765(info), 
			"PhantomArenaRewardView" => CreateLeaf923(info), 
			"PhantomArenaRoleCutInView" => CreateLeaf770(info), 
			"PhantomArenaRoleUnlockView" => CreateLeaf777(info), 
			"PhantomArenaStartView" => CreateLeaf758(info), 
			"PhantomBatchConfirmPopupView" => CreateLeaf895(info), 
			"PhantomBattleFettersObtainView" => CreateLeaf334(info), 
			"PhantomBattleFettersView" => CreateLeaf197(info), 
			"PhantomExploreSetView" => CreateLeaf172(info), 
			"PhantomExploreView" => CreateLeaf119(info), 
			"PhantomFilterPopupView" => CreateLeaf894(info), 
			"PhantomHandBookView" => CreateLeaf307(info), 
			"PhantomInteractEditView" => CreateLeaf1146(info), 
			"PhantomInteractSummonView" => CreateLeaf1145(info), 
			"PhantomMainPropertyPopupView" => CreateLeaf896(info), 
			"PhantomManageConfigRenameInputView" => CreateLeaf43(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange26(string id, UiViewInfo info)
	{
		return id switch
		{
			"PhantomManageConfigSelectView" => CreateLeaf42(info), 
			"PhantomManageView" => CreateLeaf41(info), 
			"PhantomManagerConfigEditPopItem" => CreateLeaf201(info), 
			"PhantomManagerConfigRemovePopItem" => CreateLeaf200(info), 
			"PhantomManagerConfigResetPopItem" => CreateLeaf199(info), 
			"PhantomManagerConfigSharePopItem" => CreateLeaf198(info), 
			"PhantomSmartDiscardPopupView" => CreateLeaf897(info), 
			"PhantomStackCountPopupView" => CreateLeaf898(info), 
			"PhantomTipsView" => CreateLeaf30(info), 
			"PhoneMsgPanelViewBig" => CreateLeaf1062(info), 
			"PhoneMsgPanelViewSmall" => CreateLeaf1063(info), 
			"PhoneMsgSettingView" => CreateLeaf1064(info), 
			"PhoneMsgTipViewB" => CreateLeaf1060(info), 
			"PhoneMsgTipViewC" => CreateLeaf1061(info), 
			"PhoneViewFilterPanel" => CreateLeaf1065(info), 
			"PhonographNewMusicView" => CreateLeaf212(info), 
			"PhonographView" => CreateLeaf211(info), 
			"PhotoCameraView" => CreateLeaf331(info), 
			"PhotoMainView" => CreateLeaf332(info), 
			"PhotoSaveView" => CreateLeaf320(info), 
			"PhotographSetupView" => CreateLeaf319(info), 
			"PhotographView" => CreateLeaf318(info), 
			"PianoGameplayView" => CreateLeaf1435(info), 
			"PickInteractionView" => CreateLeaf55(info), 
			"PilotThrowView" => CreateLeaf993(info), 
			"PinballAttributeDetailView" => CreateLeaf1210(info), 
			"PinballBattlePauseView" => CreateLeaf1213(info), 
			"PinballBossComingTipsView" => CreateLeaf1216(info), 
			"PinballBossSkillTipsView" => CreateLeaf1219(info), 
			"PinballBubbleView" => CreateLeaf1220(info), 
			"PinballExchangePopView" => CreateLeaf214(info), 
			"PinballFailureTipsView" => CreateLeaf1214(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange27(string id, UiViewInfo info)
	{
		return id switch
		{
			"PinballFilterView" => CreateLeaf1211(info), 
			"PinballFormationSelectRoleView" => CreateLeaf1222(info), 
			"PinballFormationView" => CreateLeaf1221(info), 
			"PinballLimitedRewardView" => CreateLeaf1205(info), 
			"PinballLoadingView" => CreateLeaf1202(info), 
			"PinballMainHelpView" => CreateLeaf39(info), 
			"PinballMainRootView" => CreateLeaf1198(info), 
			"PinballMonsterDetailView" => CreateLeaf1208(info), 
			"PinballPermanentRewardView" => CreateLeaf1204(info), 
			"PinballPlotView" => CreateLeaf1195(info), 
			"PinballRankView" => CreateLeaf1203(info), 
			"PinballRevivePopupView" => CreateLeaf1200(info), 
			"PinballRoleGainView" => CreateLeaf1196(info), 
			"PinballRoleSelectView" => CreateLeaf1209(info), 
			"PinballRoleSkillMaxTipsView" => CreateLeaf1218(info), 
			"PinballRoleSkillReleaseTipsView" => CreateLeaf1217(info), 
			"PinballRoleView" => CreateLeaf1201(info), 
			"PinballSettleResultView" => CreateLeaf1197(info), 
			"PinballShopView" => CreateLeaf1206(info), 
			"PinballSuccessTipsView" => CreateLeaf1214(info), 
			"PinballWaveStartTipsView" => CreateLeaf1215(info), 
			"PinballWeaponDecomposeResultView" => CreateLeaf1212(info), 
			"PinballWeaponDecomposeView" => CreateLeaf1199(info), 
			"PinballWeaponEquipView" => CreateLeaf1207(info), 
			"PingView" => CreateLeaf440(info), 
			"PlayStationNetWorkMaskView" => CreateLeaf79(info), 
			"PlayerTitleInfoTip" => CreateLeaf689(info), 
			"PlotArtWord2dView" => CreateLeaf1350(info), 
			"PlotChapterA" => CreateLeaf268(info), 
			"PlotGiantSubtitleView" => CreateLeaf65(info), 
			"PlotHintView" => CreateLeaf70(info), 
			"PlotLogoView" => CreateLeaf68(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange28(string id, UiViewInfo info)
	{
		return id switch
		{
			"PlotPhotoView" => CreateLeaf67(info), 
			"PlotReviewView" => CreateLeaf73(info), 
			"PlotSubtitleView" => CreateLeaf61(info), 
			"PlotTransitionView" => CreateLeaf66(info), 
			"PlotTransitionViewPop" => CreateLeaf66(info), 
			"PlotView" => CreateLeaf63(info), 
			"PlotViewHUD" => CreateLeaf64(info), 
			"PlotWordArtCaptionView" => CreateLeaf1349(info), 
			"PlotWordArtView" => CreateLeaf1348(info), 
			"PowerMagnificationRewardPopView" => CreateLeaf215(info), 
			"PowerView" => CreateLeaf124(info), 
			"PreDownloadView" => CreateLeaf691(info), 
			"PrepareCountdownFloatTips" => CreateLeaf270(info), 
			"PrizeDrawingMainView" => CreateLeaf976(info), 
			"PrizeDrawingTearView" => CreateLeaf977(info), 
			"ProjectionPhotoView" => CreateLeaf1261(info), 
			"ProjectorPuzzleView" => CreateLeaf899(info), 
			"PunishReportSettlementView" => CreateLeaf275(info), 
			"PunishReportView" => CreateLeaf274(info), 
			"PupuVillageItemView" => CreateLeaf495(info), 
			"PupuVillageItemViewQIQIU" => CreateLeaf495(info), 
			"QteHourglassView" => CreateLeaf1283(info), 
			"QuestFailRangeTipsView" => CreateLeaf431(info), 
			"QuestHandBookView" => CreateLeaf316(info), 
			"QuestHintView" => CreateLeaf117(info), 
			"QuestLockPreview" => CreateLeaf485(info), 
			"QuestMultiLineTipsView" => CreateLeaf1322(info), 
			"QuestMultiLineView" => CreateLeaf1320(info), 
			"QuestReviewDetailView" => CreateLeaf821(info), 
			"QuestReviewMainView" => CreateLeaf820(info), 
			"QuestReviewTipsView" => CreateLeaf822(info), 
			"QuestRewardView" => CreateLeaf384(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange29(string id, UiViewInfo info)
	{
		return id switch
		{
			"QuestTreeAvailableListView" => CreateLeaf893(info), 
			"QuestTreeChapterView" => CreateLeaf890(info), 
			"QuestTreeMainView" => CreateLeaf889(info), 
			"QuestTreeNodeDetailView" => CreateLeaf891(info), 
			"QuestTreeNodeImageView" => CreateLeaf892(info), 
			"QuestView" => CreateLeaf28(info), 
			"QuickChatView" => CreateLeaf175(info), 
			"QuickHackCameraControlView" => CreateLeaf1260(info), 
			"QuickRoleSelectView" => CreateLeaf13(info), 
			"RacingBetsActivityRewardView" => CreateLeaf650(info), 
			"RacingBetsBettingView" => CreateLeaf643(info), 
			"RacingBetsConfirmBoxView" => CreateLeaf121(info), 
			"RacingBetsDangoActivityOpenTips" => CreateLeaf655(info), 
			"RacingBetsDangoFrameTipView" => CreateLeaf653(info), 
			"RacingBetsDangoSkillTip" => CreateLeaf652(info), 
			"RacingBetsDangoSkillView" => CreateLeaf649(info), 
			"RacingBetsDangoTerrainView" => CreateLeaf920(info), 
			"RacingBetsDungeonBeginTip" => CreateLeaf651(info), 
			"RacingBetsDungeonResultView" => CreateLeaf654(info), 
			"RacingBetsGamePlayPreviewView" => CreateLeaf646(info), 
			"RacingBetsGamePlayView" => CreateLeaf645(info), 
			"RacingBetsHistoryView" => CreateLeaf647(info), 
			"RacingBetsLoadingView" => CreateLeaf471(info), 
			"RacingBetsMainView" => CreateLeaf641(info), 
			"RacingBetsMatchView" => CreateLeaf644(info), 
			"RacingBetsRankView" => CreateLeaf648(info), 
			"RacingBetsRewardView" => CreateLeaf642(info), 
			"RacingBetsSpecialTip" => CreateLeaf922(info), 
			"RacingBetsTerrainTip" => CreateLeaf921(info), 
			"RailSlideView" => CreateLeaf747(info), 
			"RealmBetweenLevelTipsView" => CreateLeaf1268(info), 
			"RealmBetweenMainView" => CreateLeaf1264(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange30(string id, UiViewInfo info)
	{
		return id switch
		{
			"RealmBetweenPhantomTaskView" => CreateLeaf1266(info), 
			"RealmBetweenTravelTaskView" => CreateLeaf1265(info), 
			"RealmBetweenVehicleTaskView" => CreateLeaf1267(info), 
			"RecallFunctionView" => CreateLeaf1353(info), 
			"RecallLoadingView" => CreateLeaf1354(info), 
			"RecommendQualityView" => CreateLeaf560(info), 
			"RegionalTerminalOverviewView" => CreateLeaf986(info), 
			"RegressBpBuyLevelView" => CreateLeaf1112(info), 
			"RegressBpLevelUpTipsView" => CreateLeaf1114(info), 
			"RegressBpPayView" => CreateLeaf1113(info), 
			"RemainStarWarningTips" => CreateLeaf346(info), 
			"RepeatKeyTipsView" => CreateLeaf488(info), 
			"ReportView" => CreateLeaf234(info), 
			"ResDownLoadLoadingView" => CreateLeaf751(info), 
			"ResDownLoadMeOutOfMemoryView" => CreateLeaf750(info), 
			"ResDownLoadView" => CreateLeaf749(info), 
			"ResolutionListView" => CreateLeaf295(info), 
			"ReviveView" => CreateLeaf128(info), 
			"RewardMainView" => CreateLeaf521(info), 
			"RewardPopView" => CreateLeaf291(info), 
			"RhythmShipCalibrationView" => CreateLeaf1183(info), 
			"RhythmShipChoseLevelView" => CreateLeaf1184(info), 
			"RhythmShipChoseRoleView" => CreateLeaf1186(info), 
			"RhythmShipGameEndTipView" => CreateLeaf1182(info), 
			"RhythmShipGameView" => CreateLeaf1181(info), 
			"RhythmShipLimitTaskView" => CreateLeaf1189(info), 
			"RhythmShipPauseView" => CreateLeaf1191(info), 
			"RhythmShipQuickSelectLevelView" => CreateLeaf1185(info), 
			"RhythmShipRatingView" => CreateLeaf1187(info), 
			"RhythmShipSetTipsView" => CreateLeaf1193(info), 
			"RhythmShipSetView" => CreateLeaf1192(info), 
			"RhythmShipSettlementView" => CreateLeaf1190(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange31(string id, UiViewInfo info)
	{
		return id switch
		{
			"RhythmShipTaskView" => CreateLeaf1188(info), 
			"RoadBookLevelTipsView" => CreateLeaf445(info), 
			"RoadBookMainView" => CreateLeaf441(info), 
			"RoadBookPhantomTaskView" => CreateLeaf443(info), 
			"RoadBookTravelTaskView" => CreateLeaf442(info), 
			"RoadBookVehicleTaskView" => CreateLeaf444(info), 
			"RogueAttributeDetailView" => CreateLeaf231(info), 
			"RogueBattleBuyRoleView" => CreateLeaf142(info), 
			"RogueBattleEnvironmentBuffView" => CreateLeaf146(info), 
			"RogueBattleFallbackView" => CreateLeaf149(info), 
			"RogueBattleLinkUnlockView" => CreateLeaf145(info), 
			"RogueBattleMapHelpView" => CreateLeaf148(info), 
			"RogueBattleMapSummaryView" => CreateLeaf714(info), 
			"RogueBattlePhantomSelectView" => CreateLeaf139(info), 
			"RogueBattleRandomEventView" => CreateLeaf138(info), 
			"RogueBattleRoleAffixDetailView" => CreateLeaf135(info), 
			"RogueBattleRoleBuffSelectView" => CreateLeaf140(info), 
			"RogueBattleRoleStarUpView" => CreateLeaf141(info), 
			"RogueBattleSelectTokenView" => CreateLeaf137(info), 
			"RogueBattleSettleView" => CreateLeaf143(info), 
			"RogueBattleShopView" => CreateLeaf136(info), 
			"RogueBattleSummary" => CreateLeaf713(info), 
			"RogueBattleTeamEditView" => CreateLeaf144(info), 
			"RogueBattleTeamRoleSelectView" => CreateLeaf735(info), 
			"RogueBattleTokenSelectResultView" => CreateLeaf147(info), 
			"RogueCharacterRoomSelectView" => CreateLeaf460(info), 
			"RogueDungeonEntryView" => CreateLeaf720(info), 
			"RogueEventIllustratedView" => CreateLeaf717(info), 
			"RogueEventResultViewAll" => CreateLeaf408(info), 
			"RogueEventResultViewOneByOne" => CreateLeaf407(info), 
			"RogueIllustratedView" => CreateLeaf718(info), 
			"RogueInfoView" => CreateLeaf446(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange32(string id, UiViewInfo info)
	{
		return id switch
		{
			"RoguePhantomReplaceView" => CreateLeaf398(info), 
			"RoguePhantomSelectResultView" => CreateLeaf399(info), 
			"RoguePhantomSelectView" => CreateLeaf397(info), 
			"RogueResEndingSubView" => CreateLeaf727(info), 
			"RogueResEndingView" => CreateLeaf726(info), 
			"RogueResOpenTips" => CreateLeaf734(info), 
			"RogueResSkillOverView" => CreateLeaf723(info), 
			"RogueResSkillView" => CreateLeaf722(info), 
			"RogueResTrialView" => CreateLeaf733(info), 
			"RogueRoleSelectResultView" => CreateLeaf402(info), 
			"RogueSeasonEntranceView" => CreateLeaf721(info), 
			"RogueShopView" => CreateLeaf447(info), 
			"RogueSilentAreaFloatTips" => CreateLeaf347(info), 
			"RogueTaskView" => CreateLeaf719(info), 
			"RogueTokenIllustratedView" => CreateLeaf716(info), 
			"RoguelikeAchieveView" => CreateLeaf910(info), 
			"RoguelikeAchievementView" => CreateLeaf458(info), 
			"RoguelikeActivityView" => CreateLeaf455(info), 
			"RoguelikeBlackFlowerPreviewView" => CreateLeaf487(info), 
			"RoguelikeBossChallengeBuffDetailView" => CreateLeaf450(info), 
			"RoguelikeBossChallengeView" => CreateLeaf449(info), 
			"RoguelikeEntranceView" => CreateLeaf907(info), 
			"RoguelikeExitTips" => CreateLeaf452(info), 
			"RoguelikeInstanceEntrySelectView" => CreateLeaf459(info), 
			"RoguelikeMemoryPlaceView" => CreateLeaf456(info), 
			"RoguelikePhantomNewUnlockView" => CreateLeaf909(info), 
			"RoguelikeRandomEventView" => CreateLeaf404(info), 
			"RoguelikeRoleAffixDetailView" => CreateLeaf908(info), 
			"RoguelikeRoomFloatTips" => CreateLeaf453(info), 
			"RoguelikeSelectRoleView" => CreateLeaf448(info), 
			"RoguelikeSelectSpecialView" => CreateLeaf464(info), 
			"RoguelikeSettleView" => CreateLeaf451(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange33(string id, UiViewInfo info)
	{
		return id switch
		{
			"RoguelikeSkillOverView" => CreateLeaf403(info), 
			"RoguelikeSkillView" => CreateLeaf454(info), 
			"RoguelikeSpecialDetailView" => CreateLeaf463(info), 
			"RoguelikeTokenOverView" => CreateLeaf457(info), 
			"RoguelikeUnlockTips" => CreateLeaf409(info), 
			"RoleAttributeDetailView" => CreateLeaf231(info), 
			"RoleBreachSuccessView" => CreateLeaf343(info), 
			"RoleBreachView" => CreateLeaf4(info), 
			"RoleBreakPreviewView" => CreateLeaf500(info), 
			"RoleBuffSelectView" => CreateLeaf400(info), 
			"RoleDevRootView" => CreateLeaf886(info), 
			"RoleDevelopRootView" => CreateLeaf887(info), 
			"RoleDevelopSelectTargetView" => CreateLeaf888(info), 
			"RoleDevelopWorldDropEnoughTips" => CreateLeaf1249(info), 
			"RoleElementView" => CreateLeaf349(info), 
			"RoleFavorHintView" => CreateLeaf31(info), 
			"RoleFavorInfoView" => CreateLeaf235(info), 
			"RoleGenderChangeView" => CreateLeaf345(info), 
			"RoleGiftSplashView" => CreateLeaf32(info), 
			"RoleGrowingMainView" => CreateLeaf532(info), 
			"RoleGrowingTaskView" => CreateLeaf533(info), 
			"RoleHandBookRootView" => CreateLeaf292(info), 
			"RoleIntroductionView" => CreateLeaf380(info), 
			"RoleLangCustomView" => CreateLeaf236(info), 
			"RoleLangNetConfirmPop" => CreateLeaf238(info), 
			"RoleLangRemoveView" => CreateLeaf237(info), 
			"RoleLevelUpSuccessAttributeView" => CreateLeaf433(info), 
			"RoleLevelUpSuccessEffectView" => CreateLeaf434(info), 
			"RoleLevelUpView" => CreateLeaf6(info), 
			"RoleLoadingView" => CreateLeaf472(info), 
			"RoleNewJoinTipView" => CreateLeaf9(info), 
			"RoleNewJoinView" => CreateLeaf8(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange34(string id, UiViewInfo info)
	{
		return id switch
		{
			"RoleOrnamentShowView" => CreateLeaf918(info), 
			"RoleReplaceView" => CreateLeaf401(info), 
			"RoleRootView" => CreateLeaf3(info), 
			"RoleSelectionView" => CreateLeaf7(info), 
			"RoleSkillBranchPopView" => CreateLeaf1251(info), 
			"RoleSkillInputView" => CreateLeaf233(info), 
			"RoleSkillMergeView" => CreateLeaf972(info), 
			"RoleSkillTreeInfoView" => CreateLeaf232(info), 
			"RoleTagDetailView" => CreateLeaf496(info), 
			"RoleTowerActivityView" => CreateLeaf601(info), 
			"RoleTowerAttributeDetailView" => CreateLeaf231(info), 
			"RoleTowerBossTipsView" => CreateLeaf614(info), 
			"RoleTowerBuffDetailView" => CreateLeaf615(info), 
			"RoleTowerCountdownView" => CreateLeaf612(info), 
			"RoleTowerExitButtonView" => CreateLeaf622(info), 
			"RoleTowerFloorSettleView" => CreateLeaf618(info), 
			"RoleTowerLevelSelectView" => CreateLeaf607(info), 
			"RoleTowerLoadingView" => CreateLeaf602(info), 
			"RoleTowerMonsterDetailView" => CreateLeaf604(info), 
			"RoleTowerMonsterSelectView" => CreateLeaf611(info), 
			"RoleTowerPauseView" => CreateLeaf616(info), 
			"RoleTowerPrepareView" => CreateLeaf603(info), 
			"RoleTowerRankView" => CreateLeaf606(info), 
			"RoleTowerResultView" => CreateLeaf620(info), 
			"RoleTowerRewardView" => CreateLeaf608(info), 
			"RoleTowerRolePropertyView" => CreateLeaf610(info), 
			"RoleTowerSaveExitConfirm" => CreateLeaf617(info), 
			"RoleTowerStarUpView" => CreateLeaf619(info), 
			"RoleTowerTimeRecordView" => CreateLeaf621(info), 
			"RoleTowerTokenView" => CreateLeaf605(info), 
			"RoleTowerVisionDetailView" => CreateLeaf609(info), 
			"RoleTowerWaveView" => CreateLeaf613(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange35(string id, UiViewInfo info)
	{
		return id switch
		{
			"RollBlockView" => CreateLeaf1106(info), 
			"RoverlikeBlessingReplaceView" => CreateLeaf1337(info), 
			"RoverlikeDetailView" => CreateLeaf1328(info), 
			"RoverlikeGameShopView" => CreateLeaf1339(info), 
			"RoverlikeGeneralActionView" => CreateLeaf1336(info), 
			"RoverlikeGeneralObtainView" => CreateLeaf1338(info), 
			"RoverlikeHandBookView" => CreateLeaf1327(info), 
			"RoverlikeInfoTipsView" => CreateLeaf1344(info), 
			"RoverlikeLevelSelectView" => CreateLeaf1330(info), 
			"RoverlikeLevelTipsView" => CreateLeaf1342(info), 
			"RoverlikeLootTipsView" => CreateLeaf1343(info), 
			"RoverlikeLootUnlockView" => CreateLeaf1335(info), 
			"RoverlikeLootView" => CreateLeaf1333(info), 
			"RoverlikeMainView" => CreateLeaf1325(info), 
			"RoverlikePauseView" => CreateLeaf1340(info), 
			"RoverlikeQuestRewardView" => CreateLeaf1326(info), 
			"RoverlikeResultView" => CreateLeaf1341(info), 
			"RoverlikeRoleBlessingTips" => CreateLeaf1345(info), 
			"RoverlikeRoleSelectView" => CreateLeaf1334(info), 
			"RoverlikeRoleUnlockView" => CreateLeaf1329(info), 
			"RoverlikeShopView" => CreateLeaf1347(info), 
			"RoverlikeTalentTreeUnlockView" => CreateLeaf1332(info), 
			"RoverlikeTalentTreeView" => CreateLeaf1331(info), 
			"RoverlikeUnlockTipView" => CreateLeaf1346(info), 
			"SailingView" => CreateLeaf576(info), 
			"SceneGameplayItemRewardView" => CreateLeaf116(info), 
			"ScratchTicketMainView" => CreateLeaf511(info), 
			"SdkEnterTipsView" => CreateLeaf23(info), 
			"SdkLoadPopUpView" => CreateLeaf25(info), 
			"SdkLoginView" => CreateLeaf21(info), 
			"SdkMailView" => CreateLeaf20(info), 
			"SdkPayProductInformationView" => CreateLeaf19(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange36(string id, UiViewInfo info)
	{
		return id switch
		{
			"SdkTipsMiddlePopUpView" => CreateLeaf24(info), 
			"SdkTipsPopUpView" => CreateLeaf22(info), 
			"SeekTraceStartView" => CreateLeaf875(info), 
			"SeekTraceView" => CreateLeaf874(info), 
			"SelectedFriendChatView" => CreateLeaf173(info), 
			"SevenHillsMainView" => CreateLeaf829(info), 
			"SevenHillsStageTaskView" => CreateLeaf830(info), 
			"ShareTimesReviveView" => CreateLeaf131(info), 
			"SheriffAnalysisResultPop" => CreateLeaf1308(info), 
			"SheriffArrestPopupView" => CreateLeaf1312(info), 
			"SheriffCriminalIdentityConfirmedView" => CreateLeaf1313(info), 
			"SheriffErrorView" => CreateLeaf1314(info), 
			"SheriffMainView" => CreateLeaf1306(info), 
			"SheriffReportPop" => CreateLeaf1307(info), 
			"SheriffShopView" => CreateLeaf1310(info), 
			"SheriffShowClueViewPop" => CreateLeaf1309(info), 
			"SheriffStartTrackPopupView" => CreateLeaf1311(info), 
			"ShipSkinView" => CreateLeaf577(info), 
			"ShipTogetherView" => CreateLeaf593(info), 
			"ShipTowerBuffView" => CreateLeaf623(info), 
			"ShipTowerCountDownView" => CreateLeaf635(info), 
			"ShipTowerCoverView" => CreateLeaf628(info), 
			"ShipTowerDescView" => CreateLeaf625(info), 
			"ShipTowerFightFinishView" => CreateLeaf624(info), 
			"ShipTowerGetBuffView" => CreateLeaf627(info), 
			"ShipTowerLevelInfoView" => CreateLeaf639(info), 
			"ShipTowerLoadingView" => CreateLeaf637(info), 
			"ShipTowerMonsterDescView" => CreateLeaf632(info), 
			"ShipTowerPassBuffShowView" => CreateLeaf630(info), 
			"ShipTowerRecordView" => CreateLeaf633(info), 
			"ShipTowerResetView" => CreateLeaf626(info), 
			"ShipTowerReviewView" => CreateLeaf634(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange37(string id, UiViewInfo info)
	{
		return id switch
		{
			"ShipTowerRewardView" => CreateLeaf629(info), 
			"ShipTowerShowBuffView" => CreateLeaf636(info), 
			"ShipTowerTeamRecommendView" => CreateLeaf631(info), 
			"ShipTowerView" => CreateLeaf600(info), 
			"ShipTowerWelcomeView" => CreateLeaf638(info), 
			"ShopView" => CreateLeaf15(info), 
			"ShowerInviteView" => CreateLeaf818(info), 
			"ShowerMainView" => CreateLeaf819(info), 
			"SignalDecodeView" => CreateLeaf428(info), 
			"SignalDeviceChasingMoonView" => CreateLeaf430(info), 
			"SignalDeviceGuideView" => CreateLeaf48(info), 
			"SignalDeviceView" => CreateLeaf429(info), 
			"SilentAreaRewardPreviewPopView" => CreateLeaf486(info), 
			"SkinBuyDetailView" => CreateLeaf569(info), 
			"SkinObtainView" => CreateLeaf566(info), 
			"SkinRootView" => CreateLeaf557(info), 
			"SkinShowView" => CreateLeaf568(info), 
			"SkipMainQuestWindowView" => CreateLeaf592(info), 
			"SolarSchoolAcquireListView" => CreateLeaf1419(info), 
			"SolarSchoolActivityOpenTipsView" => CreateLeaf416(info), 
			"SolarSchoolAffairsView" => CreateLeaf1417(info), 
			"SolarSchoolBagView" => CreateLeaf1397(info), 
			"SolarSchoolBehaviorDonePopupView" => CreateLeaf1406(info), 
			"SolarSchoolBuildPopupView" => CreateLeaf1402(info), 
			"SolarSchoolChooseEndingView" => CreateLeaf1412(info), 
			"SolarSchoolConfirmPopupView" => CreateLeaf1400(info), 
			"SolarSchoolDayChangeLoadingView" => CreateLeaf1432(info), 
			"SolarSchoolEndingSummaryView" => CreateLeaf1413(info), 
			"SolarSchoolEntranceView" => CreateLeaf1411(info), 
			"SolarSchoolEventCheckView" => CreateLeaf1395(info), 
			"SolarSchoolEventPopupView" => CreateLeaf1409(info), 
			"SolarSchoolExamView" => CreateLeaf1410(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange38(string id, UiViewInfo info)
	{
		return id switch
		{
			"SolarSchoolFavorLevelUpPopupView" => CreateLeaf1403(info), 
			"SolarSchoolForumView" => CreateLeaf1416(info), 
			"SolarSchoolGalleryCgDetailView" => CreateLeaf1426(info), 
			"SolarSchoolGalleryEndingDetailView" => CreateLeaf1425(info), 
			"SolarSchoolGalleryOpDetailView" => CreateLeaf1427(info), 
			"SolarSchoolGalleryView" => CreateLeaf1424(info), 
			"SolarSchoolInfoOverviewView" => CreateLeaf1396(info), 
			"SolarSchoolJumpAccessPopupView" => CreateLeaf1405(info), 
			"SolarSchoolLetterView" => CreateLeaf1415(info), 
			"SolarSchoolLimitTimeRewardView" => CreateLeaf1423(info), 
			"SolarSchoolLoadingView" => CreateLeaf1430(info), 
			"SolarSchoolLocationChangeLoadingView" => CreateLeaf1433(info), 
			"SolarSchoolMonthSummaryView" => CreateLeaf1434(info), 
			"SolarSchoolNormalRewardView" => CreateLeaf1422(info), 
			"SolarSchoolPrizeDrawingTearView" => CreateLeaf1421(info), 
			"SolarSchoolPrizeDrawingView" => CreateLeaf1420(info), 
			"SolarSchoolQuestDetailView" => CreateLeaf1414(info), 
			"SolarSchoolRootView" => CreateLeaf1393(info), 
			"SolarSchoolSaveView" => CreateLeaf1429(info), 
			"SolarSchoolScheduleView" => CreateLeaf1394(info), 
			"SolarSchoolScratchTicketView" => CreateLeaf1428(info), 
			"SolarSchoolSettingView" => CreateLeaf1407(info), 
			"SolarSchoolShopView" => CreateLeaf1398(info), 
			"SolarSchoolSpecialBehaviorAcceptView" => CreateLeaf1401(info), 
			"SolarSchoolTipsPopupView" => CreateLeaf1399(info), 
			"SolarSchoolUnlockItemPopupView" => CreateLeaf1404(info), 
			"SolarSchoolUpgradePopupView" => CreateLeaf1431(info), 
			"SolarSchoolVisualNovelCenterTextView" => CreateLeaf75(info), 
			"SolarSchoolVisualNovelChoiceView" => CreateLeaf62(info), 
			"SolarSchoolVisualNovelDialogueView" => CreateLeaf1418(info), 
			"SolarSchoolVisualNovelReviewView" => CreateLeaf74(info), 
			"SolarSchoolVolumeView" => CreateLeaf1408(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange39(string id, UiViewInfo info)
	{
		return id switch
		{
			"SolarSpeedResultView" => CreateLeaf598(info), 
			"SolarSpeedRewardView" => CreateLeaf599(info), 
			"SortView" => CreateLeaf426(info), 
			"SoundAreaPlayTips" => CreateLeaf465(info), 
			"SpecialItemSummonShowView" => CreateLeaf916(info), 
			"SpecialTransitionView" => CreateLeaf911(info), 
			"SplineConstrainedDrag" => CreateLeaf1262(info), 
			"Spring25DialogueView" => CreateLeaf536(info), 
			"Spring25EnvelopeView" => CreateLeaf537(info), 
			"Spring25InfoView" => CreateLeaf538(info), 
			"Spring25LetterListView" => CreateLeaf539(info), 
			"Spring25MainView" => CreateLeaf540(info), 
			"Spring26ActivityOpenView" => CreateLeaf1125(info), 
			"Spring26AlbumPropView" => CreateLeaf1011(info), 
			"Spring26AlbumView" => CreateLeaf1008(info), 
			"Spring26AtmosphereLevelUpView" => CreateLeaf1120(info), 
			"Spring26AtmosphereLevelView" => CreateLeaf1116(info), 
			"Spring26BrochureCompletedView" => CreateLeaf1010(info), 
			"Spring26BrochureDetailView" => CreateLeaf1009(info), 
			"Spring26BrochureView" => CreateLeaf1007(info), 
			"Spring26GameplayEntryView" => CreateLeaf1122(info), 
			"Spring26LoadingView" => CreateLeaf1119(info), 
			"Spring26PhantomExhibitView" => CreateLeaf1124(info), 
			"Spring26QuestView" => CreateLeaf1118(info), 
			"Spring26RewardView" => CreateLeaf1117(info), 
			"Spring26RoleSelectView" => CreateLeaf1126(info), 
			"Spring26UnlockView" => CreateLeaf1121(info), 
			"Spring26WeaponExhibitView" => CreateLeaf1123(info), 
			"SubPackageDownLoadClearTipsView" => CreateLeaf1001(info), 
			"SubPackageDownLoadFreeSpaceTipsView" => CreateLeaf1000(info), 
			"SubPackageDownLoadMobileClearPopView" => CreateLeaf1002(info), 
			"SubPackageDownLoadView" => CreateLeaf999(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange40(string id, UiViewInfo info)
	{
		return id switch
		{
			"SummaryPopView" => CreateLeaf72(info), 
			"SundialControlView" => CreateLeaf60(info), 
			"SurvivorsAttributeDetailView" => CreateLeaf967(info), 
			"SurvivorsCardTips" => CreateLeaf966(info), 
			"SurvivorsHandbookView" => CreateLeaf957(info), 
			"SurvivorsLevelDetailView" => CreateLeaf968(info), 
			"SurvivorsRogueActivityUnlockView" => CreateLeaf416(info), 
			"SurvivorsRogueEvolveView" => CreateLeaf959(info), 
			"SurvivorsRogueExitView" => CreateLeaf965(info), 
			"SurvivorsRogueGeneralObtainView" => CreateLeaf960(info), 
			"SurvivorsRogueMainView" => CreateLeaf964(info), 
			"SurvivorsRogueRewardView" => CreateLeaf963(info), 
			"SurvivorsRogueSettleExternalView" => CreateLeaf962(info), 
			"SurvivorsRogueSettleView" => CreateLeaf961(info), 
			"SurvivorsRogueShopView" => CreateLeaf958(info), 
			"SurvivorsTabMainView" => CreateLeaf969(info), 
			"SurvivorsTalentTreeView" => CreateLeaf954(info), 
			"SurvivorsTalentUnlockView" => CreateLeaf955(info), 
			"SurvivorsTeamEditView" => CreateLeaf956(info), 
			"SurvivorsWeaponAttributeView" => CreateLeaf971(info), 
			"SurvivorsWeaponUnlockView" => CreateLeaf970(info), 
			"SwordControlFlightView" => CreateLeaf1352(info), 
			"SwordControlGroundView" => CreateLeaf1351(info), 
			"SynthesisTipsInfoView" => CreateLeaf996(info), 
			"TaskEndTips" => CreateLeaf273(info), 
			"TeamRoleSelectView" => CreateLeaf10(info), 
			"TeamSceneRoleSelectView" => CreateLeaf11(info), 
			"TeamTeleportFloatTips" => CreateLeaf261(info), 
			"TermExplanationCenterView" => CreateLeaf742(info), 
			"TermExplanationSideView" => CreateLeaf742(info), 
			"TetrisGameLoading" => CreateLeaf903(info), 
			"TetrisGameView" => CreateLeaf901(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange41(string id, UiViewInfo info)
	{
		return id switch
		{
			"TetrisLevelDetailView" => CreateLeaf1154(info), 
			"TetrisLoadingView" => CreateLeaf1161(info), 
			"TetrisPlayView" => CreateLeaf1153(info), 
			"TetrisSelectLevelView" => CreateLeaf1155(info), 
			"TetrisSettlementView" => CreateLeaf902(info), 
			"TetrisTipsEndLessEndView" => CreateLeaf1159(info), 
			"TetrisTipsEndLessStartView" => CreateLeaf1160(info), 
			"TetrisTipsLoseView" => CreateLeaf1158(info), 
			"TetrisTipsTargetView" => CreateLeaf1157(info), 
			"TetrisTipsWinView" => CreateLeaf1156(info), 
			"TextLanguageSettingView" => CreateLeaf162(info), 
			"Theme26MainView" => CreateLeaf878(info), 
			"Theme26StageTaskView" => CreateLeaf879(info), 
			"Theme26UnlockTipView" => CreateLeaf877(info), 
			"TimeOfDayLoadingView" => CreateLeaf127(info), 
			"TimeOfDaySecondView" => CreateLeaf210(info), 
			"TimeOfDayView" => CreateLeaf126(info), 
			"TimeTrackControlView" => CreateLeaf54(info), 
			"ToolWindowView" => CreateLeaf298(info), 
			"TotalTopUp37VideoFullScreenView" => CreateLeaf1150(info), 
			"TotalTopUpPickRoleRewardView" => CreateLeaf1149(info), 
			"TotalTopUpPreviewView" => CreateLeaf1148(info), 
			"TowerApplyFloorDataView" => CreateLeaf242(info), 
			"TowerChallengeFormationView" => CreateLeaf252(info), 
			"TowerDefenceInBattleTips" => CreateLeaf504(info), 
			"TowerDefenceReviveView" => CreateLeaf130(info), 
			"TowerDefenceWaveTipView" => CreateLeaf502(info), 
			"TowerDefenseLevelView" => CreateLeaf90(info), 
			"TowerDefensePhantomView" => CreateLeaf501(info), 
			"TowerDefensePopupView" => CreateLeaf686(info), 
			"TowerDefenseRankView" => CreateLeaf682(info), 
			"TowerDefenseRankViewV2" => CreateLeaf683(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange42(string id, UiViewInfo info)
	{
		return id switch
		{
			"TowerDefenseRewardView" => CreateLeaf684(info), 
			"TowerDefenseSettleView" => CreateLeaf685(info), 
			"TowerDefenseStrengthenTipsView" => CreateLeaf503(info), 
			"TowerDetailView" => CreateLeaf244(info), 
			"TowerFloorDetailView" => CreateLeaf249(info), 
			"TowerFloorView" => CreateLeaf243(info), 
			"TowerGuideView" => CreateLeaf250(info), 
			"TowerNormalView" => CreateLeaf240(info), 
			"TowerOverLockUnlockView" => CreateLeaf251(info), 
			"TowerRecommendView" => CreateLeaf247(info), 
			"TowerResetView" => CreateLeaf246(info), 
			"TowerReviewView" => CreateLeaf248(info), 
			"TowerRewardView" => CreateLeaf241(info), 
			"TowerUnlockView" => CreateLeaf251(info), 
			"TowerVariationView" => CreateLeaf245(info), 
			"TransitionPopupView" => CreateLeaf69(info), 
			"TrapDefenseActivityUnlockView" => CreateLeaf416(info), 
			"TrapDefenseBdBuffGetView" => CreateLeaf796(info), 
			"TrapDefenseBdBuffSelectView" => CreateLeaf795(info), 
			"TrapDefenseBdBuffStrengthenView" => CreateLeaf797(info), 
			"TrapDefenseBdQualityView" => CreateLeaf794(info), 
			"TrapDefenseBdSumView" => CreateLeaf793(info), 
			"TrapDefenseBuildingDevelopBranchSelectView" => CreateLeaf804(info), 
			"TrapDefenseBuildingDevelopMainView" => CreateLeaf802(info), 
			"TrapDefenseBuildingDevelopPreviewView" => CreateLeaf803(info), 
			"TrapDefenseBuildingGangsInfoView" => CreateLeaf809(info), 
			"TrapDefenseBuildingMachineInfoView" => CreateLeaf808(info), 
			"TrapDefenseCountDownTips" => CreateLeaf806(info), 
			"TrapDefenseEventBossComingTips" => CreateLeaf924(info), 
			"TrapDefenseEventShopOpenTips" => CreateLeaf799(info), 
			"TrapDefenseEventTerrainChangeTips" => CreateLeaf800(info), 
			"TrapDefenseFixedRewardView" => CreateLeaf813(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange43(string id, UiViewInfo info)
	{
		return id switch
		{
			"TrapDefenseMainLevelView" => CreateLeaf814(info), 
			"TrapDefenseMainView" => CreateLeaf812(info), 
			"TrapDefenseMapView" => CreateLeaf816(info), 
			"TrapDefenseMonsterView" => CreateLeaf810(info), 
			"TrapDefensePauseView" => CreateLeaf805(info), 
			"TrapDefenseResultView" => CreateLeaf807(info), 
			"TrapDefenseRewardView" => CreateLeaf801(info), 
			"TrapDefenseRougeLevelView" => CreateLeaf815(info), 
			"TrapDefenseRoundTips" => CreateLeaf798(info), 
			"TrapDefenseShopView" => CreateLeaf817(info), 
			"TrapDefenseTalentTreeView" => CreateLeaf811(info), 
			"TrapDefenseTransitionView" => CreateLeaf925(info), 
			"TravelLevelTipsView" => CreateLeaf542(info), 
			"TuningStandView" => CreateLeaf505(info), 
			"TurntableControlView" => CreateLeaf59(info), 
			"TutorialPopView" => CreateLeaf217(info), 
			"TutorialView" => CreateLeaf217(info), 
			"UidView" => CreateLeaf159(info), 
			"UnOpenedAreaCountDownFloatTips" => CreateLeaf262(info), 
			"UseBuffItemView" => CreateLeaf154(info), 
			"UseReviveItemView" => CreateLeaf333(info), 
			"VersionPreheatQuestDetailView" => CreateLeaf534(info), 
			"VersionPreheatVoteView" => CreateLeaf535(info), 
			"VideoPromptView" => CreateLeaf77(info), 
			"VideoView" => CreateLeaf157(info), 
			"VillageInfrBuildFinishTipView" => CreateLeaf989(info), 
			"VillageInfrBuildInfoView" => CreateLeaf991(info), 
			"VillageInfrMainView" => CreateLeaf987(info), 
			"VillageInfrNewTipsView" => CreateLeaf992(info), 
			"VillageInfrTaskMainView" => CreateLeaf988(info), 
			"VillageInfrWorldBuildView" => CreateLeaf990(info), 
			"VisionAssembleInputView" => CreateLeaf439(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange44(string id, UiViewInfo info)
	{
		return id switch
		{
			"VisionAssembleView" => CreateLeaf209(info), 
			"VisionDirectionalFusionSelectTargetView" => CreateLeaf906(info), 
			"VisionEquipmentView" => CreateLeaf203(info), 
			"VisionFilterView" => CreateLeaf425(info), 
			"VisionIntensifyView" => CreateLeaf204(info), 
			"VisionLevelUpSettingPopView" => CreateLeaf216(info), 
			"VisionNewRecommendPreviewView" => CreateLeaf207(info), 
			"VisionNewRecommendView" => CreateLeaf206(info), 
			"VisionRecommendView" => CreateLeaf205(info), 
			"VisionRecoveryBatchResultView" => CreateLeaf492(info), 
			"VisionRecoveryResultView" => CreateLeaf491(info), 
			"VisionRefineAttributeSelectView" => CreateLeaf493(info), 
			"VisionRefineResultView" => CreateLeaf494(info), 
			"VisionRefineSubResultView" => CreateLeaf913(info), 
			"VisionSettlementFloatTips" => CreateLeaf1066(info), 
			"VisionSkinView" => CreateLeaf208(info), 
			"VoiceLanguageDownloadView" => CreateLeaf163(info), 
			"VoiceLanguageSelectView" => CreateLeaf164(info), 
			"VolumeView" => CreateLeaf123(info), 
			"VulkanSetView" => CreateLeaf299(info), 
			"WeaponBreachSuccessView" => CreateLeaf85(info), 
			"WeaponHandBookView" => CreateLeaf308(info), 
			"WeaponPreviewView" => CreateLeaf83(info), 
			"WeaponReplaceView" => CreateLeaf84(info), 
			"WeaponResonanceSuccessView" => CreateLeaf86(info), 
			"WeaponRootView" => CreateLeaf82(info), 
			"WeaponSkinShowView" => CreateLeaf919(info), 
			"WeatherCentralMainView" => CreateLeaf1021(info), 
			"WeatherUnlockTips" => CreateLeaf1022(info), 
			"WeeklyRogueActivityView" => CreateLeaf392(info), 
			"WeeklyRogueAttributeDetailView" => CreateLeaf231(info), 
			"WeeklyRogueEnvironmentTips" => CreateLeaf202(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange45(string id, UiViewInfo info)
	{
		return id switch
		{
			"WeeklyRogueExitTips" => CreateLeaf420(info), 
			"WeeklyRogueExtraRoomConfirmView" => CreateLeaf396(info), 
			"WeeklyRogueInfo" => CreateLeaf389(info), 
			"WeeklyRoguePhantomRewardView" => CreateLeaf905(info), 
			"WeeklyRogueResultCheckView" => CreateLeaf421(info), 
			"WeeklyRogueRewardPreviewView" => CreateLeaf395(info), 
			"WeeklyRogueRoleSelectView" => CreateLeaf393(info), 
			"WeeklyRogueSelectArtifactView" => CreateLeaf394(info), 
			"WeeklyRogueSelectToken" => CreateLeaf390(info), 
			"WeeklyRogueSettleView" => CreateLeaf419(info), 
			"WeeklyRogueShop" => CreateLeaf391(info), 
			"WheelTowerBossBuffTip" => CreateLeaf1097(info), 
			"WheelTowerBossHandBookView" => CreateLeaf1093(info), 
			"WheelTowerBuffSelectView" => CreateLeaf1079(info), 
			"WheelTowerCoverRecordPopupView" => CreateLeaf1099(info), 
			"WheelTowerEnhanceRoleView" => CreateLeaf1090(info), 
			"WheelTowerLimitRewardView" => CreateLeaf1094(info), 
			"WheelTowerLoadingView" => CreateLeaf1091(info), 
			"WheelTowerMainView" => CreateLeaf1086(info), 
			"WheelTowerMedalDetailView" => CreateLeaf1101(info), 
			"WheelTowerMedalRuleView" => CreateLeaf1105(info), 
			"WheelTowerModeDetailView" => CreateLeaf1087(info), 
			"WheelTowerModeSelectView" => CreateLeaf1081(info), 
			"WheelTowerPrepareView" => CreateLeaf1088(info), 
			"WheelTowerRecommendView" => CreateLeaf1095(info), 
			"WheelTowerRecordPopup" => CreateLeaf1084(info), 
			"WheelTowerRecordView" => CreateLeaf1089(info), 
			"WheelTowerResultView" => CreateLeaf1082(info), 
			"WheelTowerReviewView" => CreateLeaf1100(info), 
			"WheelTowerRewardView" => CreateLeaf1083(info), 
			"WheelTowerRoundSelectView" => CreateLeaf1078(info), 
			"WheelTowerRoundTipsView" => CreateLeaf1085(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateRange46(string id, UiViewInfo info)
	{
		return id switch
		{
			"WheelTowerScoreLevelRuleView" => CreateLeaf1096(info), 
			"WheelTowerSeasonMedalView" => CreateLeaf1102(info), 
			"WheelTowerSeasonOverviewView" => CreateLeaf1103(info), 
			"WheelTowerSeasonReviewView" => CreateLeaf1104(info), 
			"WheelTowerSeasonRewardView" => CreateLeaf1098(info), 
			"WheelTowerSettlementView" => CreateLeaf1092(info), 
			"WheelTowerTeamSelectView" => CreateLeaf1080(info), 
			"WhiteCatWarningTips" => CreateLeaf552(info), 
			"WorldLevelChangeConfirmView" => CreateLeaf134(info), 
			"WorldLevelInfoView" => CreateLeaf133(info), 
			"WorldLevelUpView" => CreateLeaf132(info), 
			"WorldMapView" => CreateLeaf2(info), 
			"WriteLetterView" => CreateLeaf1281(info), 
			"WuWaGoPauseView" => CreateLeaf1316(info), 
			"WuWaGoPopupView" => CreateLeaf1317(info), 
			"WuWaGoView" => CreateLeaf1315(info), 
			"WuWuLogisticsMissionView" => CreateLeaf900(info), 
			"XiaKongQteView" => CreateLeaf360(info), 
			"YouHuQteView" => CreateLeaf359(info), 
			_ => throw new InvalidOperationException("Unknown UI factory id: " + id), 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf0(UiViewInfo info)
	{
		return new BattleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1(UiViewInfo info)
	{
		return new MailBoxView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf2(UiViewInfo info)
	{
		return new WorldMapView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf3(UiViewInfo info)
	{
		return new RoleRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf4(UiViewInfo info)
	{
		return new RoleBreachView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf5(UiViewInfo info)
	{
		return new LoginQueueTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf6(UiViewInfo info)
	{
		return new RoleLevelUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf7(UiViewInfo info)
	{
		return new RoleSelectionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf8(UiViewInfo info)
	{
		return new RoleNewJoinView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf9(UiViewInfo info)
	{
		return new RoleNewJoinTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf10(UiViewInfo info)
	{
		return new TeamRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf11(UiViewInfo info)
	{
		return new TeamSceneRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf12(UiViewInfo info)
	{
		return new MultiTeamRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf13(UiViewInfo info)
	{
		return new QuickRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf14(UiViewInfo info)
	{
		return new PersonalQuickRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf15(UiViewInfo info)
	{
		return new ShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf16(UiViewInfo info)
	{
		return new AreaView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf17(UiViewInfo info)
	{
		return new BcView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf18(UiViewInfo info)
	{
		return new LoginOfficialView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf19(UiViewInfo info)
	{
		return new SdkPayProductInformationView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf20(UiViewInfo info)
	{
		return new SdkMailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf21(UiViewInfo info)
	{
		return new SdkLoginView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf22(UiViewInfo info)
	{
		return new SdkTipsPopUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf23(UiViewInfo info)
	{
		return new SdkEnterTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf24(UiViewInfo info)
	{
		return new SdkTipsMiddlePopUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf25(UiViewInfo info)
	{
		return new SdkLoadPopUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf26(UiViewInfo info)
	{
		return new LoginDebugPlayerNameView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf27(UiViewInfo info)
	{
		return new ItemTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf28(UiViewInfo info)
	{
		return new QuestView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf29(UiViewInfo info)
	{
		return new NewItemTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf30(UiViewInfo info)
	{
		return new PhantomTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf31(UiViewInfo info)
	{
		return new RoleFavorHintView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf32(UiViewInfo info)
	{
		return new RoleGiftSplashView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf33(UiViewInfo info)
	{
		return new FunctionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf34(UiViewInfo info)
	{
		return new ItemHintView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf35(UiViewInfo info)
	{
		return new Formation2D(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf36(UiViewInfo info)
	{
		return new Formation3D(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf37(UiViewInfo info)
	{
		return new BattleTeam2D(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf38(UiViewInfo info)
	{
		return new FormationEditView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf39(UiViewInfo info)
	{
		return new HelpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf40(UiViewInfo info)
	{
		return new InventoryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf41(UiViewInfo info)
	{
		return new PhantomManageView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf42(UiViewInfo info)
	{
		return new PhantomManageConfigSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf43(UiViewInfo info)
	{
		return new PhantomManageConfigRenameInputView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf44(UiViewInfo info)
	{
		return new DestroyPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf45(UiViewInfo info)
	{
		return new GuideTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf46(UiViewInfo info)
	{
		return new GuideTutorialView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf47(UiViewInfo info)
	{
		return new HelpGuideView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf48(UiViewInfo info)
	{
		return new SignalDeviceGuideView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf49(UiViewInfo info)
	{
		return new GuideFocusView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf50(UiViewInfo info)
	{
		return new GuideTutorialTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf51(UiViewInfo info)
	{
		return new ItemRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf52(UiViewInfo info)
	{
		return new AchievementRewardItemView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf53(UiViewInfo info)
	{
		return new CipherView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf54(UiViewInfo info)
	{
		return new TimeTrackControlView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf55(UiViewInfo info)
	{
		return new PickInteractionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf56(UiViewInfo info)
	{
		return new MView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf57(UiViewInfo info)
	{
		return new MazeTipsLoseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf58(UiViewInfo info)
	{
		return new MazeTipsWinView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf59(UiViewInfo info)
	{
		return new TurntableControlView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf60(UiViewInfo info)
	{
		return new SundialControlView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf61(UiViewInfo info)
	{
		return new PlotSubtitleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf62(UiViewInfo info)
	{
		return new SolarSchoolVisualNovelChoiceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf63(UiViewInfo info)
	{
		return new PlotView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf64(UiViewInfo info)
	{
		return new PlotViewHud(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf65(UiViewInfo info)
	{
		return new PlotViewGiantSubtitle(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf66(UiViewInfo info)
	{
		return new PlotTransitionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf67(UiViewInfo info)
	{
		return new PlotPhotoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf68(UiViewInfo info)
	{
		return new PlotLogoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf69(UiViewInfo info)
	{
		return new TransitionPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf70(UiViewInfo info)
	{
		return new PlotHintView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf71(UiViewInfo info)
	{
		return new MusicSubtitleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf72(UiViewInfo info)
	{
		return new SummaryPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf73(UiViewInfo info)
	{
		return new PlotReviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf74(UiViewInfo info)
	{
		return new SolarSchoolVisualNovelReviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf75(UiViewInfo info)
	{
		return new SolarSchoolVisualNovelCenterTextView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf76(UiViewInfo info)
	{
		return new AdmissionStudentCardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf77(UiViewInfo info)
	{
		return new VideoPromptView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf78(UiViewInfo info)
	{
		return new NetWorkMaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf79(UiViewInfo info)
	{
		return new PlayStationNetWorkMaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf80(UiViewInfo info)
	{
		return new CreateCharacterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf81(UiViewInfo info)
	{
		return new MingSuView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf82(UiViewInfo info)
	{
		return new WeaponRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf83(UiViewInfo info)
	{
		return new WeaponPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf84(UiViewInfo info)
	{
		return new WeaponReplaceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf85(UiViewInfo info)
	{
		return new WeaponBreachSuccessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf86(UiViewInfo info)
	{
		return new WeaponResonanceSuccessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf87(UiViewInfo info)
	{
		return new LoginStatusView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf88(UiViewInfo info)
	{
		return new LoginOfficialStatusView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf89(UiViewInfo info)
	{
		return new InstanceDungeonEntranceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf90(UiViewInfo info)
	{
		return new TowerDefenseLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf91(UiViewInfo info)
	{
		return new InstanceDungeonVictoryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf92(UiViewInfo info)
	{
		return new InstanceDungeonFailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf93(UiViewInfo info)
	{
		return new FoxFailureTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf94(UiViewInfo info)
	{
		return new InstanceDungeonRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf95(UiViewInfo info)
	{
		return new InstanceDungeonMonsterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf96(UiViewInfo info)
	{
		return new InstanceDungeonAreaView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf97(UiViewInfo info)
	{
		return new InstanceDungeonGuideView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf98(UiViewInfo info)
	{
		return new LordGymEntranceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf99(UiViewInfo info)
	{
		return new LordGymDifficultySelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf100(UiViewInfo info)
	{
		return new LordGymLordEntranceSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf101(UiViewInfo info)
	{
		return new LordGymChallengeFailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf102(UiViewInfo info)
	{
		return new LordGymChallengeRecordView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf103(UiViewInfo info)
	{
		return new LordGymThirdBossSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf104(UiViewInfo info)
	{
		return new LordGymThirdDifficultySelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf105(UiViewInfo info)
	{
		return new LordGymFirstBossSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf106(UiViewInfo info)
	{
		return new LordGymFirstDifficultySelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf107(UiViewInfo info)
	{
		return new LordGymSecondBossSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf108(UiViewInfo info)
	{
		return new LordGymSecondDifficultySelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf109(UiViewInfo info)
	{
		return new LordGymThird5BossSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf110(UiViewInfo info)
	{
		return new LordGymThird5DifficultySelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf111(UiViewInfo info)
	{
		return new LordGymThird5LittleLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf112(UiViewInfo info)
	{
		return new LordGymLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf113(UiViewInfo info)
	{
		return new LordGymThird5LoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf114(UiViewInfo info)
	{
		return new GameplayEnterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf115(UiViewInfo info)
	{
		return new GameplayFirstPassView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf116(UiViewInfo info)
	{
		return new SceneGameplayItemRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf117(UiViewInfo info)
	{
		return new QuestHintView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf118(UiViewInfo info)
	{
		return new AccessPathPcView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf119(UiViewInfo info)
	{
		return new RouletteMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf120(UiViewInfo info)
	{
		return new ConfirmBoxView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf121(UiViewInfo info)
	{
		return new RacingBetsConfirmBoxView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf122(UiViewInfo info)
	{
		return new InteractionHintView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf123(UiViewInfo info)
	{
		return new VolumeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf124(UiViewInfo info)
	{
		return new PowerView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf125(UiViewInfo info)
	{
		return new LevelUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf126(UiViewInfo info)
	{
		return new TimeOfDayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf127(UiViewInfo info)
	{
		return new TimeOfDayLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf128(UiViewInfo info)
	{
		return new ReviveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf129(UiViewInfo info)
	{
		return new MultiReviveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf130(UiViewInfo info)
	{
		return new TowerDefenceReviveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf131(UiViewInfo info)
	{
		return new ShareTimesReviveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf132(UiViewInfo info)
	{
		return new WorldLevelUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf133(UiViewInfo info)
	{
		return new WorldLevelInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf134(UiViewInfo info)
	{
		return new WorldLevelChangeConfirmView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf135(UiViewInfo info)
	{
		return new RogueBattleRoleAffixDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf136(UiViewInfo info)
	{
		return new RogueBattleShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf137(UiViewInfo info)
	{
		return new RogueBattleSelectTokenView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf138(UiViewInfo info)
	{
		return new RogueBattleRandomEventView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf139(UiViewInfo info)
	{
		return new RogueBattlePhantomSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf140(UiViewInfo info)
	{
		return new RogueBattleRoleBuffSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf141(UiViewInfo info)
	{
		return new RogueBattleRoleStarUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf142(UiViewInfo info)
	{
		return new RogueBattleBuyRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf143(UiViewInfo info)
	{
		return new RogueBattleSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf144(UiViewInfo info)
	{
		return new RogueBattleTeamEditView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf145(UiViewInfo info)
	{
		return new RogueBattleLinkUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf146(UiViewInfo info)
	{
		return new RogueBattleEnvironmentBuffView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf147(UiViewInfo info)
	{
		return new RogueBattleTokenSelectResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf148(UiViewInfo info)
	{
		return new RogueBattleMapHelpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf149(UiViewInfo info)
	{
		return new RogueBattleFallbackView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf150(UiViewInfo info)
	{
		return new GenericPromptView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf151(UiViewInfo info)
	{
		return new JoinTeamView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf152(UiViewInfo info)
	{
		return new MarqueeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf153(UiViewInfo info)
	{
		return new BattleSequenceQteView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf154(UiViewInfo info)
	{
		return new UseBuffItemView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf155(UiViewInfo info)
	{
		return new MenuView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf156(UiViewInfo info)
	{
		return new CommonKeySettingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf157(UiViewInfo info)
	{
		return new VideoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf158(UiViewInfo info)
	{
		return new LoginAgeTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf159(UiViewInfo info)
	{
		return new UidView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf160(UiViewInfo info)
	{
		return new NetWorkConfirmBoxView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf161(UiViewInfo info)
	{
		return new CommonSuccessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf162(UiViewInfo info)
	{
		return new TextLanguageSettingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf163(UiViewInfo info)
	{
		return new VoiceLanguageDownloadView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf164(UiViewInfo info)
	{
		return new VoiceLanguageSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf165(UiViewInfo info)
	{
		return new FriendView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf166(UiViewInfo info)
	{
		return new FriendProcessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf167(UiViewInfo info)
	{
		return new OnlineProcessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf168(UiViewInfo info)
	{
		return new FriendSearchView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf169(UiViewInfo info)
	{
		return new FriendBlackListView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf170(UiViewInfo info)
	{
		return new FriendApplyView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf171(UiViewInfo info)
	{
		return new FriendMultipleApplyView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf172(UiViewInfo info)
	{
		return new RouletteAssemblyView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf173(UiViewInfo info)
	{
		return new SelectedFriendChatView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf174(UiViewInfo info)
	{
		return new ChatView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf175(UiViewInfo info)
	{
		return new QuickChatView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf176(UiViewInfo info)
	{
		return new ChatOption(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf177(UiViewInfo info)
	{
		return new ChatExpressionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf178(UiViewInfo info)
	{
		return new OnlineHallView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf179(UiViewInfo info)
	{
		return new OnlineSettingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf180(UiViewInfo info)
	{
		return new OnlineSearchView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf181(UiViewInfo info)
	{
		return new OnlineApplyView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf182(UiViewInfo info)
	{
		return new OnlineMultipleApplyView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf183(UiViewInfo info)
	{
		return new OnlineChallengeApplyView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf184(UiViewInfo info)
	{
		return new OnlineMatchSuccessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf185(UiViewInfo info)
	{
		return new OnlineChallengeStateView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf186(UiViewInfo info)
	{
		return new InstanceMatchingConfirm(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf187(UiViewInfo info)
	{
		return new PayShopRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf188(UiViewInfo info)
	{
		return new GiftPackageDetailsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf189(UiViewInfo info)
	{
		return new CommonExchangeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf190(UiViewInfo info)
	{
		return new GachaMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf191(UiViewInfo info)
	{
		return new GachaResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf192(UiViewInfo info)
	{
		return new GachaScanView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf193(UiViewInfo info)
	{
		return new GachaSelectionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf194(UiViewInfo info)
	{
		return new GachaPoolDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf195(UiViewInfo info)
	{
		return new DrawMainViewNew(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf196(UiViewInfo info)
	{
		return new CalabashUpgradeSuccessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf197(UiViewInfo info)
	{
		return new PhantomBattleFettersView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf198(UiViewInfo info)
	{
		return new PhantomManagerConfigSharePopItem(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf199(UiViewInfo info)
	{
		return new PhantomManagerConfigResetPopItem(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf200(UiViewInfo info)
	{
		return new PhantomManagerConfigRemovePopItem(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf201(UiViewInfo info)
	{
		return new PhantomManagerConfigEditPopItem(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf202(UiViewInfo info)
	{
		return new WeeklyRogueEnvironmentTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf203(UiViewInfo info)
	{
		return new VisionEquipmentView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf204(UiViewInfo info)
	{
		return new VisionIntensifyView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf205(UiViewInfo info)
	{
		return new VisionRecommendView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf206(UiViewInfo info)
	{
		return new VisionNewRecommendView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf207(UiViewInfo info)
	{
		return new VisionNewRecommendPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf208(UiViewInfo info)
	{
		return new VisionSkinView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf209(UiViewInfo info)
	{
		return new VisionAssembleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf210(UiViewInfo info)
	{
		return new TimeOfDaySecondView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf211(UiViewInfo info)
	{
		return new PhonographView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf212(UiViewInfo info)
	{
		return new PhonographNewMusicView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf213(UiViewInfo info)
	{
		return new ExchangePopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf214(UiViewInfo info)
	{
		return new GameplayExchangePopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf215(UiViewInfo info)
	{
		return new PowerMagnificationRewardPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf216(UiViewInfo info)
	{
		return new VisionLevelUpSettingPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf217(UiViewInfo info)
	{
		return new TutorialView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf218(UiViewInfo info)
	{
		return new AdventureGuideView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf219(UiViewInfo info)
	{
		return new AcquireView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf220(UiViewInfo info)
	{
		return new InventoryGiftView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf221(UiViewInfo info)
	{
		return new InfoDisplayImgView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf222(UiViewInfo info)
	{
		return new InfoDisplayAttachmentBigImgView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf223(UiViewInfo info)
	{
		return new InfoDisplayTypeOneView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf224(UiViewInfo info)
	{
		return new InfoDisplayTypeTwoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf225(UiViewInfo info)
	{
		return new InfoDisplayTypeThreeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf226(UiViewInfo info)
	{
		return new InfoDisplayTypeFourView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf227(UiViewInfo info)
	{
		return new InfoDisplayTypeFourNewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf228(UiViewInfo info)
	{
		return new InfoDisplayTypeFiveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf229(UiViewInfo info)
	{
		return new MonthCardRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf230(UiViewInfo info)
	{
		return new AttributeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf231(UiViewInfo info)
	{
		return new RoleAttributeDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf232(UiViewInfo info)
	{
		return new RoleSkillTreeInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf233(UiViewInfo info)
	{
		return new RoleSkillInputView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf234(UiViewInfo info)
	{
		return new ReportView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf235(UiViewInfo info)
	{
		return new RoleFavorInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf236(UiViewInfo info)
	{
		return new RoleLangCustomView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf237(UiViewInfo info)
	{
		return new RoleLangRemoveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf238(UiViewInfo info)
	{
		return new RoleLangNetConfirmPop(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf239(UiViewInfo info)
	{
		return new FunctionOpenView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf240(UiViewInfo info)
	{
		return new TowerNormalView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf241(UiViewInfo info)
	{
		return new TowerRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf242(UiViewInfo info)
	{
		return new TowerApplyFloorDataView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf243(UiViewInfo info)
	{
		return new TowerFloorView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf244(UiViewInfo info)
	{
		return new TowerDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf245(UiViewInfo info)
	{
		return new TowerVariationView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf246(UiViewInfo info)
	{
		return new TowerResetView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf247(UiViewInfo info)
	{
		return new TowerRecommendView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf248(UiViewInfo info)
	{
		return new TowerReviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf249(UiViewInfo info)
	{
		return new TowerFloorDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf250(UiViewInfo info)
	{
		return new TowerGuideView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf251(UiViewInfo info)
	{
		return new TowerUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf252(UiViewInfo info)
	{
		return new TowerChallengeFormationView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf253(UiViewInfo info)
	{
		return new EventConditionFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf254(UiViewInfo info)
	{
		return new ChallengeAchieveFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf255(UiViewInfo info)
	{
		return new ChallengeWantedAchieveFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf256(UiViewInfo info)
	{
		return new ChallengeSuccessFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf257(UiViewInfo info)
	{
		return new ChallengeFailedFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf258(UiViewInfo info)
	{
		return new AdditionalTasksFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf259(UiViewInfo info)
	{
		return new DelegateCompletionFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf260(UiViewInfo info)
	{
		return new CountDownFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf261(UiViewInfo info)
	{
		return new TeamTeleportFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf262(UiViewInfo info)
	{
		return new UnOpenedAreaCountDownFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf263(UiViewInfo info)
	{
		return new CountDownChallengeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf264(UiViewInfo info)
	{
		return new LevelGamePlayPrepareCountDownView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf265(UiViewInfo info)
	{
		return new LevelGamePlayMotorPrepareCountDownView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf266(UiViewInfo info)
	{
		return new DungeonClearanceFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf267(UiViewInfo info)
	{
		return new DungeonAutoExitFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf268(UiViewInfo info)
	{
		return new ChapterDivideFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf269(UiViewInfo info)
	{
		return new ChapterBattleDeclarationTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf270(UiViewInfo info)
	{
		return new PrepareCountdownFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf271(UiViewInfo info)
	{
		return new ComboTeachingFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf272(UiViewInfo info)
	{
		return new DailyTaskEndFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf273(UiViewInfo info)
	{
		return new TaskEndTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf274(UiViewInfo info)
	{
		return new PunishReportView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf275(UiViewInfo info)
	{
		return new PunishReportSettlementView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf276(UiViewInfo info)
	{
		return new BattlePassMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf277(UiViewInfo info)
	{
		return new BattlePassBuyLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf278(UiViewInfo info)
	{
		return new BattlePassPayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf279(UiViewInfo info)
	{
		return new BattlePassUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf280(UiViewInfo info)
	{
		return new BattlePassUpLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf281(UiViewInfo info)
	{
		return new BattlePassFirstOpenView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf282(UiViewInfo info)
	{
		return new CookRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf283(UiViewInfo info)
	{
		return new CookLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf284(UiViewInfo info)
	{
		return new CookRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf285(UiViewInfo info)
	{
		return new CookPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf286(UiViewInfo info)
	{
		return new CookSuccessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf287(UiViewInfo info)
	{
		return new ComposeRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf288(UiViewInfo info)
	{
		return new LevelUpgradeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf289(UiViewInfo info)
	{
		return new ManufactureHelpRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf290(UiViewInfo info)
	{
		return new ForgingRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf291(UiViewInfo info)
	{
		return new RewardPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf292(UiViewInfo info)
	{
		return new RoleHandBookRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf293(UiViewInfo info)
	{
		return new HandBookRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf294(UiViewInfo info)
	{
		return new HandBookQuestPlotView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf295(UiViewInfo info)
	{
		return new ResolutionListView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf296(UiViewInfo info)
	{
		return new BrightnessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf297(UiViewInfo info)
	{
		return new LogUploadView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf298(UiViewInfo info)
	{
		return new ToolWindowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf299(UiViewInfo info)
	{
		return new VulkanSetView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf300(UiViewInfo info)
	{
		return new AdviceAllView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf301(UiViewInfo info)
	{
		return new AdviceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf302(UiViewInfo info)
	{
		return new AdviceSortWordSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf303(UiViewInfo info)
	{
		return new AdviceMutiSentenceSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf304(UiViewInfo info)
	{
		return new AdviceWordSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf305(UiViewInfo info)
	{
		return new AdviceExpressionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf306(UiViewInfo info)
	{
		return new AdviceInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf307(UiViewInfo info)
	{
		return new PhantomHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf308(UiViewInfo info)
	{
		return new WeaponHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf309(UiViewInfo info)
	{
		return new MonsterHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf310(UiViewInfo info)
	{
		return new ItemHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf311(UiViewInfo info)
	{
		return new AnimalHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf312(UiViewInfo info)
	{
		return new ChipHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf313(UiViewInfo info)
	{
		return new NounHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf314(UiViewInfo info)
	{
		return new HandBookPhotoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf315(UiViewInfo info)
	{
		return new GeographyHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf316(UiViewInfo info)
	{
		return new HandBookQuestView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf317(UiViewInfo info)
	{
		return new HandBookEntranceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf318(UiViewInfo info)
	{
		return new PhotographView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf319(UiViewInfo info)
	{
		return new PhotographSetupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf320(UiViewInfo info)
	{
		return new PhotoSaveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf321(UiViewInfo info)
	{
		return new FightPhotographView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf322(UiViewInfo info)
	{
		return new FightPhotoMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf323(UiViewInfo info)
	{
		return new FightPhotoRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf324(UiViewInfo info)
	{
		return new FightPhotoResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf325(UiViewInfo info)
	{
		return new FightPhotoUnlockTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf326(UiViewInfo info)
	{
		return new FightPhotoEventTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf327(UiViewInfo info)
	{
		return new FightPhotoFocusView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf328(UiViewInfo info)
	{
		return new FightPhotoLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf329(UiViewInfo info)
	{
		return new FightPhotoSaveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf330(UiViewInfo info)
	{
		return new CaptureCollectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf331(UiViewInfo info)
	{
		return new PhotoCameraView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf332(UiViewInfo info)
	{
		return new PhotoMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf333(UiViewInfo info)
	{
		return new ReviveItemView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf334(UiViewInfo info)
	{
		return new PhantomBattleFettersObtainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf335(UiViewInfo info)
	{
		return new CalabashUnlockItemView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf336(UiViewInfo info)
	{
		return new BattleUiSetView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf337(UiViewInfo info)
	{
		return new CommonTouchUiEditView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf338(UiViewInfo info)
	{
		return new AchievementMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf339(UiViewInfo info)
	{
		return new AchievementDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf340(UiViewInfo info)
	{
		return new AchievementCompleteTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf341(UiViewInfo info)
	{
		return new AchievementFinishView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf342(UiViewInfo info)
	{
		return new ExploreProgressView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf343(UiViewInfo info)
	{
		return new RoleBreachSuccessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf344(UiViewInfo info)
	{
		return new LoginServerView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf345(UiViewInfo info)
	{
		return new RoleGenderChangeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf346(UiViewInfo info)
	{
		return new RemainStarWarningFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf347(UiViewInfo info)
	{
		return new RogueSilentAreaFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf348(UiViewInfo info)
	{
		return new ActivityCorniceMeetingSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf349(UiViewInfo info)
	{
		return new RoleElementView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf350(UiViewInfo info)
	{
		return new ComboTeachingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf351(UiViewInfo info)
	{
		return new PersonalOptionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf352(UiViewInfo info)
	{
		return new PersonalRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf353(UiViewInfo info)
	{
		return new PersonalBirthView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf354(UiViewInfo info)
	{
		return new PersonalEditView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf355(UiViewInfo info)
	{
		return new PersonalRoleShowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf356(UiViewInfo info)
	{
		return new PersonalCardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf357(UiViewInfo info)
	{
		return new FrozenQteView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf358(UiViewInfo info)
	{
		return new InteractQteView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf359(UiViewInfo info)
	{
		return new YouHuQteView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf360(UiViewInfo info)
	{
		return new XiaKongQteView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf361(UiViewInfo info)
	{
		return new FreeRunningQteView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf362(UiViewInfo info)
	{
		return new CommonQteSingleClickView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf363(UiViewInfo info)
	{
		return new CommonQteNoIconSingleClickView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf364(UiViewInfo info)
	{
		return new CommonQteContinuousClickView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf365(UiViewInfo info)
	{
		return new CommonQteLongPressView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf366(UiViewInfo info)
	{
		return new CommonQteNoIconLongPressView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf367(UiViewInfo info)
	{
		return new CommonActivityView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf368(UiViewInfo info)
	{
		return new ActivityDirectTrainProView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf369(UiViewInfo info)
	{
		return new DirectTrainDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf370(UiViewInfo info)
	{
		return new ActivityRewardPopUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf371(UiViewInfo info)
	{
		return new LongShanView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf372(UiViewInfo info)
	{
		return new LongShanUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf373(UiViewInfo info)
	{
		return new ActivityRunView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf374(UiViewInfo info)
	{
		return new ActivityRunSuccessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf375(UiViewInfo info)
	{
		return new ActivityRunFailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf376(UiViewInfo info)
	{
		return new BossRushMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf377(UiViewInfo info)
	{
		return new BossRushBuffSelectInGameView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf378(UiViewInfo info)
	{
		return new ActivityTurntableRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf379(UiViewInfo info)
	{
		return new ActivityUnlockTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf380(UiViewInfo info)
	{
		return new RoleIntroductionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf381(UiViewInfo info)
	{
		return new ActivityConditionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf382(UiViewInfo info)
	{
		return new CommonConditionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf383(UiViewInfo info)
	{
		return new CommonRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf384(UiViewInfo info)
	{
		return new QuestRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf385(UiViewInfo info)
	{
		return new ActivityCorniceMeetingMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf386(UiViewInfo info)
	{
		return new ExploreLevelRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf387(UiViewInfo info)
	{
		return new BattlePassExtraRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf388(UiViewInfo info)
	{
		return new CompositeRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf389(UiViewInfo info)
	{
		return new WeeklyRogueInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf390(UiViewInfo info)
	{
		return new WeeklyRogueSelectTokenView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf391(UiViewInfo info)
	{
		return new WeeklyRogueShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf392(UiViewInfo info)
	{
		return new WeeklyRogueActivityView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf393(UiViewInfo info)
	{
		return new WeeklyRogueRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf394(UiViewInfo info)
	{
		return new WeeklyRogueSelectArtifactView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf395(UiViewInfo info)
	{
		return new WeeklyRogueRewardPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf396(UiViewInfo info)
	{
		return new WeeklyRogueExtraRoomConfirmView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf397(UiViewInfo info)
	{
		return new PhantomSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf398(UiViewInfo info)
	{
		return new PhantomReplaceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf399(UiViewInfo info)
	{
		return new PhantomSelectResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf400(UiViewInfo info)
	{
		return new RoleBuffSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf401(UiViewInfo info)
	{
		return new RoleReplaceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf402(UiViewInfo info)
	{
		return new RoleSelectResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf403(UiViewInfo info)
	{
		return new RoguelikeSkillOverView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf404(UiViewInfo info)
	{
		return new RoguelikeRandomEventView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf405(UiViewInfo info)
	{
		return new CommonSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf406(UiViewInfo info)
	{
		return new CommonSelectResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf407(UiViewInfo info)
	{
		return new EventResultViewOneByOne(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf408(UiViewInfo info)
	{
		return new EventResultViewAll(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf409(UiViewInfo info)
	{
		return new RoguelikeUnlockTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf410(UiViewInfo info)
	{
		return new DreamLinkDungeonView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf411(UiViewInfo info)
	{
		return new DreamLinkMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf412(UiViewInfo info)
	{
		return new DreamLinkWhiteCatView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf413(UiViewInfo info)
	{
		return new DreamLinkWorldRunView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf414(UiViewInfo info)
	{
		return new DreamLinkRewardViewEnergy(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf415(UiViewInfo info)
	{
		return new DreamLinkRewardViewLimit(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf416(UiViewInfo info)
	{
		return new ActivityGeneralTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf417(UiViewInfo info)
	{
		return new ExploreRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf418(UiViewInfo info)
	{
		return new DreamLinkWhiteCatSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf419(UiViewInfo info)
	{
		return new WeeklyRogueSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf420(UiViewInfo info)
	{
		return new WeeklyRogueExitPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf421(UiViewInfo info)
	{
		return new WeeklyRogueResultCheckView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf422(UiViewInfo info)
	{
		return new ActivityInstanceEntranceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf423(UiViewInfo info)
	{
		return new CommunicateView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf424(UiViewInfo info)
	{
		return new FilterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf425(UiViewInfo info)
	{
		return new VisionFilterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf426(UiViewInfo info)
	{
		return new SortView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf427(UiViewInfo info)
	{
		return new ItemSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf428(UiViewInfo info)
	{
		return new SignalDecodeViewV2(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf429(UiViewInfo info)
	{
		return new SignalDeviceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf430(UiViewInfo info)
	{
		return new SignalDeviceChasingMoonView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf431(UiViewInfo info)
	{
		return new QuestFailRangeTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf432(UiViewInfo info)
	{
		return new CalabashRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf433(UiViewInfo info)
	{
		return new RoleLevelUpSuccessAttributeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf434(UiViewInfo info)
	{
		return new RoleLevelUpSuccessEffectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf435(UiViewInfo info)
	{
		return new CommonSingleInputView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf436(UiViewInfo info)
	{
		return new CommonModifyNameInputView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf437(UiViewInfo info)
	{
		return new CommonMultiInputView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf438(UiViewInfo info)
	{
		return new CdKeyInputView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf439(UiViewInfo info)
	{
		return new VisionAssembleInputView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf440(UiViewInfo info)
	{
		return new PingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf441(UiViewInfo info)
	{
		return new RoadBookMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf442(UiViewInfo info)
	{
		return new RoadBookTravelTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf443(UiViewInfo info)
	{
		return new RoadBookPhantomTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf444(UiViewInfo info)
	{
		return new RoadBookVehicleTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf445(UiViewInfo info)
	{
		return new RoadBookLevelTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf446(UiViewInfo info)
	{
		return new RogueInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf447(UiViewInfo info)
	{
		return new RoguelikeShop(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf448(UiViewInfo info)
	{
		return new RoguelikeSelectRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf449(UiViewInfo info)
	{
		return new RoguelikeBossChallengeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf450(UiViewInfo info)
	{
		return new RoguelikeBossChallengeBuffDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf451(UiViewInfo info)
	{
		return new RoguelikeSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf452(UiViewInfo info)
	{
		return new RoguelikeExitTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf453(UiViewInfo info)
	{
		return new RoguelikeRoomFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf454(UiViewInfo info)
	{
		return new RoguelikeSkillView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf455(UiViewInfo info)
	{
		return new RoguelikeActivityView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf456(UiViewInfo info)
	{
		return new RoguelikeMemoryPlaceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf457(UiViewInfo info)
	{
		return new RoguelikeTokenOverView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf458(UiViewInfo info)
	{
		return new RoguelikeAchievementView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf459(UiViewInfo info)
	{
		return new RoguelikeInstanceEntrySelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf460(UiViewInfo info)
	{
		return new RogueCharacterRoomSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf461(UiViewInfo info)
	{
		return new LoginDebugView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf462(UiViewInfo info)
	{
		return new BattleFloatTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf463(UiViewInfo info)
	{
		return new RoguelikeSpecialDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf464(UiViewInfo info)
	{
		return new RoguelikeSelectSpecialView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf465(UiViewInfo info)
	{
		return new SoundAreaPlayTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf466(UiViewInfo info)
	{
		return new MemoryFragmentMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf467(UiViewInfo info)
	{
		return new ObtainFragmentView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf468(UiViewInfo info)
	{
		return new MemoryDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf469(UiViewInfo info)
	{
		return new FragmentedCluesView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf470(UiViewInfo info)
	{
		return new LoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf471(UiViewInfo info)
	{
		return new RacingBetsLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf472(UiViewInfo info)
	{
		return new RoleLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf473(UiViewInfo info)
	{
		return new ExploreDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf474(UiViewInfo info)
	{
		return new MapAreaShowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf475(UiViewInfo info)
	{
		return new MapExploreDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf476(UiViewInfo info)
	{
		return new MapPlayPointDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf477(UiViewInfo info)
	{
		return new MapExploreStoryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf478(UiViewInfo info)
	{
		return new ExploreLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf479(UiViewInfo info)
	{
		return new ExploreLevelPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf480(UiViewInfo info)
	{
		return new LordGymUnlockTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf481(UiViewInfo info)
	{
		return new DifficultUnlockTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf482(UiViewInfo info)
	{
		return new LordChallengeResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf483(UiViewInfo info)
	{
		return new ItemDeliverView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf484(UiViewInfo info)
	{
		return new NewMissionTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf485(UiViewInfo info)
	{
		return new QuestLockPreview(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf486(UiViewInfo info)
	{
		return new SilentAreaRewardPreviewPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf487(UiViewInfo info)
	{
		return new RoguelikeBlackFlowerPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf488(UiViewInfo info)
	{
		return new RepeatKeyTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf489(UiViewInfo info)
	{
		return new ChangeActionTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf490(UiViewInfo info)
	{
		return new ChangeModeTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf491(UiViewInfo info)
	{
		return new VisionRecoveryResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf492(UiViewInfo info)
	{
		return new VisionRecoveryBatchResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf493(UiViewInfo info)
	{
		return new VisionRefineAttributeSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf494(UiViewInfo info)
	{
		return new VisionRefineResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf495(UiViewInfo info)
	{
		return new PupuVillageCollectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf496(UiViewInfo info)
	{
		return new RoleTagDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf497(UiViewInfo info)
	{
		return new CollectItemView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf498(UiViewInfo info)
	{
		return new DarkCoastDeliveryMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf499(UiViewInfo info)
	{
		return new DarkCoastDeliveryLevelUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf500(UiViewInfo info)
	{
		return new RoleBreakPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf501(UiViewInfo info)
	{
		return new TowerDefensePhantomView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf502(UiViewInfo info)
	{
		return new TowerDefenseWaveTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf503(UiViewInfo info)
	{
		return new TowerDefenseStrengthenTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf504(UiViewInfo info)
	{
		return new TowerDefenseInBattleTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf505(UiViewInfo info)
	{
		return new TuningStandView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf506(UiViewInfo info)
	{
		return new MoonChasingMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf507(UiViewInfo info)
	{
		return new ActivityUnlockTipMoonChasingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf508(UiViewInfo info)
	{
		return new MoonChasingUnlockRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf509(UiViewInfo info)
	{
		return new BuildingTipsInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf510(UiViewInfo info)
	{
		return new BuildingLevelUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf511(UiViewInfo info)
	{
		return new ScratchTicketMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf512(UiViewInfo info)
	{
		return new BusinessMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf513(UiViewInfo info)
	{
		return new BusinessTipsTravelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf514(UiViewInfo info)
	{
		return new BusinessTipsShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf515(UiViewInfo info)
	{
		return new BusinessTipsBurstView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf516(UiViewInfo info)
	{
		return new BusinessTipsResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf517(UiViewInfo info)
	{
		return new BusinessTipsFinishView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf518(UiViewInfo info)
	{
		return new BusinessTipsPopularityUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf519(UiViewInfo info)
	{
		return new BusinessHelperView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf520(UiViewInfo info)
	{
		return new MoonChasingTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf521(UiViewInfo info)
	{
		return new RewardMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf522(UiViewInfo info)
	{
		return new MoonChasingHandbookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf523(UiViewInfo info)
	{
		return new MoonChasingMemoryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf524(UiViewInfo info)
	{
		return new MoonChasingMemoryDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf525(UiViewInfo info)
	{
		return new InstanceDungeonEntranceRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf526(UiViewInfo info)
	{
		return new MowingBuffView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf527(UiViewInfo info)
	{
		return new MowingRiskBuffTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf528(UiViewInfo info)
	{
		return new MowingBuffNewBuffTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf529(UiViewInfo info)
	{
		return new BlackCoastActivityMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf530(UiViewInfo info)
	{
		return new BlackCoastActivityTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf531(UiViewInfo info)
	{
		return new BlackCoastUnlockTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf532(UiViewInfo info)
	{
		return new RoleGrowingMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf533(UiViewInfo info)
	{
		return new RoleGrowingTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf534(UiViewInfo info)
	{
		return new VersionPreheatQuestDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf535(UiViewInfo info)
	{
		return new VersionPreheatVoteView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf536(UiViewInfo info)
	{
		return new Spring25DialogueView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf537(UiViewInfo info)
	{
		return new Spring25EnvelopeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf538(UiViewInfo info)
	{
		return new Spring25InfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf539(UiViewInfo info)
	{
		return new Spring25LetterListView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf540(UiViewInfo info)
	{
		return new Spring25MainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf541(UiViewInfo info)
	{
		return new MapTravelMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf542(UiViewInfo info)
	{
		return new TravelLevelTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf543(UiViewInfo info)
	{
		return new ExploreMissionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf544(UiViewInfo info)
	{
		return new MobileSwitchInputView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf545(UiViewInfo info)
	{
		return new ActivityRegressStartupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf546(UiViewInfo info)
	{
		return new ActivityRegressMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf547(UiViewInfo info)
	{
		return new ActivityRecommendView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf548(UiViewInfo info)
	{
		return new ActivityRegressQuestionnaireView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf549(UiViewInfo info)
	{
		return new ActivityRegressTaskMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf550(UiViewInfo info)
	{
		return new DigitalScreenaView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf551(UiViewInfo info)
	{
		return new DigitalScreenbView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf552(UiViewInfo info)
	{
		return new WhiteCatWarningFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf553(UiViewInfo info)
	{
		return new BlackCatWarningFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf554(UiViewInfo info)
	{
		return new BattleLinkView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf555(UiViewInfo info)
	{
		return new OperationPreferencesView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf556(UiViewInfo info)
	{
		return new MailBindView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf557(UiViewInfo info)
	{
		return new SkinRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf558(UiViewInfo info)
	{
		return new LifePointView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf559(UiViewInfo info)
	{
		return new CheckInteractionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf560(UiViewInfo info)
	{
		return new RecommendQualityView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf561(UiViewInfo info)
	{
		return new MowingTowerMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf562(UiViewInfo info)
	{
		return new MowingTowerBuffView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf563(UiViewInfo info)
	{
		return new MowingTowerRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf564(UiViewInfo info)
	{
		return new BigStuffedDollView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf565(UiViewInfo info)
	{
		return new FlySettlementView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf566(UiViewInfo info)
	{
		return new SkinObtainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf567(UiViewInfo info)
	{
		return new FlySkinObtainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf568(UiViewInfo info)
	{
		return new SkinShowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf569(UiViewInfo info)
	{
		return new SkinBuyDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf570(UiViewInfo info)
	{
		return new FlySkinBuyDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf571(UiViewInfo info)
	{
		return new DockyardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf572(UiViewInfo info)
	{
		return new DockyardWareHouseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf573(UiViewInfo info)
	{
		return new DockyardShopMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf574(UiViewInfo info)
	{
		return new DockyardInteractView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf575(UiViewInfo info)
	{
		return new FishingDockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf576(UiViewInfo info)
	{
		return new SailingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf577(UiViewInfo info)
	{
		return new ShipSkinView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf578(UiViewInfo info)
	{
		return new FishingQteView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf579(UiViewInfo info)
	{
		return new FishingQtePauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf580(UiViewInfo info)
	{
		return new FishingQteSuccessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf581(UiViewInfo info)
	{
		return new DockyardInteractFinishTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf582(UiViewInfo info)
	{
		return new FishingTechRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf583(UiViewInfo info)
	{
		return new FishingLevelUpTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf584(UiViewInfo info)
	{
		return new FishingWarningTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf585(UiViewInfo info)
	{
		return new FishingQuestView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf586(UiViewInfo info)
	{
		return new FishingHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf587(UiViewInfo info)
	{
		return new FishingTimeLimitView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf588(UiViewInfo info)
	{
		return new FishingHandBookRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf589(UiViewInfo info)
	{
		return new FishingLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf590(UiViewInfo info)
	{
		return new FishingTechLevelUpSuccessEffectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf591(UiViewInfo info)
	{
		return new FishingLevelUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf592(UiViewInfo info)
	{
		return new SkipMainQuestWindowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf593(UiViewInfo info)
	{
		return new ShipTogetherView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf594(UiViewInfo info)
	{
		return new HiddenBossWindow(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf595(UiViewInfo info)
	{
		return new ComposeCarryOnView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf596(UiViewInfo info)
	{
		return new LiuLiDaoLingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf597(UiViewInfo info)
	{
		return new GuYingXiongKaiView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf598(UiViewInfo info)
	{
		return new SolarSpeedResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf599(UiViewInfo info)
	{
		return new SolarSpeedRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf600(UiViewInfo info)
	{
		return new ShipTowerView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf601(UiViewInfo info)
	{
		return new RoleTowerActivityView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf602(UiViewInfo info)
	{
		return new RoleTowerLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf603(UiViewInfo info)
	{
		return new RoleTowerPrepareView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf604(UiViewInfo info)
	{
		return new RoleTowerMonsterDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf605(UiViewInfo info)
	{
		return new RoleTowerTokenView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf606(UiViewInfo info)
	{
		return new RoleTowerRankView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf607(UiViewInfo info)
	{
		return new RoleTowerLevelSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf608(UiViewInfo info)
	{
		return new RoleTowerRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf609(UiViewInfo info)
	{
		return new RoleTowerVisionDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf610(UiViewInfo info)
	{
		return new RoleTowerRolePropertyView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf611(UiViewInfo info)
	{
		return new RoleTowerMonsterSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf612(UiViewInfo info)
	{
		return new RoleTowerCountdownView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf613(UiViewInfo info)
	{
		return new RoleTowerWaveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf614(UiViewInfo info)
	{
		return new RoleTowerBossTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf615(UiViewInfo info)
	{
		return new RoleTowerBuffDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf616(UiViewInfo info)
	{
		return new RoleTowerPauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf617(UiViewInfo info)
	{
		return new RoleTowerSaveExitConfirmView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf618(UiViewInfo info)
	{
		return new RoleTowerFloorSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf619(UiViewInfo info)
	{
		return new RoleTowerStarUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf620(UiViewInfo info)
	{
		return new RoleTowerResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf621(UiViewInfo info)
	{
		return new RoleTowerTimeRecordView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf622(UiViewInfo info)
	{
		return new RoleTowerExitButtonView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf623(UiViewInfo info)
	{
		return new ShipTowerBuffView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf624(UiViewInfo info)
	{
		return new ShipTowerFightFinishView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf625(UiViewInfo info)
	{
		return new ShipTowerDescView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf626(UiViewInfo info)
	{
		return new ShipTowerResetView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf627(UiViewInfo info)
	{
		return new ShipTowerGetBuffView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf628(UiViewInfo info)
	{
		return new ShipTowerCoverView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf629(UiViewInfo info)
	{
		return new ShipTowerRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf630(UiViewInfo info)
	{
		return new ShipTowerPassBuffShowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf631(UiViewInfo info)
	{
		return new ShipTowerTeamRecommendView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf632(UiViewInfo info)
	{
		return new ShipTowerMonsterDescView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf633(UiViewInfo info)
	{
		return new ShipTowerRecordView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf634(UiViewInfo info)
	{
		return new ShipTowerReviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf635(UiViewInfo info)
	{
		return new ShipTowerCountDownView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf636(UiViewInfo info)
	{
		return new ShipTowerShowBuffView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf637(UiViewInfo info)
	{
		return new ShipTowerLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf638(UiViewInfo info)
	{
		return new ShipTowerWelcomeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf639(UiViewInfo info)
	{
		return new ShipTowerLevelInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf640(UiViewInfo info)
	{
		return new GravityFlipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf641(UiViewInfo info)
	{
		return new RacingBetsMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf642(UiViewInfo info)
	{
		return new RacingBetsRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf643(UiViewInfo info)
	{
		return new RacingBetsBettingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf644(UiViewInfo info)
	{
		return new RacingBetsMatchTableView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf645(UiViewInfo info)
	{
		return new RacingBetsGamePlayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf646(UiViewInfo info)
	{
		return new RacingBetsGamePlayPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf647(UiViewInfo info)
	{
		return new RacingBetsHistoryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf648(UiViewInfo info)
	{
		return new RacingBetsRankView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf649(UiViewInfo info)
	{
		return new RacingBetsDangoSkillView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf650(UiViewInfo info)
	{
		return new RacingBetsActivityRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf651(UiViewInfo info)
	{
		return new RacingBetsDungeonBeginTip(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf652(UiViewInfo info)
	{
		return new RacingBetsDangoSkillTip(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf653(UiViewInfo info)
	{
		return new RacingBetsDangoFrameTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf654(UiViewInfo info)
	{
		return new RacingBetsDungeonResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf655(UiViewInfo info)
	{
		return new RacingBetsDangoActivityOpenTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf656(UiViewInfo info)
	{
		return new DangoMonopolyMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf657(UiViewInfo info)
	{
		return new DangoMonopolyTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf658(UiViewInfo info)
	{
		return new DangoMonopolyRoundShowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf659(UiViewInfo info)
	{
		return new DangoMonopolyResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf660(UiViewInfo info)
	{
		return new DangoMonopolyBuffActiveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf661(UiViewInfo info)
	{
		return new DangoMonopolyRoundBuffShowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf662(UiViewInfo info)
	{
		return new DangoMonopolyTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf663(UiViewInfo info)
	{
		return new DangoMonopolyRollDiceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf664(UiViewInfo info)
	{
		return new DangoMonopolyTransitionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf665(UiViewInfo info)
	{
		return new BabelTowerMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf666(UiViewInfo info)
	{
		return new BabelTowerNormalLevelChoseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf667(UiViewInfo info)
	{
		return new BabelTowerHardLevelChoseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf668(UiViewInfo info)
	{
		return new BabelTowerDeTermSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf669(UiViewInfo info)
	{
		return new BabelTowerLevelInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf670(UiViewInfo info)
	{
		return new BabelTowerBuffSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf671(UiViewInfo info)
	{
		return new BabelTowerQuestView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf672(UiViewInfo info)
	{
		return new BabelTowerItemInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf673(UiViewInfo info)
	{
		return new BabelTowerResetView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf674(UiViewInfo info)
	{
		return new BabelTowerBuffView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf675(UiViewInfo info)
	{
		return new BabelTowerSettlementView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf676(UiViewInfo info)
	{
		return new BabelTowerReviveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf677(UiViewInfo info)
	{
		return new BabelTowerNewLevelTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf678(UiViewInfo info)
	{
		return new BabelTowerHardLevelInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf679(UiViewInfo info)
	{
		return new BabelTowerDeTermSelectViewNew(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf680(UiViewInfo info)
	{
		return new BabelTowerHardLevelInfoViewNew(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf681(UiViewInfo info)
	{
		return new BabelTowerRankView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf682(UiViewInfo info)
	{
		return new TowerDefenseRankView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf683(UiViewInfo info)
	{
		return new TowerDefenseRankViewV2(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf684(UiViewInfo info)
	{
		return new TowerDefenseRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf685(UiViewInfo info)
	{
		return new TowerDefenseSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf686(UiViewInfo info)
	{
		return new TowerDefensePopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf687(UiViewInfo info)
	{
		return new NetworkDetectionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf688(UiViewInfo info)
	{
		return new NetworkDetectionSelectServerView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf689(UiViewInfo info)
	{
		return new PlayerTitleInfoTip(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf690(UiViewInfo info)
	{
		return new BasicGraphicSettingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf691(UiViewInfo info)
	{
		return new PreDownloadView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf692(UiViewInfo info)
	{
		return new AvignonActivityMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf693(UiViewInfo info)
	{
		return new AvignonStageTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf694(UiViewInfo info)
	{
		return new AvignonUnlockTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf695(UiViewInfo info)
	{
		return new DangoAbyssInsSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf696(UiViewInfo info)
	{
		return new DangoAbyssEntranceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf697(UiViewInfo info)
	{
		return new DangoAbyssRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf698(UiViewInfo info)
	{
		return new DangoAbyssLevelUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf699(UiViewInfo info)
	{
		return new DangoAbyssPluginEquipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf700(UiViewInfo info)
	{
		return new DangoAbyssSelectDangoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf701(UiViewInfo info)
	{
		return new DangoAbyssPluginRecoveryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf702(UiViewInfo info)
	{
		return new DangoAbyssPluginRecoveryResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf703(UiViewInfo info)
	{
		return new DangoAbyssRankView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf704(UiViewInfo info)
	{
		return new DangoAbyssWorldView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf705(UiViewInfo info)
	{
		return new DangoAbyssWorldLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf706(UiViewInfo info)
	{
		return new DangoAbyssInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf707(UiViewInfo info)
	{
		return new DangoAbyssTimeLimitRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf708(UiViewInfo info)
	{
		return new DangoAbyssCommonRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf709(UiViewInfo info)
	{
		return new DangoAbyssShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf710(UiViewInfo info)
	{
		return new DangoAbyssGetDangoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf711(UiViewInfo info)
	{
		return new DangoAbyssActivityOpen(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf712(UiViewInfo info)
	{
		return new DangoAbyssNpcTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf713(UiViewInfo info)
	{
		return new RogueBattleSummaryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf714(UiViewInfo info)
	{
		return new RogueBattleMapSummaryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf715(UiViewInfo info)
	{
		return new MapRogueMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf716(UiViewInfo info)
	{
		return new RogueTokenIllustratedView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf717(UiViewInfo info)
	{
		return new RogueIllustratedEventView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf718(UiViewInfo info)
	{
		return new RogueIllustratedView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf719(UiViewInfo info)
	{
		return new RogueTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf720(UiViewInfo info)
	{
		return new RogueDungeonEntryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf721(UiViewInfo info)
	{
		return new RogueSeasonEntranceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf722(UiViewInfo info)
	{
		return new RogueResSkillView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf723(UiViewInfo info)
	{
		return new RogueResSkillOverView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf724(UiViewInfo info)
	{
		return new MapRogueGridTakeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf725(UiViewInfo info)
	{
		return new MapRogueGridEventView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf726(UiViewInfo info)
	{
		return new RogueResEndingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf727(UiViewInfo info)
	{
		return new RogueResEndingSubView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf728(UiViewInfo info)
	{
		return new MapRogueRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf729(UiViewInfo info)
	{
		return new MapRogueCommonTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf730(UiViewInfo info)
	{
		return new MapRogueFloatTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf731(UiViewInfo info)
	{
		return new MapRogueExploreEndView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf732(UiViewInfo info)
	{
		return new MapRogueExploreView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf733(UiViewInfo info)
	{
		return new RogueResTrialView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf734(UiViewInfo info)
	{
		return new RogueResOpenTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf735(UiViewInfo info)
	{
		return new RogueBattleTeamRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf736(UiViewInfo info)
	{
		return new CiacconaGalView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf737(UiViewInfo info)
	{
		return new CiacconaGalChapterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf738(UiViewInfo info)
	{
		return new CiacconaGalEndingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf739(UiViewInfo info)
	{
		return new CiacconaGalChapterEntryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf740(UiViewInfo info)
	{
		return new CiacconaActivityRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf741(UiViewInfo info)
	{
		return new CiacconaGalEndingDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf742(UiViewInfo info)
	{
		return new TermExplanationView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf743(UiViewInfo info)
	{
		return new CumulativeShopTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf744(UiViewInfo info)
	{
		return new BirthdayRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf745(UiViewInfo info)
	{
		return new BirthdaySelectConfirmView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf746(UiViewInfo info)
	{
		return new BirthdayLetterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf747(UiViewInfo info)
	{
		return new RailSlideView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf748(UiViewInfo info)
	{
		return new MotorcycleRailMoveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf749(UiViewInfo info)
	{
		return new ResDownLoadView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf750(UiViewInfo info)
	{
		return new ResDownLoadMeOutOfMemoryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf751(UiViewInfo info)
	{
		return new ResDownLoadLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf752(UiViewInfo info)
	{
		return new PhantomArenaBattleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf753(UiViewInfo info)
	{
		return new PhantomArenaChangeCardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf754(UiViewInfo info)
	{
		return new PhantomArenaBattleLoading(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf755(UiViewInfo info)
	{
		return new PhantomArenaBattleDetailsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf756(UiViewInfo info)
	{
		return new PhantomArenaBattleVsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf757(UiViewInfo info)
	{
		return new PhantomArenaCoreCardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf758(UiViewInfo info)
	{
		return new PhantomArenaStartView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf759(UiViewInfo info)
	{
		return new DeckBuilderCardInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf760(UiViewInfo info)
	{
		return new PhantomArenaMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf761(UiViewInfo info)
	{
		return new DeckBuilderCardDeleteView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf762(UiViewInfo info)
	{
		return new PhantomArenaCardsRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf763(UiViewInfo info)
	{
		return new PhantomArenaCardOutlookRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf764(UiViewInfo info)
	{
		return new PhantomArenaEntranceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf765(UiViewInfo info)
	{
		return new PhantomArenaMatchView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf766(UiViewInfo info)
	{
		return new CollectCardDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf767(UiViewInfo info)
	{
		return new PhantomArenaCollectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf768(UiViewInfo info)
	{
		return new PhantomArenaBattleResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf769(UiViewInfo info)
	{
		return new PhantomArenaMasterInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf770(UiViewInfo info)
	{
		return new PhantomArenaRoleCutInView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf771(UiViewInfo info)
	{
		return new PhantomArenaEntranceShopMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf772(UiViewInfo info)
	{
		return new DeckRenameInputView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf773(UiViewInfo info)
	{
		return new DeckBuilderQuicklyBuildView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf774(UiViewInfo info)
	{
		return new PhantomArenaDeckDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf775(UiViewInfo info)
	{
		return new PhantomArenaCardBattleLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf776(UiViewInfo info)
	{
		return new PhantomArenaBattleFloatTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf777(UiViewInfo info)
	{
		return new PhantomArenaRoleUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf778(UiViewInfo info)
	{
		return new PhantomArenaBadgeUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf779(UiViewInfo info)
	{
		return new PhantomArenaBattleDamageView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf780(UiViewInfo info)
	{
		return new PhantomArenaActivityOpen(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf781(UiViewInfo info)
	{
		return new PhantomArenaHelpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf782(UiViewInfo info)
	{
		return new MoraleIndomitableLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf783(UiViewInfo info)
	{
		return new MoraleOccupiedSuccessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf784(UiViewInfo info)
	{
		return new MoraleLevelDecreaseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf785(UiViewInfo info)
	{
		return new MoraleAreaSumView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf786(UiViewInfo info)
	{
		return new MoraleAreaInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf787(UiViewInfo info)
	{
		return new MoraleBuffView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf788(UiViewInfo info)
	{
		return new MoraleBuffAddTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf789(UiViewInfo info)
	{
		return new MoraleBuffActiveTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf790(UiViewInfo info)
	{
		return new MoraleAreaBuffActiveTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf791(UiViewInfo info)
	{
		return new MoraleAreaProgressTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf792(UiViewInfo info)
	{
		return new MoralePrompt(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf793(UiViewInfo info)
	{
		return new TrapDefenseBdSumView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf794(UiViewInfo info)
	{
		return new TrapDefenseBdQualityView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf795(UiViewInfo info)
	{
		return new TrapDefenseBdBuffSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf796(UiViewInfo info)
	{
		return new TrapDefenseBdBuffGetView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf797(UiViewInfo info)
	{
		return new TrapDefenseBdBuffStrengthenView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf798(UiViewInfo info)
	{
		return new TrapDefenseRoundTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf799(UiViewInfo info)
	{
		return new TrapDefenseEventShopOpenTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf800(UiViewInfo info)
	{
		return new TrapDefenseEventTerrainChangeTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf801(UiViewInfo info)
	{
		return new TrapDefenseRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf802(UiViewInfo info)
	{
		return new TrapDefenseBuildingDevelopMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf803(UiViewInfo info)
	{
		return new TrapDefenseBuildingDevelopPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf804(UiViewInfo info)
	{
		return new TrapDefenseBuildingDevelopBranchSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf805(UiViewInfo info)
	{
		return new TrapDefensePauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf806(UiViewInfo info)
	{
		return new TrapDefenseCountDownTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf807(UiViewInfo info)
	{
		return new TrapDefenseResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf808(UiViewInfo info)
	{
		return new TrapDefenseBuildingMachineInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf809(UiViewInfo info)
	{
		return new TrapDefenseBuildingGangsInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf810(UiViewInfo info)
	{
		return new TrapDefenseMonsterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf811(UiViewInfo info)
	{
		return new TrapDefenseTalentTreeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf812(UiViewInfo info)
	{
		return new TrapDefenseMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf813(UiViewInfo info)
	{
		return new TrapDefenseFixedRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf814(UiViewInfo info)
	{
		return new TrapDefenseMainLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf815(UiViewInfo info)
	{
		return new TrapDefenseRougeLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf816(UiViewInfo info)
	{
		return new TrapDefenseMapView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf817(UiViewInfo info)
	{
		return new TrapDefenseShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf818(UiViewInfo info)
	{
		return new ShowerInviteView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf819(UiViewInfo info)
	{
		return new ShowerMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf820(UiViewInfo info)
	{
		return new QuestReviewMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf821(UiViewInfo info)
	{
		return new QuestReviewDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf822(UiViewInfo info)
	{
		return new QuestReviewTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf823(UiViewInfo info)
	{
		return new FilterSettingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf824(UiViewInfo info)
	{
		return new BeginnerCarnivalMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf825(UiViewInfo info)
	{
		return new BeginnerCarnivalRoleTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf826(UiViewInfo info)
	{
		return new BeginnerCarnivalTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf827(UiViewInfo info)
	{
		return new BeginnerCarnivalChoseRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf828(UiViewInfo info)
	{
		return new SevenHillsUnlockTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf829(UiViewInfo info)
	{
		return new SevenHillsMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf830(UiViewInfo info)
	{
		return new SevenHillsStageTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf831(UiViewInfo info)
	{
		return new FloroRanchMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf832(UiViewInfo info)
	{
		return new FloroRanchCardSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf833(UiViewInfo info)
	{
		return new FloroRanchCardGroupSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf834(UiViewInfo info)
	{
		return new FloroRanchPhaseTargetView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf835(UiViewInfo info)
	{
		return new FloroRanchPhaseSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf836(UiViewInfo info)
	{
		return new FloroRanchCommonTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf837(UiViewInfo info)
	{
		return new FloroRanchDungeonSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf838(UiViewInfo info)
	{
		return new FloroRanchGamePlayExplainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf839(UiViewInfo info)
	{
		return new FloroRanchGamePlayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf840(UiViewInfo info)
	{
		return new FloroRanchDungeonFailSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf841(UiViewInfo info)
	{
		return new FloroRanchDungeonSuccessSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf842(UiViewInfo info)
	{
		return new FloroRanchDungeonEndlessSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf843(UiViewInfo info)
	{
		return new FloroRanchHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf844(UiViewInfo info)
	{
		return new FloroRanchLimitRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf845(UiViewInfo info)
	{
		return new FloroRanchPermanentRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf846(UiViewInfo info)
	{
		return new FloroRanchRaceSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf847(UiViewInfo info)
	{
		return new FloroRanchRandomEventView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf848(UiViewInfo info)
	{
		return new FloroRanchShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf849(UiViewInfo info)
	{
		return new FloroRanchShopTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf850(UiViewInfo info)
	{
		return new FloroRanchSkillView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf851(UiViewInfo info)
	{
		return new FloroRanchTechnologyView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf852(UiViewInfo info)
	{
		return new FloroRanchIncomeDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf853(UiViewInfo info)
	{
		return new FloroRanchConfirmBoxView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf854(UiViewInfo info)
	{
		return new FloroRanchPauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf855(UiViewInfo info)
	{
		return new FloroRanchSkillTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf856(UiViewInfo info)
	{
		return new FloroRanchHelpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf857(UiViewInfo info)
	{
		return new FloroRanchComicView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf858(UiViewInfo info)
	{
		return new FloroRanchUnlockTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf859(UiViewInfo info)
	{
		return new FloroRanchWeeklyMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf860(UiViewInfo info)
	{
		return new FloroRanchRecommendTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf861(UiViewInfo info)
	{
		return new KingShipMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf862(UiViewInfo info)
	{
		return new KingShipResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf863(UiViewInfo info)
	{
		return new KingShipLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf864(UiViewInfo info)
	{
		return new KingShipPlotView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf865(UiViewInfo info)
	{
		return new KingShipFailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf866(UiViewInfo info)
	{
		return new LifePointDrawEntranceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf867(UiViewInfo info)
	{
		return new LifePointDrawDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf868(UiViewInfo info)
	{
		return new GenericPromptFloatTipsBase(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf869(UiViewInfo info)
	{
		return new CommonGameMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf870(UiViewInfo info)
	{
		return new GreatSwordLevelSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf871(UiViewInfo info)
	{
		return new GreatSwordCountDownView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf872(UiViewInfo info)
	{
		return new GreatSwordOpenTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf873(UiViewInfo info)
	{
		return new AstrologyItemInspectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf874(UiViewInfo info)
	{
		return new SeekTraceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf875(UiViewInfo info)
	{
		return new SeekTraceStartView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf876(UiViewInfo info)
	{
		return new AnchorGameplayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf877(UiViewInfo info)
	{
		return new Theme26UnlockTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf878(UiViewInfo info)
	{
		return new Theme26MainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf879(UiViewInfo info)
	{
		return new Theme26StageTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf880(UiViewInfo info)
	{
		return new ActivityFunPlayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf881(UiViewInfo info)
	{
		return new LineCrossEntranceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf882(UiViewInfo info)
	{
		return new LineCrossDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf883(UiViewInfo info)
	{
		return new MoonSignInMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf884(UiViewInfo info)
	{
		return new MoonSignInDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf885(UiViewInfo info)
	{
		return new MoonSignInRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf886(UiViewInfo info)
	{
		return new RoleDevRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf887(UiViewInfo info)
	{
		return new RoleDevelopRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf888(UiViewInfo info)
	{
		return new RoleDevelopSelectTargetView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf889(UiViewInfo info)
	{
		return new QuestTreeMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf890(UiViewInfo info)
	{
		return new QuestTreeChapterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf891(UiViewInfo info)
	{
		return new QuestTreeNodeDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf892(UiViewInfo info)
	{
		return new QuestTreeNodeImageView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf893(UiViewInfo info)
	{
		return new QuestTreeAvailableListView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf894(UiViewInfo info)
	{
		return new PhantomFilterPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf895(UiViewInfo info)
	{
		return new PhantomBatchConfirmPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf896(UiViewInfo info)
	{
		return new PhantomMainPropertyPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf897(UiViewInfo info)
	{
		return new PhantomSmartDiscardPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf898(UiViewInfo info)
	{
		return new PhantomStackCountPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf899(UiViewInfo info)
	{
		return new ProjectorPuzzleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf900(UiViewInfo info)
	{
		return new WuWuLogisticsMissionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf901(UiViewInfo info)
	{
		return new SlidingBlocksView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf902(UiViewInfo info)
	{
		return new SlidingBlocksSettlementView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf903(UiViewInfo info)
	{
		return new SlidingBlocksLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf904(UiViewInfo info)
	{
		return new PayRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf905(UiViewInfo info)
	{
		return new WeeklyRoguePhantomRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf906(UiViewInfo info)
	{
		return new VisionDirectionalFusionSelectTargetView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf907(UiViewInfo info)
	{
		return new RoguelikeEntranceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf908(UiViewInfo info)
	{
		return new RoguelikeRoleAffixDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf909(UiViewInfo info)
	{
		return new RoguelikePhantomNewUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf910(UiViewInfo info)
	{
		return new RoguelikeAchieveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf911(UiViewInfo info)
	{
		return new SpecialTransitionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf912(UiViewInfo info)
	{
		return new BlackScreenTextView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf913(UiViewInfo info)
	{
		return new VisionRefineSubResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf914(UiViewInfo info)
	{
		return new ActivityRegressNewVersionMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf915(UiViewInfo info)
	{
		return new FlySkinShowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf916(UiViewInfo info)
	{
		return new SpecialItemSummonShowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf917(UiViewInfo info)
	{
		return new EquipBuffItemDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf918(UiViewInfo info)
	{
		return new RoleOrnamentShowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf919(UiViewInfo info)
	{
		return new WeaponSkinShowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf920(UiViewInfo info)
	{
		return new RacingBetsDangoTerrainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf921(UiViewInfo info)
	{
		return new RacingBetsTerrainTip(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf922(UiViewInfo info)
	{
		return new RacingBetsSpecialTip(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf923(UiViewInfo info)
	{
		return new PhantomArenaRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf924(UiViewInfo info)
	{
		return new TrapDefenseEventBossComingTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf925(UiViewInfo info)
	{
		return new TrapDefenseTransitionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf926(UiViewInfo info)
	{
		return new HonamiStoryInventoryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf927(UiViewInfo info)
	{
		return new HonamiStoryBackpackView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf928(UiViewInfo info)
	{
		return new HonamiStoryPickUpBackpackView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf929(UiViewInfo info)
	{
		return new HonamiStoryPickUpMobileView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf930(UiViewInfo info)
	{
		return new HonamiStorySettleSuccessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf931(UiViewInfo info)
	{
		return new HonamiStorySettleFailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf932(UiViewInfo info)
	{
		return new HonamiStorySellConfirmBoxView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf933(UiViewInfo info)
	{
		return new HonamiStoryQuestView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf934(UiViewInfo info)
	{
		return new HonamiStoryQuestFinishView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf935(UiViewInfo info)
	{
		return new HonamiStoryShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf936(UiViewInfo info)
	{
		return new HonamiStoryMascotCollectBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf937(UiViewInfo info)
	{
		return new HonamiStoryMainLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf938(UiViewInfo info)
	{
		return new HonamiStorySmallLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf939(UiViewInfo info)
	{
		return new HonamiStoryLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf940(UiViewInfo info)
	{
		return new HonamiStoryPermanentTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf941(UiViewInfo info)
	{
		return new HonamiStoryLimitTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf942(UiViewInfo info)
	{
		return new HonamiStoryTechnologyView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf943(UiViewInfo info)
	{
		return new HonamiStoryLevelInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf944(UiViewInfo info)
	{
		return new HonamiStoryItemCollectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf945(UiViewInfo info)
	{
		return new HonamiStoryMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf946(UiViewInfo info)
	{
		return new HonamiStoryWeaponSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf947(UiViewInfo info)
	{
		return new HonamiStoryTechSuccessEffectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf948(UiViewInfo info)
	{
		return new HonamiStoryLeaveTip(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf949(UiViewInfo info)
	{
		return new HonamiStoryPollutionLevelUpdateView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf950(UiViewInfo info)
	{
		return new HonamiStorySafeLeaveUpdateView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf951(UiViewInfo info)
	{
		return new HonamiWeaponRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf952(UiViewInfo info)
	{
		return new HonamiStoryUnlockTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf953(UiViewInfo info)
	{
		return new HonamiStoryNewTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf954(UiViewInfo info)
	{
		return new SurvivorsTalentTreeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf955(UiViewInfo info)
	{
		return new SurvivorsTalentUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf956(UiViewInfo info)
	{
		return new SurvivorsTeamEditView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf957(UiViewInfo info)
	{
		return new SurvivorsHandbookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf958(UiViewInfo info)
	{
		return new SurvivorsRogueShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf959(UiViewInfo info)
	{
		return new SurvivorsRogueEvolveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf960(UiViewInfo info)
	{
		return new SurvivorsRogueGeneralObtainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf961(UiViewInfo info)
	{
		return new SurvivorsRogueSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf962(UiViewInfo info)
	{
		return new SurvivorsRogueSettleExternalView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf963(UiViewInfo info)
	{
		return new SurvivorsRogueRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf964(UiViewInfo info)
	{
		return new SurvivorsRogueMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf965(UiViewInfo info)
	{
		return new SurvivorsRogueExitView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf966(UiViewInfo info)
	{
		return new SurvivorsCardTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf967(UiViewInfo info)
	{
		return new SurvivorsAttributeDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf968(UiViewInfo info)
	{
		return new SurvivorsLevelDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf969(UiViewInfo info)
	{
		return new SurvivorsTabMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf970(UiViewInfo info)
	{
		return new SurvivorsWeaponUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf971(UiViewInfo info)
	{
		return new SurvivorsWeaponAttributeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf972(UiViewInfo info)
	{
		return new RoleSkillMergeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf973(UiViewInfo info)
	{
		return new ItemHintViewNew(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf974(UiViewInfo info)
	{
		return new PersonalPlayerTitleUnLockTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf975(UiViewInfo info)
	{
		return new EyeProtectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf976(UiViewInfo info)
	{
		return new PrizeDrawingMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf977(UiViewInfo info)
	{
		return new ActivityPrizeDrawingTearView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf978(UiViewInfo info)
	{
		return new InfrastructureMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf979(UiViewInfo info)
	{
		return new InfrArchiveMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf980(UiViewInfo info)
	{
		return new InfrastructureSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf981(UiViewInfo info)
	{
		return new InfrLimitTaskMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf982(UiViewInfo info)
	{
		return new InfrastructureShopMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf983(UiViewInfo info)
	{
		return new InfrRoadNetworkMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf984(UiViewInfo info)
	{
		return new InfrMaterialsDeliveryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf985(UiViewInfo info)
	{
		return new InfrRoadNetworkInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf986(UiViewInfo info)
	{
		return new RegionalTerminalOverviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf987(UiViewInfo info)
	{
		return new VillageInfrMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf988(UiViewInfo info)
	{
		return new VillageInfrTaskMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf989(UiViewInfo info)
	{
		return new VillageInfrBuildFinishTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf990(UiViewInfo info)
	{
		return new VillageInfrWorldBuildView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf991(UiViewInfo info)
	{
		return new VillageInfrBuildInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf992(UiViewInfo info)
	{
		return new VillageInfrNewTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf993(UiViewInfo info)
	{
		return new PilotThrowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf994(UiViewInfo info)
	{
		return new DeadEyeModeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf995(UiViewInfo info)
	{
		return new DeadEyeFloaterShooterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf996(UiViewInfo info)
	{
		return new ComposePopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf997(UiViewInfo info)
	{
		return new ActivityPreWarmMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf998(UiViewInfo info)
	{
		return new AdvanceNoticeRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf999(UiViewInfo info)
	{
		return new SubPackageDownLoadView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1000(UiViewInfo info)
	{
		return new SubPackageDownLoadFreeSpaceTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1001(UiViewInfo info)
	{
		return new SubPackageDownLoadClearTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1002(UiViewInfo info)
	{
		return new SubPackageDownLoadMobileClearPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1003(UiViewInfo info)
	{
		return new DrinksSelectRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1004(UiViewInfo info)
	{
		return new DrinksGamePlayMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1005(UiViewInfo info)
	{
		return new DrinksShowView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1006(UiViewInfo info)
	{
		return new ActivityGamePlayPlotView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1007(UiViewInfo info)
	{
		return new SpringManorBrochureView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1008(UiViewInfo info)
	{
		return new SpringManorAlbumView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1009(UiViewInfo info)
	{
		return new SpringManorBrochureDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1010(UiViewInfo info)
	{
		return new SpringManorBrochureCompletedView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1011(UiViewInfo info)
	{
		return new SpringManorAlbumPropView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1012(UiViewInfo info)
	{
		return new GuessJokerGamePlayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1013(UiViewInfo info)
	{
		return new GuessJokerSelectRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1014(UiViewInfo info)
	{
		return new GuessJokerSettleWinView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1015(UiViewInfo info)
	{
		return new GuessJokerSettleFailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1016(UiViewInfo info)
	{
		return new GuessJokerFloatTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1017(UiViewInfo info)
	{
		return new EncirclePlayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1018(UiViewInfo info)
	{
		return new EncircleSelectLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1019(UiViewInfo info)
	{
		return new EncircleLevelDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1020(UiViewInfo info)
	{
		return new EncircleResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1021(UiViewInfo info)
	{
		return new WeatherCentralMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1022(UiViewInfo info)
	{
		return new WeatherUnlockTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1023(UiViewInfo info)
	{
		return new MotorcycleRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1024(UiViewInfo info)
	{
		return new MotorcycleRewardPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1025(UiViewInfo info)
	{
		return new MotorcycleTechTreeDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1026(UiViewInfo info)
	{
		return new MotorcycleTechTreeLevelDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1027(UiViewInfo info)
	{
		return new MotorcycleTechTreeSwitchView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1028(UiViewInfo info)
	{
		return new MotorcycleLevelAttrDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1029(UiViewInfo info)
	{
		return new MotorcycleConditionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1030(UiViewInfo info)
	{
		return new MotorcycleLevelUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1031(UiViewInfo info)
	{
		return new MotorcycleDiyRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1032(UiViewInfo info)
	{
		return new MotorcycleDiyEditRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1033(UiViewInfo info)
	{
		return new MotorcycleDiyImportPresetView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1034(UiViewInfo info)
	{
		return new MotorcycleDiyOverviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1035(UiViewInfo info)
	{
		return new MotorcycleDiyEditOverviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1036(UiViewInfo info)
	{
		return new MotorcycleDiyStickerPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1037(UiViewInfo info)
	{
		return new MotorcycleDiyDecorationPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1038(UiViewInfo info)
	{
		return new MotorcycleDiyNameInputView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1039(UiViewInfo info)
	{
		return new MotorcycleDiySkinView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1040(UiViewInfo info)
	{
		return new MotorcycleScenePopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1041(UiViewInfo info)
	{
		return new MotorSkinBuyDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1042(UiViewInfo info)
	{
		return new MotorcycleTogetherView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1043(UiViewInfo info)
	{
		return new MotorcycleCountDownView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1044(UiViewInfo info)
	{
		return new ActivityMotorLinkageRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1045(UiViewInfo info)
	{
		return new MotorcycleMusicPlayerView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1046(UiViewInfo info)
	{
		return new MotorcycleMusicDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1047(UiViewInfo info)
	{
		return new MotorcycleMusicSortView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1048(UiViewInfo info)
	{
		return new MotorMusicNewMusicTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1049(UiViewInfo info)
	{
		return new MotorParkourMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1050(UiViewInfo info)
	{
		return new MotorParkourRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1051(UiViewInfo info)
	{
		return new MotorParkourSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1052(UiViewInfo info)
	{
		return new MotorParkourBattleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1053(UiViewInfo info)
	{
		return new MotorParkourTimerView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1054(UiViewInfo info)
	{
		return new MotorRaceSettlementView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1055(UiViewInfo info)
	{
		return new ArtemisActivityRoleChatView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1056(UiViewInfo info)
	{
		return new ArtemisActivityCertificationView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1057(UiViewInfo info)
	{
		return new ArtemisQteView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1058(UiViewInfo info)
	{
		return new ActivityTagInfoHelpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1059(UiViewInfo info)
	{
		return new LaHaiLuoCollectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1060(UiViewInfo info)
	{
		return new PhoneMsgTipViewB(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1061(UiViewInfo info)
	{
		return new PhoneMsgTipViewC(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1062(UiViewInfo info)
	{
		return new PhoneMsgPanelViewBig(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1063(UiViewInfo info)
	{
		return new PhoneMsgPanelViewSmall(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1064(UiViewInfo info)
	{
		return new PhoneMsgSettingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1065(UiViewInfo info)
	{
		return new PhoneViewFilterPanel(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1066(UiViewInfo info)
	{
		return new VisionSettlementTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1067(UiViewInfo info)
	{
		return new CoopRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1068(UiViewInfo info)
	{
		return new CoopEntranceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1069(UiViewInfo info)
	{
		return new CoopSpRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1070(UiViewInfo info)
	{
		return new CoopPhotoPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1071(UiViewInfo info)
	{
		return new CoopUpGrateView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1072(UiViewInfo info)
	{
		return new FurnitureDesignView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1073(UiViewInfo info)
	{
		return new FurniturePresetView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1074(UiViewInfo info)
	{
		return new FurnitureHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1075(UiViewInfo info)
	{
		return new FurnitureGetWayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1076(UiViewInfo info)
	{
		return new FurnitureAreaSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1077(UiViewInfo info)
	{
		return new FurnitureShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1078(UiViewInfo info)
	{
		return new WheelTowerRoundSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1079(UiViewInfo info)
	{
		return new WheelTowerBuffSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1080(UiViewInfo info)
	{
		return new WheelTowerTeamSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1081(UiViewInfo info)
	{
		return new WheelTowerModeSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1082(UiViewInfo info)
	{
		return new WheelTowerResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1083(UiViewInfo info)
	{
		return new ActivityWheelTowerRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1084(UiViewInfo info)
	{
		return new WheelTowerRecordPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1085(UiViewInfo info)
	{
		return new WheelTowerRoundTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1086(UiViewInfo info)
	{
		return new WheelTowerMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1087(UiViewInfo info)
	{
		return new WheelTowerModeDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1088(UiViewInfo info)
	{
		return new WheelTowerPrepareView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1089(UiViewInfo info)
	{
		return new WheelTowerRecordView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1090(UiViewInfo info)
	{
		return new WheelTowerEnhanceRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1091(UiViewInfo info)
	{
		return new WheelTowerLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1092(UiViewInfo info)
	{
		return new WheelTowerSettlementView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1093(UiViewInfo info)
	{
		return new WheelTowerBossHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1094(UiViewInfo info)
	{
		return new WheelTowerLimitRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1095(UiViewInfo info)
	{
		return new WheelTowerRecommendView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1096(UiViewInfo info)
	{
		return new WheelTowerScoreLevelRuleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1097(UiViewInfo info)
	{
		return new WheelTowerBossBuffTip(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1098(UiViewInfo info)
	{
		return new WheelTowerSeasonRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1099(UiViewInfo info)
	{
		return new WheelTowerCoverRecordPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1100(UiViewInfo info)
	{
		return new WheelTowerReviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1101(UiViewInfo info)
	{
		return new WheelTowerMedalDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1102(UiViewInfo info)
	{
		return new WheelTowerSeasonMedalView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1103(UiViewInfo info)
	{
		return new WheelTowerSeasonOverviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1104(UiViewInfo info)
	{
		return new WheelTowerSeasonReviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1105(UiViewInfo info)
	{
		return new WheelTowerMedalRuleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1106(UiViewInfo info)
	{
		return new RollBlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1107(UiViewInfo info)
	{
		return new PanoramicPointUnlockTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1108(UiViewInfo info)
	{
		return new ActivityNewPlayerSupportTrialRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1109(UiViewInfo info)
	{
		return new ActivityNewPlayerSupportRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1110(UiViewInfo info)
	{
		return new ActivityNewPlayerSupportStartupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1111(UiViewInfo info)
	{
		return new NewPlayerAdventureV2View(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1112(UiViewInfo info)
	{
		return new RegressBpBuyLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1113(UiViewInfo info)
	{
		return new RegressBpPayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1114(UiViewInfo info)
	{
		return new RegressBpLevelUpTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1115(UiViewInfo info)
	{
		return new DeviceInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1116(UiViewInfo info)
	{
		return new SpringManorAtmosphereView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1117(UiViewInfo info)
	{
		return new SpringMonorRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1118(UiViewInfo info)
	{
		return new SpringManorQuestView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1119(UiViewInfo info)
	{
		return new SpringManorLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1120(UiViewInfo info)
	{
		return new SpringManorAtmosphereLevelUpView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1121(UiViewInfo info)
	{
		return new SpringManorUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1122(UiViewInfo info)
	{
		return new SpringManorGameplayEntryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1123(UiViewInfo info)
	{
		return new SpringManorWeaponExhibitView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1124(UiViewInfo info)
	{
		return new SpringManorPhantomExhibitView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1125(UiViewInfo info)
	{
		return new SpringManorActivityOpenView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1126(UiViewInfo info)
	{
		return new SpringManorRoleSwitchView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1127(UiViewInfo info)
	{
		return new FeedbackRewardMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1128(UiViewInfo info)
	{
		return new FeedbackRewardStartView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1129(UiViewInfo info)
	{
		return new MotorcycleArrowCollectionSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1130(UiViewInfo info)
	{
		return new MotorFightMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1131(UiViewInfo info)
	{
		return new MotorcycleArrowCollectionTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1132(UiViewInfo info)
	{
		return new MotorFightRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1133(UiViewInfo info)
	{
		return new MotorFightLevelDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1134(UiViewInfo info)
	{
		return new MotorFightRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1135(UiViewInfo info)
	{
		return new MotorFightHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1136(UiViewInfo info)
	{
		return new MotorFightTalentTreeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1137(UiViewInfo info)
	{
		return new MotorFightSuccessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1138(UiViewInfo info)
	{
		return new MotorFightFailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1139(UiViewInfo info)
	{
		return new MotorFightArchiveTip(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1140(UiViewInfo info)
	{
		return new MotorFightPauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1141(UiViewInfo info)
	{
		return new MotorFightAttrDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1142(UiViewInfo info)
	{
		return new MotorFightItemTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1143(UiViewInfo info)
	{
		return new MotorFightRankView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1144(UiViewInfo info)
	{
		return new MotorFightRankDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1145(UiViewInfo info)
	{
		return new PhantomInteractSummonView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1146(UiViewInfo info)
	{
		return new PhantomInteractEditView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1147(UiViewInfo info)
	{
		return new FindSunSpiritView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1148(UiViewInfo info)
	{
		return new TotalTopUpPreviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1149(UiViewInfo info)
	{
		return new TotalTopUpPickRoleRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1150(UiViewInfo info)
	{
		return new TotalTopUp37VideoFullScreenView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1151(UiViewInfo info)
	{
		return new FeiXuePreheatRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1152(UiViewInfo info)
	{
		return new FeiXuePreheatMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1153(UiViewInfo info)
	{
		return new TetrisPlayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1154(UiViewInfo info)
	{
		return new TetrisLevelDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1155(UiViewInfo info)
	{
		return new TetrisSelectLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1156(UiViewInfo info)
	{
		return new TetrisTipsWinView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1157(UiViewInfo info)
	{
		return new TetrisTipsTargetView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1158(UiViewInfo info)
	{
		return new TetrisTipsLoseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1159(UiViewInfo info)
	{
		return new TetrisTipsEndLessEndView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1160(UiViewInfo info)
	{
		return new TetrisTipsEndLessStartView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1161(UiViewInfo info)
	{
		return new TetrisLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1162(UiViewInfo info)
	{
		return new ChatPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1163(UiViewInfo info)
	{
		return new DropCatchLevelSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1164(UiViewInfo info)
	{
		return new DropCatchRoleDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1165(UiViewInfo info)
	{
		return new DropCatchDropItemDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1166(UiViewInfo info)
	{
		return new DropCatchGameplayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1167(UiViewInfo info)
	{
		return new DropCatchGameplayPauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1168(UiViewInfo info)
	{
		return new DropCatchGameplayResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1169(UiViewInfo info)
	{
		return new DropCatchStartGameView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1170(UiViewInfo info)
	{
		return new FlagChallengeRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1171(UiViewInfo info)
	{
		return new FlagChallengeSelectRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1172(UiViewInfo info)
	{
		return new FlagChallengeBuffView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1173(UiViewInfo info)
	{
		return new FlagChallengeOccupiedSuccessView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1174(UiViewInfo info)
	{
		return new FlagChallengeSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1175(UiViewInfo info)
	{
		return new FlagChallengeReviveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1176(UiViewInfo info)
	{
		return new FlagChallengePauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1177(UiViewInfo info)
	{
		return new FlagChallengeMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1178(UiViewInfo info)
	{
		return new FlagChallengeAreaDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1179(UiViewInfo info)
	{
		return new FlagChallengeBuffActiveTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1180(UiViewInfo info)
	{
		return new FlagChallengePrompt(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1181(UiViewInfo info)
	{
		return new RhythmShipGameView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1182(UiViewInfo info)
	{
		return new RhythmShipGameEndTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1183(UiViewInfo info)
	{
		return new RhythmShipCalibrationView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1184(UiViewInfo info)
	{
		return new RhythmShipChoseLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1185(UiViewInfo info)
	{
		return new RhythmShipQuickSelectLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1186(UiViewInfo info)
	{
		return new RhythmShipChoseRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1187(UiViewInfo info)
	{
		return new RhythmShipRatingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1188(UiViewInfo info)
	{
		return new RhythmShipTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1189(UiViewInfo info)
	{
		return new RhythmShipLimitTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1190(UiViewInfo info)
	{
		return new RhythmShipSettlementView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1191(UiViewInfo info)
	{
		return new RhythmShipPauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1192(UiViewInfo info)
	{
		return new RhythmShipSetView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1193(UiViewInfo info)
	{
		return new RhythmShipSetTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1194(UiViewInfo info)
	{
		return new MenuDetailPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1195(UiViewInfo info)
	{
		return new PinballPlotView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1196(UiViewInfo info)
	{
		return new PinballRoleGainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1197(UiViewInfo info)
	{
		return new PinballSettleResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1198(UiViewInfo info)
	{
		return new PinballMainRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1199(UiViewInfo info)
	{
		return new PinballWeaponDecomposeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1200(UiViewInfo info)
	{
		return new PinballBattleRevivePopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1201(UiViewInfo info)
	{
		return new PinballRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1202(UiViewInfo info)
	{
		return new PinballLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1203(UiViewInfo info)
	{
		return new PinballRankView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1204(UiViewInfo info)
	{
		return new PinballPermanentRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1205(UiViewInfo info)
	{
		return new PinballLimitedRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1206(UiViewInfo info)
	{
		return new PinballShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1207(UiViewInfo info)
	{
		return new PinballWeaponEquipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1208(UiViewInfo info)
	{
		return new PinballMonsterDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1209(UiViewInfo info)
	{
		return new PinballRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1210(UiViewInfo info)
	{
		return new PinballAttributeDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1211(UiViewInfo info)
	{
		return new PinballFilterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1212(UiViewInfo info)
	{
		return new PinballWeaponDecomposeResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1213(UiViewInfo info)
	{
		return new PinballBattlePauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1214(UiViewInfo info)
	{
		return new PinballBattleTipsBase(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1215(UiViewInfo info)
	{
		return new PinballBattleLevelStartTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1216(UiViewInfo info)
	{
		return new PinballBattleBossComingTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1217(UiViewInfo info)
	{
		return new PinballBattleRoleSkillReleaseTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1218(UiViewInfo info)
	{
		return new PinballBattleRoleSkillMaxTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1219(UiViewInfo info)
	{
		return new PinballBattleBossSkillTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1220(UiViewInfo info)
	{
		return new PinballBubbleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1221(UiViewInfo info)
	{
		return new PinballFormationView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1222(UiViewInfo info)
	{
		return new PinballFormationSelectRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1223(UiViewInfo info)
	{
		return new ComicView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1224(UiViewInfo info)
	{
		return new AdamSmasherSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1225(UiViewInfo info)
	{
		return new AdamSmasherFormationView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1226(UiViewInfo info)
	{
		return new AdamSmasherChallengeFailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1227(UiViewInfo info)
	{
		return new CyberPunkTrialRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1228(UiViewInfo info)
	{
		return new CyberPunkTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1229(UiViewInfo info)
	{
		return new CyberpunkConfirmBoxView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1230(UiViewInfo info)
	{
		return new CyberpunkLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1231(UiViewInfo info)
	{
		return new MotorDecalLinkRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1232(UiViewInfo info)
	{
		return new BossPilingMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1233(UiViewInfo info)
	{
		return new BossPilingLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1234(UiViewInfo info)
	{
		return new BossPilingBuffView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1235(UiViewInfo info)
	{
		return new BossPilingLevelDescView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1236(UiViewInfo info)
	{
		return new BossPilingTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1237(UiViewInfo info)
	{
		return new BossPilingSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1238(UiViewInfo info)
	{
		return new BossPilingKeyBuffFloatView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1239(UiViewInfo info)
	{
		return new BossPilingNewBuffTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1240(UiViewInfo info)
	{
		return new GolemHackingGameView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1241(UiViewInfo info)
	{
		return new GolemHackingGameTipsPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1242(UiViewInfo info)
	{
		return new GolemHackingResultPop(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1243(UiViewInfo info)
	{
		return new GolemHackingLevelMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1244(UiViewInfo info)
	{
		return new GolemHackingLevelDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1245(UiViewInfo info)
	{
		return new GachaAccumulateBonusView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1246(UiViewInfo info)
	{
		return new ItemRewardSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1247(UiViewInfo info)
	{
		return new ItemConvertTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1248(UiViewInfo info)
	{
		return new ItemExpiredAutoConvertTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1249(UiViewInfo info)
	{
		return new RoleDevelopWorldDropEnoughTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1250(UiViewInfo info)
	{
		return new SimpleLogicTreeCountDownView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1251(UiViewInfo info)
	{
		return new RoleSkillBranchPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1252(UiViewInfo info)
	{
		return new MultiMotorMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1253(UiViewInfo info)
	{
		return new MultiMotorChoseLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1254(UiViewInfo info)
	{
		return new MultiMotorSettlementView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1255(UiViewInfo info)
	{
		return new MultiMotorParkourRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1256(UiViewInfo info)
	{
		return new MoonTogetherMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1257(UiViewInfo info)
	{
		return new MoonTogetherInviteView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1258(UiViewInfo info)
	{
		return new CommonQuickHackView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1259(UiViewInfo info)
	{
		return new BattleQuickHackView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1260(UiViewInfo info)
	{
		return new QuickHackCameraControlView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1261(UiViewInfo info)
	{
		return new ProjectionPhotoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1262(UiViewInfo info)
	{
		return new SplineConstrainedDragView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1263(UiViewInfo info)
	{
		return new MengZhouCollectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1264(UiViewInfo info)
	{
		return new RealmBetweenMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1265(UiViewInfo info)
	{
		return new RealmBetweenTravelTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1266(UiViewInfo info)
	{
		return new RealmBetweenPhantomTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1267(UiViewInfo info)
	{
		return new RealmBetweenVehicleTaskView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1268(UiViewInfo info)
	{
		return new RealmBetweenLevelTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1269(UiViewInfo info)
	{
		return new DollGrabMachineView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1270(UiViewInfo info)
	{
		return new DollGrabShowcaseInspectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1271(UiViewInfo info)
	{
		return new DollGrabShowcaseFocusView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1272(UiViewInfo info)
	{
		return new DollGrabMachineCountDownView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1273(UiViewInfo info)
	{
		return new DollGrabFloatCountDownView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1274(UiViewInfo info)
	{
		return new DollGrabMachineEndView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1275(UiViewInfo info)
	{
		return new DollGrabMachineSeltView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1276(UiViewInfo info)
	{
		return new DollGrabMachinePauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1277(UiViewInfo info)
	{
		return new DollGrabMachineHelpInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1278(UiViewInfo info)
	{
		return new DollGrabDeliveryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1279(UiViewInfo info)
	{
		return new DollGrabEndlessStartView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1280(UiViewInfo info)
	{
		return new MachineryFactoryTouchMoveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1281(UiViewInfo info)
	{
		return new WriteLetterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1282(UiViewInfo info)
	{
		return new LetterBackupDisplayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1283(UiViewInfo info)
	{
		return new QteHourglassView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1284(UiViewInfo info)
	{
		return new KurotatoTabMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1285(UiViewInfo info)
	{
		return new KurotatoAttrSelectMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1286(UiViewInfo info)
	{
		return new KurotatoBoxDropMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1287(UiViewInfo info)
	{
		return new KurotatoContentView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1288(UiViewInfo info)
	{
		return new KurotatoShopMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1289(UiViewInfo info)
	{
		return new KurotatoAttributeDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1290(UiViewInfo info)
	{
		return new KurotatoPopupDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1291(UiViewInfo info)
	{
		return new KurotatoPopupItemDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1292(UiViewInfo info)
	{
		return new KurotatoSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1293(UiViewInfo info)
	{
		return new KurotatoEnemyDetailBookMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1294(UiViewInfo info)
	{
		return new KurotatoRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1295(UiViewInfo info)
	{
		return new KurotatoHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1296(UiViewInfo info)
	{
		return new KurotatoLevelSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1297(UiViewInfo info)
	{
		return new KurotatoActivityOpen(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1298(UiViewInfo info)
	{
		return new KurotatoMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1299(UiViewInfo info)
	{
		return new KurotatoLimitedTimeRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1300(UiViewInfo info)
	{
		return new KurotatoNormalRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1301(UiViewInfo info)
	{
		return new KurotatoPauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1302(UiViewInfo info)
	{
		return new KurotatoPopupWeaponDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1303(UiViewInfo info)
	{
		return new KurotatoPopupUnlockRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1304(UiViewInfo info)
	{
		return new KurotatoPopupSaveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1305(UiViewInfo info)
	{
		return new KurotatoShopOpenTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1306(UiViewInfo info)
	{
		return new SheriffMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1307(UiViewInfo info)
	{
		return new SheriffReportPop(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1308(UiViewInfo info)
	{
		return new SheriffAnalysisResultPop(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1309(UiViewInfo info)
	{
		return new SheriffShowClueViewPop(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1310(UiViewInfo info)
	{
		return new SheriffShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1311(UiViewInfo info)
	{
		return new SheriffStartTrackPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1312(UiViewInfo info)
	{
		return new SheriffArrestPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1313(UiViewInfo info)
	{
		return new SheriffCriminalIdentityConfirmedView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1314(UiViewInfo info)
	{
		return new SheriffErrorView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1315(UiViewInfo info)
	{
		return new WuWaGoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1316(UiViewInfo info)
	{
		return new WuWaGoPauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1317(UiViewInfo info)
	{
		return new WuWaGoPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1318(UiViewInfo info)
	{
		return new GuQinActivityMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1319(UiViewInfo info)
	{
		return new GuqinView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1320(UiViewInfo info)
	{
		return new QuestMultiLineView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1321(UiViewInfo info)
	{
		return new FirstPersonTurretView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1322(UiViewInfo info)
	{
		return new QuestMultiLineTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1323(UiViewInfo info)
	{
		return new NewcomerJourneyChoseRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1324(UiViewInfo info)
	{
		return new NewcomerSplashView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1325(UiViewInfo info)
	{
		return new RoverlikeMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1326(UiViewInfo info)
	{
		return new RoverlikeQuestRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1327(UiViewInfo info)
	{
		return new RoverlikeHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1328(UiViewInfo info)
	{
		return new RoverlikeDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1329(UiViewInfo info)
	{
		return new RoverlikeRoleUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1330(UiViewInfo info)
	{
		return new RoverlikeLevelSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1331(UiViewInfo info)
	{
		return new RoverlikeTalentTreeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1332(UiViewInfo info)
	{
		return new RoverlikeTalentTreeUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1333(UiViewInfo info)
	{
		return new RoverlikeLootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1334(UiViewInfo info)
	{
		return new RoverlikeRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1335(UiViewInfo info)
	{
		return new RoverlikeLootUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1336(UiViewInfo info)
	{
		return new RoverlikeGeneralActionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1337(UiViewInfo info)
	{
		return new RoverlikeBlessingReplaceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1338(UiViewInfo info)
	{
		return new RoverlikeGeneralObtainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1339(UiViewInfo info)
	{
		return new RoverlikeGameShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1340(UiViewInfo info)
	{
		return new RoverlikePauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1341(UiViewInfo info)
	{
		return new RoverlikeResultView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1342(UiViewInfo info)
	{
		return new RoverlikeLevelTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1343(UiViewInfo info)
	{
		return new RoverlikeLootTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1344(UiViewInfo info)
	{
		return new RoverlikeInfoTipsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1345(UiViewInfo info)
	{
		return new RoverlikeRoleBlessingTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1346(UiViewInfo info)
	{
		return new RoverlikeUnlockTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1347(UiViewInfo info)
	{
		return new RoverlikeShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1348(UiViewInfo info)
	{
		return new PlotWordArtView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1349(UiViewInfo info)
	{
		return new PlotWordArtCaptionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1350(UiViewInfo info)
	{
		return new PlotArtWord2dView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1351(UiViewInfo info)
	{
		return new SwordControlGroundView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1352(UiViewInfo info)
	{
		return new SwordControlFlightView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1353(UiViewInfo info)
	{
		return new RecallFunctionView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1354(UiViewInfo info)
	{
		return new RecallLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1355(UiViewInfo info)
	{
		return new GiantSystemCollectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1356(UiViewInfo info)
	{
		return new GiantSystemMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1357(UiViewInfo info)
	{
		return new GiantSystemQuestView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1358(UiViewInfo info)
	{
		return new FarmGoldInstanceEntranceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1359(UiViewInfo info)
	{
		return new DangoBrawlBackpackView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1360(UiViewInfo info)
	{
		return new DangoBrawlBackpackShopRateView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1361(UiViewInfo info)
	{
		return new DangoBrawlMainView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1362(UiViewInfo info)
	{
		return new DangoBrawlLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1363(UiViewInfo info)
	{
		return new DangoBrawlLevelDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1364(UiViewInfo info)
	{
		return new DangoBrawlRoleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1365(UiViewInfo info)
	{
		return new DangoBrawlRoleUnlockView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1366(UiViewInfo info)
	{
		return new DangoBrawlRoleHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1367(UiViewInfo info)
	{
		return new DangoBrawlHandBookView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1368(UiViewInfo info)
	{
		return new DangoBrawlHandBookFilterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1369(UiViewInfo info)
	{
		return new DangoBrawlCombineView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1370(UiViewInfo info)
	{
		return new DangoBrawlPauseView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1371(UiViewInfo info)
	{
		return new DangoBrawlLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1372(UiViewInfo info)
	{
		return new DangoBrawlRewardsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1373(UiViewInfo info)
	{
		return new DangoBrawlSuccessSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1374(UiViewInfo info)
	{
		return new DangoBrawlFailureSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1375(UiViewInfo info)
	{
		return new DangoBrawlRoundSettleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1376(UiViewInfo info)
	{
		return new DangoBrawlSettleRoleBagDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1377(UiViewInfo info)
	{
		return new DangoBrawlChooseCardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1378(UiViewInfo info)
	{
		return new DangoBrawlBuffDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1379(UiViewInfo info)
	{
		return new DangoBrawlShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1380(UiViewInfo info)
	{
		return new DangoBrawlShopExchangePopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1381(UiViewInfo info)
	{
		return new DangoBrawlConfirmBoxView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1382(UiViewInfo info)
	{
		return new DangoBrawlShopStateTips(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1383(UiViewInfo info)
	{
		return new MatchThreeSelectLevelView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1384(UiViewInfo info)
	{
		return new MatchThreeLevelDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1385(UiViewInfo info)
	{
		return new MatchThreeRoleSelectView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1386(UiViewInfo info)
	{
		return new MatchThreePopupInfoView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1387(UiViewInfo info)
	{
		return new MatchThreeGameplayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1388(UiViewInfo info)
	{
		return new MatchThreeTargetPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1389(UiViewInfo info)
	{
		return new MatchThreeSuccessPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1390(UiViewInfo info)
	{
		return new MatchThreeFailPopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1391(UiViewInfo info)
	{
		return new MatchThreeConfirmBoxView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1392(UiViewInfo info)
	{
		return new PetalMechanicView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1393(UiViewInfo info)
	{
		return new SolarSchoolRootView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1394(UiViewInfo info)
	{
		return new SolarSchoolScheduleView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1395(UiViewInfo info)
	{
		return new SolarSchoolEventCheckView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1396(UiViewInfo info)
	{
		return new SolarSchoolInfoOverviewView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1397(UiViewInfo info)
	{
		return new SolarSchoolBagView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1398(UiViewInfo info)
	{
		return new SolarSchoolShopView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1399(UiViewInfo info)
	{
		return new SolarSchoolTipsPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1400(UiViewInfo info)
	{
		return new SolarSchoolConfirmPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1401(UiViewInfo info)
	{
		return new SolarSchoolSpecialBehaviorAcceptView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1402(UiViewInfo info)
	{
		return new SolarSchoolBuildPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1403(UiViewInfo info)
	{
		return new SolarSchoolFavorLevelUpPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1404(UiViewInfo info)
	{
		return new SolarSchoolUnlockItemPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1405(UiViewInfo info)
	{
		return new SolarSchoolJumpAccessPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1406(UiViewInfo info)
	{
		return new SolarSchoolBehaviorDonePopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1407(UiViewInfo info)
	{
		return new SolarSchoolSettingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1408(UiViewInfo info)
	{
		return new SolarSchoolVolumeView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1409(UiViewInfo info)
	{
		return new SolarSchoolEventPopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1410(UiViewInfo info)
	{
		return new SolarSchoolExamView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1411(UiViewInfo info)
	{
		return new SolarSchoolEntranceView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1412(UiViewInfo info)
	{
		return new SolarSchoolChooseEndingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1413(UiViewInfo info)
	{
		return new SolarSchoolEndingSummaryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1414(UiViewInfo info)
	{
		return new SolarSchoolQuestDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1415(UiViewInfo info)
	{
		return new SolarSchoolLetterView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1416(UiViewInfo info)
	{
		return new SolarSchoolForumView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1417(UiViewInfo info)
	{
		return new SolarSchoolAffairsView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1418(UiViewInfo info)
	{
		return new SolarSchoolVisualNovelDialogueView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1419(UiViewInfo info)
	{
		return new SolarSchoolRewardTipView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1420(UiViewInfo info)
	{
		return new SolarSchoolPrizeDrawingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1421(UiViewInfo info)
	{
		return new SolarSchoolPrizeDrawingTearView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1422(UiViewInfo info)
	{
		return new SolarSchoolNormalRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1423(UiViewInfo info)
	{
		return new SolarSchoolLimitTimeRewardView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1424(UiViewInfo info)
	{
		return new SolarSchoolGalleryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1425(UiViewInfo info)
	{
		return new SolarSchoolGalleryEndingDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1426(UiViewInfo info)
	{
		return new SolarSchoolGalleryCgDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1427(UiViewInfo info)
	{
		return new SolarSchoolGalleryOpDetailView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1428(UiViewInfo info)
	{
		return new SolarSchoolScratchTicketView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1429(UiViewInfo info)
	{
		return new SolarSchoolSaveView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1430(UiViewInfo info)
	{
		return new SolarSchoolLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1431(UiViewInfo info)
	{
		return new SolarSchoolUpgradePopupView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1432(UiViewInfo info)
	{
		return new SolarSchoolDayChangeLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1433(UiViewInfo info)
	{
		return new SolarSchoolLocationChangeLoadingView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1434(UiViewInfo info)
	{
		return new SolarSchoolMonthSummaryView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1435(UiViewInfo info)
	{
		return new PianoGameplayView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static UiViewBase CreateLeaf1436(UiViewInfo info)
	{
		return new AnimatedScreenTextView(info);
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	internal static TUiViewCtor? ResolveLegacyFactory(Type type)
	{
		return type.FullName switch
		{
			"CSharpScript.Game.Module.BattleUi.Views.BattleView" => ResolveLegacyLeaf0(type), 
			"MailBoxView" => ResolveLegacyLeaf1(type), 
			"CSharpScript.Game.Module.WorldMap.WorldMapView" => ResolveLegacyLeaf2(type), 
			"CSharpScript.Game.Module.RoleUi.RoleRootView" => ResolveLegacyLeaf3(type), 
			"RoleBreachView" => ResolveLegacyLeaf4(type), 
			"CSharpScript.Game.Module.Login.LoginQueueTipsView" => ResolveLegacyLeaf5(type), 
			"RoleLevelUpView" => ResolveLegacyLeaf6(type), 
			"RoleSelectionView" => ResolveLegacyLeaf7(type), 
			"RoleNewJoinView" => ResolveLegacyLeaf8(type), 
			"RoleNewJoinTipView" => ResolveLegacyLeaf9(type), 
			"TeamRoleSelectView" => ResolveLegacyLeaf10(type), 
			"TeamSceneRoleSelectView" => ResolveLegacyLeaf11(type), 
			"MultiTeamRoleSelectView" => ResolveLegacyLeaf12(type), 
			"QuickRoleSelectView" => ResolveLegacyLeaf13(type), 
			"PersonalQuickRoleSelectView" => ResolveLegacyLeaf14(type), 
			"ShopView" => ResolveLegacyLeaf15(type), 
			"CSharpScript.Game.Module.Area.AreaView" => ResolveLegacyLeaf16(type), 
			"CSharpScript.Game.Module.BattleUi.Views.BcView" => ResolveLegacyLeaf17(type), 
			"LoginOfficialView" => ResolveLegacyLeaf18(type), 
			"SdkPayProductInformationView" => ResolveLegacyLeaf19(type), 
			"SdkMailView" => ResolveLegacyLeaf20(type), 
			"SdkLoginView" => ResolveLegacyLeaf21(type), 
			"SdkTipsPopUpView" => ResolveLegacyLeaf22(type), 
			"SdkEnterTipsView" => ResolveLegacyLeaf23(type), 
			"SdkTipsMiddlePopUpView" => ResolveLegacyLeaf24(type), 
			"SdkLoadPopUpView" => ResolveLegacyLeaf25(type), 
			"CSharpScript.Game.Module.Login.LoginDebugPlayerNameView" => ResolveLegacyLeaf26(type), 
			"CSharpScript.Game.Module.Item.Views.ItemTipsView" => ResolveLegacyLeaf27(type), 
			"QuestView" => ResolveLegacyLeaf28(type), 
			"CSharpScript.Game.Module.Item.Views.NewItemTipsView" => ResolveLegacyLeaf29(type), 
			"PhantomTipsView" => ResolveLegacyLeaf30(type), 
			"RoleFavorHintView" => ResolveLegacyLeaf31(type), 
			"RoleGiftSplashView" => ResolveLegacyLeaf32(type), 
			"CSharpScript.Game.Module.Functional.FunctionView" => ResolveLegacyLeaf33(type), 
			"ItemHintView" => ResolveLegacyLeaf34(type), 
			"Formation2D" => ResolveLegacyLeaf35(type), 
			"Formation3D" => ResolveLegacyLeaf36(type), 
			"BattleTeam2D" => ResolveLegacyLeaf37(type), 
			"FormationEditView" => ResolveLegacyLeaf38(type), 
			"HelpView" => ResolveLegacyLeaf39(type), 
			"InventoryView" => ResolveLegacyLeaf40(type), 
			"CSharpScript.Game.Module.Inventory.Views.PhantomManageView" => ResolveLegacyLeaf41(type), 
			"PhantomManageConfigSelectView" => ResolveLegacyLeaf42(type), 
			"CSharpScript.Game.Module.Common.InputView.View.PhantomManageConfigRenameInputView" => ResolveLegacyLeaf43(type), 
			"DestroyPreviewView" => ResolveLegacyLeaf44(type), 
			"GuideTipsView" => ResolveLegacyLeaf45(type), 
			"GuideTutorialView" => ResolveLegacyLeaf46(type), 
			"HelpGuideView" => ResolveLegacyLeaf47(type), 
			"CSharpScript.Game.LevelGamePlay.SignalDeviceControl.SignalDeviceGuideView" => ResolveLegacyLeaf48(type), 
			"GuideFocusView" => ResolveLegacyLeaf49(type), 
			"GuideTutorialTipsView" => ResolveLegacyLeaf50(type), 
			"ItemRewardView" => ResolveLegacyLeaf51(type), 
			"AchievementRewardItemView" => ResolveLegacyLeaf52(type), 
			"CSharpScript.Game.LevelGamePlay.Cipher.CipherView" => ResolveLegacyLeaf53(type), 
			"CSharpScript.Game.LevelGamePlay.TimeTrackControl.TimeTrackControlView" => ResolveLegacyLeaf54(type), 
			"CSharpScript.Game.LevelGamePlay.LevelPickControl.PickInteractionView" => ResolveLegacyLeaf55(type), 
			"CSharpScript.Game.Module.BattleUi.Views.MView" => ResolveLegacyLeaf56(type), 
			"CSharpScript.Game.LevelGamePlay.LevelPickControl.MazeTipsLoseView" => ResolveLegacyLeaf57(type), 
			"CSharpScript.Game.LevelGamePlay.LevelPickControl.MazeTipsWinView" => ResolveLegacyLeaf58(type), 
			"CSharpScript.Game.LevelGamePlay.TurntableControl.TurntableControlView" => ResolveLegacyLeaf59(type), 
			"CSharpScript.Game.LevelGamePlay.SundialControl.SundialControlView" => ResolveLegacyLeaf60(type), 
			"PlotSubtitleView" => ResolveLegacyLeaf61(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolVisualNovelChoiceView" => ResolveLegacyLeaf62(type), 
			"CSharpScript.Game.Module.Plot.PlotView.PlotView" => ResolveLegacyLeaf63(type), 
			"CSharpScript.Game.Module.Plot.PlotView.PlotViewHud" => ResolveLegacyLeaf64(type), 
			"CSharpScript.Game.Module.Plot.PlotView.PlotViewGiantSubtitle" => ResolveLegacyLeaf65(type), 
			"CSharpScript.Game.Module.Plot.PlotView.PlotTransitionView" => ResolveLegacyLeaf66(type), 
			"CSharpScript.Game.Module.Plot.PlotView.PlotPhotoView" => ResolveLegacyLeaf67(type), 
			"CSharpScript.Game.Module.Plot.PlotView.PlotLogoView" => ResolveLegacyLeaf68(type), 
			"CSharpScript.Game.Module.Plot.PlotView.TransitionPopupView" => ResolveLegacyLeaf69(type), 
			"CSharpScript.Game.Module.Plot.PlotView.PlotHintView" => ResolveLegacyLeaf70(type), 
			"CSharpScript.Game.Module.Plot.PlotView.MusicSubtitleView" => ResolveLegacyLeaf71(type), 
			"CSharpScript.Game.Module.Plot.PlotView.SummaryPopView" => ResolveLegacyLeaf72(type), 
			"CSharpScript.Game.Module.Plot.PlotView.PlotReviewView" => ResolveLegacyLeaf73(type), 
			"CSharpScript.Game.Module.SolarSchool.View.VisualNovel.SolarSchoolVisualNovelReviewView" => ResolveLegacyLeaf74(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolVisualNovelCenterTextView" => ResolveLegacyLeaf75(type), 
			"CSharpScript.Game.Module.Plot.PlotView.AdmissionStudentCardView" => ResolveLegacyLeaf76(type), 
			"CSharpScript.Game.Module.Plot.PlotView.VideoPromptView" => ResolveLegacyLeaf77(type), 
			"NetWorkMaskView" => ResolveLegacyLeaf78(type), 
			"PlayStationNetWorkMaskView" => ResolveLegacyLeaf79(type), 
			"CreateCharacterView" => ResolveLegacyLeaf80(type), 
			"CSharpScript.Game.Module.MingSu.View.MingSuView" => ResolveLegacyLeaf81(type), 
			"WeaponRootView" => ResolveLegacyLeaf82(type), 
			"WeaponPreviewView" => ResolveLegacyLeaf83(type), 
			"WeaponReplaceView" => ResolveLegacyLeaf84(type), 
			"WeaponBreachSuccessView" => ResolveLegacyLeaf85(type), 
			"WeaponResonanceSuccessView" => ResolveLegacyLeaf86(type), 
			"CSharpScript.Game.Module.Login.LoginStatusView" => ResolveLegacyLeaf87(type), 
			"CSharpScript.Game.Module.Login.LoginOfficialStatusView" => ResolveLegacyLeaf88(type), 
			"CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonEntranceView" => ResolveLegacyLeaf89(type), 
			"CSharpScript.Game.Module.TowerDefence.TowerDefenseLevelView" => ResolveLegacyLeaf90(type), 
			"CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonVictoryView" => ResolveLegacyLeaf91(type), 
			"CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonFailView" => ResolveLegacyLeaf92(type), 
			"CSharpScript.Game.LevelGamePlay.FoxGamePlay.FoxFailureTipsView" => ResolveLegacyLeaf93(type), 
			"CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonRewardView" => ResolveLegacyLeaf94(type), 
			"CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonMonsterView" => ResolveLegacyLeaf95(type), 
			"CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonAreaView" => ResolveLegacyLeaf96(type), 
			"CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonGuideView" => ResolveLegacyLeaf97(type), 
			"LordGymEntranceView" => ResolveLegacyLeaf98(type), 
			"LordGymDifficultySelectView" => ResolveLegacyLeaf99(type), 
			"LordGymLordEntranceSelectView" => ResolveLegacyLeaf100(type), 
			"LordGymChallengeFailView" => ResolveLegacyLeaf101(type), 
			"LordGymChallengeRecordView" => ResolveLegacyLeaf102(type), 
			"LordGymThirdBossSelectView" => ResolveLegacyLeaf103(type), 
			"LordGymThirdDifficultySelectView" => ResolveLegacyLeaf104(type), 
			"LordGymFirstBossSelectView" => ResolveLegacyLeaf105(type), 
			"LordGymFirstDifficultySelectView" => ResolveLegacyLeaf106(type), 
			"LordGymSecondBossSelectView" => ResolveLegacyLeaf107(type), 
			"LordGymSecondDifficultySelectView" => ResolveLegacyLeaf108(type), 
			"LordGymThird5BossSelectView" => ResolveLegacyLeaf109(type), 
			"LordGymThird5DifficultySelectView" => ResolveLegacyLeaf110(type), 
			"LordGymThird5LittleLoadingView" => ResolveLegacyLeaf111(type), 
			"LordGymLoadingView" => ResolveLegacyLeaf112(type), 
			"LordGymThird5LoadingView" => ResolveLegacyLeaf113(type), 
			"GameplayEnterView" => ResolveLegacyLeaf114(type), 
			"GameplayFirstPassView" => ResolveLegacyLeaf115(type), 
			"SceneGameplayItemRewardView" => ResolveLegacyLeaf116(type), 
			"QuestHintView" => ResolveLegacyLeaf117(type), 
			"AccessPathPcView" => ResolveLegacyLeaf118(type), 
			"CSharpScript.Game.Module.Roulette.View.RouletteMainView" => ResolveLegacyLeaf119(type), 
			"ConfirmBoxView" => ResolveLegacyLeaf120(type), 
			"RacingBetsConfirmBoxView" => ResolveLegacyLeaf121(type), 
			"InteractionHintView" => ResolveLegacyLeaf122(type), 
			"VolumeView" => ResolveLegacyLeaf123(type), 
			"PowerView" => ResolveLegacyLeaf124(type), 
			"LevelUpView" => ResolveLegacyLeaf125(type), 
			"TimeOfDayView" => ResolveLegacyLeaf126(type), 
			"TimeOfDayLoadingView" => ResolveLegacyLeaf127(type), 
			"CSharpScript.Game.Module.DeadRevive.ReviveView" => ResolveLegacyLeaf128(type), 
			"CSharpScript.Game.Module.DeadRevive.MultiReviveView" => ResolveLegacyLeaf129(type), 
			"CSharpScript.Game.Module.DeadRevive.TowerDefenceReviveView" => ResolveLegacyLeaf130(type), 
			"CSharpScript.Game.Module.DeadRevive.ShareTimesReviveView" => ResolveLegacyLeaf131(type), 
			"WorldLevelUpView" => ResolveLegacyLeaf132(type), 
			"WorldLevelInfoView" => ResolveLegacyLeaf133(type), 
			"WorldLevelChangeConfirmView" => ResolveLegacyLeaf134(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattleRoleAffixDetailView" => ResolveLegacyLeaf135(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattleShopView" => ResolveLegacyLeaf136(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattleSelectTokenView" => ResolveLegacyLeaf137(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattleRandomEventView" => ResolveLegacyLeaf138(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattlePhantomSelectView" => ResolveLegacyLeaf139(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattleRoleBuffSelectView" => ResolveLegacyLeaf140(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattleRoleStarUpView" => ResolveLegacyLeaf141(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattleBuyRoleView" => ResolveLegacyLeaf142(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattleSettleView" => ResolveLegacyLeaf143(type), 
			"RogueBattleTeamEditView" => ResolveLegacyLeaf144(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattleLinkUnlockView" => ResolveLegacyLeaf145(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattleEnvironmentBuffView" => ResolveLegacyLeaf146(type), 
			"RogueBattleTokenSelectResultView" => ResolveLegacyLeaf147(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattleMapHelpView" => ResolveLegacyLeaf148(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattleFallbackView" => ResolveLegacyLeaf149(type), 
			"CSharpScript.Game.Module.GenericPrompt.GenericPromptView" => ResolveLegacyLeaf150(type), 
			"CSharpScript.Game.Module.JoinTeam.View.JoinTeamView" => ResolveLegacyLeaf151(type), 
			"MarqueeView" => ResolveLegacyLeaf152(type), 
			"CSharpScript.Game.Module.BattleUi.Views.BattleSequenceQteView" => ResolveLegacyLeaf153(type), 
			"UseBuffItemView" => ResolveLegacyLeaf154(type), 
			"CSharpScript.Game.Module.Menu.MenuView" => ResolveLegacyLeaf155(type), 
			"CommonKeySettingView" => ResolveLegacyLeaf156(type), 
			"VideoView" => ResolveLegacyLeaf157(type), 
			"LoginAgeTipView" => ResolveLegacyLeaf158(type), 
			"CSharpScript.Game.Module.UidShow.UidView" => ResolveLegacyLeaf159(type), 
			"NetWorkConfirmBoxView" => ResolveLegacyLeaf160(type), 
			"CommonSuccessView" => ResolveLegacyLeaf161(type), 
			"CSharpScript.Game.Module.Menu.SubViews.TextLanguageSettingView" => ResolveLegacyLeaf162(type), 
			"CSharpScript.Game.Module.Menu.SubViews.VoiceLanguageDownloadView" => ResolveLegacyLeaf163(type), 
			"CSharpScript.Game.Module.Menu.SubViews.VoiceLanguageSelectView" => ResolveLegacyLeaf164(type), 
			"FriendView" => ResolveLegacyLeaf165(type), 
			"FriendProcessView" => ResolveLegacyLeaf166(type), 
			"OnlineProcessView" => ResolveLegacyLeaf167(type), 
			"FriendSearchView" => ResolveLegacyLeaf168(type), 
			"FriendBlackListView" => ResolveLegacyLeaf169(type), 
			"FriendApplyView" => ResolveLegacyLeaf170(type), 
			"FriendMultipleApplyView" => ResolveLegacyLeaf171(type), 
			"CSharpScript.Game.Module.Roulette.View.RouletteAssemblyView" => ResolveLegacyLeaf172(type), 
			"SelectedFriendChatView" => ResolveLegacyLeaf173(type), 
			"ChatView" => ResolveLegacyLeaf174(type), 
			"QuickChatView" => ResolveLegacyLeaf175(type), 
			"ChatOption" => ResolveLegacyLeaf176(type), 
			"ChatExpressionView" => ResolveLegacyLeaf177(type), 
			"OnlineHallView" => ResolveLegacyLeaf178(type), 
			"OnlineSettingView" => ResolveLegacyLeaf179(type), 
			"OnlineSearchView" => ResolveLegacyLeaf180(type), 
			"OnlineApplyView" => ResolveLegacyLeaf181(type), 
			"OnlineMultipleApplyView" => ResolveLegacyLeaf182(type), 
			"OnlineChallengeApplyView" => ResolveLegacyLeaf183(type), 
			"OnlineMatchSuccessView" => ResolveLegacyLeaf184(type), 
			"OnlineChallengeStateView" => ResolveLegacyLeaf185(type), 
			"CSharpScript.Game.Module.InstanceDungeon.InstanceMatchingConfirm" => ResolveLegacyLeaf186(type), 
			"PayShopRootView" => ResolveLegacyLeaf187(type), 
			"GiftPackageDetailsView" => ResolveLegacyLeaf188(type), 
			"CommonExchangeView" => ResolveLegacyLeaf189(type), 
			"GachaMainView" => ResolveLegacyLeaf190(type), 
			"GachaResultView" => ResolveLegacyLeaf191(type), 
			"GachaScanView" => ResolveLegacyLeaf192(type), 
			"GachaSelectionView" => ResolveLegacyLeaf193(type), 
			"GachaPoolDetailView" => ResolveLegacyLeaf194(type), 
			"DrawMainViewNew" => ResolveLegacyLeaf195(type), 
			"CalabashUpgradeSuccessView" => ResolveLegacyLeaf196(type), 
			"PhantomBattleFettersView" => ResolveLegacyLeaf197(type), 
			"PhantomManagerConfigSharePopItem" => ResolveLegacyLeaf198(type), 
			"PhantomManagerConfigResetPopItem" => ResolveLegacyLeaf199(type), 
			"PhantomManagerConfigRemovePopItem" => ResolveLegacyLeaf200(type), 
			"PhantomManagerConfigEditPopItem" => ResolveLegacyLeaf201(type), 
			"WeeklyRogueEnvironmentTips" => ResolveLegacyLeaf202(type), 
			"VisionEquipmentView" => ResolveLegacyLeaf203(type), 
			"VisionIntensifyView" => ResolveLegacyLeaf204(type), 
			"VisionRecommendView" => ResolveLegacyLeaf205(type), 
			"VisionNewRecommendView" => ResolveLegacyLeaf206(type), 
			"VisionNewRecommendPreviewView" => ResolveLegacyLeaf207(type), 
			"VisionSkinView" => ResolveLegacyLeaf208(type), 
			"VisionAssembleView" => ResolveLegacyLeaf209(type), 
			"TimeOfDaySecondView" => ResolveLegacyLeaf210(type), 
			"PhonographView" => ResolveLegacyLeaf211(type), 
			"PhonographNewMusicView" => ResolveLegacyLeaf212(type), 
			"ExchangePopView" => ResolveLegacyLeaf213(type), 
			"GameplayExchangePopView" => ResolveLegacyLeaf214(type), 
			"CSharpScript.Game.Module.InstanceDungeon.PowerMagnificationRewardPopView" => ResolveLegacyLeaf215(type), 
			"VisionLevelUpSettingPopView" => ResolveLegacyLeaf216(type), 
			"TutorialView" => ResolveLegacyLeaf217(type), 
			"AdventureGuideView" => ResolveLegacyLeaf218(type), 
			"AcquireView" => ResolveLegacyLeaf219(type), 
			"InventoryGiftView" => ResolveLegacyLeaf220(type), 
			"InfoDisplayImgView" => ResolveLegacyLeaf221(type), 
			"InfoDisplayAttachmentBigImgView" => ResolveLegacyLeaf222(type), 
			"InfoDisplayTypeOneView" => ResolveLegacyLeaf223(type), 
			"InfoDisplayTypeTwoView" => ResolveLegacyLeaf224(type), 
			"InfoDisplayTypeThreeView" => ResolveLegacyLeaf225(type), 
			"InfoDisplayTypeFourView" => ResolveLegacyLeaf226(type), 
			"InfoDisplayTypeFourNewView" => ResolveLegacyLeaf227(type), 
			"InfoDisplayTypeFiveView" => ResolveLegacyLeaf228(type), 
			"MonthCardRewardView" => ResolveLegacyLeaf229(type), 
			"AttributeView" => ResolveLegacyLeaf230(type), 
			"CSharpScript.Game.Module.Common.RoleAttributeDetailView" => ResolveLegacyLeaf231(type), 
			"RoleSkillTreeInfoView" => ResolveLegacyLeaf232(type), 
			"RoleSkillInputView" => ResolveLegacyLeaf233(type), 
			"ReportView" => ResolveLegacyLeaf234(type), 
			"CSharpScript.Game.Module.RoleUi.RoleFavor.RoleFavorInfoView" => ResolveLegacyLeaf235(type), 
			"CSharpScript.Game.Module.RoleLangCustomModel.View.RoleLangCustomView" => ResolveLegacyLeaf236(type), 
			"CSharpScript.Game.Module.RoleLangCustomModel.View.RoleLangRemoveView" => ResolveLegacyLeaf237(type), 
			"CSharpScript.Game.Module.RoleLangCustomModel.View.RoleLangNetConfirmPop" => ResolveLegacyLeaf238(type), 
			"FunctionOpenView" => ResolveLegacyLeaf239(type), 
			"TowerNormalView" => ResolveLegacyLeaf240(type), 
			"TowerRewardView" => ResolveLegacyLeaf241(type), 
			"TowerApplyFloorDataView" => ResolveLegacyLeaf242(type), 
			"TowerFloorView" => ResolveLegacyLeaf243(type), 
			"TowerDetailView" => ResolveLegacyLeaf244(type), 
			"TowerVariationView" => ResolveLegacyLeaf245(type), 
			"TowerResetView" => ResolveLegacyLeaf246(type), 
			"TowerRecommendView" => ResolveLegacyLeaf247(type), 
			"TowerReviewView" => ResolveLegacyLeaf248(type), 
			"TowerFloorDetailView" => ResolveLegacyLeaf249(type), 
			"TowerGuideView" => ResolveLegacyLeaf250(type), 
			"TowerUnlockView" => ResolveLegacyLeaf251(type), 
			"TowerChallengeFormationView" => ResolveLegacyLeaf252(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.EventConditionFloatTips" => ResolveLegacyLeaf253(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.ChallengeAchieveFloatTips" => ResolveLegacyLeaf254(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.ChallengeWantedAchieveFloatTips" => ResolveLegacyLeaf255(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.ChallengeSuccessFloatTips" => ResolveLegacyLeaf256(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.ChallengeFailedFloatTips" => ResolveLegacyLeaf257(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.AdditionalTasksFloatTips" => ResolveLegacyLeaf258(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.DelegateCompletionFloatTips" => ResolveLegacyLeaf259(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.CountDownFloatTips" => ResolveLegacyLeaf260(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.TeamTeleportFloatTips" => ResolveLegacyLeaf261(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.UnOpenedAreaCountDownFloatTips" => ResolveLegacyLeaf262(type), 
			"CountDownChallengeView" => ResolveLegacyLeaf263(type), 
			"CSharpScript.Game.LevelGamePlay.CountDown.LevelGamePlayPrepareCountDownView" => ResolveLegacyLeaf264(type), 
			"CSharpScript.Game.LevelGamePlay.CountDown.LevelGamePlayMotorPrepareCountDownView" => ResolveLegacyLeaf265(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.DungeonClearanceFloatTips" => ResolveLegacyLeaf266(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.DungeonAutoExitFloatTips" => ResolveLegacyLeaf267(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.ChapterDivideFloatTips" => ResolveLegacyLeaf268(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.ChapterBattleDeclarationTips" => ResolveLegacyLeaf269(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.PrepareCountdownFloatTips" => ResolveLegacyLeaf270(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.ComboTeachingFloatTips" => ResolveLegacyLeaf271(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.DailyTaskEndFloatTips" => ResolveLegacyLeaf272(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.TaskEndTipsView" => ResolveLegacyLeaf273(type), 
			"PunishReportView" => ResolveLegacyLeaf274(type), 
			"CSharpScript.Game.Module.GeneralLogicTree.View.PunishReport.PunishReportSettlementView" => ResolveLegacyLeaf275(type), 
			"BattlePassMainView" => ResolveLegacyLeaf276(type), 
			"BattlePassBuyLevelView" => ResolveLegacyLeaf277(type), 
			"BattlePassPayView" => ResolveLegacyLeaf278(type), 
			"BattlePassUnlockView" => ResolveLegacyLeaf279(type), 
			"BattlePassUpLevelView" => ResolveLegacyLeaf280(type), 
			"BattlePassFirstOpenView" => ResolveLegacyLeaf281(type), 
			"CSharpScript.Game.Module.Cook.View.CookRootView" => ResolveLegacyLeaf282(type), 
			"CSharpScript.Game.Module.Cook.View.CookLevelView" => ResolveLegacyLeaf283(type), 
			"CSharpScript.Game.Module.Cook.View.CookRoleView" => ResolveLegacyLeaf284(type), 
			"CSharpScript.Game.Module.Cook.View.CookPopView" => ResolveLegacyLeaf285(type), 
			"CSharpScript.Game.Module.Cook.View.CookSuccessView" => ResolveLegacyLeaf286(type), 
			"CSharpScript.Game.Module.Manufacture.Compose.View.ComposeRootView" => ResolveLegacyLeaf287(type), 
			"CSharpScript.Game.Module.Manufacture.Common.LevelUpgradeView" => ResolveLegacyLeaf288(type), 
			"CSharpScript.Game.Module.Manufacture.Common.ManufactureHelpRoleView" => ResolveLegacyLeaf289(type), 
			"CSharpScript.Game.Module.Manufacture.Forging.View.ForgingRootView" => ResolveLegacyLeaf290(type), 
			"CSharpScript.Game.Module.Manufacture.Common.RewardPopView" => ResolveLegacyLeaf291(type), 
			"RoleHandBookRootView" => ResolveLegacyLeaf292(type), 
			"HandBookRoleView" => ResolveLegacyLeaf293(type), 
			"HandBookQuestPlotView" => ResolveLegacyLeaf294(type), 
			"CSharpScript.Game.Module.Menu.SubViews.ResolutionListView" => ResolveLegacyLeaf295(type), 
			"CSharpScript.Game.Module.Menu.SubViews.BrightnessView" => ResolveLegacyLeaf296(type), 
			"CSharpScript.Game.Module.Menu.SubViews.LogUploadView" => ResolveLegacyLeaf297(type), 
			"CSharpScript.Game.Module.Menu.SubViews.ToolWindowView" => ResolveLegacyLeaf298(type), 
			"CSharpScript.Game.Module.Menu.SubViews.VulkanSetView" => ResolveLegacyLeaf299(type), 
			"AdviceAllView" => ResolveLegacyLeaf300(type), 
			"AdviceView" => ResolveLegacyLeaf301(type), 
			"AdviceSortWordSelectView" => ResolveLegacyLeaf302(type), 
			"AdviceMutiSentenceSelectView" => ResolveLegacyLeaf303(type), 
			"AdviceWordSelectView" => ResolveLegacyLeaf304(type), 
			"AdviceExpressionView" => ResolveLegacyLeaf305(type), 
			"AdviceInfoView" => ResolveLegacyLeaf306(type), 
			"PhantomHandBookView" => ResolveLegacyLeaf307(type), 
			"WeaponHandBookView" => ResolveLegacyLeaf308(type), 
			"MonsterHandBookView" => ResolveLegacyLeaf309(type), 
			"ItemHandBookView" => ResolveLegacyLeaf310(type), 
			"AnimalHandBookView" => ResolveLegacyLeaf311(type), 
			"ChipHandBookView" => ResolveLegacyLeaf312(type), 
			"NounHandBookView" => ResolveLegacyLeaf313(type), 
			"HandBookPhotoView" => ResolveLegacyLeaf314(type), 
			"GeographyHandBookView" => ResolveLegacyLeaf315(type), 
			"HandBookQuestView" => ResolveLegacyLeaf316(type), 
			"HandBookEntranceView" => ResolveLegacyLeaf317(type), 
			"PhotographView" => ResolveLegacyLeaf318(type), 
			"PhotographSetupView" => ResolveLegacyLeaf319(type), 
			"PhotoSaveView" => ResolveLegacyLeaf320(type), 
			"FightPhotographView" => ResolveLegacyLeaf321(type), 
			"FightPhotoMainView" => ResolveLegacyLeaf322(type), 
			"FightPhotoRewardView" => ResolveLegacyLeaf323(type), 
			"FightPhotoResultView" => ResolveLegacyLeaf324(type), 
			"FightPhotoUnlockTipView" => ResolveLegacyLeaf325(type), 
			"FightPhotoEventTipView" => ResolveLegacyLeaf326(type), 
			"FightPhotoFocusView" => ResolveLegacyLeaf327(type), 
			"FightPhotoLoadingView" => ResolveLegacyLeaf328(type), 
			"FightPhotoSaveView" => ResolveLegacyLeaf329(type), 
			"CaptureCollectView" => ResolveLegacyLeaf330(type), 
			"PhotoCameraView" => ResolveLegacyLeaf331(type), 
			"PhotoMainView" => ResolveLegacyLeaf332(type), 
			"CSharpScript.Game.Module.DeadRevive.ReviveItemView" => ResolveLegacyLeaf333(type), 
			"PhantomBattleFettersObtainView" => ResolveLegacyLeaf334(type), 
			"CalabashUnlockItemView" => ResolveLegacyLeaf335(type), 
			"CSharpScript.Game.Module.BattleUiSet.View.BattleUiSetView" => ResolveLegacyLeaf336(type), 
			"CSharpScript.Game.InputSetting.CommonTouchUiEditView" => ResolveLegacyLeaf337(type), 
			"AchievementMainView" => ResolveLegacyLeaf338(type), 
			"AchievementDetailView" => ResolveLegacyLeaf339(type), 
			"AchievementCompleteTipsView" => ResolveLegacyLeaf340(type), 
			"AchievementFinishView" => ResolveLegacyLeaf341(type), 
			"CSharpScript.Game.Module.WorldMap.SubViews.ExploreProgressView" => ResolveLegacyLeaf342(type), 
			"RoleBreachSuccessView" => ResolveLegacyLeaf343(type), 
			"CSharpScript.Game.Module.Login.LoginServerView" => ResolveLegacyLeaf344(type), 
			"RoleGenderChangeView" => ResolveLegacyLeaf345(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.RemainStarWarningFloatTips" => ResolveLegacyLeaf346(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.RogueSilentAreaFloatTips" => ResolveLegacyLeaf347(type), 
			"ActivityCorniceMeetingSettleView" => ResolveLegacyLeaf348(type), 
			"RoleElementView" => ResolveLegacyLeaf349(type), 
			"ComboTeachingView" => ResolveLegacyLeaf350(type), 
			"PersonalOptionView" => ResolveLegacyLeaf351(type), 
			"PersonalRootView" => ResolveLegacyLeaf352(type), 
			"PersonalBirthView" => ResolveLegacyLeaf353(type), 
			"PersonalEditView" => ResolveLegacyLeaf354(type), 
			"PersonalRoleShowView" => ResolveLegacyLeaf355(type), 
			"PersonalCardView" => ResolveLegacyLeaf356(type), 
			"FrozenQteView" => ResolveLegacyLeaf357(type), 
			"InteractQteView" => ResolveLegacyLeaf358(type), 
			"YouHuQteView" => ResolveLegacyLeaf359(type), 
			"CSharpScript.Game.Module.BattleUi.Views.XiaKongQteView" => ResolveLegacyLeaf360(type), 
			"FreeRunningQteView" => ResolveLegacyLeaf361(type), 
			"CommonQteSingleClickView" => ResolveLegacyLeaf362(type), 
			"CommonQteNoIconSingleClickView" => ResolveLegacyLeaf363(type), 
			"CommonQteContinuousClickView" => ResolveLegacyLeaf364(type), 
			"CommonQteLongPressView" => ResolveLegacyLeaf365(type), 
			"CommonQteNoIconLongPressView" => ResolveLegacyLeaf366(type), 
			"CommonActivityView" => ResolveLegacyLeaf367(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.ActivityDirectTrainProView" => ResolveLegacyLeaf368(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity.DirectTrainDetailView" => ResolveLegacyLeaf369(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.UniversalComponents.ActivityRewardPopUpView" => ResolveLegacyLeaf370(type), 
			"LongShanView" => ResolveLegacyLeaf371(type), 
			"LongShanUnlockView" => ResolveLegacyLeaf372(type), 
			"ActivityRunView" => ResolveLegacyLeaf373(type), 
			"ActivityRunSuccessView" => ResolveLegacyLeaf374(type), 
			"ActivityRunFailView" => ResolveLegacyLeaf375(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.BossRush.BossRushMainView" => ResolveLegacyLeaf376(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.BossRush.BossRushBuffSelectInGameView" => ResolveLegacyLeaf377(type), 
			"ActivityTurntableRewardView" => ResolveLegacyLeaf378(type), 
			"ActivityUnlockTipView" => ResolveLegacyLeaf379(type), 
			"RoleIntroductionView" => ResolveLegacyLeaf380(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.UniversalComponents.ActivityConditionView" => ResolveLegacyLeaf381(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.UniversalComponents.CommonConditionView" => ResolveLegacyLeaf382(type), 
			"CSharpScript.Game.Module.ItemReward.CommonRewardView" => ResolveLegacyLeaf383(type), 
			"QuestRewardView" => ResolveLegacyLeaf384(type), 
			"ActivityCorniceMeetingMainView" => ResolveLegacyLeaf385(type), 
			"ExploreLevelRewardView" => ResolveLegacyLeaf386(type), 
			"CSharpScript.Game.Module.ItemReward.BattlePassExtraRewardView" => ResolveLegacyLeaf387(type), 
			"CSharpScript.Game.Module.ItemReward.CompositeRewardView" => ResolveLegacyLeaf388(type), 
			"WeeklyRogueInfoView" => ResolveLegacyLeaf389(type), 
			"WeeklyRogueSelectTokenView" => ResolveLegacyLeaf390(type), 
			"WeeklyRogueShopView" => ResolveLegacyLeaf391(type), 
			"WeeklyRogueActivityView" => ResolveLegacyLeaf392(type), 
			"WeeklyRogueRoleSelectView" => ResolveLegacyLeaf393(type), 
			"WeeklyRogueSelectArtifactView" => ResolveLegacyLeaf394(type), 
			"WeeklyRogueRewardPreviewView" => ResolveLegacyLeaf395(type), 
			"WeeklyRogueExtraRoomConfirmView" => ResolveLegacyLeaf396(type), 
			"CSharpScript.Game.Module.Roguelike.PhantomSelectView" => ResolveLegacyLeaf397(type), 
			"CSharpScript.Game.Module.Roguelike.PhantomReplaceView" => ResolveLegacyLeaf398(type), 
			"CSharpScript.Game.Module.Roguelike.PhantomSelectResultView" => ResolveLegacyLeaf399(type), 
			"CSharpScript.Game.Module.Roguelike.RoleBuffSelectView" => ResolveLegacyLeaf400(type), 
			"CSharpScript.Game.Module.Roguelike.RoleReplaceView" => ResolveLegacyLeaf401(type), 
			"CSharpScript.Game.Module.Roguelike.RoleSelectResultView" => ResolveLegacyLeaf402(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeSkillOverView" => ResolveLegacyLeaf403(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeRandomEventView" => ResolveLegacyLeaf404(type), 
			"CSharpScript.Game.Module.Roguelike.CommonSelectView" => ResolveLegacyLeaf405(type), 
			"CSharpScript.Game.Module.Roguelike.View.CommonSelectResultView" => ResolveLegacyLeaf406(type), 
			"CSharpScript.Game.Module.Roguelike.EventResultViewOneByOne" => ResolveLegacyLeaf407(type), 
			"CSharpScript.Game.Module.Roguelike.EventResultViewAll" => ResolveLegacyLeaf408(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeUnlockTips" => ResolveLegacyLeaf409(type), 
			"CSharpScript.Game.Module.DreamLink.DreamLinkDungeonView" => ResolveLegacyLeaf410(type), 
			"CSharpScript.Game.Module.DreamLink.DreamLinkMainView" => ResolveLegacyLeaf411(type), 
			"CSharpScript.Game.Module.DreamLink.DreamLinkWhiteCatView" => ResolveLegacyLeaf412(type), 
			"CSharpScript.Game.Module.DreamLink.DreamLinkWorldRunView" => ResolveLegacyLeaf413(type), 
			"CSharpScript.Game.Module.DreamLink.DreamLinkRewardViewEnergy" => ResolveLegacyLeaf414(type), 
			"CSharpScript.Game.Module.DreamLink.DreamLinkRewardViewLimit" => ResolveLegacyLeaf415(type), 
			"ActivityGeneralTipView" => ResolveLegacyLeaf416(type), 
			"CSharpScript.Game.Module.ItemReward.ExploreRewardView" => ResolveLegacyLeaf417(type), 
			"CSharpScript.Game.Module.DreamLink.DreamLinkWhiteCatSettleView" => ResolveLegacyLeaf418(type), 
			"WeeklyRogueSettleView" => ResolveLegacyLeaf419(type), 
			"WeeklyRogueExitPopView" => ResolveLegacyLeaf420(type), 
			"WeeklyRogueResultCheckView" => ResolveLegacyLeaf421(type), 
			"CSharpScript.Game.Module.Activity.View.InstanceEntrance.ActivityInstanceEntranceView" => ResolveLegacyLeaf422(type), 
			"CommunicateView" => ResolveLegacyLeaf423(type), 
			"FilterView" => ResolveLegacyLeaf424(type), 
			"VisionFilterView" => ResolveLegacyLeaf425(type), 
			"SortView" => ResolveLegacyLeaf426(type), 
			"ItemSelectView" => ResolveLegacyLeaf427(type), 
			"SignalDecodeViewV2" => ResolveLegacyLeaf428(type), 
			"CSharpScript.Game.LevelGamePlay.SignalDeviceControl.SignalDeviceView" => ResolveLegacyLeaf429(type), 
			"CSharpScript.Game.LevelGamePlay.SignalDeviceControl.SignalDeviceChasingMoonView" => ResolveLegacyLeaf430(type), 
			"QuestFailRangeTipsView" => ResolveLegacyLeaf431(type), 
			"CalabashRootView" => ResolveLegacyLeaf432(type), 
			"CSharpScript.Game.Module.RoleUi.RoleLevelUpSuccessAttributeView" => ResolveLegacyLeaf433(type), 
			"RoleLevelUpSuccessEffectView" => ResolveLegacyLeaf434(type), 
			"CSharpScript.Game.Module.Common.InputView.View.CommonSingleInputView" => ResolveLegacyLeaf435(type), 
			"CSharpScript.Game.Module.Common.InputView.View.CommonModifyNameInputView" => ResolveLegacyLeaf436(type), 
			"CSharpScript.Game.Module.Common.InputView.View.CommonMultiInputView" => ResolveLegacyLeaf437(type), 
			"CdKeyInputView" => ResolveLegacyLeaf438(type), 
			"CSharpScript.Game.Module.Common.InputView.View.VisionAssembleInputView" => ResolveLegacyLeaf439(type), 
			"PingView" => ResolveLegacyLeaf440(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RoadBook.RoadBookMainView" => ResolveLegacyLeaf441(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RoadBook.RoadBookTravelTaskView" => ResolveLegacyLeaf442(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RoadBook.RoadBookPhantomTaskView" => ResolveLegacyLeaf443(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RoadBook.RoadBookVehicleTaskView" => ResolveLegacyLeaf444(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RoadBook.RoadBookLevelTipsView" => ResolveLegacyLeaf445(type), 
			"CSharpScript.Game.Module.Roguelike.RogueInfoView" => ResolveLegacyLeaf446(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeShop" => ResolveLegacyLeaf447(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeSelectRoleView" => ResolveLegacyLeaf448(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeBossChallengeView" => ResolveLegacyLeaf449(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeBossChallengeBuffDetailView" => ResolveLegacyLeaf450(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeSettleView" => ResolveLegacyLeaf451(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeExitTips" => ResolveLegacyLeaf452(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.RoguelikeRoomFloatTips" => ResolveLegacyLeaf453(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeSkillView" => ResolveLegacyLeaf454(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeActivityView" => ResolveLegacyLeaf455(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeMemoryPlaceView" => ResolveLegacyLeaf456(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeTokenOverView" => ResolveLegacyLeaf457(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeAchievementView" => ResolveLegacyLeaf458(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeInstanceEntrySelectView" => ResolveLegacyLeaf459(type), 
			"CSharpScript.Game.Module.Roguelike.RogueCharacterRoomSelectView" => ResolveLegacyLeaf460(type), 
			"LoginDebugView" => ResolveLegacyLeaf461(type), 
			"CSharpScript.Game.Module.BattleUi.Views.BattleFloatTipsView" => ResolveLegacyLeaf462(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeSpecialDetailView" => ResolveLegacyLeaf463(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeSelectSpecialView" => ResolveLegacyLeaf464(type), 
			"SoundAreaPlayTips" => ResolveLegacyLeaf465(type), 
			"MemoryFragmentMainView" => ResolveLegacyLeaf466(type), 
			"ObtainFragmentView" => ResolveLegacyLeaf467(type), 
			"MemoryDetailView" => ResolveLegacyLeaf468(type), 
			"FragmentedCluesView" => ResolveLegacyLeaf469(type), 
			"LoadingView" => ResolveLegacyLeaf470(type), 
			"RacingBetsLoadingView" => ResolveLegacyLeaf471(type), 
			"RoleLoadingView" => ResolveLegacyLeaf472(type), 
			"ExploreDetailView" => ResolveLegacyLeaf473(type), 
			"MapAreaShowView" => ResolveLegacyLeaf474(type), 
			"MapExploreDetailView" => ResolveLegacyLeaf475(type), 
			"MapPlayPointDetailView" => ResolveLegacyLeaf476(type), 
			"MapExploreStoryView" => ResolveLegacyLeaf477(type), 
			"ExploreLevelView" => ResolveLegacyLeaf478(type), 
			"ExploreLevelPreviewView" => ResolveLegacyLeaf479(type), 
			"LordGymUnlockTipView" => ResolveLegacyLeaf480(type), 
			"CSharpScript.Game.Module.InstanceDungeon.DifficultUnlockTipView" => ResolveLegacyLeaf481(type), 
			"LordChallengeResultView" => ResolveLegacyLeaf482(type), 
			"ItemDeliverView" => ResolveLegacyLeaf483(type), 
			"NewMissionTips" => ResolveLegacyLeaf484(type), 
			"QuestLockPreview" => ResolveLegacyLeaf485(type), 
			"CSharpScript.Game.Module.WorldMap.SubViews.Popup.SilentAreaRewardPreviewPopView" => ResolveLegacyLeaf486(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeBlackFlowerPreviewView" => ResolveLegacyLeaf487(type), 
			"CSharpScript.Game.Module.Menu.KeySettingsView.RepeatKeyTipsView" => ResolveLegacyLeaf488(type), 
			"CSharpScript.Game.Module.Menu.KeySettingsView.ChangeActionTipsView" => ResolveLegacyLeaf489(type), 
			"CSharpScript.Game.Module.Menu.KeySettingsView.ChangeModeTipsView" => ResolveLegacyLeaf490(type), 
			"VisionRecoveryResultView" => ResolveLegacyLeaf491(type), 
			"VisionRecoveryBatchResultView" => ResolveLegacyLeaf492(type), 
			"VisionRefineAttributeSelectView" => ResolveLegacyLeaf493(type), 
			"VisionRefineResultView" => ResolveLegacyLeaf494(type), 
			"CSharpScript.Game.Module.MingSu.View.PupuVillageCollectView" => ResolveLegacyLeaf495(type), 
			"RoleTagDetailView" => ResolveLegacyLeaf496(type), 
			"CSharpScript.Game.Module.MingSu.View.CollectItemView" => ResolveLegacyLeaf497(type), 
			"CSharpScript.Game.Module.MingSu.View.DarkCoastDeliveryMainView" => ResolveLegacyLeaf498(type), 
			"CSharpScript.Game.Module.MingSu.View.DarkCoastDeliveryLevelUpView" => ResolveLegacyLeaf499(type), 
			"RoleBreakPreviewView" => ResolveLegacyLeaf500(type), 
			"CSharpScript.Game.Module.TowerDefence.TowerDefensePhantomView" => ResolveLegacyLeaf501(type), 
			"CSharpScript.Game.Module.TowerDefence.TowerDefenseWaveTipView" => ResolveLegacyLeaf502(type), 
			"CSharpScript.Game.Module.TowerDefence.TowerDefenseStrengthenTipsView" => ResolveLegacyLeaf503(type), 
			"CSharpScript.Game.Module.TowerDefence.TowerDefenseInBattleTips" => ResolveLegacyLeaf504(type), 
			"CSharpScript.Game.LevelGamePlay.TuningStand.TuningStandView" => ResolveLegacyLeaf505(type), 
			"MoonChasingMainView" => ResolveLegacyLeaf506(type), 
			"ActivityUnlockTipMoonChasingView" => ResolveLegacyLeaf507(type), 
			"MoonChasingUnlockRoleView" => ResolveLegacyLeaf508(type), 
			"BuildingTipsInfoView" => ResolveLegacyLeaf509(type), 
			"BuildingLevelUpView" => ResolveLegacyLeaf510(type), 
			"ScratchTicketMainView" => ResolveLegacyLeaf511(type), 
			"BusinessMainView" => ResolveLegacyLeaf512(type), 
			"BusinessTipsTravelView" => ResolveLegacyLeaf513(type), 
			"BusinessTipsShopView" => ResolveLegacyLeaf514(type), 
			"BusinessTipsBurstView" => ResolveLegacyLeaf515(type), 
			"BusinessTipsResultView" => ResolveLegacyLeaf516(type), 
			"BusinessTipsFinishView" => ResolveLegacyLeaf517(type), 
			"BusinessTipsPopularityUpView" => ResolveLegacyLeaf518(type), 
			"BusinessHelperView" => ResolveLegacyLeaf519(type), 
			"MoonChasingTaskView" => ResolveLegacyLeaf520(type), 
			"RewardMainView" => ResolveLegacyLeaf521(type), 
			"MoonChasingHandbookView" => ResolveLegacyLeaf522(type), 
			"MoonChasingMemoryView" => ResolveLegacyLeaf523(type), 
			"MoonChasingMemoryDetailView" => ResolveLegacyLeaf524(type), 
			"CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonEntranceRootView" => ResolveLegacyLeaf525(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk.MowingBuffView" => ResolveLegacyLeaf526(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk.MowingRiskBuffTipView" => ResolveLegacyLeaf527(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk.MowingBuffNewBuffTipsView" => ResolveLegacyLeaf528(type), 
			"BlackCoastActivityMainView" => ResolveLegacyLeaf529(type), 
			"BlackCoastActivityTaskView" => ResolveLegacyLeaf530(type), 
			"BlackCoastUnlockTipView" => ResolveLegacyLeaf531(type), 
			"RoleGrowingMainView" => ResolveLegacyLeaf532(type), 
			"RoleGrowingTaskView" => ResolveLegacyLeaf533(type), 
			"VersionPreheatQuestDetailView" => ResolveLegacyLeaf534(type), 
			"VersionPreheatVoteView" => ResolveLegacyLeaf535(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Spring25.Spring25DialogueView" => ResolveLegacyLeaf536(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Spring25.Spring25EnvelopeView" => ResolveLegacyLeaf537(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Spring25.Spring25InfoView" => ResolveLegacyLeaf538(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Spring25.Spring25LetterListView" => ResolveLegacyLeaf539(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Spring25.Spring25MainView" => ResolveLegacyLeaf540(type), 
			"MapTravelMainView" => ResolveLegacyLeaf541(type), 
			"TravelLevelTipsView" => ResolveLegacyLeaf542(type), 
			"ExploreMissionView" => ResolveLegacyLeaf543(type), 
			"CSharpScript.Game.Ui.MobileSwitchInputView" => ResolveLegacyLeaf544(type), 
			"ActivityRegressStartupView" => ResolveLegacyLeaf545(type), 
			"ActivityRegressMainView" => ResolveLegacyLeaf546(type), 
			"ActivityRecommendView" => ResolveLegacyLeaf547(type), 
			"ActivityRegressQuestionnaireView" => ResolveLegacyLeaf548(type), 
			"ActivityRegressTaskMainView" => ResolveLegacyLeaf549(type), 
			"CSharpScript.Game.LevelGamePlay.DigitalScreen.DigitalScreenaView" => ResolveLegacyLeaf550(type), 
			"CSharpScript.Game.LevelGamePlay.DigitalScreen.DigitalScreenbView" => ResolveLegacyLeaf551(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.WhiteCatWarningFloatTips" => ResolveLegacyLeaf552(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.BlackCatWarningFloatTips" => ResolveLegacyLeaf553(type), 
			"CSharpScript.Game.Module.Battle.BattleLinkView" => ResolveLegacyLeaf554(type), 
			"CSharpScript.Game.Module.Menu.SubViews.OperationPreferencesView" => ResolveLegacyLeaf555(type), 
			"CSharpScript.Game.Module.MailBind.Views.MailBindView" => ResolveLegacyLeaf556(type), 
			"SkinRootView" => ResolveLegacyLeaf557(type), 
			"CSharpScript.Game.LevelGamePlay.LifePoint.LifePointView" => ResolveLegacyLeaf558(type), 
			"CSharpScript.Game.LevelGamePlay.SceneInspection.CheckInteractionView" => ResolveLegacyLeaf559(type), 
			"RecommendQualityView" => ResolveLegacyLeaf560(type), 
			"MowingTowerMainView" => ResolveLegacyLeaf561(type), 
			"MowingTowerBuffView" => ResolveLegacyLeaf562(type), 
			"MowingTowerRewardView" => ResolveLegacyLeaf563(type), 
			"CSharpScript.Game.LevelGamePlay.BigStuffedDoll.BigStuffedDollView" => ResolveLegacyLeaf564(type), 
			"FlySettlementView" => ResolveLegacyLeaf565(type), 
			"SkinObtainView" => ResolveLegacyLeaf566(type), 
			"FlySkinObtainView" => ResolveLegacyLeaf567(type), 
			"SkinShowView" => ResolveLegacyLeaf568(type), 
			"SkinBuyDetailView" => ResolveLegacyLeaf569(type), 
			"FlySkinBuyDetailView" => ResolveLegacyLeaf570(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.DockyardView" => ResolveLegacyLeaf571(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.DockyardWareHouseView" => ResolveLegacyLeaf572(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.DockyardShopMainView" => ResolveLegacyLeaf573(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.DockyardInteractView" => ResolveLegacyLeaf574(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingDockView" => ResolveLegacyLeaf575(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.SailingView" => ResolveLegacyLeaf576(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.ShipSkinView" => ResolveLegacyLeaf577(type), 
			"CSharpScript.Game.LevelGamePlay.FishingQte.FishingQteView" => ResolveLegacyLeaf578(type), 
			"CSharpScript.Game.LevelGamePlay.FishingQte.FishingQtePauseView" => ResolveLegacyLeaf579(type), 
			"CSharpScript.Game.LevelGamePlay.FishingQte.FishingQteSuccessView" => ResolveLegacyLeaf580(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.DockyardInteractFinishTipsView" => ResolveLegacyLeaf581(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingTechRootView" => ResolveLegacyLeaf582(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingLevelUpTips" => ResolveLegacyLeaf583(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingWarningTips" => ResolveLegacyLeaf584(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingQuestView" => ResolveLegacyLeaf585(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingHandBookView" => ResolveLegacyLeaf586(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingTimeLimitView" => ResolveLegacyLeaf587(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingHandBookRewardView" => ResolveLegacyLeaf588(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingLoadingView" => ResolveLegacyLeaf589(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingTechLevelUpSuccessEffectView" => ResolveLegacyLeaf590(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingLevelUpView" => ResolveLegacyLeaf591(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.SubView.SkipMainQuestWindowView" => ResolveLegacyLeaf592(type), 
			"ShipTogetherView" => ResolveLegacyLeaf593(type), 
			"CSharpScript.Game.Module.HiddenBoss.HiddenBossWindow" => ResolveLegacyLeaf594(type), 
			"CSharpScript.Game.Module.Manufacture.Compose.View.ComposeCarryOnView" => ResolveLegacyLeaf595(type), 
			"CSharpScript.Game.Module.RoleMorph.View.LiuLiDaoLingView" => ResolveLegacyLeaf596(type), 
			"CSharpScript.Game.Module.RoleMorph.View.GuYingXiongKaiView" => ResolveLegacyLeaf597(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed.SolarSpeedResultView" => ResolveLegacyLeaf598(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed.SolarSpeedRewardView" => ResolveLegacyLeaf599(type), 
			"ShipTowerView" => ResolveLegacyLeaf600(type), 
			"RoleTowerActivityView" => ResolveLegacyLeaf601(type), 
			"RoleTowerLoadingView" => ResolveLegacyLeaf602(type), 
			"RoleTowerPrepareView" => ResolveLegacyLeaf603(type), 
			"RoleTowerMonsterDetailView" => ResolveLegacyLeaf604(type), 
			"RoleTowerTokenView" => ResolveLegacyLeaf605(type), 
			"RoleTowerRankView" => ResolveLegacyLeaf606(type), 
			"RoleTowerLevelSelectView" => ResolveLegacyLeaf607(type), 
			"RoleTowerRewardView" => ResolveLegacyLeaf608(type), 
			"RoleTowerVisionDetailView" => ResolveLegacyLeaf609(type), 
			"RoleTowerRolePropertyView" => ResolveLegacyLeaf610(type), 
			"RoleTowerMonsterSelectView" => ResolveLegacyLeaf611(type), 
			"RoleTowerCountdownView" => ResolveLegacyLeaf612(type), 
			"RoleTowerWaveView" => ResolveLegacyLeaf613(type), 
			"RoleTowerBossTipsView" => ResolveLegacyLeaf614(type), 
			"RoleTowerBuffDetailView" => ResolveLegacyLeaf615(type), 
			"RoleTowerPauseView" => ResolveLegacyLeaf616(type), 
			"RoleTowerSaveExitConfirmView" => ResolveLegacyLeaf617(type), 
			"RoleTowerFloorSettleView" => ResolveLegacyLeaf618(type), 
			"RoleTowerStarUpView" => ResolveLegacyLeaf619(type), 
			"RoleTowerResultView" => ResolveLegacyLeaf620(type), 
			"RoleTowerTimeRecordView" => ResolveLegacyLeaf621(type), 
			"RoleTowerExitButtonView" => ResolveLegacyLeaf622(type), 
			"ShipTowerBuffView" => ResolveLegacyLeaf623(type), 
			"ShipTowerFightFinishView" => ResolveLegacyLeaf624(type), 
			"ShipTowerDescView" => ResolveLegacyLeaf625(type), 
			"ShipTowerResetView" => ResolveLegacyLeaf626(type), 
			"ShipTowerGetBuffView" => ResolveLegacyLeaf627(type), 
			"ShipTowerCoverView" => ResolveLegacyLeaf628(type), 
			"ShipTowerRewardView" => ResolveLegacyLeaf629(type), 
			"ShipTowerPassBuffShowView" => ResolveLegacyLeaf630(type), 
			"ShipTowerTeamRecommendView" => ResolveLegacyLeaf631(type), 
			"ShipTowerMonsterDescView" => ResolveLegacyLeaf632(type), 
			"ShipTowerRecordView" => ResolveLegacyLeaf633(type), 
			"ShipTowerReviewView" => ResolveLegacyLeaf634(type), 
			"ShipTowerCountDownView" => ResolveLegacyLeaf635(type), 
			"ShipTowerShowBuffView" => ResolveLegacyLeaf636(type), 
			"ShipTowerLoadingView" => ResolveLegacyLeaf637(type), 
			"ShipTowerWelcomeView" => ResolveLegacyLeaf638(type), 
			"ShipTowerLevelInfoView" => ResolveLegacyLeaf639(type), 
			"CSharpScript.Game.LevelGamePlay.GravityFlip.GravityFlipView" => ResolveLegacyLeaf640(type), 
			"RacingBetsMainView" => ResolveLegacyLeaf641(type), 
			"RacingBetsRewardView" => ResolveLegacyLeaf642(type), 
			"RacingBetsBettingView" => ResolveLegacyLeaf643(type), 
			"RacingBetsMatchTableView" => ResolveLegacyLeaf644(type), 
			"RacingBetsGamePlayView" => ResolveLegacyLeaf645(type), 
			"RacingBetsGamePlayPreviewView" => ResolveLegacyLeaf646(type), 
			"RacingBetsHistoryView" => ResolveLegacyLeaf647(type), 
			"RacingBetsRankView" => ResolveLegacyLeaf648(type), 
			"RacingBetsDangoSkillView" => ResolveLegacyLeaf649(type), 
			"RacingBetsActivityRewardView" => ResolveLegacyLeaf650(type), 
			"RacingBetsDungeonBeginTip" => ResolveLegacyLeaf651(type), 
			"RacingBetsDangoSkillTip" => ResolveLegacyLeaf652(type), 
			"RacingBetsDangoFrameTipView" => ResolveLegacyLeaf653(type), 
			"RacingBetsDungeonResultView" => ResolveLegacyLeaf654(type), 
			"RacingBetsDangoActivityOpenTips" => ResolveLegacyLeaf655(type), 
			"DangoMonopolyMainView" => ResolveLegacyLeaf656(type), 
			"DangoMonopolyTaskView" => ResolveLegacyLeaf657(type), 
			"DangoMonopolyRoundShowView" => ResolveLegacyLeaf658(type), 
			"DangoMonopolyResultView" => ResolveLegacyLeaf659(type), 
			"DangoMonopolyBuffActiveView" => ResolveLegacyLeaf660(type), 
			"DangoMonopolyRoundBuffShowView" => ResolveLegacyLeaf661(type), 
			"DangoMonopolyTipsView" => ResolveLegacyLeaf662(type), 
			"DangoMonopolyRollDiceView" => ResolveLegacyLeaf663(type), 
			"DangoMonopolyTransitionView" => ResolveLegacyLeaf664(type), 
			"BabelTowerMainView" => ResolveLegacyLeaf665(type), 
			"BabelTowerNormalLevelChoseView" => ResolveLegacyLeaf666(type), 
			"BabelTowerHardLevelChoseView" => ResolveLegacyLeaf667(type), 
			"BabelTowerDeTermSelectView" => ResolveLegacyLeaf668(type), 
			"BabelTowerLevelInfoView" => ResolveLegacyLeaf669(type), 
			"BabelTowerBuffSelectView" => ResolveLegacyLeaf670(type), 
			"BabelTowerQuestView" => ResolveLegacyLeaf671(type), 
			"BabelTowerItemInfoView" => ResolveLegacyLeaf672(type), 
			"BabelTowerResetView" => ResolveLegacyLeaf673(type), 
			"BabelTowerBuffView" => ResolveLegacyLeaf674(type), 
			"BabelTowerSettlementView" => ResolveLegacyLeaf675(type), 
			"BabelTowerReviveView" => ResolveLegacyLeaf676(type), 
			"BabelTowerNewLevelTipsView" => ResolveLegacyLeaf677(type), 
			"BabelTowerHardLevelInfoView" => ResolveLegacyLeaf678(type), 
			"BabelTowerDeTermSelectViewNew" => ResolveLegacyLeaf679(type), 
			"BabelTowerHardLevelInfoViewNew" => ResolveLegacyLeaf680(type), 
			"BabelTowerRankView" => ResolveLegacyLeaf681(type), 
			"CSharpScript.Game.Module.TowerDefence.TowerDefenseRankView" => ResolveLegacyLeaf682(type), 
			"CSharpScript.Game.Module.TowerDefence.TowerDefenseRankViewV2" => ResolveLegacyLeaf683(type), 
			"CSharpScript.Game.Module.TowerDefence.TowerDefenseRewardView" => ResolveLegacyLeaf684(type), 
			"CSharpScript.Game.Module.TowerDefence.TowerDefenseSettleView" => ResolveLegacyLeaf685(type), 
			"CSharpScript.Game.Module.TowerDefence.TowerDefensePopupView" => ResolveLegacyLeaf686(type), 
			"CSharpScript.Game.Module.NetworkDetection.NetworkDetectionView" => ResolveLegacyLeaf687(type), 
			"CSharpScript.Game.Module.NetworkDetection.NetworkDetectionSelectServerView" => ResolveLegacyLeaf688(type), 
			"PlayerTitleInfoTip" => ResolveLegacyLeaf689(type), 
			"CSharpScript.Game.Module.Menu.SubViews.BasicGraphicSetting.BasicGraphicSettingView" => ResolveLegacyLeaf690(type), 
			"PreDownloadView" => ResolveLegacyLeaf691(type), 
			"AvignonActivityMainView" => ResolveLegacyLeaf692(type), 
			"AvignonStageTaskView" => ResolveLegacyLeaf693(type), 
			"AvignonUnlockTipView" => ResolveLegacyLeaf694(type), 
			"DangoAbyssInsSelectView" => ResolveLegacyLeaf695(type), 
			"DangoAbyssEntranceView" => ResolveLegacyLeaf696(type), 
			"CSharpScript.Game.Module.Dango.DangoAbyssRootView" => ResolveLegacyLeaf697(type), 
			"DangoAbyssLevelUpView" => ResolveLegacyLeaf698(type), 
			"DangoAbyssPluginEquipView" => ResolveLegacyLeaf699(type), 
			"CSharpScript.Game.Module.Dango.DangoAbyssSelectDangoView" => ResolveLegacyLeaf700(type), 
			"DangoAbyssPluginRecoveryView" => ResolveLegacyLeaf701(type), 
			"DangoAbyssPluginRecoveryResultView" => ResolveLegacyLeaf702(type), 
			"DangoAbyssRankView" => ResolveLegacyLeaf703(type), 
			"DangoAbyssWorldView" => ResolveLegacyLeaf704(type), 
			"DangoAbyssWorldLoadingView" => ResolveLegacyLeaf705(type), 
			"DangoAbyssInfoView" => ResolveLegacyLeaf706(type), 
			"DangoAbyssTimeLimitRewardView" => ResolveLegacyLeaf707(type), 
			"DangoAbyssCommonRewardView" => ResolveLegacyLeaf708(type), 
			"DangoAbyssShopView" => ResolveLegacyLeaf709(type), 
			"CSharpScript.Game.Module.Dango.DangoAbyssGetDangoView.DangoAbyssGetDangoView" => ResolveLegacyLeaf710(type), 
			"DangoAbyssActivityOpen" => ResolveLegacyLeaf711(type), 
			"DangoAbyssNpcTips" => ResolveLegacyLeaf712(type), 
			"RogueBattleSummaryView" => ResolveLegacyLeaf713(type), 
			"CSharpScript.Game.Module.RogueBattle.RogueBattleMapSummaryView" => ResolveLegacyLeaf714(type), 
			"CSharpScript.Game.Module.MapRogue.MapRogueMainView" => ResolveLegacyLeaf715(type), 
			"CSharpScript.Game.Module.PermanentRogue.RogueTokenIllustratedView" => ResolveLegacyLeaf716(type), 
			"CSharpScript.Game.Module.PermanentRogue.RogueIllustratedEventView" => ResolveLegacyLeaf717(type), 
			"CSharpScript.Game.Module.PermanentRogue.RogueIllustratedView" => ResolveLegacyLeaf718(type), 
			"CSharpScript.Game.Module.PermanentRogue.RogueTaskView" => ResolveLegacyLeaf719(type), 
			"CSharpScript.Game.Module.PermanentRogue.RogueDungeonEntryView" => ResolveLegacyLeaf720(type), 
			"CSharpScript.Game.Module.PermanentRogue.RogueSeasonEntranceView" => ResolveLegacyLeaf721(type), 
			"CSharpScript.Game.Module.PermanentRogue.RogueResSkillView" => ResolveLegacyLeaf722(type), 
			"CSharpScript.Game.Module.PermanentRogue.RogueResSkillOverView" => ResolveLegacyLeaf723(type), 
			"CSharpScript.Game.Module.MapRogue.MapRogueGridTakeView" => ResolveLegacyLeaf724(type), 
			"CSharpScript.Game.Module.MapRogue.MapRogueGridEventView" => ResolveLegacyLeaf725(type), 
			"CSharpScript.Game.Module.PermanentRogue.RogueResEndingView" => ResolveLegacyLeaf726(type), 
			"CSharpScript.Game.Module.PermanentRogue.RogueResEndingSubView" => ResolveLegacyLeaf727(type), 
			"CSharpScript.Game.Module.MapRogue.MapRogueRewardView" => ResolveLegacyLeaf728(type), 
			"CSharpScript.Game.Module.MapRogue.MapRogueCommonTipsView" => ResolveLegacyLeaf729(type), 
			"CSharpScript.Game.Module.MapRogue.MapRogueFloatTipsView" => ResolveLegacyLeaf730(type), 
			"CSharpScript.Game.Module.MapRogue.MapRogueExploreEndView" => ResolveLegacyLeaf731(type), 
			"CSharpScript.Game.Module.MapRogue.MapRogueExploreView" => ResolveLegacyLeaf732(type), 
			"CSharpScript.Game.Module.PermanentRogue.RogueResTrialView" => ResolveLegacyLeaf733(type), 
			"CSharpScript.Game.Module.PermanentRogue.RogueResOpenTips" => ResolveLegacyLeaf734(type), 
			"RogueBattleTeamRoleSelectView" => ResolveLegacyLeaf735(type), 
			"CSharpScript.Game.Module.CiacconaGal.CiacconaGalView" => ResolveLegacyLeaf736(type), 
			"CSharpScript.Game.Module.CiacconaGal.CiacconaGalChapterView" => ResolveLegacyLeaf737(type), 
			"CSharpScript.Game.Module.CiacconaGal.CiacconaGalEndingView" => ResolveLegacyLeaf738(type), 
			"CSharpScript.Game.Module.CiacconaGal.CiacconaGalChapterEntryView" => ResolveLegacyLeaf739(type), 
			"CSharpScript.Game.Module.CiacconaGal.CiacconaActivityRewardView" => ResolveLegacyLeaf740(type), 
			"CSharpScript.Game.Module.CiacconaGal.CiacconaGalEndingDetailView" => ResolveLegacyLeaf741(type), 
			"TermExplanationView" => ResolveLegacyLeaf742(type), 
			"CumulativeShopTaskView" => ResolveLegacyLeaf743(type), 
			"CSharpScript.Game.Module.Birthday.View.BirthdayRoleSelectView" => ResolveLegacyLeaf744(type), 
			"CSharpScript.Game.Module.Birthday.View.BirthdaySelectConfirmView" => ResolveLegacyLeaf745(type), 
			"CSharpScript.Game.Module.Birthday.View.BirthdayLetterView" => ResolveLegacyLeaf746(type), 
			"CSharpScript.Game.Module.BattleUi.Views.RailSlideView" => ResolveLegacyLeaf747(type), 
			"CSharpScript.Game.Module.BattleUi.Views.MotorcycleRailMoveView" => ResolveLegacyLeaf748(type), 
			"ResDownLoadView" => ResolveLegacyLeaf749(type), 
			"ResDownLoadMeOutOfMemoryView" => ResolveLegacyLeaf750(type), 
			"ResDownLoadLoadingView" => ResolveLegacyLeaf751(type), 
			"CSharpScript.Game.Module.PhantomArena.Battle.View.PhantomArenaBattleView" => ResolveLegacyLeaf752(type), 
			"CSharpScript.Game.Module.PhantomArena.Battle.View.PhantomArenaChangeCardView" => ResolveLegacyLeaf753(type), 
			"CSharpScript.Game.Module.PhantomArena.Battle.View.PhantomArenaBattleLoading" => ResolveLegacyLeaf754(type), 
			"CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb.PhantomArenaBattleDetailsView" => ResolveLegacyLeaf755(type), 
			"CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb.PhantomArenaBattleVsView" => ResolveLegacyLeaf756(type), 
			"CSharpScript.Game.Module.PhantomArena.Battle.View.CoreCard.PhantomArenaCoreCardView" => ResolveLegacyLeaf757(type), 
			"CSharpScript.Game.Module.PhantomArena.Battle.View.Start.PhantomArenaStartView" => ResolveLegacyLeaf758(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder.DeckBuilderCardInfoView" => ResolveLegacyLeaf759(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.PhantomArenaMainView" => ResolveLegacyLeaf760(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder.DeckBuilderCardDeleteView" => ResolveLegacyLeaf761(type), 
			"CSharpScript.Game.Module.PhantomArena.Common.CardReward.PhantomArenaCardsRewardView" => ResolveLegacyLeaf762(type), 
			"CSharpScript.Game.Module.PhantomArena.Common.CardReward.PhantomArenaCardOutlookRewardView" => ResolveLegacyLeaf763(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.Entrance.PhantomArenaEntranceView" => ResolveLegacyLeaf764(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.Entrance.PhantomArenaMatchView" => ResolveLegacyLeaf765(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.Collect.CollectCardDetailView" => ResolveLegacyLeaf766(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.Collect.PhantomArenaCollectView" => ResolveLegacyLeaf767(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.Entrance.PhantomArenaBattleResultView" => ResolveLegacyLeaf768(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.Entrance.PhantomArenaMasterInfoView" => ResolveLegacyLeaf769(type), 
			"CSharpScript.Game.Module.PhantomArena.Battle.View.RoleCutIn.PhantomArenaRoleCutInView" => ResolveLegacyLeaf770(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.Entrance.PhantomArenaEntranceShopMainView" => ResolveLegacyLeaf771(type), 
			"CSharpScript.Game.Module.Common.InputView.View.DeckRenameInputView" => ResolveLegacyLeaf772(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.DeckBuilder.DeckBuilderQuicklyBuildView" => ResolveLegacyLeaf773(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.DeckDetail.PhantomArenaDeckDetailView" => ResolveLegacyLeaf774(type), 
			"CSharpScript.Game.Module.PhantomArena.Battle.View.PhantomArenaCardBattleLoadingView" => ResolveLegacyLeaf775(type), 
			"CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb.PhantomArenaBattleFloatTips" => ResolveLegacyLeaf776(type), 
			"CSharpScript.Game.Module.PhantomArena.Common.RoleUnlock.PhantomArenaRoleUnlockView" => ResolveLegacyLeaf777(type), 
			"CSharpScript.Game.Module.PhantomArena.Common.BadgeUnlock.PhantomArenaBadgeUnlockView" => ResolveLegacyLeaf778(type), 
			"CSharpScript.Game.Module.PhantomArena.Battle.View.Bvb.PhantomArenaBattleDamageView" => ResolveLegacyLeaf779(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.Entrance.PhantomArenaActivityOpen" => ResolveLegacyLeaf780(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.Entrance.PhantomArenaHelpView" => ResolveLegacyLeaf781(type), 
			"CSharpScript.Game.Module.Battle.MoraleIndomitableLevelView" => ResolveLegacyLeaf782(type), 
			"CSharpScript.Game.Module.Battle.MoraleOccupiedSuccessView" => ResolveLegacyLeaf783(type), 
			"CSharpScript.Game.Module.Battle.MoraleLevelDecreaseView" => ResolveLegacyLeaf784(type), 
			"CSharpScript.Game.Module.Morale.MoraleAreaSumView" => ResolveLegacyLeaf785(type), 
			"CSharpScript.Game.Module.Morale.MoraleAreaInfoView" => ResolveLegacyLeaf786(type), 
			"CSharpScript.Game.Module.Morale.MoraleBuffView" => ResolveLegacyLeaf787(type), 
			"CSharpScript.Game.Module.Morale.MoraleBuffAddTips" => ResolveLegacyLeaf788(type), 
			"CSharpScript.Game.Module.Morale.MoraleBuffActiveTips" => ResolveLegacyLeaf789(type), 
			"CSharpScript.Game.Module.Morale.MoraleAreaBuffActiveTips" => ResolveLegacyLeaf790(type), 
			"CSharpScript.Game.Module.Morale.MoraleAreaProgressTips" => ResolveLegacyLeaf791(type), 
			"CSharpScript.Game.Module.Morale.MoralePrompt" => ResolveLegacyLeaf792(type), 
			"TrapDefenseBdSumView" => ResolveLegacyLeaf793(type), 
			"TrapDefenseBdQualityView" => ResolveLegacyLeaf794(type), 
			"TrapDefenseBdBuffSelectView" => ResolveLegacyLeaf795(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseBdBuffGetView" => ResolveLegacyLeaf796(type), 
			"TrapDefenseBdBuffStrengthenView" => ResolveLegacyLeaf797(type), 
			"TrapDefenseRoundTips" => ResolveLegacyLeaf798(type), 
			"TrapDefenseEventShopOpenTips" => ResolveLegacyLeaf799(type), 
			"TrapDefenseEventTerrainChangeTips" => ResolveLegacyLeaf800(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseRewardView" => ResolveLegacyLeaf801(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseBuildingDevelopMainView" => ResolveLegacyLeaf802(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseBuildingDevelopPreviewView" => ResolveLegacyLeaf803(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseBuildingDevelopBranchSelectView" => ResolveLegacyLeaf804(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefensePauseView" => ResolveLegacyLeaf805(type), 
			"TrapDefenseCountDownTips" => ResolveLegacyLeaf806(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseResultView" => ResolveLegacyLeaf807(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseBuildingMachineInfoView" => ResolveLegacyLeaf808(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseBuildingGangsInfoView" => ResolveLegacyLeaf809(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseMonsterView" => ResolveLegacyLeaf810(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseTalentTreeView" => ResolveLegacyLeaf811(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseMainView" => ResolveLegacyLeaf812(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseFixedRewardView" => ResolveLegacyLeaf813(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseMainLevelView" => ResolveLegacyLeaf814(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseRougeLevelView" => ResolveLegacyLeaf815(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseMapView" => ResolveLegacyLeaf816(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseShopView" => ResolveLegacyLeaf817(type), 
			"ShowerInviteView" => ResolveLegacyLeaf818(type), 
			"ShowerMainView" => ResolveLegacyLeaf819(type), 
			"QuestReviewMainView" => ResolveLegacyLeaf820(type), 
			"QuestReviewDetailView" => ResolveLegacyLeaf821(type), 
			"QuestReviewTipsView" => ResolveLegacyLeaf822(type), 
			"CSharpScript.Game.Module.Menu.SubViews.FilterSetting.FilterSettingView" => ResolveLegacyLeaf823(type), 
			"BeginnerCarnivalMainView" => ResolveLegacyLeaf824(type), 
			"BeginnerCarnivalRoleTaskView" => ResolveLegacyLeaf825(type), 
			"BeginnerCarnivalTaskView" => ResolveLegacyLeaf826(type), 
			"BeginnerCarnivalChoseRoleView" => ResolveLegacyLeaf827(type), 
			"SevenHillsUnlockTipView" => ResolveLegacyLeaf828(type), 
			"SevenHillsMainView" => ResolveLegacyLeaf829(type), 
			"SevenHillsStageTaskView" => ResolveLegacyLeaf830(type), 
			"FloroRanchMainView" => ResolveLegacyLeaf831(type), 
			"FloroRanchCardSelectView" => ResolveLegacyLeaf832(type), 
			"FloroRanchCardGroupSelectView" => ResolveLegacyLeaf833(type), 
			"FloroRanchPhaseTargetView" => ResolveLegacyLeaf834(type), 
			"FloroRanchPhaseSettleView" => ResolveLegacyLeaf835(type), 
			"FloroRanchCommonTipsView" => ResolveLegacyLeaf836(type), 
			"FloroRanchDungeonSelectView" => ResolveLegacyLeaf837(type), 
			"FloroRanchGamePlayExplainView" => ResolveLegacyLeaf838(type), 
			"FloroRanchGamePlayView" => ResolveLegacyLeaf839(type), 
			"FloroRanchDungeonFailSettleView" => ResolveLegacyLeaf840(type), 
			"FloroRanchDungeonSuccessSettleView" => ResolveLegacyLeaf841(type), 
			"FloroRanchDungeonEndlessSettleView" => ResolveLegacyLeaf842(type), 
			"FloroRanchHandBookView" => ResolveLegacyLeaf843(type), 
			"FloroRanchLimitRewardView" => ResolveLegacyLeaf844(type), 
			"FloroRanchPermanentRewardView" => ResolveLegacyLeaf845(type), 
			"FloroRanchRaceSelectView" => ResolveLegacyLeaf846(type), 
			"FloroRanchRandomEventView" => ResolveLegacyLeaf847(type), 
			"FloroRanchShopView" => ResolveLegacyLeaf848(type), 
			"FloroRanchShopTipView" => ResolveLegacyLeaf849(type), 
			"FloroRanchSkillView" => ResolveLegacyLeaf850(type), 
			"FloroRanchTechnologyView" => ResolveLegacyLeaf851(type), 
			"FloroRanchIncomeDetailView" => ResolveLegacyLeaf852(type), 
			"FloroRanchConfirmBoxView" => ResolveLegacyLeaf853(type), 
			"FloroRanchPauseView" => ResolveLegacyLeaf854(type), 
			"FloroRanchSkillTipView" => ResolveLegacyLeaf855(type), 
			"FloroRanchHelpView" => ResolveLegacyLeaf856(type), 
			"FloroRanchComicView" => ResolveLegacyLeaf857(type), 
			"FloroRanchUnlockTipView" => ResolveLegacyLeaf858(type), 
			"FloroRanchWeeklyMainView" => ResolveLegacyLeaf859(type), 
			"FloroRanchRecommendTipView" => ResolveLegacyLeaf860(type), 
			"KingShipMainView" => ResolveLegacyLeaf861(type), 
			"KingShipResultView" => ResolveLegacyLeaf862(type), 
			"KingShipLoadingView" => ResolveLegacyLeaf863(type), 
			"KingShipPlotView" => ResolveLegacyLeaf864(type), 
			"KingShipFailView" => ResolveLegacyLeaf865(type), 
			"LifePointDrawEntranceView" => ResolveLegacyLeaf866(type), 
			"LifePointDrawDetailView" => ResolveLegacyLeaf867(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.GenericPromptFloatTipsBase" => ResolveLegacyLeaf868(type), 
			"CommonGameMainView" => ResolveLegacyLeaf869(type), 
			"GreatSwordLevelSelectView" => ResolveLegacyLeaf870(type), 
			"GreatSwordCountDownView" => ResolveLegacyLeaf871(type), 
			"GreatSwordOpenTipsView" => ResolveLegacyLeaf872(type), 
			"CSharpScript.Game.LevelGamePlay.ItemInspect.View.Astrology.AstrologyItemInspectView" => ResolveLegacyLeaf873(type), 
			"CSharpScript.Game.LevelGamePlay.SeekTrace.View.SeekTraceView" => ResolveLegacyLeaf874(type), 
			"CSharpScript.Game.LevelGamePlay.SeekTrace.View.SeekTraceStartView" => ResolveLegacyLeaf875(type), 
			"CSharpScript.Game.LevelGamePlay.AnchorGameplay.AnchorGameplayView" => ResolveLegacyLeaf876(type), 
			"Theme26UnlockTipView" => ResolveLegacyLeaf877(type), 
			"Theme26MainView" => ResolveLegacyLeaf878(type), 
			"Theme26StageTaskView" => ResolveLegacyLeaf879(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.FunPlay.ActivityFunPlayView" => ResolveLegacyLeaf880(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.LineCross.LineCrossEntranceView" => ResolveLegacyLeaf881(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.LineCross.LineCrossDetailView" => ResolveLegacyLeaf882(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn.MoonSignInMainView" => ResolveLegacyLeaf883(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn.MoonSignInDetailView" => ResolveLegacyLeaf884(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn.MoonSignInRewardView" => ResolveLegacyLeaf885(type), 
			"RoleDevRootView" => ResolveLegacyLeaf886(type), 
			"CSharpScript.Game.Module.RoleUi.RoleDevelop.View.RoleDevelopRootView" => ResolveLegacyLeaf887(type), 
			"CSharpScript.Game.Module.RoleUi.RoleDevelop.View.RoleDevelopSelectTargetView" => ResolveLegacyLeaf888(type), 
			"QuestTreeMainView" => ResolveLegacyLeaf889(type), 
			"QuestTreeChapterView" => ResolveLegacyLeaf890(type), 
			"QuestTreeNodeDetailView" => ResolveLegacyLeaf891(type), 
			"QuestTreeNodeImageView" => ResolveLegacyLeaf892(type), 
			"QuestTreeAvailableListView" => ResolveLegacyLeaf893(type), 
			"PhantomFilterPopupView" => ResolveLegacyLeaf894(type), 
			"PhantomBatchConfirmPopupView" => ResolveLegacyLeaf895(type), 
			"PhantomMainPropertyPopupView" => ResolveLegacyLeaf896(type), 
			"PhantomSmartDiscardPopupView" => ResolveLegacyLeaf897(type), 
			"PhantomStackCountPopupView" => ResolveLegacyLeaf898(type), 
			"CSharpScript.Game.LevelGamePlay.ProjectPuzzle.ProjectorPuzzleView" => ResolveLegacyLeaf899(type), 
			"WuWuLogisticsMissionView" => ResolveLegacyLeaf900(type), 
			"CSharpScript.Game.Module.SlidingBlocks.View.SlidingBlocksView" => ResolveLegacyLeaf901(type), 
			"CSharpScript.Game.Module.SlidingBlocks.View.SlidingBlocksSettlementView" => ResolveLegacyLeaf902(type), 
			"CSharpScript.Game.Module.SlidingBlocks.View.SlidingBlocksLoadingView" => ResolveLegacyLeaf903(type), 
			"CSharpScript.Game.Module.ItemReward.PayRewardView" => ResolveLegacyLeaf904(type), 
			"WeeklyRoguePhantomRewardView" => ResolveLegacyLeaf905(type), 
			"VisionDirectionalFusionSelectTargetView" => ResolveLegacyLeaf906(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeEntranceView" => ResolveLegacyLeaf907(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeRoleAffixDetailView" => ResolveLegacyLeaf908(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikePhantomNewUnlockView" => ResolveLegacyLeaf909(type), 
			"CSharpScript.Game.Module.Roguelike.RoguelikeAchieveView" => ResolveLegacyLeaf910(type), 
			"SpecialTransitionView" => ResolveLegacyLeaf911(type), 
			"CSharpScript.Game.Module.Plot.PlotView.BlackScreenTextView" => ResolveLegacyLeaf912(type), 
			"VisionRefineSubResultView" => ResolveLegacyLeaf913(type), 
			"ActivityRegressNewVersionMainView" => ResolveLegacyLeaf914(type), 
			"FlySkinShowView" => ResolveLegacyLeaf915(type), 
			"SpecialItemSummonShowView" => ResolveLegacyLeaf916(type), 
			"EquipBuffItemDetailView" => ResolveLegacyLeaf917(type), 
			"RoleOrnamentShowView" => ResolveLegacyLeaf918(type), 
			"WeaponSkinShowView" => ResolveLegacyLeaf919(type), 
			"RacingBetsDangoTerrainView" => ResolveLegacyLeaf920(type), 
			"RacingBetsTerrainTip" => ResolveLegacyLeaf921(type), 
			"RacingBetsSpecialTip" => ResolveLegacyLeaf922(type), 
			"CSharpScript.Game.Module.PhantomArena.Prepare.Entrance.PhantomArenaRewardView" => ResolveLegacyLeaf923(type), 
			"TrapDefenseEventBossComingTips" => ResolveLegacyLeaf924(type), 
			"CSharpScript.Game.Module.TrapDefense.TrapDefenseTransitionView" => ResolveLegacyLeaf925(type), 
			"HonamiStoryInventoryView" => ResolveLegacyLeaf926(type), 
			"HonamiStoryBackpackView" => ResolveLegacyLeaf927(type), 
			"HonamiStoryPickUpBackpackView" => ResolveLegacyLeaf928(type), 
			"HonamiStoryPickUpMobileView" => ResolveLegacyLeaf929(type), 
			"HonamiStorySettleSuccessView" => ResolveLegacyLeaf930(type), 
			"HonamiStorySettleFailView" => ResolveLegacyLeaf931(type), 
			"HonamiStorySellConfirmBoxView" => ResolveLegacyLeaf932(type), 
			"HonamiStoryQuestView" => ResolveLegacyLeaf933(type), 
			"HonamiStoryQuestFinishView" => ResolveLegacyLeaf934(type), 
			"HonamiStoryShopView" => ResolveLegacyLeaf935(type), 
			"HonamiStoryMascotCollectBookView" => ResolveLegacyLeaf936(type), 
			"HonamiStoryMainLoadingView" => ResolveLegacyLeaf937(type), 
			"HonamiStorySmallLoadingView" => ResolveLegacyLeaf938(type), 
			"HonamiStoryLoadingView" => ResolveLegacyLeaf939(type), 
			"HonamiStoryPermanentTaskView" => ResolveLegacyLeaf940(type), 
			"HonamiStoryLimitTaskView" => ResolveLegacyLeaf941(type), 
			"HonamiStoryTechnologyView" => ResolveLegacyLeaf942(type), 
			"HonamiStoryLevelInfoView" => ResolveLegacyLeaf943(type), 
			"HonamiStoryItemCollectView" => ResolveLegacyLeaf944(type), 
			"HonamiStoryMainView" => ResolveLegacyLeaf945(type), 
			"HonamiStoryWeaponSelectView" => ResolveLegacyLeaf946(type), 
			"CSharpScript.Game.Module.HonamiStory.HonamiStoryTechSuccessEffectView" => ResolveLegacyLeaf947(type), 
			"HonamiStoryLeaveTip" => ResolveLegacyLeaf948(type), 
			"HonamiStoryPollutionLevelUpdateView" => ResolveLegacyLeaf949(type), 
			"HonamiStorySafeLeaveUpdateView" => ResolveLegacyLeaf950(type), 
			"HonamiWeaponRewardView" => ResolveLegacyLeaf951(type), 
			"HonamiStoryUnlockTipView" => ResolveLegacyLeaf952(type), 
			"HonamiStoryNewTipsView" => ResolveLegacyLeaf953(type), 
			"SurvivorsTalentTreeView" => ResolveLegacyLeaf954(type), 
			"SurvivorsTalentUnlockView" => ResolveLegacyLeaf955(type), 
			"SurvivorsTeamEditView" => ResolveLegacyLeaf956(type), 
			"SurvivorsHandbookView" => ResolveLegacyLeaf957(type), 
			"SurvivorsRogueShopView" => ResolveLegacyLeaf958(type), 
			"CSharpScript.Game.Module.SurvivorsRogue.RogueFlow.View.SurvivorsRogueEvolveView" => ResolveLegacyLeaf959(type), 
			"SurvivorsRogueGeneralObtainView" => ResolveLegacyLeaf960(type), 
			"SurvivorsRogueSettleView" => ResolveLegacyLeaf961(type), 
			"SurvivorsRogueSettleExternalView" => ResolveLegacyLeaf962(type), 
			"SurvivorsRogueRewardView" => ResolveLegacyLeaf963(type), 
			"SurvivorsRogueMainView" => ResolveLegacyLeaf964(type), 
			"SurvivorsRogueExitView" => ResolveLegacyLeaf965(type), 
			"SurvivorsCardTipsView" => ResolveLegacyLeaf966(type), 
			"SurvivorsAttributeDetailView" => ResolveLegacyLeaf967(type), 
			"SurvivorsLevelDetailView" => ResolveLegacyLeaf968(type), 
			"SurvivorsTabMainView" => ResolveLegacyLeaf969(type), 
			"SurvivorsWeaponUnlockView" => ResolveLegacyLeaf970(type), 
			"SurvivorsWeaponAttributeView" => ResolveLegacyLeaf971(type), 
			"RoleSkillMergeView" => ResolveLegacyLeaf972(type), 
			"ItemHintViewNew" => ResolveLegacyLeaf973(type), 
			"PersonalPlayerTitleUnLockTipsView" => ResolveLegacyLeaf974(type), 
			"CSharpScript.Game.Module.Menu.SubViews.EyeProtect.EyeProtectView" => ResolveLegacyLeaf975(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing.PrizeDrawingMainView" => ResolveLegacyLeaf976(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.PrizeDrawing.ActivityPrizeDrawingTearView" => ResolveLegacyLeaf977(type), 
			"CSharpScript.Game.Module.Infrastructure.InfrastructureMainView" => ResolveLegacyLeaf978(type), 
			"CSharpScript.Game.Module.Infrastructure.InfrArchiveMainView" => ResolveLegacyLeaf979(type), 
			"CSharpScript.Game.Module.Infrastructure.InfrastructureSettleView" => ResolveLegacyLeaf980(type), 
			"CSharpScript.Game.Module.Infrastructure.InfrLimitTaskMainView" => ResolveLegacyLeaf981(type), 
			"CSharpScript.Game.Module.Infrastructure.InfrastructureShopMainView" => ResolveLegacyLeaf982(type), 
			"CSharpScript.Game.Module.Infrastructure.InfrRoadNetworkMainView" => ResolveLegacyLeaf983(type), 
			"CSharpScript.Game.Module.Infrastructure.InfrMaterialsDeliveryView" => ResolveLegacyLeaf984(type), 
			"CSharpScript.Game.Module.Infrastructure.InfrRoadNetworkInfoView" => ResolveLegacyLeaf985(type), 
			"CSharpScript.Game.Module.WorldMap.RegionalTerminal.View.RegionalTerminalOverviewView" => ResolveLegacyLeaf986(type), 
			"CSharpScript.Game.Module.VillageInfr.VillageInfrMainView" => ResolveLegacyLeaf987(type), 
			"CSharpScript.Game.Module.VillageInfr.VillageInfrTaskMainView" => ResolveLegacyLeaf988(type), 
			"CSharpScript.Game.Module.VillageInfr.VillageInfrBuildFinishTipView" => ResolveLegacyLeaf989(type), 
			"CSharpScript.Game.Module.VillageInfr.VillageInfrWorldBuildView" => ResolveLegacyLeaf990(type), 
			"CSharpScript.Game.Module.VillageInfr.VillageInfrBuildInfoView" => ResolveLegacyLeaf991(type), 
			"CSharpScript.Game.Module.VillageInfr.VillageInfrNewTipsView" => ResolveLegacyLeaf992(type), 
			"PilotThrowView" => ResolveLegacyLeaf993(type), 
			"DeadEyeModeView" => ResolveLegacyLeaf994(type), 
			"DeadEyeFloaterShooterView" => ResolveLegacyLeaf995(type), 
			"CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup.ComposePopupView" => ResolveLegacyLeaf996(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.PreWarm.ActivityPreWarmMainView" => ResolveLegacyLeaf997(type), 
			"AdvanceNoticeRootView" => ResolveLegacyLeaf998(type), 
			"SubPackageDownLoadView" => ResolveLegacyLeaf999(type), 
			"SubPackageDownLoadFreeSpaceTipsView" => ResolveLegacyLeaf1000(type), 
			"SubPackageDownLoadClearTipsView" => ResolveLegacyLeaf1001(type), 
			"SubPackageDownLoadMobileClearPopView" => ResolveLegacyLeaf1002(type), 
			"DrinksSelectRoleView" => ResolveLegacyLeaf1003(type), 
			"DrinksGamePlayMainView" => ResolveLegacyLeaf1004(type), 
			"DrinksShowView" => ResolveLegacyLeaf1005(type), 
			"ActivityGamePlayPlotView" => ResolveLegacyLeaf1006(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorBrochureView" => ResolveLegacyLeaf1007(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorAlbumView" => ResolveLegacyLeaf1008(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorBrochureDetailView" => ResolveLegacyLeaf1009(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorBrochureCompletedView" => ResolveLegacyLeaf1010(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorAlbumPropView" => ResolveLegacyLeaf1011(type), 
			"GuessJokerGamePlayView" => ResolveLegacyLeaf1012(type), 
			"GuessJokerSelectRoleView" => ResolveLegacyLeaf1013(type), 
			"GuessJokerSettleWinView" => ResolveLegacyLeaf1014(type), 
			"GuessJokerSettleFailView" => ResolveLegacyLeaf1015(type), 
			"GuessJokerFloatTipsView" => ResolveLegacyLeaf1016(type), 
			"Aki.Game.Module.Activity.ActivityContent.Encircle.View.EncirclePlayView" => ResolveLegacyLeaf1017(type), 
			"Aki.Game.Module.Activity.ActivityContent.Encircle.View.EncircleSelectLevelView" => ResolveLegacyLeaf1018(type), 
			"Aki.Game.Module.Activity.ActivityContent.Encircle.View.EncircleLevelDetailView" => ResolveLegacyLeaf1019(type), 
			"Aki.Game.Module.Activity.ActivityContent.Encircle.View.EncircleResultView" => ResolveLegacyLeaf1020(type), 
			"WeatherCentralMainView" => ResolveLegacyLeaf1021(type), 
			"WeatherUnlockTipsView" => ResolveLegacyLeaf1022(type), 
			"MotorcycleRootView" => ResolveLegacyLeaf1023(type), 
			"MotorcycleRewardPreviewView" => ResolveLegacyLeaf1024(type), 
			"MotorcycleTechTreeDetailView" => ResolveLegacyLeaf1025(type), 
			"MotorcycleTechTreeLevelDetailView" => ResolveLegacyLeaf1026(type), 
			"MotorcycleTechTreeSwitchView" => ResolveLegacyLeaf1027(type), 
			"MotorcycleLevelAttrDetailView" => ResolveLegacyLeaf1028(type), 
			"MotorcycleConditionView" => ResolveLegacyLeaf1029(type), 
			"MotorcycleLevelUpView" => ResolveLegacyLeaf1030(type), 
			"MotorcycleDiyRootView" => ResolveLegacyLeaf1031(type), 
			"MotorcycleDiyEditRootView" => ResolveLegacyLeaf1032(type), 
			"MotorcycleDiyImportPresetView" => ResolveLegacyLeaf1033(type), 
			"MotorcycleDiyOverviewView" => ResolveLegacyLeaf1034(type), 
			"MotorcycleDiyEditOverviewView" => ResolveLegacyLeaf1035(type), 
			"MotorcycleDiyStickerPreviewView" => ResolveLegacyLeaf1036(type), 
			"MotorcycleDiyDecorationPreviewView" => ResolveLegacyLeaf1037(type), 
			"MotorcycleDiyNameInputView" => ResolveLegacyLeaf1038(type), 
			"MotorcycleDiySkinView" => ResolveLegacyLeaf1039(type), 
			"MotorcycleScenePopupView" => ResolveLegacyLeaf1040(type), 
			"MotorSkinBuyDetailView" => ResolveLegacyLeaf1041(type), 
			"MotorcycleTogetherView" => ResolveLegacyLeaf1042(type), 
			"MotorcycleCountDownView" => ResolveLegacyLeaf1043(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage.ActivityMotorLinkageRewardView" => ResolveLegacyLeaf1044(type), 
			"MotorcycleMusicPlayerView" => ResolveLegacyLeaf1045(type), 
			"MotorcycleMusicDetailView" => ResolveLegacyLeaf1046(type), 
			"MotorcycleMusicSortView" => ResolveLegacyLeaf1047(type), 
			"MotorMusicNewMusicTips" => ResolveLegacyLeaf1048(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour.MotorParkourMainView" => ResolveLegacyLeaf1049(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour.MotorParkourRewardView" => ResolveLegacyLeaf1050(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour.MotorParkourSettleView" => ResolveLegacyLeaf1051(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour.MotorParkourBattleView" => ResolveLegacyLeaf1052(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour.MotorParkourTimerView" => ResolveLegacyLeaf1053(type), 
			"MotorRaceSettlementView" => ResolveLegacyLeaf1054(type), 
			"ArtemisActivityRoleChatView" => ResolveLegacyLeaf1055(type), 
			"ArtemisActivityCertificationView" => ResolveLegacyLeaf1056(type), 
			"ArtemisQteView" => ResolveLegacyLeaf1057(type), 
			"ActivityTagInfoHelpView" => ResolveLegacyLeaf1058(type), 
			"CSharpScript.Game.Module.MingSu.View.LaHaiLuoCollectView" => ResolveLegacyLeaf1059(type), 
			"PhoneMsgTipViewB" => ResolveLegacyLeaf1060(type), 
			"PhoneMsgTipViewC" => ResolveLegacyLeaf1061(type), 
			"PhoneMsgPanelViewBig" => ResolveLegacyLeaf1062(type), 
			"PhoneMsgPanelViewSmall" => ResolveLegacyLeaf1063(type), 
			"PhoneMsgSettingView" => ResolveLegacyLeaf1064(type), 
			"CSharpScript.Game.Module.PhoneMessage.PhoneViewFilterPanel" => ResolveLegacyLeaf1065(type), 
			"CSharpScript.Game.Module.GenericPrompt.View.VisionSettlementTips" => ResolveLegacyLeaf1066(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Coop.CoopRoleSelectView" => ResolveLegacyLeaf1067(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Coop.CoopEntranceView" => ResolveLegacyLeaf1068(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Coop.CoopSpRewardView" => ResolveLegacyLeaf1069(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Coop.CoopPhotoPreviewView" => ResolveLegacyLeaf1070(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Coop.CoopUpGrateView" => ResolveLegacyLeaf1071(type), 
			"FurnitureDesignView" => ResolveLegacyLeaf1072(type), 
			"FurniturePresetView" => ResolveLegacyLeaf1073(type), 
			"FurnitureHandBookView" => ResolveLegacyLeaf1074(type), 
			"FurnitureGetWayView" => ResolveLegacyLeaf1075(type), 
			"FurnitureAreaSelectView" => ResolveLegacyLeaf1076(type), 
			"FurnitureShopView" => ResolveLegacyLeaf1077(type), 
			"WheelTowerRoundSelectView" => ResolveLegacyLeaf1078(type), 
			"WheelTowerBuffSelectView" => ResolveLegacyLeaf1079(type), 
			"WheelTowerTeamSelectView" => ResolveLegacyLeaf1080(type), 
			"WheelTowerModeSelectView" => ResolveLegacyLeaf1081(type), 
			"WheelTowerResultView" => ResolveLegacyLeaf1082(type), 
			"ActivityWheelTowerRewardView" => ResolveLegacyLeaf1083(type), 
			"WheelTowerRecordPopupView" => ResolveLegacyLeaf1084(type), 
			"WheelTowerRoundTipsView" => ResolveLegacyLeaf1085(type), 
			"WheelTowerMainView" => ResolveLegacyLeaf1086(type), 
			"WheelTowerModeDetailView" => ResolveLegacyLeaf1087(type), 
			"WheelTowerPrepareView" => ResolveLegacyLeaf1088(type), 
			"WheelTowerRecordView" => ResolveLegacyLeaf1089(type), 
			"WheelTowerEnhanceRoleView" => ResolveLegacyLeaf1090(type), 
			"WheelTowerLoadingView" => ResolveLegacyLeaf1091(type), 
			"WheelTowerSettlementView" => ResolveLegacyLeaf1092(type), 
			"WheelTowerBossHandBookView" => ResolveLegacyLeaf1093(type), 
			"WheelTowerLimitRewardView" => ResolveLegacyLeaf1094(type), 
			"WheelTowerRecommendView" => ResolveLegacyLeaf1095(type), 
			"WheelTowerScoreLevelRuleView" => ResolveLegacyLeaf1096(type), 
			"WheelTowerBossBuffTip" => ResolveLegacyLeaf1097(type), 
			"WheelTowerSeasonRewardView" => ResolveLegacyLeaf1098(type), 
			"WheelTowerCoverRecordPopupView" => ResolveLegacyLeaf1099(type), 
			"WheelTowerReviewView" => ResolveLegacyLeaf1100(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season.WheelTowerMedalDetailView" => ResolveLegacyLeaf1101(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season.WheelTowerSeasonMedalView" => ResolveLegacyLeaf1102(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season.WheelTowerSeasonOverviewView" => ResolveLegacyLeaf1103(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season.WheelTowerSeasonReviewView" => ResolveLegacyLeaf1104(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.WheelTower.View.Season.WheelTowerMedalRuleView" => ResolveLegacyLeaf1105(type), 
			"CSharpScript.Game.LevelGamePlay.RollBlock.View.RollBlockView" => ResolveLegacyLeaf1106(type), 
			"PanoramicPointUnlockTipsView" => ResolveLegacyLeaf1107(type), 
			"ActivityNewPlayerSupportTrialRoleView" => ResolveLegacyLeaf1108(type), 
			"ActivityNewPlayerSupportRewardView" => ResolveLegacyLeaf1109(type), 
			"ActivityNewPlayerSupportStartupView" => ResolveLegacyLeaf1110(type), 
			"NewPlayerAdventureV2View" => ResolveLegacyLeaf1111(type), 
			"RegressBpBuyLevelView" => ResolveLegacyLeaf1112(type), 
			"RegressBpPayView" => ResolveLegacyLeaf1113(type), 
			"RegressBpLevelUpTipsView" => ResolveLegacyLeaf1114(type), 
			"CSharpScript.Game.Module.Menu.SubViews.DeviceInfoView" => ResolveLegacyLeaf1115(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorAtmosphereView" => ResolveLegacyLeaf1116(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringMonorRewardView" => ResolveLegacyLeaf1117(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorQuestView" => ResolveLegacyLeaf1118(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorLoadingView" => ResolveLegacyLeaf1119(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorAtmosphereLevelUpView" => ResolveLegacyLeaf1120(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorUnlockView" => ResolveLegacyLeaf1121(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorGameplayEntryView" => ResolveLegacyLeaf1122(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorWeaponExhibitView" => ResolveLegacyLeaf1123(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorPhantomExhibitView" => ResolveLegacyLeaf1124(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorActivityOpenView" => ResolveLegacyLeaf1125(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorRoleSwitchView" => ResolveLegacyLeaf1126(type), 
			"CSharpScript.Game.Module.FeedbackReward.FeedbackRewardMainView" => ResolveLegacyLeaf1127(type), 
			"FeedbackRewardStartView" => ResolveLegacyLeaf1128(type), 
			"MotorcycleArrowCollectionSelectView" => ResolveLegacyLeaf1129(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightMainView" => ResolveLegacyLeaf1130(type), 
			"MotorcycleArrowCollectionTipsView" => ResolveLegacyLeaf1131(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightRewardView" => ResolveLegacyLeaf1132(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightLevelDetailView" => ResolveLegacyLeaf1133(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightRoleSelectView" => ResolveLegacyLeaf1134(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightHandBookView" => ResolveLegacyLeaf1135(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightTalentTreeView" => ResolveLegacyLeaf1136(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightSuccessView" => ResolveLegacyLeaf1137(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightFailView" => ResolveLegacyLeaf1138(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightArchiveTip" => ResolveLegacyLeaf1139(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightPauseView" => ResolveLegacyLeaf1140(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightAttrDetailView" => ResolveLegacyLeaf1141(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightItemTips" => ResolveLegacyLeaf1142(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightRankView" => ResolveLegacyLeaf1143(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightRankDetailView" => ResolveLegacyLeaf1144(type), 
			"PhantomInteractSummonView" => ResolveLegacyLeaf1145(type), 
			"PhantomInteractEditView" => ResolveLegacyLeaf1146(type), 
			"CSharpScript.Game.LevelGamePlay.FindSunSprite.FindSunSpiritView" => ResolveLegacyLeaf1147(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp.TotalTopUpPreviewView" => ResolveLegacyLeaf1148(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp.TotalTopUpPickRoleRewardView" => ResolveLegacyLeaf1149(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp.TotalTopUp37VideoFullScreenView" => ResolveLegacyLeaf1150(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.FeiXue.FeiXuePreheatRewardView" => ResolveLegacyLeaf1151(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.FeiXue.FeiXuePreheatMainView" => ResolveLegacyLeaf1152(type), 
			"Aki.Game.Module.Activity.ActivityContent.Tetris.View.TetrisPlayView" => ResolveLegacyLeaf1153(type), 
			"Aki.Game.Module.Activity.ActivityContent.Tetris.View.TetrisLevelDetailView" => ResolveLegacyLeaf1154(type), 
			"Aki.Game.Module.Activity.ActivityContent.Tetris.View.TetrisSelectLevelView" => ResolveLegacyLeaf1155(type), 
			"Aki.Game.Module.Activity.ActivityContent.Tetris.View.TetrisTipsWinView" => ResolveLegacyLeaf1156(type), 
			"Aki.Game.Module.Activity.ActivityContent.Tetris.View.TetrisTipsTargetView" => ResolveLegacyLeaf1157(type), 
			"Aki.Game.Module.Activity.ActivityContent.Tetris.View.TetrisTipsLoseView" => ResolveLegacyLeaf1158(type), 
			"Aki.Game.Module.Activity.ActivityContent.Tetris.View.TetrisTipsEndLessEndView" => ResolveLegacyLeaf1159(type), 
			"Aki.Game.Module.Activity.ActivityContent.Tetris.View.TetrisTipsEndLessStartView" => ResolveLegacyLeaf1160(type), 
			"Aki.Game.Module.Activity.ActivityContent.Tetris.View.TetrisLoadingView" => ResolveLegacyLeaf1161(type), 
			"CSharpScript.Game.Module.Plot.PlotView.ChatPopView" => ResolveLegacyLeaf1162(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.DropCatchLevelSelectView" => ResolveLegacyLeaf1163(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.DropCatchRoleDetailView" => ResolveLegacyLeaf1164(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.DropCatchDropItemDetailView" => ResolveLegacyLeaf1165(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views.DropCatchGameplayView" => ResolveLegacyLeaf1166(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views.DropCatchGameplayPauseView" => ResolveLegacyLeaf1167(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.Views.DropCatchGameplayResultView" => ResolveLegacyLeaf1168(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.DropCatchStartGameView" => ResolveLegacyLeaf1169(type), 
			"CSharpScript.Game.Module.FlagChallenge.FlagChallengeRewardView" => ResolveLegacyLeaf1170(type), 
			"CSharpScript.Game.Module.FlagChallenge.FlagChallengeSelectRoleView" => ResolveLegacyLeaf1171(type), 
			"CSharpScript.Game.Module.FlagChallenge.FlagChallengeBuffView" => ResolveLegacyLeaf1172(type), 
			"CSharpScript.Game.Module.Battle.FlagChallengeOccupiedSuccessView" => ResolveLegacyLeaf1173(type), 
			"CSharpScript.Game.Module.Battle.FlagChallengeSettleView" => ResolveLegacyLeaf1174(type), 
			"CSharpScript.Game.Module.Battle.FlagChallengeReviveView" => ResolveLegacyLeaf1175(type), 
			"CSharpScript.Game.Module.Battle.FlagChallengePauseView" => ResolveLegacyLeaf1176(type), 
			"CSharpScript.Game.Module.FlagChallenge.FlagChallengeMainView" => ResolveLegacyLeaf1177(type), 
			"CSharpScript.Game.Module.FlagChallenge.FlagChallengeAreaDetailView" => ResolveLegacyLeaf1178(type), 
			"CSharpScript.Game.Module.FlagChallenge.FlagChallengeBuffActiveTips" => ResolveLegacyLeaf1179(type), 
			"CSharpScript.Game.Module.Battle.FlagChallengePrompt" => ResolveLegacyLeaf1180(type), 
			"RhythmShipGameView" => ResolveLegacyLeaf1181(type), 
			"RhythmShipGameEndTipView" => ResolveLegacyLeaf1182(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View.RhythmShipCalibrationView" => ResolveLegacyLeaf1183(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View.RhythmShipChoseLevelView" => ResolveLegacyLeaf1184(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View.RhythmShipQuickSelectLevelView" => ResolveLegacyLeaf1185(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View.RhythmShipChoseRoleView" => ResolveLegacyLeaf1186(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View.RhythmShipRatingView" => ResolveLegacyLeaf1187(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View.RhythmShipTaskView" => ResolveLegacyLeaf1188(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View.RhythmShipLimitTaskView" => ResolveLegacyLeaf1189(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View.RhythmShipSettlementView" => ResolveLegacyLeaf1190(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View.RhythmShipPauseView" => ResolveLegacyLeaf1191(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View.RhythmShipSetView" => ResolveLegacyLeaf1192(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.View.RhythmShipSetTipsView" => ResolveLegacyLeaf1193(type), 
			"CSharpScript.Game.Module.Menu.SubViews.MenuDetailPopView" => ResolveLegacyLeaf1194(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Plot.PinballPlotView" => ResolveLegacyLeaf1195(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Settlement.PinballRoleGainView" => ResolveLegacyLeaf1196(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Settlement.PinballSettleResultView" => ResolveLegacyLeaf1197(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Main.PinballMainRootView" => ResolveLegacyLeaf1198(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.WeaponDecompose.PinballWeaponDecomposeView" => ResolveLegacyLeaf1199(type), 
			"PinballBattleRevivePopupView" => ResolveLegacyLeaf1200(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role.PinballRoleView" => ResolveLegacyLeaf1201(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.PinballLoadingView" => ResolveLegacyLeaf1202(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.PinballRankView" => ResolveLegacyLeaf1203(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.PinballPermanentRewardView" => ResolveLegacyLeaf1204(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.PinballLimitedRewardView" => ResolveLegacyLeaf1205(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Shop.PinballShopView" => ResolveLegacyLeaf1206(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Weapon.PinballWeaponEquipView" => ResolveLegacyLeaf1207(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Monster.PinballMonsterDetailView" => ResolveLegacyLeaf1208(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role.PinballRoleSelectView" => ResolveLegacyLeaf1209(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Role.PinballAttributeDetailView" => ResolveLegacyLeaf1210(type), 
			"PinballFilterView" => ResolveLegacyLeaf1211(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.WeaponDecompose.PinballWeaponDecomposeResultView" => ResolveLegacyLeaf1212(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Battle.PinballBattlePauseView" => ResolveLegacyLeaf1213(type), 
			"PinballBattleTipsBase" => ResolveLegacyLeaf1214(type), 
			"PinballBattleLevelStartTips" => ResolveLegacyLeaf1215(type), 
			"PinballBattleBossComingTips" => ResolveLegacyLeaf1216(type), 
			"PinballBattleRoleSkillReleaseTips" => ResolveLegacyLeaf1217(type), 
			"PinballBattleRoleSkillMaxTips" => ResolveLegacyLeaf1218(type), 
			"PinballBattleBossSkillTips" => ResolveLegacyLeaf1219(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.PinballBubbleView" => ResolveLegacyLeaf1220(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation.PinballFormationView" => ResolveLegacyLeaf1221(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Pinball.View.Formation.PinballFormationSelectRoleView" => ResolveLegacyLeaf1222(type), 
			"CSharpScript.Game.Module.Comic.View.ComicView" => ResolveLegacyLeaf1223(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk.AdamSmasherSelectView" => ResolveLegacyLeaf1224(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk.AdamSmasherFormationView" => ResolveLegacyLeaf1225(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk.AdamSmasherChallengeFailView" => ResolveLegacyLeaf1226(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk.CyberPunkTrialRoleView" => ResolveLegacyLeaf1227(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk.CyberPunkTaskView" => ResolveLegacyLeaf1228(type), 
			"CyberpunkConfirmBoxView" => ResolveLegacyLeaf1229(type), 
			"CyberpunkLoadingView" => ResolveLegacyLeaf1230(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink.MotorDecalLinkRewardView" => ResolveLegacyLeaf1231(type), 
			"CSharpScript.Game.Module.BossPiling.View.BossPilingMainView" => ResolveLegacyLeaf1232(type), 
			"CSharpScript.Game.Module.BossPiling.View.BossPilingLevelView" => ResolveLegacyLeaf1233(type), 
			"CSharpScript.Game.Module.BossPiling.View.BossPilingBuffView" => ResolveLegacyLeaf1234(type), 
			"CSharpScript.Game.Module.BossPiling.View.BossPilingLevelDescView" => ResolveLegacyLeaf1235(type), 
			"CSharpScript.Game.Module.BossPiling.View.BossPilingTaskView" => ResolveLegacyLeaf1236(type), 
			"CSharpScript.Game.Module.BossPiling.View.BossPilingSettleView" => ResolveLegacyLeaf1237(type), 
			"CSharpScript.Game.Module.BossPiling.View.BossPilingKeyBuffFloatView" => ResolveLegacyLeaf1238(type), 
			"CSharpScript.Game.Module.BossPiling.View.BossPilingNewBuffTipsView" => ResolveLegacyLeaf1239(type), 
			"GolemHackingGameView" => ResolveLegacyLeaf1240(type), 
			"GolemHackingGameTipsPopView" => ResolveLegacyLeaf1241(type), 
			"GolemHackingResultPop" => ResolveLegacyLeaf1242(type), 
			"GolemHackingLevelMainView" => ResolveLegacyLeaf1243(type), 
			"GolemHackingLevelDetailView" => ResolveLegacyLeaf1244(type), 
			"GachaAccumulateBonusView" => ResolveLegacyLeaf1245(type), 
			"CSharpScript.Game.Module.Item.ItemRewardSelectView" => ResolveLegacyLeaf1246(type), 
			"ItemConvertTipsView" => ResolveLegacyLeaf1247(type), 
			"ItemExpiredAutoConvertTipsView" => ResolveLegacyLeaf1248(type), 
			"CSharpScript.Game.Module.RoleUi.RoleDevelop.RoleDevelopWorldDropEnoughTips.RoleDevelopWorldDropEnoughTipsView" => ResolveLegacyLeaf1249(type), 
			"CSharpScript.Game.Module.GeneralLogicTree.View.CountDown.SimpleLogicTreeCountDownView" => ResolveLegacyLeaf1250(type), 
			"RoleSkillBranchPopView" => ResolveLegacyLeaf1251(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor.MultiMotorMainView" => ResolveLegacyLeaf1252(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor.MultiMotorChoseLevelView" => ResolveLegacyLeaf1253(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor.MultiMotorSettlementView" => ResolveLegacyLeaf1254(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor.MultiMotorParkourRewardView" => ResolveLegacyLeaf1255(type), 
			"MoonTogetherMainView" => ResolveLegacyLeaf1256(type), 
			"MoonTogetherInviteView" => ResolveLegacyLeaf1257(type), 
			"CSharpScript.Game.Module.QuickHack.View.CommonQuickHackView" => ResolveLegacyLeaf1258(type), 
			"CSharpScript.Game.Module.QuickHack.View.BattleQuickHackView" => ResolveLegacyLeaf1259(type), 
			"CSharpScript.Game.Module.QuickHack.QuickHackCameraControlView" => ResolveLegacyLeaf1260(type), 
			"ProjectionPhotoView" => ResolveLegacyLeaf1261(type), 
			"CSharpScript.Game.LevelGameplay.SplineConstrainedDrag.View.SplineConstrainedDragView" => ResolveLegacyLeaf1262(type), 
			"CSharpScript.Game.Module.MingSu.View.MengZhouCollectView" => ResolveLegacyLeaf1263(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween.RealmBetweenMainView" => ResolveLegacyLeaf1264(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween.RealmBetweenTravelTaskView" => ResolveLegacyLeaf1265(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween.RealmBetweenPhantomTaskView" => ResolveLegacyLeaf1266(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween.RealmBetweenVehicleTaskView" => ResolveLegacyLeaf1267(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween.RealmBetweenLevelTipsView" => ResolveLegacyLeaf1268(type), 
			"CSharpScript.Game.LevelGamePlay.DollGrabMachine.View.DollGrabMachineView" => ResolveLegacyLeaf1269(type), 
			"CSharpScript.Game.LevelGamePlay.DollGrabMachine.ShowCase.DollGrabShowcaseInspectView" => ResolveLegacyLeaf1270(type), 
			"CSharpScript.Game.LevelGamePlay.DollGrabMachine.ShowCase.DollGrabShowcaseFocusView" => ResolveLegacyLeaf1271(type), 
			"CSharpScript.Game.LevelGamePlay.DollGrabMachine.View.DollGrabMachineCountDownView" => ResolveLegacyLeaf1272(type), 
			"CSharpScript.Game.LevelGamePlay.DollGrabMachine.View.DollGrabFloatCountDownView" => ResolveLegacyLeaf1273(type), 
			"CSharpScript.Game.LevelGamePlay.DollGrabMachine.View.DollGrabMachineEndView" => ResolveLegacyLeaf1274(type), 
			"CSharpScript.Game.LevelGamePlay.DollGrabMachine.View.DollGrabMachineSeltView" => ResolveLegacyLeaf1275(type), 
			"CSharpScript.Game.LevelGamePlay.DollGrabMachine.View.DollGrabMachinePauseView" => ResolveLegacyLeaf1276(type), 
			"CSharpScript.Game.LevelGamePlay.DollGrabMachine.View.DollGrabMachineHelpInfoView" => ResolveLegacyLeaf1277(type), 
			"CSharpScript.Game.LevelGamePlay.DollGrabMachine.View.DollGrabDeliveryView" => ResolveLegacyLeaf1278(type), 
			"CSharpScript.Game.LevelGamePlay.DollGrabMachine.View.DollGrabEndlessStartView" => ResolveLegacyLeaf1279(type), 
			"CSharpScript.Game.LevelGamePlay.MachineryFactory.MachineryFactoryTouchMoveView" => ResolveLegacyLeaf1280(type), 
			"CSharpScript.Game.Module.Letter.View.WriteLetterView" => ResolveLegacyLeaf1281(type), 
			"CSharpScript.Game.Module.Letter.View.LetterBackupDisplayView" => ResolveLegacyLeaf1282(type), 
			"CSharpScript.Game.LevelGamePlay.Hourglass.QteHourglassView" => ResolveLegacyLeaf1283(type), 
			"CSharpScript.Game.Module.Kurotato.View.Overview.KurotatoTabMainView" => ResolveLegacyLeaf1284(type), 
			"CSharpScript.Game.Module.Kurotato.View.AttrSelect.KurotatoAttrSelectMainView" => ResolveLegacyLeaf1285(type), 
			"CSharpScript.Game.Module.Kurotato.View.BoxDrop.KurotatoBoxDropMainView" => ResolveLegacyLeaf1286(type), 
			"CSharpScript.Game.Module.Kurotato.View.Shop.KurotatoContentView" => ResolveLegacyLeaf1287(type), 
			"CSharpScript.Game.Module.Kurotato.View.Shop.KurotatoShopMainView" => ResolveLegacyLeaf1288(type), 
			"CSharpScript.Game.Module.Kurotato.View.AttributeDetail.KurotatoAttributeDetailView" => ResolveLegacyLeaf1289(type), 
			"CSharpScript.Game.Module.Kurotato.View.PopupDetail.KurotatoPopupDetailView" => ResolveLegacyLeaf1290(type), 
			"CSharpScript.Game.Module.Kurotato.View.PopupItemDetail.KurotatoPopupItemDetailView" => ResolveLegacyLeaf1291(type), 
			"CSharpScript.Game.Module.Kurotato.View.Settlement.KurotatoSettleView" => ResolveLegacyLeaf1292(type), 
			"CSharpScript.Game.Module.Kurotato.View.EnemyDetailBook.KurotatoEnemyDetailBookMainView" => ResolveLegacyLeaf1293(type), 
			"CSharpScript.Game.Module.Kurotato.View.RoleSelect.KurotatoRoleSelectView" => ResolveLegacyLeaf1294(type), 
			"CSharpScript.Game.Module.Kurotato.View.HandBook.KurotatoHandBookView" => ResolveLegacyLeaf1295(type), 
			"CSharpScript.Game.Module.Kurotato.View.KurotatoLevelSelect.KurotatoLevelSelectView" => ResolveLegacyLeaf1296(type), 
			"CSharpScript.Game.Module.Kurotato.View.Activity.KurotatoActivityOpen" => ResolveLegacyLeaf1297(type), 
			"CSharpScript.Game.Module.Kurotato.View.Activity.KurotatoMainView" => ResolveLegacyLeaf1298(type), 
			"CSharpScript.Game.Module.Kurotato.View.Activity.KurotatoLimitedTimeRewardView" => ResolveLegacyLeaf1299(type), 
			"CSharpScript.Game.Module.Kurotato.View.Activity.KurotatoNormalRewardView" => ResolveLegacyLeaf1300(type), 
			"CSharpScript.Game.Module.Kurotato.View.Pause.KurotatoPauseView" => ResolveLegacyLeaf1301(type), 
			"CSharpScript.Game.Module.Kurotato.View.Settlement.KurotatoPopupWeaponDetailView" => ResolveLegacyLeaf1302(type), 
			"CSharpScript.Game.Module.Kurotato.View.Settlement.KurotatoPopupUnlockRoleView" => ResolveLegacyLeaf1303(type), 
			"CSharpScript.Game.Module.Kurotato.View.Pause.KurotatoPopupSaveView" => ResolveLegacyLeaf1304(type), 
			"CSharpScript.Game.Module.Kurotato.View.Shop.KurotatoShopOpenTipView" => ResolveLegacyLeaf1305(type), 
			"CSharpScript.Game.Module.Sheriff.View.SheriffMainView" => ResolveLegacyLeaf1306(type), 
			"CSharpScript.Game.Module.Sheriff.View.SheriffReportPop" => ResolveLegacyLeaf1307(type), 
			"CSharpScript.Game.Module.Sheriff.View.SheriffAnalysisResultPop" => ResolveLegacyLeaf1308(type), 
			"CSharpScript.Game.Module.Sheriff.View.SheriffShowClueViewPop" => ResolveLegacyLeaf1309(type), 
			"CSharpScript.Game.Module.Sheriff.View.Shop.SheriffShopView" => ResolveLegacyLeaf1310(type), 
			"CSharpScript.Game.Module.Sheriff.View.SheriffStartTrackPopupView" => ResolveLegacyLeaf1311(type), 
			"CSharpScript.Game.Module.Sheriff.View.SheriffArrestPopupView" => ResolveLegacyLeaf1312(type), 
			"CSharpScript.Game.Module.Sheriff.View.SheriffCriminalIdentityConfirmedView" => ResolveLegacyLeaf1313(type), 
			"CSharpScript.Game.Module.Sheriff.View.Map.SheriffErrorView" => ResolveLegacyLeaf1314(type), 
			"CSharpScript.Game.Module.WuwaGo.View.WuWaGoView" => ResolveLegacyLeaf1315(type), 
			"CSharpScript.Game.Module.WuwaGo.View.WuWaGoPauseView" => ResolveLegacyLeaf1316(type), 
			"CSharpScript.Game.Module.WuwaGo.View.WuWaGoPopupView" => ResolveLegacyLeaf1317(type), 
			"CSharpScript.Game.Module.Activity.GuQinActivityMainView" => ResolveLegacyLeaf1318(type), 
			"CSharpScript.Game.Module.MusicalInstrument.GuqinView" => ResolveLegacyLeaf1319(type), 
			"CSharpScript.Game.Module.QuestMultiLine.View.QuestMultiLineView" => ResolveLegacyLeaf1320(type), 
			"CSharpScript.Game.Module.FirstPersonTurret.View.FirstPersonTurretView" => ResolveLegacyLeaf1321(type), 
			"CSharpScript.Game.Module.QuestMultiLine.View.QuestMultiLineTipsView" => ResolveLegacyLeaf1322(type), 
			"NewcomerJourneyChoseRoleView" => ResolveLegacyLeaf1323(type), 
			"NewcomerSplashView" => ResolveLegacyLeaf1324(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeMainView" => ResolveLegacyLeaf1325(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeQuestRewardView" => ResolveLegacyLeaf1326(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeHandBookView" => ResolveLegacyLeaf1327(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeDetailView" => ResolveLegacyLeaf1328(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeRoleUnlockView" => ResolveLegacyLeaf1329(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeLevelSelectView" => ResolveLegacyLeaf1330(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeTalentTreeView" => ResolveLegacyLeaf1331(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeTalentTreeUnlockView" => ResolveLegacyLeaf1332(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeLootView" => ResolveLegacyLeaf1333(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeRoleSelectView" => ResolveLegacyLeaf1334(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeLootUnlockView" => ResolveLegacyLeaf1335(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeGeneralActionView" => ResolveLegacyLeaf1336(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeBlessingReplaceView" => ResolveLegacyLeaf1337(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeGeneralObtainView" => ResolveLegacyLeaf1338(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeGameShopView" => ResolveLegacyLeaf1339(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikePauseView" => ResolveLegacyLeaf1340(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeResultView" => ResolveLegacyLeaf1341(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeLevelTipsView" => ResolveLegacyLeaf1342(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeLootTipsView" => ResolveLegacyLeaf1343(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeInfoTipsView" => ResolveLegacyLeaf1344(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeRoleBlessingTips" => ResolveLegacyLeaf1345(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeUnlockTipView" => ResolveLegacyLeaf1346(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeShopView" => ResolveLegacyLeaf1347(type), 
			"CSharpScript.Game.Module.Plot.PlotView.PlotWordArtView" => ResolveLegacyLeaf1348(type), 
			"CSharpScript.Game.Module.Plot.PlotView.PlotWordArtCaptionView" => ResolveLegacyLeaf1349(type), 
			"CSharpScript.Game.Module.Plot.PlotView.PlotArtWord2dView" => ResolveLegacyLeaf1350(type), 
			"CSharpScript.Game.Module.BattleUi.Views.SwordControlGroundView" => ResolveLegacyLeaf1351(type), 
			"CSharpScript.Game.Module.BattleUi.Views.SwordControlFlightView" => ResolveLegacyLeaf1352(type), 
			"CSharpScript.Game.Module.RecallQuest.Views.RecallFunctionView" => ResolveLegacyLeaf1353(type), 
			"CSharpScript.Game.Module.RecallQuest.Views.RecallLoadingView" => ResolveLegacyLeaf1354(type), 
			"CSharpScript.Game.Module.Giant.GiantSystemCollectView" => ResolveLegacyLeaf1355(type), 
			"CSharpScript.Game.Module.Giant.GiantSystemMainView" => ResolveLegacyLeaf1356(type), 
			"CSharpScript.Game.Module.Giant.GiantSystemQuestView" => ResolveLegacyLeaf1357(type), 
			"FarmGoldInstanceEntranceView" => ResolveLegacyLeaf1358(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlBackpackView" => ResolveLegacyLeaf1359(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlBackpackShopRateView" => ResolveLegacyLeaf1360(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlMainView" => ResolveLegacyLeaf1361(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlLevelView" => ResolveLegacyLeaf1362(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlLevelDetailView" => ResolveLegacyLeaf1363(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlRoleView" => ResolveLegacyLeaf1364(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlRoleUnlockView" => ResolveLegacyLeaf1365(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlRoleHandBookView" => ResolveLegacyLeaf1366(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlHandBookView" => ResolveLegacyLeaf1367(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlHandBookFilterView" => ResolveLegacyLeaf1368(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlCombineView" => ResolveLegacyLeaf1369(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlPauseView" => ResolveLegacyLeaf1370(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlLoadingView" => ResolveLegacyLeaf1371(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Rewards.DangoBrawlRewardsView" => ResolveLegacyLeaf1372(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlSuccessSettleView" => ResolveLegacyLeaf1373(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlFailureSettleView" => ResolveLegacyLeaf1374(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlRoundSettleView" => ResolveLegacyLeaf1375(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlSettleRoleBagDetailView" => ResolveLegacyLeaf1376(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlChooseCardView" => ResolveLegacyLeaf1377(type), 
			"CSharpScript.Game.Module.GameMainView.DangoBrawl.DangoBrawlBuffDetailView" => ResolveLegacyLeaf1378(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlShopView" => ResolveLegacyLeaf1379(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlShopExchangePopupView" => ResolveLegacyLeaf1380(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlConfirmBoxView" => ResolveLegacyLeaf1381(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.Views.Backpack.DangoBrawlShopStateTips" => ResolveLegacyLeaf1382(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View.MatchThreeSelectLevelView" => ResolveLegacyLeaf1383(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View.MatchThreeLevelDetailView" => ResolveLegacyLeaf1384(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View.MatchThreeRoleSelectView" => ResolveLegacyLeaf1385(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View.MatchThreePopupInfoView" => ResolveLegacyLeaf1386(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View.MatchThreeGameplayView" => ResolveLegacyLeaf1387(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View.MatchThreeTargetPopView" => ResolveLegacyLeaf1388(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View.MatchThreeSuccessPopView" => ResolveLegacyLeaf1389(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.View.MatchThreeFailPopView" => ResolveLegacyLeaf1390(type), 
			"CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.View.MatchThreeConfirmBoxView" => ResolveLegacyLeaf1391(type), 
			"CSharpScript.Game.Module.BattleUi.Views.PetalMechanicView" => ResolveLegacyLeaf1392(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolRootView" => ResolveLegacyLeaf1393(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolScheduleView" => ResolveLegacyLeaf1394(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolEventCheckView" => ResolveLegacyLeaf1395(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolInfoOverviewView" => ResolveLegacyLeaf1396(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolBagView" => ResolveLegacyLeaf1397(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolShopView" => ResolveLegacyLeaf1398(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolTipsPopupView" => ResolveLegacyLeaf1399(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolConfirmPopupView" => ResolveLegacyLeaf1400(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolSpecialBehaviorAcceptView" => ResolveLegacyLeaf1401(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolBuildPopupView" => ResolveLegacyLeaf1402(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolFavorLevelUpPopupView" => ResolveLegacyLeaf1403(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolUnlockItemPopupView" => ResolveLegacyLeaf1404(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolJumpAccessPopupView" => ResolveLegacyLeaf1405(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolBehaviorDonePopupView" => ResolveLegacyLeaf1406(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolSettingView" => ResolveLegacyLeaf1407(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolVolumeView" => ResolveLegacyLeaf1408(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolEventPopupView" => ResolveLegacyLeaf1409(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolExamView" => ResolveLegacyLeaf1410(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolEntranceView" => ResolveLegacyLeaf1411(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolChooseEndingView" => ResolveLegacyLeaf1412(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolEndingSummaryView" => ResolveLegacyLeaf1413(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolQuestDetailView" => ResolveLegacyLeaf1414(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolLetterView" => ResolveLegacyLeaf1415(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolForumView" => ResolveLegacyLeaf1416(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolAffairsView" => ResolveLegacyLeaf1417(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolVisualNovelDialogueView" => ResolveLegacyLeaf1418(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolRewardTipView" => ResolveLegacyLeaf1419(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolPrizeDrawingView" => ResolveLegacyLeaf1420(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolPrizeDrawingTearView" => ResolveLegacyLeaf1421(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolNormalRewardView" => ResolveLegacyLeaf1422(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolLimitTimeRewardView" => ResolveLegacyLeaf1423(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolGalleryView" => ResolveLegacyLeaf1424(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolGalleryEndingDetailView" => ResolveLegacyLeaf1425(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolGalleryCgDetailView" => ResolveLegacyLeaf1426(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolGalleryOpDetailView" => ResolveLegacyLeaf1427(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolScratchTicketView" => ResolveLegacyLeaf1428(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolSaveView" => ResolveLegacyLeaf1429(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolLoadingView" => ResolveLegacyLeaf1430(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolUpgradePopupView" => ResolveLegacyLeaf1431(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolDayChangeLoadingView" => ResolveLegacyLeaf1432(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolLocationChangeLoadingView" => ResolveLegacyLeaf1433(type), 
			"CSharpScript.Game.Module.SolarSchool.SolarSchoolMonthSummaryView" => ResolveLegacyLeaf1434(type), 
			"CSharpScript.Game.LevelGamePlay.PianoGameplay.PianoGameplayView" => ResolveLegacyLeaf1435(type), 
			"CSharpScript.Game.Module.Plot.PlotView.AnimatedScreenTextView" => ResolveLegacyLeaf1436(type), 
			_ => null, 
		};
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf0(Type type)
	{
		if (!(type == typeof(BattleView)))
		{
			return null;
		}
		return CreateLeaf0;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1(Type type)
	{
		if (!(type == typeof(MailBoxView)))
		{
			return null;
		}
		return CreateLeaf1;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf2(Type type)
	{
		if (!(type == typeof(WorldMapView)))
		{
			return null;
		}
		return CreateLeaf2;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf3(Type type)
	{
		if (!(type == typeof(RoleRootView)))
		{
			return null;
		}
		return CreateLeaf3;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf4(Type type)
	{
		if (!(type == typeof(RoleBreachView)))
		{
			return null;
		}
		return CreateLeaf4;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf5(Type type)
	{
		if (!(type == typeof(LoginQueueTipsView)))
		{
			return null;
		}
		return CreateLeaf5;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf6(Type type)
	{
		if (!(type == typeof(RoleLevelUpView)))
		{
			return null;
		}
		return CreateLeaf6;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf7(Type type)
	{
		if (!(type == typeof(RoleSelectionView)))
		{
			return null;
		}
		return CreateLeaf7;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf8(Type type)
	{
		if (!(type == typeof(RoleNewJoinView)))
		{
			return null;
		}
		return CreateLeaf8;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf9(Type type)
	{
		if (!(type == typeof(RoleNewJoinTipView)))
		{
			return null;
		}
		return CreateLeaf9;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf10(Type type)
	{
		if (!(type == typeof(TeamRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf10;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf11(Type type)
	{
		if (!(type == typeof(TeamSceneRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf11;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf12(Type type)
	{
		if (!(type == typeof(MultiTeamRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf12;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf13(Type type)
	{
		if (!(type == typeof(QuickRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf13;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf14(Type type)
	{
		if (!(type == typeof(PersonalQuickRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf14;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf15(Type type)
	{
		if (!(type == typeof(ShopView)))
		{
			return null;
		}
		return CreateLeaf15;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf16(Type type)
	{
		if (!(type == typeof(AreaView)))
		{
			return null;
		}
		return CreateLeaf16;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf17(Type type)
	{
		if (!(type == typeof(BcView)))
		{
			return null;
		}
		return CreateLeaf17;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf18(Type type)
	{
		if (!(type == typeof(LoginOfficialView)))
		{
			return null;
		}
		return CreateLeaf18;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf19(Type type)
	{
		if (!(type == typeof(SdkPayProductInformationView)))
		{
			return null;
		}
		return CreateLeaf19;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf20(Type type)
	{
		if (!(type == typeof(SdkMailView)))
		{
			return null;
		}
		return CreateLeaf20;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf21(Type type)
	{
		if (!(type == typeof(SdkLoginView)))
		{
			return null;
		}
		return CreateLeaf21;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf22(Type type)
	{
		if (!(type == typeof(SdkTipsPopUpView)))
		{
			return null;
		}
		return CreateLeaf22;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf23(Type type)
	{
		if (!(type == typeof(SdkEnterTipsView)))
		{
			return null;
		}
		return CreateLeaf23;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf24(Type type)
	{
		if (!(type == typeof(SdkTipsMiddlePopUpView)))
		{
			return null;
		}
		return CreateLeaf24;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf25(Type type)
	{
		if (!(type == typeof(SdkLoadPopUpView)))
		{
			return null;
		}
		return CreateLeaf25;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf26(Type type)
	{
		if (!(type == typeof(LoginDebugPlayerNameView)))
		{
			return null;
		}
		return CreateLeaf26;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf27(Type type)
	{
		if (!(type == typeof(ItemTipsView)))
		{
			return null;
		}
		return CreateLeaf27;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf28(Type type)
	{
		if (!(type == typeof(QuestView)))
		{
			return null;
		}
		return CreateLeaf28;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf29(Type type)
	{
		if (!(type == typeof(NewItemTipsView)))
		{
			return null;
		}
		return CreateLeaf29;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf30(Type type)
	{
		if (!(type == typeof(PhantomTipsView)))
		{
			return null;
		}
		return CreateLeaf30;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf31(Type type)
	{
		if (!(type == typeof(RoleFavorHintView)))
		{
			return null;
		}
		return CreateLeaf31;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf32(Type type)
	{
		if (!(type == typeof(RoleGiftSplashView)))
		{
			return null;
		}
		return CreateLeaf32;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf33(Type type)
	{
		if (!(type == typeof(FunctionView)))
		{
			return null;
		}
		return CreateLeaf33;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf34(Type type)
	{
		if (!(type == typeof(ItemHintView)))
		{
			return null;
		}
		return CreateLeaf34;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf35(Type type)
	{
		if (!(type == typeof(Formation2D)))
		{
			return null;
		}
		return CreateLeaf35;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf36(Type type)
	{
		if (!(type == typeof(Formation3D)))
		{
			return null;
		}
		return CreateLeaf36;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf37(Type type)
	{
		if (!(type == typeof(BattleTeam2D)))
		{
			return null;
		}
		return CreateLeaf37;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf38(Type type)
	{
		if (!(type == typeof(FormationEditView)))
		{
			return null;
		}
		return CreateLeaf38;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf39(Type type)
	{
		if (!(type == typeof(HelpView)))
		{
			return null;
		}
		return CreateLeaf39;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf40(Type type)
	{
		if (!(type == typeof(InventoryView)))
		{
			return null;
		}
		return CreateLeaf40;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf41(Type type)
	{
		if (!(type == typeof(PhantomManageView)))
		{
			return null;
		}
		return CreateLeaf41;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf42(Type type)
	{
		if (!(type == typeof(PhantomManageConfigSelectView)))
		{
			return null;
		}
		return CreateLeaf42;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf43(Type type)
	{
		if (!(type == typeof(PhantomManageConfigRenameInputView)))
		{
			return null;
		}
		return CreateLeaf43;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf44(Type type)
	{
		if (!(type == typeof(DestroyPreviewView)))
		{
			return null;
		}
		return CreateLeaf44;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf45(Type type)
	{
		if (!(type == typeof(GuideTipsView)))
		{
			return null;
		}
		return CreateLeaf45;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf46(Type type)
	{
		if (!(type == typeof(GuideTutorialView)))
		{
			return null;
		}
		return CreateLeaf46;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf47(Type type)
	{
		if (!(type == typeof(HelpGuideView)))
		{
			return null;
		}
		return CreateLeaf47;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf48(Type type)
	{
		if (!(type == typeof(SignalDeviceGuideView)))
		{
			return null;
		}
		return CreateLeaf48;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf49(Type type)
	{
		if (!(type == typeof(GuideFocusView)))
		{
			return null;
		}
		return CreateLeaf49;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf50(Type type)
	{
		if (!(type == typeof(GuideTutorialTipsView)))
		{
			return null;
		}
		return CreateLeaf50;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf51(Type type)
	{
		if (!(type == typeof(ItemRewardView)))
		{
			return null;
		}
		return CreateLeaf51;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf52(Type type)
	{
		if (!(type == typeof(AchievementRewardItemView)))
		{
			return null;
		}
		return CreateLeaf52;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf53(Type type)
	{
		if (!(type == typeof(CipherView)))
		{
			return null;
		}
		return CreateLeaf53;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf54(Type type)
	{
		if (!(type == typeof(TimeTrackControlView)))
		{
			return null;
		}
		return CreateLeaf54;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf55(Type type)
	{
		if (!(type == typeof(PickInteractionView)))
		{
			return null;
		}
		return CreateLeaf55;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf56(Type type)
	{
		if (!(type == typeof(MView)))
		{
			return null;
		}
		return CreateLeaf56;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf57(Type type)
	{
		if (!(type == typeof(MazeTipsLoseView)))
		{
			return null;
		}
		return CreateLeaf57;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf58(Type type)
	{
		if (!(type == typeof(MazeTipsWinView)))
		{
			return null;
		}
		return CreateLeaf58;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf59(Type type)
	{
		if (!(type == typeof(TurntableControlView)))
		{
			return null;
		}
		return CreateLeaf59;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf60(Type type)
	{
		if (!(type == typeof(SundialControlView)))
		{
			return null;
		}
		return CreateLeaf60;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf61(Type type)
	{
		if (!(type == typeof(PlotSubtitleView)))
		{
			return null;
		}
		return CreateLeaf61;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf62(Type type)
	{
		if (!(type == typeof(SolarSchoolVisualNovelChoiceView)))
		{
			return null;
		}
		return CreateLeaf62;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf63(Type type)
	{
		if (!(type == typeof(PlotView)))
		{
			return null;
		}
		return CreateLeaf63;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf64(Type type)
	{
		if (!(type == typeof(PlotViewHud)))
		{
			return null;
		}
		return CreateLeaf64;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf65(Type type)
	{
		if (!(type == typeof(PlotViewGiantSubtitle)))
		{
			return null;
		}
		return CreateLeaf65;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf66(Type type)
	{
		if (!(type == typeof(PlotTransitionView)))
		{
			return null;
		}
		return CreateLeaf66;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf67(Type type)
	{
		if (!(type == typeof(PlotPhotoView)))
		{
			return null;
		}
		return CreateLeaf67;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf68(Type type)
	{
		if (!(type == typeof(PlotLogoView)))
		{
			return null;
		}
		return CreateLeaf68;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf69(Type type)
	{
		if (!(type == typeof(TransitionPopupView)))
		{
			return null;
		}
		return CreateLeaf69;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf70(Type type)
	{
		if (!(type == typeof(PlotHintView)))
		{
			return null;
		}
		return CreateLeaf70;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf71(Type type)
	{
		if (!(type == typeof(MusicSubtitleView)))
		{
			return null;
		}
		return CreateLeaf71;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf72(Type type)
	{
		if (!(type == typeof(SummaryPopView)))
		{
			return null;
		}
		return CreateLeaf72;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf73(Type type)
	{
		if (!(type == typeof(PlotReviewView)))
		{
			return null;
		}
		return CreateLeaf73;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf74(Type type)
	{
		if (!(type == typeof(SolarSchoolVisualNovelReviewView)))
		{
			return null;
		}
		return CreateLeaf74;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf75(Type type)
	{
		if (!(type == typeof(SolarSchoolVisualNovelCenterTextView)))
		{
			return null;
		}
		return CreateLeaf75;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf76(Type type)
	{
		if (!(type == typeof(AdmissionStudentCardView)))
		{
			return null;
		}
		return CreateLeaf76;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf77(Type type)
	{
		if (!(type == typeof(VideoPromptView)))
		{
			return null;
		}
		return CreateLeaf77;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf78(Type type)
	{
		if (!(type == typeof(NetWorkMaskView)))
		{
			return null;
		}
		return CreateLeaf78;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf79(Type type)
	{
		if (!(type == typeof(PlayStationNetWorkMaskView)))
		{
			return null;
		}
		return CreateLeaf79;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf80(Type type)
	{
		if (!(type == typeof(CreateCharacterView)))
		{
			return null;
		}
		return CreateLeaf80;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf81(Type type)
	{
		if (!(type == typeof(MingSuView)))
		{
			return null;
		}
		return CreateLeaf81;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf82(Type type)
	{
		if (!(type == typeof(WeaponRootView)))
		{
			return null;
		}
		return CreateLeaf82;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf83(Type type)
	{
		if (!(type == typeof(WeaponPreviewView)))
		{
			return null;
		}
		return CreateLeaf83;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf84(Type type)
	{
		if (!(type == typeof(WeaponReplaceView)))
		{
			return null;
		}
		return CreateLeaf84;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf85(Type type)
	{
		if (!(type == typeof(WeaponBreachSuccessView)))
		{
			return null;
		}
		return CreateLeaf85;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf86(Type type)
	{
		if (!(type == typeof(WeaponResonanceSuccessView)))
		{
			return null;
		}
		return CreateLeaf86;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf87(Type type)
	{
		if (!(type == typeof(LoginStatusView)))
		{
			return null;
		}
		return CreateLeaf87;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf88(Type type)
	{
		if (!(type == typeof(LoginOfficialStatusView)))
		{
			return null;
		}
		return CreateLeaf88;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf89(Type type)
	{
		if (!(type == typeof(InstanceDungeonEntranceView)))
		{
			return null;
		}
		return CreateLeaf89;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf90(Type type)
	{
		if (!(type == typeof(TowerDefenseLevelView)))
		{
			return null;
		}
		return CreateLeaf90;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf91(Type type)
	{
		if (!(type == typeof(InstanceDungeonVictoryView)))
		{
			return null;
		}
		return CreateLeaf91;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf92(Type type)
	{
		if (!(type == typeof(InstanceDungeonFailView)))
		{
			return null;
		}
		return CreateLeaf92;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf93(Type type)
	{
		if (!(type == typeof(FoxFailureTipsView)))
		{
			return null;
		}
		return CreateLeaf93;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf94(Type type)
	{
		if (!(type == typeof(InstanceDungeonRewardView)))
		{
			return null;
		}
		return CreateLeaf94;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf95(Type type)
	{
		if (!(type == typeof(InstanceDungeonMonsterView)))
		{
			return null;
		}
		return CreateLeaf95;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf96(Type type)
	{
		if (!(type == typeof(InstanceDungeonAreaView)))
		{
			return null;
		}
		return CreateLeaf96;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf97(Type type)
	{
		if (!(type == typeof(InstanceDungeonGuideView)))
		{
			return null;
		}
		return CreateLeaf97;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf98(Type type)
	{
		if (!(type == typeof(LordGymEntranceView)))
		{
			return null;
		}
		return CreateLeaf98;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf99(Type type)
	{
		if (!(type == typeof(LordGymDifficultySelectView)))
		{
			return null;
		}
		return CreateLeaf99;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf100(Type type)
	{
		if (!(type == typeof(LordGymLordEntranceSelectView)))
		{
			return null;
		}
		return CreateLeaf100;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf101(Type type)
	{
		if (!(type == typeof(LordGymChallengeFailView)))
		{
			return null;
		}
		return CreateLeaf101;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf102(Type type)
	{
		if (!(type == typeof(LordGymChallengeRecordView)))
		{
			return null;
		}
		return CreateLeaf102;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf103(Type type)
	{
		if (!(type == typeof(LordGymThirdBossSelectView)))
		{
			return null;
		}
		return CreateLeaf103;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf104(Type type)
	{
		if (!(type == typeof(LordGymThirdDifficultySelectView)))
		{
			return null;
		}
		return CreateLeaf104;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf105(Type type)
	{
		if (!(type == typeof(LordGymFirstBossSelectView)))
		{
			return null;
		}
		return CreateLeaf105;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf106(Type type)
	{
		if (!(type == typeof(LordGymFirstDifficultySelectView)))
		{
			return null;
		}
		return CreateLeaf106;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf107(Type type)
	{
		if (!(type == typeof(LordGymSecondBossSelectView)))
		{
			return null;
		}
		return CreateLeaf107;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf108(Type type)
	{
		if (!(type == typeof(LordGymSecondDifficultySelectView)))
		{
			return null;
		}
		return CreateLeaf108;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf109(Type type)
	{
		if (!(type == typeof(LordGymThird5BossSelectView)))
		{
			return null;
		}
		return CreateLeaf109;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf110(Type type)
	{
		if (!(type == typeof(LordGymThird5DifficultySelectView)))
		{
			return null;
		}
		return CreateLeaf110;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf111(Type type)
	{
		if (!(type == typeof(LordGymThird5LittleLoadingView)))
		{
			return null;
		}
		return CreateLeaf111;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf112(Type type)
	{
		if (!(type == typeof(LordGymLoadingView)))
		{
			return null;
		}
		return CreateLeaf112;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf113(Type type)
	{
		if (!(type == typeof(LordGymThird5LoadingView)))
		{
			return null;
		}
		return CreateLeaf113;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf114(Type type)
	{
		if (!(type == typeof(GameplayEnterView)))
		{
			return null;
		}
		return CreateLeaf114;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf115(Type type)
	{
		if (!(type == typeof(GameplayFirstPassView)))
		{
			return null;
		}
		return CreateLeaf115;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf116(Type type)
	{
		if (!(type == typeof(SceneGameplayItemRewardView)))
		{
			return null;
		}
		return CreateLeaf116;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf117(Type type)
	{
		if (!(type == typeof(QuestHintView)))
		{
			return null;
		}
		return CreateLeaf117;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf118(Type type)
	{
		if (!(type == typeof(AccessPathPcView)))
		{
			return null;
		}
		return CreateLeaf118;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf119(Type type)
	{
		if (!(type == typeof(RouletteMainView)))
		{
			return null;
		}
		return CreateLeaf119;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf120(Type type)
	{
		if (!(type == typeof(ConfirmBoxView)))
		{
			return null;
		}
		return CreateLeaf120;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf121(Type type)
	{
		if (!(type == typeof(RacingBetsConfirmBoxView)))
		{
			return null;
		}
		return CreateLeaf121;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf122(Type type)
	{
		if (!(type == typeof(InteractionHintView)))
		{
			return null;
		}
		return CreateLeaf122;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf123(Type type)
	{
		if (!(type == typeof(VolumeView)))
		{
			return null;
		}
		return CreateLeaf123;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf124(Type type)
	{
		if (!(type == typeof(PowerView)))
		{
			return null;
		}
		return CreateLeaf124;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf125(Type type)
	{
		if (!(type == typeof(LevelUpView)))
		{
			return null;
		}
		return CreateLeaf125;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf126(Type type)
	{
		if (!(type == typeof(TimeOfDayView)))
		{
			return null;
		}
		return CreateLeaf126;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf127(Type type)
	{
		if (!(type == typeof(TimeOfDayLoadingView)))
		{
			return null;
		}
		return CreateLeaf127;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf128(Type type)
	{
		if (!(type == typeof(ReviveView)))
		{
			return null;
		}
		return CreateLeaf128;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf129(Type type)
	{
		if (!(type == typeof(MultiReviveView)))
		{
			return null;
		}
		return CreateLeaf129;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf130(Type type)
	{
		if (!(type == typeof(TowerDefenceReviveView)))
		{
			return null;
		}
		return CreateLeaf130;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf131(Type type)
	{
		if (!(type == typeof(ShareTimesReviveView)))
		{
			return null;
		}
		return CreateLeaf131;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf132(Type type)
	{
		if (!(type == typeof(WorldLevelUpView)))
		{
			return null;
		}
		return CreateLeaf132;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf133(Type type)
	{
		if (!(type == typeof(WorldLevelInfoView)))
		{
			return null;
		}
		return CreateLeaf133;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf134(Type type)
	{
		if (!(type == typeof(WorldLevelChangeConfirmView)))
		{
			return null;
		}
		return CreateLeaf134;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf135(Type type)
	{
		if (!(type == typeof(RogueBattleRoleAffixDetailView)))
		{
			return null;
		}
		return CreateLeaf135;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf136(Type type)
	{
		if (!(type == typeof(RogueBattleShopView)))
		{
			return null;
		}
		return CreateLeaf136;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf137(Type type)
	{
		if (!(type == typeof(RogueBattleSelectTokenView)))
		{
			return null;
		}
		return CreateLeaf137;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf138(Type type)
	{
		if (!(type == typeof(RogueBattleRandomEventView)))
		{
			return null;
		}
		return CreateLeaf138;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf139(Type type)
	{
		if (!(type == typeof(RogueBattlePhantomSelectView)))
		{
			return null;
		}
		return CreateLeaf139;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf140(Type type)
	{
		if (!(type == typeof(RogueBattleRoleBuffSelectView)))
		{
			return null;
		}
		return CreateLeaf140;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf141(Type type)
	{
		if (!(type == typeof(RogueBattleRoleStarUpView)))
		{
			return null;
		}
		return CreateLeaf141;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf142(Type type)
	{
		if (!(type == typeof(RogueBattleBuyRoleView)))
		{
			return null;
		}
		return CreateLeaf142;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf143(Type type)
	{
		if (!(type == typeof(RogueBattleSettleView)))
		{
			return null;
		}
		return CreateLeaf143;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf144(Type type)
	{
		if (!(type == typeof(RogueBattleTeamEditView)))
		{
			return null;
		}
		return CreateLeaf144;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf145(Type type)
	{
		if (!(type == typeof(RogueBattleLinkUnlockView)))
		{
			return null;
		}
		return CreateLeaf145;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf146(Type type)
	{
		if (!(type == typeof(RogueBattleEnvironmentBuffView)))
		{
			return null;
		}
		return CreateLeaf146;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf147(Type type)
	{
		if (!(type == typeof(RogueBattleTokenSelectResultView)))
		{
			return null;
		}
		return CreateLeaf147;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf148(Type type)
	{
		if (!(type == typeof(RogueBattleMapHelpView)))
		{
			return null;
		}
		return CreateLeaf148;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf149(Type type)
	{
		if (!(type == typeof(RogueBattleFallbackView)))
		{
			return null;
		}
		return CreateLeaf149;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf150(Type type)
	{
		if (!(type == typeof(GenericPromptView)))
		{
			return null;
		}
		return CreateLeaf150;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf151(Type type)
	{
		if (!(type == typeof(JoinTeamView)))
		{
			return null;
		}
		return CreateLeaf151;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf152(Type type)
	{
		if (!(type == typeof(MarqueeView)))
		{
			return null;
		}
		return CreateLeaf152;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf153(Type type)
	{
		if (!(type == typeof(BattleSequenceQteView)))
		{
			return null;
		}
		return CreateLeaf153;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf154(Type type)
	{
		if (!(type == typeof(UseBuffItemView)))
		{
			return null;
		}
		return CreateLeaf154;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf155(Type type)
	{
		if (!(type == typeof(MenuView)))
		{
			return null;
		}
		return CreateLeaf155;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf156(Type type)
	{
		if (!(type == typeof(CommonKeySettingView)))
		{
			return null;
		}
		return CreateLeaf156;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf157(Type type)
	{
		if (!(type == typeof(VideoView)))
		{
			return null;
		}
		return CreateLeaf157;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf158(Type type)
	{
		if (!(type == typeof(LoginAgeTipView)))
		{
			return null;
		}
		return CreateLeaf158;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf159(Type type)
	{
		if (!(type == typeof(UidView)))
		{
			return null;
		}
		return CreateLeaf159;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf160(Type type)
	{
		if (!(type == typeof(NetWorkConfirmBoxView)))
		{
			return null;
		}
		return CreateLeaf160;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf161(Type type)
	{
		if (!(type == typeof(CommonSuccessView)))
		{
			return null;
		}
		return CreateLeaf161;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf162(Type type)
	{
		if (!(type == typeof(TextLanguageSettingView)))
		{
			return null;
		}
		return CreateLeaf162;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf163(Type type)
	{
		if (!(type == typeof(VoiceLanguageDownloadView)))
		{
			return null;
		}
		return CreateLeaf163;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf164(Type type)
	{
		if (!(type == typeof(VoiceLanguageSelectView)))
		{
			return null;
		}
		return CreateLeaf164;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf165(Type type)
	{
		if (!(type == typeof(FriendView)))
		{
			return null;
		}
		return CreateLeaf165;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf166(Type type)
	{
		if (!(type == typeof(FriendProcessView)))
		{
			return null;
		}
		return CreateLeaf166;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf167(Type type)
	{
		if (!(type == typeof(OnlineProcessView)))
		{
			return null;
		}
		return CreateLeaf167;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf168(Type type)
	{
		if (!(type == typeof(FriendSearchView)))
		{
			return null;
		}
		return CreateLeaf168;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf169(Type type)
	{
		if (!(type == typeof(FriendBlackListView)))
		{
			return null;
		}
		return CreateLeaf169;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf170(Type type)
	{
		if (!(type == typeof(FriendApplyView)))
		{
			return null;
		}
		return CreateLeaf170;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf171(Type type)
	{
		if (!(type == typeof(FriendMultipleApplyView)))
		{
			return null;
		}
		return CreateLeaf171;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf172(Type type)
	{
		if (!(type == typeof(RouletteAssemblyView)))
		{
			return null;
		}
		return CreateLeaf172;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf173(Type type)
	{
		if (!(type == typeof(SelectedFriendChatView)))
		{
			return null;
		}
		return CreateLeaf173;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf174(Type type)
	{
		if (!(type == typeof(ChatView)))
		{
			return null;
		}
		return CreateLeaf174;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf175(Type type)
	{
		if (!(type == typeof(QuickChatView)))
		{
			return null;
		}
		return CreateLeaf175;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf176(Type type)
	{
		if (!(type == typeof(ChatOption)))
		{
			return null;
		}
		return CreateLeaf176;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf177(Type type)
	{
		if (!(type == typeof(ChatExpressionView)))
		{
			return null;
		}
		return CreateLeaf177;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf178(Type type)
	{
		if (!(type == typeof(OnlineHallView)))
		{
			return null;
		}
		return CreateLeaf178;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf179(Type type)
	{
		if (!(type == typeof(OnlineSettingView)))
		{
			return null;
		}
		return CreateLeaf179;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf180(Type type)
	{
		if (!(type == typeof(OnlineSearchView)))
		{
			return null;
		}
		return CreateLeaf180;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf181(Type type)
	{
		if (!(type == typeof(OnlineApplyView)))
		{
			return null;
		}
		return CreateLeaf181;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf182(Type type)
	{
		if (!(type == typeof(OnlineMultipleApplyView)))
		{
			return null;
		}
		return CreateLeaf182;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf183(Type type)
	{
		if (!(type == typeof(OnlineChallengeApplyView)))
		{
			return null;
		}
		return CreateLeaf183;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf184(Type type)
	{
		if (!(type == typeof(OnlineMatchSuccessView)))
		{
			return null;
		}
		return CreateLeaf184;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf185(Type type)
	{
		if (!(type == typeof(OnlineChallengeStateView)))
		{
			return null;
		}
		return CreateLeaf185;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf186(Type type)
	{
		if (!(type == typeof(InstanceMatchingConfirm)))
		{
			return null;
		}
		return CreateLeaf186;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf187(Type type)
	{
		if (!(type == typeof(PayShopRootView)))
		{
			return null;
		}
		return CreateLeaf187;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf188(Type type)
	{
		if (!(type == typeof(GiftPackageDetailsView)))
		{
			return null;
		}
		return CreateLeaf188;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf189(Type type)
	{
		if (!(type == typeof(CommonExchangeView)))
		{
			return null;
		}
		return CreateLeaf189;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf190(Type type)
	{
		if (!(type == typeof(GachaMainView)))
		{
			return null;
		}
		return CreateLeaf190;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf191(Type type)
	{
		if (!(type == typeof(GachaResultView)))
		{
			return null;
		}
		return CreateLeaf191;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf192(Type type)
	{
		if (!(type == typeof(GachaScanView)))
		{
			return null;
		}
		return CreateLeaf192;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf193(Type type)
	{
		if (!(type == typeof(GachaSelectionView)))
		{
			return null;
		}
		return CreateLeaf193;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf194(Type type)
	{
		if (!(type == typeof(GachaPoolDetailView)))
		{
			return null;
		}
		return CreateLeaf194;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf195(Type type)
	{
		if (!(type == typeof(DrawMainViewNew)))
		{
			return null;
		}
		return CreateLeaf195;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf196(Type type)
	{
		if (!(type == typeof(CalabashUpgradeSuccessView)))
		{
			return null;
		}
		return CreateLeaf196;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf197(Type type)
	{
		if (!(type == typeof(PhantomBattleFettersView)))
		{
			return null;
		}
		return CreateLeaf197;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf198(Type type)
	{
		if (!(type == typeof(PhantomManagerConfigSharePopItem)))
		{
			return null;
		}
		return CreateLeaf198;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf199(Type type)
	{
		if (!(type == typeof(PhantomManagerConfigResetPopItem)))
		{
			return null;
		}
		return CreateLeaf199;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf200(Type type)
	{
		if (!(type == typeof(PhantomManagerConfigRemovePopItem)))
		{
			return null;
		}
		return CreateLeaf200;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf201(Type type)
	{
		if (!(type == typeof(PhantomManagerConfigEditPopItem)))
		{
			return null;
		}
		return CreateLeaf201;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf202(Type type)
	{
		if (!(type == typeof(WeeklyRogueEnvironmentTips)))
		{
			return null;
		}
		return CreateLeaf202;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf203(Type type)
	{
		if (!(type == typeof(VisionEquipmentView)))
		{
			return null;
		}
		return CreateLeaf203;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf204(Type type)
	{
		if (!(type == typeof(VisionIntensifyView)))
		{
			return null;
		}
		return CreateLeaf204;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf205(Type type)
	{
		if (!(type == typeof(VisionRecommendView)))
		{
			return null;
		}
		return CreateLeaf205;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf206(Type type)
	{
		if (!(type == typeof(VisionNewRecommendView)))
		{
			return null;
		}
		return CreateLeaf206;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf207(Type type)
	{
		if (!(type == typeof(VisionNewRecommendPreviewView)))
		{
			return null;
		}
		return CreateLeaf207;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf208(Type type)
	{
		if (!(type == typeof(VisionSkinView)))
		{
			return null;
		}
		return CreateLeaf208;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf209(Type type)
	{
		if (!(type == typeof(VisionAssembleView)))
		{
			return null;
		}
		return CreateLeaf209;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf210(Type type)
	{
		if (!(type == typeof(TimeOfDaySecondView)))
		{
			return null;
		}
		return CreateLeaf210;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf211(Type type)
	{
		if (!(type == typeof(PhonographView)))
		{
			return null;
		}
		return CreateLeaf211;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf212(Type type)
	{
		if (!(type == typeof(PhonographNewMusicView)))
		{
			return null;
		}
		return CreateLeaf212;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf213(Type type)
	{
		if (!(type == typeof(ExchangePopView)))
		{
			return null;
		}
		return CreateLeaf213;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf214(Type type)
	{
		if (!(type == typeof(GameplayExchangePopView)))
		{
			return null;
		}
		return CreateLeaf214;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf215(Type type)
	{
		if (!(type == typeof(PowerMagnificationRewardPopView)))
		{
			return null;
		}
		return CreateLeaf215;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf216(Type type)
	{
		if (!(type == typeof(VisionLevelUpSettingPopView)))
		{
			return null;
		}
		return CreateLeaf216;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf217(Type type)
	{
		if (!(type == typeof(TutorialView)))
		{
			return null;
		}
		return CreateLeaf217;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf218(Type type)
	{
		if (!(type == typeof(AdventureGuideView)))
		{
			return null;
		}
		return CreateLeaf218;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf219(Type type)
	{
		if (!(type == typeof(AcquireView)))
		{
			return null;
		}
		return CreateLeaf219;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf220(Type type)
	{
		if (!(type == typeof(InventoryGiftView)))
		{
			return null;
		}
		return CreateLeaf220;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf221(Type type)
	{
		if (!(type == typeof(InfoDisplayImgView)))
		{
			return null;
		}
		return CreateLeaf221;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf222(Type type)
	{
		if (!(type == typeof(InfoDisplayAttachmentBigImgView)))
		{
			return null;
		}
		return CreateLeaf222;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf223(Type type)
	{
		if (!(type == typeof(InfoDisplayTypeOneView)))
		{
			return null;
		}
		return CreateLeaf223;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf224(Type type)
	{
		if (!(type == typeof(InfoDisplayTypeTwoView)))
		{
			return null;
		}
		return CreateLeaf224;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf225(Type type)
	{
		if (!(type == typeof(InfoDisplayTypeThreeView)))
		{
			return null;
		}
		return CreateLeaf225;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf226(Type type)
	{
		if (!(type == typeof(InfoDisplayTypeFourView)))
		{
			return null;
		}
		return CreateLeaf226;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf227(Type type)
	{
		if (!(type == typeof(InfoDisplayTypeFourNewView)))
		{
			return null;
		}
		return CreateLeaf227;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf228(Type type)
	{
		if (!(type == typeof(InfoDisplayTypeFiveView)))
		{
			return null;
		}
		return CreateLeaf228;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf229(Type type)
	{
		if (!(type == typeof(MonthCardRewardView)))
		{
			return null;
		}
		return CreateLeaf229;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf230(Type type)
	{
		if (!(type == typeof(AttributeView)))
		{
			return null;
		}
		return CreateLeaf230;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf231(Type type)
	{
		if (!(type == typeof(RoleAttributeDetailView)))
		{
			return null;
		}
		return CreateLeaf231;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf232(Type type)
	{
		if (!(type == typeof(RoleSkillTreeInfoView)))
		{
			return null;
		}
		return CreateLeaf232;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf233(Type type)
	{
		if (!(type == typeof(RoleSkillInputView)))
		{
			return null;
		}
		return CreateLeaf233;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf234(Type type)
	{
		if (!(type == typeof(ReportView)))
		{
			return null;
		}
		return CreateLeaf234;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf235(Type type)
	{
		if (!(type == typeof(RoleFavorInfoView)))
		{
			return null;
		}
		return CreateLeaf235;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf236(Type type)
	{
		if (!(type == typeof(RoleLangCustomView)))
		{
			return null;
		}
		return CreateLeaf236;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf237(Type type)
	{
		if (!(type == typeof(RoleLangRemoveView)))
		{
			return null;
		}
		return CreateLeaf237;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf238(Type type)
	{
		if (!(type == typeof(RoleLangNetConfirmPop)))
		{
			return null;
		}
		return CreateLeaf238;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf239(Type type)
	{
		if (!(type == typeof(FunctionOpenView)))
		{
			return null;
		}
		return CreateLeaf239;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf240(Type type)
	{
		if (!(type == typeof(TowerNormalView)))
		{
			return null;
		}
		return CreateLeaf240;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf241(Type type)
	{
		if (!(type == typeof(TowerRewardView)))
		{
			return null;
		}
		return CreateLeaf241;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf242(Type type)
	{
		if (!(type == typeof(TowerApplyFloorDataView)))
		{
			return null;
		}
		return CreateLeaf242;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf243(Type type)
	{
		if (!(type == typeof(TowerFloorView)))
		{
			return null;
		}
		return CreateLeaf243;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf244(Type type)
	{
		if (!(type == typeof(TowerDetailView)))
		{
			return null;
		}
		return CreateLeaf244;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf245(Type type)
	{
		if (!(type == typeof(TowerVariationView)))
		{
			return null;
		}
		return CreateLeaf245;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf246(Type type)
	{
		if (!(type == typeof(TowerResetView)))
		{
			return null;
		}
		return CreateLeaf246;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf247(Type type)
	{
		if (!(type == typeof(TowerRecommendView)))
		{
			return null;
		}
		return CreateLeaf247;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf248(Type type)
	{
		if (!(type == typeof(TowerReviewView)))
		{
			return null;
		}
		return CreateLeaf248;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf249(Type type)
	{
		if (!(type == typeof(TowerFloorDetailView)))
		{
			return null;
		}
		return CreateLeaf249;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf250(Type type)
	{
		if (!(type == typeof(TowerGuideView)))
		{
			return null;
		}
		return CreateLeaf250;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf251(Type type)
	{
		if (!(type == typeof(TowerUnlockView)))
		{
			return null;
		}
		return CreateLeaf251;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf252(Type type)
	{
		if (!(type == typeof(TowerChallengeFormationView)))
		{
			return null;
		}
		return CreateLeaf252;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf253(Type type)
	{
		if (!(type == typeof(EventConditionFloatTips)))
		{
			return null;
		}
		return CreateLeaf253;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf254(Type type)
	{
		if (!(type == typeof(ChallengeAchieveFloatTips)))
		{
			return null;
		}
		return CreateLeaf254;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf255(Type type)
	{
		if (!(type == typeof(ChallengeWantedAchieveFloatTips)))
		{
			return null;
		}
		return CreateLeaf255;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf256(Type type)
	{
		if (!(type == typeof(ChallengeSuccessFloatTips)))
		{
			return null;
		}
		return CreateLeaf256;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf257(Type type)
	{
		if (!(type == typeof(ChallengeFailedFloatTips)))
		{
			return null;
		}
		return CreateLeaf257;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf258(Type type)
	{
		if (!(type == typeof(AdditionalTasksFloatTips)))
		{
			return null;
		}
		return CreateLeaf258;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf259(Type type)
	{
		if (!(type == typeof(DelegateCompletionFloatTips)))
		{
			return null;
		}
		return CreateLeaf259;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf260(Type type)
	{
		if (!(type == typeof(CountDownFloatTips)))
		{
			return null;
		}
		return CreateLeaf260;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf261(Type type)
	{
		if (!(type == typeof(TeamTeleportFloatTips)))
		{
			return null;
		}
		return CreateLeaf261;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf262(Type type)
	{
		if (!(type == typeof(UnOpenedAreaCountDownFloatTips)))
		{
			return null;
		}
		return CreateLeaf262;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf263(Type type)
	{
		if (!(type == typeof(CountDownChallengeView)))
		{
			return null;
		}
		return CreateLeaf263;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf264(Type type)
	{
		if (!(type == typeof(LevelGamePlayPrepareCountDownView)))
		{
			return null;
		}
		return CreateLeaf264;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf265(Type type)
	{
		if (!(type == typeof(LevelGamePlayMotorPrepareCountDownView)))
		{
			return null;
		}
		return CreateLeaf265;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf266(Type type)
	{
		if (!(type == typeof(DungeonClearanceFloatTips)))
		{
			return null;
		}
		return CreateLeaf266;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf267(Type type)
	{
		if (!(type == typeof(DungeonAutoExitFloatTips)))
		{
			return null;
		}
		return CreateLeaf267;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf268(Type type)
	{
		if (!(type == typeof(ChapterDivideFloatTips)))
		{
			return null;
		}
		return CreateLeaf268;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf269(Type type)
	{
		if (!(type == typeof(ChapterBattleDeclarationTips)))
		{
			return null;
		}
		return CreateLeaf269;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf270(Type type)
	{
		if (!(type == typeof(PrepareCountdownFloatTips)))
		{
			return null;
		}
		return CreateLeaf270;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf271(Type type)
	{
		if (!(type == typeof(ComboTeachingFloatTips)))
		{
			return null;
		}
		return CreateLeaf271;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf272(Type type)
	{
		if (!(type == typeof(DailyTaskEndFloatTips)))
		{
			return null;
		}
		return CreateLeaf272;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf273(Type type)
	{
		if (!(type == typeof(TaskEndTipsView)))
		{
			return null;
		}
		return CreateLeaf273;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf274(Type type)
	{
		if (!(type == typeof(PunishReportView)))
		{
			return null;
		}
		return CreateLeaf274;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf275(Type type)
	{
		if (!(type == typeof(PunishReportSettlementView)))
		{
			return null;
		}
		return CreateLeaf275;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf276(Type type)
	{
		if (!(type == typeof(BattlePassMainView)))
		{
			return null;
		}
		return CreateLeaf276;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf277(Type type)
	{
		if (!(type == typeof(BattlePassBuyLevelView)))
		{
			return null;
		}
		return CreateLeaf277;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf278(Type type)
	{
		if (!(type == typeof(BattlePassPayView)))
		{
			return null;
		}
		return CreateLeaf278;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf279(Type type)
	{
		if (!(type == typeof(BattlePassUnlockView)))
		{
			return null;
		}
		return CreateLeaf279;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf280(Type type)
	{
		if (!(type == typeof(BattlePassUpLevelView)))
		{
			return null;
		}
		return CreateLeaf280;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf281(Type type)
	{
		if (!(type == typeof(BattlePassFirstOpenView)))
		{
			return null;
		}
		return CreateLeaf281;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf282(Type type)
	{
		if (!(type == typeof(CookRootView)))
		{
			return null;
		}
		return CreateLeaf282;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf283(Type type)
	{
		if (!(type == typeof(CookLevelView)))
		{
			return null;
		}
		return CreateLeaf283;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf284(Type type)
	{
		if (!(type == typeof(CookRoleView)))
		{
			return null;
		}
		return CreateLeaf284;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf285(Type type)
	{
		if (!(type == typeof(CookPopView)))
		{
			return null;
		}
		return CreateLeaf285;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf286(Type type)
	{
		if (!(type == typeof(CookSuccessView)))
		{
			return null;
		}
		return CreateLeaf286;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf287(Type type)
	{
		if (!(type == typeof(ComposeRootView)))
		{
			return null;
		}
		return CreateLeaf287;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf288(Type type)
	{
		if (!(type == typeof(LevelUpgradeView)))
		{
			return null;
		}
		return CreateLeaf288;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf289(Type type)
	{
		if (!(type == typeof(ManufactureHelpRoleView)))
		{
			return null;
		}
		return CreateLeaf289;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf290(Type type)
	{
		if (!(type == typeof(ForgingRootView)))
		{
			return null;
		}
		return CreateLeaf290;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf291(Type type)
	{
		if (!(type == typeof(RewardPopView)))
		{
			return null;
		}
		return CreateLeaf291;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf292(Type type)
	{
		if (!(type == typeof(RoleHandBookRootView)))
		{
			return null;
		}
		return CreateLeaf292;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf293(Type type)
	{
		if (!(type == typeof(HandBookRoleView)))
		{
			return null;
		}
		return CreateLeaf293;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf294(Type type)
	{
		if (!(type == typeof(HandBookQuestPlotView)))
		{
			return null;
		}
		return CreateLeaf294;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf295(Type type)
	{
		if (!(type == typeof(ResolutionListView)))
		{
			return null;
		}
		return CreateLeaf295;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf296(Type type)
	{
		if (!(type == typeof(BrightnessView)))
		{
			return null;
		}
		return CreateLeaf296;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf297(Type type)
	{
		if (!(type == typeof(LogUploadView)))
		{
			return null;
		}
		return CreateLeaf297;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf298(Type type)
	{
		if (!(type == typeof(ToolWindowView)))
		{
			return null;
		}
		return CreateLeaf298;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf299(Type type)
	{
		if (!(type == typeof(VulkanSetView)))
		{
			return null;
		}
		return CreateLeaf299;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf300(Type type)
	{
		if (!(type == typeof(AdviceAllView)))
		{
			return null;
		}
		return CreateLeaf300;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf301(Type type)
	{
		if (!(type == typeof(AdviceView)))
		{
			return null;
		}
		return CreateLeaf301;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf302(Type type)
	{
		if (!(type == typeof(AdviceSortWordSelectView)))
		{
			return null;
		}
		return CreateLeaf302;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf303(Type type)
	{
		if (!(type == typeof(AdviceMutiSentenceSelectView)))
		{
			return null;
		}
		return CreateLeaf303;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf304(Type type)
	{
		if (!(type == typeof(AdviceWordSelectView)))
		{
			return null;
		}
		return CreateLeaf304;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf305(Type type)
	{
		if (!(type == typeof(AdviceExpressionView)))
		{
			return null;
		}
		return CreateLeaf305;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf306(Type type)
	{
		if (!(type == typeof(AdviceInfoView)))
		{
			return null;
		}
		return CreateLeaf306;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf307(Type type)
	{
		if (!(type == typeof(PhantomHandBookView)))
		{
			return null;
		}
		return CreateLeaf307;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf308(Type type)
	{
		if (!(type == typeof(WeaponHandBookView)))
		{
			return null;
		}
		return CreateLeaf308;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf309(Type type)
	{
		if (!(type == typeof(MonsterHandBookView)))
		{
			return null;
		}
		return CreateLeaf309;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf310(Type type)
	{
		if (!(type == typeof(ItemHandBookView)))
		{
			return null;
		}
		return CreateLeaf310;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf311(Type type)
	{
		if (!(type == typeof(AnimalHandBookView)))
		{
			return null;
		}
		return CreateLeaf311;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf312(Type type)
	{
		if (!(type == typeof(ChipHandBookView)))
		{
			return null;
		}
		return CreateLeaf312;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf313(Type type)
	{
		if (!(type == typeof(NounHandBookView)))
		{
			return null;
		}
		return CreateLeaf313;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf314(Type type)
	{
		if (!(type == typeof(HandBookPhotoView)))
		{
			return null;
		}
		return CreateLeaf314;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf315(Type type)
	{
		if (!(type == typeof(GeographyHandBookView)))
		{
			return null;
		}
		return CreateLeaf315;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf316(Type type)
	{
		if (!(type == typeof(HandBookQuestView)))
		{
			return null;
		}
		return CreateLeaf316;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf317(Type type)
	{
		if (!(type == typeof(HandBookEntranceView)))
		{
			return null;
		}
		return CreateLeaf317;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf318(Type type)
	{
		if (!(type == typeof(PhotographView)))
		{
			return null;
		}
		return CreateLeaf318;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf319(Type type)
	{
		if (!(type == typeof(PhotographSetupView)))
		{
			return null;
		}
		return CreateLeaf319;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf320(Type type)
	{
		if (!(type == typeof(PhotoSaveView)))
		{
			return null;
		}
		return CreateLeaf320;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf321(Type type)
	{
		if (!(type == typeof(FightPhotographView)))
		{
			return null;
		}
		return CreateLeaf321;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf322(Type type)
	{
		if (!(type == typeof(FightPhotoMainView)))
		{
			return null;
		}
		return CreateLeaf322;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf323(Type type)
	{
		if (!(type == typeof(FightPhotoRewardView)))
		{
			return null;
		}
		return CreateLeaf323;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf324(Type type)
	{
		if (!(type == typeof(FightPhotoResultView)))
		{
			return null;
		}
		return CreateLeaf324;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf325(Type type)
	{
		if (!(type == typeof(FightPhotoUnlockTipView)))
		{
			return null;
		}
		return CreateLeaf325;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf326(Type type)
	{
		if (!(type == typeof(FightPhotoEventTipView)))
		{
			return null;
		}
		return CreateLeaf326;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf327(Type type)
	{
		if (!(type == typeof(FightPhotoFocusView)))
		{
			return null;
		}
		return CreateLeaf327;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf328(Type type)
	{
		if (!(type == typeof(FightPhotoLoadingView)))
		{
			return null;
		}
		return CreateLeaf328;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf329(Type type)
	{
		if (!(type == typeof(FightPhotoSaveView)))
		{
			return null;
		}
		return CreateLeaf329;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf330(Type type)
	{
		if (!(type == typeof(CaptureCollectView)))
		{
			return null;
		}
		return CreateLeaf330;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf331(Type type)
	{
		if (!(type == typeof(PhotoCameraView)))
		{
			return null;
		}
		return CreateLeaf331;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf332(Type type)
	{
		if (!(type == typeof(PhotoMainView)))
		{
			return null;
		}
		return CreateLeaf332;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf333(Type type)
	{
		if (!(type == typeof(ReviveItemView)))
		{
			return null;
		}
		return CreateLeaf333;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf334(Type type)
	{
		if (!(type == typeof(PhantomBattleFettersObtainView)))
		{
			return null;
		}
		return CreateLeaf334;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf335(Type type)
	{
		if (!(type == typeof(CalabashUnlockItemView)))
		{
			return null;
		}
		return CreateLeaf335;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf336(Type type)
	{
		if (!(type == typeof(BattleUiSetView)))
		{
			return null;
		}
		return CreateLeaf336;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf337(Type type)
	{
		if (!(type == typeof(CommonTouchUiEditView)))
		{
			return null;
		}
		return CreateLeaf337;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf338(Type type)
	{
		if (!(type == typeof(AchievementMainView)))
		{
			return null;
		}
		return CreateLeaf338;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf339(Type type)
	{
		if (!(type == typeof(AchievementDetailView)))
		{
			return null;
		}
		return CreateLeaf339;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf340(Type type)
	{
		if (!(type == typeof(AchievementCompleteTipsView)))
		{
			return null;
		}
		return CreateLeaf340;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf341(Type type)
	{
		if (!(type == typeof(AchievementFinishView)))
		{
			return null;
		}
		return CreateLeaf341;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf342(Type type)
	{
		if (!(type == typeof(ExploreProgressView)))
		{
			return null;
		}
		return CreateLeaf342;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf343(Type type)
	{
		if (!(type == typeof(RoleBreachSuccessView)))
		{
			return null;
		}
		return CreateLeaf343;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf344(Type type)
	{
		if (!(type == typeof(LoginServerView)))
		{
			return null;
		}
		return CreateLeaf344;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf345(Type type)
	{
		if (!(type == typeof(RoleGenderChangeView)))
		{
			return null;
		}
		return CreateLeaf345;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf346(Type type)
	{
		if (!(type == typeof(RemainStarWarningFloatTips)))
		{
			return null;
		}
		return CreateLeaf346;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf347(Type type)
	{
		if (!(type == typeof(RogueSilentAreaFloatTips)))
		{
			return null;
		}
		return CreateLeaf347;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf348(Type type)
	{
		if (!(type == typeof(ActivityCorniceMeetingSettleView)))
		{
			return null;
		}
		return CreateLeaf348;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf349(Type type)
	{
		if (!(type == typeof(RoleElementView)))
		{
			return null;
		}
		return CreateLeaf349;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf350(Type type)
	{
		if (!(type == typeof(ComboTeachingView)))
		{
			return null;
		}
		return CreateLeaf350;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf351(Type type)
	{
		if (!(type == typeof(PersonalOptionView)))
		{
			return null;
		}
		return CreateLeaf351;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf352(Type type)
	{
		if (!(type == typeof(PersonalRootView)))
		{
			return null;
		}
		return CreateLeaf352;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf353(Type type)
	{
		if (!(type == typeof(PersonalBirthView)))
		{
			return null;
		}
		return CreateLeaf353;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf354(Type type)
	{
		if (!(type == typeof(PersonalEditView)))
		{
			return null;
		}
		return CreateLeaf354;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf355(Type type)
	{
		if (!(type == typeof(PersonalRoleShowView)))
		{
			return null;
		}
		return CreateLeaf355;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf356(Type type)
	{
		if (!(type == typeof(PersonalCardView)))
		{
			return null;
		}
		return CreateLeaf356;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf357(Type type)
	{
		if (!(type == typeof(FrozenQteView)))
		{
			return null;
		}
		return CreateLeaf357;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf358(Type type)
	{
		if (!(type == typeof(InteractQteView)))
		{
			return null;
		}
		return CreateLeaf358;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf359(Type type)
	{
		if (!(type == typeof(YouHuQteView)))
		{
			return null;
		}
		return CreateLeaf359;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf360(Type type)
	{
		if (!(type == typeof(XiaKongQteView)))
		{
			return null;
		}
		return CreateLeaf360;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf361(Type type)
	{
		if (!(type == typeof(FreeRunningQteView)))
		{
			return null;
		}
		return CreateLeaf361;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf362(Type type)
	{
		if (!(type == typeof(CommonQteSingleClickView)))
		{
			return null;
		}
		return CreateLeaf362;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf363(Type type)
	{
		if (!(type == typeof(CommonQteNoIconSingleClickView)))
		{
			return null;
		}
		return CreateLeaf363;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf364(Type type)
	{
		if (!(type == typeof(CommonQteContinuousClickView)))
		{
			return null;
		}
		return CreateLeaf364;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf365(Type type)
	{
		if (!(type == typeof(CommonQteLongPressView)))
		{
			return null;
		}
		return CreateLeaf365;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf366(Type type)
	{
		if (!(type == typeof(CommonQteNoIconLongPressView)))
		{
			return null;
		}
		return CreateLeaf366;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf367(Type type)
	{
		if (!(type == typeof(CommonActivityView)))
		{
			return null;
		}
		return CreateLeaf367;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf368(Type type)
	{
		if (!(type == typeof(ActivityDirectTrainProView)))
		{
			return null;
		}
		return CreateLeaf368;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf369(Type type)
	{
		if (!(type == typeof(DirectTrainDetailView)))
		{
			return null;
		}
		return CreateLeaf369;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf370(Type type)
	{
		if (!(type == typeof(ActivityRewardPopUpView)))
		{
			return null;
		}
		return CreateLeaf370;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf371(Type type)
	{
		if (!(type == typeof(LongShanView)))
		{
			return null;
		}
		return CreateLeaf371;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf372(Type type)
	{
		if (!(type == typeof(LongShanUnlockView)))
		{
			return null;
		}
		return CreateLeaf372;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf373(Type type)
	{
		if (!(type == typeof(ActivityRunView)))
		{
			return null;
		}
		return CreateLeaf373;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf374(Type type)
	{
		if (!(type == typeof(ActivityRunSuccessView)))
		{
			return null;
		}
		return CreateLeaf374;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf375(Type type)
	{
		if (!(type == typeof(ActivityRunFailView)))
		{
			return null;
		}
		return CreateLeaf375;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf376(Type type)
	{
		if (!(type == typeof(BossRushMainView)))
		{
			return null;
		}
		return CreateLeaf376;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf377(Type type)
	{
		if (!(type == typeof(BossRushBuffSelectInGameView)))
		{
			return null;
		}
		return CreateLeaf377;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf378(Type type)
	{
		if (!(type == typeof(ActivityTurntableRewardView)))
		{
			return null;
		}
		return CreateLeaf378;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf379(Type type)
	{
		if (!(type == typeof(ActivityUnlockTipView)))
		{
			return null;
		}
		return CreateLeaf379;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf380(Type type)
	{
		if (!(type == typeof(RoleIntroductionView)))
		{
			return null;
		}
		return CreateLeaf380;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf381(Type type)
	{
		if (!(type == typeof(ActivityConditionView)))
		{
			return null;
		}
		return CreateLeaf381;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf382(Type type)
	{
		if (!(type == typeof(CommonConditionView)))
		{
			return null;
		}
		return CreateLeaf382;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf383(Type type)
	{
		if (!(type == typeof(CommonRewardView)))
		{
			return null;
		}
		return CreateLeaf383;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf384(Type type)
	{
		if (!(type == typeof(QuestRewardView)))
		{
			return null;
		}
		return CreateLeaf384;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf385(Type type)
	{
		if (!(type == typeof(ActivityCorniceMeetingMainView)))
		{
			return null;
		}
		return CreateLeaf385;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf386(Type type)
	{
		if (!(type == typeof(ExploreLevelRewardView)))
		{
			return null;
		}
		return CreateLeaf386;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf387(Type type)
	{
		if (!(type == typeof(BattlePassExtraRewardView)))
		{
			return null;
		}
		return CreateLeaf387;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf388(Type type)
	{
		if (!(type == typeof(CompositeRewardView)))
		{
			return null;
		}
		return CreateLeaf388;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf389(Type type)
	{
		if (!(type == typeof(WeeklyRogueInfoView)))
		{
			return null;
		}
		return CreateLeaf389;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf390(Type type)
	{
		if (!(type == typeof(WeeklyRogueSelectTokenView)))
		{
			return null;
		}
		return CreateLeaf390;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf391(Type type)
	{
		if (!(type == typeof(WeeklyRogueShopView)))
		{
			return null;
		}
		return CreateLeaf391;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf392(Type type)
	{
		if (!(type == typeof(WeeklyRogueActivityView)))
		{
			return null;
		}
		return CreateLeaf392;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf393(Type type)
	{
		if (!(type == typeof(WeeklyRogueRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf393;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf394(Type type)
	{
		if (!(type == typeof(WeeklyRogueSelectArtifactView)))
		{
			return null;
		}
		return CreateLeaf394;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf395(Type type)
	{
		if (!(type == typeof(WeeklyRogueRewardPreviewView)))
		{
			return null;
		}
		return CreateLeaf395;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf396(Type type)
	{
		if (!(type == typeof(WeeklyRogueExtraRoomConfirmView)))
		{
			return null;
		}
		return CreateLeaf396;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf397(Type type)
	{
		if (!(type == typeof(PhantomSelectView)))
		{
			return null;
		}
		return CreateLeaf397;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf398(Type type)
	{
		if (!(type == typeof(PhantomReplaceView)))
		{
			return null;
		}
		return CreateLeaf398;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf399(Type type)
	{
		if (!(type == typeof(PhantomSelectResultView)))
		{
			return null;
		}
		return CreateLeaf399;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf400(Type type)
	{
		if (!(type == typeof(RoleBuffSelectView)))
		{
			return null;
		}
		return CreateLeaf400;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf401(Type type)
	{
		if (!(type == typeof(RoleReplaceView)))
		{
			return null;
		}
		return CreateLeaf401;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf402(Type type)
	{
		if (!(type == typeof(RoleSelectResultView)))
		{
			return null;
		}
		return CreateLeaf402;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf403(Type type)
	{
		if (!(type == typeof(RoguelikeSkillOverView)))
		{
			return null;
		}
		return CreateLeaf403;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf404(Type type)
	{
		if (!(type == typeof(RoguelikeRandomEventView)))
		{
			return null;
		}
		return CreateLeaf404;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf405(Type type)
	{
		if (!(type == typeof(CommonSelectView)))
		{
			return null;
		}
		return CreateLeaf405;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf406(Type type)
	{
		if (!(type == typeof(CommonSelectResultView)))
		{
			return null;
		}
		return CreateLeaf406;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf407(Type type)
	{
		if (!(type == typeof(EventResultViewOneByOne)))
		{
			return null;
		}
		return CreateLeaf407;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf408(Type type)
	{
		if (!(type == typeof(EventResultViewAll)))
		{
			return null;
		}
		return CreateLeaf408;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf409(Type type)
	{
		if (!(type == typeof(RoguelikeUnlockTips)))
		{
			return null;
		}
		return CreateLeaf409;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf410(Type type)
	{
		if (!(type == typeof(DreamLinkDungeonView)))
		{
			return null;
		}
		return CreateLeaf410;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf411(Type type)
	{
		if (!(type == typeof(DreamLinkMainView)))
		{
			return null;
		}
		return CreateLeaf411;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf412(Type type)
	{
		if (!(type == typeof(DreamLinkWhiteCatView)))
		{
			return null;
		}
		return CreateLeaf412;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf413(Type type)
	{
		if (!(type == typeof(DreamLinkWorldRunView)))
		{
			return null;
		}
		return CreateLeaf413;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf414(Type type)
	{
		if (!(type == typeof(DreamLinkRewardViewEnergy)))
		{
			return null;
		}
		return CreateLeaf414;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf415(Type type)
	{
		if (!(type == typeof(DreamLinkRewardViewLimit)))
		{
			return null;
		}
		return CreateLeaf415;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf416(Type type)
	{
		if (!(type == typeof(ActivityGeneralTipView)))
		{
			return null;
		}
		return CreateLeaf416;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf417(Type type)
	{
		if (!(type == typeof(ExploreRewardView)))
		{
			return null;
		}
		return CreateLeaf417;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf418(Type type)
	{
		if (!(type == typeof(DreamLinkWhiteCatSettleView)))
		{
			return null;
		}
		return CreateLeaf418;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf419(Type type)
	{
		if (!(type == typeof(WeeklyRogueSettleView)))
		{
			return null;
		}
		return CreateLeaf419;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf420(Type type)
	{
		if (!(type == typeof(WeeklyRogueExitPopView)))
		{
			return null;
		}
		return CreateLeaf420;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf421(Type type)
	{
		if (!(type == typeof(WeeklyRogueResultCheckView)))
		{
			return null;
		}
		return CreateLeaf421;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf422(Type type)
	{
		if (!(type == typeof(ActivityInstanceEntranceView)))
		{
			return null;
		}
		return CreateLeaf422;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf423(Type type)
	{
		if (!(type == typeof(CommunicateView)))
		{
			return null;
		}
		return CreateLeaf423;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf424(Type type)
	{
		if (!(type == typeof(FilterView)))
		{
			return null;
		}
		return CreateLeaf424;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf425(Type type)
	{
		if (!(type == typeof(VisionFilterView)))
		{
			return null;
		}
		return CreateLeaf425;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf426(Type type)
	{
		if (!(type == typeof(SortView)))
		{
			return null;
		}
		return CreateLeaf426;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf427(Type type)
	{
		if (!(type == typeof(ItemSelectView)))
		{
			return null;
		}
		return CreateLeaf427;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf428(Type type)
	{
		if (!(type == typeof(SignalDecodeViewV2)))
		{
			return null;
		}
		return CreateLeaf428;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf429(Type type)
	{
		if (!(type == typeof(SignalDeviceView)))
		{
			return null;
		}
		return CreateLeaf429;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf430(Type type)
	{
		if (!(type == typeof(SignalDeviceChasingMoonView)))
		{
			return null;
		}
		return CreateLeaf430;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf431(Type type)
	{
		if (!(type == typeof(QuestFailRangeTipsView)))
		{
			return null;
		}
		return CreateLeaf431;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf432(Type type)
	{
		if (!(type == typeof(CalabashRootView)))
		{
			return null;
		}
		return CreateLeaf432;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf433(Type type)
	{
		if (!(type == typeof(RoleLevelUpSuccessAttributeView)))
		{
			return null;
		}
		return CreateLeaf433;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf434(Type type)
	{
		if (!(type == typeof(RoleLevelUpSuccessEffectView)))
		{
			return null;
		}
		return CreateLeaf434;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf435(Type type)
	{
		if (!(type == typeof(CommonSingleInputView)))
		{
			return null;
		}
		return CreateLeaf435;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf436(Type type)
	{
		if (!(type == typeof(CommonModifyNameInputView)))
		{
			return null;
		}
		return CreateLeaf436;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf437(Type type)
	{
		if (!(type == typeof(CommonMultiInputView)))
		{
			return null;
		}
		return CreateLeaf437;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf438(Type type)
	{
		if (!(type == typeof(CdKeyInputView)))
		{
			return null;
		}
		return CreateLeaf438;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf439(Type type)
	{
		if (!(type == typeof(VisionAssembleInputView)))
		{
			return null;
		}
		return CreateLeaf439;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf440(Type type)
	{
		if (!(type == typeof(PingView)))
		{
			return null;
		}
		return CreateLeaf440;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf441(Type type)
	{
		if (!(type == typeof(RoadBookMainView)))
		{
			return null;
		}
		return CreateLeaf441;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf442(Type type)
	{
		if (!(type == typeof(RoadBookTravelTaskView)))
		{
			return null;
		}
		return CreateLeaf442;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf443(Type type)
	{
		if (!(type == typeof(RoadBookPhantomTaskView)))
		{
			return null;
		}
		return CreateLeaf443;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf444(Type type)
	{
		if (!(type == typeof(RoadBookVehicleTaskView)))
		{
			return null;
		}
		return CreateLeaf444;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf445(Type type)
	{
		if (!(type == typeof(RoadBookLevelTipsView)))
		{
			return null;
		}
		return CreateLeaf445;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf446(Type type)
	{
		if (!(type == typeof(RogueInfoView)))
		{
			return null;
		}
		return CreateLeaf446;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf447(Type type)
	{
		if (!(type == typeof(RoguelikeShop)))
		{
			return null;
		}
		return CreateLeaf447;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf448(Type type)
	{
		if (!(type == typeof(RoguelikeSelectRoleView)))
		{
			return null;
		}
		return CreateLeaf448;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf449(Type type)
	{
		if (!(type == typeof(RoguelikeBossChallengeView)))
		{
			return null;
		}
		return CreateLeaf449;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf450(Type type)
	{
		if (!(type == typeof(RoguelikeBossChallengeBuffDetailView)))
		{
			return null;
		}
		return CreateLeaf450;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf451(Type type)
	{
		if (!(type == typeof(RoguelikeSettleView)))
		{
			return null;
		}
		return CreateLeaf451;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf452(Type type)
	{
		if (!(type == typeof(RoguelikeExitTips)))
		{
			return null;
		}
		return CreateLeaf452;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf453(Type type)
	{
		if (!(type == typeof(RoguelikeRoomFloatTips)))
		{
			return null;
		}
		return CreateLeaf453;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf454(Type type)
	{
		if (!(type == typeof(RoguelikeSkillView)))
		{
			return null;
		}
		return CreateLeaf454;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf455(Type type)
	{
		if (!(type == typeof(RoguelikeActivityView)))
		{
			return null;
		}
		return CreateLeaf455;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf456(Type type)
	{
		if (!(type == typeof(RoguelikeMemoryPlaceView)))
		{
			return null;
		}
		return CreateLeaf456;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf457(Type type)
	{
		if (!(type == typeof(RoguelikeTokenOverView)))
		{
			return null;
		}
		return CreateLeaf457;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf458(Type type)
	{
		if (!(type == typeof(RoguelikeAchievementView)))
		{
			return null;
		}
		return CreateLeaf458;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf459(Type type)
	{
		if (!(type == typeof(RoguelikeInstanceEntrySelectView)))
		{
			return null;
		}
		return CreateLeaf459;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf460(Type type)
	{
		if (!(type == typeof(RogueCharacterRoomSelectView)))
		{
			return null;
		}
		return CreateLeaf460;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf461(Type type)
	{
		if (!(type == typeof(LoginDebugView)))
		{
			return null;
		}
		return CreateLeaf461;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf462(Type type)
	{
		if (!(type == typeof(BattleFloatTipsView)))
		{
			return null;
		}
		return CreateLeaf462;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf463(Type type)
	{
		if (!(type == typeof(RoguelikeSpecialDetailView)))
		{
			return null;
		}
		return CreateLeaf463;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf464(Type type)
	{
		if (!(type == typeof(RoguelikeSelectSpecialView)))
		{
			return null;
		}
		return CreateLeaf464;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf465(Type type)
	{
		if (!(type == typeof(SoundAreaPlayTips)))
		{
			return null;
		}
		return CreateLeaf465;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf466(Type type)
	{
		if (!(type == typeof(MemoryFragmentMainView)))
		{
			return null;
		}
		return CreateLeaf466;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf467(Type type)
	{
		if (!(type == typeof(ObtainFragmentView)))
		{
			return null;
		}
		return CreateLeaf467;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf468(Type type)
	{
		if (!(type == typeof(MemoryDetailView)))
		{
			return null;
		}
		return CreateLeaf468;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf469(Type type)
	{
		if (!(type == typeof(FragmentedCluesView)))
		{
			return null;
		}
		return CreateLeaf469;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf470(Type type)
	{
		if (!(type == typeof(LoadingView)))
		{
			return null;
		}
		return CreateLeaf470;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf471(Type type)
	{
		if (!(type == typeof(RacingBetsLoadingView)))
		{
			return null;
		}
		return CreateLeaf471;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf472(Type type)
	{
		if (!(type == typeof(RoleLoadingView)))
		{
			return null;
		}
		return CreateLeaf472;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf473(Type type)
	{
		if (!(type == typeof(ExploreDetailView)))
		{
			return null;
		}
		return CreateLeaf473;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf474(Type type)
	{
		if (!(type == typeof(MapAreaShowView)))
		{
			return null;
		}
		return CreateLeaf474;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf475(Type type)
	{
		if (!(type == typeof(MapExploreDetailView)))
		{
			return null;
		}
		return CreateLeaf475;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf476(Type type)
	{
		if (!(type == typeof(MapPlayPointDetailView)))
		{
			return null;
		}
		return CreateLeaf476;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf477(Type type)
	{
		if (!(type == typeof(MapExploreStoryView)))
		{
			return null;
		}
		return CreateLeaf477;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf478(Type type)
	{
		if (!(type == typeof(ExploreLevelView)))
		{
			return null;
		}
		return CreateLeaf478;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf479(Type type)
	{
		if (!(type == typeof(ExploreLevelPreviewView)))
		{
			return null;
		}
		return CreateLeaf479;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf480(Type type)
	{
		if (!(type == typeof(LordGymUnlockTipView)))
		{
			return null;
		}
		return CreateLeaf480;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf481(Type type)
	{
		if (!(type == typeof(DifficultUnlockTipView)))
		{
			return null;
		}
		return CreateLeaf481;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf482(Type type)
	{
		if (!(type == typeof(LordChallengeResultView)))
		{
			return null;
		}
		return CreateLeaf482;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf483(Type type)
	{
		if (!(type == typeof(ItemDeliverView)))
		{
			return null;
		}
		return CreateLeaf483;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf484(Type type)
	{
		if (!(type == typeof(NewMissionTips)))
		{
			return null;
		}
		return CreateLeaf484;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf485(Type type)
	{
		if (!(type == typeof(QuestLockPreview)))
		{
			return null;
		}
		return CreateLeaf485;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf486(Type type)
	{
		if (!(type == typeof(SilentAreaRewardPreviewPopView)))
		{
			return null;
		}
		return CreateLeaf486;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf487(Type type)
	{
		if (!(type == typeof(RoguelikeBlackFlowerPreviewView)))
		{
			return null;
		}
		return CreateLeaf487;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf488(Type type)
	{
		if (!(type == typeof(RepeatKeyTipsView)))
		{
			return null;
		}
		return CreateLeaf488;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf489(Type type)
	{
		if (!(type == typeof(ChangeActionTipsView)))
		{
			return null;
		}
		return CreateLeaf489;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf490(Type type)
	{
		if (!(type == typeof(ChangeModeTipsView)))
		{
			return null;
		}
		return CreateLeaf490;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf491(Type type)
	{
		if (!(type == typeof(VisionRecoveryResultView)))
		{
			return null;
		}
		return CreateLeaf491;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf492(Type type)
	{
		if (!(type == typeof(VisionRecoveryBatchResultView)))
		{
			return null;
		}
		return CreateLeaf492;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf493(Type type)
	{
		if (!(type == typeof(VisionRefineAttributeSelectView)))
		{
			return null;
		}
		return CreateLeaf493;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf494(Type type)
	{
		if (!(type == typeof(VisionRefineResultView)))
		{
			return null;
		}
		return CreateLeaf494;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf495(Type type)
	{
		if (!(type == typeof(PupuVillageCollectView)))
		{
			return null;
		}
		return CreateLeaf495;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf496(Type type)
	{
		if (!(type == typeof(RoleTagDetailView)))
		{
			return null;
		}
		return CreateLeaf496;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf497(Type type)
	{
		if (!(type == typeof(CollectItemView)))
		{
			return null;
		}
		return CreateLeaf497;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf498(Type type)
	{
		if (!(type == typeof(DarkCoastDeliveryMainView)))
		{
			return null;
		}
		return CreateLeaf498;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf499(Type type)
	{
		if (!(type == typeof(DarkCoastDeliveryLevelUpView)))
		{
			return null;
		}
		return CreateLeaf499;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf500(Type type)
	{
		if (!(type == typeof(RoleBreakPreviewView)))
		{
			return null;
		}
		return CreateLeaf500;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf501(Type type)
	{
		if (!(type == typeof(TowerDefensePhantomView)))
		{
			return null;
		}
		return CreateLeaf501;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf502(Type type)
	{
		if (!(type == typeof(TowerDefenseWaveTipView)))
		{
			return null;
		}
		return CreateLeaf502;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf503(Type type)
	{
		if (!(type == typeof(TowerDefenseStrengthenTipsView)))
		{
			return null;
		}
		return CreateLeaf503;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf504(Type type)
	{
		if (!(type == typeof(TowerDefenseInBattleTips)))
		{
			return null;
		}
		return CreateLeaf504;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf505(Type type)
	{
		if (!(type == typeof(TuningStandView)))
		{
			return null;
		}
		return CreateLeaf505;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf506(Type type)
	{
		if (!(type == typeof(MoonChasingMainView)))
		{
			return null;
		}
		return CreateLeaf506;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf507(Type type)
	{
		if (!(type == typeof(ActivityUnlockTipMoonChasingView)))
		{
			return null;
		}
		return CreateLeaf507;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf508(Type type)
	{
		if (!(type == typeof(MoonChasingUnlockRoleView)))
		{
			return null;
		}
		return CreateLeaf508;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf509(Type type)
	{
		if (!(type == typeof(BuildingTipsInfoView)))
		{
			return null;
		}
		return CreateLeaf509;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf510(Type type)
	{
		if (!(type == typeof(BuildingLevelUpView)))
		{
			return null;
		}
		return CreateLeaf510;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf511(Type type)
	{
		if (!(type == typeof(ScratchTicketMainView)))
		{
			return null;
		}
		return CreateLeaf511;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf512(Type type)
	{
		if (!(type == typeof(BusinessMainView)))
		{
			return null;
		}
		return CreateLeaf512;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf513(Type type)
	{
		if (!(type == typeof(BusinessTipsTravelView)))
		{
			return null;
		}
		return CreateLeaf513;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf514(Type type)
	{
		if (!(type == typeof(BusinessTipsShopView)))
		{
			return null;
		}
		return CreateLeaf514;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf515(Type type)
	{
		if (!(type == typeof(BusinessTipsBurstView)))
		{
			return null;
		}
		return CreateLeaf515;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf516(Type type)
	{
		if (!(type == typeof(BusinessTipsResultView)))
		{
			return null;
		}
		return CreateLeaf516;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf517(Type type)
	{
		if (!(type == typeof(BusinessTipsFinishView)))
		{
			return null;
		}
		return CreateLeaf517;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf518(Type type)
	{
		if (!(type == typeof(BusinessTipsPopularityUpView)))
		{
			return null;
		}
		return CreateLeaf518;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf519(Type type)
	{
		if (!(type == typeof(BusinessHelperView)))
		{
			return null;
		}
		return CreateLeaf519;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf520(Type type)
	{
		if (!(type == typeof(MoonChasingTaskView)))
		{
			return null;
		}
		return CreateLeaf520;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf521(Type type)
	{
		if (!(type == typeof(RewardMainView)))
		{
			return null;
		}
		return CreateLeaf521;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf522(Type type)
	{
		if (!(type == typeof(MoonChasingHandbookView)))
		{
			return null;
		}
		return CreateLeaf522;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf523(Type type)
	{
		if (!(type == typeof(MoonChasingMemoryView)))
		{
			return null;
		}
		return CreateLeaf523;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf524(Type type)
	{
		if (!(type == typeof(MoonChasingMemoryDetailView)))
		{
			return null;
		}
		return CreateLeaf524;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf525(Type type)
	{
		if (!(type == typeof(InstanceDungeonEntranceRootView)))
		{
			return null;
		}
		return CreateLeaf525;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf526(Type type)
	{
		if (!(type == typeof(MowingBuffView)))
		{
			return null;
		}
		return CreateLeaf526;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf527(Type type)
	{
		if (!(type == typeof(MowingRiskBuffTipView)))
		{
			return null;
		}
		return CreateLeaf527;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf528(Type type)
	{
		if (!(type == typeof(MowingBuffNewBuffTipsView)))
		{
			return null;
		}
		return CreateLeaf528;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf529(Type type)
	{
		if (!(type == typeof(BlackCoastActivityMainView)))
		{
			return null;
		}
		return CreateLeaf529;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf530(Type type)
	{
		if (!(type == typeof(BlackCoastActivityTaskView)))
		{
			return null;
		}
		return CreateLeaf530;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf531(Type type)
	{
		if (!(type == typeof(BlackCoastUnlockTipView)))
		{
			return null;
		}
		return CreateLeaf531;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf532(Type type)
	{
		if (!(type == typeof(RoleGrowingMainView)))
		{
			return null;
		}
		return CreateLeaf532;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf533(Type type)
	{
		if (!(type == typeof(RoleGrowingTaskView)))
		{
			return null;
		}
		return CreateLeaf533;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf534(Type type)
	{
		if (!(type == typeof(VersionPreheatQuestDetailView)))
		{
			return null;
		}
		return CreateLeaf534;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf535(Type type)
	{
		if (!(type == typeof(VersionPreheatVoteView)))
		{
			return null;
		}
		return CreateLeaf535;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf536(Type type)
	{
		if (!(type == typeof(Spring25DialogueView)))
		{
			return null;
		}
		return CreateLeaf536;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf537(Type type)
	{
		if (!(type == typeof(Spring25EnvelopeView)))
		{
			return null;
		}
		return CreateLeaf537;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf538(Type type)
	{
		if (!(type == typeof(Spring25InfoView)))
		{
			return null;
		}
		return CreateLeaf538;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf539(Type type)
	{
		if (!(type == typeof(Spring25LetterListView)))
		{
			return null;
		}
		return CreateLeaf539;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf540(Type type)
	{
		if (!(type == typeof(Spring25MainView)))
		{
			return null;
		}
		return CreateLeaf540;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf541(Type type)
	{
		if (!(type == typeof(MapTravelMainView)))
		{
			return null;
		}
		return CreateLeaf541;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf542(Type type)
	{
		if (!(type == typeof(TravelLevelTipsView)))
		{
			return null;
		}
		return CreateLeaf542;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf543(Type type)
	{
		if (!(type == typeof(ExploreMissionView)))
		{
			return null;
		}
		return CreateLeaf543;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf544(Type type)
	{
		if (!(type == typeof(MobileSwitchInputView)))
		{
			return null;
		}
		return CreateLeaf544;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf545(Type type)
	{
		if (!(type == typeof(ActivityRegressStartupView)))
		{
			return null;
		}
		return CreateLeaf545;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf546(Type type)
	{
		if (!(type == typeof(ActivityRegressMainView)))
		{
			return null;
		}
		return CreateLeaf546;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf547(Type type)
	{
		if (!(type == typeof(ActivityRecommendView)))
		{
			return null;
		}
		return CreateLeaf547;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf548(Type type)
	{
		if (!(type == typeof(ActivityRegressQuestionnaireView)))
		{
			return null;
		}
		return CreateLeaf548;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf549(Type type)
	{
		if (!(type == typeof(ActivityRegressTaskMainView)))
		{
			return null;
		}
		return CreateLeaf549;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf550(Type type)
	{
		if (!(type == typeof(DigitalScreenaView)))
		{
			return null;
		}
		return CreateLeaf550;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf551(Type type)
	{
		if (!(type == typeof(DigitalScreenbView)))
		{
			return null;
		}
		return CreateLeaf551;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf552(Type type)
	{
		if (!(type == typeof(WhiteCatWarningFloatTips)))
		{
			return null;
		}
		return CreateLeaf552;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf553(Type type)
	{
		if (!(type == typeof(BlackCatWarningFloatTips)))
		{
			return null;
		}
		return CreateLeaf553;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf554(Type type)
	{
		if (!(type == typeof(BattleLinkView)))
		{
			return null;
		}
		return CreateLeaf554;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf555(Type type)
	{
		if (!(type == typeof(OperationPreferencesView)))
		{
			return null;
		}
		return CreateLeaf555;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf556(Type type)
	{
		if (!(type == typeof(MailBindView)))
		{
			return null;
		}
		return CreateLeaf556;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf557(Type type)
	{
		if (!(type == typeof(SkinRootView)))
		{
			return null;
		}
		return CreateLeaf557;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf558(Type type)
	{
		if (!(type == typeof(LifePointView)))
		{
			return null;
		}
		return CreateLeaf558;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf559(Type type)
	{
		if (!(type == typeof(CheckInteractionView)))
		{
			return null;
		}
		return CreateLeaf559;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf560(Type type)
	{
		if (!(type == typeof(RecommendQualityView)))
		{
			return null;
		}
		return CreateLeaf560;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf561(Type type)
	{
		if (!(type == typeof(MowingTowerMainView)))
		{
			return null;
		}
		return CreateLeaf561;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf562(Type type)
	{
		if (!(type == typeof(MowingTowerBuffView)))
		{
			return null;
		}
		return CreateLeaf562;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf563(Type type)
	{
		if (!(type == typeof(MowingTowerRewardView)))
		{
			return null;
		}
		return CreateLeaf563;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf564(Type type)
	{
		if (!(type == typeof(BigStuffedDollView)))
		{
			return null;
		}
		return CreateLeaf564;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf565(Type type)
	{
		if (!(type == typeof(FlySettlementView)))
		{
			return null;
		}
		return CreateLeaf565;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf566(Type type)
	{
		if (!(type == typeof(SkinObtainView)))
		{
			return null;
		}
		return CreateLeaf566;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf567(Type type)
	{
		if (!(type == typeof(FlySkinObtainView)))
		{
			return null;
		}
		return CreateLeaf567;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf568(Type type)
	{
		if (!(type == typeof(SkinShowView)))
		{
			return null;
		}
		return CreateLeaf568;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf569(Type type)
	{
		if (!(type == typeof(SkinBuyDetailView)))
		{
			return null;
		}
		return CreateLeaf569;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf570(Type type)
	{
		if (!(type == typeof(FlySkinBuyDetailView)))
		{
			return null;
		}
		return CreateLeaf570;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf571(Type type)
	{
		if (!(type == typeof(DockyardView)))
		{
			return null;
		}
		return CreateLeaf571;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf572(Type type)
	{
		if (!(type == typeof(DockyardWareHouseView)))
		{
			return null;
		}
		return CreateLeaf572;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf573(Type type)
	{
		if (!(type == typeof(DockyardShopMainView)))
		{
			return null;
		}
		return CreateLeaf573;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf574(Type type)
	{
		if (!(type == typeof(DockyardInteractView)))
		{
			return null;
		}
		return CreateLeaf574;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf575(Type type)
	{
		if (!(type == typeof(FishingDockView)))
		{
			return null;
		}
		return CreateLeaf575;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf576(Type type)
	{
		if (!(type == typeof(SailingView)))
		{
			return null;
		}
		return CreateLeaf576;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf577(Type type)
	{
		if (!(type == typeof(ShipSkinView)))
		{
			return null;
		}
		return CreateLeaf577;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf578(Type type)
	{
		if (!(type == typeof(FishingQteView)))
		{
			return null;
		}
		return CreateLeaf578;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf579(Type type)
	{
		if (!(type == typeof(FishingQtePauseView)))
		{
			return null;
		}
		return CreateLeaf579;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf580(Type type)
	{
		if (!(type == typeof(FishingQteSuccessView)))
		{
			return null;
		}
		return CreateLeaf580;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf581(Type type)
	{
		if (!(type == typeof(DockyardInteractFinishTipsView)))
		{
			return null;
		}
		return CreateLeaf581;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf582(Type type)
	{
		if (!(type == typeof(FishingTechRootView)))
		{
			return null;
		}
		return CreateLeaf582;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf583(Type type)
	{
		if (!(type == typeof(FishingLevelUpTips)))
		{
			return null;
		}
		return CreateLeaf583;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf584(Type type)
	{
		if (!(type == typeof(FishingWarningTips)))
		{
			return null;
		}
		return CreateLeaf584;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf585(Type type)
	{
		if (!(type == typeof(FishingQuestView)))
		{
			return null;
		}
		return CreateLeaf585;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf586(Type type)
	{
		if (!(type == typeof(FishingHandBookView)))
		{
			return null;
		}
		return CreateLeaf586;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf587(Type type)
	{
		if (!(type == typeof(FishingTimeLimitView)))
		{
			return null;
		}
		return CreateLeaf587;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf588(Type type)
	{
		if (!(type == typeof(FishingHandBookRewardView)))
		{
			return null;
		}
		return CreateLeaf588;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf589(Type type)
	{
		if (!(type == typeof(FishingLoadingView)))
		{
			return null;
		}
		return CreateLeaf589;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf590(Type type)
	{
		if (!(type == typeof(FishingTechLevelUpSuccessEffectView)))
		{
			return null;
		}
		return CreateLeaf590;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf591(Type type)
	{
		if (!(type == typeof(FishingLevelUpView)))
		{
			return null;
		}
		return CreateLeaf591;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf592(Type type)
	{
		if (!(type == typeof(SkipMainQuestWindowView)))
		{
			return null;
		}
		return CreateLeaf592;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf593(Type type)
	{
		if (!(type == typeof(ShipTogetherView)))
		{
			return null;
		}
		return CreateLeaf593;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf594(Type type)
	{
		if (!(type == typeof(HiddenBossWindow)))
		{
			return null;
		}
		return CreateLeaf594;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf595(Type type)
	{
		if (!(type == typeof(ComposeCarryOnView)))
		{
			return null;
		}
		return CreateLeaf595;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf596(Type type)
	{
		if (!(type == typeof(LiuLiDaoLingView)))
		{
			return null;
		}
		return CreateLeaf596;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf597(Type type)
	{
		if (!(type == typeof(GuYingXiongKaiView)))
		{
			return null;
		}
		return CreateLeaf597;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf598(Type type)
	{
		if (!(type == typeof(SolarSpeedResultView)))
		{
			return null;
		}
		return CreateLeaf598;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf599(Type type)
	{
		if (!(type == typeof(SolarSpeedRewardView)))
		{
			return null;
		}
		return CreateLeaf599;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf600(Type type)
	{
		if (!(type == typeof(ShipTowerView)))
		{
			return null;
		}
		return CreateLeaf600;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf601(Type type)
	{
		if (!(type == typeof(RoleTowerActivityView)))
		{
			return null;
		}
		return CreateLeaf601;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf602(Type type)
	{
		if (!(type == typeof(RoleTowerLoadingView)))
		{
			return null;
		}
		return CreateLeaf602;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf603(Type type)
	{
		if (!(type == typeof(RoleTowerPrepareView)))
		{
			return null;
		}
		return CreateLeaf603;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf604(Type type)
	{
		if (!(type == typeof(RoleTowerMonsterDetailView)))
		{
			return null;
		}
		return CreateLeaf604;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf605(Type type)
	{
		if (!(type == typeof(RoleTowerTokenView)))
		{
			return null;
		}
		return CreateLeaf605;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf606(Type type)
	{
		if (!(type == typeof(RoleTowerRankView)))
		{
			return null;
		}
		return CreateLeaf606;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf607(Type type)
	{
		if (!(type == typeof(RoleTowerLevelSelectView)))
		{
			return null;
		}
		return CreateLeaf607;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf608(Type type)
	{
		if (!(type == typeof(RoleTowerRewardView)))
		{
			return null;
		}
		return CreateLeaf608;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf609(Type type)
	{
		if (!(type == typeof(RoleTowerVisionDetailView)))
		{
			return null;
		}
		return CreateLeaf609;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf610(Type type)
	{
		if (!(type == typeof(RoleTowerRolePropertyView)))
		{
			return null;
		}
		return CreateLeaf610;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf611(Type type)
	{
		if (!(type == typeof(RoleTowerMonsterSelectView)))
		{
			return null;
		}
		return CreateLeaf611;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf612(Type type)
	{
		if (!(type == typeof(RoleTowerCountdownView)))
		{
			return null;
		}
		return CreateLeaf612;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf613(Type type)
	{
		if (!(type == typeof(RoleTowerWaveView)))
		{
			return null;
		}
		return CreateLeaf613;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf614(Type type)
	{
		if (!(type == typeof(RoleTowerBossTipsView)))
		{
			return null;
		}
		return CreateLeaf614;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf615(Type type)
	{
		if (!(type == typeof(RoleTowerBuffDetailView)))
		{
			return null;
		}
		return CreateLeaf615;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf616(Type type)
	{
		if (!(type == typeof(RoleTowerPauseView)))
		{
			return null;
		}
		return CreateLeaf616;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf617(Type type)
	{
		if (!(type == typeof(RoleTowerSaveExitConfirmView)))
		{
			return null;
		}
		return CreateLeaf617;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf618(Type type)
	{
		if (!(type == typeof(RoleTowerFloorSettleView)))
		{
			return null;
		}
		return CreateLeaf618;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf619(Type type)
	{
		if (!(type == typeof(RoleTowerStarUpView)))
		{
			return null;
		}
		return CreateLeaf619;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf620(Type type)
	{
		if (!(type == typeof(RoleTowerResultView)))
		{
			return null;
		}
		return CreateLeaf620;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf621(Type type)
	{
		if (!(type == typeof(RoleTowerTimeRecordView)))
		{
			return null;
		}
		return CreateLeaf621;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf622(Type type)
	{
		if (!(type == typeof(RoleTowerExitButtonView)))
		{
			return null;
		}
		return CreateLeaf622;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf623(Type type)
	{
		if (!(type == typeof(ShipTowerBuffView)))
		{
			return null;
		}
		return CreateLeaf623;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf624(Type type)
	{
		if (!(type == typeof(ShipTowerFightFinishView)))
		{
			return null;
		}
		return CreateLeaf624;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf625(Type type)
	{
		if (!(type == typeof(ShipTowerDescView)))
		{
			return null;
		}
		return CreateLeaf625;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf626(Type type)
	{
		if (!(type == typeof(ShipTowerResetView)))
		{
			return null;
		}
		return CreateLeaf626;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf627(Type type)
	{
		if (!(type == typeof(ShipTowerGetBuffView)))
		{
			return null;
		}
		return CreateLeaf627;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf628(Type type)
	{
		if (!(type == typeof(ShipTowerCoverView)))
		{
			return null;
		}
		return CreateLeaf628;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf629(Type type)
	{
		if (!(type == typeof(ShipTowerRewardView)))
		{
			return null;
		}
		return CreateLeaf629;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf630(Type type)
	{
		if (!(type == typeof(ShipTowerPassBuffShowView)))
		{
			return null;
		}
		return CreateLeaf630;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf631(Type type)
	{
		if (!(type == typeof(ShipTowerTeamRecommendView)))
		{
			return null;
		}
		return CreateLeaf631;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf632(Type type)
	{
		if (!(type == typeof(ShipTowerMonsterDescView)))
		{
			return null;
		}
		return CreateLeaf632;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf633(Type type)
	{
		if (!(type == typeof(ShipTowerRecordView)))
		{
			return null;
		}
		return CreateLeaf633;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf634(Type type)
	{
		if (!(type == typeof(ShipTowerReviewView)))
		{
			return null;
		}
		return CreateLeaf634;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf635(Type type)
	{
		if (!(type == typeof(ShipTowerCountDownView)))
		{
			return null;
		}
		return CreateLeaf635;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf636(Type type)
	{
		if (!(type == typeof(ShipTowerShowBuffView)))
		{
			return null;
		}
		return CreateLeaf636;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf637(Type type)
	{
		if (!(type == typeof(ShipTowerLoadingView)))
		{
			return null;
		}
		return CreateLeaf637;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf638(Type type)
	{
		if (!(type == typeof(ShipTowerWelcomeView)))
		{
			return null;
		}
		return CreateLeaf638;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf639(Type type)
	{
		if (!(type == typeof(ShipTowerLevelInfoView)))
		{
			return null;
		}
		return CreateLeaf639;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf640(Type type)
	{
		if (!(type == typeof(GravityFlipView)))
		{
			return null;
		}
		return CreateLeaf640;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf641(Type type)
	{
		if (!(type == typeof(RacingBetsMainView)))
		{
			return null;
		}
		return CreateLeaf641;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf642(Type type)
	{
		if (!(type == typeof(RacingBetsRewardView)))
		{
			return null;
		}
		return CreateLeaf642;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf643(Type type)
	{
		if (!(type == typeof(RacingBetsBettingView)))
		{
			return null;
		}
		return CreateLeaf643;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf644(Type type)
	{
		if (!(type == typeof(RacingBetsMatchTableView)))
		{
			return null;
		}
		return CreateLeaf644;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf645(Type type)
	{
		if (!(type == typeof(RacingBetsGamePlayView)))
		{
			return null;
		}
		return CreateLeaf645;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf646(Type type)
	{
		if (!(type == typeof(RacingBetsGamePlayPreviewView)))
		{
			return null;
		}
		return CreateLeaf646;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf647(Type type)
	{
		if (!(type == typeof(RacingBetsHistoryView)))
		{
			return null;
		}
		return CreateLeaf647;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf648(Type type)
	{
		if (!(type == typeof(RacingBetsRankView)))
		{
			return null;
		}
		return CreateLeaf648;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf649(Type type)
	{
		if (!(type == typeof(RacingBetsDangoSkillView)))
		{
			return null;
		}
		return CreateLeaf649;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf650(Type type)
	{
		if (!(type == typeof(RacingBetsActivityRewardView)))
		{
			return null;
		}
		return CreateLeaf650;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf651(Type type)
	{
		if (!(type == typeof(RacingBetsDungeonBeginTip)))
		{
			return null;
		}
		return CreateLeaf651;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf652(Type type)
	{
		if (!(type == typeof(RacingBetsDangoSkillTip)))
		{
			return null;
		}
		return CreateLeaf652;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf653(Type type)
	{
		if (!(type == typeof(RacingBetsDangoFrameTipView)))
		{
			return null;
		}
		return CreateLeaf653;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf654(Type type)
	{
		if (!(type == typeof(RacingBetsDungeonResultView)))
		{
			return null;
		}
		return CreateLeaf654;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf655(Type type)
	{
		if (!(type == typeof(RacingBetsDangoActivityOpenTips)))
		{
			return null;
		}
		return CreateLeaf655;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf656(Type type)
	{
		if (!(type == typeof(DangoMonopolyMainView)))
		{
			return null;
		}
		return CreateLeaf656;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf657(Type type)
	{
		if (!(type == typeof(DangoMonopolyTaskView)))
		{
			return null;
		}
		return CreateLeaf657;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf658(Type type)
	{
		if (!(type == typeof(DangoMonopolyRoundShowView)))
		{
			return null;
		}
		return CreateLeaf658;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf659(Type type)
	{
		if (!(type == typeof(DangoMonopolyResultView)))
		{
			return null;
		}
		return CreateLeaf659;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf660(Type type)
	{
		if (!(type == typeof(DangoMonopolyBuffActiveView)))
		{
			return null;
		}
		return CreateLeaf660;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf661(Type type)
	{
		if (!(type == typeof(DangoMonopolyRoundBuffShowView)))
		{
			return null;
		}
		return CreateLeaf661;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf662(Type type)
	{
		if (!(type == typeof(DangoMonopolyTipsView)))
		{
			return null;
		}
		return CreateLeaf662;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf663(Type type)
	{
		if (!(type == typeof(DangoMonopolyRollDiceView)))
		{
			return null;
		}
		return CreateLeaf663;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf664(Type type)
	{
		if (!(type == typeof(DangoMonopolyTransitionView)))
		{
			return null;
		}
		return CreateLeaf664;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf665(Type type)
	{
		if (!(type == typeof(BabelTowerMainView)))
		{
			return null;
		}
		return CreateLeaf665;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf666(Type type)
	{
		if (!(type == typeof(BabelTowerNormalLevelChoseView)))
		{
			return null;
		}
		return CreateLeaf666;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf667(Type type)
	{
		if (!(type == typeof(BabelTowerHardLevelChoseView)))
		{
			return null;
		}
		return CreateLeaf667;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf668(Type type)
	{
		if (!(type == typeof(BabelTowerDeTermSelectView)))
		{
			return null;
		}
		return CreateLeaf668;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf669(Type type)
	{
		if (!(type == typeof(BabelTowerLevelInfoView)))
		{
			return null;
		}
		return CreateLeaf669;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf670(Type type)
	{
		if (!(type == typeof(BabelTowerBuffSelectView)))
		{
			return null;
		}
		return CreateLeaf670;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf671(Type type)
	{
		if (!(type == typeof(BabelTowerQuestView)))
		{
			return null;
		}
		return CreateLeaf671;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf672(Type type)
	{
		if (!(type == typeof(BabelTowerItemInfoView)))
		{
			return null;
		}
		return CreateLeaf672;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf673(Type type)
	{
		if (!(type == typeof(BabelTowerResetView)))
		{
			return null;
		}
		return CreateLeaf673;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf674(Type type)
	{
		if (!(type == typeof(BabelTowerBuffView)))
		{
			return null;
		}
		return CreateLeaf674;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf675(Type type)
	{
		if (!(type == typeof(BabelTowerSettlementView)))
		{
			return null;
		}
		return CreateLeaf675;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf676(Type type)
	{
		if (!(type == typeof(BabelTowerReviveView)))
		{
			return null;
		}
		return CreateLeaf676;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf677(Type type)
	{
		if (!(type == typeof(BabelTowerNewLevelTipsView)))
		{
			return null;
		}
		return CreateLeaf677;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf678(Type type)
	{
		if (!(type == typeof(BabelTowerHardLevelInfoView)))
		{
			return null;
		}
		return CreateLeaf678;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf679(Type type)
	{
		if (!(type == typeof(BabelTowerDeTermSelectViewNew)))
		{
			return null;
		}
		return CreateLeaf679;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf680(Type type)
	{
		if (!(type == typeof(BabelTowerHardLevelInfoViewNew)))
		{
			return null;
		}
		return CreateLeaf680;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf681(Type type)
	{
		if (!(type == typeof(BabelTowerRankView)))
		{
			return null;
		}
		return CreateLeaf681;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf682(Type type)
	{
		if (!(type == typeof(TowerDefenseRankView)))
		{
			return null;
		}
		return CreateLeaf682;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf683(Type type)
	{
		if (!(type == typeof(TowerDefenseRankViewV2)))
		{
			return null;
		}
		return CreateLeaf683;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf684(Type type)
	{
		if (!(type == typeof(TowerDefenseRewardView)))
		{
			return null;
		}
		return CreateLeaf684;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf685(Type type)
	{
		if (!(type == typeof(TowerDefenseSettleView)))
		{
			return null;
		}
		return CreateLeaf685;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf686(Type type)
	{
		if (!(type == typeof(TowerDefensePopupView)))
		{
			return null;
		}
		return CreateLeaf686;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf687(Type type)
	{
		if (!(type == typeof(NetworkDetectionView)))
		{
			return null;
		}
		return CreateLeaf687;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf688(Type type)
	{
		if (!(type == typeof(NetworkDetectionSelectServerView)))
		{
			return null;
		}
		return CreateLeaf688;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf689(Type type)
	{
		if (!(type == typeof(PlayerTitleInfoTip)))
		{
			return null;
		}
		return CreateLeaf689;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf690(Type type)
	{
		if (!(type == typeof(BasicGraphicSettingView)))
		{
			return null;
		}
		return CreateLeaf690;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf691(Type type)
	{
		if (!(type == typeof(PreDownloadView)))
		{
			return null;
		}
		return CreateLeaf691;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf692(Type type)
	{
		if (!(type == typeof(AvignonActivityMainView)))
		{
			return null;
		}
		return CreateLeaf692;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf693(Type type)
	{
		if (!(type == typeof(AvignonStageTaskView)))
		{
			return null;
		}
		return CreateLeaf693;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf694(Type type)
	{
		if (!(type == typeof(AvignonUnlockTipView)))
		{
			return null;
		}
		return CreateLeaf694;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf695(Type type)
	{
		if (!(type == typeof(DangoAbyssInsSelectView)))
		{
			return null;
		}
		return CreateLeaf695;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf696(Type type)
	{
		if (!(type == typeof(DangoAbyssEntranceView)))
		{
			return null;
		}
		return CreateLeaf696;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf697(Type type)
	{
		if (!(type == typeof(DangoAbyssRootView)))
		{
			return null;
		}
		return CreateLeaf697;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf698(Type type)
	{
		if (!(type == typeof(DangoAbyssLevelUpView)))
		{
			return null;
		}
		return CreateLeaf698;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf699(Type type)
	{
		if (!(type == typeof(DangoAbyssPluginEquipView)))
		{
			return null;
		}
		return CreateLeaf699;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf700(Type type)
	{
		if (!(type == typeof(DangoAbyssSelectDangoView)))
		{
			return null;
		}
		return CreateLeaf700;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf701(Type type)
	{
		if (!(type == typeof(DangoAbyssPluginRecoveryView)))
		{
			return null;
		}
		return CreateLeaf701;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf702(Type type)
	{
		if (!(type == typeof(DangoAbyssPluginRecoveryResultView)))
		{
			return null;
		}
		return CreateLeaf702;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf703(Type type)
	{
		if (!(type == typeof(DangoAbyssRankView)))
		{
			return null;
		}
		return CreateLeaf703;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf704(Type type)
	{
		if (!(type == typeof(DangoAbyssWorldView)))
		{
			return null;
		}
		return CreateLeaf704;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf705(Type type)
	{
		if (!(type == typeof(DangoAbyssWorldLoadingView)))
		{
			return null;
		}
		return CreateLeaf705;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf706(Type type)
	{
		if (!(type == typeof(DangoAbyssInfoView)))
		{
			return null;
		}
		return CreateLeaf706;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf707(Type type)
	{
		if (!(type == typeof(DangoAbyssTimeLimitRewardView)))
		{
			return null;
		}
		return CreateLeaf707;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf708(Type type)
	{
		if (!(type == typeof(DangoAbyssCommonRewardView)))
		{
			return null;
		}
		return CreateLeaf708;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf709(Type type)
	{
		if (!(type == typeof(DangoAbyssShopView)))
		{
			return null;
		}
		return CreateLeaf709;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf710(Type type)
	{
		if (!(type == typeof(DangoAbyssGetDangoView)))
		{
			return null;
		}
		return CreateLeaf710;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf711(Type type)
	{
		if (!(type == typeof(DangoAbyssActivityOpen)))
		{
			return null;
		}
		return CreateLeaf711;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf712(Type type)
	{
		if (!(type == typeof(DangoAbyssNpcTips)))
		{
			return null;
		}
		return CreateLeaf712;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf713(Type type)
	{
		if (!(type == typeof(RogueBattleSummaryView)))
		{
			return null;
		}
		return CreateLeaf713;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf714(Type type)
	{
		if (!(type == typeof(RogueBattleMapSummaryView)))
		{
			return null;
		}
		return CreateLeaf714;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf715(Type type)
	{
		if (!(type == typeof(MapRogueMainView)))
		{
			return null;
		}
		return CreateLeaf715;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf716(Type type)
	{
		if (!(type == typeof(RogueTokenIllustratedView)))
		{
			return null;
		}
		return CreateLeaf716;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf717(Type type)
	{
		if (!(type == typeof(RogueIllustratedEventView)))
		{
			return null;
		}
		return CreateLeaf717;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf718(Type type)
	{
		if (!(type == typeof(RogueIllustratedView)))
		{
			return null;
		}
		return CreateLeaf718;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf719(Type type)
	{
		if (!(type == typeof(RogueTaskView)))
		{
			return null;
		}
		return CreateLeaf719;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf720(Type type)
	{
		if (!(type == typeof(RogueDungeonEntryView)))
		{
			return null;
		}
		return CreateLeaf720;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf721(Type type)
	{
		if (!(type == typeof(RogueSeasonEntranceView)))
		{
			return null;
		}
		return CreateLeaf721;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf722(Type type)
	{
		if (!(type == typeof(RogueResSkillView)))
		{
			return null;
		}
		return CreateLeaf722;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf723(Type type)
	{
		if (!(type == typeof(RogueResSkillOverView)))
		{
			return null;
		}
		return CreateLeaf723;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf724(Type type)
	{
		if (!(type == typeof(MapRogueGridTakeView)))
		{
			return null;
		}
		return CreateLeaf724;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf725(Type type)
	{
		if (!(type == typeof(MapRogueGridEventView)))
		{
			return null;
		}
		return CreateLeaf725;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf726(Type type)
	{
		if (!(type == typeof(RogueResEndingView)))
		{
			return null;
		}
		return CreateLeaf726;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf727(Type type)
	{
		if (!(type == typeof(RogueResEndingSubView)))
		{
			return null;
		}
		return CreateLeaf727;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf728(Type type)
	{
		if (!(type == typeof(MapRogueRewardView)))
		{
			return null;
		}
		return CreateLeaf728;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf729(Type type)
	{
		if (!(type == typeof(MapRogueCommonTipsView)))
		{
			return null;
		}
		return CreateLeaf729;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf730(Type type)
	{
		if (!(type == typeof(MapRogueFloatTipsView)))
		{
			return null;
		}
		return CreateLeaf730;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf731(Type type)
	{
		if (!(type == typeof(MapRogueExploreEndView)))
		{
			return null;
		}
		return CreateLeaf731;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf732(Type type)
	{
		if (!(type == typeof(MapRogueExploreView)))
		{
			return null;
		}
		return CreateLeaf732;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf733(Type type)
	{
		if (!(type == typeof(RogueResTrialView)))
		{
			return null;
		}
		return CreateLeaf733;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf734(Type type)
	{
		if (!(type == typeof(RogueResOpenTips)))
		{
			return null;
		}
		return CreateLeaf734;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf735(Type type)
	{
		if (!(type == typeof(RogueBattleTeamRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf735;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf736(Type type)
	{
		if (!(type == typeof(CiacconaGalView)))
		{
			return null;
		}
		return CreateLeaf736;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf737(Type type)
	{
		if (!(type == typeof(CiacconaGalChapterView)))
		{
			return null;
		}
		return CreateLeaf737;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf738(Type type)
	{
		if (!(type == typeof(CiacconaGalEndingView)))
		{
			return null;
		}
		return CreateLeaf738;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf739(Type type)
	{
		if (!(type == typeof(CiacconaGalChapterEntryView)))
		{
			return null;
		}
		return CreateLeaf739;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf740(Type type)
	{
		if (!(type == typeof(CiacconaActivityRewardView)))
		{
			return null;
		}
		return CreateLeaf740;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf741(Type type)
	{
		if (!(type == typeof(CiacconaGalEndingDetailView)))
		{
			return null;
		}
		return CreateLeaf741;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf742(Type type)
	{
		if (!(type == typeof(TermExplanationView)))
		{
			return null;
		}
		return CreateLeaf742;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf743(Type type)
	{
		if (!(type == typeof(CumulativeShopTaskView)))
		{
			return null;
		}
		return CreateLeaf743;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf744(Type type)
	{
		if (!(type == typeof(BirthdayRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf744;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf745(Type type)
	{
		if (!(type == typeof(BirthdaySelectConfirmView)))
		{
			return null;
		}
		return CreateLeaf745;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf746(Type type)
	{
		if (!(type == typeof(BirthdayLetterView)))
		{
			return null;
		}
		return CreateLeaf746;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf747(Type type)
	{
		if (!(type == typeof(RailSlideView)))
		{
			return null;
		}
		return CreateLeaf747;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf748(Type type)
	{
		if (!(type == typeof(MotorcycleRailMoveView)))
		{
			return null;
		}
		return CreateLeaf748;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf749(Type type)
	{
		if (!(type == typeof(ResDownLoadView)))
		{
			return null;
		}
		return CreateLeaf749;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf750(Type type)
	{
		if (!(type == typeof(ResDownLoadMeOutOfMemoryView)))
		{
			return null;
		}
		return CreateLeaf750;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf751(Type type)
	{
		if (!(type == typeof(ResDownLoadLoadingView)))
		{
			return null;
		}
		return CreateLeaf751;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf752(Type type)
	{
		if (!(type == typeof(PhantomArenaBattleView)))
		{
			return null;
		}
		return CreateLeaf752;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf753(Type type)
	{
		if (!(type == typeof(PhantomArenaChangeCardView)))
		{
			return null;
		}
		return CreateLeaf753;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf754(Type type)
	{
		if (!(type == typeof(PhantomArenaBattleLoading)))
		{
			return null;
		}
		return CreateLeaf754;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf755(Type type)
	{
		if (!(type == typeof(PhantomArenaBattleDetailsView)))
		{
			return null;
		}
		return CreateLeaf755;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf756(Type type)
	{
		if (!(type == typeof(PhantomArenaBattleVsView)))
		{
			return null;
		}
		return CreateLeaf756;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf757(Type type)
	{
		if (!(type == typeof(PhantomArenaCoreCardView)))
		{
			return null;
		}
		return CreateLeaf757;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf758(Type type)
	{
		if (!(type == typeof(PhantomArenaStartView)))
		{
			return null;
		}
		return CreateLeaf758;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf759(Type type)
	{
		if (!(type == typeof(DeckBuilderCardInfoView)))
		{
			return null;
		}
		return CreateLeaf759;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf760(Type type)
	{
		if (!(type == typeof(PhantomArenaMainView)))
		{
			return null;
		}
		return CreateLeaf760;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf761(Type type)
	{
		if (!(type == typeof(DeckBuilderCardDeleteView)))
		{
			return null;
		}
		return CreateLeaf761;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf762(Type type)
	{
		if (!(type == typeof(PhantomArenaCardsRewardView)))
		{
			return null;
		}
		return CreateLeaf762;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf763(Type type)
	{
		if (!(type == typeof(PhantomArenaCardOutlookRewardView)))
		{
			return null;
		}
		return CreateLeaf763;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf764(Type type)
	{
		if (!(type == typeof(PhantomArenaEntranceView)))
		{
			return null;
		}
		return CreateLeaf764;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf765(Type type)
	{
		if (!(type == typeof(PhantomArenaMatchView)))
		{
			return null;
		}
		return CreateLeaf765;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf766(Type type)
	{
		if (!(type == typeof(CollectCardDetailView)))
		{
			return null;
		}
		return CreateLeaf766;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf767(Type type)
	{
		if (!(type == typeof(PhantomArenaCollectView)))
		{
			return null;
		}
		return CreateLeaf767;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf768(Type type)
	{
		if (!(type == typeof(PhantomArenaBattleResultView)))
		{
			return null;
		}
		return CreateLeaf768;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf769(Type type)
	{
		if (!(type == typeof(PhantomArenaMasterInfoView)))
		{
			return null;
		}
		return CreateLeaf769;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf770(Type type)
	{
		if (!(type == typeof(PhantomArenaRoleCutInView)))
		{
			return null;
		}
		return CreateLeaf770;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf771(Type type)
	{
		if (!(type == typeof(PhantomArenaEntranceShopMainView)))
		{
			return null;
		}
		return CreateLeaf771;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf772(Type type)
	{
		if (!(type == typeof(DeckRenameInputView)))
		{
			return null;
		}
		return CreateLeaf772;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf773(Type type)
	{
		if (!(type == typeof(DeckBuilderQuicklyBuildView)))
		{
			return null;
		}
		return CreateLeaf773;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf774(Type type)
	{
		if (!(type == typeof(PhantomArenaDeckDetailView)))
		{
			return null;
		}
		return CreateLeaf774;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf775(Type type)
	{
		if (!(type == typeof(PhantomArenaCardBattleLoadingView)))
		{
			return null;
		}
		return CreateLeaf775;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf776(Type type)
	{
		if (!(type == typeof(PhantomArenaBattleFloatTips)))
		{
			return null;
		}
		return CreateLeaf776;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf777(Type type)
	{
		if (!(type == typeof(PhantomArenaRoleUnlockView)))
		{
			return null;
		}
		return CreateLeaf777;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf778(Type type)
	{
		if (!(type == typeof(PhantomArenaBadgeUnlockView)))
		{
			return null;
		}
		return CreateLeaf778;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf779(Type type)
	{
		if (!(type == typeof(PhantomArenaBattleDamageView)))
		{
			return null;
		}
		return CreateLeaf779;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf780(Type type)
	{
		if (!(type == typeof(PhantomArenaActivityOpen)))
		{
			return null;
		}
		return CreateLeaf780;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf781(Type type)
	{
		if (!(type == typeof(PhantomArenaHelpView)))
		{
			return null;
		}
		return CreateLeaf781;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf782(Type type)
	{
		if (!(type == typeof(MoraleIndomitableLevelView)))
		{
			return null;
		}
		return CreateLeaf782;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf783(Type type)
	{
		if (!(type == typeof(MoraleOccupiedSuccessView)))
		{
			return null;
		}
		return CreateLeaf783;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf784(Type type)
	{
		if (!(type == typeof(MoraleLevelDecreaseView)))
		{
			return null;
		}
		return CreateLeaf784;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf785(Type type)
	{
		if (!(type == typeof(MoraleAreaSumView)))
		{
			return null;
		}
		return CreateLeaf785;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf786(Type type)
	{
		if (!(type == typeof(MoraleAreaInfoView)))
		{
			return null;
		}
		return CreateLeaf786;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf787(Type type)
	{
		if (!(type == typeof(MoraleBuffView)))
		{
			return null;
		}
		return CreateLeaf787;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf788(Type type)
	{
		if (!(type == typeof(MoraleBuffAddTips)))
		{
			return null;
		}
		return CreateLeaf788;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf789(Type type)
	{
		if (!(type == typeof(MoraleBuffActiveTips)))
		{
			return null;
		}
		return CreateLeaf789;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf790(Type type)
	{
		if (!(type == typeof(MoraleAreaBuffActiveTips)))
		{
			return null;
		}
		return CreateLeaf790;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf791(Type type)
	{
		if (!(type == typeof(MoraleAreaProgressTips)))
		{
			return null;
		}
		return CreateLeaf791;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf792(Type type)
	{
		if (!(type == typeof(MoralePrompt)))
		{
			return null;
		}
		return CreateLeaf792;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf793(Type type)
	{
		if (!(type == typeof(TrapDefenseBdSumView)))
		{
			return null;
		}
		return CreateLeaf793;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf794(Type type)
	{
		if (!(type == typeof(TrapDefenseBdQualityView)))
		{
			return null;
		}
		return CreateLeaf794;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf795(Type type)
	{
		if (!(type == typeof(TrapDefenseBdBuffSelectView)))
		{
			return null;
		}
		return CreateLeaf795;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf796(Type type)
	{
		if (!(type == typeof(TrapDefenseBdBuffGetView)))
		{
			return null;
		}
		return CreateLeaf796;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf797(Type type)
	{
		if (!(type == typeof(TrapDefenseBdBuffStrengthenView)))
		{
			return null;
		}
		return CreateLeaf797;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf798(Type type)
	{
		if (!(type == typeof(TrapDefenseRoundTips)))
		{
			return null;
		}
		return CreateLeaf798;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf799(Type type)
	{
		if (!(type == typeof(TrapDefenseEventShopOpenTips)))
		{
			return null;
		}
		return CreateLeaf799;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf800(Type type)
	{
		if (!(type == typeof(TrapDefenseEventTerrainChangeTips)))
		{
			return null;
		}
		return CreateLeaf800;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf801(Type type)
	{
		if (!(type == typeof(TrapDefenseRewardView)))
		{
			return null;
		}
		return CreateLeaf801;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf802(Type type)
	{
		if (!(type == typeof(TrapDefenseBuildingDevelopMainView)))
		{
			return null;
		}
		return CreateLeaf802;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf803(Type type)
	{
		if (!(type == typeof(TrapDefenseBuildingDevelopPreviewView)))
		{
			return null;
		}
		return CreateLeaf803;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf804(Type type)
	{
		if (!(type == typeof(TrapDefenseBuildingDevelopBranchSelectView)))
		{
			return null;
		}
		return CreateLeaf804;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf805(Type type)
	{
		if (!(type == typeof(TrapDefensePauseView)))
		{
			return null;
		}
		return CreateLeaf805;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf806(Type type)
	{
		if (!(type == typeof(TrapDefenseCountDownTips)))
		{
			return null;
		}
		return CreateLeaf806;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf807(Type type)
	{
		if (!(type == typeof(TrapDefenseResultView)))
		{
			return null;
		}
		return CreateLeaf807;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf808(Type type)
	{
		if (!(type == typeof(TrapDefenseBuildingMachineInfoView)))
		{
			return null;
		}
		return CreateLeaf808;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf809(Type type)
	{
		if (!(type == typeof(TrapDefenseBuildingGangsInfoView)))
		{
			return null;
		}
		return CreateLeaf809;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf810(Type type)
	{
		if (!(type == typeof(TrapDefenseMonsterView)))
		{
			return null;
		}
		return CreateLeaf810;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf811(Type type)
	{
		if (!(type == typeof(TrapDefenseTalentTreeView)))
		{
			return null;
		}
		return CreateLeaf811;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf812(Type type)
	{
		if (!(type == typeof(TrapDefenseMainView)))
		{
			return null;
		}
		return CreateLeaf812;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf813(Type type)
	{
		if (!(type == typeof(TrapDefenseFixedRewardView)))
		{
			return null;
		}
		return CreateLeaf813;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf814(Type type)
	{
		if (!(type == typeof(TrapDefenseMainLevelView)))
		{
			return null;
		}
		return CreateLeaf814;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf815(Type type)
	{
		if (!(type == typeof(TrapDefenseRougeLevelView)))
		{
			return null;
		}
		return CreateLeaf815;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf816(Type type)
	{
		if (!(type == typeof(TrapDefenseMapView)))
		{
			return null;
		}
		return CreateLeaf816;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf817(Type type)
	{
		if (!(type == typeof(TrapDefenseShopView)))
		{
			return null;
		}
		return CreateLeaf817;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf818(Type type)
	{
		if (!(type == typeof(ShowerInviteView)))
		{
			return null;
		}
		return CreateLeaf818;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf819(Type type)
	{
		if (!(type == typeof(ShowerMainView)))
		{
			return null;
		}
		return CreateLeaf819;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf820(Type type)
	{
		if (!(type == typeof(QuestReviewMainView)))
		{
			return null;
		}
		return CreateLeaf820;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf821(Type type)
	{
		if (!(type == typeof(QuestReviewDetailView)))
		{
			return null;
		}
		return CreateLeaf821;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf822(Type type)
	{
		if (!(type == typeof(QuestReviewTipsView)))
		{
			return null;
		}
		return CreateLeaf822;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf823(Type type)
	{
		if (!(type == typeof(FilterSettingView)))
		{
			return null;
		}
		return CreateLeaf823;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf824(Type type)
	{
		if (!(type == typeof(BeginnerCarnivalMainView)))
		{
			return null;
		}
		return CreateLeaf824;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf825(Type type)
	{
		if (!(type == typeof(BeginnerCarnivalRoleTaskView)))
		{
			return null;
		}
		return CreateLeaf825;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf826(Type type)
	{
		if (!(type == typeof(BeginnerCarnivalTaskView)))
		{
			return null;
		}
		return CreateLeaf826;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf827(Type type)
	{
		if (!(type == typeof(BeginnerCarnivalChoseRoleView)))
		{
			return null;
		}
		return CreateLeaf827;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf828(Type type)
	{
		if (!(type == typeof(SevenHillsUnlockTipView)))
		{
			return null;
		}
		return CreateLeaf828;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf829(Type type)
	{
		if (!(type == typeof(SevenHillsMainView)))
		{
			return null;
		}
		return CreateLeaf829;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf830(Type type)
	{
		if (!(type == typeof(SevenHillsStageTaskView)))
		{
			return null;
		}
		return CreateLeaf830;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf831(Type type)
	{
		if (!(type == typeof(FloroRanchMainView)))
		{
			return null;
		}
		return CreateLeaf831;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf832(Type type)
	{
		if (!(type == typeof(FloroRanchCardSelectView)))
		{
			return null;
		}
		return CreateLeaf832;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf833(Type type)
	{
		if (!(type == typeof(FloroRanchCardGroupSelectView)))
		{
			return null;
		}
		return CreateLeaf833;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf834(Type type)
	{
		if (!(type == typeof(FloroRanchPhaseTargetView)))
		{
			return null;
		}
		return CreateLeaf834;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf835(Type type)
	{
		if (!(type == typeof(FloroRanchPhaseSettleView)))
		{
			return null;
		}
		return CreateLeaf835;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf836(Type type)
	{
		if (!(type == typeof(FloroRanchCommonTipsView)))
		{
			return null;
		}
		return CreateLeaf836;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf837(Type type)
	{
		if (!(type == typeof(FloroRanchDungeonSelectView)))
		{
			return null;
		}
		return CreateLeaf837;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf838(Type type)
	{
		if (!(type == typeof(FloroRanchGamePlayExplainView)))
		{
			return null;
		}
		return CreateLeaf838;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf839(Type type)
	{
		if (!(type == typeof(FloroRanchGamePlayView)))
		{
			return null;
		}
		return CreateLeaf839;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf840(Type type)
	{
		if (!(type == typeof(FloroRanchDungeonFailSettleView)))
		{
			return null;
		}
		return CreateLeaf840;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf841(Type type)
	{
		if (!(type == typeof(FloroRanchDungeonSuccessSettleView)))
		{
			return null;
		}
		return CreateLeaf841;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf842(Type type)
	{
		if (!(type == typeof(FloroRanchDungeonEndlessSettleView)))
		{
			return null;
		}
		return CreateLeaf842;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf843(Type type)
	{
		if (!(type == typeof(FloroRanchHandBookView)))
		{
			return null;
		}
		return CreateLeaf843;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf844(Type type)
	{
		if (!(type == typeof(FloroRanchLimitRewardView)))
		{
			return null;
		}
		return CreateLeaf844;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf845(Type type)
	{
		if (!(type == typeof(FloroRanchPermanentRewardView)))
		{
			return null;
		}
		return CreateLeaf845;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf846(Type type)
	{
		if (!(type == typeof(FloroRanchRaceSelectView)))
		{
			return null;
		}
		return CreateLeaf846;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf847(Type type)
	{
		if (!(type == typeof(FloroRanchRandomEventView)))
		{
			return null;
		}
		return CreateLeaf847;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf848(Type type)
	{
		if (!(type == typeof(FloroRanchShopView)))
		{
			return null;
		}
		return CreateLeaf848;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf849(Type type)
	{
		if (!(type == typeof(FloroRanchShopTipView)))
		{
			return null;
		}
		return CreateLeaf849;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf850(Type type)
	{
		if (!(type == typeof(FloroRanchSkillView)))
		{
			return null;
		}
		return CreateLeaf850;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf851(Type type)
	{
		if (!(type == typeof(FloroRanchTechnologyView)))
		{
			return null;
		}
		return CreateLeaf851;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf852(Type type)
	{
		if (!(type == typeof(FloroRanchIncomeDetailView)))
		{
			return null;
		}
		return CreateLeaf852;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf853(Type type)
	{
		if (!(type == typeof(FloroRanchConfirmBoxView)))
		{
			return null;
		}
		return CreateLeaf853;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf854(Type type)
	{
		if (!(type == typeof(FloroRanchPauseView)))
		{
			return null;
		}
		return CreateLeaf854;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf855(Type type)
	{
		if (!(type == typeof(FloroRanchSkillTipView)))
		{
			return null;
		}
		return CreateLeaf855;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf856(Type type)
	{
		if (!(type == typeof(FloroRanchHelpView)))
		{
			return null;
		}
		return CreateLeaf856;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf857(Type type)
	{
		if (!(type == typeof(FloroRanchComicView)))
		{
			return null;
		}
		return CreateLeaf857;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf858(Type type)
	{
		if (!(type == typeof(FloroRanchUnlockTipView)))
		{
			return null;
		}
		return CreateLeaf858;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf859(Type type)
	{
		if (!(type == typeof(FloroRanchWeeklyMainView)))
		{
			return null;
		}
		return CreateLeaf859;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf860(Type type)
	{
		if (!(type == typeof(FloroRanchRecommendTipView)))
		{
			return null;
		}
		return CreateLeaf860;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf861(Type type)
	{
		if (!(type == typeof(KingShipMainView)))
		{
			return null;
		}
		return CreateLeaf861;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf862(Type type)
	{
		if (!(type == typeof(KingShipResultView)))
		{
			return null;
		}
		return CreateLeaf862;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf863(Type type)
	{
		if (!(type == typeof(KingShipLoadingView)))
		{
			return null;
		}
		return CreateLeaf863;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf864(Type type)
	{
		if (!(type == typeof(KingShipPlotView)))
		{
			return null;
		}
		return CreateLeaf864;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf865(Type type)
	{
		if (!(type == typeof(KingShipFailView)))
		{
			return null;
		}
		return CreateLeaf865;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf866(Type type)
	{
		if (!(type == typeof(LifePointDrawEntranceView)))
		{
			return null;
		}
		return CreateLeaf866;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf867(Type type)
	{
		if (!(type == typeof(LifePointDrawDetailView)))
		{
			return null;
		}
		return CreateLeaf867;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf868(Type type)
	{
		if (!(type == typeof(GenericPromptFloatTipsBase)))
		{
			return null;
		}
		return CreateLeaf868;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf869(Type type)
	{
		if (!(type == typeof(CommonGameMainView)))
		{
			return null;
		}
		return CreateLeaf869;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf870(Type type)
	{
		if (!(type == typeof(GreatSwordLevelSelectView)))
		{
			return null;
		}
		return CreateLeaf870;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf871(Type type)
	{
		if (!(type == typeof(GreatSwordCountDownView)))
		{
			return null;
		}
		return CreateLeaf871;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf872(Type type)
	{
		if (!(type == typeof(GreatSwordOpenTipsView)))
		{
			return null;
		}
		return CreateLeaf872;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf873(Type type)
	{
		if (!(type == typeof(AstrologyItemInspectView)))
		{
			return null;
		}
		return CreateLeaf873;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf874(Type type)
	{
		if (!(type == typeof(SeekTraceView)))
		{
			return null;
		}
		return CreateLeaf874;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf875(Type type)
	{
		if (!(type == typeof(SeekTraceStartView)))
		{
			return null;
		}
		return CreateLeaf875;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf876(Type type)
	{
		if (!(type == typeof(AnchorGameplayView)))
		{
			return null;
		}
		return CreateLeaf876;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf877(Type type)
	{
		if (!(type == typeof(Theme26UnlockTipView)))
		{
			return null;
		}
		return CreateLeaf877;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf878(Type type)
	{
		if (!(type == typeof(Theme26MainView)))
		{
			return null;
		}
		return CreateLeaf878;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf879(Type type)
	{
		if (!(type == typeof(Theme26StageTaskView)))
		{
			return null;
		}
		return CreateLeaf879;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf880(Type type)
	{
		if (!(type == typeof(ActivityFunPlayView)))
		{
			return null;
		}
		return CreateLeaf880;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf881(Type type)
	{
		if (!(type == typeof(LineCrossEntranceView)))
		{
			return null;
		}
		return CreateLeaf881;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf882(Type type)
	{
		if (!(type == typeof(LineCrossDetailView)))
		{
			return null;
		}
		return CreateLeaf882;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf883(Type type)
	{
		if (!(type == typeof(MoonSignInMainView)))
		{
			return null;
		}
		return CreateLeaf883;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf884(Type type)
	{
		if (!(type == typeof(MoonSignInDetailView)))
		{
			return null;
		}
		return CreateLeaf884;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf885(Type type)
	{
		if (!(type == typeof(MoonSignInRewardView)))
		{
			return null;
		}
		return CreateLeaf885;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf886(Type type)
	{
		if (!(type == typeof(RoleDevRootView)))
		{
			return null;
		}
		return CreateLeaf886;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf887(Type type)
	{
		if (!(type == typeof(RoleDevelopRootView)))
		{
			return null;
		}
		return CreateLeaf887;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf888(Type type)
	{
		if (!(type == typeof(RoleDevelopSelectTargetView)))
		{
			return null;
		}
		return CreateLeaf888;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf889(Type type)
	{
		if (!(type == typeof(QuestTreeMainView)))
		{
			return null;
		}
		return CreateLeaf889;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf890(Type type)
	{
		if (!(type == typeof(QuestTreeChapterView)))
		{
			return null;
		}
		return CreateLeaf890;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf891(Type type)
	{
		if (!(type == typeof(QuestTreeNodeDetailView)))
		{
			return null;
		}
		return CreateLeaf891;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf892(Type type)
	{
		if (!(type == typeof(QuestTreeNodeImageView)))
		{
			return null;
		}
		return CreateLeaf892;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf893(Type type)
	{
		if (!(type == typeof(QuestTreeAvailableListView)))
		{
			return null;
		}
		return CreateLeaf893;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf894(Type type)
	{
		if (!(type == typeof(PhantomFilterPopupView)))
		{
			return null;
		}
		return CreateLeaf894;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf895(Type type)
	{
		if (!(type == typeof(PhantomBatchConfirmPopupView)))
		{
			return null;
		}
		return CreateLeaf895;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf896(Type type)
	{
		if (!(type == typeof(PhantomMainPropertyPopupView)))
		{
			return null;
		}
		return CreateLeaf896;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf897(Type type)
	{
		if (!(type == typeof(PhantomSmartDiscardPopupView)))
		{
			return null;
		}
		return CreateLeaf897;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf898(Type type)
	{
		if (!(type == typeof(PhantomStackCountPopupView)))
		{
			return null;
		}
		return CreateLeaf898;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf899(Type type)
	{
		if (!(type == typeof(ProjectorPuzzleView)))
		{
			return null;
		}
		return CreateLeaf899;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf900(Type type)
	{
		if (!(type == typeof(WuWuLogisticsMissionView)))
		{
			return null;
		}
		return CreateLeaf900;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf901(Type type)
	{
		if (!(type == typeof(SlidingBlocksView)))
		{
			return null;
		}
		return CreateLeaf901;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf902(Type type)
	{
		if (!(type == typeof(SlidingBlocksSettlementView)))
		{
			return null;
		}
		return CreateLeaf902;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf903(Type type)
	{
		if (!(type == typeof(SlidingBlocksLoadingView)))
		{
			return null;
		}
		return CreateLeaf903;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf904(Type type)
	{
		if (!(type == typeof(PayRewardView)))
		{
			return null;
		}
		return CreateLeaf904;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf905(Type type)
	{
		if (!(type == typeof(WeeklyRoguePhantomRewardView)))
		{
			return null;
		}
		return CreateLeaf905;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf906(Type type)
	{
		if (!(type == typeof(VisionDirectionalFusionSelectTargetView)))
		{
			return null;
		}
		return CreateLeaf906;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf907(Type type)
	{
		if (!(type == typeof(RoguelikeEntranceView)))
		{
			return null;
		}
		return CreateLeaf907;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf908(Type type)
	{
		if (!(type == typeof(RoguelikeRoleAffixDetailView)))
		{
			return null;
		}
		return CreateLeaf908;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf909(Type type)
	{
		if (!(type == typeof(RoguelikePhantomNewUnlockView)))
		{
			return null;
		}
		return CreateLeaf909;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf910(Type type)
	{
		if (!(type == typeof(RoguelikeAchieveView)))
		{
			return null;
		}
		return CreateLeaf910;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf911(Type type)
	{
		if (!(type == typeof(SpecialTransitionView)))
		{
			return null;
		}
		return CreateLeaf911;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf912(Type type)
	{
		if (!(type == typeof(BlackScreenTextView)))
		{
			return null;
		}
		return CreateLeaf912;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf913(Type type)
	{
		if (!(type == typeof(VisionRefineSubResultView)))
		{
			return null;
		}
		return CreateLeaf913;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf914(Type type)
	{
		if (!(type == typeof(ActivityRegressNewVersionMainView)))
		{
			return null;
		}
		return CreateLeaf914;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf915(Type type)
	{
		if (!(type == typeof(FlySkinShowView)))
		{
			return null;
		}
		return CreateLeaf915;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf916(Type type)
	{
		if (!(type == typeof(SpecialItemSummonShowView)))
		{
			return null;
		}
		return CreateLeaf916;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf917(Type type)
	{
		if (!(type == typeof(EquipBuffItemDetailView)))
		{
			return null;
		}
		return CreateLeaf917;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf918(Type type)
	{
		if (!(type == typeof(RoleOrnamentShowView)))
		{
			return null;
		}
		return CreateLeaf918;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf919(Type type)
	{
		if (!(type == typeof(WeaponSkinShowView)))
		{
			return null;
		}
		return CreateLeaf919;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf920(Type type)
	{
		if (!(type == typeof(RacingBetsDangoTerrainView)))
		{
			return null;
		}
		return CreateLeaf920;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf921(Type type)
	{
		if (!(type == typeof(RacingBetsTerrainTip)))
		{
			return null;
		}
		return CreateLeaf921;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf922(Type type)
	{
		if (!(type == typeof(RacingBetsSpecialTip)))
		{
			return null;
		}
		return CreateLeaf922;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf923(Type type)
	{
		if (!(type == typeof(PhantomArenaRewardView)))
		{
			return null;
		}
		return CreateLeaf923;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf924(Type type)
	{
		if (!(type == typeof(TrapDefenseEventBossComingTips)))
		{
			return null;
		}
		return CreateLeaf924;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf925(Type type)
	{
		if (!(type == typeof(TrapDefenseTransitionView)))
		{
			return null;
		}
		return CreateLeaf925;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf926(Type type)
	{
		if (!(type == typeof(HonamiStoryInventoryView)))
		{
			return null;
		}
		return CreateLeaf926;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf927(Type type)
	{
		if (!(type == typeof(HonamiStoryBackpackView)))
		{
			return null;
		}
		return CreateLeaf927;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf928(Type type)
	{
		if (!(type == typeof(HonamiStoryPickUpBackpackView)))
		{
			return null;
		}
		return CreateLeaf928;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf929(Type type)
	{
		if (!(type == typeof(HonamiStoryPickUpMobileView)))
		{
			return null;
		}
		return CreateLeaf929;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf930(Type type)
	{
		if (!(type == typeof(HonamiStorySettleSuccessView)))
		{
			return null;
		}
		return CreateLeaf930;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf931(Type type)
	{
		if (!(type == typeof(HonamiStorySettleFailView)))
		{
			return null;
		}
		return CreateLeaf931;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf932(Type type)
	{
		if (!(type == typeof(HonamiStorySellConfirmBoxView)))
		{
			return null;
		}
		return CreateLeaf932;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf933(Type type)
	{
		if (!(type == typeof(HonamiStoryQuestView)))
		{
			return null;
		}
		return CreateLeaf933;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf934(Type type)
	{
		if (!(type == typeof(HonamiStoryQuestFinishView)))
		{
			return null;
		}
		return CreateLeaf934;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf935(Type type)
	{
		if (!(type == typeof(HonamiStoryShopView)))
		{
			return null;
		}
		return CreateLeaf935;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf936(Type type)
	{
		if (!(type == typeof(HonamiStoryMascotCollectBookView)))
		{
			return null;
		}
		return CreateLeaf936;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf937(Type type)
	{
		if (!(type == typeof(HonamiStoryMainLoadingView)))
		{
			return null;
		}
		return CreateLeaf937;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf938(Type type)
	{
		if (!(type == typeof(HonamiStorySmallLoadingView)))
		{
			return null;
		}
		return CreateLeaf938;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf939(Type type)
	{
		if (!(type == typeof(HonamiStoryLoadingView)))
		{
			return null;
		}
		return CreateLeaf939;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf940(Type type)
	{
		if (!(type == typeof(HonamiStoryPermanentTaskView)))
		{
			return null;
		}
		return CreateLeaf940;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf941(Type type)
	{
		if (!(type == typeof(HonamiStoryLimitTaskView)))
		{
			return null;
		}
		return CreateLeaf941;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf942(Type type)
	{
		if (!(type == typeof(HonamiStoryTechnologyView)))
		{
			return null;
		}
		return CreateLeaf942;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf943(Type type)
	{
		if (!(type == typeof(HonamiStoryLevelInfoView)))
		{
			return null;
		}
		return CreateLeaf943;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf944(Type type)
	{
		if (!(type == typeof(HonamiStoryItemCollectView)))
		{
			return null;
		}
		return CreateLeaf944;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf945(Type type)
	{
		if (!(type == typeof(HonamiStoryMainView)))
		{
			return null;
		}
		return CreateLeaf945;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf946(Type type)
	{
		if (!(type == typeof(HonamiStoryWeaponSelectView)))
		{
			return null;
		}
		return CreateLeaf946;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf947(Type type)
	{
		if (!(type == typeof(HonamiStoryTechSuccessEffectView)))
		{
			return null;
		}
		return CreateLeaf947;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf948(Type type)
	{
		if (!(type == typeof(HonamiStoryLeaveTip)))
		{
			return null;
		}
		return CreateLeaf948;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf949(Type type)
	{
		if (!(type == typeof(HonamiStoryPollutionLevelUpdateView)))
		{
			return null;
		}
		return CreateLeaf949;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf950(Type type)
	{
		if (!(type == typeof(HonamiStorySafeLeaveUpdateView)))
		{
			return null;
		}
		return CreateLeaf950;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf951(Type type)
	{
		if (!(type == typeof(HonamiWeaponRewardView)))
		{
			return null;
		}
		return CreateLeaf951;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf952(Type type)
	{
		if (!(type == typeof(HonamiStoryUnlockTipView)))
		{
			return null;
		}
		return CreateLeaf952;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf953(Type type)
	{
		if (!(type == typeof(HonamiStoryNewTipsView)))
		{
			return null;
		}
		return CreateLeaf953;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf954(Type type)
	{
		if (!(type == typeof(SurvivorsTalentTreeView)))
		{
			return null;
		}
		return CreateLeaf954;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf955(Type type)
	{
		if (!(type == typeof(SurvivorsTalentUnlockView)))
		{
			return null;
		}
		return CreateLeaf955;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf956(Type type)
	{
		if (!(type == typeof(SurvivorsTeamEditView)))
		{
			return null;
		}
		return CreateLeaf956;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf957(Type type)
	{
		if (!(type == typeof(SurvivorsHandbookView)))
		{
			return null;
		}
		return CreateLeaf957;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf958(Type type)
	{
		if (!(type == typeof(SurvivorsRogueShopView)))
		{
			return null;
		}
		return CreateLeaf958;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf959(Type type)
	{
		if (!(type == typeof(SurvivorsRogueEvolveView)))
		{
			return null;
		}
		return CreateLeaf959;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf960(Type type)
	{
		if (!(type == typeof(SurvivorsRogueGeneralObtainView)))
		{
			return null;
		}
		return CreateLeaf960;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf961(Type type)
	{
		if (!(type == typeof(SurvivorsRogueSettleView)))
		{
			return null;
		}
		return CreateLeaf961;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf962(Type type)
	{
		if (!(type == typeof(SurvivorsRogueSettleExternalView)))
		{
			return null;
		}
		return CreateLeaf962;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf963(Type type)
	{
		if (!(type == typeof(SurvivorsRogueRewardView)))
		{
			return null;
		}
		return CreateLeaf963;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf964(Type type)
	{
		if (!(type == typeof(SurvivorsRogueMainView)))
		{
			return null;
		}
		return CreateLeaf964;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf965(Type type)
	{
		if (!(type == typeof(SurvivorsRogueExitView)))
		{
			return null;
		}
		return CreateLeaf965;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf966(Type type)
	{
		if (!(type == typeof(SurvivorsCardTipsView)))
		{
			return null;
		}
		return CreateLeaf966;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf967(Type type)
	{
		if (!(type == typeof(SurvivorsAttributeDetailView)))
		{
			return null;
		}
		return CreateLeaf967;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf968(Type type)
	{
		if (!(type == typeof(SurvivorsLevelDetailView)))
		{
			return null;
		}
		return CreateLeaf968;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf969(Type type)
	{
		if (!(type == typeof(SurvivorsTabMainView)))
		{
			return null;
		}
		return CreateLeaf969;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf970(Type type)
	{
		if (!(type == typeof(SurvivorsWeaponUnlockView)))
		{
			return null;
		}
		return CreateLeaf970;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf971(Type type)
	{
		if (!(type == typeof(SurvivorsWeaponAttributeView)))
		{
			return null;
		}
		return CreateLeaf971;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf972(Type type)
	{
		if (!(type == typeof(RoleSkillMergeView)))
		{
			return null;
		}
		return CreateLeaf972;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf973(Type type)
	{
		if (!(type == typeof(ItemHintViewNew)))
		{
			return null;
		}
		return CreateLeaf973;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf974(Type type)
	{
		if (!(type == typeof(PersonalPlayerTitleUnLockTipsView)))
		{
			return null;
		}
		return CreateLeaf974;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf975(Type type)
	{
		if (!(type == typeof(EyeProtectView)))
		{
			return null;
		}
		return CreateLeaf975;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf976(Type type)
	{
		if (!(type == typeof(PrizeDrawingMainView)))
		{
			return null;
		}
		return CreateLeaf976;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf977(Type type)
	{
		if (!(type == typeof(ActivityPrizeDrawingTearView)))
		{
			return null;
		}
		return CreateLeaf977;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf978(Type type)
	{
		if (!(type == typeof(InfrastructureMainView)))
		{
			return null;
		}
		return CreateLeaf978;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf979(Type type)
	{
		if (!(type == typeof(InfrArchiveMainView)))
		{
			return null;
		}
		return CreateLeaf979;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf980(Type type)
	{
		if (!(type == typeof(InfrastructureSettleView)))
		{
			return null;
		}
		return CreateLeaf980;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf981(Type type)
	{
		if (!(type == typeof(InfrLimitTaskMainView)))
		{
			return null;
		}
		return CreateLeaf981;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf982(Type type)
	{
		if (!(type == typeof(InfrastructureShopMainView)))
		{
			return null;
		}
		return CreateLeaf982;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf983(Type type)
	{
		if (!(type == typeof(InfrRoadNetworkMainView)))
		{
			return null;
		}
		return CreateLeaf983;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf984(Type type)
	{
		if (!(type == typeof(InfrMaterialsDeliveryView)))
		{
			return null;
		}
		return CreateLeaf984;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf985(Type type)
	{
		if (!(type == typeof(InfrRoadNetworkInfoView)))
		{
			return null;
		}
		return CreateLeaf985;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf986(Type type)
	{
		if (!(type == typeof(RegionalTerminalOverviewView)))
		{
			return null;
		}
		return CreateLeaf986;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf987(Type type)
	{
		if (!(type == typeof(VillageInfrMainView)))
		{
			return null;
		}
		return CreateLeaf987;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf988(Type type)
	{
		if (!(type == typeof(VillageInfrTaskMainView)))
		{
			return null;
		}
		return CreateLeaf988;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf989(Type type)
	{
		if (!(type == typeof(VillageInfrBuildFinishTipView)))
		{
			return null;
		}
		return CreateLeaf989;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf990(Type type)
	{
		if (!(type == typeof(VillageInfrWorldBuildView)))
		{
			return null;
		}
		return CreateLeaf990;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf991(Type type)
	{
		if (!(type == typeof(VillageInfrBuildInfoView)))
		{
			return null;
		}
		return CreateLeaf991;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf992(Type type)
	{
		if (!(type == typeof(VillageInfrNewTipsView)))
		{
			return null;
		}
		return CreateLeaf992;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf993(Type type)
	{
		if (!(type == typeof(PilotThrowView)))
		{
			return null;
		}
		return CreateLeaf993;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf994(Type type)
	{
		if (!(type == typeof(DeadEyeModeView)))
		{
			return null;
		}
		return CreateLeaf994;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf995(Type type)
	{
		if (!(type == typeof(DeadEyeFloaterShooterView)))
		{
			return null;
		}
		return CreateLeaf995;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf996(Type type)
	{
		if (!(type == typeof(ComposePopupView)))
		{
			return null;
		}
		return CreateLeaf996;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf997(Type type)
	{
		if (!(type == typeof(ActivityPreWarmMainView)))
		{
			return null;
		}
		return CreateLeaf997;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf998(Type type)
	{
		if (!(type == typeof(AdvanceNoticeRootView)))
		{
			return null;
		}
		return CreateLeaf998;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf999(Type type)
	{
		if (!(type == typeof(SubPackageDownLoadView)))
		{
			return null;
		}
		return CreateLeaf999;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1000(Type type)
	{
		if (!(type == typeof(SubPackageDownLoadFreeSpaceTipsView)))
		{
			return null;
		}
		return CreateLeaf1000;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1001(Type type)
	{
		if (!(type == typeof(SubPackageDownLoadClearTipsView)))
		{
			return null;
		}
		return CreateLeaf1001;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1002(Type type)
	{
		if (!(type == typeof(SubPackageDownLoadMobileClearPopView)))
		{
			return null;
		}
		return CreateLeaf1002;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1003(Type type)
	{
		if (!(type == typeof(DrinksSelectRoleView)))
		{
			return null;
		}
		return CreateLeaf1003;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1004(Type type)
	{
		if (!(type == typeof(DrinksGamePlayMainView)))
		{
			return null;
		}
		return CreateLeaf1004;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1005(Type type)
	{
		if (!(type == typeof(DrinksShowView)))
		{
			return null;
		}
		return CreateLeaf1005;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1006(Type type)
	{
		if (!(type == typeof(ActivityGamePlayPlotView)))
		{
			return null;
		}
		return CreateLeaf1006;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1007(Type type)
	{
		if (!(type == typeof(SpringManorBrochureView)))
		{
			return null;
		}
		return CreateLeaf1007;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1008(Type type)
	{
		if (!(type == typeof(SpringManorAlbumView)))
		{
			return null;
		}
		return CreateLeaf1008;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1009(Type type)
	{
		if (!(type == typeof(SpringManorBrochureDetailView)))
		{
			return null;
		}
		return CreateLeaf1009;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1010(Type type)
	{
		if (!(type == typeof(SpringManorBrochureCompletedView)))
		{
			return null;
		}
		return CreateLeaf1010;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1011(Type type)
	{
		if (!(type == typeof(SpringManorAlbumPropView)))
		{
			return null;
		}
		return CreateLeaf1011;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1012(Type type)
	{
		if (!(type == typeof(GuessJokerGamePlayView)))
		{
			return null;
		}
		return CreateLeaf1012;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1013(Type type)
	{
		if (!(type == typeof(GuessJokerSelectRoleView)))
		{
			return null;
		}
		return CreateLeaf1013;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1014(Type type)
	{
		if (!(type == typeof(GuessJokerSettleWinView)))
		{
			return null;
		}
		return CreateLeaf1014;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1015(Type type)
	{
		if (!(type == typeof(GuessJokerSettleFailView)))
		{
			return null;
		}
		return CreateLeaf1015;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1016(Type type)
	{
		if (!(type == typeof(GuessJokerFloatTipsView)))
		{
			return null;
		}
		return CreateLeaf1016;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1017(Type type)
	{
		if (!(type == typeof(EncirclePlayView)))
		{
			return null;
		}
		return CreateLeaf1017;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1018(Type type)
	{
		if (!(type == typeof(EncircleSelectLevelView)))
		{
			return null;
		}
		return CreateLeaf1018;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1019(Type type)
	{
		if (!(type == typeof(EncircleLevelDetailView)))
		{
			return null;
		}
		return CreateLeaf1019;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1020(Type type)
	{
		if (!(type == typeof(EncircleResultView)))
		{
			return null;
		}
		return CreateLeaf1020;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1021(Type type)
	{
		if (!(type == typeof(WeatherCentralMainView)))
		{
			return null;
		}
		return CreateLeaf1021;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1022(Type type)
	{
		if (!(type == typeof(WeatherUnlockTipsView)))
		{
			return null;
		}
		return CreateLeaf1022;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1023(Type type)
	{
		if (!(type == typeof(MotorcycleRootView)))
		{
			return null;
		}
		return CreateLeaf1023;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1024(Type type)
	{
		if (!(type == typeof(MotorcycleRewardPreviewView)))
		{
			return null;
		}
		return CreateLeaf1024;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1025(Type type)
	{
		if (!(type == typeof(MotorcycleTechTreeDetailView)))
		{
			return null;
		}
		return CreateLeaf1025;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1026(Type type)
	{
		if (!(type == typeof(MotorcycleTechTreeLevelDetailView)))
		{
			return null;
		}
		return CreateLeaf1026;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1027(Type type)
	{
		if (!(type == typeof(MotorcycleTechTreeSwitchView)))
		{
			return null;
		}
		return CreateLeaf1027;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1028(Type type)
	{
		if (!(type == typeof(MotorcycleLevelAttrDetailView)))
		{
			return null;
		}
		return CreateLeaf1028;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1029(Type type)
	{
		if (!(type == typeof(MotorcycleConditionView)))
		{
			return null;
		}
		return CreateLeaf1029;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1030(Type type)
	{
		if (!(type == typeof(MotorcycleLevelUpView)))
		{
			return null;
		}
		return CreateLeaf1030;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1031(Type type)
	{
		if (!(type == typeof(MotorcycleDiyRootView)))
		{
			return null;
		}
		return CreateLeaf1031;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1032(Type type)
	{
		if (!(type == typeof(MotorcycleDiyEditRootView)))
		{
			return null;
		}
		return CreateLeaf1032;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1033(Type type)
	{
		if (!(type == typeof(MotorcycleDiyImportPresetView)))
		{
			return null;
		}
		return CreateLeaf1033;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1034(Type type)
	{
		if (!(type == typeof(MotorcycleDiyOverviewView)))
		{
			return null;
		}
		return CreateLeaf1034;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1035(Type type)
	{
		if (!(type == typeof(MotorcycleDiyEditOverviewView)))
		{
			return null;
		}
		return CreateLeaf1035;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1036(Type type)
	{
		if (!(type == typeof(MotorcycleDiyStickerPreviewView)))
		{
			return null;
		}
		return CreateLeaf1036;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1037(Type type)
	{
		if (!(type == typeof(MotorcycleDiyDecorationPreviewView)))
		{
			return null;
		}
		return CreateLeaf1037;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1038(Type type)
	{
		if (!(type == typeof(MotorcycleDiyNameInputView)))
		{
			return null;
		}
		return CreateLeaf1038;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1039(Type type)
	{
		if (!(type == typeof(MotorcycleDiySkinView)))
		{
			return null;
		}
		return CreateLeaf1039;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1040(Type type)
	{
		if (!(type == typeof(MotorcycleScenePopupView)))
		{
			return null;
		}
		return CreateLeaf1040;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1041(Type type)
	{
		if (!(type == typeof(MotorSkinBuyDetailView)))
		{
			return null;
		}
		return CreateLeaf1041;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1042(Type type)
	{
		if (!(type == typeof(MotorcycleTogetherView)))
		{
			return null;
		}
		return CreateLeaf1042;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1043(Type type)
	{
		if (!(type == typeof(MotorcycleCountDownView)))
		{
			return null;
		}
		return CreateLeaf1043;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1044(Type type)
	{
		if (!(type == typeof(ActivityMotorLinkageRewardView)))
		{
			return null;
		}
		return CreateLeaf1044;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1045(Type type)
	{
		if (!(type == typeof(MotorcycleMusicPlayerView)))
		{
			return null;
		}
		return CreateLeaf1045;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1046(Type type)
	{
		if (!(type == typeof(MotorcycleMusicDetailView)))
		{
			return null;
		}
		return CreateLeaf1046;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1047(Type type)
	{
		if (!(type == typeof(MotorcycleMusicSortView)))
		{
			return null;
		}
		return CreateLeaf1047;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1048(Type type)
	{
		if (!(type == typeof(MotorMusicNewMusicTips)))
		{
			return null;
		}
		return CreateLeaf1048;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1049(Type type)
	{
		if (!(type == typeof(MotorParkourMainView)))
		{
			return null;
		}
		return CreateLeaf1049;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1050(Type type)
	{
		if (!(type == typeof(MotorParkourRewardView)))
		{
			return null;
		}
		return CreateLeaf1050;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1051(Type type)
	{
		if (!(type == typeof(MotorParkourSettleView)))
		{
			return null;
		}
		return CreateLeaf1051;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1052(Type type)
	{
		if (!(type == typeof(MotorParkourBattleView)))
		{
			return null;
		}
		return CreateLeaf1052;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1053(Type type)
	{
		if (!(type == typeof(MotorParkourTimerView)))
		{
			return null;
		}
		return CreateLeaf1053;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1054(Type type)
	{
		if (!(type == typeof(MotorRaceSettlementView)))
		{
			return null;
		}
		return CreateLeaf1054;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1055(Type type)
	{
		if (!(type == typeof(ArtemisActivityRoleChatView)))
		{
			return null;
		}
		return CreateLeaf1055;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1056(Type type)
	{
		if (!(type == typeof(ArtemisActivityCertificationView)))
		{
			return null;
		}
		return CreateLeaf1056;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1057(Type type)
	{
		if (!(type == typeof(ArtemisQteView)))
		{
			return null;
		}
		return CreateLeaf1057;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1058(Type type)
	{
		if (!(type == typeof(ActivityTagInfoHelpView)))
		{
			return null;
		}
		return CreateLeaf1058;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1059(Type type)
	{
		if (!(type == typeof(LaHaiLuoCollectView)))
		{
			return null;
		}
		return CreateLeaf1059;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1060(Type type)
	{
		if (!(type == typeof(PhoneMsgTipViewB)))
		{
			return null;
		}
		return CreateLeaf1060;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1061(Type type)
	{
		if (!(type == typeof(PhoneMsgTipViewC)))
		{
			return null;
		}
		return CreateLeaf1061;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1062(Type type)
	{
		if (!(type == typeof(PhoneMsgPanelViewBig)))
		{
			return null;
		}
		return CreateLeaf1062;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1063(Type type)
	{
		if (!(type == typeof(PhoneMsgPanelViewSmall)))
		{
			return null;
		}
		return CreateLeaf1063;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1064(Type type)
	{
		if (!(type == typeof(PhoneMsgSettingView)))
		{
			return null;
		}
		return CreateLeaf1064;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1065(Type type)
	{
		if (!(type == typeof(PhoneViewFilterPanel)))
		{
			return null;
		}
		return CreateLeaf1065;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1066(Type type)
	{
		if (!(type == typeof(VisionSettlementTips)))
		{
			return null;
		}
		return CreateLeaf1066;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1067(Type type)
	{
		if (!(type == typeof(CoopRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf1067;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1068(Type type)
	{
		if (!(type == typeof(CoopEntranceView)))
		{
			return null;
		}
		return CreateLeaf1068;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1069(Type type)
	{
		if (!(type == typeof(CoopSpRewardView)))
		{
			return null;
		}
		return CreateLeaf1069;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1070(Type type)
	{
		if (!(type == typeof(CoopPhotoPreviewView)))
		{
			return null;
		}
		return CreateLeaf1070;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1071(Type type)
	{
		if (!(type == typeof(CoopUpGrateView)))
		{
			return null;
		}
		return CreateLeaf1071;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1072(Type type)
	{
		if (!(type == typeof(FurnitureDesignView)))
		{
			return null;
		}
		return CreateLeaf1072;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1073(Type type)
	{
		if (!(type == typeof(FurniturePresetView)))
		{
			return null;
		}
		return CreateLeaf1073;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1074(Type type)
	{
		if (!(type == typeof(FurnitureHandBookView)))
		{
			return null;
		}
		return CreateLeaf1074;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1075(Type type)
	{
		if (!(type == typeof(FurnitureGetWayView)))
		{
			return null;
		}
		return CreateLeaf1075;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1076(Type type)
	{
		if (!(type == typeof(FurnitureAreaSelectView)))
		{
			return null;
		}
		return CreateLeaf1076;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1077(Type type)
	{
		if (!(type == typeof(FurnitureShopView)))
		{
			return null;
		}
		return CreateLeaf1077;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1078(Type type)
	{
		if (!(type == typeof(WheelTowerRoundSelectView)))
		{
			return null;
		}
		return CreateLeaf1078;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1079(Type type)
	{
		if (!(type == typeof(WheelTowerBuffSelectView)))
		{
			return null;
		}
		return CreateLeaf1079;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1080(Type type)
	{
		if (!(type == typeof(WheelTowerTeamSelectView)))
		{
			return null;
		}
		return CreateLeaf1080;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1081(Type type)
	{
		if (!(type == typeof(WheelTowerModeSelectView)))
		{
			return null;
		}
		return CreateLeaf1081;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1082(Type type)
	{
		if (!(type == typeof(WheelTowerResultView)))
		{
			return null;
		}
		return CreateLeaf1082;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1083(Type type)
	{
		if (!(type == typeof(ActivityWheelTowerRewardView)))
		{
			return null;
		}
		return CreateLeaf1083;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1084(Type type)
	{
		if (!(type == typeof(WheelTowerRecordPopupView)))
		{
			return null;
		}
		return CreateLeaf1084;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1085(Type type)
	{
		if (!(type == typeof(WheelTowerRoundTipsView)))
		{
			return null;
		}
		return CreateLeaf1085;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1086(Type type)
	{
		if (!(type == typeof(WheelTowerMainView)))
		{
			return null;
		}
		return CreateLeaf1086;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1087(Type type)
	{
		if (!(type == typeof(WheelTowerModeDetailView)))
		{
			return null;
		}
		return CreateLeaf1087;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1088(Type type)
	{
		if (!(type == typeof(WheelTowerPrepareView)))
		{
			return null;
		}
		return CreateLeaf1088;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1089(Type type)
	{
		if (!(type == typeof(WheelTowerRecordView)))
		{
			return null;
		}
		return CreateLeaf1089;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1090(Type type)
	{
		if (!(type == typeof(WheelTowerEnhanceRoleView)))
		{
			return null;
		}
		return CreateLeaf1090;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1091(Type type)
	{
		if (!(type == typeof(WheelTowerLoadingView)))
		{
			return null;
		}
		return CreateLeaf1091;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1092(Type type)
	{
		if (!(type == typeof(WheelTowerSettlementView)))
		{
			return null;
		}
		return CreateLeaf1092;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1093(Type type)
	{
		if (!(type == typeof(WheelTowerBossHandBookView)))
		{
			return null;
		}
		return CreateLeaf1093;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1094(Type type)
	{
		if (!(type == typeof(WheelTowerLimitRewardView)))
		{
			return null;
		}
		return CreateLeaf1094;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1095(Type type)
	{
		if (!(type == typeof(WheelTowerRecommendView)))
		{
			return null;
		}
		return CreateLeaf1095;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1096(Type type)
	{
		if (!(type == typeof(WheelTowerScoreLevelRuleView)))
		{
			return null;
		}
		return CreateLeaf1096;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1097(Type type)
	{
		if (!(type == typeof(WheelTowerBossBuffTip)))
		{
			return null;
		}
		return CreateLeaf1097;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1098(Type type)
	{
		if (!(type == typeof(WheelTowerSeasonRewardView)))
		{
			return null;
		}
		return CreateLeaf1098;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1099(Type type)
	{
		if (!(type == typeof(WheelTowerCoverRecordPopupView)))
		{
			return null;
		}
		return CreateLeaf1099;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1100(Type type)
	{
		if (!(type == typeof(WheelTowerReviewView)))
		{
			return null;
		}
		return CreateLeaf1100;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1101(Type type)
	{
		if (!(type == typeof(WheelTowerMedalDetailView)))
		{
			return null;
		}
		return CreateLeaf1101;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1102(Type type)
	{
		if (!(type == typeof(WheelTowerSeasonMedalView)))
		{
			return null;
		}
		return CreateLeaf1102;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1103(Type type)
	{
		if (!(type == typeof(WheelTowerSeasonOverviewView)))
		{
			return null;
		}
		return CreateLeaf1103;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1104(Type type)
	{
		if (!(type == typeof(WheelTowerSeasonReviewView)))
		{
			return null;
		}
		return CreateLeaf1104;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1105(Type type)
	{
		if (!(type == typeof(WheelTowerMedalRuleView)))
		{
			return null;
		}
		return CreateLeaf1105;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1106(Type type)
	{
		if (!(type == typeof(RollBlockView)))
		{
			return null;
		}
		return CreateLeaf1106;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1107(Type type)
	{
		if (!(type == typeof(PanoramicPointUnlockTipsView)))
		{
			return null;
		}
		return CreateLeaf1107;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1108(Type type)
	{
		if (!(type == typeof(ActivityNewPlayerSupportTrialRoleView)))
		{
			return null;
		}
		return CreateLeaf1108;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1109(Type type)
	{
		if (!(type == typeof(ActivityNewPlayerSupportRewardView)))
		{
			return null;
		}
		return CreateLeaf1109;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1110(Type type)
	{
		if (!(type == typeof(ActivityNewPlayerSupportStartupView)))
		{
			return null;
		}
		return CreateLeaf1110;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1111(Type type)
	{
		if (!(type == typeof(NewPlayerAdventureV2View)))
		{
			return null;
		}
		return CreateLeaf1111;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1112(Type type)
	{
		if (!(type == typeof(RegressBpBuyLevelView)))
		{
			return null;
		}
		return CreateLeaf1112;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1113(Type type)
	{
		if (!(type == typeof(RegressBpPayView)))
		{
			return null;
		}
		return CreateLeaf1113;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1114(Type type)
	{
		if (!(type == typeof(RegressBpLevelUpTipsView)))
		{
			return null;
		}
		return CreateLeaf1114;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1115(Type type)
	{
		if (!(type == typeof(DeviceInfoView)))
		{
			return null;
		}
		return CreateLeaf1115;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1116(Type type)
	{
		if (!(type == typeof(SpringManorAtmosphereView)))
		{
			return null;
		}
		return CreateLeaf1116;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1117(Type type)
	{
		if (!(type == typeof(SpringMonorRewardView)))
		{
			return null;
		}
		return CreateLeaf1117;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1118(Type type)
	{
		if (!(type == typeof(SpringManorQuestView)))
		{
			return null;
		}
		return CreateLeaf1118;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1119(Type type)
	{
		if (!(type == typeof(SpringManorLoadingView)))
		{
			return null;
		}
		return CreateLeaf1119;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1120(Type type)
	{
		if (!(type == typeof(SpringManorAtmosphereLevelUpView)))
		{
			return null;
		}
		return CreateLeaf1120;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1121(Type type)
	{
		if (!(type == typeof(SpringManorUnlockView)))
		{
			return null;
		}
		return CreateLeaf1121;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1122(Type type)
	{
		if (!(type == typeof(SpringManorGameplayEntryView)))
		{
			return null;
		}
		return CreateLeaf1122;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1123(Type type)
	{
		if (!(type == typeof(SpringManorWeaponExhibitView)))
		{
			return null;
		}
		return CreateLeaf1123;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1124(Type type)
	{
		if (!(type == typeof(SpringManorPhantomExhibitView)))
		{
			return null;
		}
		return CreateLeaf1124;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1125(Type type)
	{
		if (!(type == typeof(SpringManorActivityOpenView)))
		{
			return null;
		}
		return CreateLeaf1125;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1126(Type type)
	{
		if (!(type == typeof(SpringManorRoleSwitchView)))
		{
			return null;
		}
		return CreateLeaf1126;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1127(Type type)
	{
		if (!(type == typeof(FeedbackRewardMainView)))
		{
			return null;
		}
		return CreateLeaf1127;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1128(Type type)
	{
		if (!(type == typeof(FeedbackRewardStartView)))
		{
			return null;
		}
		return CreateLeaf1128;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1129(Type type)
	{
		if (!(type == typeof(MotorcycleArrowCollectionSelectView)))
		{
			return null;
		}
		return CreateLeaf1129;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1130(Type type)
	{
		if (!(type == typeof(MotorFightMainView)))
		{
			return null;
		}
		return CreateLeaf1130;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1131(Type type)
	{
		if (!(type == typeof(MotorcycleArrowCollectionTipsView)))
		{
			return null;
		}
		return CreateLeaf1131;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1132(Type type)
	{
		if (!(type == typeof(MotorFightRewardView)))
		{
			return null;
		}
		return CreateLeaf1132;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1133(Type type)
	{
		if (!(type == typeof(MotorFightLevelDetailView)))
		{
			return null;
		}
		return CreateLeaf1133;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1134(Type type)
	{
		if (!(type == typeof(MotorFightRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf1134;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1135(Type type)
	{
		if (!(type == typeof(MotorFightHandBookView)))
		{
			return null;
		}
		return CreateLeaf1135;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1136(Type type)
	{
		if (!(type == typeof(MotorFightTalentTreeView)))
		{
			return null;
		}
		return CreateLeaf1136;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1137(Type type)
	{
		if (!(type == typeof(MotorFightSuccessView)))
		{
			return null;
		}
		return CreateLeaf1137;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1138(Type type)
	{
		if (!(type == typeof(MotorFightFailView)))
		{
			return null;
		}
		return CreateLeaf1138;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1139(Type type)
	{
		if (!(type == typeof(MotorFightArchiveTip)))
		{
			return null;
		}
		return CreateLeaf1139;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1140(Type type)
	{
		if (!(type == typeof(MotorFightPauseView)))
		{
			return null;
		}
		return CreateLeaf1140;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1141(Type type)
	{
		if (!(type == typeof(MotorFightAttrDetailView)))
		{
			return null;
		}
		return CreateLeaf1141;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1142(Type type)
	{
		if (!(type == typeof(MotorFightItemTips)))
		{
			return null;
		}
		return CreateLeaf1142;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1143(Type type)
	{
		if (!(type == typeof(MotorFightRankView)))
		{
			return null;
		}
		return CreateLeaf1143;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1144(Type type)
	{
		if (!(type == typeof(MotorFightRankDetailView)))
		{
			return null;
		}
		return CreateLeaf1144;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1145(Type type)
	{
		if (!(type == typeof(PhantomInteractSummonView)))
		{
			return null;
		}
		return CreateLeaf1145;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1146(Type type)
	{
		if (!(type == typeof(PhantomInteractEditView)))
		{
			return null;
		}
		return CreateLeaf1146;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1147(Type type)
	{
		if (!(type == typeof(FindSunSpiritView)))
		{
			return null;
		}
		return CreateLeaf1147;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1148(Type type)
	{
		if (!(type == typeof(TotalTopUpPreviewView)))
		{
			return null;
		}
		return CreateLeaf1148;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1149(Type type)
	{
		if (!(type == typeof(TotalTopUpPickRoleRewardView)))
		{
			return null;
		}
		return CreateLeaf1149;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1150(Type type)
	{
		if (!(type == typeof(TotalTopUp37VideoFullScreenView)))
		{
			return null;
		}
		return CreateLeaf1150;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1151(Type type)
	{
		if (!(type == typeof(FeiXuePreheatRewardView)))
		{
			return null;
		}
		return CreateLeaf1151;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1152(Type type)
	{
		if (!(type == typeof(FeiXuePreheatMainView)))
		{
			return null;
		}
		return CreateLeaf1152;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1153(Type type)
	{
		if (!(type == typeof(TetrisPlayView)))
		{
			return null;
		}
		return CreateLeaf1153;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1154(Type type)
	{
		if (!(type == typeof(TetrisLevelDetailView)))
		{
			return null;
		}
		return CreateLeaf1154;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1155(Type type)
	{
		if (!(type == typeof(TetrisSelectLevelView)))
		{
			return null;
		}
		return CreateLeaf1155;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1156(Type type)
	{
		if (!(type == typeof(TetrisTipsWinView)))
		{
			return null;
		}
		return CreateLeaf1156;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1157(Type type)
	{
		if (!(type == typeof(TetrisTipsTargetView)))
		{
			return null;
		}
		return CreateLeaf1157;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1158(Type type)
	{
		if (!(type == typeof(TetrisTipsLoseView)))
		{
			return null;
		}
		return CreateLeaf1158;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1159(Type type)
	{
		if (!(type == typeof(TetrisTipsEndLessEndView)))
		{
			return null;
		}
		return CreateLeaf1159;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1160(Type type)
	{
		if (!(type == typeof(TetrisTipsEndLessStartView)))
		{
			return null;
		}
		return CreateLeaf1160;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1161(Type type)
	{
		if (!(type == typeof(TetrisLoadingView)))
		{
			return null;
		}
		return CreateLeaf1161;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1162(Type type)
	{
		if (!(type == typeof(ChatPopView)))
		{
			return null;
		}
		return CreateLeaf1162;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1163(Type type)
	{
		if (!(type == typeof(DropCatchLevelSelectView)))
		{
			return null;
		}
		return CreateLeaf1163;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1164(Type type)
	{
		if (!(type == typeof(DropCatchRoleDetailView)))
		{
			return null;
		}
		return CreateLeaf1164;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1165(Type type)
	{
		if (!(type == typeof(DropCatchDropItemDetailView)))
		{
			return null;
		}
		return CreateLeaf1165;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1166(Type type)
	{
		if (!(type == typeof(DropCatchGameplayView)))
		{
			return null;
		}
		return CreateLeaf1166;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1167(Type type)
	{
		if (!(type == typeof(DropCatchGameplayPauseView)))
		{
			return null;
		}
		return CreateLeaf1167;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1168(Type type)
	{
		if (!(type == typeof(DropCatchGameplayResultView)))
		{
			return null;
		}
		return CreateLeaf1168;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1169(Type type)
	{
		if (!(type == typeof(DropCatchStartGameView)))
		{
			return null;
		}
		return CreateLeaf1169;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1170(Type type)
	{
		if (!(type == typeof(FlagChallengeRewardView)))
		{
			return null;
		}
		return CreateLeaf1170;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1171(Type type)
	{
		if (!(type == typeof(FlagChallengeSelectRoleView)))
		{
			return null;
		}
		return CreateLeaf1171;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1172(Type type)
	{
		if (!(type == typeof(FlagChallengeBuffView)))
		{
			return null;
		}
		return CreateLeaf1172;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1173(Type type)
	{
		if (!(type == typeof(FlagChallengeOccupiedSuccessView)))
		{
			return null;
		}
		return CreateLeaf1173;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1174(Type type)
	{
		if (!(type == typeof(FlagChallengeSettleView)))
		{
			return null;
		}
		return CreateLeaf1174;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1175(Type type)
	{
		if (!(type == typeof(FlagChallengeReviveView)))
		{
			return null;
		}
		return CreateLeaf1175;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1176(Type type)
	{
		if (!(type == typeof(FlagChallengePauseView)))
		{
			return null;
		}
		return CreateLeaf1176;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1177(Type type)
	{
		if (!(type == typeof(FlagChallengeMainView)))
		{
			return null;
		}
		return CreateLeaf1177;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1178(Type type)
	{
		if (!(type == typeof(FlagChallengeAreaDetailView)))
		{
			return null;
		}
		return CreateLeaf1178;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1179(Type type)
	{
		if (!(type == typeof(FlagChallengeBuffActiveTips)))
		{
			return null;
		}
		return CreateLeaf1179;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1180(Type type)
	{
		if (!(type == typeof(FlagChallengePrompt)))
		{
			return null;
		}
		return CreateLeaf1180;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1181(Type type)
	{
		if (!(type == typeof(RhythmShipGameView)))
		{
			return null;
		}
		return CreateLeaf1181;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1182(Type type)
	{
		if (!(type == typeof(RhythmShipGameEndTipView)))
		{
			return null;
		}
		return CreateLeaf1182;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1183(Type type)
	{
		if (!(type == typeof(RhythmShipCalibrationView)))
		{
			return null;
		}
		return CreateLeaf1183;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1184(Type type)
	{
		if (!(type == typeof(RhythmShipChoseLevelView)))
		{
			return null;
		}
		return CreateLeaf1184;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1185(Type type)
	{
		if (!(type == typeof(RhythmShipQuickSelectLevelView)))
		{
			return null;
		}
		return CreateLeaf1185;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1186(Type type)
	{
		if (!(type == typeof(RhythmShipChoseRoleView)))
		{
			return null;
		}
		return CreateLeaf1186;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1187(Type type)
	{
		if (!(type == typeof(RhythmShipRatingView)))
		{
			return null;
		}
		return CreateLeaf1187;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1188(Type type)
	{
		if (!(type == typeof(RhythmShipTaskView)))
		{
			return null;
		}
		return CreateLeaf1188;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1189(Type type)
	{
		if (!(type == typeof(RhythmShipLimitTaskView)))
		{
			return null;
		}
		return CreateLeaf1189;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1190(Type type)
	{
		if (!(type == typeof(RhythmShipSettlementView)))
		{
			return null;
		}
		return CreateLeaf1190;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1191(Type type)
	{
		if (!(type == typeof(RhythmShipPauseView)))
		{
			return null;
		}
		return CreateLeaf1191;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1192(Type type)
	{
		if (!(type == typeof(RhythmShipSetView)))
		{
			return null;
		}
		return CreateLeaf1192;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1193(Type type)
	{
		if (!(type == typeof(RhythmShipSetTipsView)))
		{
			return null;
		}
		return CreateLeaf1193;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1194(Type type)
	{
		if (!(type == typeof(MenuDetailPopView)))
		{
			return null;
		}
		return CreateLeaf1194;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1195(Type type)
	{
		if (!(type == typeof(PinballPlotView)))
		{
			return null;
		}
		return CreateLeaf1195;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1196(Type type)
	{
		if (!(type == typeof(PinballRoleGainView)))
		{
			return null;
		}
		return CreateLeaf1196;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1197(Type type)
	{
		if (!(type == typeof(PinballSettleResultView)))
		{
			return null;
		}
		return CreateLeaf1197;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1198(Type type)
	{
		if (!(type == typeof(PinballMainRootView)))
		{
			return null;
		}
		return CreateLeaf1198;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1199(Type type)
	{
		if (!(type == typeof(PinballWeaponDecomposeView)))
		{
			return null;
		}
		return CreateLeaf1199;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1200(Type type)
	{
		if (!(type == typeof(PinballBattleRevivePopupView)))
		{
			return null;
		}
		return CreateLeaf1200;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1201(Type type)
	{
		if (!(type == typeof(PinballRoleView)))
		{
			return null;
		}
		return CreateLeaf1201;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1202(Type type)
	{
		if (!(type == typeof(PinballLoadingView)))
		{
			return null;
		}
		return CreateLeaf1202;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1203(Type type)
	{
		if (!(type == typeof(PinballRankView)))
		{
			return null;
		}
		return CreateLeaf1203;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1204(Type type)
	{
		if (!(type == typeof(PinballPermanentRewardView)))
		{
			return null;
		}
		return CreateLeaf1204;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1205(Type type)
	{
		if (!(type == typeof(PinballLimitedRewardView)))
		{
			return null;
		}
		return CreateLeaf1205;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1206(Type type)
	{
		if (!(type == typeof(PinballShopView)))
		{
			return null;
		}
		return CreateLeaf1206;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1207(Type type)
	{
		if (!(type == typeof(PinballWeaponEquipView)))
		{
			return null;
		}
		return CreateLeaf1207;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1208(Type type)
	{
		if (!(type == typeof(PinballMonsterDetailView)))
		{
			return null;
		}
		return CreateLeaf1208;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1209(Type type)
	{
		if (!(type == typeof(PinballRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf1209;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1210(Type type)
	{
		if (!(type == typeof(PinballAttributeDetailView)))
		{
			return null;
		}
		return CreateLeaf1210;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1211(Type type)
	{
		if (!(type == typeof(PinballFilterView)))
		{
			return null;
		}
		return CreateLeaf1211;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1212(Type type)
	{
		if (!(type == typeof(PinballWeaponDecomposeResultView)))
		{
			return null;
		}
		return CreateLeaf1212;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1213(Type type)
	{
		if (!(type == typeof(PinballBattlePauseView)))
		{
			return null;
		}
		return CreateLeaf1213;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1214(Type type)
	{
		if (!(type == typeof(PinballBattleTipsBase)))
		{
			return null;
		}
		return CreateLeaf1214;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1215(Type type)
	{
		if (!(type == typeof(PinballBattleLevelStartTips)))
		{
			return null;
		}
		return CreateLeaf1215;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1216(Type type)
	{
		if (!(type == typeof(PinballBattleBossComingTips)))
		{
			return null;
		}
		return CreateLeaf1216;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1217(Type type)
	{
		if (!(type == typeof(PinballBattleRoleSkillReleaseTips)))
		{
			return null;
		}
		return CreateLeaf1217;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1218(Type type)
	{
		if (!(type == typeof(PinballBattleRoleSkillMaxTips)))
		{
			return null;
		}
		return CreateLeaf1218;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1219(Type type)
	{
		if (!(type == typeof(PinballBattleBossSkillTips)))
		{
			return null;
		}
		return CreateLeaf1219;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1220(Type type)
	{
		if (!(type == typeof(PinballBubbleView)))
		{
			return null;
		}
		return CreateLeaf1220;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1221(Type type)
	{
		if (!(type == typeof(PinballFormationView)))
		{
			return null;
		}
		return CreateLeaf1221;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1222(Type type)
	{
		if (!(type == typeof(PinballFormationSelectRoleView)))
		{
			return null;
		}
		return CreateLeaf1222;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1223(Type type)
	{
		if (!(type == typeof(ComicView)))
		{
			return null;
		}
		return CreateLeaf1223;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1224(Type type)
	{
		if (!(type == typeof(AdamSmasherSelectView)))
		{
			return null;
		}
		return CreateLeaf1224;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1225(Type type)
	{
		if (!(type == typeof(AdamSmasherFormationView)))
		{
			return null;
		}
		return CreateLeaf1225;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1226(Type type)
	{
		if (!(type == typeof(AdamSmasherChallengeFailView)))
		{
			return null;
		}
		return CreateLeaf1226;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1227(Type type)
	{
		if (!(type == typeof(CyberPunkTrialRoleView)))
		{
			return null;
		}
		return CreateLeaf1227;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1228(Type type)
	{
		if (!(type == typeof(CyberPunkTaskView)))
		{
			return null;
		}
		return CreateLeaf1228;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1229(Type type)
	{
		if (!(type == typeof(CyberpunkConfirmBoxView)))
		{
			return null;
		}
		return CreateLeaf1229;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1230(Type type)
	{
		if (!(type == typeof(CyberpunkLoadingView)))
		{
			return null;
		}
		return CreateLeaf1230;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1231(Type type)
	{
		if (!(type == typeof(MotorDecalLinkRewardView)))
		{
			return null;
		}
		return CreateLeaf1231;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1232(Type type)
	{
		if (!(type == typeof(BossPilingMainView)))
		{
			return null;
		}
		return CreateLeaf1232;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1233(Type type)
	{
		if (!(type == typeof(BossPilingLevelView)))
		{
			return null;
		}
		return CreateLeaf1233;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1234(Type type)
	{
		if (!(type == typeof(BossPilingBuffView)))
		{
			return null;
		}
		return CreateLeaf1234;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1235(Type type)
	{
		if (!(type == typeof(BossPilingLevelDescView)))
		{
			return null;
		}
		return CreateLeaf1235;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1236(Type type)
	{
		if (!(type == typeof(BossPilingTaskView)))
		{
			return null;
		}
		return CreateLeaf1236;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1237(Type type)
	{
		if (!(type == typeof(BossPilingSettleView)))
		{
			return null;
		}
		return CreateLeaf1237;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1238(Type type)
	{
		if (!(type == typeof(BossPilingKeyBuffFloatView)))
		{
			return null;
		}
		return CreateLeaf1238;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1239(Type type)
	{
		if (!(type == typeof(BossPilingNewBuffTipsView)))
		{
			return null;
		}
		return CreateLeaf1239;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1240(Type type)
	{
		if (!(type == typeof(GolemHackingGameView)))
		{
			return null;
		}
		return CreateLeaf1240;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1241(Type type)
	{
		if (!(type == typeof(GolemHackingGameTipsPopView)))
		{
			return null;
		}
		return CreateLeaf1241;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1242(Type type)
	{
		if (!(type == typeof(GolemHackingResultPop)))
		{
			return null;
		}
		return CreateLeaf1242;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1243(Type type)
	{
		if (!(type == typeof(GolemHackingLevelMainView)))
		{
			return null;
		}
		return CreateLeaf1243;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1244(Type type)
	{
		if (!(type == typeof(GolemHackingLevelDetailView)))
		{
			return null;
		}
		return CreateLeaf1244;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1245(Type type)
	{
		if (!(type == typeof(GachaAccumulateBonusView)))
		{
			return null;
		}
		return CreateLeaf1245;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1246(Type type)
	{
		if (!(type == typeof(ItemRewardSelectView)))
		{
			return null;
		}
		return CreateLeaf1246;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1247(Type type)
	{
		if (!(type == typeof(ItemConvertTipsView)))
		{
			return null;
		}
		return CreateLeaf1247;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1248(Type type)
	{
		if (!(type == typeof(ItemExpiredAutoConvertTipsView)))
		{
			return null;
		}
		return CreateLeaf1248;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1249(Type type)
	{
		if (!(type == typeof(RoleDevelopWorldDropEnoughTipsView)))
		{
			return null;
		}
		return CreateLeaf1249;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1250(Type type)
	{
		if (!(type == typeof(SimpleLogicTreeCountDownView)))
		{
			return null;
		}
		return CreateLeaf1250;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1251(Type type)
	{
		if (!(type == typeof(RoleSkillBranchPopView)))
		{
			return null;
		}
		return CreateLeaf1251;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1252(Type type)
	{
		if (!(type == typeof(MultiMotorMainView)))
		{
			return null;
		}
		return CreateLeaf1252;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1253(Type type)
	{
		if (!(type == typeof(MultiMotorChoseLevelView)))
		{
			return null;
		}
		return CreateLeaf1253;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1254(Type type)
	{
		if (!(type == typeof(MultiMotorSettlementView)))
		{
			return null;
		}
		return CreateLeaf1254;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1255(Type type)
	{
		if (!(type == typeof(MultiMotorParkourRewardView)))
		{
			return null;
		}
		return CreateLeaf1255;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1256(Type type)
	{
		if (!(type == typeof(MoonTogetherMainView)))
		{
			return null;
		}
		return CreateLeaf1256;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1257(Type type)
	{
		if (!(type == typeof(MoonTogetherInviteView)))
		{
			return null;
		}
		return CreateLeaf1257;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1258(Type type)
	{
		if (!(type == typeof(CommonQuickHackView)))
		{
			return null;
		}
		return CreateLeaf1258;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1259(Type type)
	{
		if (!(type == typeof(BattleQuickHackView)))
		{
			return null;
		}
		return CreateLeaf1259;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1260(Type type)
	{
		if (!(type == typeof(QuickHackCameraControlView)))
		{
			return null;
		}
		return CreateLeaf1260;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1261(Type type)
	{
		if (!(type == typeof(ProjectionPhotoView)))
		{
			return null;
		}
		return CreateLeaf1261;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1262(Type type)
	{
		if (!(type == typeof(SplineConstrainedDragView)))
		{
			return null;
		}
		return CreateLeaf1262;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1263(Type type)
	{
		if (!(type == typeof(MengZhouCollectView)))
		{
			return null;
		}
		return CreateLeaf1263;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1264(Type type)
	{
		if (!(type == typeof(RealmBetweenMainView)))
		{
			return null;
		}
		return CreateLeaf1264;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1265(Type type)
	{
		if (!(type == typeof(RealmBetweenTravelTaskView)))
		{
			return null;
		}
		return CreateLeaf1265;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1266(Type type)
	{
		if (!(type == typeof(RealmBetweenPhantomTaskView)))
		{
			return null;
		}
		return CreateLeaf1266;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1267(Type type)
	{
		if (!(type == typeof(RealmBetweenVehicleTaskView)))
		{
			return null;
		}
		return CreateLeaf1267;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1268(Type type)
	{
		if (!(type == typeof(RealmBetweenLevelTipsView)))
		{
			return null;
		}
		return CreateLeaf1268;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1269(Type type)
	{
		if (!(type == typeof(DollGrabMachineView)))
		{
			return null;
		}
		return CreateLeaf1269;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1270(Type type)
	{
		if (!(type == typeof(DollGrabShowcaseInspectView)))
		{
			return null;
		}
		return CreateLeaf1270;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1271(Type type)
	{
		if (!(type == typeof(DollGrabShowcaseFocusView)))
		{
			return null;
		}
		return CreateLeaf1271;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1272(Type type)
	{
		if (!(type == typeof(DollGrabMachineCountDownView)))
		{
			return null;
		}
		return CreateLeaf1272;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1273(Type type)
	{
		if (!(type == typeof(DollGrabFloatCountDownView)))
		{
			return null;
		}
		return CreateLeaf1273;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1274(Type type)
	{
		if (!(type == typeof(DollGrabMachineEndView)))
		{
			return null;
		}
		return CreateLeaf1274;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1275(Type type)
	{
		if (!(type == typeof(DollGrabMachineSeltView)))
		{
			return null;
		}
		return CreateLeaf1275;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1276(Type type)
	{
		if (!(type == typeof(DollGrabMachinePauseView)))
		{
			return null;
		}
		return CreateLeaf1276;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1277(Type type)
	{
		if (!(type == typeof(DollGrabMachineHelpInfoView)))
		{
			return null;
		}
		return CreateLeaf1277;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1278(Type type)
	{
		if (!(type == typeof(DollGrabDeliveryView)))
		{
			return null;
		}
		return CreateLeaf1278;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1279(Type type)
	{
		if (!(type == typeof(DollGrabEndlessStartView)))
		{
			return null;
		}
		return CreateLeaf1279;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1280(Type type)
	{
		if (!(type == typeof(MachineryFactoryTouchMoveView)))
		{
			return null;
		}
		return CreateLeaf1280;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1281(Type type)
	{
		if (!(type == typeof(WriteLetterView)))
		{
			return null;
		}
		return CreateLeaf1281;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1282(Type type)
	{
		if (!(type == typeof(LetterBackupDisplayView)))
		{
			return null;
		}
		return CreateLeaf1282;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1283(Type type)
	{
		if (!(type == typeof(QteHourglassView)))
		{
			return null;
		}
		return CreateLeaf1283;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1284(Type type)
	{
		if (!(type == typeof(KurotatoTabMainView)))
		{
			return null;
		}
		return CreateLeaf1284;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1285(Type type)
	{
		if (!(type == typeof(KurotatoAttrSelectMainView)))
		{
			return null;
		}
		return CreateLeaf1285;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1286(Type type)
	{
		if (!(type == typeof(KurotatoBoxDropMainView)))
		{
			return null;
		}
		return CreateLeaf1286;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1287(Type type)
	{
		if (!(type == typeof(KurotatoContentView)))
		{
			return null;
		}
		return CreateLeaf1287;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1288(Type type)
	{
		if (!(type == typeof(KurotatoShopMainView)))
		{
			return null;
		}
		return CreateLeaf1288;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1289(Type type)
	{
		if (!(type == typeof(KurotatoAttributeDetailView)))
		{
			return null;
		}
		return CreateLeaf1289;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1290(Type type)
	{
		if (!(type == typeof(KurotatoPopupDetailView)))
		{
			return null;
		}
		return CreateLeaf1290;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1291(Type type)
	{
		if (!(type == typeof(KurotatoPopupItemDetailView)))
		{
			return null;
		}
		return CreateLeaf1291;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1292(Type type)
	{
		if (!(type == typeof(KurotatoSettleView)))
		{
			return null;
		}
		return CreateLeaf1292;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1293(Type type)
	{
		if (!(type == typeof(KurotatoEnemyDetailBookMainView)))
		{
			return null;
		}
		return CreateLeaf1293;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1294(Type type)
	{
		if (!(type == typeof(KurotatoRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf1294;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1295(Type type)
	{
		if (!(type == typeof(KurotatoHandBookView)))
		{
			return null;
		}
		return CreateLeaf1295;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1296(Type type)
	{
		if (!(type == typeof(KurotatoLevelSelectView)))
		{
			return null;
		}
		return CreateLeaf1296;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1297(Type type)
	{
		if (!(type == typeof(KurotatoActivityOpen)))
		{
			return null;
		}
		return CreateLeaf1297;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1298(Type type)
	{
		if (!(type == typeof(KurotatoMainView)))
		{
			return null;
		}
		return CreateLeaf1298;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1299(Type type)
	{
		if (!(type == typeof(KurotatoLimitedTimeRewardView)))
		{
			return null;
		}
		return CreateLeaf1299;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1300(Type type)
	{
		if (!(type == typeof(KurotatoNormalRewardView)))
		{
			return null;
		}
		return CreateLeaf1300;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1301(Type type)
	{
		if (!(type == typeof(KurotatoPauseView)))
		{
			return null;
		}
		return CreateLeaf1301;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1302(Type type)
	{
		if (!(type == typeof(KurotatoPopupWeaponDetailView)))
		{
			return null;
		}
		return CreateLeaf1302;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1303(Type type)
	{
		if (!(type == typeof(KurotatoPopupUnlockRoleView)))
		{
			return null;
		}
		return CreateLeaf1303;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1304(Type type)
	{
		if (!(type == typeof(KurotatoPopupSaveView)))
		{
			return null;
		}
		return CreateLeaf1304;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1305(Type type)
	{
		if (!(type == typeof(KurotatoShopOpenTipView)))
		{
			return null;
		}
		return CreateLeaf1305;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1306(Type type)
	{
		if (!(type == typeof(SheriffMainView)))
		{
			return null;
		}
		return CreateLeaf1306;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1307(Type type)
	{
		if (!(type == typeof(SheriffReportPop)))
		{
			return null;
		}
		return CreateLeaf1307;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1308(Type type)
	{
		if (!(type == typeof(SheriffAnalysisResultPop)))
		{
			return null;
		}
		return CreateLeaf1308;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1309(Type type)
	{
		if (!(type == typeof(SheriffShowClueViewPop)))
		{
			return null;
		}
		return CreateLeaf1309;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1310(Type type)
	{
		if (!(type == typeof(SheriffShopView)))
		{
			return null;
		}
		return CreateLeaf1310;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1311(Type type)
	{
		if (!(type == typeof(SheriffStartTrackPopupView)))
		{
			return null;
		}
		return CreateLeaf1311;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1312(Type type)
	{
		if (!(type == typeof(SheriffArrestPopupView)))
		{
			return null;
		}
		return CreateLeaf1312;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1313(Type type)
	{
		if (!(type == typeof(SheriffCriminalIdentityConfirmedView)))
		{
			return null;
		}
		return CreateLeaf1313;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1314(Type type)
	{
		if (!(type == typeof(SheriffErrorView)))
		{
			return null;
		}
		return CreateLeaf1314;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1315(Type type)
	{
		if (!(type == typeof(WuWaGoView)))
		{
			return null;
		}
		return CreateLeaf1315;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1316(Type type)
	{
		if (!(type == typeof(WuWaGoPauseView)))
		{
			return null;
		}
		return CreateLeaf1316;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1317(Type type)
	{
		if (!(type == typeof(WuWaGoPopupView)))
		{
			return null;
		}
		return CreateLeaf1317;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1318(Type type)
	{
		if (!(type == typeof(GuQinActivityMainView)))
		{
			return null;
		}
		return CreateLeaf1318;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1319(Type type)
	{
		if (!(type == typeof(GuqinView)))
		{
			return null;
		}
		return CreateLeaf1319;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1320(Type type)
	{
		if (!(type == typeof(QuestMultiLineView)))
		{
			return null;
		}
		return CreateLeaf1320;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1321(Type type)
	{
		if (!(type == typeof(FirstPersonTurretView)))
		{
			return null;
		}
		return CreateLeaf1321;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1322(Type type)
	{
		if (!(type == typeof(QuestMultiLineTipsView)))
		{
			return null;
		}
		return CreateLeaf1322;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1323(Type type)
	{
		if (!(type == typeof(NewcomerJourneyChoseRoleView)))
		{
			return null;
		}
		return CreateLeaf1323;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1324(Type type)
	{
		if (!(type == typeof(NewcomerSplashView)))
		{
			return null;
		}
		return CreateLeaf1324;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1325(Type type)
	{
		if (!(type == typeof(RoverlikeMainView)))
		{
			return null;
		}
		return CreateLeaf1325;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1326(Type type)
	{
		if (!(type == typeof(RoverlikeQuestRewardView)))
		{
			return null;
		}
		return CreateLeaf1326;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1327(Type type)
	{
		if (!(type == typeof(RoverlikeHandBookView)))
		{
			return null;
		}
		return CreateLeaf1327;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1328(Type type)
	{
		if (!(type == typeof(RoverlikeDetailView)))
		{
			return null;
		}
		return CreateLeaf1328;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1329(Type type)
	{
		if (!(type == typeof(RoverlikeRoleUnlockView)))
		{
			return null;
		}
		return CreateLeaf1329;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1330(Type type)
	{
		if (!(type == typeof(RoverlikeLevelSelectView)))
		{
			return null;
		}
		return CreateLeaf1330;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1331(Type type)
	{
		if (!(type == typeof(RoverlikeTalentTreeView)))
		{
			return null;
		}
		return CreateLeaf1331;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1332(Type type)
	{
		if (!(type == typeof(RoverlikeTalentTreeUnlockView)))
		{
			return null;
		}
		return CreateLeaf1332;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1333(Type type)
	{
		if (!(type == typeof(RoverlikeLootView)))
		{
			return null;
		}
		return CreateLeaf1333;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1334(Type type)
	{
		if (!(type == typeof(RoverlikeRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf1334;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1335(Type type)
	{
		if (!(type == typeof(RoverlikeLootUnlockView)))
		{
			return null;
		}
		return CreateLeaf1335;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1336(Type type)
	{
		if (!(type == typeof(RoverlikeGeneralActionView)))
		{
			return null;
		}
		return CreateLeaf1336;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1337(Type type)
	{
		if (!(type == typeof(RoverlikeBlessingReplaceView)))
		{
			return null;
		}
		return CreateLeaf1337;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1338(Type type)
	{
		if (!(type == typeof(RoverlikeGeneralObtainView)))
		{
			return null;
		}
		return CreateLeaf1338;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1339(Type type)
	{
		if (!(type == typeof(RoverlikeGameShopView)))
		{
			return null;
		}
		return CreateLeaf1339;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1340(Type type)
	{
		if (!(type == typeof(RoverlikePauseView)))
		{
			return null;
		}
		return CreateLeaf1340;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1341(Type type)
	{
		if (!(type == typeof(RoverlikeResultView)))
		{
			return null;
		}
		return CreateLeaf1341;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1342(Type type)
	{
		if (!(type == typeof(RoverlikeLevelTipsView)))
		{
			return null;
		}
		return CreateLeaf1342;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1343(Type type)
	{
		if (!(type == typeof(RoverlikeLootTipsView)))
		{
			return null;
		}
		return CreateLeaf1343;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1344(Type type)
	{
		if (!(type == typeof(RoverlikeInfoTipsView)))
		{
			return null;
		}
		return CreateLeaf1344;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1345(Type type)
	{
		if (!(type == typeof(RoverlikeRoleBlessingTips)))
		{
			return null;
		}
		return CreateLeaf1345;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1346(Type type)
	{
		if (!(type == typeof(RoverlikeUnlockTipView)))
		{
			return null;
		}
		return CreateLeaf1346;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1347(Type type)
	{
		if (!(type == typeof(RoverlikeShopView)))
		{
			return null;
		}
		return CreateLeaf1347;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1348(Type type)
	{
		if (!(type == typeof(PlotWordArtView)))
		{
			return null;
		}
		return CreateLeaf1348;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1349(Type type)
	{
		if (!(type == typeof(PlotWordArtCaptionView)))
		{
			return null;
		}
		return CreateLeaf1349;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1350(Type type)
	{
		if (!(type == typeof(PlotArtWord2dView)))
		{
			return null;
		}
		return CreateLeaf1350;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1351(Type type)
	{
		if (!(type == typeof(SwordControlGroundView)))
		{
			return null;
		}
		return CreateLeaf1351;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1352(Type type)
	{
		if (!(type == typeof(SwordControlFlightView)))
		{
			return null;
		}
		return CreateLeaf1352;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1353(Type type)
	{
		if (!(type == typeof(RecallFunctionView)))
		{
			return null;
		}
		return CreateLeaf1353;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1354(Type type)
	{
		if (!(type == typeof(RecallLoadingView)))
		{
			return null;
		}
		return CreateLeaf1354;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1355(Type type)
	{
		if (!(type == typeof(GiantSystemCollectView)))
		{
			return null;
		}
		return CreateLeaf1355;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1356(Type type)
	{
		if (!(type == typeof(GiantSystemMainView)))
		{
			return null;
		}
		return CreateLeaf1356;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1357(Type type)
	{
		if (!(type == typeof(GiantSystemQuestView)))
		{
			return null;
		}
		return CreateLeaf1357;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1358(Type type)
	{
		if (!(type == typeof(FarmGoldInstanceEntranceView)))
		{
			return null;
		}
		return CreateLeaf1358;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1359(Type type)
	{
		if (!(type == typeof(DangoBrawlBackpackView)))
		{
			return null;
		}
		return CreateLeaf1359;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1360(Type type)
	{
		if (!(type == typeof(DangoBrawlBackpackShopRateView)))
		{
			return null;
		}
		return CreateLeaf1360;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1361(Type type)
	{
		if (!(type == typeof(DangoBrawlMainView)))
		{
			return null;
		}
		return CreateLeaf1361;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1362(Type type)
	{
		if (!(type == typeof(DangoBrawlLevelView)))
		{
			return null;
		}
		return CreateLeaf1362;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1363(Type type)
	{
		if (!(type == typeof(DangoBrawlLevelDetailView)))
		{
			return null;
		}
		return CreateLeaf1363;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1364(Type type)
	{
		if (!(type == typeof(DangoBrawlRoleView)))
		{
			return null;
		}
		return CreateLeaf1364;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1365(Type type)
	{
		if (!(type == typeof(DangoBrawlRoleUnlockView)))
		{
			return null;
		}
		return CreateLeaf1365;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1366(Type type)
	{
		if (!(type == typeof(DangoBrawlRoleHandBookView)))
		{
			return null;
		}
		return CreateLeaf1366;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1367(Type type)
	{
		if (!(type == typeof(DangoBrawlHandBookView)))
		{
			return null;
		}
		return CreateLeaf1367;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1368(Type type)
	{
		if (!(type == typeof(DangoBrawlHandBookFilterView)))
		{
			return null;
		}
		return CreateLeaf1368;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1369(Type type)
	{
		if (!(type == typeof(DangoBrawlCombineView)))
		{
			return null;
		}
		return CreateLeaf1369;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1370(Type type)
	{
		if (!(type == typeof(DangoBrawlPauseView)))
		{
			return null;
		}
		return CreateLeaf1370;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1371(Type type)
	{
		if (!(type == typeof(DangoBrawlLoadingView)))
		{
			return null;
		}
		return CreateLeaf1371;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1372(Type type)
	{
		if (!(type == typeof(DangoBrawlRewardsView)))
		{
			return null;
		}
		return CreateLeaf1372;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1373(Type type)
	{
		if (!(type == typeof(DangoBrawlSuccessSettleView)))
		{
			return null;
		}
		return CreateLeaf1373;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1374(Type type)
	{
		if (!(type == typeof(DangoBrawlFailureSettleView)))
		{
			return null;
		}
		return CreateLeaf1374;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1375(Type type)
	{
		if (!(type == typeof(DangoBrawlRoundSettleView)))
		{
			return null;
		}
		return CreateLeaf1375;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1376(Type type)
	{
		if (!(type == typeof(DangoBrawlSettleRoleBagDetailView)))
		{
			return null;
		}
		return CreateLeaf1376;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1377(Type type)
	{
		if (!(type == typeof(DangoBrawlChooseCardView)))
		{
			return null;
		}
		return CreateLeaf1377;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1378(Type type)
	{
		if (!(type == typeof(DangoBrawlBuffDetailView)))
		{
			return null;
		}
		return CreateLeaf1378;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1379(Type type)
	{
		if (!(type == typeof(DangoBrawlShopView)))
		{
			return null;
		}
		return CreateLeaf1379;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1380(Type type)
	{
		if (!(type == typeof(DangoBrawlShopExchangePopupView)))
		{
			return null;
		}
		return CreateLeaf1380;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1381(Type type)
	{
		if (!(type == typeof(DangoBrawlConfirmBoxView)))
		{
			return null;
		}
		return CreateLeaf1381;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1382(Type type)
	{
		if (!(type == typeof(DangoBrawlShopStateTips)))
		{
			return null;
		}
		return CreateLeaf1382;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1383(Type type)
	{
		if (!(type == typeof(MatchThreeSelectLevelView)))
		{
			return null;
		}
		return CreateLeaf1383;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1384(Type type)
	{
		if (!(type == typeof(MatchThreeLevelDetailView)))
		{
			return null;
		}
		return CreateLeaf1384;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1385(Type type)
	{
		if (!(type == typeof(MatchThreeRoleSelectView)))
		{
			return null;
		}
		return CreateLeaf1385;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1386(Type type)
	{
		if (!(type == typeof(MatchThreePopupInfoView)))
		{
			return null;
		}
		return CreateLeaf1386;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1387(Type type)
	{
		if (!(type == typeof(MatchThreeGameplayView)))
		{
			return null;
		}
		return CreateLeaf1387;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1388(Type type)
	{
		if (!(type == typeof(MatchThreeTargetPopView)))
		{
			return null;
		}
		return CreateLeaf1388;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1389(Type type)
	{
		if (!(type == typeof(MatchThreeSuccessPopView)))
		{
			return null;
		}
		return CreateLeaf1389;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1390(Type type)
	{
		if (!(type == typeof(MatchThreeFailPopView)))
		{
			return null;
		}
		return CreateLeaf1390;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1391(Type type)
	{
		if (!(type == typeof(MatchThreeConfirmBoxView)))
		{
			return null;
		}
		return CreateLeaf1391;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1392(Type type)
	{
		if (!(type == typeof(PetalMechanicView)))
		{
			return null;
		}
		return CreateLeaf1392;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1393(Type type)
	{
		if (!(type == typeof(SolarSchoolRootView)))
		{
			return null;
		}
		return CreateLeaf1393;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1394(Type type)
	{
		if (!(type == typeof(SolarSchoolScheduleView)))
		{
			return null;
		}
		return CreateLeaf1394;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1395(Type type)
	{
		if (!(type == typeof(SolarSchoolEventCheckView)))
		{
			return null;
		}
		return CreateLeaf1395;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1396(Type type)
	{
		if (!(type == typeof(SolarSchoolInfoOverviewView)))
		{
			return null;
		}
		return CreateLeaf1396;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1397(Type type)
	{
		if (!(type == typeof(SolarSchoolBagView)))
		{
			return null;
		}
		return CreateLeaf1397;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1398(Type type)
	{
		if (!(type == typeof(SolarSchoolShopView)))
		{
			return null;
		}
		return CreateLeaf1398;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1399(Type type)
	{
		if (!(type == typeof(SolarSchoolTipsPopupView)))
		{
			return null;
		}
		return CreateLeaf1399;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1400(Type type)
	{
		if (!(type == typeof(SolarSchoolConfirmPopupView)))
		{
			return null;
		}
		return CreateLeaf1400;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1401(Type type)
	{
		if (!(type == typeof(SolarSchoolSpecialBehaviorAcceptView)))
		{
			return null;
		}
		return CreateLeaf1401;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1402(Type type)
	{
		if (!(type == typeof(SolarSchoolBuildPopupView)))
		{
			return null;
		}
		return CreateLeaf1402;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1403(Type type)
	{
		if (!(type == typeof(SolarSchoolFavorLevelUpPopupView)))
		{
			return null;
		}
		return CreateLeaf1403;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1404(Type type)
	{
		if (!(type == typeof(SolarSchoolUnlockItemPopupView)))
		{
			return null;
		}
		return CreateLeaf1404;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1405(Type type)
	{
		if (!(type == typeof(SolarSchoolJumpAccessPopupView)))
		{
			return null;
		}
		return CreateLeaf1405;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1406(Type type)
	{
		if (!(type == typeof(SolarSchoolBehaviorDonePopupView)))
		{
			return null;
		}
		return CreateLeaf1406;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1407(Type type)
	{
		if (!(type == typeof(SolarSchoolSettingView)))
		{
			return null;
		}
		return CreateLeaf1407;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1408(Type type)
	{
		if (!(type == typeof(SolarSchoolVolumeView)))
		{
			return null;
		}
		return CreateLeaf1408;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1409(Type type)
	{
		if (!(type == typeof(SolarSchoolEventPopupView)))
		{
			return null;
		}
		return CreateLeaf1409;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1410(Type type)
	{
		if (!(type == typeof(SolarSchoolExamView)))
		{
			return null;
		}
		return CreateLeaf1410;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1411(Type type)
	{
		if (!(type == typeof(SolarSchoolEntranceView)))
		{
			return null;
		}
		return CreateLeaf1411;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1412(Type type)
	{
		if (!(type == typeof(SolarSchoolChooseEndingView)))
		{
			return null;
		}
		return CreateLeaf1412;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1413(Type type)
	{
		if (!(type == typeof(SolarSchoolEndingSummaryView)))
		{
			return null;
		}
		return CreateLeaf1413;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1414(Type type)
	{
		if (!(type == typeof(SolarSchoolQuestDetailView)))
		{
			return null;
		}
		return CreateLeaf1414;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1415(Type type)
	{
		if (!(type == typeof(SolarSchoolLetterView)))
		{
			return null;
		}
		return CreateLeaf1415;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1416(Type type)
	{
		if (!(type == typeof(SolarSchoolForumView)))
		{
			return null;
		}
		return CreateLeaf1416;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1417(Type type)
	{
		if (!(type == typeof(SolarSchoolAffairsView)))
		{
			return null;
		}
		return CreateLeaf1417;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1418(Type type)
	{
		if (!(type == typeof(SolarSchoolVisualNovelDialogueView)))
		{
			return null;
		}
		return CreateLeaf1418;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1419(Type type)
	{
		if (!(type == typeof(SolarSchoolRewardTipView)))
		{
			return null;
		}
		return CreateLeaf1419;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1420(Type type)
	{
		if (!(type == typeof(SolarSchoolPrizeDrawingView)))
		{
			return null;
		}
		return CreateLeaf1420;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1421(Type type)
	{
		if (!(type == typeof(SolarSchoolPrizeDrawingTearView)))
		{
			return null;
		}
		return CreateLeaf1421;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1422(Type type)
	{
		if (!(type == typeof(SolarSchoolNormalRewardView)))
		{
			return null;
		}
		return CreateLeaf1422;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1423(Type type)
	{
		if (!(type == typeof(SolarSchoolLimitTimeRewardView)))
		{
			return null;
		}
		return CreateLeaf1423;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1424(Type type)
	{
		if (!(type == typeof(SolarSchoolGalleryView)))
		{
			return null;
		}
		return CreateLeaf1424;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1425(Type type)
	{
		if (!(type == typeof(SolarSchoolGalleryEndingDetailView)))
		{
			return null;
		}
		return CreateLeaf1425;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1426(Type type)
	{
		if (!(type == typeof(SolarSchoolGalleryCgDetailView)))
		{
			return null;
		}
		return CreateLeaf1426;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1427(Type type)
	{
		if (!(type == typeof(SolarSchoolGalleryOpDetailView)))
		{
			return null;
		}
		return CreateLeaf1427;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1428(Type type)
	{
		if (!(type == typeof(SolarSchoolScratchTicketView)))
		{
			return null;
		}
		return CreateLeaf1428;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1429(Type type)
	{
		if (!(type == typeof(SolarSchoolSaveView)))
		{
			return null;
		}
		return CreateLeaf1429;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1430(Type type)
	{
		if (!(type == typeof(SolarSchoolLoadingView)))
		{
			return null;
		}
		return CreateLeaf1430;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1431(Type type)
	{
		if (!(type == typeof(SolarSchoolUpgradePopupView)))
		{
			return null;
		}
		return CreateLeaf1431;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1432(Type type)
	{
		if (!(type == typeof(SolarSchoolDayChangeLoadingView)))
		{
			return null;
		}
		return CreateLeaf1432;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1433(Type type)
	{
		if (!(type == typeof(SolarSchoolLocationChangeLoadingView)))
		{
			return null;
		}
		return CreateLeaf1433;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1434(Type type)
	{
		if (!(type == typeof(SolarSchoolMonthSummaryView)))
		{
			return null;
		}
		return CreateLeaf1434;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1435(Type type)
	{
		if (!(type == typeof(PianoGameplayView)))
		{
			return null;
		}
		return CreateLeaf1435;
	}

	[MethodImpl(MethodImplOptions.NoInlining)]
	private static TUiViewCtor? ResolveLegacyLeaf1436(Type type)
	{
		if (!(type == typeof(AnimatedScreenTextView)))
		{
			return null;
		}
		return CreateLeaf1436;
	}
}
