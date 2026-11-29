using System;
using System.Collections.Generic;
using Aki.Game.LevelGamePlay.LevelEvents;
using Aki.TDConfigMgr.Action;
using CSharpScript.Game.LevelGamePlay.LevelConditions;
using CSharpScript.Game.LevelGamePlay.LevelEvents.ClientFollowShooterLeisureInteract;
using CSharpScript.Game.LevelGamePlay.LevelEvents.LevelplayCapability;
using CSharpScript.Game.LevelGamePlay.LevelEvents.SceneActorRef;
using CSharpScript.Game.LevelGamePlay.LevelEvents.Vehicle;

namespace CSharpScript.Game.LevelGamePlay.LevelEvents;

public class LevelEventCenter
{
	private const int DEFAULT = 1;

	private const int LEVEL_1 = 4;

	private const int LEVEL_2 = 8;

	private const int LEVEL_MAX = 1024;

	[StaticVariableRuleIgnore]
	private static Dictionary<string, List<LevelEventBase>>? EventsMap;

	[StaticVariableRuleIgnore]
	private static Dictionary<int, List<LevelEventBase>>? TickEvents;

	[StaticVariableRuleIgnore]
	private static List<LevelEventBase>? WaitToRemoveList;

	[StaticVariableRuleIgnore]
	private static HashSet<string>? TickEventDefines;

	[StaticVariableRuleIgnore]
	private static Dictionary<string, Func<int, LevelEventBase>>? ExpendCapacityEvents;

	[StaticVariableRuleIgnore]
	private static Dictionary<string, int>? EventCapacityMap;

	private static void Init()
	{
		TickEvents = new Dictionary<int, List<LevelEventBase>>();
		WaitToRemoveList = new List<LevelEventBase>();
		EventsMap = new Dictionary<string, List<LevelEventBase>>();
		TickEventDefines = new HashSet<string>();
		ExpendCapacityEvents = new Dictionary<string, Func<int, LevelEventBase>>();
		EventCapacityMap = new Dictionary<string, int>();
	}

