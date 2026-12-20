using System;
using System.Collections.Generic;
using Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;
using Aki.Game.LevelGamePlay.ElementalCasket.ElementalField;
using Aki.Game.LevelGamePlay.SceneInteractEavesdrop;
using Aki.Game.LevelGamePlay.SceneInteractEntityPart.View;
using Aki.Game.LevelGamePlay.SceneInteractExplore;
using Aki.Game.LevelGamePlay.SceneInteractGraffitiPuzzle;
using Aki.Game.Module.Activity.ActivityContent.Encircle;
using Aki.Game.Module.Activity.ActivityContent.MechaSync;
using Aki.Game.Module.Activity.ActivityContent.RedNameMonster;
using Aki.Game.Module.Activity.ActivityContent.Tetris;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using Aki.Game.Module.Chronicle;
using Aki.Game.Module.Eavesdrop;
using Aki.Game.Module.MainLineProgress;
using Aki.Game.Module.VehicleSystem;
using Aki.Game.Module.WantedCriminal;
using Aki.Game.NewWorld.MechaScore;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Capability;
using CSharpScript.Game.Input;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.IosAudit;
using CSharpScript.Game.LevelFlow;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.AimLine;
using CSharpScript.Game.LevelGamePlay.AlertArea;
using CSharpScript.Game.LevelGamePlay.BigStuffedDoll;
using CSharpScript.Game.LevelGamePlay.Cipher;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay;
using CSharpScript.Game.LevelGamePlay.DigitalScreen;
using CSharpScript.Game.LevelGamePlay.DollGrabMachine;
using CSharpScript.Game.LevelGamePlay.ElementalCasket;
using CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField;
using CSharpScript.Game.LevelGamePlay.Escape;
using CSharpScript.Game.LevelGamePlay.FindSunSprite;
using CSharpScript.Game.LevelGamePlay.FishingQte;
using CSharpScript.Game.LevelGamePlay.FollowShooterHack;
using CSharpScript.Game.LevelGamePlay.GongduolaSummon;
using CSharpScript.Game.LevelGamePlay.GravityFlip;
using CSharpScript.Game.LevelGamePlay.Guarantee;
using CSharpScript.Game.LevelGamePlay.ItemInspect;
using CSharpScript.Game.LevelGamePlay.Jellyfish.FollowShooter;
using CSharpScript.Game.LevelGamePlay.LevelPickControl;
using CSharpScript.Game.LevelGamePlay.LivingCharMeteor;
using CSharpScript.Game.LevelGamePlay.NpcSequencePerform;
using CSharpScript.Game.LevelGamePlay.Parkour;
using CSharpScript.Game.LevelGamePlay.PianoGameplay;
using CSharpScript.Game.LevelGamePlay.ResetPlayer;
using CSharpScript.Game.LevelGamePlay.RideFlyingCar;
using CSharpScript.Game.LevelGamePlay.RollBlock;
using CSharpScript.Game.LevelGamePlay.SceneInteractMonsterSummon;
using CSharpScript.Game.LevelGamePlay.SeekTrace;
using CSharpScript.Game.LevelGamePlay.SignalDeviceControl;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag;
using CSharpScript.Game.LevelGamePlay.SplineMoveTask;
using CSharpScript.Game.LevelGamePlay.SunSpirit;
using CSharpScript.Game.LevelGamePlay.SundialControl;
using CSharpScript.Game.LevelGamePlay.TempActorManager;
using CSharpScript.Game.LevelGamePlay.TimeTrackControl;
using CSharpScript.Game.LevelGamePlay.TurntableControl;
using CSharpScript.Game.LevelGamePlay.UnopenedArea;
using CSharpScript.Game.LevelGamePlay.WriteLetter;
using CSharpScript.Game.Module.Activity;
using CSharpScript.Game.Module.Activity.ActivityContent.ActivityPOI;
using CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;
using CSharpScript.Game.Module.Activity.ActivityContent.CommonH5;
using CSharpScript.Game.Module.Activity.ActivityContent.Coop;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay;
using CSharpScript.Game.Module.Activity.ActivityContent.FarmGold;
using CSharpScript.Game.Module.Activity.ActivityContent.FeiXue;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Activity.ActivityContent.FlagChallenge;
using CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;
using CSharpScript.Game.Module.Activity.ActivityContent.Geograph;
using CSharpScript.Game.Module.Activity.ActivityContent.LineCross;
using CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward;
using CSharpScript.Game.Module.Activity.ActivityContent.MainLineReward;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;
using CSharpScript.Game.Module.Activity.ActivityContent.MotoDevelop;
using CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;
using CSharpScript.Game.Module.Activity.ActivityContent.Mowing;
using CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk;
using CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;
using CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball;
using CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;
using CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;
using CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;
using CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;
using CSharpScript.Game.Module.Activity.ActivityContent.RoleSkinReward;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;
using CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Activity.ActivityContent.UniversalActivity;
using CSharpScript.Game.Module.ActorFxEmote;
using CSharpScript.Game.Module.Application;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI;
using CSharpScript.Game.Module.BattleUiSet;
using CSharpScript.Game.Module.BlackScreen;
using CSharpScript.Game.Module.BossPiling;
using CSharpScript.Game.Module.CiacconaGal;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.Module.ComboTimeline;
using CSharpScript.Game.Module.Comic;
using CSharpScript.Game.Module.Common.Button;
using CSharpScript.Game.Module.Common.InputView.Controller;
using CSharpScript.Game.Module.Cook;
using CSharpScript.Game.Module.Cursor;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.DreamLink;
using CSharpScript.Game.Module.EffectSave;
using CSharpScript.Game.Module.FirstPersonTurret;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Module.Functional;
using CSharpScript.Game.Module.Gamepad;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Giant;
using CSharpScript.Game.Module.Giant.Activity;
using CSharpScript.Game.Module.HonamiStory;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemDeliver;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.JoinTeam;
using CSharpScript.Game.Module.KuroAutoCool;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.Language;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.LevelPlay;
using CSharpScript.Game.Module.Login;
using CSharpScript.Game.Module.MailBind;
using CSharpScript.Game.Module.Manufacture.Compose;
using CSharpScript.Game.Module.Manufacture.Forging;
using CSharpScript.Game.Module.Map.Controller;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.MechanismTimeline;
using CSharpScript.Game.Module.Menu;
using CSharpScript.Game.Module.Menu.SubViews.EyeProtect;
using CSharpScript.Game.Module.MingSu;
using CSharpScript.Game.Module.Movement;
using CSharpScript.Game.Module.MovieMode;
using CSharpScript.Game.Module.MusicalInstrument;
using CSharpScript.Game.Module.PerformanceExceed;
using CSharpScript.Game.Module.PermanentRogue;
using CSharpScript.Game.Module.PhantomArena;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Module.QuestMultiLine;
using CSharpScript.Game.Module.QuickHack;
using CSharpScript.Game.Module.QuickTimeAction;
using CSharpScript.Game.Module.RecallQuest;
using CSharpScript.Game.Module.ResManager;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.Roguelike;
using CSharpScript.Game.Module.RoleMorph;
using CSharpScript.Game.Module.Scan;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.Module.Season;
using CSharpScript.Game.Module.Sheriff;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Module.Skin.Tab.Weapon;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.SlidingBlocks;
using CSharpScript.Game.Module.SolarSchool;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.TowerDefenseEvent;
using CSharpScript.Game.Module.TowerDefenseUi;
using CSharpScript.Game.Module.Transport;
using CSharpScript.Game.Module.TreasureHunt;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.UiComponent.UiHomeButton;
using CSharpScript.Game.Module.VehicleStream;
using CSharpScript.Game.Module.VillageInfr;
using CSharpScript.Game.Module.WaterMask;
using CSharpScript.Game.Module.Weather;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.RegionalTerminal;
using CSharpScript.Game.Module.WuwaGo.Controller;
using CSharpScript.Game.NewWorld.Character.Common.Controller;
using CSharpScript.Game.NewWorld.Character.Monster.Controller;
using CSharpScript.Game.NewWorld.Character.Npc.Controller;
using CSharpScript.Game.NewWorld.SceneItem.Controller;
using CSharpScript.Game.NewWorld.SceneItem.StreamingTrigger;
using CSharpScript.Game.Render;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Ui.Common.HudOnlyPopup;
using CSharpScript.Game.Utils;
using CSharpScript.Game.Utils.LevelRangeDebug;
using CSharpScript.Game.World.Controller;
using Kuro.Game.Module.Audio;

public class ControllerRegister
{
	private static List<ControllerBase> Controllers = new List<ControllerBase>(545);

	private static List<ControllerBase> TickControllers = new List<ControllerBase>(94);

