using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.SceneInteractEavesdrop;
using Aki.Game.LevelGamePlay.SceneInteractExplore;
using Aki.Game.Module.AberrantWeather;
using Aki.Game.Module.Chronicle;
using Aki.Game.Module.Eavesdrop;
using Aki.Game.Module.MainLineProgress;
using Aki.Game.Module.VehicleSystem;
using Aki.Game.Module.WantedCriminal;
using CSharpScript.Game.AI.StateMachine;
using CSharpScript.Game.Camera;
using CSharpScript.Game.Capability;
using CSharpScript.Game.Input;
using CSharpScript.Game.LevelFlow;
using CSharpScript.Game.LevelGamePlay;
using CSharpScript.Game.LevelGamePlay.AlertArea;
using CSharpScript.Game.LevelGamePlay.BigStuffedDoll;
using CSharpScript.Game.LevelGamePlay.Cipher;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay;
using CSharpScript.Game.LevelGamePlay.DigitalScreen;
using CSharpScript.Game.LevelGamePlay.DollGrabMachine;
using CSharpScript.Game.LevelGamePlay.ElementalCasket;
using CSharpScript.Game.LevelGamePlay.FindSunSprite;
using CSharpScript.Game.LevelGamePlay.FishingQte;
using CSharpScript.Game.LevelGamePlay.GongduolaSummon;
using CSharpScript.Game.LevelGamePlay.GravityFlip;
using CSharpScript.Game.LevelGamePlay.Hourglass;
using CSharpScript.Game.LevelGamePlay.ItemInspect;
using CSharpScript.Game.LevelGamePlay.Jellyfish.FollowShooter;
using CSharpScript.Game.LevelGamePlay.LevelEffect;
using CSharpScript.Game.LevelGamePlay.LifePoint;
using CSharpScript.Game.LevelGamePlay.NpcSequencePerform;
using CSharpScript.Game.LevelGamePlay.Parkour;
using CSharpScript.Game.LevelGamePlay.PianoGameplay;
using CSharpScript.Game.LevelGamePlay.ProjectPuzzle;
using CSharpScript.Game.LevelGamePlay.ResetPlayer;
using CSharpScript.Game.LevelGamePlay.SceneInteractMonsterSummon;
using CSharpScript.Game.LevelGamePlay.SeekTrace;
using CSharpScript.Game.LevelGamePlay.SignalDeviceControl;
using CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag;
using CSharpScript.Game.LevelGamePlay.StaticScene;
using CSharpScript.Game.LevelGamePlay.SunSpirit;
using CSharpScript.Game.LevelGamePlay.SundialControl;
using CSharpScript.Game.LevelGamePlay.TimeTrackControl;
using CSharpScript.Game.LevelGamePlay.TuningStand;
using CSharpScript.Game.LevelGamePlay.TurntableControl;
using CSharpScript.Game.LevelGamePlay.WriteLetter;
using CSharpScript.Game.Module.Activity.ActivityContent.CommonH5;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Activity.ActivityContent.Geograph;
using CSharpScript.Game.Module.Activity.ActivityContent.LineCross;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;
using CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;
using CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain;
using CSharpScript.Game.Module.Activity.ActivityContent.Pinball;
using CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;
using CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;
using CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.ActivityAction;
using CSharpScript.Game.Module.ActivityCondition;
using CSharpScript.Game.Module.ActorFxEmote;
using CSharpScript.Game.Module.AiInteraction.AiWeapon;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Audio;
using CSharpScript.Game.Module.AutoPilot;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUi.Views;
using CSharpScript.Game.Module.BattleUiSet;
using CSharpScript.Game.Module.BossPiling;
using CSharpScript.Game.Module.CiacconaGal;
using CSharpScript.Game.Module.CombatMessage;
using CSharpScript.Game.Module.Cook;
using CSharpScript.Game.Module.DeadRevive;
using CSharpScript.Game.Module.EffectSave;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Giant;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.InstanceDungeon.ExchangeReward;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.ItemDeliver;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.JoinTeam;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.LevelLoading;
using CSharpScript.Game.Module.MailBind;
using CSharpScript.Game.Module.Manufacture.Compose;
using CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup;
using CSharpScript.Game.Module.Manufacture.Forging;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.MechanismTimeline;
using CSharpScript.Game.Module.MingSu;
using CSharpScript.Game.Module.MonsterGroup;
using CSharpScript.Game.Module.Movement.Model;
using CSharpScript.Game.Module.MovieMode;
using CSharpScript.Game.Module.MusicalInstrument;
using CSharpScript.Game.Module.NetworkDetection;
using CSharpScript.Game.Module.PermanentRogue;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.PhantomArena;
using CSharpScript.Game.Module.PhantomArena.Battle.Model;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Sequence;
using CSharpScript.Game.Module.QuestMultiLine;
using CSharpScript.Game.Module.QuickHack;
using CSharpScript.Game.Module.QuickTimeAction;
using CSharpScript.Game.Module.RacingBets;
using CSharpScript.Game.Module.RecallQuest.Model;
using CSharpScript.Game.Module.ResManager.Model;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.RoleLangCustomModel;
using CSharpScript.Game.Module.RoleUi.RoleDevelop;
using CSharpScript.Game.Module.SeamlessTravel;
using CSharpScript.Game.Module.Season;
using CSharpScript.Game.Module.Sheriff;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.SlidingBlocks;
using CSharpScript.Game.Module.SolarSchool;
using CSharpScript.Game.Module.SubLevelLoading;
using CSharpScript.Game.Module.Teleport;
using CSharpScript.Game.Module.TowerDefenseEvent.Model;
using CSharpScript.Game.Module.TrainingDegree;
using CSharpScript.Game.Module.TrapDefense;
using CSharpScript.Game.Module.TreasureHunt;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.UiComponent.UiHomeButton;
using CSharpScript.Game.Module.VehicleStream;
using CSharpScript.Game.Module.VillageInfr;
using CSharpScript.Game.Module.Weather;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.RegionalTerminal;
using CSharpScript.Game.Module.WuYinArea;
using CSharpScript.Game.Module.WuwaGo.Model;
using CSharpScript.Game.NewWorld.Character.Common.Component;
using CSharpScript.Game.NewWorld.Character.Common.Component.Explore;
using CSharpScript.Game.NewWorld.Common.Model;
using CSharpScript.Game.NewWorld.SceneItem.Model;
using CSharpScript.Game.NewWorld.SceneItem.StreamingTrigger;
using CSharpScript.Game.NewWorld.TriggerItems.Model;
using CSharpScript.Game.Render;
using CSharpScript.Game.Render.Effect.ScreenEffectSystem;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.Ui;
using CSharpScript.Game.Utils.LevelRangeDebug;
using CSharpScript.Game.World.Model;
using CSharpScript.Module.InstanceDungeon;
using CSharpScript.Utils;

