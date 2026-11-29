using System;

namespace Aki.TDConfigMgr.Quest;

public static class EChildQuestExtensions
{
	public static string ToEnumString(this EChildQuest value)
	{
		return value switch
		{
			EChildQuest.DoInteract => "DoInteract", 
			EChildQuest.ReachArea => "ReachArea", 
			EChildQuest.Kill => "Kill", 
			EChildQuest.GetItem => "GetItem", 
			EChildQuest.UseSkill => "UseSkill", 
			EChildQuest.GetSkill => "GetSkill", 
			EChildQuest.PlayFlow => "PlayFlow", 
			EChildQuest.DetectCombatState => "DetectCombatState", 
			EChildQuest.Parkour => "Parkour", 
			EChildQuest.Timer => "Timer", 
			EChildQuest.HandInItems => "HandInItems", 
			EChildQuest.NewHandInItems => "NewHandInItems", 
			EChildQuest.MonsterCreator => "MonsterCreator", 
			EChildQuest.InformationViewCheck => "InformationViewCheck", 
			EChildQuest.UseItem => "UseItem", 
			EChildQuest.CheckEntityState => "CheckEntityState", 
			EChildQuest.CheckLevelPlay => "CheckLevelPlay", 
			EChildQuest.CheckUiGame => "CheckUiGame", 
			EChildQuest.FinishDungeon => "FinishDungeon", 
			EChildQuest.WaitTime => "WaitTime", 
			EChildQuest.ScheduleTime => "ScheduleTime", 
			EChildQuest.ReadMail => "ReadMail", 
			EChildQuest.Guide => "Guide", 
			EChildQuest.EnterDungeon => "EnterDungeon", 
			EChildQuest.LeaveDungeon => "LeaveDungeon", 
			EChildQuest.CheckTargetBattleAttribute => "CheckTargetBattleAttribute", 
			EChildQuest.WaitBattleCondition => "WaitBattleCondition", 
			EChildQuest.CompareVar => "CompareVar", 
			EChildQuest.CompareActorVar => "CompareActorVar", 
			EChildQuest.ReceiveTelecom => "ReceiveTelecom", 
			EChildQuest.ShowUi => "ShowUi", 
			EChildQuest.TakePhoto => "TakePhoto", 
			EChildQuest.TakePhoto2 => "TakePhoto2", 
			EChildQuest.VisionSystem => "VisionSystem", 
			EChildQuest.ParallaxAlign => "ParallaxAlign", 
			EChildQuest.CheckConditionGroup => "CheckConditionGroup", 
			EChildQuest.CheckClientConditionGroup => "CheckClientConditionGroup", 
			EChildQuest.CheckActivityState => "CheckActivityState", 
			EChildQuest.CheckPlayerInput => "CheckPlayerInput", 
			EChildQuest.AwakeAndLoadEntity => "AwakeAndLoadEntity", 
			EChildQuest.WalkingPattern => "WalkingPattern", 
			EChildQuest.DetectCombatState2 => "DetectCombatState2", 
			EChildQuest.FinishBvbChallenge => "FinishBvbChallenge", 
			EChildQuest.FinishTrapDefense => "FinishTrapDefense", 
			EChildQuest.CheckTrapDefenseEvent => "CheckTrapDefenseEvent", 
			EChildQuest.ProgramSpecialProcess => "ProgramSpecialProcess", 
			EChildQuest.WaitUntilLevelSequenceReachMark => "WaitUntilLevelSequenceReachMark", 
			EChildQuest.FinishSurvivorsRouge => "FinishSurvivorsRouge", 
			EChildQuest.TakePicturesWithTimeScale => "TakePicturesWithTimeScale", 
			EChildQuest.FinishRollBlock => "FinishRollBlock", 
			EChildQuest.ReadPhoneMessage => "ReadPhoneMessage", 
			EChildQuest.ListenToEvent => "ListenToEvent", 
			EChildQuest.AtomicProcess => "AtomicProcess", 
			EChildQuest.UseWeatherSwitch => "UseWeatherSwitch", 
			EChildQuest.FinishRhythmSpaceship => "FinishRhythmSpaceship", 
			EChildQuest.FinishFlipper => "FinishFlipper", 
			EChildQuest.FinishKurotato => "FinishKurotato", 
			EChildQuest.FinishRoleTower => "FinishRoleTower", 
			EChildQuest.CheckSpringFestivalGameplayCompleted => "CheckSpringFestivalGameplayCompleted", 
			EChildQuest.FinishTetris => "FinishTetris", 
			EChildQuest.FinishArcadeGameplay => "FinishArcadeGameplay", 
			EChildQuest.FinishKuroSimpleCombatKillMonster => "FinishKuroSimpleCombatKillMonster", 
			EChildQuest.CrossSceneSyncKillMonster => "CrossSceneSyncKillMonster", 
			EChildQuest.PlaybackShowTimeline => "PlaybackShowTimeline", 
			EChildQuest.FinishJellyfishReturn => "FinishJellyfishReturn", 
			_ => value.ToString(), 
		};
	}

