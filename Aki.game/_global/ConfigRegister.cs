using System;
using System.Collections.Generic;
using Aki.Game.Game.Module.Activity.ActivityContent.Archipelago;
using Aki.Game.Module.AberrantWeather;
using Aki.Game.Module.Activity.ActivityContent.Encircle;
using Aki.Game.Module.Activity.ActivityContent.MechaSync;
using Aki.Game.Module.Activity.ActivityContent.RedNameMonster;
using Aki.Game.Module.Activity.ActivityContent.Tetris.Activity;
using Aki.Game.Module.Chronicle;
using Aki.Game.Module.VehicleSystem;
using CSharpScript.Game.InputSetting;
using CSharpScript.Game.LevelGamePlay.Common;
using CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config;
using CSharpScript.Game.LevelGamePlay.LevelConditions.Config;
using CSharpScript.Game.LevelGamePlay.TuningStand;
using CSharpScript.Game.Module.Activity;
using CSharpScript.Game.Module.Activity.ActivityContent.Anniversary;
using CSharpScript.Game.Module.Activity.ActivityContent.Coop;
using CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk;
using CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;
using CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain;
using CSharpScript.Game.Module.Activity.ActivityContent.DropCatch;
using CSharpScript.Game.Module.Activity.ActivityContent.Fishing;
using CSharpScript.Game.Module.Activity.ActivityContent.FunPlay;
using CSharpScript.Game.Module.Activity.ActivityContent.Geograph;
using CSharpScript.Game.Module.Activity.ActivityContent.LineCross;
using CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity;
using CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay;
using CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn;
using CSharpScript.Game.Module.Activity.ActivityContent.MotoDevelop;
using CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorFight;
using CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;
using CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor;
using CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain;
using CSharpScript.Game.Module.Activity.ActivityContent.PreWarm;
using CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween;
using CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip;
using CSharpScript.Game.Module.Activity.ActivityContent.RoadBook;
using CSharpScript.Game.Module.Activity.ActivityContent.RoleSkinReward;
using CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity;
using CSharpScript.Game.Module.Activity.ActivityContent.Roverlike;
using CSharpScript.Game.Module.Activity.ActivityContent.SpringManor;
using CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp;
using CSharpScript.Game.Module.Activity.ActivityContent.UniversalActivity;
using CSharpScript.Game.Module.ActivityCondition;
using CSharpScript.Game.Module.Advice;
using CSharpScript.Game.Module.Area;
using CSharpScript.Game.Module.Battle;
using CSharpScript.Game.Module.BattleUi;
using CSharpScript.Game.Module.BattleUiSet;
using CSharpScript.Game.Module.BossPiling;
using CSharpScript.Game.Module.Comic;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.Cook;
using CSharpScript.Game.Module.Dango.DangoLogic;
using CSharpScript.Game.Module.DreamLink;
using CSharpScript.Game.Module.FlagChallenge;
using CSharpScript.Game.Module.GenericPrompt;
using CSharpScript.Game.Module.Infrastructure;
using CSharpScript.Game.Module.InstanceDungeon;
using CSharpScript.Game.Module.Interaction;
using CSharpScript.Game.Module.Inventory;
using CSharpScript.Game.Module.Item;
using CSharpScript.Game.Module.Item.Data;
using CSharpScript.Game.Module.ItemReward;
using CSharpScript.Game.Module.JoinTeam;
using CSharpScript.Game.Module.Kurotato;
using CSharpScript.Game.Module.LinkedItem;
using CSharpScript.Game.Module.Manufacture.Compose;
using CSharpScript.Game.Module.Manufacture.Forging;
using CSharpScript.Game.Module.Map;
using CSharpScript.Game.Module.MapRogue;
using CSharpScript.Game.Module.MingSu;
using CSharpScript.Game.Module.Morale;
using CSharpScript.Game.Module.Personal;
using CSharpScript.Game.Module.PhantomArena;
using CSharpScript.Game.Module.PhoneMessage;
using CSharpScript.Game.Module.Plot;
using CSharpScript.Game.Module.Plot.Flow;
using CSharpScript.Game.Module.QuestMultiLine;
using CSharpScript.Game.Module.RecallQuest;
using CSharpScript.Game.Module.Reward;
using CSharpScript.Game.Module.RogueBattle;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Module.Sheriff;
using CSharpScript.Game.Module.SkillButtonUi;
using CSharpScript.Game.Module.Skin;
using CSharpScript.Game.Module.SkipInterface;
using CSharpScript.Game.Module.SolarSchool;
using CSharpScript.Game.Module.UiCamera;
using CSharpScript.Game.Module.UiNavigation;
using CSharpScript.Game.Module.VillageInfr;
using CSharpScript.Game.Module.Weather;
using CSharpScript.Game.Module.WorldMap;
using CSharpScript.Game.Module.WorldMap.RegionalTerminal;
using CSharpScript.Game.NewWorld.SceneItem.Manipulate;
using CSharpScript.Game.Ui;
using CSharpScript.Game.World.Define;

