using System;

public static class ELogModuleExtensions
{
	public static string ToEnumString(this ELogModule value)
	{
		return value switch
		{
			ELogModule.Engine => "Engine", 
			ELogModule.UiEditor => "UiEditor", 
			ELogModule.ResourceCheck => "ResourceCheck", 
			ELogModule.IllegalCodeCheck => "IllegalCodeCheck", 
			ELogModule.Temp => "Temp", 
			ELogModule.HotPatch => "HotPatch", 
			ELogModule.Log => "Log", 
			ELogModule.ExportProto => "ExportProto", 
			ELogModule.Core => "Core", 
			ELogModule.Entity => "Entity", 
			ELogModule.Event => "Event", 
			ELogModule.Json => "Json", 
			ELogModule.P4 => "P4", 
			ELogModule.Config => "Config", 
			ELogModule.CommonDbConnect => "CommonDbConnect", 
			ELogModule.Pool => "Pool", 
			ELogModule.Container => "Container", 
			ELogModule.UiCore => "UiCore", 
			ELogModule.Net => "Net", 
			ELogModule.Object => "Object", 
			ELogModule.Resource => "Resource", 
			ELogModule.Tick => "Tick", 
			ELogModule.Timer => "Timer", 
			ELogModule.Game => "Game", 
			ELogModule.Render => "Render", 
			ELogModule.Preload => "Preload", 
			ELogModule.StateMachine => "StateMachine", 
			ELogModule.BehaviorTree => "BehaviorTree", 
			ELogModule.Camera => "Camera", 
			ELogModule.Character => "Character", 
			ELogModule.TextUtil => "TextUtil", 
			ELogModule.Input => "Input", 
			ELogModule.InputSettings => "InputSettings", 
			ELogModule.Level => "Level", 
			ELogModule.Audio => "Audio", 
			ELogModule.Battle => "Battle", 
			ELogModule.UiModel => "UiModel", 
			ELogModule.UiModelMorph => "UiModelMorph", 
			ELogModule.BpBridge => "BpBridge", 
			ELogModule.TaskGraph => "TaskGraph", 
			ELogModule.UiCommon => "UiCommon", 
			ELogModule.ConfirmBox => "ConfirmBox", 
			ELogModule.UiTabModule => "UiTabModule", 
			ELogModule.SceneTeam => "SceneTeam", 
			ELogModule.MultiPlayerTeam => "MultiPlayerTeam", 
			ELogModule.Formation => "Formation", 
			ELogModule.PianoGameplay => "PianoGameplay", 
			ELogModule.Darts => "Darts", 
			ELogModule.Jellyfish => "Jellyfish", 
			ELogModule.ErrorCode => "ErrorCode", 
			ELogModule.Functional => "Functional", 
			ELogModule.Gm => "Gm", 
			ELogModule.Guide => "Guide", 
			ELogModule.Inventory => "Inventory", 
			ELogModule.Item => "Item", 
			ELogModule.ItemHint => "ItemHint", 
			ELogModule.LevelUp => "LevelUp", 
			ELogModule.Login => "Login", 
			ELogModule.Mail => "Mail", 
			ELogModule.Map => "Map", 
			ELogModule.MingSuTi => "MingSuTi", 
			ELogModule.Phantom => "Phantom", 
			ELogModule.Reconnect => "Reconnect", 
			ELogModule.Reward => "Reward", 
			ELogModule.RewardItem => "RewardItem", 
			ELogModule.Role => "Role", 
			ELogModule.Personal => "Personal", 
			ELogModule.Shop => "Shop", 
			ELogModule.Tape => "Tape", 
			ELogModule.UiCamera => "UiCamera", 
			ELogModule.CameraAnimation => "CameraAnimation", 
			ELogModule.UiComponent => "UiComponent", 
			ELogModule.ModuleUtil => "ModuleUtil", 
			ELogModule.Weapon => "Weapon", 
			ELogModule.Bullet => "Bullet", 
			ELogModule.Pawn => "Pawn", 
			ELogModule.SceneItem => "SceneItem", 
			ELogModule.RenderCharacter => "RenderCharacter", 
			ELogModule.RenderBattle => "RenderBattle", 
			ELogModule.RenderEffect => "RenderEffect", 
			ELogModule.RenderGI => "RenderGI", 
			ELogModule.RenderScene => "RenderScene", 
			ELogModule.RenderUtil => "RenderUtil", 
			ELogModule.World => "World", 
			ELogModule.GameMode => "GameMode", 
			ELogModule.Movement => "Movement", 
			ELogModule.Test => "Test", 
			ELogModule.LevelExperienceComponent => "LevelExperienceComponent", 
			ELogModule.LoopScrollView => "LoopScrollView", 
			ELogModule.ScrollViewGrid => "ScrollViewGrid", 
			ELogModule.LevelSequencePlayer => "LevelSequencePlayer", 
			ELogModule.GachaSequencePlayer => "GachaSequencePlayer", 
			ELogModule.UiSceneRoleActor => "UiSceneRoleActor", 
			ELogModule.CreateCharacter => "CreateCharacter", 
			ELogModule.TimeOfDay => "TimeOfDay", 
			ELogModule.ModelUtil => "ModelUtil", 
			ELogModule.Editor => "Editor", 
			ELogModule.AI => "AI", 
			ELogModule.LevelAi => "LevelAi", 
			ELogModule.PowerModule => "PowerModule", 
			ELogModule.WorldLevel => "WorldLevel", 
			ELogModule.TriggerVolume => "TriggerVolume", 
			ELogModule.GenericPrompt => "GenericPrompt", 
			ELogModule.SceneGameplay => "SceneGameplay", 
			ELogModule.SceneStep => "SceneStep", 
			ELogModule.InstanceDungeon => "InstanceDungeon", 
			ELogModule.Quest => "Quest", 
			ELogModule.QuestResource => "QuestResource", 
			ELogModule.QuestRecall => "QuestRecall", 
			ELogModule.LevelPlay => "LevelPlay", 
			ELogModule.AlertArea => "AlertArea", 
			ELogModule.WuYinModel => "WuYinModel", 
			ELogModule.ControlScreen => "ControlScreen", 
			ELogModule.BuffItem => "BuffItem", 
			ELogModule.Marquee => "Marquee", 
			ELogModule.Plot => "Plot", 
			ELogModule.KuroSdk => "KuroSdk", 
			ELogModule.ResonanceEffect => "ResonanceEffect", 
			ELogModule.RoleResonance => "RoleResonance", 
			ELogModule.RedDot => "RedDot", 
			ELogModule.DebugView => "DebugView", 
			ELogModule.ProtocolMonitor => "ProtocolMonitor", 
			ELogModule.LevelEvent => "LevelEvent", 
			ELogModule.LevelCondition => "LevelCondition", 
			ELogModule.ActivityCondition => "ActivityCondition", 
			ELogModule.LevelConditionRegistry => "LevelConditionRegistry", 
			ELogModule.UiSceneManager => "UiSceneManager", 
			ELogModule.Loading => "Loading", 
			ELogModule.GamePlayTimer => "GamePlayTimer", 
			ELogModule.Menu => "Menu", 
			ELogModule.InputManager => "InputManager", 
			ELogModule.UiTimeDilation => "UiTimeDilation", 
			ELogModule.UiAnimation => "UiAnimation", 
			ELogModule.Interaction => "Interaction", 
			ELogModule.SneakUi => "SneakUi", 
			ELogModule.CollectActor => "CollectActor", 
			ELogModule.Video => "Video", 
			ELogModule.Area => "Area", 
			ELogModule.ElementBall => "ElementBall", 
			ELogModule.Stat => "Stat", 
			ELogModule.LogReport => "LogReport", 
			ELogModule.SaveUtil => "SaveUtil", 
			ELogModule.Platform => "Platform", 
			ELogModule.PlatformSdk => "PlatformSdk", 
			ELogModule.PublicUtil => "PublicUtil", 
			ELogModule.ShortKeysExitView => "ShortKeysExitView", 
			ELogModule.MultiplayerCombat => "MultiplayerCombat", 
			ELogModule.CombatInfo => "CombatInfo", 
			ELogModule.Controller => "Controller", 
			ELogModule.FilterSortView => "FilterSortView", 
			ELogModule.Friend => "Friend", 
			ELogModule.Cursor => "Cursor", 
			ELogModule.UiNavigation => "UiNavigation", 
			ELogModule.UiNavigationHotKey => "UiNavigationHotKey", 
			ELogModule.Chat => "Chat", 
			ELogModule.Track => "Track", 
			ELogModule.Performance => "Performance", 
			ELogModule.GeneralLogicTree => "GeneralLogicTree", 
			ELogModule.Pay => "Pay", 
			ELogModule.TimeUtil => "TimeUtil", 
			ELogModule.Gacha => "Gacha", 
			ELogModule.Calabash => "Calabash", 
			ELogModule.ItemExchange => "ItemExchange", 
			ELogModule.AdventureGuide => "AdventureGuide", 
			ELogModule.Tutorial => "Tutorial", 
			ELogModule.Weather => "Weather", 
			ELogModule.InfoDisplay => "InfoDisplay", 
			ELogModule.Scene3dUi => "Scene3dUi", 
			ELogModule.LguiUtil => "LguiUtil", 
			ELogModule.Cook => "Cook", 
			ELogModule.GenericLayoutNew => "GenericLayoutNew", 
			ELogModule.UiFloatContainer => "UiFloatContainer", 
			ELogModule.InfluenceReputation => "InfluenceReputation", 
			ELogModule.HudUnit => "HudUnit", 
			ELogModule.CycleTower => "CycleTower", 
			ELogModule.TowerDefense => "TowerDefense", 
			ELogModule.Animal => "Animal", 
			ELogModule.Recorder => "Recorder", 
			ELogModule.ManufactureCommon => "ManufactureCommon", 
			ELogModule.Compose => "Compose", 
			ELogModule.Forging => "Forging", 
			ELogModule.UiLoginSceneManager => "UiLoginSceneManager", 
			ELogModule.HotFixSceneManager => "HotFixSceneManager", 
			ELogModule.Advice => "Advice", 
			ELogModule.LocalStorage => "LocalStorage", 
			ELogModule.ServerStorage => "ServerStorage", 
			ELogModule.HandBook => "HandBook", 
			ELogModule.ActorSystem => "ActorSystem", 
			ELogModule.UiModelResourcesManager => "UiModelResourcesManager", 
			ELogModule.NPC => "NPC", 
			ELogModule.BasePerform => "BasePerform", 
			ELogModule.Achievement => "Achievement", 
			ELogModule.NewFlag => "NewFlag", 
			ELogModule.Heartbeat => "Heartbeat", 
			ELogModule.UiManager => "UiManager", 
			ELogModule.BattleUiSet => "BattleUiSet", 
			ELogModule.StackContainer => "StackContainer", 
			ELogModule.PlotContainer => "PlotContainer", 
			ELogModule.DataTableUtil => "DataTableUtil", 
			ELogModule.PanelQte => "PanelQte", 
			ELogModule.CommonQte => "CommonQte", 
			ELogModule.ComboTeaching => "ComboTeaching", 
			ELogModule.Activity => "Activity", 
			ELogModule.Teleport => "Teleport", 
			ELogModule.TeleportMisc => "TeleportMisc", 
			ELogModule.TextLanguageSearch => "TextLanguageSearch", 
			ELogModule.UiViewContainer => "UiViewContainer", 
			ELogModule.UiLayer => "UiLayer", 
			ELogModule.UiMask => "UiMask", 
			ELogModule.UiImageSetting => "UiImageSetting", 
			ELogModule.UiPrefabLoad => "UiPrefabLoad", 
			ELogModule.PerfHeatmap => "PerfHeatmap", 
			ELogModule.SeamlessTravel => "SeamlessTravel", 
			ELogModule.Filter => "Filter", 
			ELogModule.Sort => "Sort", 
			ELogModule.UiTickConditionModule => "UiTickConditionModule", 
			ELogModule.TsUiSceneRoleActor => "TsUiSceneRoleActor", 
			ELogModule.MultiTextCsvModule => "MultiTextCsvModule", 
			ELogModule.BlackScreen => "BlackScreen", 
			ELogModule.DynamicMaskButton => "DynamicMaskButton", 
			ELogModule.Roguelike => "Roguelike", 
			ELogModule.RogueBattle => "RogueBattle", 
			ELogModule.SkipInterface => "SkipInterface", 
			ELogModule.TickController => "TickController", 
			ELogModule.ExploreProgress => "ExploreProgress", 
			ELogModule.ExploreLevel => "ExploreLevel", 
			ELogModule.Blur => "Blur", 
			ELogModule.AndroidBack => "AndroidBack", 
			ELogModule.CloudGame => "CloudGame", 
			ELogModule.FrequencyMonitor => "FrequencyMonitor", 
			ELogModule.Photo => "Photo", 
			ELogModule.PhotoCamera => "PhotoCamera", 
			ELogModule.FragmentMemory => "FragmentMemory", 
			ELogModule.Push => "Push", 
			ELogModule.LogUpload => "LogUpload", 
			ELogModule.Perception => "Perception", 
			ELogModule.MoonChasing => "MoonChasing", 
			ELogModule.MowingRisk => "MowingRisk", 
			ELogModule.VersionPreheat => "VersionPreheat", 
			ELogModule.Spring25 => "Spring25", 
			ELogModule.SolarSpeed => "SolarSpeed", 
			ELogModule.InviteNewbie => "InviteNewbie", 
			ELogModule.RacingBets => "RacingBets", 
			ELogModule.RacingBetsDungeon => "RacingBetsDungeon", 
			ELogModule.PortalGamePlay => "PortalGamePlay", 
			ELogModule.ActivityRegress => "ActivityRegress", 
			ELogModule.Vehicle => "Vehicle", 
			ELogModule.ScratchTicket => "ScratchTicket", 
			ELogModule.FloroRanch => "FloroRanch", 
			ELogModule.FloroRanchGamePlay => "FloroRanchGamePlay", 
			ELogModule.GameSettings => "GameSettings", 
			ELogModule.MobileInputSwitch => "MobileInputSwitch", 
			ELogModule.DreamLink => "DreamLink", 
			ELogModule.RoleSkin => "RoleSkin", 
			ELogModule.WeaponSkin => "WeaponSkin", 
			ELogModule.FlySkin => "FlySkin", 
			ELogModule.Dockyard => "Dockyard", 
			ELogModule.FilterWithState => "FilterWithState", 
			ELogModule.ResponsibilityChain => "ResponsibilityChain", 
			ELogModule.LevelPlayReport => "LevelPlayReport", 
			ELogModule.ActivityDirectTrain => "ActivityDirectTrain", 
			ELogModule.Optimization => "Optimization", 
			ELogModule.Fishing => "Fishing", 
			ELogModule.ShipTower => "ShipTower", 
			ELogModule.UiAsyncTask => "UiAsyncTask", 
			ELogModule.WeeklyRogue => "WeeklyRogue", 
			ELogModule.Chess => "Chess", 
			ELogModule.SummonGongduola => "SummonGongduola", 
			ELogModule.CiacconaGal => "CiacconaGal", 
			ELogModule.DangoMonopoly => "DangoMonopoly", 
			ELogModule.TermExplanation => "TermExplanation", 
			ELogModule.SplashScreenTask => "SplashScreenTask", 
			ELogModule.PhantomArena => "PhantomArena", 
			ELogModule.Shower => "Shower", 
			ELogModule.SceneItemCurveControl => "SceneItemCurveControl", 
			ELogModule.TemplateEntitySpawner => "TemplateEntitySpawner", 
			ELogModule.ChargeSlash => "ChargeSlash", 
			ELogModule.Morale => "Morale", 
			ELogModule.LevelFlow => "LevelFlow", 
			ELogModule.TimeDilation => "TimeDilation", 
			ELogModule.KingShip => "KingShip", 
			ELogModule.TuningStand => "TuningStand", 
			ELogModule.CommonGameMainView => "CommonGameMainView", 
			ELogModule.TowerDefenseEvent => "TowerDefenseEvent", 
			ELogModule.TowerDefenseBattle => "TowerDefenseBattle", 
			ELogModule.TouchUiEdit => "TouchUiEdit", 
			ELogModule.PsGamepadFeedback => "PsGamepadFeedback", 
			ELogModule.HonamiStory => "HonamiStory", 
			ELogModule.AnimNotify => "AnimNotify", 
			ELogModule.ActivityFunPlay => "ActivityFunPlay", 
			ELogModule.HomeBtn => "HomeBtn", 
			ELogModule.DailyActivity => "DailyActivity", 
			ELogModule.RoleDev => "RoleDev", 
			ELogModule.SurvivorsRogue => "SurvivorsRogue", 
			ELogModule.FightPhotograph => "FightPhotograph", 
			ELogModule.Photograph => "Photograph", 
			ELogModule.MeshStream => "MeshStream", 
			ELogModule.CalabashSkin => "CalabashSkin", 
			ELogModule.QuestTree => "QuestTree", 
			ELogModule.ActivityPreWarm => "ActivityPreWarm", 
			ELogModule.LevelListener => "LevelListener", 
			ELogModule.MultiTemplateScrollView => "MultiTemplateScrollView", 
			ELogModule.GridDelegate => "GridDelegate", 
			ELogModule.MultiTemplateComponent => "MultiTemplateComponent", 
			ELogModule.SubPackageDownLoad => "SubPackageDownLoad", 
			ELogModule.Infrastructure => "Infrastructure", 
			ELogModule.VillageInfr => "VillageInfr", 
			ELogModule.RollBlock => "RollBlock", 
			ELogModule.AutoPilot => "AutoPilot", 
			ELogModule.VehicleStream => "VehicleStream", 
			ELogModule.Panoramic => "Panoramic", 
			ELogModule.Motor => "Motor", 
			ELogModule.PilotThrow => "PilotThrow", 
			ELogModule.MovieMode => "MovieMode", 
			ELogModule.DeadEye => "DeadEye", 
			ELogModule.WheelTower => "WheelTower", 
			ELogModule.MotorParkour => "MotorParkour", 
			ELogModule.MotorRailMove => "MotorRailMove", 
			ELogModule.PhantomInteraction => "PhantomInteraction", 
			ELogModule.PhoneSystem => "PhoneSystem", 
			ELogModule.SunSpirit => "SunSpirit", 
			ELogModule.Encircle => "Encircle", 
			ELogModule.MotorFightActivity => "MotorFightActivity", 
			ELogModule.ActivityTotalTopUp => "ActivityTotalTopUp", 
			ELogModule.SpringManor => "SpringManor", 
			ELogModule.GuessJokerCard => "GuessJokerCard", 
			ELogModule.Drinks => "Drinks", 
			ELogModule.DropCatch => "DropCatch", 
			ELogModule.RhythmGame => "RhythmGame", 
			ELogModule.SlidingBlocks => "SlidingBlocks", 
			ELogModule.Pinball => "Pinball", 
			ELogModule.RoleOrnament => "RoleOrnament", 
			ELogModule.Decoration => "Decoration", 
			ELogModule.FlagChallenge => "FlagChallenge", 
			ELogModule.BossPiling => "BossPiling", 
			ELogModule.PinballBattle => "PinballBattle", 
			ELogModule.GolemHacking => "GolemHacking", 
			ELogModule.ProjectorPuzzle => "ProjectorPuzzle", 
			ELogModule.WeeklyChallenge => "WeeklyChallenge", 
			ELogModule.QuickHack => "QuickHack", 
			ELogModule.IosAudit => "IosAudit", 
			ELogModule.DollGrabMachine => "DollGrabMachine", 
			ELogModule.Roverlike => "Roverlike", 
			ELogModule.MusicalInstrument => "MusicalInstrument", 
			ELogModule.QuestMultiLine => "QuestMultiLine", 
			ELogModule.PathDrivenActor => "PathDrivenActor", 
			ELogModule.Capability => "Capability", 
			ELogModule.Sheriff => "Sheriff", 
			ELogModule.DangoBrawl => "DangoBrawl", 
			ELogModule.MatchThree => "MatchThree", 
			ELogModule.Giant => "Giant", 
			ELogModule.WuWaGo => "WuWaGo", 
			ELogModule.Season => "Season", 
			ELogModule.Kurotato => "Kurotato", 
			ELogModule.ComboTimeline => "ComboTimeline", 
			ELogModule.SolarSchool => "SolarSchool", 
			ELogModule.VisualNovel => "VisualNovel", 
			ELogModule.Mecha => "Mecha", 
			ELogModule.RedNameMonster => "RedNameMonster", 
			ELogModule.MechaSync => "MechaSync", 
			ELogModule.AberrantWeather => "AberrantWeather", 
			_ => value.ToString(), 
		};
	}