	public static bool CreateInstance()
	{
		Controllers.Clear();
		TickControllers.Clear();
		if (!AberrantWeatherController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AberrantWeatherController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AberrantWeatherController.Instance);
		TickControllers.Add((ControllerBase)(object)AberrantWeatherController.Instance);
		if (!AceAntiCheatController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AceAntiCheatController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AceAntiCheatController.Instance);
		TickControllers.Add((ControllerBase)(object)AceAntiCheatController.Instance);
		if (!AchievementController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AchievementController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AchievementController.Instance);
		if (!ActivityBeginnerBookController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityBeginnerBookController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityBeginnerBookController.Instance);
		if (!ActivityBlackCoastController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityBlackCoastController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityBlackCoastController.Instance);
		if (!ActivityCollectionController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityCollectionController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityCollectionController.Instance);
		if (!ActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityController.Instance);
		if (!ActivityCorniceMeetingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityCorniceMeetingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityCorniceMeetingController.Instance);
		if (!ActivityDailyAdventureController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityDailyAdventureController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityDailyAdventureController.Instance);
		if (!ActivityDangoMonopolyController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityDangoMonopolyController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityDangoMonopolyController.Instance);
		if (!ActivityDoubleRewardController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityDoubleRewardController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityDoubleRewardController.Instance);
		if (!ActivityInviteNewbieController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityInviteNewbieController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityInviteNewbieController.Instance);
		if (!ActivityLinkageController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityLinkageController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityLinkageController.Instance);
		if (!ActivityLongShanController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityLongShanController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityLongShanController.Instance);
		if (!ActivityLoopTowerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityLoopTowerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityLoopTowerController.Instance);
		if (!ActivityLordGymController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityLordGymController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityLordGymController.Instance);
		if (!ActivityMapExploreController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityMapExploreController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityMapExploreController.Instance);
		if (!ActivityMapTravelController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityMapTravelController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityMapTravelController.Instance);
		if (!ActivityMoonChasingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityMoonChasingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityMoonChasingController.Instance);
		if (!ActivityMoraleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityMoraleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityMoraleController.Instance);
		if (!ActivityMotorGiftController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityMotorGiftController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityMotorGiftController.Instance);
		if (!ActivityNewPlayerSupportActivityV2Controller.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityNewPlayerSupportActivityV2Controller 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityNewPlayerSupportActivityV2Controller.Instance);
		if (!ActivityNewPlayerSupportController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityNewPlayerSupportController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityNewPlayerSupportController.Instance);
		if (!ActivityNewbieCourseV2Controller.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityNewbieCourseV2Controller 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityNewbieCourseV2Controller.Instance);
		if (!ActivityNewcomerJourneyController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityNewcomerJourneyController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityNewcomerJourneyController.Instance);
		if (!ActivityNoviceJourneyController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityNoviceJourneyController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityNoviceJourneyController.Instance);
		if (!ActivityPhantomCollectController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityPhantomCollectController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityPhantomCollectController.Instance);
		if (!ActivityPrizeDrawingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityPrizeDrawingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityPrizeDrawingController.Instance);
		if (!ActivityRecommendController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRecommendController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityRecommendController.Instance);
		if (!ActivityRegressController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRegressController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityRegressController.Instance);
		if (!ActivityRoleGiveController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRoleGiveController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityRoleGiveController.Instance);
		if (!ActivityRoleGuideController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRoleGuideController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityRoleGuideController.Instance);
		if (!ActivityRoleTowerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRoleTowerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityRoleTowerController.Instance);
		if (!ActivityRoleTrialController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRoleTrialController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityRoleTrialController.Instance);
		if (!ActivityRunController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRunController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityRunController.Instance);
		if (!ActivityScratchTicketController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityScratchTicketController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityScratchTicketController.Instance);
		if (!ActivitySevenDaySignController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivitySevenDaySignController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivitySevenDaySignController.Instance);
		if (!ActivityShipTowerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityShipTowerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityShipTowerController.Instance);
		if (!ActivitySoarController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivitySoarController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivitySoarController.Instance);
		if (!ActivitySpring25Controller.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivitySpring25Controller 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivitySpring25Controller.Instance);
		if (!ActivityTimePointRewardController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityTimePointRewardController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityTimePointRewardController.Instance);
		if (!ActivityTowerGuideController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityTowerGuideController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityTowerGuideController.Instance);
		if (!ActivityTrapDefenseController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityTrapDefenseController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityTrapDefenseController.Instance);
		if (!ActivityTurntableController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityTurntableController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityTurntableController.Instance);
		if (!ActivityVersionPreheatController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityVersionPreheatController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityVersionPreheatController.Instance);
		if (!AdvanceNoticeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AdvanceNoticeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AdvanceNoticeController.Instance);
		if (!AdventureGuideController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AdventureGuideController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AdventureGuideController.Instance);
		if (!AdviceController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AdviceController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AdviceController.Instance);
		if (!AiModelController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AiModelController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AiModelController.Instance);
		TickControllers.Add((ControllerBase)(object)AiModelController.Instance);
		if (!ActivityArchipelagoController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Game.Module.Activity.ActivityContent.Archipelago.ActivityArchipelagoController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityArchipelagoController.Instance);
		if (!ElementalFieldCameraBlockController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.LevelGamePlay.ElementalCasket.ElementalField.ElementalFieldCameraBlockController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ElementalFieldCameraBlockController.Instance);
		TickControllers.Add((ControllerBase)(object)ElementalFieldCameraBlockController.Instance);
		if (!EavesdropInteractController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.LevelGamePlay.SceneInteractEavesdrop.EavesdropInteractController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)EavesdropInteractController.Instance);
		if (!EntityPartMultiPointViewController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.LevelGamePlay.SceneInteractEntityPart.View.EntityPartMultiPointViewController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)EntityPartMultiPointViewController.Instance);
		TickControllers.Add((ControllerBase)(object)EntityPartMultiPointViewController.Instance);
		if (!CustomExploreInteractController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.LevelGamePlay.SceneInteractExplore.CustomExploreInteractController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CustomExploreInteractController.Instance);
		if (!GraffitiPuzzleInteractController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.LevelGamePlay.SceneInteractGraffitiPuzzle.GraffitiPuzzleInteractController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GraffitiPuzzleInteractController.Instance);
		if (!ActivityEncircleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Activity.ActivityContent.Encircle.ActivityEncircleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityEncircleController.Instance);
		if (!ActivityMechaSyncController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Activity.ActivityContent.MechaSync.ActivityMechaSyncController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityMechaSyncController.Instance);
		if (!ActivityRedNameMonsterController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Activity.ActivityContent.RedNameMonster.ActivityRedNameMonsterController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityRedNameMonsterController.Instance);
		if (!ActivityTetrisController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Activity.ActivityContent.Tetris.Activity.ActivityTetrisController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityTetrisController.Instance);
		if (!TetrisController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Activity.ActivityContent.Tetris.TetrisController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TetrisController.Instance);
		if (!ChronicleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Chronicle.ChronicleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ChronicleController.Instance);
		if (!EavesdropController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Eavesdrop.EavesdropController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)EavesdropController.Instance);
		if (!MainLineProgressController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.MainLineProgress.MainLineProgressController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MainLineProgressController.Instance);
		if (!VehicleSystemController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.VehicleSystem.VehicleSystemController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)VehicleSystemController.Instance);
		if (!WantedCriminalController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.WantedCriminal.WantedCriminalController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WantedCriminalController.Instance);
		if (!MechaScoreController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.NewWorld.MechaScore.MechaScoreController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MechaScoreController.Instance);
		TickControllers.Add((ControllerBase)(object)MechaScoreController.Instance);
		if (!AndroidBackController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AndroidBackController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AndroidBackController.Instance);
		if (!AnimController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AnimController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AnimController.Instance);
		TickControllers.Add((ControllerBase)(object)AnimController.Instance);
		if (!AntiCheatController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AntiCheatController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AntiCheatController.Instance);
		if (!AoiController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AoiController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AoiController.Instance);
		if (!AppLinksController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AppLinksController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AppLinksController.Instance);
		if (!ArtemisActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ArtemisActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ArtemisActivityController.Instance);
		if (!AttachToActorController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AttachToActorController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AttachToActorController.Instance);
		if (!AvignonController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AvignonController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AvignonController.Instance);
		if (!BabelTowerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BabelTowerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BabelTowerController.Instance);
		if (!BattleLogicController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BattleLogicController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BattleLogicController.Instance);
		if (!BattlePassController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BattlePassController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BattlePassController.Instance);
		if (!BattleQteController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BattleQteController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BattleQteController.Instance);
		if (!BattleRegionController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BattleRegionController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BattleRegionController.Instance);
		if (!BeginnerCarnivalController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BeginnerCarnivalController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BeginnerCarnivalController.Instance);
		if (!BirthdayController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BirthdayController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BirthdayController.Instance);
		if (!BlackScreenFadeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BlackScreenFadeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BlackScreenFadeController.Instance);
		if (!BlackboardController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BlackboardController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BlackboardController.Instance);
		if (!BossRushController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BossRushController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BossRushController.Instance);
		if (!BpActorController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BpActorController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BpActorController.Instance);
		TickControllers.Add((ControllerBase)(object)BpActorController.Instance);
		if (!BuffController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BuffController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BuffController.Instance);
		TickControllers.Add((ControllerBase)(object)BuffController.Instance);
		if (!BuffItemControl.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BuffItemControl 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BuffItemControl.Instance);
		if (!BuildingGridController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BuildingGridController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BuildingGridController.Instance);
		if (!BulletController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BulletController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BulletController.Instance);
		TickControllers.Add((ControllerBase)(object)BulletController.Instance);
		if (!CameraController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Camera.CameraController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CameraController.Instance);
		TickControllers.Add((ControllerBase)(object)CameraController.Instance);
		if (!CameraNearClipController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Camera.CameraNearClipController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CameraNearClipController.Instance);
		if (!CapabilityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Capability.CapabilityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CapabilityController.Instance);
		TickControllers.Add((ControllerBase)(object)CapabilityController.Instance);
		if (!InputController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Input.InputController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)InputController.Instance);
		if (!InputSettingsController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.InputSetting.InputSettingsController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)InputSettingsController.Instance);
		if (!TouchUiEditController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.InputSetting.TouchUiEditController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TouchUiEditController.Instance);
		if (!IosAuditController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.IosAudit.IosAuditController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)IosAuditController.Instance);
		if (!LevelFlowController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelFlow.LevelFlowController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LevelFlowController.Instance);
		TickControllers.Add((ControllerBase)(object)LevelFlowController.Instance);
		if (!LevelAimLineController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.AimLine.LevelAimLineController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LevelAimLineController.Instance);
		if (!AlertAreaController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.AlertArea.AlertAreaController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AlertAreaController.Instance);
		TickControllers.Add((ControllerBase)(object)AlertAreaController.Instance);
		if (!BigStuffedDollController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.BigStuffedDoll.BigStuffedDollController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BigStuffedDollController.Instance);
		if (!CipherController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.Cipher.CipherController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CipherController.Instance);
		if (!DartsController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.DartsGamePlay.DartsController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DartsController.Instance);
		if (!DigitalScreenController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.DigitalScreen.DigitalScreenController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DigitalScreenController.Instance);
		if (!DollGrabMachineController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.DollGrabMachine.DollGrabMachineController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DollGrabMachineController.Instance);
		TickControllers.Add((ControllerBase)(object)DollGrabMachineController.Instance);
		if (!DollGrabShowcaseController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.DollGrabMachine.DollGrabShowcaseController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DollGrabShowcaseController.Instance);
		if (!ElementalCasketController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalCasketController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ElementalCasketController.Instance);
		if (!ElementalFieldDebugDrawController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField.ElementalFieldDebugDrawController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ElementalFieldDebugDrawController.Instance);
		TickControllers.Add((ControllerBase)(object)ElementalFieldDebugDrawController.Instance);
		if (!ElementalFieldGraphController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField.ElementalFieldGraphController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ElementalFieldGraphController.Instance);
		if (!ElementalFieldVolumeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalField.ElementalFieldVolumeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ElementalFieldVolumeController.Instance);
		if (!EscapeGameplayController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.Escape.EscapeGameplayController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)EscapeGameplayController.Instance);
		TickControllers.Add((ControllerBase)(object)EscapeGameplayController.Instance);
		if (!FindSunSpiritController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.FindSunSprite.FindSunSpiritController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FindSunSpiritController.Instance);
		if (!FishingQteController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.FishingQte.FishingQteController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FishingQteController.Instance);
		if (!FollowShooterHackController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.FollowShooterHack.FollowShooterHackController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FollowShooterHackController.Instance);
		if (!GongduolaSummonController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.GongduolaSummon.GongduolaSummonController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GongduolaSummonController.Instance);
		if (!GravityFlipController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.GravityFlip.GravityFlipController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GravityFlipController.Instance);
		if (!GuaranteeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.Guarantee.GuaranteeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GuaranteeController.Instance);
		if (!ItemInspectController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.ItemInspect.ItemInspectController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ItemInspectController.Instance);
		if (!JellyfishFollowShooterController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.Jellyfish.FollowShooter.JellyfishFollowShooterController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)JellyfishFollowShooterController.Instance);
		if (!LevelGamePlayController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.LevelGamePlayController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LevelGamePlayController.Instance);
		TickControllers.Add((ControllerBase)(object)LevelGamePlayController.Instance);
		if (!LevelGeneralController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.LevelGeneralController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LevelGeneralController.Instance);
		TickControllers.Add((ControllerBase)(object)LevelGeneralController.Instance);
		if (!LevelPickInteractController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.LevelPickControl.LevelPickInteractController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LevelPickInteractController.Instance);
		TickControllers.Add((ControllerBase)(object)LevelPickInteractController.Instance);
		if (!LivingCharMeteorController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.LivingCharMeteor.LivingCharMeteorController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LivingCharMeteorController.Instance);
		if (!NpcSequencePerformController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.NpcSequencePerform.NpcSequencePerformController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)NpcSequencePerformController.Instance);
		if (!ParkourController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.Parkour.ParkourController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ParkourController.Instance);
		if (!PianoGameplayController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.PianoGameplay.PianoGameplayController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PianoGameplayController.Instance);
		TickControllers.Add((ControllerBase)(object)PianoGameplayController.Instance);
		if (!ResetPlayerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.ResetPlayer.ResetPlayerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ResetPlayerController.Instance);
		if (!RideFlyingCarController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.RideFlyingCar.RideFlyingCarController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RideFlyingCarController.Instance);
		if (!RollBlockController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.RollBlock.RollBlockController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RollBlockController.Instance);
		if (!MonsterSummonInteractController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.SceneInteractMonsterSummon.MonsterSummonInteractController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MonsterSummonInteractController.Instance);
		if (!SeekTraceController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.SeekTrace.SeekTraceController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SeekTraceController.Instance);
		if (!SignalDeviceController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.SignalDeviceControl.SignalDeviceController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SignalDeviceController.Instance);
		if (!SplineConstrainedDragController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.SplineConstrainedDragController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SplineConstrainedDragController.Instance);
		TickControllers.Add((ControllerBase)(object)SplineConstrainedDragController.Instance);
		if (!SplineMoveTaskController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.SplineMoveTask.SplineMoveTaskController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SplineMoveTaskController.Instance);
		TickControllers.Add((ControllerBase)(object)SplineMoveTaskController.Instance);
		if (!SunSpiritController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SunSpiritController.Instance);
		TickControllers.Add((ControllerBase)(object)SunSpiritController.Instance);
		if (!SundialControlController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.SundialControl.SundialControlController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SundialControlController.Instance);
		if (!TempActorController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.TempActorManager.TempActorController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TempActorController.Instance);
		if (!TimeTrackController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.TimeTrackControl.TimeTrackController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TimeTrackController.Instance);
		if (!TurntableControlController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.TurntableControl.TurntableControlController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TurntableControlController.Instance);
		if (!UnopenedAreaController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.UnopenedArea.UnopenedAreaController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)UnopenedAreaController.Instance);
		TickControllers.Add((ControllerBase)(object)UnopenedAreaController.Instance);
		if (!WriteLetterController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.WriteLetter.WriteLetterController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WriteLetterController.Instance);
		if (!ActivityPoiController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.ActivityPOI.ActivityPoiController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityPoiController.Instance);
		if (!AnniversaryActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Anniversary.AnniversaryActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AnniversaryActivityController.Instance);
		if (!CommonH5Controller.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.CommonH5.CommonH5Controller 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CommonH5Controller.Instance);
		if (!CoopActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Coop.CoopActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CoopActivityController.Instance);
		if (!AdamSmasherController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk.AdamSmasherController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AdamSmasherController.Instance);
		if (!CyberPunkController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk.CyberPunkController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CyberPunkController.Instance);
		if (!ActivityDangoBrawlController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.ActivityDangoBrawlController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityDangoBrawlController.Instance);
		if (!ActivityDirectTrainController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.ActivityDirectTrainController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityDirectTrainController.Instance);
		if (!DirectTrainActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity.DirectTrainActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DirectTrainActivityController.Instance);
		if (!DropCatchActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.DropCatchActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DropCatchActivityController.Instance);
		if (!DropCatchGameplayController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.Gameplay.DropCatchGameplayController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DropCatchGameplayController.Instance);
		if (!FarmGoldController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.FarmGold.FarmGoldController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FarmGoldController.Instance);
		if (!ActivityFeiXuePreheatController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.FeiXue.ActivityFeiXuePreheatController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityFeiXuePreheatController.Instance);
		if (!ActivityFishingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Fishing.ActivityFishingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityFishingController.Instance);
		if (!FishingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FishingController.Instance);
		if (!ActivityFlagChallengeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.FlagChallenge.ActivityFlagChallengeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityFlagChallengeController.Instance);
		if (!ActivityFunPlayController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.FunPlay.ActivityFunPlayController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityFunPlayController.Instance);
		if (!ActivityGeographController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Geograph.ActivityGeographController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityGeographController.Instance);
		if (!LineCrossActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.LineCross.LineCrossActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LineCrossActivityController.Instance);
		if (!LinkageRewardActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward.LinkageRewardActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LinkageRewardActivityController.Instance);
		if (!ActivityMainLineRewardController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MainLineReward.ActivityMainLineRewardController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityMainLineRewardController.Instance);
		if (!ActivityMatchThreeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity.ActivityMatchThreeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityMatchThreeController.Instance);
		if (!MatchThreeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.MatchThreeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MatchThreeController.Instance);
		if (!MoonSignInController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn.MoonSignInController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MoonSignInController.Instance);
		if (!ActivityMotorDevelopController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MotoDevelop.ActivityMotorDevelopController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityMotorDevelopController.Instance);
		if (!ActivityMotorLinkageController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage.ActivityMotorLinkageController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityMotorLinkageController.Instance);
		if (!MotorDecalLinkController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink.MotorDecalLinkController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MotorDecalLinkController.Instance);
		if (!MotorFightController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MotorFightController.Instance);
		if (!MotorParkourController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour.MotorParkourController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MotorParkourController.Instance);
		if (!ActivityMowingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Mowing.ActivityMowingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityMowingController.Instance);
		if (!ActivityMowingRiskController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MowingRisk.ActivityMowingRiskController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityMowingRiskController.Instance);
		if (!MultiMotorController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor.MultiMotorController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MultiMotorController.Instance);
		if (!NewbieMainController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain.NewbieMainController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)NewbieMainController.Instance);
		if (!PinballController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Pinball.PinballController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PinballController.Instance);
		if (!ActivityPreWarmController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.PreWarm.ActivityPreWarmController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityPreWarmController.Instance);
		if (!ActivityRealmBetweenController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween.ActivityRealmBetweenController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityRealmBetweenController.Instance);
		if (!RhythmShipController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.RhythmShipController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RhythmShipController.Instance);
		if (!ActivityRoadBookController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.RoadBook.ActivityRoadBookController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityRoadBookController.Instance);
		if (!ActivityRoleSkinRewardController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.RoleSkinReward.ActivityRoleSkinRewardController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityRoleSkinRewardController.Instance);
		if (!ActivityRogueController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity.ActivityRogueController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityRogueController.Instance);
		if (!RoverlikeActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RoverlikeActivityController.Instance);
		if (!RoverlikeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RoverlikeController.Instance);
		if (!ActivitySolarSpeedController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed.ActivitySolarSpeedController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivitySolarSpeedController.Instance);
		if (!SpringManorController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SpringManorController.Instance);
		if (!TotalTopUpController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp.TotalTopUpController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TotalTopUpController.Instance);
		if (!ActivityUniversalController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.UniversalActivity.ActivityUniversalController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityUniversalController.Instance);
		if (!GuQinActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.GuQinActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GuQinActivityController.Instance);
		if (!ActorFxEmoteController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.ActorFxEmote.ActorFxEmoteController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActorFxEmoteController.Instance);
		if (!ApplicationController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Application.ApplicationController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ApplicationController.Instance);
		if (!AreaController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Area.AreaController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AreaController.Instance);
		TickControllers.Add((ControllerBase)(object)AreaController.Instance);
		if (!GameAudioController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Audio.GameAudioController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GameAudioController.Instance);
		TickControllers.Add((ControllerBase)(object)GameAudioController.Instance);
		if (!AutoPilotController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.AutoPilot.AutoPilotController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AutoPilotController.Instance);
		TickControllers.Add((ControllerBase)(object)AutoPilotController.Instance);
		if (!BattleLinkController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Battle.BattleLinkController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BattleLinkController.Instance);
		if (!BattleScoreController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Battle.BattleScoreController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BattleScoreController.Instance);
		if (!FlagChallengeBattleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Battle.FlagChallengeBattleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FlagChallengeBattleController.Instance);
		if (!MoraleBattleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Battle.MoraleBattleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MoraleBattleController.Instance);
		if (!SkillCdController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Battle.SkillCdController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SkillCdController.Instance);
		TickControllers.Add((ControllerBase)(object)SkillCdController.Instance);
		if (!BattleUiControl.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.BattleUi.BattleUiControl 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BattleUiControl.Instance);
		if (!BattleUiDataControl.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.BattleUi.BattleUiDataControl 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BattleUiDataControl.Instance);
		if (!BattleViewDynamicUIController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.BattleUi.BattleViewDynamicUI.BattleViewDynamicUIController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BattleViewDynamicUIController.Instance);
		if (!BattleUiSetController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.BattleUiSet.BattleUiSetController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BattleUiSetController.Instance);
		if (!BlackScreenController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.BlackScreen.BlackScreenController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BlackScreenController.Instance);
		if (!BossPilingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.BossPiling.BossPilingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)BossPilingController.Instance);
		if (!CiacconaGalController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.CiacconaGal.CiacconaGalController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CiacconaGalController.Instance);
		TickControllers.Add((ControllerBase)(object)CiacconaGalController.Instance);
		if (!CombatMessageController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.CombatMessage.CombatMessageController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CombatMessageController.Instance);
		TickControllers.Add((ControllerBase)(object)CombatMessageController.Instance);
		if (!SkillMessageController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.CombatMessage.SkillMessageController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SkillMessageController.Instance);
		if (!ComboTimelineReplayController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.ComboTimeline.ComboTimelineReplayController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ComboTimelineReplayController.Instance);
		TickControllers.Add((ControllerBase)(object)ComboTimelineReplayController.Instance);
		if (!ComicController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Comic.ComicController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ComicController.Instance);
		if (!ButtonStateController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Common.Button.ButtonStateController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ButtonStateController.Instance);
		if (!CommonInputViewController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Common.InputView.Controller.CommonInputViewController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CommonInputViewController.Instance);
		if (!CookController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Cook.CookController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CookController.Instance);
		if (!CursorController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Cursor.CursorController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CursorController.Instance);
		if (!DeadReviveController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.DeadRevive.DeadReviveController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DeadReviveController.Instance);
		if (!DreamLinkController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.DreamLink.DreamLinkController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DreamLinkController.Instance);
		if (!EffectSaveController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.EffectSave.EffectSaveController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)EffectSaveController.Instance);
		if (!FirstPersonTurretController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.FirstPersonTurret.FirstPersonTurretController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FirstPersonTurretController.Instance);
		if (!FlagChallengeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.FlagChallenge.FlagChallengeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FlagChallengeController.Instance);
		if (!FunctionController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Functional.FunctionController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FunctionController.Instance);
		if (!GamepadController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Gamepad.GamepadController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GamepadController.Instance);
		if (!GenericPromptController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.GenericPrompt.GenericPromptController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GenericPromptController.Instance);
		if (!GiantActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Giant.Activity.GiantActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GiantActivityController.Instance);
		if (!GiantController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Giant.GiantController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GiantController.Instance);
		if (!HonamiStoryController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.HonamiStory.HonamiStoryController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)HonamiStoryController.Instance);
		if (!InfrastructureController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Infrastructure.InfrastructureController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)InfrastructureController.Instance);
		if (!ExchangeRewardController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.InstanceDungeon.ExchangeReward.ExchangeRewardController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ExchangeRewardController.Instance);
		if (!InstanceDungeonController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)InstanceDungeonController.Instance);
		if (!InstanceDungeonEntranceController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonEntranceController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)InstanceDungeonEntranceController.Instance);
		if (!InstanceDungeonGuideController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonGuideController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)InstanceDungeonGuideController.Instance);
		if (!InteractionController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Interaction.InteractionController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)InteractionController.Instance);
		if (!ItemController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Item.ItemController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ItemController.Instance);
		if (!ItemDeliverController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.ItemDeliver.ItemDeliverController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ItemDeliverController.Instance);
		if (!ItemRewardController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.ItemReward.ItemRewardController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ItemRewardController.Instance);
		if (!JoinTeamController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.JoinTeam.JoinTeamController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)JoinTeamController.Instance);
		if (!KuroAutoCoolController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.KuroAutoCool.KuroAutoCoolController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)KuroAutoCoolController.Instance);
		TickControllers.Add((ControllerBase)(object)KuroAutoCoolController.Instance);
		if (!KurotatoActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Kurotato.KurotatoActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)KurotatoActivityController.Instance);
		if (!KurotatoController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Kurotato.KurotatoController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)KurotatoController.Instance);
		if (!LanguageController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Language.LanguageController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LanguageController.Instance);
		if (!LevelLoadingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.LevelLoading.LevelLoadingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LevelLoadingController.Instance);
		TickControllers.Add((ControllerBase)(object)LevelLoadingController.Instance);
		if (!LoopTeleportVolumeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.LevelPlay.LoopTeleportVolumeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LoopTeleportVolumeController.Instance);
		TickControllers.Add((ControllerBase)(object)LoopTeleportVolumeController.Instance);
		if (!LoginGatewayController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Login.LoginGatewayController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LoginGatewayController.Instance);
		if (!MailBindController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MailBind.MailBindController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MailBindController.Instance);
		if (!ComposeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Manufacture.Compose.ComposeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ComposeController.Instance);
		if (!ForgingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Manufacture.Forging.ForgingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ForgingController.Instance);
		if (!MapController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Map.Controller.MapController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MapController.Instance);
		if (!MapRogueController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MapRogue.MapRogueController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MapRogueController.Instance);
		if (!MechanismTimelineController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MechanismTimeline.MechanismTimelineController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MechanismTimelineController.Instance);
		if (!MenuController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Menu.MenuController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MenuController.Instance);
		if (!EyeProtectController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Menu.SubViews.EyeProtect.EyeProtectController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)EyeProtectController.Instance);
		if (!MingSuController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MingSu.MingSuController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MingSuController.Instance);
		if (!MoveTriggerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Movement.MoveTriggerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MoveTriggerController.Instance);
		if (!MovieModeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MovieMode.MovieModeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MovieModeController.Instance);
		TickControllers.Add((ControllerBase)(object)MovieModeController.Instance);
		if (!MusicalInstrumentController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MusicalInstrument.MusicalInstrumentController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MusicalInstrumentController.Instance);
		if (!PerfExceedFramework.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.PerformanceExceed.PerfExceedFramework 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PerfExceedFramework.Instance);
		if (!ActivityPermanentRogueController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.PermanentRogue.ActivityPermanentRogueController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ActivityPermanentRogueController.Instance);
		if (!PhantomArenaBattleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.PhantomArena.PhantomArenaBattleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PhantomArenaBattleController.Instance);
		if (!PhantomArenaController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.PhantomArena.PhantomArenaController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PhantomArenaController.Instance);
		if (!PhantomArenaGuideController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.PhantomArena.PhantomArenaGuideController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PhantomArenaGuideController.Instance);
		if (!AnimatedScreenTextController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.AnimatedScreenTextController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)AnimatedScreenTextController.Instance);
		if (!FlowController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.Flow.FlowController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FlowController.Instance);
		TickControllers.Add((ControllerBase)(object)FlowController.Instance);
		if (!PlotBlendController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.PlotBlendController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PlotBlendController.Instance);
		if (!PlotCaptionImageController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.PlotCaptionImageController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PlotCaptionImageController.Instance);
		if (!PlotController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.PlotController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PlotController.Instance);
		TickControllers.Add((ControllerBase)(object)PlotController.Instance);
		if (!SequenceController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.Sequence.SequenceController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SequenceController.Instance);
		TickControllers.Add((ControllerBase)(object)SequenceController.Instance);
		if (!QuestMultiLineController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)QuestMultiLineController.Instance);
		if (!QuickHackController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.QuickHack.QuickHackController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)QuickHackController.Instance);
		if (!QtaController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.QuickTimeAction.QtaController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)QtaController.Instance);
		if (!RecallQuestController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.RecallQuest.RecallQuestController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RecallQuestController.Instance);
		if (!ResourceManagerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.ResManager.ResourceManagerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ResourceManagerController.Instance);
		TickControllers.Add((ControllerBase)(object)ResourceManagerController.Instance);
		if (!RewardController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Reward.RewardController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RewardController.Instance);
		if (!RogueBattleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.RogueBattle.RogueBattleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RogueBattleController.Instance);
		if (!RoguelikeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Roguelike.RoguelikeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RoguelikeController.Instance);
		if (!RoleMorphController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.RoleMorph.RoleMorphController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RoleMorphController.Instance);
		if (!ScanController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Scan.ScanController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ScanController.Instance);
		TickControllers.Add((ControllerBase)(object)ScanController.Instance);
		if (!SeamlessTravelController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SeamlessTravel.SeamlessTravelController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SeamlessTravelController.Instance);
		TickControllers.Add((ControllerBase)(object)SeamlessTravelController.Instance);
		if (!SeasonController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Season.SeasonController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SeasonController.Instance);
		TickControllers.Add((ControllerBase)(object)SeasonController.Instance);
		if (!SheriffController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Sheriff.SheriffController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SheriffController.Instance);
		if (!SkillButtonUiController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SkillButtonUi.SkillButtonUiController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SkillButtonUiController.Instance);
		if (!WeaponSkinController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Skin.Tab.Weapon.WeaponSkinController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WeaponSkinController.Instance);
		if (!SkipInterfaceController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SkipInterface.SkipInterfaceController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SkipInterfaceController.Instance);
		if (!SlidingBlocksController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SlidingBlocks.SlidingBlocksController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SlidingBlocksController.Instance);
		TickControllers.Add((ControllerBase)(object)SlidingBlocksController.Instance);
		if (!SolarSchoolController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SolarSchool.SolarSchoolController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SolarSchoolController.Instance);
		if (!TeleportController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Teleport.TeleportController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TeleportController.Instance);
		TickControllers.Add((ControllerBase)(object)TeleportController.Instance);
		if (!TowerDefenseEventController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.TowerDefenseEvent.TowerDefenseEventController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TowerDefenseEventController.Instance);
		TickControllers.Add((ControllerBase)(object)TowerDefenseEventController.Instance);
		if (!TowerDefenseUiController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.TowerDefenseUi.TowerDefenseUiController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TowerDefenseUiController.Instance);
		TickControllers.Add((ControllerBase)(object)TowerDefenseUiController.Instance);
		if (!TransportNetworkController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Transport.TransportNetworkController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TransportNetworkController.Instance);
		if (!TreasureHuntController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.TreasureHunt.TreasureHuntController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TreasureHuntController.Instance);
		if (!UiCameraController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.UiCamera.UiCameraController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)UiCameraController.Instance);
		if (!HomeBtnController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.UiComponent.UiHomeButton.HomeBtnController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)HomeBtnController.Instance);
		if (!VehicleStreamController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.VehicleStream.VehicleStreamController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)VehicleStreamController.Instance);
		TickControllers.Add((ControllerBase)(object)VehicleStreamController.Instance);
		if (!VillageInfrController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.VillageInfr.VillageInfrController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)VillageInfrController.Instance);
		if (WaterMaskView.ShouldRegister())
		{
			if (!WaterMaskView.CreateInstance())
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.WaterMask.WaterMaskView 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
				return false;
			}
			Controllers.Add((ControllerBase)(object)WaterMaskView.Instance);
		}
		if (!WeatherController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Weather.WeatherController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WeatherController.Instance);
		if (!RegionalTerminalController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.WorldMap.RegionalTerminal.RegionalTerminalController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RegionalTerminalController.Instance);
		if (!WorldMapController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.WorldMap.WorldMapController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WorldMapController.Instance);
		if (!WuWaGoController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.WuwaGo.Controller.WuWaGoController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WuWaGoController.Instance);
		TickControllers.Add((ControllerBase)(object)WuWaGoController.Instance);
		if (!CharacterEmotionBubbleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.Character.Common.Controller.CharacterEmotionBubbleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CharacterEmotionBubbleController.Instance);
		if (!CharacterLevelSeqController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.Character.Common.Controller.CharacterLevelSeqController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CharacterLevelSeqController.Instance);
		if (!CharacterRailSlideController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.Character.Common.Controller.CharacterRailSlideController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CharacterRailSlideController.Instance);
		if (!MonsterGroupEcologyController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.Character.Monster.Controller.MonsterGroupEcologyController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MonsterGroupEcologyController.Instance);
		TickControllers.Add((ControllerBase)(object)MonsterGroupEcologyController.Instance);
		if (!NpcOutlookController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.Character.Npc.Controller.NpcOutlookController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)NpcOutlookController.Instance);
		if (!NpcTimetableController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.Character.Npc.Controller.NpcTimetableController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)NpcTimetableController.Instance);
		if (!ChargeSlashGameplayController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Controller.ChargeSlashGameplayController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ChargeSlashGameplayController.Instance);
		TickControllers.Add((ControllerBase)(object)ChargeSlashGameplayController.Instance);
		if (!FlyingFeatherController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Controller.FlyingFeatherController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FlyingFeatherController.Instance);
		TickControllers.Add((ControllerBase)(object)FlyingFeatherController.Instance);
		if (!GravityHookController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Controller.GravityHookController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GravityHookController.Instance);
		if (!PortalController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Controller.PortalController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PortalController.Instance);
		if (!PortalRenderController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Controller.PortalRenderController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PortalRenderController.Instance);
		TickControllers.Add((ControllerBase)(object)PortalRenderController.Instance);
		if (!SceneItemBuffController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Controller.SceneItemBuffController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SceneItemBuffController.Instance);
		if (!SceneItemGraphController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Controller.SceneItemGraphController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SceneItemGraphController.Instance);
		if (!SceneItemMoveController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Controller.SceneItemMoveController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SceneItemMoveController.Instance);
		if (!SlashGameplayController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Controller.SlashGameplayController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SlashGameplayController.Instance);
		if (!SceneItemStreamingTriggerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.StreamingTrigger.SceneItemStreamingTriggerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SceneItemStreamingTriggerController.Instance);
		if (!RenderModuleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Render.RenderModuleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RenderModuleController.Instance);
		if (!ServerStorageController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.ServerStorage.ServerStorageController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ServerStorageController.Instance);
		if (!HudOnlyPopupController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Ui.Common.HudOnlyPopup.HudOnlyPopupController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)HudOnlyPopupController.Instance);
		if (!InputDistributeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Ui.InputDistributeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)InputDistributeController.Instance);
		if (!LguiEventSystemController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Ui.LguiEventSystemController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LguiEventSystemController.Instance);
		if (!SceneUiController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Ui.SceneUiController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SceneUiController.Instance);
		if (!UiAudioSystem.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Ui.UiAudioSystem 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)UiAudioSystem.Instance);
		if (!CombatDebugController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Utils.CombatDebugController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CombatDebugController.Instance);
		if (!LevelRangeDebugDrawController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Utils.LevelRangeDebug.LevelRangeDebugDrawController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LevelRangeDebugDrawController.Instance);
		if (!ComponentForceTickController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.World.Controller.ComponentForceTickController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ComponentForceTickController.Instance);
		TickControllers.Add((ControllerBase)(object)ComponentForceTickController.Instance);
		if (!LowMemoryScalabilityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.World.Controller.LowMemoryScalabilityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LowMemoryScalabilityController.Instance);
		if (!MultiInteractionActorController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.World.Controller.MultiInteractionActorController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MultiInteractionActorController.Instance);
		TickControllers.Add((ControllerBase)(object)MultiInteractionActorController.Instance);
		if (!ServerGmController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.World.Controller.ServerGmController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ServerGmController.Instance);
		if (!SneakController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.World.Controller.SneakController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SneakController.Instance);
		if (!SubLevelController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.World.Controller.SubLevelController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SubLevelController.Instance);
		if (!SyncSplineMoveController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.World.Controller.SyncSplineMoveController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SyncSplineMoveController.Instance);
		if (!UpdateRateOptimizeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.World.Controller.UpdateRateOptimizeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)UpdateRateOptimizeController.Instance);
		TickControllers.Add((ControllerBase)(object)UpdateRateOptimizeController.Instance);
		if (!CalabashController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CalabashController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CalabashController.Instance);
		if (!CalabashSkinController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CalabashSkinController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CalabashSkinController.Instance);
		if (!CdKeyInputController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CdKeyInputController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CdKeyInputController.Instance);
		if (!ChannelController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ChannelController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ChannelController.Instance);
		if (!CharacterController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CharacterController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CharacterController.Instance);
		TickControllers.Add((ControllerBase)(object)CharacterController.Instance);
		if (!CharacterShadowController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CharacterShadowController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CharacterShadowController.Instance);
		TickControllers.Add((ControllerBase)(object)CharacterShadowController.Instance);
		if (!ChatController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ChatController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ChatController.Instance);
		if (!ChessController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ChessController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ChessController.Instance);
		if (!CiacconaActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CiacconaActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CiacconaActivityController.Instance);
		if (!CombatDebugDrawController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CombatDebugDrawController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CombatDebugDrawController.Instance);
		if (!ComboTeachingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ComboTeachingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ComboTeachingController.Instance);
		if (!CommonQteController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CommonQteController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CommonQteController.Instance);
		if (!CommonSuccessController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CommonSuccessController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CommonSuccessController.Instance);
		if (!ConfirmBoxController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ConfirmBoxController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ConfirmBoxController.Instance);
		if (!ConsoleParallelVersionController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ConsoleParallelVersionController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ConsoleParallelVersionController.Instance);
		if (!ControlScreenController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ControlScreenController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ControlScreenController.Instance);
		if (!CooperationController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CooperationController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CooperationController.Instance);
		if (!CrashCollectionController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CrashCollectionController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CrashCollectionController.Instance);
		if (!CreateCharacterController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CreateCharacterController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CreateCharacterController.Instance);
		if (!CreatureController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CreatureController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CreatureController.Instance);
		if (!CreatureGroupController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CreatureGroupController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CreatureGroupController.Instance);
		if (!CrowdAiController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CrowdAiController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CrowdAiController.Instance);
		TickControllers.Add((ControllerBase)(object)CrowdAiController.Instance);
		if (!CumulativeShopController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CumulativeShopController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)CumulativeShopController.Instance);
		if (!DailyActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DailyActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DailyActivityController.Instance);
		if (!DailyAdventureTaskController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DailyAdventureTaskController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DailyAdventureTaskController.Instance);
		if (!DamageUiController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DamageUiController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DamageUiController.Instance);
		TickControllers.Add((ControllerBase)(object)DamageUiController.Instance);
		if (!DangoAbyssActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DangoAbyssActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DangoAbyssActivityController.Instance);
		if (!DangoAbyssController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DangoAbyssController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DangoAbyssController.Instance);
		if (!DangoGlobalController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DangoGlobalController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DangoGlobalController.Instance);
		if (!DeadEyeModeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DeadEyeModeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DeadEyeModeController.Instance);
		if (!DiceGameController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DiceGameController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DiceGameController.Instance);
		if (!DiceGameMatchController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DiceGameMatchController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DiceGameMatchController.Instance);
		if (!DrinksController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DrinksController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DrinksController.Instance);
		if (!DynamicFlowController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DynamicFlowController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)DynamicFlowController.Instance);
		if (!EffectAudioController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::EffectAudioController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)EffectAudioController.Instance);
		TickControllers.Add((ControllerBase)(object)EffectAudioController.Instance);
		if (!EnvironmentalPerceptionController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::EnvironmentalPerceptionController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)EnvironmentalPerceptionController.Instance);
		TickControllers.Add((ControllerBase)(object)EnvironmentalPerceptionController.Instance);
		if (!ErrorCodeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ErrorCodeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ErrorCodeController.Instance);
		if (!ExploreLevelController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ExploreLevelController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ExploreLevelController.Instance);
		if (!ExploreProgressController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ExploreProgressController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ExploreProgressController.Instance);
		if (!ExpressionTreeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ExpressionTreeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ExpressionTreeController.Instance);
		if (!FadeBackgroundController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FadeBackgroundController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FadeBackgroundController.Instance);
		if (!FeedbackRewardController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FeedbackRewardController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FeedbackRewardController.Instance);
		if (!FightPhotoController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FightPhotoController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FightPhotoController.Instance);
		if (!FilterSettingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FilterSettingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FilterSettingController.Instance);
		if (!FilterSortController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FilterSortController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FilterSortController.Instance);
		if (!FloroRanchController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FloroRanchController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FloroRanchController.Instance);
		if (!FlySkinController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FlySkinController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FlySkinController.Instance);
		if (!FormationAttributeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FormationAttributeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FormationAttributeController.Instance);
		TickControllers.Add((ControllerBase)(object)FormationAttributeController.Instance);
		if (!FormationController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FormationController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FormationController.Instance);
		if (!FormationDataController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FormationDataController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FormationDataController.Instance);
		TickControllers.Add((ControllerBase)(object)FormationDataController.Instance);
		if (!FormationEditSortController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FormationEditSortController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FormationEditSortController.Instance);
		if (!FormationViewDragController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FormationViewDragController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FormationViewDragController.Instance);
		if (!FragmentMemoryActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FragmentMemoryActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FragmentMemoryActivityController.Instance);
		if (!FragmentMemoryController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FragmentMemoryController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FragmentMemoryController.Instance);
		if (!FreezeOnSightController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FreezeOnSightController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FreezeOnSightController.Instance);
		TickControllers.Add((ControllerBase)(object)FreezeOnSightController.Instance);
		if (!FriendController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FriendController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FriendController.Instance);
		if (!FullScreenEffectController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FullScreenEffectController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FullScreenEffectController.Instance);
		if (!FurnitureController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FurnitureController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)FurnitureController.Instance);
		if (!GachaAccumulateController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GachaAccumulateController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GachaAccumulateController.Instance);
		if (!GachaController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GachaController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GachaController.Instance);
		if (!GameBudgetController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GameBudgetController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GameBudgetController.Instance);
		if (!GameModeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GameModeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GameModeController.Instance);
		TickControllers.Add((ControllerBase)(object)GameModeController.Instance);
		if (!GamePingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GamePingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GamePingController.Instance);
		if (!GameSettingsController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GameSettingsController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GameSettingsController.Instance);
		if (!GamepadLogReportController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GamepadLogReportController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GamepadLogReportController.Instance);
		if (!GamepadWirelessTipController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GamepadWirelessTipController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GamepadWirelessTipController.Instance);
		if (!GeneralLogicTreeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GeneralLogicTreeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GeneralLogicTreeController.Instance);
		if (!GolemHackingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GolemHackingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GolemHackingController.Instance);
		if (!GreatSwordController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GreatSwordController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GreatSwordController.Instance);
		if (!GuessJokerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GuessJokerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GuessJokerController.Instance);
		if (!GuideController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GuideController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)GuideController.Instance);
		if (!HandBookController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::HandBookController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)HandBookController.Instance);
		if (!HelpController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::HelpController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)HelpController.Instance);
		if (!HideActorController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::HideActorController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)HideActorController.Instance);
		TickControllers.Add((ControllerBase)(object)HideActorController.Instance);
		if (!HierarchyLoadingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::HierarchyLoadingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)HierarchyLoadingController.Instance);
		if (!HoldingHandsController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::HoldingHandsController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)HoldingHandsController.Instance);
		if (!HudUnitController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::HudUnitController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)HudUnitController.Instance);
		TickControllers.Add((ControllerBase)(object)HudUnitController.Instance);
		if (!IdlePerformController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::IdlePerformController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)IdlePerformController.Instance);
		TickControllers.Add((ControllerBase)(object)IdlePerformController.Instance);
		if (!InfluenceReputationController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InfluenceReputationController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)InfluenceReputationController.Instance);
		if (!InfoDisplayController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InfoDisplayController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)InfoDisplayController.Instance);
		if (!InstanceGameplayModeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InstanceGameplayModeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)InstanceGameplayModeController.Instance);
		if (!InventoryController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InventoryController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)InventoryController.Instance);
		if (!InventoryGiftController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InventoryGiftController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)InventoryGiftController.Instance);
		if (!ItemExchangeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ItemExchangeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ItemExchangeController.Instance);
		if (!ItemHintController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ItemHintController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ItemHintController.Instance);
		TickControllers.Add((ControllerBase)(object)ItemHintController.Instance);
		if (!WeaponEnvInteractionAudioController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Kuro.Game.Module.Audio.WeaponEnvInteractionAudioController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WeaponEnvInteractionAudioController.Instance);
		if (!KuroFastCollisionController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::KuroFastCollisionController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)KuroFastCollisionController.Instance);
		if (!KuroPerformanceController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::KuroPerformanceController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)KuroPerformanceController.Instance);
		TickControllers.Add((ControllerBase)(object)KuroPerformanceController.Instance);
		if (!KuroPushController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::KuroPushController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)KuroPushController.Instance);
		if (!KuroSdkController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::KuroSdkController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)KuroSdkController.Instance);
		if (!KuroSimpleCombatController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::KuroSimpleCombatController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)KuroSimpleCombatController.Instance);
		TickControllers.Add((ControllerBase)(object)KuroSimpleCombatController.Instance);
		if (!LevelPlayController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LevelPlayController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LevelPlayController.Instance);
		TickControllers.Add((ControllerBase)(object)LevelPlayController.Instance);
		if (!LevelPlayReportController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LevelPlayReportController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LevelPlayReportController.Instance);
		if (!LevelUpController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LevelUpController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LevelUpController.Instance);
		if (!LifePointDrawActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LifePointDrawActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LifePointDrawActivityController.Instance);
		if (!LoadMapController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LoadMapController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LoadMapController.Instance);
		if (!LoadingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LoadingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LoadingController.Instance);
		if (!LogController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LogController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LogController.Instance);
		if (!LogReportController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LogReportController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LogReportController.Instance);
		if (!LoginController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LoginController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LoginController.Instance);
		if (!LoginServerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LoginServerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LoginServerController.Instance);
		if (!LordGymController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LordGymController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)LordGymController.Instance);
		if (!MailController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MailController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MailController.Instance);
		if (!MainRoleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MainRoleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MainRoleController.Instance);
		if (!MapExploreToolController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MapExploreToolController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MapExploreToolController.Instance);
		if (!MarqueeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MarqueeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MarqueeController.Instance);
		if (!MechaAudioController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MechaAudioController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MechaAudioController.Instance);
		TickControllers.Add((ControllerBase)(object)MechaAudioController.Instance);
		if (!MechaController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MechaController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MechaController.Instance);
		if (!MechaSystemController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MechaSystemController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MechaSystemController.Instance);
		if (!MeshStreamController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MeshStreamController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MeshStreamController.Instance);
		TickControllers.Add((ControllerBase)(object)MeshStreamController.Instance);
		if (!MonsterGroupPatrolController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MonsterGroupPatrolController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MonsterGroupPatrolController.Instance);
		TickControllers.Add((ControllerBase)(object)MonsterGroupPatrolController.Instance);
		if (!MonthCardController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MonthCardController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MonthCardController.Instance);
		if (!MoonChasingController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MoonChasingController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MoonChasingController.Instance);
		if (!MoraleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MoraleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MoraleController.Instance);
		if (!MotionController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MotionController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MotionController.Instance);
		if (!MotorcycleDevelopController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MotorcycleDevelopController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MotorcycleDevelopController.Instance);
		if (!MotorcycleDiyController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MotorcycleDiyController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MotorcycleDiyController.Instance);
		if (!MotorcycleMusicPlayerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MotorcycleMusicPlayerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MotorcycleMusicPlayerController.Instance);
		if (!MovementLockController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MovementLockController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MovementLockController.Instance);
		if (!MowingTowerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MowingTowerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)MowingTowerController.Instance);
		if (!NpcPerformController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::NpcPerformController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)NpcPerformController.Instance);
		if (!NpcVehicleRiderController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::NpcVehicleRiderController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)NpcVehicleRiderController.Instance);
		if (!OnlineController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::OnlineController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)OnlineController.Instance);
		TickControllers.Add((ControllerBase)(object)OnlineController.Instance);
		if (!OpenHarmonySdkController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::OpenHarmonySdkController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)OpenHarmonySdkController.Instance);
		if (!PanelQteController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PanelQteController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PanelQteController.Instance);
		if (!PanoramicController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PanoramicController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PanoramicController.Instance);
		TickControllers.Add((ControllerBase)(object)PanoramicController.Instance);
		if (!PanoramicUiDeferController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PanoramicUiDeferController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PanoramicUiDeferController.Instance);
		if (!ParallelPackageController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ParallelPackageController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ParallelPackageController.Instance);
		if (!PassiveSkillPlayerQueueController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PassiveSkillPlayerQueueController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PassiveSkillPlayerQueueController.Instance);
		if (!PayGiftController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PayGiftController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PayGiftController.Instance);
		if (!PayItemController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PayItemController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PayItemController.Instance);
		if (!PayShopController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PayShopController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PayShopController.Instance);
		if (!PerfSightController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PerfSightController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PerfSightController.Instance);
		TickControllers.Add((ControllerBase)(object)PerfSightController.Instance);
		if (!PerformController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PerformController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PerformController.Instance);
		if (!PersonalController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PersonalController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PersonalController.Instance);
		if (!PersonalOptionController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PersonalOptionController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PersonalOptionController.Instance);
		if (!PhantomBattleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhantomBattleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PhantomBattleController.Instance);
		if (!PhantomInteractController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhantomInteractController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PhantomInteractController.Instance);
		if (!PhoneMsgController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhoneMsgController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PhoneMsgController.Instance);
		if (!PhonographController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhonographController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PhonographController.Instance);
		if (!PhotoSnapshotController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhotoSnapshotController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PhotoSnapshotController.Instance);
		if (!PhotographController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhotographController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PhotographController.Instance);
		TickControllers.Add((ControllerBase)(object)PhotographController.Instance);
		if (!PhotographQuickController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhotographQuickController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PhotographQuickController.Instance);
		TickControllers.Add((ControllerBase)(object)PhotographQuickController.Instance);
		if (!PilotThrowController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PilotThrowController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PilotThrowController.Instance);
		TickControllers.Add((ControllerBase)(object)PilotThrowController.Instance);
		if (!PlatformController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PlatformController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PlatformController.Instance);
		if (!PlayerInfoController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PlayerInfoController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PlayerInfoController.Instance);
		if (!PowerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PowerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PowerController.Instance);
		if (!PreDownloadController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PreDownloadController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PreDownloadController.Instance);
		if (!PreloadControllerNew.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PreloadControllerNew 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PreloadControllerNew.Instance);
		if (!ProjectionPhotoController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ProjectionPhotoController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ProjectionPhotoController.Instance);
		if (!QuestNewController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::QuestNewController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)QuestNewController.Instance);
		TickControllers.Add((ControllerBase)(object)QuestNewController.Instance);
		if (!QuestReviewController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::QuestReviewController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)QuestReviewController.Instance);
		if (!QuestTreeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::QuestTreeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)QuestTreeController.Instance);
		if (!RacingBetsController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RacingBetsController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RacingBetsController.Instance);
		if (!RandomPlotController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RandomPlotController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RandomPlotController.Instance);
		if (!ReConnectController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ReConnectController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ReConnectController.Instance);
		if (!RedDotController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RedDotController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RedDotController.Instance);
		if (!ReportController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ReportController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ReportController.Instance);
		if (!ResetTimeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ResetTimeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ResetTimeController.Instance);
		if (!RhythmGameController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RhythmGameController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RhythmGameController.Instance);
		if (!RhythmGameShipController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RhythmGameShipController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RhythmGameShipController.Instance);
		if (!RoleAudioController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleAudioController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RoleAudioController.Instance);
		if (!RoleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RoleController.Instance);
		if (!RoleDevController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleDevController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RoleDevController.Instance);
		if (!RoleGiftController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleGiftController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RoleGiftController.Instance);
		if (!RoleLevelUpSuccessController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleLevelUpSuccessController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RoleLevelUpSuccessController.Instance);
		if (!RoleSceneInteractController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleSceneInteractController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RoleSceneInteractController.Instance);
		if (!RoleSkinTrialController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleSkinTrialController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RoleSkinTrialController.Instance);
		if (!RoleTowerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleTowerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RoleTowerController.Instance);
		if (!RoleTriggerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleTriggerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RoleTriggerController.Instance);
		TickControllers.Add((ControllerBase)(object)RoleTriggerController.Instance);
		if (!RouletteController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RouletteController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RouletteController.Instance);
		if (!RouletteExploreSkillController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RouletteExploreSkillController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)RouletteExploreSkillController.Instance);
		if (!SceneBattleInteractController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SceneBattleInteractController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SceneBattleInteractController.Instance);
		TickControllers.Add((ControllerBase)(object)SceneBattleInteractController.Instance);
		if (!SceneItemCaptureController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SceneItemCaptureController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SceneItemCaptureController.Instance);
		if (!SceneOpacityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SceneOpacityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SceneOpacityController.Instance);
		TickControllers.Add((ControllerBase)(object)SceneOpacityController.Instance);
		if (!SceneTeamController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SceneTeamController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SceneTeamController.Instance);
		if (!ScreenShotController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ScreenShotController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ScreenShotController.Instance);
		if (!ScrollingTipsController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ScrollingTipsController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ScrollingTipsController.Instance);
		if (!ShipTowerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ShipTowerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ShipTowerController.Instance);
		if (!ShopController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ShopController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)ShopController.Instance);
		if (!SignalDecodeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SignalDecodeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SignalDecodeController.Instance);
		if (!SimpleNpcController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SimpleNpcController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SimpleNpcController.Instance);
		if (!SimpleNpcLoadController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SimpleNpcLoadController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SimpleNpcLoadController.Instance);
		if (!SkinController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SkinController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SkinController.Instance);
		if (!SoundAreaPlayTipsController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SoundAreaPlayTipsController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SoundAreaPlayTipsController.Instance);
		if (!SpecialItemController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SpecialItemController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SpecialItemController.Instance);
		TickControllers.Add((ControllerBase)(object)SpecialItemController.Instance);
		if (!SpecialTransitionController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SpecialTransitionController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SpecialTransitionController.Instance);
		if (!SplashScreenController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SplashScreenController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SplashScreenController.Instance);
		if (!SubPackageController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SubPackageController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SubPackageController.Instance);
		if (!SurvivorsActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SurvivorsActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SurvivorsActivityController.Instance);
		if (!SurvivorsRogueController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SurvivorsRogueController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)SurvivorsRogueController.Instance);
		if (!TermExplanationController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TermExplanationController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TermExplanationController.Instance);
		TickControllers.Add((ControllerBase)(object)TermExplanationController.Instance);
		if (!TimeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TimeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TimeController.Instance);
		TickControllers.Add((ControllerBase)(object)TimeController.Instance);
		if (!TimeOfDayController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TimeOfDayController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TimeOfDayController.Instance);
		TickControllers.Add((ControllerBase)(object)TimeOfDayController.Instance);
		if (!TowerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TowerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TowerController.Instance);
		if (!TowerDefenseController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TowerDefenseController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TowerDefenseController.Instance);
		if (!TrackController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TrackController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TrackController.Instance);
		if (!TrapDefenseController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TrapDefenseController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TrapDefenseController.Instance);
		if (!TutorialController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TutorialController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)TutorialController.Instance);
		if (!UiModelEffectController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::UiModelEffectController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)UiModelEffectController.Instance);
		if (!UiNavigationNewController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::UiNavigationNewController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)UiNavigationNewController.Instance);
		TickControllers.Add((ControllerBase)(object)UiNavigationNewController.Instance);
		if (!VehicleController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::VehicleController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)VehicleController.Instance);
		TickControllers.Add((ControllerBase)(object)VehicleController.Instance);
		if (!VehiclePathMoveController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::VehiclePathMoveController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)VehiclePathMoveController.Instance);
		if (!VideoBpController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::VideoBpController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)VideoBpController.Instance);
		if (!VisionEquipGroupController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::VisionEquipGroupController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)VisionEquipGroupController.Instance);
		if (!VisionRecommendController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::VisionRecommendController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)VisionRecommendController.Instance);
		if (!WaitEntityTaskController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WaitEntityTaskController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WaitEntityTaskController.Instance);
		if (!WeaponController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeaponController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WeaponController.Instance);
		if (!WeekCardController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeekCardController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WeekCardController.Instance);
		if (!WeeklyChallengeController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeeklyChallengeController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WeeklyChallengeController.Instance);
		if (!WeeklyRogueController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeeklyRogueController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WeeklyRogueController.Instance);
		if (!WheelTowerController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WheelTowerController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WheelTowerController.Instance);
		if (!WorldController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WorldController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WorldController.Instance);
		if (!WorldLevelController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WorldLevelController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WorldLevelController.Instance);
		if (!WuWuLogisticsActivityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WuWuLogisticsActivityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)WuWuLogisticsActivityController.Instance);
		if (!PlayerSoarMonitorController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.World.Controller.PlayerSoarMonitorController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PlayerSoarMonitorController.Instance);
		TickControllers.Add((ControllerBase)(object)PlayerSoarMonitorController.Instance);
		if (!PlayerVelocityController.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.World.Controller.PlayerVelocityController 创建控制器单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Controllers.Add((ControllerBase)(object)PlayerVelocityController.Instance);
		TickControllers.Add((ControllerBase)(object)PlayerVelocityController.Instance);
		return true;
	}

	public static bool RegisterTick()
	{
		for (int i = 0; i < TickControllers.Count; i++)
		{
			if (TickControllers[i] == null)
			{
				Log.Instance.Error((ELogModule)17, (ELogAuthor)64, "TickController 注册控制器Tick失败", default(ReadOnlySpan<(string, object)>));
				return false;
			}
		}
		return true;
	}

	public static bool Init()
	{
		for (int i = 0; i < Controllers.Count; i++)
		{
			ControllerBase val = Controllers[i];
			if (!val.Init())
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器初始化失败", default(ReadOnlySpan<(string, object)>));
				return false;
			}
		}
		return true;
	}

	public static bool Clear()
	{
		bool result = true;
		for (int i = 0; i < Controllers.Count; i++)
		{
			ControllerBase val = Controllers[i];
			try
			{
				if (!val.Clear())
				{
					Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器清理失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception ex)
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器清理失败", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
				result = false;
			}
		}
		return result;
	}

	public static bool LeaveLevel()
	{
		bool result = true;
		for (int i = 0; i < Controllers.Count; i++)
		{
			ControllerBase val = Controllers[i];
			try
			{
				if (!val.LeaveLevel())
				{
					Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器退出关卡失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception ex)
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器退出关卡失败", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
				result = false;
			}
		}
		return result;
	}

	public static bool ChangeMode()
	{
		bool result = true;
		for (int i = 0; i < Controllers.Count; i++)
		{
			ControllerBase val = Controllers[i];
			try
			{
				if (!val.ChangeMode())
				{
					Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器退出模式失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception ex)
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 控制器退出模式失败", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
				result = false;
			}
		}
		return result;
	}

	public static List<(string, CustomPromise<bool>)> Preload()
	{
		List<(string, CustomPromise<bool>)> list = new List<(string, CustomPromise<bool>)>(Controllers.Count);
		(string, CustomPromise<bool>)? tuple = null;
		for (int i = 0; i < Controllers.Count; i++)
		{
			tuple = Controllers[i].Preload();
			if (tuple.HasValue)
			{
				list.Add(tuple.Value);
			}
		}
		return list;
	}

	public static void Tick(float delta, bool isInFight)
	{
		foreach (ControllerBase tickController in TickControllers)
		{
			if (tickController.CheckTick(isInFight, delta) && (!TickSystem.Instance.IsPaused || tickController.IsTickEvenPaused))
			{
				tickController.GetPerformanceStateObject();
				tickController.Tick(delta);
			}
		}
	}

	public static void ClearTick()
	{
		TickControllers.Clear();
	}
}