	public static EChildQuest FromString(string name)
	{
		if (!TryFromString(name, out var value))
		{
			throw new InvalidCastException("从字符串转成枚举 EChildQuest 失败, 字符串: " + name);
		}
		return value;
	}

	public static bool TryFromString(string name, out EChildQuest value)
	{
		if (string.IsNullOrEmpty(name))
		{
			value = EChildQuest.DoInteract;
			return false;
		}
		switch (name)
		{
		case "DoInteract":
			value = EChildQuest.DoInteract;
			return true;
		case "ReachArea":
			value = EChildQuest.ReachArea;
			return true;
		case "Kill":
			value = EChildQuest.Kill;
			return true;
		case "GetItem":
			value = EChildQuest.GetItem;
			return true;
		case "UseSkill":
			value = EChildQuest.UseSkill;
			return true;
		case "GetSkill":
			value = EChildQuest.GetSkill;
			return true;
		case "PlayFlow":
			value = EChildQuest.PlayFlow;
			return true;
		case "DetectCombatState":
			value = EChildQuest.DetectCombatState;
			return true;
		case "Parkour":
			value = EChildQuest.Parkour;
			return true;
		case "Timer":
			value = EChildQuest.Timer;
			return true;
		case "HandInItems":
			value = EChildQuest.HandInItems;
			return true;
		case "NewHandInItems":
			value = EChildQuest.NewHandInItems;
			return true;
		case "MonsterCreator":
			value = EChildQuest.MonsterCreator;
			return true;
		case "InformationViewCheck":
			value = EChildQuest.InformationViewCheck;
			return true;
		case "UseItem":
			value = EChildQuest.UseItem;
			return true;
		case "CheckEntityState":
			value = EChildQuest.CheckEntityState;
			return true;
		case "CheckLevelPlay":
			value = EChildQuest.CheckLevelPlay;
			return true;
		case "CheckUiGame":
			value = EChildQuest.CheckUiGame;
			return true;
		case "FinishDungeon":
			value = EChildQuest.FinishDungeon;
			return true;
		case "WaitTime":
			value = EChildQuest.WaitTime;
			return true;
		case "ScheduleTime":
			value = EChildQuest.ScheduleTime;
			return true;
		case "ReadMail":
			value = EChildQuest.ReadMail;
			return true;
		case "Guide":
			value = EChildQuest.Guide;
			return true;
		case "EnterDungeon":
			value = EChildQuest.EnterDungeon;
			return true;
		case "LeaveDungeon":
			value = EChildQuest.LeaveDungeon;
			return true;
		case "CheckTargetBattleAttribute":
			value = EChildQuest.CheckTargetBattleAttribute;
			return true;
		case "WaitBattleCondition":
			value = EChildQuest.WaitBattleCondition;
			return true;
		case "CompareVar":
			value = EChildQuest.CompareVar;
			return true;
		case "CompareActorVar":
			value = EChildQuest.CompareActorVar;
			return true;
		case "ReceiveTelecom":
			value = EChildQuest.ReceiveTelecom;
			return true;
		case "ShowUi":
			value = EChildQuest.ShowUi;
			return true;
		case "TakePhoto":
			value = EChildQuest.TakePhoto;
			return true;
		case "TakePhoto2":
			value = EChildQuest.TakePhoto2;
			return true;
		case "VisionSystem":
			value = EChildQuest.VisionSystem;
			return true;
		case "ParallaxAlign":
			value = EChildQuest.ParallaxAlign;
			return true;
		case "CheckConditionGroup":
			value = EChildQuest.CheckConditionGroup;
			return true;
		case "CheckClientConditionGroup":
			value = EChildQuest.CheckClientConditionGroup;
			return true;
		case "CheckActivityState":
			value = EChildQuest.CheckActivityState;
			return true;
		case "CheckPlayerInput":
			value = EChildQuest.CheckPlayerInput;
			return true;
		case "AwakeAndLoadEntity":
			value = EChildQuest.AwakeAndLoadEntity;
			return true;
		case "WalkingPattern":
			value = EChildQuest.WalkingPattern;
			return true;
		case "DetectCombatState2":
			value = EChildQuest.DetectCombatState2;
			return true;
		case "FinishBvbChallenge":
			value = EChildQuest.FinishBvbChallenge;
			return true;
		case "FinishTrapDefense":
			value = EChildQuest.FinishTrapDefense;
			return true;
		case "CheckTrapDefenseEvent":
			value = EChildQuest.CheckTrapDefenseEvent;
			return true;
		case "ProgramSpecialProcess":
			value = EChildQuest.ProgramSpecialProcess;
			return true;
		case "WaitUntilLevelSequenceReachMark":
			value = EChildQuest.WaitUntilLevelSequenceReachMark;
			return true;
		case "FinishSurvivorsRouge":
			value = EChildQuest.FinishSurvivorsRouge;
			return true;
		case "TakePicturesWithTimeScale":
			value = EChildQuest.TakePicturesWithTimeScale;
			return true;
		case "FinishRollBlock":
			value = EChildQuest.FinishRollBlock;
			return true;
		case "ReadPhoneMessage":
			value = EChildQuest.ReadPhoneMessage;
			return true;
		case "ListenToEvent":
			value = EChildQuest.ListenToEvent;
			return true;
		case "AtomicProcess":
			value = EChildQuest.AtomicProcess;
			return true;
		case "UseWeatherSwitch":
			value = EChildQuest.UseWeatherSwitch;
			return true;
		case "FinishRhythmSpaceship":
			value = EChildQuest.FinishRhythmSpaceship;
			return true;
		case "FinishFlipper":
			value = EChildQuest.FinishFlipper;
			return true;
		case "FinishKurotato":
			value = EChildQuest.FinishKurotato;
			return true;
		case "FinishRoleTower":
			value = EChildQuest.FinishRoleTower;
			return true;
		case "CheckSpringFestivalGameplayCompleted":
			value = EChildQuest.CheckSpringFestivalGameplayCompleted;
			return true;
		case "FinishTetris":
			value = EChildQuest.FinishTetris;
			return true;
		case "FinishArcadeGameplay":
			value = EChildQuest.FinishArcadeGameplay;
			return true;
		case "FinishKuroSimpleCombatKillMonster":
			value = EChildQuest.FinishKuroSimpleCombatKillMonster;
			return true;
		case "CrossSceneSyncKillMonster":
			value = EChildQuest.CrossSceneSyncKillMonster;
			return true;
		case "PlaybackShowTimeline":
			value = EChildQuest.PlaybackShowTimeline;
			return true;
		case "FinishJellyfishReturn":
			value = EChildQuest.FinishJellyfishReturn;
			return true;
		default:
			value = EChildQuest.DoInteract;
			return false;
		}
	}