	public static ELogModule FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 ELogModule 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out ELogModule value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = ELogModule.Engine;
			return false;
		}
		switch (name)
		{
		case "Engine":
			value = ELogModule.Engine;
			return true;
		case "UiEditor":
			value = ELogModule.UiEditor;
			return true;
		case "ResourceCheck":
			value = ELogModule.ResourceCheck;
			return true;
		case "IllegalCodeCheck":
			value = ELogModule.IllegalCodeCheck;
			return true;
		case "Temp":
			value = ELogModule.Temp;
			return true;
		case "HotPatch":
			value = ELogModule.HotPatch;
			return true;
		case "Log":
			value = ELogModule.Log;
			return true;
		case "ExportProto":
			value = ELogModule.ExportProto;
			return true;
		case "Core":
			value = ELogModule.Core;
			return true;
		case "Entity":
			value = ELogModule.Entity;
			return true;
		case "Event":
			value = ELogModule.Event;
			return true;
		case "Json":
			value = ELogModule.Json;
			return true;
		case "P4":
			value = ELogModule.P4;
			return true;
		case "Config":
			value = ELogModule.Config;
			return true;
		case "CommonDbConnect":
			value = ELogModule.CommonDbConnect;
			return true;
		case "Pool":
			value = ELogModule.Pool;
			return true;
		case "Container":
			value = ELogModule.Container;
			return true;
		case "UiCore":
			value = ELogModule.UiCore;
			return true;
		case "Net":
			value = ELogModule.Net;
			return true;
		case "Object":
			value = ELogModule.Object;
			return true;
		case "Resource":
			value = ELogModule.Resource;
			return true;
		case "Tick":
			value = ELogModule.Tick;
			return true;
		case "Timer":
			value = ELogModule.Timer;
			return true;
		case "Game":
			value = ELogModule.Game;
			return true;
		case "Render":
			value = ELogModule.Render;
			return true;
		case "Preload":
			value = ELogModule.Preload;
			return true;
		case "StateMachine":
			value = ELogModule.StateMachine;
			return true;
		case "BehaviorTree":
			value = ELogModule.BehaviorTree;
			return true;
		case "Camera":
			value = ELogModule.Camera;
			return true;
		case "Character":
			value = ELogModule.Character;
			return true;
		case "TextUtil":
			value = ELogModule.TextUtil;
			return true;
		case "Input":
			value = ELogModule.Input;
			return true;
		case "InputSettings":
			value = ELogModule.InputSettings;
			return true;
		case "Level":
			value = ELogModule.Level;
			return true;
		case "Audio":
			value = ELogModule.Audio;
			return true;
		case "Battle":
			value = ELogModule.Battle;
			return true;
		case "UiModel":
			value = ELogModule.UiModel;
			return true;
		case "UiModelMorph":
			value = ELogModule.UiModelMorph;
			return true;
		case "BpBridge":
			value = ELogModule.BpBridge;
			return true;
		case "TaskGraph":
			value = ELogModule.TaskGraph;
			return true;
		case "UiCommon":
			value = ELogModule.UiCommon;
			return true;
		case "ConfirmBox":
			value = ELogModule.ConfirmBox;
			return true;
		case "UiTabModule":
			value = ELogModule.UiTabModule;
			return true;
		case "SceneTeam":
			value = ELogModule.SceneTeam;
			return true;
		case "MultiPlayerTeam":
			value = ELogModule.MultiPlayerTeam;
			return true;
		case "Formation":
			value = ELogModule.Formation;
			return true;
		case "PianoGameplay":
			value = ELogModule.PianoGameplay;
			return true;
		case "Darts":
			value = ELogModule.Darts;
			return true;
		case "Jellyfish":
			value = ELogModule.Jellyfish;
			return true;
		case "ErrorCode":
			value = ELogModule.ErrorCode;
			return true;
		case "Functional":
			value = ELogModule.Functional;
			return true;
		case "Gm":
			value = ELogModule.Gm;
			return true;
		case "Guide":
			value = ELogModule.Guide;
			return true;
		case "Inventory":
			value = ELogModule.Inventory;
			return true;
		case "Item":
			value = ELogModule.Item;
			return true;
		case "ItemHint":
			value = ELogModule.ItemHint;
			return true;
		case "LevelUp":
			value = ELogModule.LevelUp;
			return true;
		case "Login":
			value = ELogModule.Login;
			return true;
		case "Mail":
			value = ELogModule.Mail;
			return true;
		case "Map":
			value = ELogModule.Map;
			return true;
		case "MingSuTi":
			value = ELogModule.MingSuTi;
			return true;
		case "Phantom":
			value = ELogModule.Phantom;
			return true;
		case "Reconnect":
			value = ELogModule.Reconnect;
			return true;
		case "Reward":
			value = ELogModule.Reward;
			return true;
		case "RewardItem":
			value = ELogModule.RewardItem;
			return true;
		case "Role":
			value = ELogModule.Role;
			return true;
		case "Personal":
			value = ELogModule.Personal;
			return true;
		case "Shop":
			value = ELogModule.Shop;
			return true;
		case "Tape":
			value = ELogModule.Tape;
			return true;
		case "UiCamera":
			value = ELogModule.UiCamera;
			return true;
		case "CameraAnimation":
			value = ELogModule.CameraAnimation;
			return true;
		case "UiComponent":
			value = ELogModule.UiComponent;
			return true;
		case "ModuleUtil":
			value = ELogModule.ModuleUtil;
			return true;
		case "Weapon":
			value = ELogModule.Weapon;
			return true;
		case "Bullet":
			value = ELogModule.Bullet;
			return true;
		case "Pawn":
			value = ELogModule.Pawn;
			return true;
		case "SceneItem":
			value = ELogModule.SceneItem;
			return true;
		case "RenderCharacter":
			value = ELogModule.RenderCharacter;
			return true;
		case "RenderBattle":
			value = ELogModule.RenderBattle;
			return true;
		case "RenderEffect":
			value = ELogModule.RenderEffect;
			return true;
		case "RenderGI":
			value = ELogModule.RenderGI;
			return true;
		case "RenderScene":
			value = ELogModule.RenderScene;
			return true;
		case "RenderUtil":
			value = ELogModule.RenderUtil;
			return true;
		case "World":
			value = ELogModule.World;
			return true;
		case "GameMode":
			value = ELogModule.GameMode;
			return true;
		case "Movement":
			value = ELogModule.Movement;
			return true;
		case "Test":
			value = ELogModule.Test;
			return true;
		case "LevelExperienceComponent":
			value = ELogModule.LevelExperienceComponent;
			return true;
		case "LoopScrollView":
			value = ELogModule.LoopScrollView;
			return true;
		case "ScrollViewGrid":
			value = ELogModule.ScrollViewGrid;
			return true;
		case "LevelSequencePlayer":
			value = ELogModule.LevelSequencePlayer;
			return true;
		case "GachaSequencePlayer":
			value = ELogModule.GachaSequencePlayer;
			return true;
		case "UiSceneRoleActor":
			value = ELogModule.UiSceneRoleActor;
			return true;
		case "CreateCharacter":
			value = ELogModule.CreateCharacter;
			return true;
		case "TimeOfDay":
			value = ELogModule.TimeOfDay;
			return true;
		case "ModelUtil":
			value = ELogModule.ModelUtil;
			return true;
		case "Editor":
			value = ELogModule.Editor;
			return true;
		case "AI":
			value = ELogModule.AI;
			return true;
		case "LevelAi":
			value = ELogModule.LevelAi;
			return true;
		case "PowerModule":
			value = ELogModule.PowerModule;
			return true;
		case "WorldLevel":
			value = ELogModule.WorldLevel;
			return true;
		case "TriggerVolume":
			value = ELogModule.TriggerVolume;
			return true;
		case "GenericPrompt":
			value = ELogModule.GenericPrompt;
			return true;
		case "SceneGameplay":
			value = ELogModule.SceneGameplay;
			return true;
		case "SceneStep":
			value = ELogModule.SceneStep;
			return true;
		case "InstanceDungeon":
			value = ELogModule.InstanceDungeon;
			return true;
		case "Quest":
			value = ELogModule.Quest;
			return true;
		case "QuestResource":
			value = ELogModule.QuestResource;
			return true;
		case "QuestRecall":
			value = ELogModule.QuestRecall;
			return true;
		case "LevelPlay":
			value = ELogModule.LevelPlay;
			return true;
		case "AlertArea":
			value = ELogModule.AlertArea;
			return true;
		case "WuYinModel":
			value = ELogModule.WuYinModel;
			return true;
		case "ControlScreen":
			value = ELogModule.ControlScreen;
			return true;
		case "BuffItem":
			value = ELogModule.BuffItem;
			return true;
		case "Marquee":
			value = ELogModule.Marquee;
			return true;
		case "Plot":
			value = ELogModule.Plot;
			return true;
		case "KuroSdk":
			value = ELogModule.KuroSdk;
			return true;
		case "ResonanceEffect":
			value = ELogModule.ResonanceEffect;
			return true;
		case "RoleResonance":
			value = ELogModule.RoleResonance;
			return true;
		case "RedDot":
			value = ELogModule.RedDot;
			return true;
		case "DebugView":
			value = ELogModule.DebugView;
			return true;
		case "ProtocolMonitor":
			value = ELogModule.ProtocolMonitor;
			return true;
		case "LevelEvent":
			value = ELogModule.LevelEvent;
			return true;
		case "LevelCondition":
			value = ELogModule.LevelCondition;
			return true;
		case "ActivityCondition":
			value = ELogModule.ActivityCondition;
			return true;
		case "LevelConditionRegistry":
			value = ELogModule.LevelConditionRegistry;
			return true;
		case "UiSceneManager":
			value = ELogModule.UiSceneManager;
			return true;
		case "Loading":
			value = ELogModule.Loading;
			return true;
		case "GamePlayTimer":
			value = ELogModule.GamePlayTimer;
			return true;
		case "Menu":
			value = ELogModule.Menu;
			return true;
		case "InputManager":
			value = ELogModule.InputManager;
			return true;
		case "UiTimeDilation":
			value = ELogModule.UiTimeDilation;
			return true;
		case "UiAnimation":
			value = ELogModule.UiAnimation;
			return true;
		case "Interaction":
			value = ELogModule.Interaction;
			return true;
		case "SneakUi":
			value = ELogModule.SneakUi;
			return true;
		case "CollectActor":
			value = ELogModule.CollectActor;
			return true;
		case "Video":
			value = ELogModule.Video;
			return true;
		case "Area":
			value = ELogModule.Area;
			return true;
		case "ElementBall":
			value = ELogModule.ElementBall;
			return true;
		case "Stat":
			value = ELogModule.Stat;
			return true;
		case "LogReport":
			value = ELogModule.LogReport;
			return true;
		case "SaveUtil":
			value = ELogModule.SaveUtil;
			return true;
		case "Platform":
			value = ELogModule.Platform;
			return true;
		case "PlatformSdk":
			value = ELogModule.PlatformSdk;
			return true;
		case "PublicUtil":
			value = ELogModule.PublicUtil;
			return true;
		case "ShortKeysExitView":
			value = ELogModule.ShortKeysExitView;
			return true;
		case "MultiplayerCombat":
			value = ELogModule.MultiplayerCombat;
			return true;
		case "CombatInfo":
			value = ELogModule.CombatInfo;
			return true;
		case "Controller":
			value = ELogModule.Controller;
			return true;
		case "FilterSortView":
			value = ELogModule.FilterSortView;
			return true;
		case "Friend":
			value = ELogModule.Friend;
			return true;
		case "Cursor":
			value = ELogModule.Cursor;
			return true;
		case "UiNavigation":
			value = ELogModule.UiNavigation;
			return true;
		case "UiNavigationHotKey":
			value = ELogModule.UiNavigationHotKey;
			return true;
		case "Chat":
			value = ELogModule.Chat;
			return true;
		case "Track":
			value = ELogModule.Track;
			return true;
		case "Performance":
			value = ELogModule.Performance;
			return true;
		case "GeneralLogicTree":
			value = ELogModule.GeneralLogicTree;
			return true;
		case "Pay":
			value = ELogModule.Pay;
			return true;
		case "TimeUtil":
			value = ELogModule.TimeUtil;
			return true;
		case "Gacha":
			value = ELogModule.Gacha;
			return true;
		case "Calabash":
			value = ELogModule.Calabash;
			return true;
		case "ItemExchange":
			value = ELogModule.ItemExchange;
			return true;
		case "AdventureGuide":
			value = ELogModule.AdventureGuide;
			return true;
		case "Tutorial":
			value = ELogModule.Tutorial;
			return true;
		case "Weather":
			value = ELogModule.Weather;
			return true;
		case "InfoDisplay":
			value = ELogModule.InfoDisplay;
			return true;
		case "Scene3dUi":
			value = ELogModule.Scene3dUi;
			return true;
		case "LguiUtil":
			value = ELogModule.LguiUtil;
			return true;
		case "Cook":
			value = ELogModule.Cook;
			return true;
		case "GenericLayoutNew":
			value = ELogModule.GenericLayoutNew;
			return true;
		case "UiFloatContainer":
			value = ELogModule.UiFloatContainer;
			return true;
		case "InfluenceReputation":
			value = ELogModule.InfluenceReputation;
			return true;
		case "HudUnit":
			value = ELogModule.HudUnit;
			return true;
		case "CycleTower":
			value = ELogModule.CycleTower;
			return true;
		case "TowerDefense":
			value = ELogModule.TowerDefense;
			return true;
		case "Animal":
			value = ELogModule.Animal;
			return true;
		case "Recorder":
			value = ELogModule.Recorder;
			return true;
		case "ManufactureCommon":
			value = ELogModule.ManufactureCommon;
			return true;
		case "Compose":
			value = ELogModule.Compose;
			return true;
		case "Forging":
			value = ELogModule.Forging;
			return true;
		case "UiLoginSceneManager":
			value = ELogModule.UiLoginSceneManager;
			return true;
		case "HotFixSceneManager":
			value = ELogModule.HotFixSceneManager;
			return true;
		case "Advice":
			value = ELogModule.Advice;
			return true;
		case "LocalStorage":
			value = ELogModule.LocalStorage;
			return true;
		case "ServerStorage":
			value = ELogModule.ServerStorage;
			return true;
		case "HandBook":
			value = ELogModule.HandBook;
			return true;
		case "ActorSystem":
			value = ELogModule.ActorSystem;
			return true;
		case "UiModelResourcesManager":
			value = ELogModule.UiModelResourcesManager;
			return true;
		case "NPC":
			value = ELogModule.NPC;
			return true;
		case "BasePerform":
			value = ELogModule.BasePerform;
			return true;
		case "Achievement":
			value = ELogModule.Achievement;
			return true;
		case "NewFlag":
			value = ELogModule.NewFlag;
			return true;
		case "Heartbeat":
			value = ELogModule.Heartbeat;
			return true;
		case "UiManager":
			value = ELogModule.UiManager;
			return true;
		case "BattleUiSet":
			value = ELogModule.BattleUiSet;
			return true;
		case "StackContainer":
			value = ELogModule.StackContainer;
			return true;
		case "PlotContainer":
			value = ELogModule.PlotContainer;
			return true;
		case "DataTableUtil":
			value = ELogModule.DataTableUtil;
			return true;
		case "PanelQte":
			value = ELogModule.PanelQte;
			return true;
		case "CommonQte":
			value = ELogModule.CommonQte;
			return true;
		case "ComboTeaching":
			value = ELogModule.ComboTeaching;
			return true;
		case "Activity":
			value = ELogModule.Activity;
			return true;
		case "Teleport":
			value = ELogModule.Teleport;
			return true;
		case "TeleportMisc":
			value = ELogModule.TeleportMisc;
			return true;
		case "TextLanguageSearch":
			value = ELogModule.TextLanguageSearch;
			return true;
		case "UiViewContainer":
			value = ELogModule.UiViewContainer;
			return true;
		case "UiLayer":
			value = ELogModule.UiLayer;
			return true;
		case "UiMask":
			value = ELogModule.UiMask;
			return true;
		case "UiImageSetting":
			value = ELogModule.UiImageSetting;
			return true;
		case "UiPrefabLoad":
			value = ELogModule.UiPrefabLoad;
			return true;
		case "PerfHeatmap":
			value = ELogModule.PerfHeatmap;
			return true;
		case "SeamlessTravel":
			value = ELogModule.SeamlessTravel;
			return true;
		case "Filter":
			value = ELogModule.Filter;
			return true;
		case "Sort":
			value = ELogModule.Sort;
			return true;
		case "UiTickConditionModule":
			value = ELogModule.UiTickConditionModule;
			return true;
		case "TsUiSceneRoleActor":
			value = ELogModule.TsUiSceneRoleActor;
			return true;
		case "MultiTextCsvModule":
			value = ELogModule.MultiTextCsvModule;
			return true;
		case "BlackScreen":
			value = ELogModule.BlackScreen;
			return true;
		case "DynamicMaskButton":
			value = ELogModule.DynamicMaskButton;
			return true;
		case "Roguelike":
			value = ELogModule.Roguelike;
			return true;
		case "RogueBattle":
			value = ELogModule.RogueBattle;
			return true;
		case "SkipInterface":
			value = ELogModule.SkipInterface;
			return true;
		case "TickController":
			value = ELogModule.TickController;
			return true;
		case "ExploreProgress":
			value = ELogModule.ExploreProgress;
			return true;
		case "ExploreLevel":
			value = ELogModule.ExploreLevel;
			return true;
		case "Blur":
			value = ELogModule.Blur;
			return true;
		case "AndroidBack":
			value = ELogModule.AndroidBack;
			return true;
		case "CloudGame":
			value = ELogModule.CloudGame;
			return true;
		case "FrequencyMonitor":
			value = ELogModule.FrequencyMonitor;
			return true;
		case "Photo":
			value = ELogModule.Photo;
			return true;
		case "PhotoCamera":
			value = ELogModule.PhotoCamera;
			return true;
		case "FragmentMemory":
			value = ELogModule.FragmentMemory;
			return true;
		case "Push":
			value = ELogModule.Push;
			return true;
		case "LogUpload":
			value = ELogModule.LogUpload;
			return true;
		case "Perception":
			value = ELogModule.Perception;
			return true;
		case "MoonChasing":
			value = ELogModule.MoonChasing;
			return true;
		case "MowingRisk":
			value = ELogModule.MowingRisk;
			return true;
		case "VersionPreheat":
			value = ELogModule.VersionPreheat;
			return true;
		case "Spring25":
			value = ELogModule.Spring25;
			return true;
		case "SolarSpeed":
			value = ELogModule.SolarSpeed;
			return true;
		case "InviteNewbie":
			value = ELogModule.InviteNewbie;
			return true;
		case "RacingBets":
			value = ELogModule.RacingBets;
			return true;
		case "RacingBetsDungeon":
			value = ELogModule.RacingBetsDungeon;
			return true;
		case "PortalGamePlay":
			value = ELogModule.PortalGamePlay;
			return true;
		case "ActivityRegress":
			value = ELogModule.ActivityRegress;
			return true;
		case "Vehicle":
			value = ELogModule.Vehicle;
			return true;
		case "ScratchTicket":
			value = ELogModule.ScratchTicket;
			return true;
		case "FloroRanch":
			value = ELogModule.FloroRanch;
			return true;
		case "FloroRanchGamePlay":
			value = ELogModule.FloroRanchGamePlay;
			return true;
		case "GameSettings":
			value = ELogModule.GameSettings;
			return true;
		case "MobileInputSwitch":
			value = ELogModule.MobileInputSwitch;
			return true;
		case "DreamLink":
			value = ELogModule.DreamLink;
			return true;
		case "RoleSkin":
			value = ELogModule.RoleSkin;
			return true;
		case "WeaponSkin":
			value = ELogModule.WeaponSkin;
			return true;
		case "FlySkin":
			value = ELogModule.FlySkin;
			return true;
		case "Dockyard":
			value = ELogModule.Dockyard;
			return true;
		case "FilterWithState":
			value = ELogModule.FilterWithState;
			return true;
		case "ResponsibilityChain":
			value = ELogModule.ResponsibilityChain;
			return true;
		case "LevelPlayReport":
			value = ELogModule.LevelPlayReport;
			return true;
		case "ActivityDirectTrain":
			value = ELogModule.ActivityDirectTrain;
			return true;
		case "Optimization":
			value = ELogModule.Optimization;
			return true;
		case "Fishing":
			value = ELogModule.Fishing;
			return true;
		case "ShipTower":
			value = ELogModule.ShipTower;
			return true;
		case "UiAsyncTask":
			value = ELogModule.UiAsyncTask;
			return true;
		case "WeeklyRogue":
			value = ELogModule.WeeklyRogue;
			return true;
		case "Chess":
			value = ELogModule.Chess;
			return true;
		case "SummonGongduola":
			value = ELogModule.SummonGongduola;
			return true;
		case "CiacconaGal":
			value = ELogModule.CiacconaGal;
			return true;
		case "DangoMonopoly":
			value = ELogModule.DangoMonopoly;
			return true;
		case "TermExplanation":
			value = ELogModule.TermExplanation;
			return true;
		case "SplashScreenTask":
			value = ELogModule.SplashScreenTask;
			return true;
		case "PhantomArena":
			value = ELogModule.PhantomArena;
			return true;
		case "Shower":
			value = ELogModule.Shower;
			return true;
		case "SceneItemCurveControl":
			value = ELogModule.SceneItemCurveControl;
			return true;
		case "TemplateEntitySpawner":
			value = ELogModule.TemplateEntitySpawner;
			return true;
		case "ChargeSlash":
			value = ELogModule.ChargeSlash;
			return true;
		case "Morale":
			value = ELogModule.Morale;
			return true;
		case "LevelFlow":
			value = ELogModule.LevelFlow;
			return true;
		case "TimeDilation":
			value = ELogModule.TimeDilation;
			return true;
		case "KingShip":
			value = ELogModule.KingShip;
			return true;
		case "TuningStand":
			value = ELogModule.TuningStand;
			return true;
		case "CommonGameMainView":
			value = ELogModule.CommonGameMainView;
			return true;
		case "TowerDefenseEvent":
			value = ELogModule.TowerDefenseEvent;
			return true;
		case "TowerDefenseBattle":
			value = ELogModule.TowerDefenseBattle;
			return true;
		case "TouchUiEdit":
			value = ELogModule.TouchUiEdit;
			return true;
		case "PsGamepadFeedback":
			value = ELogModule.PsGamepadFeedback;
			return true;
		case "HonamiStory":
			value = ELogModule.HonamiStory;
			return true;
		case "AnimNotify":
			value = ELogModule.AnimNotify;
			return true;
		case "ActivityFunPlay":
			value = ELogModule.ActivityFunPlay;
			return true;
		case "HomeBtn":
			value = ELogModule.HomeBtn;
			return true;
		case "DailyActivity":
			value = ELogModule.DailyActivity;
			return true;
		case "RoleDev":
			value = ELogModule.RoleDev;
			return true;
		case "SurvivorsRogue":
			value = ELogModule.SurvivorsRogue;
			return true;
		case "FightPhotograph":
			value = ELogModule.FightPhotograph;
			return true;
		case "Photograph":
			value = ELogModule.Photograph;
			return true;
		case "MeshStream":
			value = ELogModule.MeshStream;
			return true;
		case "CalabashSkin":
			value = ELogModule.CalabashSkin;
			return true;
		case "QuestTree":
			value = ELogModule.QuestTree;
			return true;
		case "ActivityPreWarm":
			value = ELogModule.ActivityPreWarm;
			return true;
		case "LevelListener":
			value = ELogModule.LevelListener;
			return true;
		case "MultiTemplateScrollView":
			value = ELogModule.MultiTemplateScrollView;
			return true;
		case "GridDelegate":
			value = ELogModule.GridDelegate;
			return true;
		case "MultiTemplateComponent":
			value = ELogModule.MultiTemplateComponent;
			return true;
		case "SubPackageDownLoad":
			value = ELogModule.SubPackageDownLoad;
			return true;
		case "Infrastructure":
			value = ELogModule.Infrastructure;
			return true;
		case "VillageInfr":
			value = ELogModule.VillageInfr;
			return true;
		case "RollBlock":
			value = ELogModule.RollBlock;
			return true;
		case "AutoPilot":
			value = ELogModule.AutoPilot;
			return true;
		case "VehicleStream":
			value = ELogModule.VehicleStream;
			return true;
		case "Panoramic":
			value = ELogModule.Panoramic;
			return true;
		case "Motor":
			value = ELogModule.Motor;
			return true;
		case "PilotThrow":
			value = ELogModule.PilotThrow;
			return true;
		case "MovieMode":
			value = ELogModule.MovieMode;
			return true;
		case "DeadEye":
			value = ELogModule.DeadEye;
			return true;
		case "WheelTower":
			value = ELogModule.WheelTower;
			return true;
		case "MotorParkour":
			value = ELogModule.MotorParkour;
			return true;
		case "MotorRailMove":
			value = ELogModule.MotorRailMove;
			return true;
		case "PhantomInteraction":
			value = ELogModule.PhantomInteraction;
			return true;
		case "PhoneSystem":
			value = ELogModule.PhoneSystem;
			return true;
		case "SunSpirit":
			value = ELogModule.SunSpirit;
			return true;
		case "Encircle":
			value = ELogModule.Encircle;
			return true;
		case "MotorFightActivity":
			value = ELogModule.MotorFightActivity;
			return true;
		case "ActivityTotalTopUp":
			value = ELogModule.ActivityTotalTopUp;
			return true;
		case "SpringManor":
			value = ELogModule.SpringManor;
			return true;
		case "GuessJokerCard":
			value = ELogModule.GuessJokerCard;
			return true;
		case "Drinks":
			value = ELogModule.Drinks;
			return true;
		case "DropCatch":
			value = ELogModule.DropCatch;
			return true;
		case "RhythmGame":
			value = ELogModule.RhythmGame;
			return true;
		case "SlidingBlocks":
			value = ELogModule.SlidingBlocks;
			return true;
		case "Pinball":
			value = ELogModule.Pinball;
			return true;
		case "RoleOrnament":
			value = ELogModule.RoleOrnament;
			return true;
		case "Decoration":
			value = ELogModule.Decoration;
			return true;
		case "FlagChallenge":
			value = ELogModule.FlagChallenge;
			return true;
		case "BossPiling":
			value = ELogModule.BossPiling;
			return true;
		case "PinballBattle":
			value = ELogModule.PinballBattle;
			return true;
		case "GolemHacking":
			value = ELogModule.GolemHacking;
			return true;
		case "ProjectorPuzzle":
			value = ELogModule.ProjectorPuzzle;
			return true;
		case "WeeklyChallenge":
			value = ELogModule.WeeklyChallenge;
			return true;
		case "QuickHack":
			value = ELogModule.QuickHack;
			return true;
		case "IosAudit":
			value = ELogModule.IosAudit;
			return true;
		case "DollGrabMachine":
			value = ELogModule.DollGrabMachine;
			return true;
		case "Roverlike":
			value = ELogModule.Roverlike;
			return true;
		case "MusicalInstrument":
			value = ELogModule.MusicalInstrument;
			return true;
		case "QuestMultiLine":
			value = ELogModule.QuestMultiLine;
			return true;
		case "PathDrivenActor":
			value = ELogModule.PathDrivenActor;
			return true;
		case "Capability":
			value = ELogModule.Capability;
			return true;
		case "Sheriff":
			value = ELogModule.Sheriff;
			return true;
		case "DangoBrawl":
			value = ELogModule.DangoBrawl;
			return true;
		case "MatchThree":
			value = ELogModule.MatchThree;
			return true;
		case "Giant":
			value = ELogModule.Giant;
			return true;
		case "WuWaGo":
			value = ELogModule.WuWaGo;
			return true;
		case "Season":
			value = ELogModule.Season;
			return true;
		case "Kurotato":
			value = ELogModule.Kurotato;
			return true;
		case "ComboTimeline":
			value = ELogModule.ComboTimeline;
			return true;
		case "SolarSchool":
			value = ELogModule.SolarSchool;
			return true;
		case "VisualNovel":
			value = ELogModule.VisualNovel;
			return true;
		case "Mecha":
			value = ELogModule.Mecha;
			return true;
		case "RedNameMonster":
			value = ELogModule.RedNameMonster;
			return true;
		case "MechaSync":
			value = ELogModule.MechaSync;
			return true;
		case "AberrantWeather":
			value = ELogModule.AberrantWeather;
			return true;
		default:
			value = ELogModule.Engine;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[361]
		{
			"Engine", "UiEditor", "ResourceCheck", "IllegalCodeCheck", "Temp", "HotPatch", "Log", "ExportProto", "Core", "Entity",
			"Event", "Json", "P4", "Config", "CommonDbConnect", "Pool", "Container", "UiCore", "Net", "Object",
			"Resource", "Tick", "Timer", "Game", "Render", "Preload", "StateMachine", "BehaviorTree", "Camera", "Character",
			"TextUtil", "Input", "InputSettings", "Level", "Audio", "Battle", "UiModel", "UiModelMorph", "BpBridge", "TaskGraph",
			"UiCommon", "ConfirmBox", "UiTabModule", "SceneTeam", "MultiPlayerTeam", "Formation", "PianoGameplay", "Darts", "Jellyfish", "ErrorCode",
			"Functional", "Gm", "Guide", "Inventory", "Item", "ItemHint", "LevelUp", "Login", "Mail", "Map",
			"MingSuTi", "Phantom", "Reconnect", "Reward", "RewardItem", "Role", "Personal", "Shop", "Tape", "UiCamera",
			"CameraAnimation", "UiComponent", "ModuleUtil", "Weapon", "Bullet", "Pawn", "SceneItem", "RenderCharacter", "RenderBattle", "RenderEffect",
			"RenderGI", "RenderScene", "RenderUtil", "World", "GameMode", "Movement", "Test", "LevelExperienceComponent", "LoopScrollView", "ScrollViewGrid",
			"LevelSequencePlayer", "GachaSequencePlayer", "UiSceneRoleActor", "CreateCharacter", "TimeOfDay", "ModelUtil", "Editor", "AI", "LevelAi", "PowerModule",
			"WorldLevel", "TriggerVolume", "GenericPrompt", "SceneGameplay", "SceneStep", "InstanceDungeon", "Quest", "QuestResource", "QuestRecall", "LevelPlay",
			"AlertArea", "WuYinModel", "ControlScreen", "BuffItem", "Marquee", "Plot", "KuroSdk", "ResonanceEffect", "RoleResonance", "RedDot",
			"DebugView", "ProtocolMonitor", "LevelEvent", "LevelCondition", "ActivityCondition", "LevelConditionRegistry", "UiSceneManager", "Loading", "GamePlayTimer", "Menu",
			"InputManager", "UiTimeDilation", "UiAnimation", "Interaction", "SneakUi", "CollectActor", "Video", "Area", "ElementBall", "Stat",
			"LogReport", "SaveUtil", "Platform", "PlatformSdk", "PublicUtil", "ShortKeysExitView", "MultiplayerCombat", "CombatInfo", "Controller", "FilterSortView",
			"Friend", "Cursor", "UiNavigation", "UiNavigationHotKey", "Chat", "Track", "Performance", "GeneralLogicTree", "Pay", "TimeUtil",
			"Gacha", "Calabash", "ItemExchange", "AdventureGuide", "Tutorial", "Weather", "InfoDisplay", "Scene3dUi", "LguiUtil", "Cook",
			"GenericLayoutNew", "UiFloatContainer", "InfluenceReputation", "HudUnit", "CycleTower", "TowerDefense", "Animal", "Recorder", "ManufactureCommon", "Compose",
			"Forging", "UiLoginSceneManager", "HotFixSceneManager", "Advice", "LocalStorage", "ServerStorage", "HandBook", "ActorSystem", "UiModelResourcesManager", "NPC",
			"BasePerform", "Achievement", "NewFlag", "Heartbeat", "UiManager", "BattleUiSet", "StackContainer", "PlotContainer", "DataTableUtil", "PanelQte",
			"CommonQte", "ComboTeaching", "Activity", "Teleport", "TeleportMisc", "TextLanguageSearch", "UiViewContainer", "UiLayer", "UiMask", "UiImageSetting",
			"UiPrefabLoad", "PerfHeatmap", "SeamlessTravel", "Filter", "Sort", "UiTickConditionModule", "TsUiSceneRoleActor", "MultiTextCsvModule", "BlackScreen", "DynamicMaskButton",
			"Roguelike", "RogueBattle", "SkipInterface", "TickController", "ExploreProgress", "ExploreLevel", "Blur", "AndroidBack", "CloudGame", "FrequencyMonitor",
			"Photo", "PhotoCamera", "FragmentMemory", "Push", "LogUpload", "Perception", "MoonChasing", "MowingRisk", "VersionPreheat", "Spring25",
			"SolarSpeed", "InviteNewbie", "RacingBets", "RacingBetsDungeon", "PortalGamePlay", "ActivityRegress", "Vehicle", "ScratchTicket", "FloroRanch", "FloroRanchGamePlay",
			"GameSettings", "MobileInputSwitch", "DreamLink", "RoleSkin", "WeaponSkin", "FlySkin", "Dockyard", "FilterWithState", "ResponsibilityChain", "LevelPlayReport",
			"ActivityDirectTrain", "Optimization", "Fishing", "ShipTower", "UiAsyncTask", "WeeklyRogue", "Chess", "SummonGongduola", "CiacconaGal", "DangoMonopoly",
			"TermExplanation", "SplashScreenTask", "PhantomArena", "Shower", "SceneItemCurveControl", "TemplateEntitySpawner", "ChargeSlash", "Morale", "LevelFlow", "TimeDilation",
			"KingShip", "TuningStand", "CommonGameMainView", "TowerDefenseEvent", "TowerDefenseBattle", "TouchUiEdit", "PsGamepadFeedback", "HonamiStory", "AnimNotify", "ActivityFunPlay",
			"HomeBtn", "DailyActivity", "RoleDev", "SurvivorsRogue", "FightPhotograph", "Photograph", "MeshStream", "CalabashSkin", "QuestTree", "ActivityPreWarm",
			"LevelListener", "MultiTemplateScrollView", "GridDelegate", "MultiTemplateComponent", "SubPackageDownLoad", "Infrastructure", "VillageInfr", "RollBlock", "AutoPilot", "VehicleStream",
			"Panoramic", "Motor", "PilotThrow", "MovieMode", "DeadEye", "WheelTower", "MotorParkour", "MotorRailMove", "PhantomInteraction", "PhoneSystem",
			"SunSpirit", "Encircle", "MotorFightActivity", "ActivityTotalTopUp", "SpringManor", "GuessJokerCard", "Drinks", "DropCatch", "RhythmGame", "SlidingBlocks",
			"Pinball", "RoleOrnament", "Decoration", "FlagChallenge", "BossPiling", "PinballBattle", "GolemHacking", "ProjectorPuzzle", "WeeklyChallenge", "QuickHack",
			"IosAudit", "DollGrabMachine", "Roverlike", "MusicalInstrument", "QuestMultiLine", "PathDrivenActor", "Capability", "Sheriff", "DangoBrawl", "MatchThree",
			"Giant", "WuWaGo", "Season", "Kurotato", "ComboTimeline", "SolarSchool", "VisualNovel", "Mecha", "RedNameMonster", "MechaSync",
			"AberrantWeather"
		};
	}

	public static ELogModule[] GetValues()
	{
		return new ELogModule[361]
		{
			ELogModule.Engine,
			ELogModule.UiEditor,
			ELogModule.ResourceCheck,
			ELogModule.IllegalCodeCheck,
			ELogModule.Temp,
			ELogModule.HotPatch,
			ELogModule.Log,
			ELogModule.ExportProto,
			ELogModule.Core,
			ELogModule.Entity,
			ELogModule.Event,
			ELogModule.Json,
			ELogModule.P4,
			ELogModule.Config,
			ELogModule.CommonDbConnect,
			ELogModule.Pool,
			ELogModule.Container,
			ELogModule.UiCore,
			ELogModule.Net,
			ELogModule.Object,
			ELogModule.Resource,
			ELogModule.Tick,
			ELogModule.Timer,
			ELogModule.Game,
			ELogModule.Render,
			ELogModule.Preload,
			ELogModule.StateMachine,
			ELogModule.BehaviorTree,
			ELogModule.Camera,
			ELogModule.Character,
			ELogModule.TextUtil,
			ELogModule.Input,
			ELogModule.InputSettings,
			ELogModule.Level,
			ELogModule.Audio,
			ELogModule.Battle,
			ELogModule.UiModel,
			ELogModule.UiModelMorph,
			ELogModule.BpBridge,
			ELogModule.TaskGraph,
			ELogModule.UiCommon,
			ELogModule.ConfirmBox,
			ELogModule.UiTabModule,
			ELogModule.SceneTeam,
			ELogModule.MultiPlayerTeam,
			ELogModule.Formation,
			ELogModule.PianoGameplay,
			ELogModule.Darts,
			ELogModule.Jellyfish,
			ELogModule.ErrorCode,
			ELogModule.Functional,
			ELogModule.Gm,
			ELogModule.Guide,
			ELogModule.Inventory,
			ELogModule.Item,
			ELogModule.ItemHint,
			ELogModule.LevelUp,
			ELogModule.Login,
			ELogModule.Mail,
			ELogModule.Map,
			ELogModule.MingSuTi,
			ELogModule.Phantom,
			ELogModule.Reconnect,
			ELogModule.Reward,
			ELogModule.RewardItem,
			ELogModule.Role,
			ELogModule.Personal,
			ELogModule.Shop,
			ELogModule.Tape,
			ELogModule.UiCamera,
			ELogModule.CameraAnimation,
			ELogModule.UiComponent,
			ELogModule.ModuleUtil,
			ELogModule.Weapon,
			ELogModule.Bullet,
			ELogModule.Pawn,
			ELogModule.SceneItem,
			ELogModule.RenderCharacter,
			ELogModule.RenderBattle,
			ELogModule.RenderEffect,
			ELogModule.RenderGI,
			ELogModule.RenderScene,
			ELogModule.RenderUtil,
			ELogModule.World,
			ELogModule.GameMode,
			ELogModule.Movement,
			ELogModule.Test,
			ELogModule.LevelExperienceComponent,
			ELogModule.LoopScrollView,
			ELogModule.ScrollViewGrid,
			ELogModule.LevelSequencePlayer,
			ELogModule.GachaSequencePlayer,
			ELogModule.UiSceneRoleActor,
			ELogModule.CreateCharacter,
			ELogModule.TimeOfDay,
			ELogModule.ModelUtil,
			ELogModule.Editor,
			ELogModule.AI,
			ELogModule.LevelAi,
			ELogModule.PowerModule,
			ELogModule.WorldLevel,
			ELogModule.TriggerVolume,
			ELogModule.GenericPrompt,
			ELogModule.SceneGameplay,
			ELogModule.SceneStep,
			ELogModule.InstanceDungeon,
			ELogModule.Quest,
			ELogModule.QuestResource,
			ELogModule.QuestRecall,
			ELogModule.LevelPlay,
			ELogModule.AlertArea,
			ELogModule.WuYinModel,
			ELogModule.ControlScreen,
			ELogModule.BuffItem,
			ELogModule.Marquee,
			ELogModule.Plot,
			ELogModule.KuroSdk,
			ELogModule.ResonanceEffect,
			ELogModule.RoleResonance,
			ELogModule.RedDot,
			ELogModule.DebugView,
			ELogModule.ProtocolMonitor,
			ELogModule.LevelEvent,
			ELogModule.LevelCondition,
			ELogModule.ActivityCondition,
			ELogModule.LevelConditionRegistry,
			ELogModule.UiSceneManager,
			ELogModule.Loading,
			ELogModule.GamePlayTimer,
			ELogModule.Menu,
			ELogModule.InputManager,
			ELogModule.UiTimeDilation,
			ELogModule.UiAnimation,
			ELogModule.Interaction,
			ELogModule.SneakUi,
			ELogModule.CollectActor,
			ELogModule.Video,
			ELogModule.Area,
			ELogModule.ElementBall,
			ELogModule.Stat,
			ELogModule.LogReport,
			ELogModule.SaveUtil,
			ELogModule.Platform,
			ELogModule.PlatformSdk,
			ELogModule.PublicUtil,
			ELogModule.ShortKeysExitView,
			ELogModule.MultiplayerCombat,
			ELogModule.CombatInfo,
			ELogModule.Controller,
			ELogModule.FilterSortView,
			ELogModule.Friend,
			ELogModule.Cursor,
			ELogModule.UiNavigation,
			ELogModule.UiNavigationHotKey,
			ELogModule.Chat,
			ELogModule.Track,
			ELogModule.Performance,
			ELogModule.GeneralLogicTree,
			ELogModule.Pay,
			ELogModule.TimeUtil,
			ELogModule.Gacha,
			ELogModule.Calabash,
			ELogModule.ItemExchange,
			ELogModule.AdventureGuide,
			ELogModule.Tutorial,
			ELogModule.Weather,
			ELogModule.InfoDisplay,
			ELogModule.Scene3dUi,
			ELogModule.LguiUtil,
			ELogModule.Cook,
			ELogModule.GenericLayoutNew,
			ELogModule.UiFloatContainer,
			ELogModule.InfluenceReputation,
			ELogModule.HudUnit,
			ELogModule.CycleTower,
			ELogModule.TowerDefense,
			ELogModule.Animal,
			ELogModule.Recorder,
			ELogModule.ManufactureCommon,
			ELogModule.Compose,
			ELogModule.Forging,
			ELogModule.UiLoginSceneManager,
			ELogModule.HotFixSceneManager,
			ELogModule.Advice,
			ELogModule.LocalStorage,
			ELogModule.ServerStorage,
			ELogModule.HandBook,
			ELogModule.ActorSystem,
			ELogModule.UiModelResourcesManager,
			ELogModule.NPC,
			ELogModule.BasePerform,
			ELogModule.Achievement,
			ELogModule.NewFlag,
			ELogModule.Heartbeat,
			ELogModule.UiManager,
			ELogModule.BattleUiSet,
			ELogModule.StackContainer,
			ELogModule.PlotContainer,
			ELogModule.DataTableUtil,
			ELogModule.PanelQte,
			ELogModule.CommonQte,
			ELogModule.ComboTeaching,
			ELogModule.Activity,
			ELogModule.Teleport,
			ELogModule.TeleportMisc,
			ELogModule.TextLanguageSearch,
			ELogModule.UiViewContainer,
			ELogModule.UiLayer,
			ELogModule.UiMask,
			ELogModule.UiImageSetting,
			ELogModule.UiPrefabLoad,
			ELogModule.PerfHeatmap,
			ELogModule.SeamlessTravel,
			ELogModule.Filter,
			ELogModule.Sort,
			ELogModule.UiTickConditionModule,
			ELogModule.TsUiSceneRoleActor,
			ELogModule.MultiTextCsvModule,
			ELogModule.BlackScreen,
			ELogModule.DynamicMaskButton,
			ELogModule.Roguelike,
			ELogModule.RogueBattle,
			ELogModule.SkipInterface,
			ELogModule.TickController,
			ELogModule.ExploreProgress,
			ELogModule.ExploreLevel,
			ELogModule.Blur,
			ELogModule.AndroidBack,
			ELogModule.CloudGame,
			ELogModule.FrequencyMonitor,
			ELogModule.Photo,
			ELogModule.PhotoCamera,
			ELogModule.FragmentMemory,
			ELogModule.Push,
			ELogModule.LogUpload,
			ELogModule.Perception,
			ELogModule.MoonChasing,
			ELogModule.MowingRisk,
			ELogModule.VersionPreheat,
			ELogModule.Spring25,
			ELogModule.SolarSpeed,
			ELogModule.InviteNewbie,
			ELogModule.RacingBets,
			ELogModule.RacingBetsDungeon,
			ELogModule.PortalGamePlay,
			ELogModule.ActivityRegress,
			ELogModule.Vehicle,
			ELogModule.ScratchTicket,
			ELogModule.FloroRanch,
			ELogModule.FloroRanchGamePlay,
			ELogModule.GameSettings,
			ELogModule.MobileInputSwitch,
			ELogModule.DreamLink,
			ELogModule.RoleSkin,
			ELogModule.WeaponSkin,
			ELogModule.FlySkin,
			ELogModule.Dockyard,
			ELogModule.FilterWithState,
			ELogModule.ResponsibilityChain,
			ELogModule.LevelPlayReport,
			ELogModule.ActivityDirectTrain,
			ELogModule.Optimization,
			ELogModule.Fishing,
			ELogModule.ShipTower,
			ELogModule.UiAsyncTask,
			ELogModule.WeeklyRogue,
			ELogModule.Chess,
			ELogModule.SummonGongduola,
			ELogModule.CiacconaGal,
			ELogModule.DangoMonopoly,
			ELogModule.TermExplanation,
			ELogModule.SplashScreenTask,
			ELogModule.PhantomArena,
			ELogModule.Shower,
			ELogModule.SceneItemCurveControl,
			ELogModule.TemplateEntitySpawner,
			ELogModule.ChargeSlash,
			ELogModule.Morale,
			ELogModule.LevelFlow,
			ELogModule.TimeDilation,
			ELogModule.KingShip,
			ELogModule.TuningStand,
			ELogModule.CommonGameMainView,
			ELogModule.TowerDefenseEvent,
			ELogModule.TowerDefenseBattle,
			ELogModule.TouchUiEdit,
			ELogModule.PsGamepadFeedback,
			ELogModule.HonamiStory,
			ELogModule.AnimNotify,
			ELogModule.ActivityFunPlay,
			ELogModule.HomeBtn,
			ELogModule.DailyActivity,
			ELogModule.RoleDev,
			ELogModule.SurvivorsRogue,
			ELogModule.FightPhotograph,
			ELogModule.Photograph,
			ELogModule.MeshStream,
			ELogModule.CalabashSkin,
			ELogModule.QuestTree,
			ELogModule.ActivityPreWarm,
			ELogModule.LevelListener,
			ELogModule.MultiTemplateScrollView,
			ELogModule.GridDelegate,
			ELogModule.MultiTemplateComponent,
			ELogModule.SubPackageDownLoad,
			ELogModule.Infrastructure,
			ELogModule.VillageInfr,
			ELogModule.RollBlock,
			ELogModule.AutoPilot,
			ELogModule.VehicleStream,
			ELogModule.Panoramic,
			ELogModule.Motor,
			ELogModule.PilotThrow,
			ELogModule.MovieMode,
			ELogModule.DeadEye,
			ELogModule.WheelTower,
			ELogModule.MotorParkour,
			ELogModule.MotorRailMove,
			ELogModule.PhantomInteraction,
			ELogModule.PhoneSystem,
			ELogModule.SunSpirit,
			ELogModule.Encircle,
			ELogModule.MotorFightActivity,
			ELogModule.ActivityTotalTopUp,
			ELogModule.SpringManor,
			ELogModule.GuessJokerCard,
			ELogModule.Drinks,
			ELogModule.DropCatch,
			ELogModule.RhythmGame,
			ELogModule.SlidingBlocks,
			ELogModule.Pinball,
			ELogModule.RoleOrnament,
			ELogModule.Decoration,
			ELogModule.FlagChallenge,
			ELogModule.BossPiling,
			ELogModule.PinballBattle,
			ELogModule.GolemHacking,
			ELogModule.ProjectorPuzzle,
			ELogModule.WeeklyChallenge,
			ELogModule.QuickHack,
			ELogModule.IosAudit,
			ELogModule.DollGrabMachine,
			ELogModule.Roverlike,
			ELogModule.MusicalInstrument,
			ELogModule.QuestMultiLine,
			ELogModule.PathDrivenActor,
			ELogModule.Capability,
			ELogModule.Sheriff,
			ELogModule.DangoBrawl,
			ELogModule.MatchThree,
			ELogModule.Giant,
			ELogModule.WuWaGo,
			ELogModule.Season,
			ELogModule.Kurotato,
			ELogModule.ComboTimeline,
			ELogModule.SolarSchool,
			ELogModule.VisualNovel,
			ELogModule.Mecha,
			ELogModule.RedNameMonster,
			ELogModule.MechaSync,
			ELogModule.AberrantWeather
		};
	}

	public static string[] GetNames()
	{
		return new string[361]
		{
			"Engine", "UiEditor", "ResourceCheck", "IllegalCodeCheck", "Temp", "HotPatch", "Log", "ExportProto", "Core", "Entity",
			"Event", "Json", "P4", "Config", "CommonDbConnect", "Pool", "Container", "UiCore", "Net", "Object",
			"Resource", "Tick", "Timer", "Game", "Render", "Preload", "StateMachine", "BehaviorTree", "Camera", "Character",
			"TextUtil", "Input", "InputSettings", "Level", "Audio", "Battle", "UiModel", "UiModelMorph", "BpBridge", "TaskGraph",
			"UiCommon", "ConfirmBox", "UiTabModule", "SceneTeam", "MultiPlayerTeam", "Formation", "PianoGameplay", "Darts", "Jellyfish", "ErrorCode",
			"Functional", "Gm", "Guide", "Inventory", "Item", "ItemHint", "LevelUp", "Login", "Mail", "Map",
			"MingSuTi", "Phantom", "Reconnect", "Reward", "RewardItem", "Role", "Personal", "Shop", "Tape", "UiCamera",
			"CameraAnimation", "UiComponent", "ModuleUtil", "Weapon", "Bullet", "Pawn", "SceneItem", "RenderCharacter", "RenderBattle", "RenderEffect",
			"RenderGI", "RenderScene", "RenderUtil", "World", "GameMode", "Movement", "Test", "LevelExperienceComponent", "LoopScrollView", "ScrollViewGrid",
			"LevelSequencePlayer", "GachaSequencePlayer", "UiSceneRoleActor", "CreateCharacter", "TimeOfDay", "ModelUtil", "Editor", "AI", "LevelAi", "PowerModule",
			"WorldLevel", "TriggerVolume", "GenericPrompt", "SceneGameplay", "SceneStep", "InstanceDungeon", "Quest", "QuestResource", "QuestRecall", "LevelPlay",
			"AlertArea", "WuYinModel", "ControlScreen", "BuffItem", "Marquee", "Plot", "KuroSdk", "ResonanceEffect", "RoleResonance", "RedDot",
			"DebugView", "ProtocolMonitor", "LevelEvent", "LevelCondition", "ActivityCondition", "LevelConditionRegistry", "UiSceneManager", "Loading", "GamePlayTimer", "Menu",
			"InputManager", "UiTimeDilation", "UiAnimation", "Interaction", "SneakUi", "CollectActor", "Video", "Area", "ElementBall", "Stat",
			"LogReport", "SaveUtil", "Platform", "PlatformSdk", "PublicUtil", "ShortKeysExitView", "MultiplayerCombat", "CombatInfo", "Controller", "FilterSortView",
			"Friend", "Cursor", "UiNavigation", "UiNavigationHotKey", "Chat", "Track", "Performance", "GeneralLogicTree", "Pay", "TimeUtil",
			"Gacha", "Calabash", "ItemExchange", "AdventureGuide", "Tutorial", "Weather", "InfoDisplay", "Scene3dUi", "LguiUtil", "Cook",
			"GenericLayoutNew", "UiFloatContainer", "InfluenceReputation", "HudUnit", "CycleTower", "TowerDefense", "Animal", "Recorder", "ManufactureCommon", "Compose",
			"Forging", "UiLoginSceneManager", "HotFixSceneManager", "Advice", "LocalStorage", "ServerStorage", "HandBook", "ActorSystem", "UiModelResourcesManager", "NPC",
			"BasePerform", "Achievement", "NewFlag", "Heartbeat", "UiManager", "BattleUiSet", "StackContainer", "PlotContainer", "DataTableUtil", "PanelQte",
			"CommonQte", "ComboTeaching", "Activity", "Teleport", "TeleportMisc", "TextLanguageSearch", "UiViewContainer", "UiLayer", "UiMask", "UiImageSetting",
			"UiPrefabLoad", "PerfHeatmap", "SeamlessTravel", "Filter", "Sort", "UiTickConditionModule", "TsUiSceneRoleActor", "MultiTextCsvModule", "BlackScreen", "DynamicMaskButton",
			"Roguelike", "RogueBattle", "SkipInterface", "TickController", "ExploreProgress", "ExploreLevel", "Blur", "AndroidBack", "CloudGame", "FrequencyMonitor",
			"Photo", "PhotoCamera", "FragmentMemory", "Push", "LogUpload", "Perception", "MoonChasing", "MowingRisk", "VersionPreheat", "Spring25",
			"SolarSpeed", "InviteNewbie", "RacingBets", "RacingBetsDungeon", "PortalGamePlay", "ActivityRegress", "Vehicle", "ScratchTicket", "FloroRanch", "FloroRanchGamePlay",
			"GameSettings", "MobileInputSwitch", "DreamLink", "RoleSkin", "WeaponSkin", "FlySkin", "Dockyard", "FilterWithState", "ResponsibilityChain", "LevelPlayReport",
			"ActivityDirectTrain", "Optimization", "Fishing", "ShipTower", "UiAsyncTask", "WeeklyRogue", "Chess", "SummonGongduola", "CiacconaGal", "DangoMonopoly",
			"TermExplanation", "SplashScreenTask", "PhantomArena", "Shower", "SceneItemCurveControl", "TemplateEntitySpawner", "ChargeSlash", "Morale", "LevelFlow", "TimeDilation",
			"KingShip", "TuningStand", "CommonGameMainView", "TowerDefenseEvent", "TowerDefenseBattle", "TouchUiEdit", "PsGamepadFeedback", "HonamiStory", "AnimNotify", "ActivityFunPlay",
			"HomeBtn", "DailyActivity", "RoleDev", "SurvivorsRogue", "FightPhotograph", "Photograph", "MeshStream", "CalabashSkin", "QuestTree", "ActivityPreWarm",
			"LevelListener", "MultiTemplateScrollView", "GridDelegate", "MultiTemplateComponent", "SubPackageDownLoad", "Infrastructure", "VillageInfr", "RollBlock", "AutoPilot", "VehicleStream",
			"Panoramic", "Motor", "PilotThrow", "MovieMode", "DeadEye", "WheelTower", "MotorParkour", "MotorRailMove", "PhantomInteraction", "PhoneSystem",
			"SunSpirit", "Encircle", "MotorFightActivity", "ActivityTotalTopUp", "SpringManor", "GuessJokerCard", "Drinks", "DropCatch", "RhythmGame", "SlidingBlocks",
			"Pinball", "RoleOrnament", "Decoration", "FlagChallenge", "BossPiling", "PinballBattle", "GolemHacking", "ProjectorPuzzle", "WeeklyChallenge", "QuickHack",
			"IosAudit", "DollGrabMachine", "Roverlike", "MusicalInstrument", "QuestMultiLine", "PathDrivenActor", "Capability", "Sheriff", "DangoBrawl", "MatchThree",
			"Giant", "WuWaGo", "Season", "Kurotato", "ComboTimeline", "SolarSchool", "VisualNovel", "Mecha", "RedNameMonster", "MechaSync",
			"AberrantWeather"
		};
	}
}