	public static void RegistEvents()
	{
		Init();
		SetupEvent(EActionExtensions.ToEnumString((EAction)52), (int id) => new LevelEventPlayerLoockAt(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)10), (int id) => new LevelEventCameraLookAtPosition(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)11), (int id) => new LevelEventRestoreCameraLookAtPosition(id));
		SetupEvent("ActionCaptureRequest", (int id) => new LevelEventCaptureRequest(id), 8);
		SetupEvent("ActionExecution", (int id) => new LevelEventExecution(id), 8);
		SetupEvent("BreakWeakness", (int id) => new LevelEventBreakWeakness(id), 8);
		SetupEvent("UltraSkillInteract", (int id) => new LevelEventUltraSkillInteract(id), 4);
		SetupEvent("ActionSendGameplayEvent", (int id) => new LevelEventSendGameplayEventToPlayer(id));
		SetupEvent("ActionSubmitQuestBehavior", (int id) => new LevelEventSubmitQuestBehavior(id));
		SetupEvent("ActionDeliverQuestBehavior", (int id) => new LevelEventDeliverQuestBehavior(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)40), (int id) => new LevelEventLog(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)92), (int id) => new LevelEventWaitTime(id), 8, expandCapacity: true);
		SetupEvent(EActionExtensions.ToEnumString((EAction)139), (int id) => new LevelEventLeisureInteract(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)65), (int id) => new LevelEventPrompt(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)36), (int id) => new LevelEventGuideTrigger(id), 8, expandCapacity: true);
		SetupEvent(EActionExtensions.ToEnumString((EAction)37), (int id) => new LevelEventCompleteGuide(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)49), (int id) => new LevelEventOpenSystem(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)94), (int id) => new LevelEventAddBuffToEntity(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)95), (int id) => new LevelEventAddBuffToPlayer(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)102), (int id) => new LevelEventRemoveBuffFromCreature(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)99), (int id) => new LevelEventForceLockOnSpecialTagTarget(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)101), (int id) => new LevelEventSetWuYinQuState(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)104), (int id) => new LevelEventSetPlayerMoveControl(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)58), (int id) => new LevelEventSpawnEffect(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)59), (int id) => new LevelEventSpawnEffectV2(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)108), (int id) => new LevelEventClaimLevelPlayReward(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)111), (int id) => new LevelEventOpenChapterUi(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)119), (int id) => new LevelEventInterludeActions(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)120), (int id) => new LevelEventAddBuffToTriggeredEntity(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)4), (int id) => new LevelEventAdjustTodTime(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)124), (int id) => new LevelEventSetBattleState(id), 4, expandCapacity: true);
		SetupEvent(EActionExtensions.ToEnumString((EAction)125), (int id) => new LevelEventCheckBattleState(id), 8);
		SetupEvent(EActionExtensions.ToEnumString((EAction)12), (int id) => new LevelEventEnableHostility(id), 8);
		SetupEvent(EActionExtensions.ToEnumString((EAction)129), (int id) => new LevelEventRunAction(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)53), (int id) => new LevelEventEntityLookAt(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)130), (int id) => new LevelEventPrompt(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)131), (int id) => new LevelEventEndPrompt(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)170), (int id) => new LevelEventClaimDungeonReward(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)200), (int id) => new LevelEventSpawnTraceEffect(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)201), (int id) => new LevelEventToggleScanSplineEffect(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)205), (int id) => new LevelEventPostAkEvent(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)206), (int id) => new LevelEventSceneItemMove(id), 4, expandCapacity: true);
		SetupEvent(EActionExtensions.ToEnumString((EAction)207), (int id) => new LevelEventStopSceneItemMove(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)181), (int id) => new LevelEventSendAiEvent(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)172), (int id) => new LevelEventUnlockDungeonEntry(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)168), (int id) => new LevelEventTeleportDungeon(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)136), (int id) => new LevelEventAddInputTag(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)135), (int id) => new LevelEventRefreshInputTag(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)240), (int id) => new LevelEventClientModifyTargetTag(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)182), (int id) => new LevelEventFadeInScreen(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)183), (int id) => new LevelEventFadeOutScreen(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)141), (int id) => new LevelEventChangeToVision(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)142), (int id) => new LevelEventRestoreFromVision(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)143), (int id) => new LevelEventShowPlotPhoto(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)211), (int id) => new LevelEventOpenSimpleGameplay(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)212), (int id) => new LevelEventToggleRideFlyingCarUiGameplay(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)214), (int id) => new LevelEventSwitchLevels(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)117), (int id) => new LevelEventSetSubLevelsVisible(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)221), (int id) => new LevelEventAdjustPlayerCamera(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)401), (int id) => new LevelEventSeparateCamera(id), 4, expandCapacity: true);
		SetupEvent(EActionExtensions.ToEnumString((EAction)222), (int id) => new LevelEventAdjustPlayerCameraGravity(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)223), (int id) => new LevelEventRestorePlayerCameraAdjustment(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)226), (int id) => new LevelEventResetPlayerCameraFocus(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)224), (int id) => new LevelEventEnterMovieCamera(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)225), (int id) => new LevelEventExitMovieCamera(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)227), (int id) => new LevelEventUsePhantomSkill(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)230), (int id) => new LevelEventEnterOrbitalCamera(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)231), (int id) => new LevelEventExitOrbitalCamera(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)232), (int id) => new LevelEventEnableSplineMoveModel(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)233), (int id) => new LevelEventSportsState(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)279), (int id) => new LevelEventSetActorVisible(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)234), (int id) => new LevelEventPlayLevelSequence(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)280), (int id) => new LevelEventModifyActorMaterial(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)281), (int id) => new LevelEventModifyActorMaterialParamBySplineProgress(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)282), (int id) => new LevelEventModifyActorMedia(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)69), (int id) => new LevelEventEnableAi(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)236), (int id) => new LevelEventSetExploreState(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)283), (int id) => new LevelEventToggleAirWall(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)285), (int id) => new LevelEventTriggerCameraShake(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)321), (int id) => new LevelEventHideTargetRange(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)322), (int id) => new LevelEventShowTargetRange(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)171), (int id) => new LevelEventExitDungeon(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)241), (int id) => new LevelEventToggleMapMarkState(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)242), (int id) => new LevelEventFocusOnMapMark(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)169), (int id) => new LevelEventSettlementDungeon(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)186), (int id) => new LevelEventAddTrialCharacter(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)137), (int id) => new LevelEventSetPlayerOperation(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)228), (int id) => new LevelEventChangePhantomFormation(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)229), (int id) => new LevelEventRestorePhantomFormation(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)238), (int id) => new LevelEventChangeEntityPerformanceState(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)293), (int id) => new LevelEventMoveJigsawItem(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)62), (int id) => new LevelEventPlayRegisteredMontage(id), 8, expandCapacity: true);
		SetupEvent(EActionExtensions.ToEnumString((EAction)243), (int id) => new LevelEventHighlightExploreUi(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)292), (int id) => new LevelEventSetRegionConfig(id), 4, expandCapacity: true);
		SetupEvent(EActionExtensions.ToEnumString((EAction)21), (int id) => new LevelEventCollect(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)296), (int id) => new LevelEventPlayDynamicSettlement(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)297), (int id) => new LevelEventSetInteractionLockState(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)245), (int id) => new LevelEventSetTeleControl(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)144), (int id) => new LevelEventOpenQte(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)145), (int id) => new LevelEventPreload(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)267), (int id) => new LevelEventRogueReceiveReward(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)76), (int id) => new LevelEventSetClientEntityVisibleSave(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)54), (int id) => new LevelEventEntityTurnTo(id), 8);
		SetupEvent(EActionExtensions.ToEnumString((EAction)155), (int id) => new LevelEventGuestAnimation(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)247), (int id) => new LevelEventTriggerSpecificScanEffect(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)290), (int id) => new LevelEventExecClientBattleAction(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)196), (int id) => new LevelEventClientFollowShooterLeisureInteract(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)50), (int id) => new LevelEventSystemFunction(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)174), (int id) => new LevelEventStopUiScreenEffect(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)153), (int id) => new LevelEventEnableKey4Func(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)370), (int id) => new LevelEventTriggerSystemRandomPlot(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)75), (int id) => new LevelEventSetClientEntityVisible(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)116), (int id) => new LevelEventClientSetPlayerPos(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)161), (int id) => new LevelEventClientTeleportVehicle(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)97), (int id) => new LevelEventLockEntity(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)98), (int id) => new LevelEventUnlockEntity(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)26), (int id) => new LevelEventDestroySelf(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)64), (int id) => new LevelEventFakePlayerInput(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)252), (int id) => new LevelEventStartRailSlide(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)253), (int id) => new LevelEventStopRailSlide(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)254), (int id) => new LevelEventSlidePerformStart(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)107), (int id) => new LevelEventClientChangeTeamPosition(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)342), (int id) => new LevelEventSetAiBehaviorTree(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)343), (int id) => new LevelEventResetAiBehaviorTree(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)340), (int id) => new LevelEventEnableEntityLookAt(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)341), (int id) => new LevelEventDisableEntityLookAt(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)365), (int id) => new LevelEventPlayWalkingOverlayMontage(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)367), (int id) => new LevelEventCloseWalkingOverlayMontage(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)422), (int id) => new LevelEventSetAnimVariant(id), 4, expandCapacity: true);
		SetupEvent(EActionExtensions.ToEnumString((EAction)140), (int id) => new LevelEventNpcLeisureInteract(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)56), (int id) => new LevelEventClientPlayFlow(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)15), (int id) => new LevelEventChangeEntityState(id), 4, expandCapacity: true);
		SetupEvent(EActionExtensions.ToEnumString((EAction)118), (int id) => new LevelEventChangeSelfEntityState(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)16), (int id) => new LevelEventChangeNpcPerformState(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)215), (int id) => new LevelEventSwitchDataLayers(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)152), (int id) => new LevelEventWaitSceneRefEntityPlaySequence(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)354), (int id) => new LevelEventTriggerDeadEyeMode(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)248), (int id) => new LevelEventSendClientEvent(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)381), (int id) => new LevelEventPlayerLookTowards(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)385), (int id) => new LevelEventTetrisThrowBlock(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)386), (int id) => new LevelEventTetrisGameComplete(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)387), (int id) => new LevelEventTetrisTriggerDelayFall(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)235), (int id) => new LevelEventEnableTakePhotoClip(id));
		SetupEvent("ActionSetNpcPosition", (int id) => new LevelEventSetNpcPosition(id));
		SetupEvent("ActionPlotInterludeAction", (int id) => new LevelEventPlotInterludeAction(id), 4);
		SetupEvent("ActionSetSeqCameraTransform", (int id) => new LevelEventSetupSeqCamera(id));
		SetupEvent("ActionEnterSequenceCamera", (int id) => new LevelEventEnterSequenceCamera(id));
		SetupEvent("ActionPickupDropItem", (int id) => new LevelEventPickupDropItem(id), 4, expandCapacity: true);
		SetupEvent("ActionSpawnDestructibleActorWithTrackCapability", (int id) => new LevelEventSpawnDestructibleActorWithTrackCapability(id));
		SetupEvent("ActionTimeTrackControl", (int id) => new LevelEventTimeTrackControl(id), 4);
		SetupEvent("ActionInteractFan", (int id) => new LevelEventInteractFan(id));
		SetupEvent("ActionInteractGravityFlip", (int id) => new LevelEventInteractGravityFlip(id));
		SetupEvent("ActionSpawnBlueprintActor", (int id) => new LevelEventSpawnBlueprintActor(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)61), (int id) => new LevelEventPlayMontage(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)67), (int id) => new LevelEventPlayBubble(id), 8);
		SetupEvent(EActionExtensions.ToEnumString((EAction)42), (int id) => new LevelEventMoveWithSpline(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)43), (int id) => new LevelEventNewMoveWithSpline(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)45), (int id) => new LevelEventCharacterMove(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)157), (int id) => new LevelEventEnterVehicleNpc(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)163), (int id) => new LevelEventVehicleWaterfallMove(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)162), (int id) => new LevelEventVehiclePlayPassengerVoice(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)165), (int id) => new LevelEventVehicleMoveWithPathLine(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)166), (int id) => new LevelEventVehicleSprint(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)350), (int id) => new LevelEventDriveMotorInSpecConfig(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)167), (int id) => new LevelEventVehicleSetSpeedImmediately(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)351), (int id) => new LevelEventMotorSoarInWindField(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)257), (int id) => new LevelEventBvbPlayDialog(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)258), (int id) => new LevelEventBvbPlayerOperationConstraint(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)263), (int id) => new LevelEventTrapDefensePlayerOperationConstraint(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)132), (int id) => new LevelEventCommonTip2(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)311), (int id) => new LevelEventSetTimeScale(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)325), (int id) => new LevelEventReignsSetPropertyVisible(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)262), (int id) => new LevelEventTrapDefenseChangeMiniMap(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)368), (int id) => new LevelEventSetSkillButtonEffect(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)406), (int id) => new LevelEventToggleDragActorPlay(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)338), (int id) => new LevelEventSetNpcGroupPerform(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)339), (int id) => new LevelEventRemoveNpcGroupPerform(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)332), (int id) => new LevelEventHonamiStoryInteractPickUp(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)284), (int id) => new LevelEventSetDataLayerTransition(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)374), (int id) => new LevelEventEnterMovieMode(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)375), (int id) => new LevelEventExitMovieMode(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)372), (int id) => new LevelEventPhoneSystemInteract(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)348), (int id) => new LevelEventStartMotorCruise(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)349), (int id) => new LevelEventStopMotorCruise(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)378), (int id) => new LevelEventSendSceneActorsEvent(id), 8, expandCapacity: true);
		SetupEvent(EActionExtensions.ToEnumString((EAction)382), (int id) => new LevelEventDrinksRollRoleRequirement(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)286), (int id) => new LevelEventTriggerGamepadShake(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)128), (int id) => new LevelEventClientUnlockAchievement(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)395), (int id) => new LevelEventDestroyDynamicEntities(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)154), (int id) => new LevelEventQuickHackCameraControl(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)379), (int id) => new LevelEventExecBpActorFunc(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)424), (int id) => new LevelEventClientExecEntityPrefabAction(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)29), (int id) => new LevelEventEnableSceneItemDurabilityUI(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)402), (int id) => new LevelEventSetSeasonState(id), 4);
		SetupEvent(EActionExtensions.ToEnumString((EAction)360), (int id) => new LevelEventGiantToggleModel(id));
		SetupEvent(EActionExtensions.ToEnumString((EAction)361), (int id) => new LevelEventGiantTriggerResponse(id), 8, expandCapacity: true);
	}

	private static void SetupEvent<T>(string type, Func<int, T> ctor, int capacity = 1, bool expandCapacity = false) where T : LevelEventBase
	{
		if (EventsMap.ContainsKey(type))
		{
			return;
		}
		List<LevelEventBase> list = null;
		if (expandCapacity)
		{
			list = new List<LevelEventBase>();
			for (int i = 0; i < capacity; i++)
			{
				T val = ctor(i);
				val.Type = type;
				list.Add(val);
			}
		}
		else
		{
			list = new List<LevelEventBase>(capacity);
			for (int j = 0; j < capacity; j++)
			{
				T val2 = ctor(j);
				val2.Type = type;
				list.Add(val2);
			}
		}
		EventsMap[type] = list;
		if (capacity > 1)
		{
			TickEventDefines.Add(type);
			EventCapacityMap[type] = capacity;
			if (expandCapacity)
			{
				ExpendCapacityEvents[type] = ctor;
			}
		}
	}

	public static LevelEventBase? GetEvent(string type)
	{
		if (!EventsMap.TryGetValue(type, out List<LevelEventBase> value))
		{
			return null;
		}
		if (value != null)
		{
			if (value.Count > 0)
			{
				if (TickEventDefines.Contains(type))
				{
					LevelEventBase levelEventBase = value[value.Count - 1];
					value.RemoveAt(value.Count - 1);
					levelEventBase.Reset();
					return levelEventBase;
				}
				return value[0];
			}
			if (ExpendCapacityEvents.ContainsKey(type))
			{
				Func<int, LevelEventBase> func = ExpendCapacityEvents[type];
				for (int i = 0; i < 4; i++)
				{
					LevelEventBase levelEventBase2 = func(i);
					levelEventBase2.Type = type;
					value.Add(levelEventBase2);
				}
				if (GlobalData.IsPlayInEditor)
				{
					int num = EventCapacityMap[type] + 4;
					EventCapacityMap[type] = num;
					if (num > 1024)
					{
						Log instance = Log.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("Type", type);
						buffer[1] = ("Capacity", num);
						instance.Error((ELogModule)33, (ELogAuthor)7, "动态扩容超上限，请检查", (ReadOnlySpan<(string, object)>)buffer);
					}
				}
				LevelEventBase result = value[value.Count - 1];
				value.RemoveAt(value.Count - 1);
				return result;
			}
			Log.Instance.Warn((ELogModule)33, (ELogAuthor)7, "事件组容量不足，建议扩容，请检查！！！", new ReadOnlySpan<(string, object)>(("Type", (object)type)));
		}
		return null;
	}

	private static void ReleaseEvent(LevelEventBase eventObj)
	{
		if (TickEventDefines.Contains(eventObj.Type) && EventsMap.TryGetValue(eventObj.Type, out List<LevelEventBase> value) && value != null && !value.Contains(eventObj))
		{
			value.Add(eventObj);
		}
	}

	public static void AddToTickList(bool isAdd, LevelEventBase eventObj)
	{
		int groupId = eventObj.GroupId;
		if (isAdd)
		{
			if (!TickEvents.TryGetValue(groupId, out List<LevelEventBase> value))
			{
				value = new List<LevelEventBase>();
				TickEvents[groupId] = value;
			}
			if (value != null && !value.Contains(eventObj))
			{
				value.Add(eventObj);
			}
		}
		else if (WaitToRemoveList != null && !WaitToRemoveList.Contains(eventObj))
		{
			WaitToRemoveList.Add(eventObj);
		}
	}

	public static void RemoveEventGroup(int groupId)
	{
		if (!TickEvents.TryGetValue(groupId, out List<LevelEventBase> value) || value == null)
		{
			return;
		}
		foreach (LevelEventBase item in value)
		{
			item.Release();
		}
	}

	public static void Tick(float deltaTime)
	{
		if (WaitToRemoveList == null || TickEvents == null)
		{
			return;
		}
		while (WaitToRemoveList.Count > 0)
		{
			LevelEventBase levelEventBase = WaitToRemoveList[WaitToRemoveList.Count - 1];
			WaitToRemoveList.RemoveAt(WaitToRemoveList.Count - 1);
			if (TickEvents.TryGetValue(levelEventBase.GroupId, out List<LevelEventBase> value) && value != null)
			{
				int num = value.IndexOf(levelEventBase);
				if (num != -1)
				{
					value.RemoveAt(num);
				}
				if (value.Count == 0)
				{
					TickEvents.Remove(levelEventBase.GroupId);
				}
			}
			levelEventBase.Reset();
			ReleaseEvent(levelEventBase);
		}
		foreach (List<LevelEventBase> value2 in TickEvents.Values)
		{
			if (value2 == null)
			{
				continue;
			}
			int count = value2.Count;
			for (int i = 0; i < count; i++)
			{
				LevelEventBase levelEventBase2 = value2[i];
				if (levelEventBase2.Tick(deltaTime))
				{
					levelEventBase2.Finish();
				}
			}
		}
	}

	public static bool IsNeedTick(string type)
	{
		return TickEventDefines.Contains(type);
	}

	public static bool HasAction(string type)
	{
		return EventsMap.ContainsKey(type);
	}
}