public class ConfigRegister
{
	private static List<ConfigBase> Configs = new List<ConfigBase>(290);

	public static bool CreateInstance()
	{
		Configs.Clear();
		if (!AchievementConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AchievementConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)AchievementConfig.Instance);
		if (!ActivityBeginnerBookConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityBeginnerBookConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityBeginnerBookConfig.Instance);
		if (!ActivityBlackCoastConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityBlackCoastConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityBlackCoastConfig.Instance);
		if (!ActivityBpConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityBpConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityBpConfig.Instance);
		if (!ActivityCollectionConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityCollectionConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityCollectionConfig.Instance);
		if (!ActivityConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityConfig.Instance);
		if (!ActivityCorniceMeetingConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityCorniceMeetingConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityCorniceMeetingConfig.Instance);
		if (!ActivityDailyAdventureConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityDailyAdventureConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityDailyAdventureConfig.Instance);
		if (!ActivityDangoMonopolyConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityDangoMonopolyConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityDangoMonopolyConfig.Instance);
		if (!ActivityMapExploreConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityMapExploreConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityMapExploreConfig.Instance);
		if (!ActivityMapTravelConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityMapTravelConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityMapTravelConfig.Instance);
		if (!ActivityMoonChasingConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityMoonChasingConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityMoonChasingConfig.Instance);
		if (!ActivityNewPlayerSupportConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityNewPlayerSupportConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityNewPlayerSupportConfig.Instance);
		if (!ActivityNewbieCourseV2Config.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityNewbieCourseV2Config 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityNewbieCourseV2Config.Instance);
		if (!ActivityNewcomerJourneyConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityNewcomerJourneyConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityNewcomerJourneyConfig.Instance);
		if (!ActivityNoviceJourneyConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityNoviceJourneyConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityNoviceJourneyConfig.Instance);
		if (!ActivityPhantomCollectConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityPhantomCollectConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityPhantomCollectConfig.Instance);
		if (!ActivityPrizeDrawingConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityPrizeDrawingConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityPrizeDrawingConfig.Instance);
		if (!ActivityRecommendConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRecommendConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityRecommendConfig.Instance);
		if (!ActivityRegressConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRegressConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityRegressConfig.Instance);
		if (!ActivityRoleGiveConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRoleGiveConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityRoleGiveConfig.Instance);
		if (!ActivityRoleGuideConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRoleGuideConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityRoleGuideConfig.Instance);
		if (!ActivityRoleTrialConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRoleTrialConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityRoleTrialConfig.Instance);
		if (!ActivityRunConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityRunConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityRunConfig.Instance);
		if (!ActivityScratchTicketConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityScratchTicketConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityScratchTicketConfig.Instance);
		if (!ActivitySevenDaySignConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivitySevenDaySignConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivitySevenDaySignConfig.Instance);
		if (!ActivitySignGrandRewardConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivitySignGrandRewardConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivitySignGrandRewardConfig.Instance);
		if (!ActivityTimePointRewardConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityTimePointRewardConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityTimePointRewardConfig.Instance);
		if (!ActivityTowerGuideConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityTowerGuideConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityTowerGuideConfig.Instance);
		if (!ActivityTurntableConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ActivityTurntableConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityTurntableConfig.Instance);
		if (!AdvanceNoticeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AdvanceNoticeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)AdvanceNoticeConfig.Instance);
		if (!AdventureGuideConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AdventureGuideConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)AdventureGuideConfig.Instance);
		if (!AiBehaviorTreeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AiBehaviorTreeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)AiBehaviorTreeConfig.Instance);
		if (!AiConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AiConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)AiConfig.Instance);
		if (!ActivityArchipelagoConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Game.Module.Activity.ActivityContent.Archipelago.ActivityArchipelagoConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityArchipelagoConfig.Instance);
		if (!AberrantWeatherConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.AberrantWeather.AberrantWeatherConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)AberrantWeatherConfig.Instance);
		if (!ActivityEncircleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Activity.ActivityContent.Encircle.ActivityEncircleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityEncircleConfig.Instance);
		if (!MechaSyncConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Activity.ActivityContent.MechaSync.MechaSyncConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MechaSyncConfig.Instance);
		if (!RedNameMonsterConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Activity.ActivityContent.RedNameMonster.RedNameMonsterConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RedNameMonsterConfig.Instance);
		if (!ActivityTetrisConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Activity.ActivityContent.Tetris.Activity.ActivityTetrisConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityTetrisConfig.Instance);
		if (!ChronicleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.Chronicle.ChronicleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ChronicleConfig.Instance);
		if (!VehicleSystemConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::Aki.Game.Module.VehicleSystem.VehicleSystemConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)VehicleSystemConfig.Instance);
		if (!AnsPerformConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AnsPerformConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)AnsPerformConfig.Instance);
		if (!ArtemisActivityConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ArtemisActivityConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ArtemisActivityConfig.Instance);
		if (!AvignonConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::AvignonConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)AvignonConfig.Instance);
		if (!BabelTowerConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BabelTowerConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BabelTowerConfig.Instance);
		if (!BattlePassConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BattlePassConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BattlePassConfig.Instance);
		if (!BeginnerCarnivalConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BeginnerCarnivalConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BeginnerCarnivalConfig.Instance);
		if (!BossRushConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BossRushConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BossRushConfig.Instance);
		if (!BubbleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BubbleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BubbleConfig.Instance);
		if (!BuffItemConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BuffItemConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BuffItemConfig.Instance);
		if (!BuildingConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BuildingConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BuildingConfig.Instance);
		if (!BulletConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BulletConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BulletConfig.Instance);
		if (!BusinessConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::BusinessConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BusinessConfig.Instance);
		if (!CommonTouchUiEditConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.InputSetting.CommonTouchUiEditConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)CommonTouchUiEditConfig.Instance);
		if (!InputSettingsConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.InputSetting.InputSettingsConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)InputSettingsConfig.Instance);
		if (!LevelGamePlayConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.Common.LevelGamePlayConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)LevelGamePlayConfig.Instance);
		if (!DartsConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.DartsGamePlay.Config.DartsConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)DartsConfig.Instance);
		if (!MusicBeatTypeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.LevelConditions.Config.MusicBeatTypeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MusicBeatTypeConfig.Instance);
		if (!TuningStandConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.LevelGamePlay.TuningStand.TuningStandConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)TuningStandConfig.Instance);
		if (!AnniversaryActivityConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Anniversary.AnniversaryActivityConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)AnniversaryActivityConfig.Instance);
		if (!CoopConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Coop.CoopConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)CoopConfig.Instance);
		if (!CyberPunkConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.CyberPunk.CyberPunkConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)CyberPunkConfig.Instance);
		if (!DangoBrawlConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl.DangoBrawlConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)DangoBrawlConfig.Instance);
		if (!ActivityDirectTrainConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.DirectTrain.ActivityDirectTrainConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityDirectTrainConfig.Instance);
		if (!DropCatchConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.DropCatch.DropCatchConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)DropCatchConfig.Instance);
		if (!FishingConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Fishing.FishingConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)FishingConfig.Instance);
		if (!ActivityFunPlayConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.FunPlay.ActivityFunPlayConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityFunPlayConfig.Instance);
		if (!ActivityGeographConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Geograph.ActivityGeographConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityGeographConfig.Instance);
		if (!LineCrossConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.LineCross.LineCrossConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)LineCrossConfig.Instance);
		if (!LinkageRewardActivityConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.LinkageReward.LinkageRewardActivityConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)LinkageRewardActivityConfig.Instance);
		if (!ActivityMatchThreeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Activity.ActivityMatchThreeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityMatchThreeConfig.Instance);
		if (!MatchThreeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MatchThree.Gameplay.MatchThreeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MatchThreeConfig.Instance);
		if (!MoonSignInConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MoonSignIn.MoonSignInConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MoonSignInConfig.Instance);
		if (!ActivityMotorDevelopConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MotoDevelop.ActivityMotorDevelopConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityMotorDevelopConfig.Instance);
		if (!ActivityMotorLinkageConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MotoLinkage.ActivityMotorLinkageConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityMotorLinkageConfig.Instance);
		if (!MotorDecalLinkConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MotorDecalLink.MotorDecalLinkConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MotorDecalLinkConfig.Instance);
		if (!MotorFightConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MotorFight.MotorFightConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MotorFightConfig.Instance);
		if (!MotorParkourConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour.MotorParkourConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MotorParkourConfig.Instance);
		if (!MultiMotorConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.MultiMotor.MultiMotorConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MultiMotorConfig.Instance);
		if (!NewbieMainConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.NewbieMain.NewbieMainConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)NewbieMainConfig.Instance);
		if (!ActivityPreWarmConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.PreWarm.ActivityPreWarmConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityPreWarmConfig.Instance);
		if (!ActivityRealmBetweenConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.RealmBetween.ActivityRealmBetweenConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityRealmBetweenConfig.Instance);
		if (!RhythmShipConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.RhythmShip.RhythmShipConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RhythmShipConfig.Instance);
		if (!ActivityRoadBookConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.RoadBook.ActivityRoadBookConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityRoadBookConfig.Instance);
		if (!ActivityRoleSkinRewardConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.RoleSkinReward.ActivityRoleSkinRewardConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityRoleSkinRewardConfig.Instance);
		if (!ActivityRogueConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.RougeActivity.ActivityRogueConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityRogueConfig.Instance);
		if (!RoverlikeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.Roverlike.RoverlikeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RoverlikeConfig.Instance);
		if (!SpringManorConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.SpringManor.SpringManorConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)SpringManorConfig.Instance);
		if (!TotalTopUpConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.TotalTopUp.TotalTopUpConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)TotalTopUpConfig.Instance);
		if (!ActivityUniversalConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.ActivityContent.UniversalActivity.ActivityUniversalConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityUniversalConfig.Instance);
		if (!GuQinActivityConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Activity.GuQinActivityConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)GuQinActivityConfig.Instance);
		if (!ActivityConditionConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.ActivityCondition.ActivityConditionConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ActivityConditionConfig.Instance);
		if (!AdviceConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Advice.AdviceConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)AdviceConfig.Instance);
		if (!AreaConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Area.AreaConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)AreaConfig.Instance);
		if (!BattleLinkConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Battle.BattleLinkConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BattleLinkConfig.Instance);
		if (!BattleScoreConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Battle.BattleScoreConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BattleScoreConfig.Instance);
		if (!MoraleBattleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Battle.MoraleBattleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MoraleBattleConfig.Instance);
		if (!BattleUiConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.BattleUi.BattleUiConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BattleUiConfig.Instance);
		if (!BattleUiSetConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.BattleUiSet.BattleUiSetConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BattleUiSetConfig.Instance);
		if (!BossPilingConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.BossPiling.BossPilingConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)BossPilingConfig.Instance);
		if (!ComicConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Comic.ComicConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ComicConfig.Instance);
		if (!AudioConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Common.AudioConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)AudioConfig.Instance);
		if (!CookConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Cook.CookConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)CookConfig.Instance);
		if (!DangoConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Dango.DangoLogic.DangoConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)DangoConfig.Instance);
		if (!DreamLinkConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.DreamLink.DreamLinkConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)DreamLinkConfig.Instance);
		if (!FlagChallengeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.FlagChallenge.FlagChallengeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)FlagChallengeConfig.Instance);
		if (!GenericPromptConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.GenericPrompt.GenericPromptConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)GenericPromptConfig.Instance);
		if (!InfrastructureConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Infrastructure.InfrastructureConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)InfrastructureConfig.Instance);
		if (!InstanceDungeonEntranceConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.InstanceDungeon.InstanceDungeonEntranceConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)InstanceDungeonEntranceConfig.Instance);
		if (!InteractionConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Interaction.InteractionConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)InteractionConfig.Instance);
		if (!InventoryConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Inventory.InventoryConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)InventoryConfig.Instance);
		if (!ItemAccessedFromGiftPathConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Item.Data.ItemAccessedFromGiftPathConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ItemAccessedFromGiftPathConfig.Instance);
		if (!CSharpScript.Game.Module.Item.ItemConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Item.ItemConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)CSharpScript.Game.Module.Item.ItemConfig.Instance);
		if (!ItemRewardConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.ItemReward.ItemRewardConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ItemRewardConfig.Instance);
		if (!JoinTeamConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.JoinTeam.JoinTeamConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)JoinTeamConfig.Instance);
		if (!KurotatoConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Kurotato.KurotatoConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)KurotatoConfig.Instance);
		if (!LinkedItemConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.LinkedItem.LinkedItemConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)LinkedItemConfig.Instance);
		if (!ComposeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Manufacture.Compose.ComposeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ComposeConfig.Instance);
		if (!ForgingConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Manufacture.Forging.ForgingConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ForgingConfig.Instance);
		if (!MapConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Map.MapConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MapConfig.Instance);
		if (!MapRogueConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MapRogue.MapRogueConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MapRogueConfig.Instance);
		if (!CollectItemConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.MingSu.CollectItemConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)CollectItemConfig.Instance);
		if (!MoraleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Morale.MoraleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MoraleConfig.Instance);
		if (!PersonalConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Personal.PersonalConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PersonalConfig.Instance);
		if (!PhantomArenaConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.PhantomArena.PhantomArenaConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PhantomArenaConfig.Instance);
		if (!PhoneMsgConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.PhoneMessage.PhoneMsgConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PhoneMsgConfig.Instance);
		if (!FlowConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.Flow.FlowConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)FlowConfig.Instance);
		if (!MusicSubtitleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.MusicSubtitleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MusicSubtitleConfig.Instance);
		if (!PlotCameraTemplateConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.PlotCameraTemplateConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PlotCameraTemplateConfig.Instance);
		if (!PlotMontageConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.PlotMontageConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PlotMontageConfig.Instance);
		if (!PlotTemplate.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Plot.PlotTemplate 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PlotTemplate.Instance);
		if (!QuestMultiLineConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.QuestMultiLine.QuestMultiLineConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)QuestMultiLineConfig.Instance);
		if (!RecallQuestConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.RecallQuest.RecallQuestConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RecallQuestConfig.Instance);
		if (!RewardConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Reward.RewardConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RewardConfig.Instance);
		if (!RogueBattleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.RogueBattle.RogueBattleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RogueBattleConfig.Instance);
		if (!RoleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.RoleUi.RoleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RoleConfig.Instance);
		if (!TrialRoleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.RoleUi.TrialRoleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)TrialRoleConfig.Instance);
		if (!SheriffConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Sheriff.SheriffConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)SheriffConfig.Instance);
		if (!SkillButtonConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SkillButtonUi.SkillButtonConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)SkillButtonConfig.Instance);
		if (!SkinConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Skin.SkinConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)SkinConfig.Instance);
		if (!SkipInterfaceConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SkipInterface.SkipInterfaceConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)SkipInterfaceConfig.Instance);
		if (!SolarSchoolConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.SolarSchool.SolarSchoolConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)SolarSchoolConfig.Instance);
		if (!UiCameraConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.UiCamera.UiCameraConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)UiCameraConfig.Instance);
		if (!UiNavigationConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.UiNavigation.UiNavigationConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)UiNavigationConfig.Instance);
		if (!VillageInfrConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.VillageInfr.VillageInfrConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)VillageInfrConfig.Instance);
		if (!WeatherModuleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.Weather.WeatherModuleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)WeatherModuleConfig.Instance);
		if (!RegionalTerminalConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.WorldMap.RegionalTerminal.RegionalTerminalConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RegionalTerminalConfig.Instance);
		if (!WorldMapConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Module.WorldMap.WorldMapConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)WorldMapConfig.Instance);
		if (!ManipulateConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.NewWorld.SceneItem.Manipulate.ManipulateConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ManipulateConfig.Instance);
		if (!ImmersiveMouseConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Ui.ImmersiveMouseConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ImmersiveMouseConfig.Instance);
		if (!InputDistributeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Ui.InputDistributeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)InputDistributeConfig.Instance);
		if (!UiCommonConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Ui.UiCommonConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)UiCommonConfig.Instance);
		if (!ViewHotKeyConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.Ui.ViewHotKeyConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ViewHotKeyConfig.Instance);
		if (!AnimalStandbyMontageConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CSharpScript.Game.World.Define.AnimalStandbyMontageConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)AnimalStandbyMontageConfig.Instance);
		if (!CalabashConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CalabashConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)CalabashConfig.Instance);
		if (!ChatConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ChatConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ChatConfig.Instance);
		if (!ChildEntityOwnerConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ChildEntityOwnerConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ChildEntityOwnerConfig.Instance);
		if (!ComboTeachingConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ComboTeachingConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ComboTeachingConfig.Instance);
		if (!CommonBtConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CommonBtConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)CommonBtConfig.Instance);
		if (!CommonConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CommonConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)CommonConfig.Instance);
		if (!ComponentConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ComponentConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ComponentConfig.Instance);
		if (!ConditionConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ConditionConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ConditionConfig.Instance);
		if (!ConfirmBoxConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ConfirmBoxConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ConfirmBoxConfig.Instance);
		if (!CreateCharacterConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CreateCharacterConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)CreateCharacterConfig.Instance);
		if (!CumulativeShopConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::CumulativeShopConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)CumulativeShopConfig.Instance);
		if (!DailyActivityConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DailyActivityConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)DailyActivityConfig.Instance);
		if (!DamageUiConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DamageUiConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)DamageUiConfig.Instance);
		if (!DangoAbyssConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DangoAbyssConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)DangoAbyssConfig.Instance);
		if (!DiceGameConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DiceGameConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)DiceGameConfig.Instance);
		if (!DiceGamePointConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DiceGamePointConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)DiceGamePointConfig.Instance);
		if (!DrinksConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DrinksConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)DrinksConfig.Instance);
		if (!DynamicTabConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::DynamicTabConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)DynamicTabConfig.Instance);
		if (!ElementInfoConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ElementInfoConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ElementInfoConfig.Instance);
		if (!EntityAkComponentConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::EntityAkComponentConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)EntityAkComponentConfig.Instance);
		if (!EntityOwnerConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::EntityOwnerConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)EntityOwnerConfig.Instance);
		if (!EntityPhysicsAssetConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::EntityPhysicsAssetConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)EntityPhysicsAssetConfig.Instance);
		if (!ErrorCodeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ErrorCodeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ErrorCodeConfig.Instance);
		if (!ExchangeRewardConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ExchangeRewardConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ExchangeRewardConfig.Instance);
		if (!ExploreLevelConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ExploreLevelConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ExploreLevelConfig.Instance);
		if (!ExploreProgressConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ExploreProgressConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ExploreProgressConfig.Instance);
		if (!FaceExpressionConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FaceExpressionConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)FaceExpressionConfig.Instance);
		if (!FarmGoldConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FarmGoldConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)FarmGoldConfig.Instance);
		if (!FeedbackRewardConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FeedbackRewardConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)FeedbackRewardConfig.Instance);
		if (!FilterConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FilterConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)FilterConfig.Instance);
		if (!FloroRanchConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FloroRanchConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)FloroRanchConfig.Instance);
		if (!FormationConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FormationConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)FormationConfig.Instance);
		if (!FragmentMemoryConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FragmentMemoryConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)FragmentMemoryConfig.Instance);
		if (!FriendConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FriendConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)FriendConfig.Instance);
		if (!FunctionConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FunctionConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)FunctionConfig.Instance);
		if (!FurnitureConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::FurnitureConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)FurnitureConfig.Instance);
		if (!GachaAccumulateConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GachaAccumulateConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)GachaAccumulateConfig.Instance);
		if (!GachaConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GachaConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)GachaConfig.Instance);
		if (!GameSettingsConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GameSettingsConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)GameSettingsConfig.Instance);
		if (!GamepadConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GamepadConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)GamepadConfig.Instance);
		if (!GetWayConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GetWayConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)GetWayConfig.Instance);
		if (!GiftPackageConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GiftPackageConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)GiftPackageConfig.Instance);
		if (!GolemHackingConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GolemHackingConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)GolemHackingConfig.Instance);
		if (!GuessJokerConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GuessJokerConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)GuessJokerConfig.Instance);
		if (!GuideConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::GuideConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)GuideConfig.Instance);
		if (!HandBookConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::HandBookConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)HandBookConfig.Instance);
		if (!HelpConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::HelpConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)HelpConfig.Instance);
		if (!HonamiStoryConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::HonamiStoryConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)HonamiStoryConfig.Instance);
		if (!InfluenceConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InfluenceConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)InfluenceConfig.Instance);
		if (!InfoDisplayModuleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InfoDisplayModuleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)InfoDisplayModuleConfig.Instance);
		if (!InstanceDungeonConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::InstanceDungeonConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)InstanceDungeonConfig.Instance);
		if (!ItemExchangeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ItemExchangeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ItemExchangeConfig.Instance);
		if (!KingShipConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::KingShipConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)KingShipConfig.Instance);
		if (!LanguageConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LanguageConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)LanguageConfig.Instance);
		if (!LevelPlayConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LevelPlayConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)LevelPlayConfig.Instance);
		if (!LevelPlayReportConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LevelPlayReportConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)LevelPlayReportConfig.Instance);
		if (!LevelUpConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LevelUpConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)LevelUpConfig.Instance);
		if (!LifePointDrawConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LifePointDrawConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)LifePointDrawConfig.Instance);
		if (!LoadingConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LoadingConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)LoadingConfig.Instance);
		if (!LogReportConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LogReportConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)LogReportConfig.Instance);
		if (!LoginConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LoginConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)LoginConfig.Instance);
		if (!LordGymConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::LordGymConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)LordGymConfig.Instance);
		if (!MailConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MailConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MailConfig.Instance);
		if (!MappingConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MappingConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MappingConfig.Instance);
		if (!MechaAudioConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MechaAudioConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MechaAudioConfig.Instance);
		if (!MechaSystemConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MechaSystemConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MechaSystemConfig.Instance);
		if (!MenuBaseConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MenuBaseConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MenuBaseConfig.Instance);
		if (!MonsterInfoConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MonsterInfoConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MonsterInfoConfig.Instance);
		if (!MonthCardConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MonthCardConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MonthCardConfig.Instance);
		if (!MoonChasingHandbookConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MoonChasingHandbookConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MoonChasingHandbookConfig.Instance);
		if (!MoonChasingMemoryConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MoonChasingMemoryConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MoonChasingMemoryConfig.Instance);
		if (!MoonChasingRewardConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MoonChasingRewardConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MoonChasingRewardConfig.Instance);
		if (!MoonTogetherConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MoonTogetherConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MoonTogetherConfig.Instance);
		if (!MotionConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MotionConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MotionConfig.Instance);
		if (!MotorConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MotorConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MotorConfig.Instance);
		if (!MotorDiyConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MotorDiyConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MotorDiyConfig.Instance);
		if (!MotorcycleArrowConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MotorcycleArrowConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MotorcycleArrowConfig.Instance);
		if (!MotorcycleMusicPlayerConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MotorcycleMusicPlayerConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MotorcycleMusicPlayerConfig.Instance);
		if (!MowingTowerConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::MowingTowerConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)MowingTowerConfig.Instance);
		if (!NpcIconConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::NpcIconConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)NpcIconConfig.Instance);
		if (!PayItemConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PayItemConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PayItemConfig.Instance);
		if (!PayShopConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PayShopConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PayShopConfig.Instance);
		if (!PhantomBattleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhantomBattleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PhantomBattleConfig.Instance);
		if (!PhonographConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhonographConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PhonographConfig.Instance);
		if (!PhotographConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PhotographConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PhotographConfig.Instance);
		if (!PinballBattleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PinballBattleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PinballBattleConfig.Instance);
		if (!PinballConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PinballConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PinballConfig.Instance);
		if (!PlatformConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PlatformConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PlatformConfig.Instance);
		if (!PlayerInfoConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PlayerInfoConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PlayerInfoConfig.Instance);
		if (!PowerConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PowerConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PowerConfig.Instance);
		if (!PropertyIndexConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::PropertyIndexConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)PropertyIndexConfig.Instance);
		if (!QuestNewConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::QuestNewConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)QuestNewConfig.Instance);
		if (!QuestTreeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::QuestTreeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)QuestTreeConfig.Instance);
		if (!RacingBetsConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RacingBetsConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RacingBetsConfig.Instance);
		if (!RedDotConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RedDotConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RedDotConfig.Instance);
		if (!RenderModuleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RenderModuleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RenderModuleConfig.Instance);
		if (!RoguelikeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoguelikeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RoguelikeConfig.Instance);
		if (!RoleDevConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleDevConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RoleDevConfig.Instance);
		if (!RoleFavorConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleFavorConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RoleFavorConfig.Instance);
		if (!RoleResonanceConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleResonanceConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RoleResonanceConfig.Instance);
		if (!RoleSkillConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleSkillConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RoleSkillConfig.Instance);
		if (!RoleSkinTrialConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleSkinTrialConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RoleSkinTrialConfig.Instance);
		if (!RoleTowerConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RoleTowerConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RoleTowerConfig.Instance);
		if (!RouletteConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::RouletteConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)RouletteConfig.Instance);
		if (!ShipTowerConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ShipTowerConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ShipTowerConfig.Instance);
		if (!ShopConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::ShopConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)ShopConfig.Instance);
		if (!SignalDecodeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SignalDecodeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)SignalDecodeConfig.Instance);
		if (!SkeletalObserverConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SkeletalObserverConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)SkeletalObserverConfig.Instance);
		if (!SortConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SortConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)SortConfig.Instance);
		if (!SpecialItemConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SpecialItemConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)SpecialItemConfig.Instance);
		if (!SubPackageConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SubPackageConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)SubPackageConfig.Instance);
		if (!SurvivorsRogueConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SurvivorsRogueConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)SurvivorsRogueConfig.Instance);
		if (!SwimConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::SwimConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)SwimConfig.Instance);
		if (!TaskConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TaskConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)TaskConfig.Instance);
		if (!TextConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TextConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)TextConfig.Instance);
		if (!TimeOfDayConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TimeOfDayConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)TimeOfDayConfig.Instance);
		if (!TimeScheduleConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TimeScheduleConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)TimeScheduleConfig.Instance);
		if (!TowerClimbConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TowerClimbConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)TowerClimbConfig.Instance);
		if (!TowerDayConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TowerDayConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)TowerDayConfig.Instance);
		if (!TrapDefenseConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TrapDefenseConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)TrapDefenseConfig.Instance);
		if (!TutorialConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::TutorialConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)TutorialConfig.Instance);
		if (!UiResourceConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::UiResourceConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)UiResourceConfig.Instance);
		if (!UiRoleCameraConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::UiRoleCameraConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)UiRoleCameraConfig.Instance);
		if (!UiViewConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::UiViewConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)UiViewConfig.Instance);
		if (!VideoConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::VideoConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)VideoConfig.Instance);
		if (!VisionRecommendConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::VisionRecommendConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)VisionRecommendConfig.Instance);
		if (!WeaponComponentConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeaponComponentConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)WeaponComponentConfig.Instance);
		if (!WeaponConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeaponConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)WeaponConfig.Instance);
		if (!WeekCardConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeekCardConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)WeekCardConfig.Instance);
		if (!WeeklyChallengeConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeeklyChallengeConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)WeeklyChallengeConfig.Instance);
		if (!WeeklyRogueConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WeeklyRogueConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)WeeklyRogueConfig.Instance);
		if (!WheelTowerConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WheelTowerConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)WheelTowerConfig.Instance);
		if (!WorldConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WorldConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)WorldConfig.Instance);
		if (!WorldLevelConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WorldLevelConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)WorldLevelConfig.Instance);
		if (!WuWuLogisticsConfig.CreateInstance())
		{
			Log.Instance.Error((ELogModule)13, (ELogAuthor)64, "global::WuWuLogisticsConfig 配置创建单例失败", default(ReadOnlySpan<(string, object)>));
			return false;
		}
		Configs.Add((ConfigBase)(object)WuWuLogisticsConfig.Instance);
		return true;
	}

	public static bool Init()
	{
		for (int i = 0; i < Configs.Count; i++)
		{
			ConfigBase val = Configs[i];
			if (!val.Init())
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 配置初始化失败", default(ReadOnlySpan<(string, object)>));
				return false;
			}
		}
		return true;
	}

	public static bool Clear()
	{
		bool result = true;
		for (int i = 0; i < Configs.Count; i++)
		{
			ConfigBase val = Configs[i];
			try
			{
				if (!val.Clear())
				{
					Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 配置清理失败", default(ReadOnlySpan<(string, object)>));
					result = false;
				}
			}
			catch (Exception ex)
			{
				Log.Instance.Error((ELogModule)13, (ELogAuthor)64, ((object)val).GetType().FullName + " 配置清理失败", new ReadOnlySpan<(string, object)>(("ex:", (object)ex.ToString())));
				result = false;
			}
		}
		return result;
	}
}