	public static string[] GetStringValues()
	{
		return new string[65]
		{
			"DoInteract", "ReachArea", "Kill", "GetItem", "UseSkill", "GetSkill", "PlayFlow", "DetectCombatState", "Parkour", "Timer",
			"HandInItems", "NewHandInItems", "MonsterCreator", "InformationViewCheck", "UseItem", "CheckEntityState", "CheckLevelPlay", "CheckUiGame", "FinishDungeon", "WaitTime",
			"ScheduleTime", "ReadMail", "Guide", "EnterDungeon", "LeaveDungeon", "CheckTargetBattleAttribute", "WaitBattleCondition", "CompareVar", "CompareActorVar", "ReceiveTelecom",
			"ShowUi", "TakePhoto", "TakePhoto2", "VisionSystem", "ParallaxAlign", "CheckConditionGroup", "CheckClientConditionGroup", "CheckActivityState", "CheckPlayerInput", "AwakeAndLoadEntity",
			"WalkingPattern", "DetectCombatState2", "FinishBvbChallenge", "FinishTrapDefense", "CheckTrapDefenseEvent", "ProgramSpecialProcess", "WaitUntilLevelSequenceReachMark", "FinishSurvivorsRouge", "TakePicturesWithTimeScale", "FinishRollBlock",
			"ReadPhoneMessage", "ListenToEvent", "AtomicProcess", "UseWeatherSwitch", "FinishRhythmSpaceship", "FinishFlipper", "FinishKurotato", "FinishRoleTower", "CheckSpringFestivalGameplayCompleted", "FinishTetris",
			"FinishArcadeGameplay", "FinishKuroSimpleCombatKillMonster", "CrossSceneSyncKillMonster", "PlaybackShowTimeline", "FinishJellyfishReturn"
		};
	}