public class ModelRegister
{
	private static List<ModelBase> Models = new List<ModelBase>(389);

	public static bool CreateInstance()
	{
		Models.Clear();
		if (!FloroRanchModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FloroRanchModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FloroRanchModel.Instance);
		if (!QuestNewModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::QuestNewModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)QuestNewModel.Instance);
		if (!AchievementModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AchievementModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AchievementModel.Instance);
		if (!ActivityFunPlayModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityFunPlayModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActivityFunPlayModel.Instance);
		if (!ActivityModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActivityModel.Instance);
		if (!ActivityRecommendModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRecommendModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActivityRecommendModel.Instance);
		if (!ActivityRegressModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRegressModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActivityRegressModel.Instance);
		if (!ActivityRunModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRunModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActivityRunModel.Instance);
		if (!ActivityScratchTicketModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityScratchTicketModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActivityScratchTicketModel.Instance);
		if (!ActivitySevenDaySignModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivitySevenDaySignModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActivitySevenDaySignModel.Instance);
		if (!AdvanceNoticeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AdvanceNoticeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AdvanceNoticeModel.Instance);
		if (!AdventureGuideModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AdventureGuideModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AdventureGuideModel.Instance);
		if (!AdviceModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AdviceModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AdviceModel.Instance);
		if (!AiModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AiModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AiModel.Instance);
		if (!EavesdropInteractModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.LevelGamePlay.SceneInteractEavesdrop.EavesdropInteractModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)EavesdropInteractModel.Instance);
		if (!CustomExploreInteractModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.LevelGamePlay.SceneInteractExplore.CustomExploreInteractModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CustomExploreInteractModel.Instance);
		if (!AberrantWeatherModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.AberrantWeather.AberrantWeatherModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AberrantWeatherModel.Instance);
		if (!ChronicleModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Chronicle.ChronicleModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ChronicleModel.Instance);
		if (!EavesdropModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Eavesdrop.EavesdropModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)EavesdropModel.Instance);
		if (!MainLineProgressModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.MainLineProgress.MainLineProgressModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MainLineProgressModel.Instance);
		if (!VehicleSystemModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.VehicleSystem.VehicleSystemModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)VehicleSystemModel.Instance);
		if (!WantedCriminalModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.WantedCriminal.WantedCriminalModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WantedCriminalModel.Instance);
		if (!AnimModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AnimModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AnimModel.Instance);
		if (!AntiCheatModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AntiCheatModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AntiCheatModel.Instance);
		if (!AoiModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AoiModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AoiModel.Instance);
		if (!AttachToActorModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AttachToActorModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AttachToActorModel.Instance);
		if (!AttributeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AttributeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AttributeModel.Instance);
		if (!AudioModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AudioModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AudioModel.Instance);
		if (!AutoRunModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AutoRunModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AutoRunModel.Instance);
		if (!AvignonModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AvignonModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AvignonModel.Instance);
		if (!BabelTowerModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BabelTowerModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BabelTowerModel.Instance);
		if (!BattleInputModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BattleInputModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BattleInputModel.Instance);
		if (!BattlePassModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BattlePassModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BattlePassModel.Instance);
		if (!BattleQteModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BattleQteModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BattleQteModel.Instance);
		if (!BattleTeamModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BattleTeamModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BattleTeamModel.Instance);
		if (!BirthdayModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BirthdayModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BirthdayModel.Instance);
		if (!BlackboardModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BlackboardModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BlackboardModel.Instance);
		if (!BossRushModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BossRushModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BossRushModel.Instance);
		if (!BuffItemModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BuffItemModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BuffItemModel.Instance);
		if (!BuffModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BuffModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BuffModel.Instance);
		if (!BuildingGridModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BuildingGridModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BuildingGridModel.Instance);
		if (!BulletModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BulletModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BulletModel.Instance);
		if (!AiStateMachineModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.AI.StateMachine.AiStateMachineModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AiStateMachineModel.Instance);
		if (!CameraModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Camera.CameraModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CameraModel.Instance);
		if (!CameraStreamingSourceModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Camera.CameraStreamingSourceModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CameraStreamingSourceModel.Instance);
		if (!CapabilityModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Capability.CapabilityModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CapabilityModel.Instance);
		if (!InputModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Input.InputModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)InputModel.Instance);
		if (!LevelFlowModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelFlow.LevelFlowModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LevelFlowModel.Instance);
		if (!AlertAreaModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.AlertArea.AlertAreaModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AlertAreaModel.Instance);
		if (!BigStuffedDollModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.BigStuffedDoll.BigStuffedDollModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BigStuffedDollModel.Instance);
		if (!CipherModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.Cipher.CipherModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CipherModel.Instance);
		if (!GameSplineModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.Common.GameSplineModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GameSplineModel.Instance);
		if (!LevelPrefabConfigModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.Common.LevelPrefabConfigModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LevelPrefabConfigModel.Instance);
		if (!DartsModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.DartsGamePlay.DartsModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DartsModel.Instance);
		if (!DigitalScreenModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.DigitalScreen.DigitalScreenModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DigitalScreenModel.Instance);
		if (!DollGrabModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.DollGrabMachine.DollGrabModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DollGrabModel.Instance);
		if (!ElementalCasketModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.ElementalCasket.ElementalCasketModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ElementalCasketModel.Instance);
		if (!FindSunSpiritModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.FindSunSprite.FindSunSpiritModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FindSunSpiritModel.Instance);
		if (!FishingQteModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.FishingQte.FishingQteModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FishingQteModel.Instance);
		if (!GongduolaSummonModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.GongduolaSummon.GongduolaSummonModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GongduolaSummonModel.Instance);
		if (!GravityFlipModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.GravityFlip.GravityFlipModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GravityFlipModel.Instance);
		if (!QteHourglassModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.Hourglass.QteHourglassModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)QteHourglassModel.Instance);
		if (!ItemInspectModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.ItemInspect.ItemInspectModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ItemInspectModel.Instance);
		if (!JellyfishFollowShooterModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.Jellyfish.FollowShooter.JellyfishFollowShooterModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)JellyfishFollowShooterModel.Instance);
		if (!LevelEffectModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.LevelEffect.LevelEffectModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LevelEffectModel.Instance);
		if (!LevelGamePlayModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.LevelGamePlayModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LevelGamePlayModel.Instance);
		if (!LevelGeneralModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.LevelGeneralModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LevelGeneralModel.Instance);
		if (!LifePointModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.LifePoint.LifePointModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LifePointModel.Instance);
		if (!NpcSequencePerformModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.NpcSequencePerform.NpcSequencePerformModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)NpcSequencePerformModel.Instance);
		if (!ParkourModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.Parkour.ParkourModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ParkourModel.Instance);
		if (!PianoGameplayModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.PianoGameplay.PianoGameplayModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PianoGameplayModel.Instance);
		if (!ProjectorModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.ProjectPuzzle.ProjectorModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ProjectorModel.Instance);
		if (!ResetPlayerModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.ResetPlayer.ResetPlayerModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ResetPlayerModel.Instance);
		if (!MonsterSummonInteractModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.SceneInteractMonsterSummon.MonsterSummonInteractModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MonsterSummonInteractModel.Instance);
		if (!SeekTraceModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.SeekTrace.SeekTraceModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SeekTraceModel.Instance);
		if (!SignalDeviceModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.SignalDeviceControl.SignalDeviceModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SignalDeviceModel.Instance);
		if (!SplineConstrainedDragModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.SplineConstrainedDrag.SplineConstrainedDragModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SplineConstrainedDragModel.Instance);
		if (!StaticSceneModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.StaticScene.StaticSceneModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)StaticSceneModel.Instance);
		if (!SunSpiritModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.SunSpirit.SunSpiritModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SunSpiritModel.Instance);
		if (!SundialControlModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.SundialControl.SundialControlModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SundialControlModel.Instance);
		if (!TimeTrackControlModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.TimeTrackControl.TimeTrackControlModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TimeTrackControlModel.Instance);
		if (!TuningStandModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.TuningStand.TuningStandModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TuningStandModel.Instance);
		if (!TurntableControlModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.TurntableControl.TurntableControlModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TurntableControlModel.Instance);
		if (!WriteLetterModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.WriteLetter.WriteLetterModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WriteLetterModel.Instance);
		if (!CommonH5Model.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.CommonH5.CommonH5Model 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CommonH5Model.Instance);
		if (!DangoBrawlModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DangoBrawlModel.Instance);
		if (!ActivityDirectTrainModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.ActivityDirectTrainModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActivityDirectTrainModel.Instance);
		if (!DirectTrainModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.MainActivity.DirectTrainModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DirectTrainModel.Instance);
		if (!DropCatchModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.DropCatchModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DropCatchModel.Instance);
		if (!DockyardModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Fishing.DockyardModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DockyardModel.Instance);
		if (!FishingModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FishingModel.Instance);
		if (!FishingQuestModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingQuestModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FishingQuestModel.Instance);
		if (!ActivityGeographModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Geograph.ActivityGeographModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActivityGeographModel.Instance);
		if (!LineCrossModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.LineCross.LineCrossModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LineCrossModel.Instance);
		if (!MotorParkourMapModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour.MotorParkourMapModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MotorParkourMapModel.Instance);
		if (!MultiMotorModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor.MultiMotorModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MultiMotorModel.Instance);
		if (!NewbieMainModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain.NewbieMainModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)NewbieMainModel.Instance);
		if (!PinballModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Pinball.PinballModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PinballModel.Instance);
		if (!ActivityPreWarmModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.PreWarm.ActivityPreWarmModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActivityPreWarmModel.Instance);
		if (!RhythmShipModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.RhythmShipModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RhythmShipModel.Instance);
		if (!RoverlikeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RoverlikeModel.Instance);
		if (!SolarSpeedModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.SolarisSpeed.SolarSpeedModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SolarSpeedModel.Instance);
		if (!SpringManorModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SpringManorModel.Instance);
		if (!ActivityActionModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.ActivityAction.ActivityActionModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActivityActionModel.Instance);
		if (!ActivityConditionModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.ActivityCondition.ActivityConditionModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActivityConditionModel.Instance);
		if (!ActorFxEmoteModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.ActorFxEmote.ActorFxEmoteModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActorFxEmoteModel.Instance);
		if (!AiWeaponModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.AiInteraction.AiWeapon.AiWeaponModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AiWeaponModel.Instance);
		if (!AreaModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Area.AreaModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AreaModel.Instance);
		if (!GameAudioModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Audio.GameAudioModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GameAudioModel.Instance);
		if (!AutoPilotModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.AutoPilot.AutoPilotModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AutoPilotModel.Instance);
		if (!BattleLinkModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Battle.BattleLinkModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BattleLinkModel.Instance);
		if (!BattleScoreModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Battle.BattleScoreModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BattleScoreModel.Instance);
		if (!FlagChallengeBattleModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Battle.FlagChallengeBattleModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FlagChallengeBattleModel.Instance);
		if (!MoraleBattleModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Battle.MoraleBattleModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MoraleBattleModel.Instance);
		if (!SkillCdModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Battle.SkillCdModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SkillCdModel.Instance);
		if (!BattleUiModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.BattleUi.BattleUiModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BattleUiModel.Instance);
		if (!AlertMarkModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.BattleUi.Views.AlertMarkModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AlertMarkModel.Instance);
		if (!BattleUiSetModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.BattleUiSet.BattleUiSetModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BattleUiSetModel.Instance);
		if (!BossPilingModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.BossPiling.BossPilingModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)BossPilingModel.Instance);
		if (!CiacconaGalModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.CiacconaGal.CiacconaGalModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CiacconaGalModel.Instance);
		if (!CombatMessageModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.CombatMessage.CombatMessageModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CombatMessageModel.Instance);
		if (!CookModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Cook.CookModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CookModel.Instance);
		if (!DeadReviveModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.DeadRevive.DeadReviveModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DeadReviveModel.Instance);
		if (!EffectSaveModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.EffectSave.EffectSaveModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)EffectSaveModel.Instance);
		if (!FlagChallengeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.FlagChallenge.FlagChallengeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FlagChallengeModel.Instance);
		if (!GenericPromptModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.GenericPrompt.GenericPromptModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GenericPromptModel.Instance);
		if (!GiantModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Giant.GiantModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GiantModel.Instance);
		if (!InfrastructureModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Infrastructure.InfrastructureModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)InfrastructureModel.Instance);
		if (!ExchangeRewardModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.InstanceDungeon.ExchangeReward.ExchangeRewardModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ExchangeRewardModel.Instance);
		if (!InstanceDungeonGuideModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonGuideModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)InstanceDungeonGuideModel.Instance);
		if (!InstanceDungeonModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)InstanceDungeonModel.Instance);
		if (!InteractionModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Interaction.InteractionModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)InteractionModel.Instance);
		if (!ItemModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Item.ItemModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ItemModel.Instance);
		if (!ItemDeliverModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.ItemDeliver.ItemDeliverModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ItemDeliverModel.Instance);
		if (!ItemRewardModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.ItemReward.ItemRewardModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ItemRewardModel.Instance);
		if (!JoinTeamModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.JoinTeam.JoinTeamModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)JoinTeamModel.Instance);
		if (!KurotatoModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Kurotato.KurotatoModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)KurotatoModel.Instance);
		if (!LevelLoadingModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.LevelLoading.LevelLoadingModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LevelLoadingModel.Instance);
		if (!MailBindModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MailBind.MailBindModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MailBindModel.Instance);
		if (!ComposeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Manufacture.Compose.ComposeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ComposeModel.Instance);
		if (!ComposePopupModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Manufacture.Compose.QuicklyPopup.ComposePopupModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ComposePopupModel.Instance);
		if (!ForgingModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Manufacture.Forging.ForgingModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ForgingModel.Instance);
		if (!MapModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Map.MapModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MapModel.Instance);
		if (!MapRogueModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MapRogue.MapRogueModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MapRogueModel.Instance);
		if (!MechanismTimelineModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MechanismTimeline.MechanismTimelineModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MechanismTimelineModel.Instance);
		if (!MingSuModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MingSu.MingSuModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MingSuModel.Instance);
		if (!MonsterGroupEcologyModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MonsterGroup.MonsterGroupEcologyModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MonsterGroupEcologyModel.Instance);
		if (!MonsterGroupPatrolModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MonsterGroup.MonsterGroupPatrolModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MonsterGroupPatrolModel.Instance);
		if (!AvoidanceModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Movement.Model.AvoidanceModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)AvoidanceModel.Instance);
		if (!MovieModeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MovieMode.MovieModeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MovieModeModel.Instance);
		if (!MusicalInstrumentModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MusicalInstrument.MusicalInstrumentModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MusicalInstrumentModel.Instance);
		if (!NetworkDetectionModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.NetworkDetection.NetworkDetectionModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)NetworkDetectionModel.Instance);
		if (!ActivityPermanentRogueModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.PermanentRogue.ActivityPermanentRogueModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ActivityPermanentRogueModel.Instance);
		if (!PersonalModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Personal.PersonalModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PersonalModel.Instance);
		if (!PhantomArenaBattleModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.PhantomArena.Battle.Model.PhantomArenaBattleModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PhantomArenaBattleModel.Instance);
		if (!PhantomArenaModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.PhantomArena.PhantomArenaModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PhantomArenaModel.Instance);
		if (!PlotAudioModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.PlotAudioModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PlotAudioModel.Instance);
		if (!PlotModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.PlotModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PlotModel.Instance);
		if (!SequenceModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.Sequence.SequenceModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SequenceModel.Instance);
		if (!QuestMultiLineModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)QuestMultiLineModel.Instance);
		if (!QuickHackModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.QuickHack.QuickHackModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)QuickHackModel.Instance);
		if (!QtaModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.QuickTimeAction.QtaModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)QtaModel.Instance);
		if (!RacingBetsModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.RacingBets.RacingBetsModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RacingBetsModel.Instance);
		if (!RecallQuestModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.RecallQuest.Model.RecallQuestModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RecallQuestModel.Instance);
		if (!ResourceManagerModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.ResManager.Model.ResourceManagerModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ResourceManagerModel.Instance);
		if (!RewardModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Reward.RewardModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RewardModel.Instance);
		if (!RogueBattleModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.RogueBattle.RogueBattleModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RogueBattleModel.Instance);
		if (!RoleLangCustomModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.RoleLangCustomModel.RoleLangCustomModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RoleLangCustomModel.Instance);
		if (!RoleDevelopModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.RoleUi.RoleDevelop.RoleDevelopModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RoleDevelopModel.Instance);
		if (!SeamlessTravelModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SeamlessTravel.SeamlessTravelModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SeamlessTravelModel.Instance);
		if (!SeasonModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Season.SeasonModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SeasonModel.Instance);
		if (!SheriffModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Sheriff.SheriffModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SheriffModel.Instance);
		if (!SkillButtonUiModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SkillButtonUi.SkillButtonUiModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SkillButtonUiModel.Instance);
		if (!SkipInterfaceModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SkipInterface.SkipInterfaceModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SkipInterfaceModel.Instance);
		if (!SlidingBlocksModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SlidingBlocks.SlidingBlocksModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SlidingBlocksModel.Instance);
		if (!SolarSchoolGamePlayModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SolarSchool.SolarSchoolGamePlayModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SolarSchoolGamePlayModel.Instance);
		if (!SolarSchoolModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SolarSchool.SolarSchoolModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SolarSchoolModel.Instance);
		if (!SubLevelLoadingModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SubLevelLoading.SubLevelLoadingModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SubLevelLoadingModel.Instance);
		if (!TeleportModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Teleport.TeleportModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TeleportModel.Instance);
		if (!TowerDefenseEventModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.TowerDefenseEvent.Model.TowerDefenseEventModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TowerDefenseEventModel.Instance);
		if (!TrainingDegreeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.TrainingDegree.TrainingDegreeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TrainingDegreeModel.Instance);
		if (!TrapDefenseModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.TrapDefense.TrapDefenseModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TrapDefenseModel.Instance);
		if (!TreasureHuntModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.TreasureHunt.TreasureHuntModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TreasureHuntModel.Instance);
		if (!UiCameraModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.UiCamera.UiCameraModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)UiCameraModel.Instance);
		if (!HomeBtnModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.UiComponent.UiHomeButton.HomeBtnModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)HomeBtnModel.Instance);
		if (!VehicleStreamModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.VehicleStream.VehicleStreamModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)VehicleStreamModel.Instance);
		if (!VillageInfrModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.VillageInfr.VillageInfrModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)VillageInfrModel.Instance);
		if (!WeatherModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Weather.WeatherModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WeatherModel.Instance);
		if (!RegionalTerminalModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.WorldMap.RegionalTerminal.RegionalTerminalModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RegionalTerminalModel.Instance);
		if (!WorldMapModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.WorldMap.WorldMapModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WorldMapModel.Instance);
		if (!WuYinAreaModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.WuYinArea.WuYinAreaModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WuYinAreaModel.Instance);
		if (!WuWaGoModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.WuwaGo.Model.WuWaGoModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WuWaGoModel.Instance);
		if (!CharacterExploreModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.Character.Common.Component.Explore.CharacterExploreModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CharacterExploreModel.Instance);
		if (!ManipulateInteractModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.Character.Common.Component.ManipulateInteractModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ManipulateInteractModel.Instance);
		if (!ManipulaterModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.Character.Common.Component.ManipulaterModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ManipulaterModel.Instance);
		if (!ClientTagModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.Common.Model.ClientTagModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ClientTagModel.Instance);
		if (!GraphModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.Common.Model.GraphModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GraphModel.Instance);
		if (!ConnectGamePlayModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Model.ConnectGamePlayModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ConnectGamePlayModel.Instance);
		if (!PortalModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Model.PortalModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PortalModel.Instance);
		if (!RangeItemModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Model.RangeItemModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RangeItemModel.Instance);
		if (!SceneInteractionModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Model.SceneInteractionModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SceneInteractionModel.Instance);
		if (!SceneItemBuffModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Model.SceneItemBuffModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SceneItemBuffModel.Instance);
		if (!SceneItemConnectorModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Model.SceneItemConnectorModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SceneItemConnectorModel.Instance);
		if (!ShootTargetModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Model.ShootTargetModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ShootTargetModel.Instance);
		if (!VisionCaptureModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Model.VisionCaptureModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)VisionCaptureModel.Instance);
		if (!SceneItemStreamingTriggerModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.StreamingTrigger.SceneItemStreamingTriggerModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SceneItemStreamingTriggerModel.Instance);
		if (!TriggerVolumeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.TriggerItems.Model.TriggerVolumeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TriggerVolumeModel.Instance);
		if (!ScreenEffectModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Render.Effect.ScreenEffectSystem.ScreenEffectModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ScreenEffectModel.Instance);
		if (!RenderModuleModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Render.RenderModuleModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RenderModuleModel.Instance);
		if (!ServerStorageModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.ServerStorage.ServerStorageModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ServerStorageModel.Instance);
		if (!InputDistributeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Ui.InputDistributeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)InputDistributeModel.Instance);
		if (!LevelRangeDebugDrawModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Utils.LevelRangeDebug.LevelRangeDebugDrawModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LevelRangeDebugDrawModel.Instance);
		if (!DamageModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.World.Model.DamageModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DamageModel.Instance);
		if (!SubLevelModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.World.Model.SubLevelModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SubLevelModel.Instance);
		if (!InstanceDungeonEntranceModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Module.InstanceDungeon.InstanceDungeonEntranceModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)InstanceDungeonEntranceModel.Instance);
		if (!ExpressionTreeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Utils.ExpressionTreeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ExpressionTreeModel.Instance);
		if (!CalabashModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CalabashModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CalabashModel.Instance);
		if (!CalabashSkinModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CalabashSkinModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CalabashSkinModel.Instance);
		if (!ChannelModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ChannelModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ChannelModel.Instance);
		if (!CharacterModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CharacterModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CharacterModel.Instance);
		if (!ChatModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ChatModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ChatModel.Instance);
		if (!ChessModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ChessModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ChessModel.Instance);
		if (!ComboTeachingModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ComboTeachingModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ComboTeachingModel.Instance);
		if (!CommonQteModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CommonQteModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CommonQteModel.Instance);
		if (!ConfirmBoxModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ConfirmBoxModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ConfirmBoxModel.Instance);
		if (!ControlScreenModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ControlScreenModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ControlScreenModel.Instance);
		if (!CooperationModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CooperationModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CooperationModel.Instance);
		if (!CreatureModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CreatureModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)CreatureModel.Instance);
		if (!DailyActivityModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DailyActivityModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DailyActivityModel.Instance);
		if (!DailyTaskModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DailyTaskModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DailyTaskModel.Instance);
		if (!DangoAbyssModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DangoAbyssModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DangoAbyssModel.Instance);
		if (!DangoGlobalModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DangoGlobalModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DangoGlobalModel.Instance);
		if (!DeadEyeModeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DeadEyeModeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DeadEyeModeModel.Instance);
		if (!DiceGameMatchModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DiceGameMatchModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DiceGameMatchModel.Instance);
		if (!DiceGameModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DiceGameModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DiceGameModel.Instance);
		if (!DrinksModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DrinksModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)DrinksModel.Instance);
		if (!ExploreLevelModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ExploreLevelModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ExploreLevelModel.Instance);
		if (!ExploreProgressModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ExploreProgressModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ExploreProgressModel.Instance);
		if (!ExploreSkillFlagModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ExploreSkillFlagModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ExploreSkillFlagModel.Instance);
		if (!FeedbackRewardModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FeedbackRewardModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FeedbackRewardModel.Instance);
		if (!FightPhotoModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FightPhotoModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FightPhotoModel.Instance);
		if (!FilterModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FilterModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FilterModel.Instance);
		if (!FloroRanchGamePlayModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FloroRanchGamePlayModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FloroRanchGamePlayModel.Instance);
		if (!FlySkinModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FlySkinModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FlySkinModel.Instance);
		if (!FormationAttributeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FormationAttributeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FormationAttributeModel.Instance);
		if (!FormationDataModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FormationDataModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FormationDataModel.Instance);
		if (!FormationModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FormationModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FormationModel.Instance);
		if (!FragmentMemoryModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FragmentMemoryModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FragmentMemoryModel.Instance);
		if (!FriendModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FriendModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FriendModel.Instance);
		if (!FunctionModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FunctionModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FunctionModel.Instance);
		if (!FurnitureModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FurnitureModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)FurnitureModel.Instance);
		if (!GachaAccumulateModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GachaAccumulateModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GachaAccumulateModel.Instance);
		if (!GachaModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GachaModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GachaModel.Instance);
		if (!GameModeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GameModeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GameModeModel.Instance);
		if (!GamePingModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GamePingModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GamePingModel.Instance);
		if (!GeneralLogicTreeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GeneralLogicTreeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GeneralLogicTreeModel.Instance);
		if (!GreatSwordChallengeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GreatSwordChallengeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GreatSwordChallengeModel.Instance);
		if (!GuessJokerGamePlayModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GuessJokerGamePlayModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GuessJokerGamePlayModel.Instance);
		if (!GuideModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GuideModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)GuideModel.Instance);
		if (!HandBookModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::HandBookModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)HandBookModel.Instance);
		if (!HoldingHandsModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::HoldingHandsModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)HoldingHandsModel.Instance);
		if (!HonamiStoryModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::HonamiStoryModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)HonamiStoryModel.Instance);
		if (!IdlePerformModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::IdlePerformModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)IdlePerformModel.Instance);
		if (!InfluenceModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InfluenceModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)InfluenceModel.Instance);
		if (!InfluenceReputationModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InfluenceReputationModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)InfluenceReputationModel.Instance);
		if (!InfoDisplayModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InfoDisplayModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)InfoDisplayModel.Instance);
		if (!InstanceGameplayModeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InstanceGameplayModeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)InstanceGameplayModeModel.Instance);
		if (!InventoryModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InventoryModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)InventoryModel.Instance);
		if (!InviteNewbieModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InviteNewbieModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)InviteNewbieModel.Instance);
		if (!ItemExchangeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ItemExchangeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ItemExchangeModel.Instance);
		if (!ItemHintModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ItemHintModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ItemHintModel.Instance);
		if (!ItemTipsModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ItemTipsModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ItemTipsModel.Instance);
		if (!ItemUseLogicModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ItemUseLogicModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ItemUseLogicModel.Instance);
		if (!KuroSdkModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::KuroSdkModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)KuroSdkModel.Instance);
		if (!LevelFuncFlagModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LevelFuncFlagModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LevelFuncFlagModel.Instance);
		if (!LevelPlayModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LevelPlayModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LevelPlayModel.Instance);
		if (!LevelPlayReportModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LevelPlayReportModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LevelPlayReportModel.Instance);
		if (!LevelUpModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LevelUpModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LevelUpModel.Instance);
		if (!LifePointDrawModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LifePointDrawModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LifePointDrawModel.Instance);
		if (!LoadingModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LoadingModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LoadingModel.Instance);
		if (!LogReportModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LogReportModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LogReportModel.Instance);
		if (!LoginModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LoginModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LoginModel.Instance);
		if (!LoginServerModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LoginServerModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LoginServerModel.Instance);
		if (!LordGymModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LordGymModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)LordGymModel.Instance);
		if (!MailModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MailModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MailModel.Instance);
		if (!MainRoleModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MainRoleModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MainRoleModel.Instance);
		if (!MapExploreToolModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MapExploreToolModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MapExploreToolModel.Instance);
		if (!MarqueeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MarqueeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MarqueeModel.Instance);
		if (!MechaAudioModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MechaAudioModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MechaAudioModel.Instance);
		if (!MechaPerformModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MechaPerformModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MechaPerformModel.Instance);
		if (!MechaSystemModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MechaSystemModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MechaSystemModel.Instance);
		if (!MediumItemGridModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MediumItemGridModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MediumItemGridModel.Instance);
		if (!MenuModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MenuModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MenuModel.Instance);
		if (!MonthCardModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MonthCardModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MonthCardModel.Instance);
		if (!MoonChasingBuildingModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MoonChasingBuildingModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MoonChasingBuildingModel.Instance);
		if (!MoonChasingBusinessModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MoonChasingBusinessModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MoonChasingBusinessModel.Instance);
		if (!MoonChasingModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MoonChasingModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MoonChasingModel.Instance);
		if (!MoonChasingRewardModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MoonChasingRewardModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MoonChasingRewardModel.Instance);
		if (!MoonChasingTaskModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MoonChasingTaskModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MoonChasingTaskModel.Instance);
		if (!MoonTogetherModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MoonTogetherModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MoonTogetherModel.Instance);
		if (!MoraleModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MoraleModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MoraleModel.Instance);
		if (!MotionModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MotionModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MotionModel.Instance);
		if (!MotorcycleDevelopModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MotorcycleDevelopModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MotorcycleDevelopModel.Instance);
		if (!MotorcycleDiyModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MotorcycleDiyModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MotorcycleDiyModel.Instance);
		if (!MotorcycleMusicPlayerModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MotorcycleMusicPlayerModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MotorcycleMusicPlayerModel.Instance);
		if (!MowingRiskModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MowingRiskModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MowingRiskModel.Instance);
		if (!MowingTowerModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MowingTowerModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)MowingTowerModel.Instance);
		if (!NewFlagModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::NewFlagModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)NewFlagModel.Instance);
		if (!NpcConfigModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::NpcConfigModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)NpcConfigModel.Instance);
		if (!NpcVehicleRiderModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::NpcVehicleRiderModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)NpcVehicleRiderModel.Instance);
		if (!OnlineModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::OnlineModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)OnlineModel.Instance);
		if (!PanelQteModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PanelQteModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PanelQteModel.Instance);
		if (!PanoramicModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PanoramicModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PanoramicModel.Instance);
		if (!PayGiftModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PayGiftModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PayGiftModel.Instance);
		if (!PayItemModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PayItemModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PayItemModel.Instance);
		if (!PayShopModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PayShopModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PayShopModel.Instance);
		if (!PerformModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PerformModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PerformModel.Instance);
		if (!PhantomBattleModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhantomBattleModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PhantomBattleModel.Instance);
		if (!PhantomInteractModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhantomInteractModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PhantomInteractModel.Instance);
		if (!PhoneMsgModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhoneMsgModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PhoneMsgModel.Instance);
		if (!PhonographModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhonographModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PhonographModel.Instance);
		if (!PhotographModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhotographModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PhotographModel.Instance);
		if (!PhotographQuickModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhotographQuickModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PhotographQuickModel.Instance);
		if (!PilotThrowModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PilotThrowModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PilotThrowModel.Instance);
		if (!PlatformModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PlatformModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PlatformModel.Instance);
		if (!PlayerInfoModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PlayerInfoModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PlayerInfoModel.Instance);
		if (!PowerModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PowerModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PowerModel.Instance);
		if (!PreDownloadModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PreDownloadModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PreDownloadModel.Instance);
		if (!PreloadModelNew.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PreloadModelNew 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)PreloadModelNew.Instance);
		if (!QuestResourceModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::QuestResourceModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)QuestResourceModel.Instance);
		if (!QuestReviewModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::QuestReviewModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)QuestReviewModel.Instance);
		if (!QuestTreeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::QuestTreeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)QuestTreeModel.Instance);
		if (!RandomPlotModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RandomPlotModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RandomPlotModel.Instance);
		if (!ReConnectModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ReConnectModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ReConnectModel.Instance);
		if (!RechargeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RechargeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RechargeModel.Instance);
		if (!RecommendQualityModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RecommendQualityModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RecommendQualityModel.Instance);
		if (!RedDotModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RedDotModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RedDotModel.Instance);
		if (!ResDownLoadModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ResDownLoadModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ResDownLoadModel.Instance);
		if (!RhythmGameModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RhythmGameModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RhythmGameModel.Instance);
		if (!RoguelikeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoguelikeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RoguelikeModel.Instance);
		if (!RoleDevModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleDevModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RoleDevModel.Instance);
		if (!RoleFavorConditionModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleFavorConditionModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RoleFavorConditionModel.Instance);
		if (!RoleModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RoleModel.Instance);
		if (!RoleOrnamentModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleOrnamentModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RoleOrnamentModel.Instance);
		if (!RoleSelectModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleSelectModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RoleSelectModel.Instance);
		if (!RoleSkinModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleSkinModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RoleSkinModel.Instance);
		if (!RoleTowerModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleTowerModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RoleTowerModel.Instance);
		if (!RouletteModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RouletteModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)RouletteModel.Instance);
		if (!SceneBattleInteractModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SceneBattleInteractModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SceneBattleInteractModel.Instance);
		if (!SceneOpacityModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SceneOpacityModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SceneOpacityModel.Instance);
		if (!SceneTeamModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SceneTeamModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SceneTeamModel.Instance);
		if (!ScoreModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ScoreModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ScoreModel.Instance);
		if (!ShipTogetherModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ShipTogetherModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ShipTogetherModel.Instance);
		if (!ShipTowerModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ShipTowerModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ShipTowerModel.Instance);
		if (!ShopModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ShopModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ShopModel.Instance);
		if (!ShowerModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ShowerModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)ShowerModel.Instance);
		if (!SignalDecodeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SignalDecodeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SignalDecodeModel.Instance);
		if (!SmallItemGridModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SmallItemGridModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SmallItemGridModel.Instance);
		if (!SortModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SortModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SortModel.Instance);
		if (!SoundAreaPlayTipsModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SoundAreaPlayTipsModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SoundAreaPlayTipsModel.Instance);
		if (!SpecialItemModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SpecialItemModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SpecialItemModel.Instance);
		if (!SpecialTransitionModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SpecialTransitionModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SpecialTransitionModel.Instance);
		if (!Spring25Model.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Spring25Model 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)Spring25Model.Instance);
		if (!SubPackageDownLoadModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SubPackageDownLoadModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SubPackageDownLoadModel.Instance);
		if (!SundryModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SundryModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SundryModel.Instance);
		if (!SurvivorsRogueModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SurvivorsRogueModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)SurvivorsRogueModel.Instance);
		if (!TimeOfDayModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TimeOfDayModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TimeOfDayModel.Instance);
		if (!TowerDefenseModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TowerDefenseModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TowerDefenseModel.Instance);
		if (!TowerDetailModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TowerDetailModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TowerDetailModel.Instance);
		if (!TowerModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TowerModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TowerModel.Instance);
		if (!TraceElementModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TraceElementModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TraceElementModel.Instance);
		if (!TrackModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TrackModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TrackModel.Instance);
		if (!TrialRoleModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TrialRoleModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TrialRoleModel.Instance);
		if (!TutorialModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TutorialModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)TutorialModel.Instance);
		if (!UiNavigationModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::UiNavigationModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)UiNavigationModel.Instance);
		if (!VehicleModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::VehicleModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)VehicleModel.Instance);
		if (!VersionPreheatModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::VersionPreheatModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)VersionPreheatModel.Instance);
		if (!VideoBpModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::VideoBpModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)VideoBpModel.Instance);
		if (!VisionEquipGroupModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::VisionEquipGroupModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)VisionEquipGroupModel.Instance);
		if (!VisionRecommendModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::VisionRecommendModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)VisionRecommendModel.Instance);
		if (!WaitEntityTaskModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WaitEntityTaskModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WaitEntityTaskModel.Instance);
		if (!WeaponModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeaponModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WeaponModel.Instance);
		if (!WeaponSkinModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeaponSkinModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WeaponSkinModel.Instance);
		if (!WeekCardModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeekCardModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WeekCardModel.Instance);
		if (!WeeklyChallengeModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeeklyChallengeModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WeeklyChallengeModel.Instance);
		if (!WeeklyRogueModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeeklyRogueModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WeeklyRogueModel.Instance);
		if (!WheelTowerModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WheelTowerModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WheelTowerModel.Instance);
		if (!WorldLevelModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WorldLevelModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WorldLevelModel.Instance);
		if (!WorldModel.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WorldModel 创建模块单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Models.Add((ModelBase)(object)WorldModel.Instance);
		return true;
	}

	public static bool Init()
	{
		for (int i = 0; i < Models.Count; i++)
		{
			ModelBase val = Models[i];
			if (!val.Init())
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块初始化失败", default(ReadOnlySpan<(string, object)>));
				return false;
			}
		}
		return true;
	}

	public static bool Clear()
	{
		bool result = true;
		for (int i = 0; i < Models.Count; i++)
		{
			ModelBase val = Models[i];
			try
			{
				if (!val.Clear())
				{
					Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块清理失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception ex)
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块清理失败", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
				result = false;
			}
		}
		return result;
	}

	public static bool LeaveLevel()
	{
		bool result = true;
		for (int i = 0; i < Models.Count; i++)
		{
			ModelBase val = Models[i];
			try
			{
				if (!val.LeaveLevel())
				{
					Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块系统退出关卡失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception ex)
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块系统退出关卡失败", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
				result = false;
			}
		}
		return result;
	}

	public static bool ChangeMode()
	{
		bool result = true;
		for (int i = 0; i < Models.Count; i++)
		{
			ModelBase val = Models[i];
			try
			{
				if (!val.ChangeMode())
				{
					Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块系统退出模式失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception ex)
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 模块系统退出模式失败", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
				result = false;
			}
		}
		return result;
	}
}