	public static EChildQuest[] GetValues()
	{
		return new EChildQuest[65]
		{
			EChildQuest.DoInteract,
			EChildQuest.ReachArea,
			EChildQuest.Kill,
			EChildQuest.GetItem,
			EChildQuest.UseSkill,
			EChildQuest.GetSkill,
			EChildQuest.PlayFlow,
			EChildQuest.DetectCombatState,
			EChildQuest.Parkour,
			EChildQuest.Timer,
			EChildQuest.HandInItems,
			EChildQuest.NewHandInItems,
			EChildQuest.MonsterCreator,
			EChildQuest.InformationViewCheck,
			EChildQuest.UseItem,
			EChildQuest.CheckEntityState,
			EChildQuest.CheckLevelPlay,
			EChildQuest.CheckUiGame,
			EChildQuest.FinishDungeon,
			EChildQuest.WaitTime,
			EChildQuest.ScheduleTime,
			EChildQuest.ReadMail,
			EChildQuest.Guide,
			EChildQuest.EnterDungeon,
			EChildQuest.LeaveDungeon,
			EChildQuest.CheckTargetBattleAttribute,
			EChildQuest.WaitBattleCondition,
			EChildQuest.CompareVar,
			EChildQuest.CompareActorVar,
			EChildQuest.ReceiveTelecom,
			EChildQuest.ShowUi,
			EChildQuest.TakePhoto,
			EChildQuest.TakePhoto2,
			EChildQuest.VisionSystem,
			EChildQuest.ParallaxAlign,
			EChildQuest.CheckConditionGroup,
			EChildQuest.CheckClientConditionGroup,
			EChildQuest.CheckActivityState,
			EChildQuest.CheckPlayerInput,
			EChildQuest.AwakeAndLoadEntity,
			EChildQuest.WalkingPattern,
			EChildQuest.DetectCombatState2,
			EChildQuest.FinishBvbChallenge,
			EChildQuest.FinishTrapDefense,
			EChildQuest.CheckTrapDefenseEvent,
			EChildQuest.ProgramSpecialProcess,
			EChildQuest.WaitUntilLevelSequenceReachMark,
			EChildQuest.FinishSurvivorsRouge,
			EChildQuest.TakePicturesWithTimeScale,
			EChildQuest.FinishRollBlock,
			EChildQuest.ReadPhoneMessage,
			EChildQuest.ListenToEvent,
			EChildQuest.AtomicProcess,
			EChildQuest.UseWeatherSwitch,
			EChildQuest.FinishRhythmSpaceship,
			EChildQuest.FinishFlipper,
			EChildQuest.FinishKurotato,
			EChildQuest.FinishRoleTower,
			EChildQuest.CheckSpringFestivalGameplayCompleted,
			EChildQuest.FinishTetris,
			EChildQuest.FinishArcadeGameplay,
			EChildQuest.FinishKuroSimpleCombatKillMonster,
			EChildQuest.CrossSceneSyncKillMonster,
			EChildQuest.PlaybackShowTimeline,
			EChildQuest.FinishJellyfishReturn
		};
	}

	public static string[] GetNames()
	{
		return new string[65]
		{
			"DoInteract", "ReachArea", "Kill", "GetItem", "UseSkill", "GetSkill", "PlayFlow", "DetectCombatState", "Parkour", "Timer",
			"HandInItems", "NewHandInItems", "MonsterCreator", "InformationViewCheck", "UseItem", "CheckEntityState", "CheckLevelPlay", "CheckUiGame", "FinishDungeon", "WaitTime",
			"ScheduleTime", "ReadMail", "Guide", "EnterDungeon", "LeaveDungeon", "CheckTargetBattleAttribute", "WaitBattleCondition", "CompareVar", "CompareActorVar", "ReceiveTelecom",
			"ShowUi", "TakePhoto", "TakePhoto2", "VisionSystem", "ParallaxAlign", "CheckConditionGroup", "CheckClientConditionGroup", "CheckActivityState", "CheckPlayerInput", "AwakeAndLoadEntity",
			"WalkingPattern", "DetectCombatState2", "FinishBvbChallenge", "FinishTrapDefense", "CheckTrapDefenseEvent", "ProgramSpecialProcess", "WaitUntilLevelSequenceReachMark", "FinishSurvivorsRouge", "TakePicturesWithTimeScale", "FinishRollBlock",
			"ReadPhoneMessage", "ListenToEvent", "AtomicProcess", "UseWeatherSwitch", "FinishRhythmSpaceship", "FinishFlipper", "FinishKurotato", "FinishRoleTower", "CheckSpringFestivalGameplayCompleted", "FinishTetris",
			"FinishArcadeGameplay", "FinishKuroSimpleCombatKillMonster", "CrossSceneSyncKillMonster", "PlaybackShowTimeline", "FinishJellyfishReturn"
		};
	}
}
